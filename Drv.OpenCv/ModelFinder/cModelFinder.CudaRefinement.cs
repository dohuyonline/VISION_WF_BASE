using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using OpenCvSharp;

namespace Drv.OpenCv
{
    public sealed partial class cModelFinder
    {
        private CudaRefinementBackend mCudaRefinementBackend;

        /// <summary>한 검색의 단계 영상을 GPU에 보관하고 정밀화 후보를 묶어 채점합니다.</summary>
        private sealed class CudaRefinementRun : IDisposable
        {
            private const int MaximumQueries = 4096;
            private const int MaximumFeaturesPerQuery = 256;
            private const int MaximumPackedFeatures = MaximumQueries * MaximumFeaturesPerQuery;
            private const long MaximumGrayPixels = 134217728;
            // 작은 영상은 전체 전송을 유지하고 큰 영상에서 타일 선택 비용을 상쇄합니다.
            private const long MinimumSparseGrayPixels = 1048576;
            private readonly cModelFinder mOwner;
            private readonly cModelFinderRunResult mResult;
            private readonly ModelFinderTimingRecorder mTimings;
            private readonly Action mBudget;
            private readonly Dictionary<PyramidFeature[], int> mFeatureOffsets = new Dictionary<PyramidFeature[], int>();
            private readonly List<PyramidFeature[]> mUniqueFeatures = new List<PyramidFeature[]>();
            private int[] mOffsets = new int[0], mCounts = new int[0];
            private double[] mPackedFeatures = new double[0];
            private Mat mUploadedGray;
            private int mUploadedLevel = -1;
            private bool mAttempted, mDisabled, mDisposed, mContextReused, mSparseGray, mSupportsSparse;
            private long mInitializeTicks, mUploadTicks, mPackTicks, mScoreTicks;
            private long mUploads, mUploadedPixels, mImageReuses, mBatches, mQueries, mCreatedTiles;
            private long mFullImages, mSparseImages, mPreparedGrayPixels;
            private string mDeviceName = string.Empty;
            // 선택 ABI 배열: 호출 종류, GPU 구간 5개, CPU 준비·대기·전체, GPU 이벤트 유효 여부 순서입니다.
            private readonly double[] mNativeTimingValues = new double[10];
            private readonly double[,] mNativeTimingTotals = new double[2, 8];
            private readonly long[] mNativeTimingCalls = new long[2], mNativeEventCalls = new long[2];
            private bool mTimingReadDisabled;
            private string mTimingReadReason = string.Empty;
            public bool IsAvailable { get { return !mDisabled && !mDisposed && mUploadedGray != null; } }
            public long UploadedPixelCount { get { return mUploadedPixels; } }
            public double UploadMilliseconds { get { return TimingMilliseconds(mUploadTicks); } }
            public double BatchScoreMilliseconds { get { return TimingMilliseconds(mScoreTicks); } }
            public string TransferMode
            {
                get
                {
                    if (mSparseImages > 0) return mFullImages > 0 ? "전체+필요 타일" : "필요 타일";
                    if (mFullImages > 0)
                        return mSupportsSparse ? "전체(작은 영상)" : "전체(타일 전송 미지원 DLL)";
                    return "전송 없음";
                }
            }

            public CudaRefinementRun(cModelFinder owner, cModelFinderRunResult result,
                ModelFinderTimingRecorder timings, Action budget)
            {
                mOwner = owner; mResult = result; mTimings = timings; mBudget = budget;
            }

            public bool Prepare(Mat gray, int level)
            {
                if (mDisabled || mDisposed) return false;
                mBudget();
                if (!mAttempted)
                {
                    mAttempted = true;
                    // 같은 검색에서 초기 GPU가 실패했다면 장치를 다시 초기화하지 않습니다.
                    if (!string.IsNullOrEmpty(mResult.GpuFallbackReason))
                    {
                        Disable("초기 GPU 오류로 정밀화는 CPU에서 처리합니다: " + mResult.GpuFallbackReason, false);
                        return false;
                    }
                    long started = Stopwatch.GetTimestamp();
                    try
                    {
                        mContextReused = mOwner.mCudaRefinementBackend != null;
                        if (mOwner.mCudaRefinementBackend == null) mOwner.mCudaRefinementBackend = new CudaRefinementBackend();
                        if (!mOwner.mCudaRefinementBackend.Supported)
                            throw new NotSupportedException("현재 CUDA DLL은 GPU 정밀화를 지원하지 않습니다. 새 네이티브 DLL 빌드·배포가 필요합니다.");
                        mSupportsSparse = mOwner.mCudaRefinementBackend.SparseSupported;
                        mDeviceName = mOwner.mCudaRefinementBackend.DeviceName;
                        if (string.IsNullOrEmpty(mResult.GpuDeviceName)) mResult.GpuDeviceName = mDeviceName;
                    }
                    catch (NotSupportedException error) { Disable(error.Message, false); }
                    catch (Exception error) when (!(error is SearchExpiredException) && !(error is OperationCanceledException))
                    { Disable("GPU 정밀화 초기화 실패: " + error.Message, true); }
                    finally { mInitializeTicks += Stopwatch.GetTimestamp() - started; }
                    mBudget();
                    if (mDisabled) return false;
                }
                if (ReferenceEquals(mUploadedGray, gray) && mUploadedLevel == level)
                {
                    mImageReuses++;
                    return true;
                }
                long uploadStarted = Stopwatch.GetTimestamp();
                try
                {
                    if (gray == null || gray.Empty() || gray.Type() != MatType.CV_8UC1)
                        throw new ArgumentException("GPU 정밀화에는 8비트 회색 영상이 필요합니다.");
                    long pixels = (long)gray.Width * gray.Height;
                    if (pixels < 1 || pixels > MaximumGrayPixels || gray.Step() < gray.Width || gray.Step() > int.MaxValue)
                        throw new NotSupportedException("GPU 정밀화 영상 크기 또는 행 간격이 지원 상한을 넘습니다.");
                    bool sparse = pixels >= MinimumSparseGrayPixels && mOwner.mCudaRefinementBackend.SparseSupported;
                    if (sparse)
                    {
                        // 이 호출은 새 영상의 캐시만 초기화합니다. 픽셀은 채점 요청의 특징 주변에서 전송합니다.
                        mOwner.mCudaRefinementBackend.BeginSparseGray(gray.Width, gray.Height);
                        mSparseImages++;
                    }
                    else
                    {
                        mOwner.mCudaRefinementBackend.UploadGray(gray.Ptr(0), gray.Width, gray.Height, (int)gray.Step());
                        mFullImages++; mUploadedPixels += pixels;
                    }
                    GC.KeepAlive(gray);
                    CaptureNativeTimings(1);
                    // 같은 주소의 영상이라도 새 검색에서는 캐시를 초기화하고 필요한 픽셀을 다시 전송합니다.
                    mUploadedGray = gray; mUploadedLevel = level; mSparseGray = sparse;
                    mUploads++; mPreparedGrayPixels += pixels;
                }
                catch (NotSupportedException error) { Disable(error.Message, false); }
                catch (Exception error) when (!(error is SearchExpiredException) && !(error is OperationCanceledException))
                { Disable("GPU 정밀화 영상 준비 실패: " + error.Message, true); }
                finally { mUploadTicks += Stopwatch.GetTimestamp() - uploadStarted; }
                mBudget();
                return !mDisabled;
            }

            public bool Score(PyramidFeature[][] features, double[] centersXY, out double[] scores)
            {
                scores = null;
                if (!IsAvailable) return false;
                mBudget();
                long started = Stopwatch.GetTimestamp();
                int packedCount = 0;
                try
                {
                    if (features == null || features.Length < 1 || features.Length > MaximumQueries
                        || centersXY == null || centersXY.Length != features.Length * 2)
                        throw new ArgumentException("GPU 정밀화 채점 묶음 크기가 올바르지 않습니다.");
                    if (mOffsets.Length < features.Length)
                    {
                        mOffsets = new int[features.Length]; mCounts = new int[features.Length];
                    }
                    mFeatureOffsets.Clear(); mUniqueFeatures.Clear();
                    for (int i = 0; i < features.Length; i++)
                    {
                        if ((i & 63) == 0) mBudget();
                        PyramidFeature[] current = features[i];
                        if (current == null || current.Length < 1 || current.Length > MaximumFeaturesPerQuery
                            || !Finite(centersXY[i * 2]) || !Finite(centersXY[i * 2 + 1]))
                            throw new ArgumentException("GPU 정밀화 특징 또는 중심 좌표가 올바르지 않습니다.");
                        int offset;
                        if (!mFeatureOffsets.TryGetValue(current, out offset))
                        {
                            offset = packedCount;
                            packedCount = checked(packedCount + current.Length);
                            if (packedCount > MaximumPackedFeatures)
                                throw new NotSupportedException("GPU 정밀화 특징 묶음이 지원 상한을 넘습니다.");
                            mFeatureOffsets.Add(current, offset); mUniqueFeatures.Add(current);
                        }
                        mOffsets[i] = offset; mCounts[i] = current.Length;
                    }
                    int values = checked(packedCount * 4);
                    if (mPackedFeatures.Length < values) mPackedFeatures = new double[values];
                    foreach (PyramidFeature[] current in mUniqueFeatures)
                    {
                        mBudget();
                        int offset = mFeatureOffsets[current] * 4;
                        for (int i = 0; i < current.Length; i++)
                        {
                            PyramidFeature feature = current[i];
                            if (!Finite(feature.X) || !Finite(feature.Y) || !Finite(feature.Gx) || !Finite(feature.Gy))
                                throw new ArgumentException("GPU 정밀화 특징에 유효하지 않은 값이 있습니다.");
                            mPackedFeatures[offset++] = feature.X; mPackedFeatures[offset++] = feature.Y;
                            mPackedFeatures[offset++] = feature.Gx; mPackedFeatures[offset++] = feature.Gy;
                        }
                    }
                }
                catch (NotSupportedException error) { Disable(error.Message, false); }
                catch (Exception error) when (!(error is SearchExpiredException) && !(error is OperationCanceledException))
                { Disable("GPU 정밀화 특징 준비 실패: " + error.Message, true); }
                finally { mPackTicks += Stopwatch.GetTimestamp() - started; }
                mBudget();
                if (mDisabled) return false;

                started = Stopwatch.GetTimestamp();
                try
                {
                    var output = new double[features.Length];
                    int newTiles;
                    if (mSparseGray)
                    {
                        long uploadedPixels;
                        Mat gray = mUploadedGray;
                        mOwner.mCudaRefinementBackend.ScoreSparseGray(gray.Ptr(0), (int)gray.Step(),
                            mPackedFeatures, packedCount, centersXY, mOffsets, mCounts, features.Length,
                            output, out newTiles, out uploadedPixels);
                        // 네이티브 호출이 끝날 때까지 원본 회색 영상의 수명을 유지합니다.
                        GC.KeepAlive(gray);
                        if (uploadedPixels < 0 || uploadedPixels > MaximumGrayPixels)
                            throw new InvalidOperationException("GPU 타일 영상 전송량이 올바르지 않습니다.");
                        mUploadedPixels += uploadedPixels;
                    }
                    else
                    {
                        mOwner.mCudaRefinementBackend.Score(mPackedFeatures, packedCount, centersXY,
                            mOffsets, mCounts, features.Length, output, out newTiles);
                    }
                    CaptureNativeTimings(2);
                    if (newTiles < 0) throw new InvalidOperationException("GPU 정밀화 타일 수가 올바르지 않습니다.");
                    for (int i = 0; i < output.Length; i++)
                        if (!Finite(output[i]) || output[i] < 0 || output[i] > 1)
                            throw new InvalidOperationException("GPU 정밀화 점수 형식이 올바르지 않습니다.");
                    scores = output;
                    mBatches++; mQueries += output.Length; mCreatedTiles += newTiles;
                    mResult.GpuUsed = true; mResult.GpuRefinementUsed = true;
                }
                catch (Exception error) when (!(error is SearchExpiredException) && !(error is OperationCanceledException))
                { Disable("GPU 정밀화 채점 실패: " + error.Message, true); }
                finally { mScoreTicks += Stopwatch.GetTimestamp() - started; }
                mBudget();
                return !mDisabled;
            }

            private void CaptureNativeTimings(int operation)
            {
                if (mTimingReadDisabled) return;
                string reason;
                if (!mOwner.mCudaRefinementBackend.TryReadTimings(mNativeTimingValues, out reason))
                {
                    mTimingReadDisabled = true; mTimingReadReason = reason;
                    return;
                }
                // 계측 연결은 선택 기능입니다. 잘못된 계측값 때문에 성공한 검색을 CPU로 다시 실행하지 않습니다.
                bool valid = mNativeTimingValues[0] == operation
                    && (mNativeTimingValues[9] == 0 || mNativeTimingValues[9] == 1);
                bool eventsValid = mNativeTimingValues[9] == 1;
                for (int i = eventsValid ? 1 : 6; i <= 8 && valid; i++)
                    valid = Finite(mNativeTimingValues[i]) && mNativeTimingValues[i] >= 0;
                if (!valid)
                {
                    mTimingReadDisabled = true;
                    mTimingReadReason = "CUDA 정밀화 세부 계측값 형식이 올바르지 않습니다.";
                    return;
                }
                int index = operation - 1;
                mNativeTimingCalls[index]++;
                if (eventsValid) mNativeEventCalls[index]++;
                for (int i = 1; i <= 8; i++)
                    if (i >= 6 || eventsValid) mNativeTimingTotals[index, i - 1] += mNativeTimingValues[i];
            }

            private void AppendNativeTimings()
            {
                for (int operation = 0; operation < 2; operation++)
                {
                    if (mNativeTimingCalls[operation] == 0) continue;
                    string phase = operation == 0 ? "영상 준비" : "배치 채점";
                    string parent = operation == 0 ? "GPU 정밀화 영상 업로드·준비" : "GPU 정밀화 타일·채점·회수";
                    string details = TimingText("상위={0}; 성공한 호출만 계측; 호출={1}; GPU 이벤트 유효={2}; GPU 이벤트 무효={3}; "
                        + "CUDA 이벤트 구간과 CPU 대기·전체 시간은 서로 겹침(합산 제외); 이벤트 구간에는 명령 발행 사이 공백이 포함될 수 있음",
                        parent, mNativeTimingCalls[operation], mNativeEventCalls[operation],
                        mNativeTimingCalls[operation] - mNativeEventCalls[operation]);
                    if (operation == 1 && mSparseImages > 0)
                        details += "; 타일 영상 선택·여백 복사는 CPU 준비, 타일 영상 전송은 CPU→GPU 전송 구간에 포함";
                    if (mNativeEventCalls[operation] > 0)
                    {
                        mTimings.AddMilliseconds("포함 하위 시간: 정밀화 " + phase + " CPU→GPU 전송", mNativeTimingTotals[operation, 0], details);
                        mTimings.AddMilliseconds("포함 하위 시간: 정밀화 " + phase + " 타일 초기화·선택", mNativeTimingTotals[operation, 1], details);
                        if (operation == 1)
                        {
                            mTimings.AddMilliseconds("포함 하위 시간: 정밀화 타일 블러·기울기", mNativeTimingTotals[operation, 2], details);
                            mTimings.AddMilliseconds("포함 하위 시간: 정밀화 GPU 점수 계산", mNativeTimingTotals[operation, 3], details);
                            mTimings.AddMilliseconds("포함 하위 시간: 정밀화 GPU→CPU 결과 전송", mNativeTimingTotals[operation, 4], details);
                        }
                    }
                    mTimings.AddMilliseconds("포함 하위 시간: 정밀화 " + phase + " 입력 검사·버퍼 준비", mNativeTimingTotals[operation, 5], details);
                    mTimings.AddMilliseconds("포함 하위 시간: 정밀화 " + phase + " CPU 동기화 대기", mNativeTimingTotals[operation, 6], details);
                    mTimings.AddMilliseconds("포함 하위 시간: 정밀화 " + phase + " 네이티브 전체", mNativeTimingTotals[operation, 7], details);
                }
                if (!string.IsNullOrEmpty(mTimingReadReason))
                    mTimings.AddMilliseconds("정밀화 세부 계측 안내", 0,
                        "진단 안내(처리시간 아님); 검색 결과에 영향 없음; " + mTimingReadReason);
            }

            private void Disable(string reason, bool error)
            {
                mDisabled = true; mUploadedGray = null;
                reason = (reason ?? string.Empty).Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ');
                mResult.GpuRefinementFallbackReason = reason;
                if (!error) return;
                mResult.GpuFallbackReason = string.IsNullOrEmpty(mResult.GpuFallbackReason)
                    ? reason : mResult.GpuFallbackReason + "; " + reason;
                mOwner.mCudaRefinementBackend?.Dispose(); mOwner.mCudaRefinementBackend = null;
            }

            public void Dispose()
            {
                if (mDisposed) return;
                mDisposed = true; mUploadedGray = null;
                mFeatureOffsets.Clear(); mUniqueFeatures.Clear();
                string details = TimingText("상위 정밀화·최종 채점에 이미 포함됨(합산 제외); 장치={0}; GPU 정밀화 실행={1}; CPU 정밀화 사유={2}",
                    mDeviceName, mResult.GpuRefinementUsed, string.IsNullOrEmpty(mResult.GpuRefinementFallbackReason) ? "없음" : mResult.GpuRefinementFallbackReason);
                details += "; 영상 전송 방식=" + TransferMode;
                mTimings.AddMilliseconds("포함 하위 시간: GPU 정밀화 초기화", TimingMilliseconds(mInitializeTicks),
                    details + "; 장치 컨텍스트=" + (mContextReused ? "재사용" : mAttempted ? "신규 또는 미지원" : "요청 없음"));
                mTimings.AddMilliseconds("포함 하위 시간: GPU 정밀화 영상 업로드·준비", TimingMilliseconds(mUploadTicks),
                    details + TimingText("; 준비 단계={0}; 실제 영상 전송 픽셀={1}; 전체 전송 기준 픽셀={2}; 동일 단계 재사용={3}; 전체 전송 단계={4}; 타일 전송 단계={5}; 타일 전송량은 필터 여백 포함; 타일 픽셀 준비·전송 시간은 배치 채점에 포함",
                        mUploads, mUploadedPixels, mPreparedGrayPixels, mImageReuses, mFullImages, mSparseImages));
                mTimings.AddMilliseconds("포함 하위 시간: GPU 정밀화 특징 묶음 준비", TimingMilliseconds(mPackTicks), details);
                mTimings.AddMilliseconds("포함 하위 시간: GPU 정밀화 타일·채점·회수", TimingMilliseconds(mScoreTicks),
                    details + TimingText("; 완료 배치={0}; 채점 위치={1}; 새 기울기 타일={2}; 타일=32x32; 필요한 영상 타일 선택·전송·대기·결과 확인 포함", mBatches, mQueries, mCreatedTiles));
                AppendNativeTimings();
            }
        }

        /// <summary>기존 ABI 1 DLL에 정밀화 확장이 없어도 초기 검색 GPU는 계속 사용할 수 있습니다.</summary>
        private sealed class CudaRefinementBackend : IDisposable
        {
            private const int ErrorCapacity = 1024;
            private IntPtr mLibrary, mContext;
            private DestroyDelegate mDestroy;
            private UploadDelegate mUpload;
            private ScoreDelegate mScore;
            private BeginSparseDelegate mBeginSparse;
            private ScoreSparseDelegate mScoreSparse;
            private TimingsDelegate mReadTimings;
            private readonly StringBuilder mError = new StringBuilder(ErrorCapacity);
            private readonly StringBuilder mTimingError = new StringBuilder(ErrorCapacity);
            public bool Supported { get; private set; }
            public bool SparseSupported { get { return mBeginSparse != null && mScoreSparse != null; } }
            public string DeviceName { get; private set; }

            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            private delegate int VersionDelegate();
            [UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
            private delegate int CreateDelegate(out IntPtr context, [Out] StringBuilder deviceName, int deviceCapacity,
                [Out] StringBuilder error, int errorCapacity);
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            private delegate void DestroyDelegate(IntPtr context);
            [UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
            private delegate int UploadDelegate(IntPtr context, IntPtr gray, int width, int height, int stride,
                [Out] StringBuilder error, int errorCapacity);
            [UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
            private delegate int ScoreDelegate(IntPtr context, [In] double[] features, int featureCount,
                [In] double[] centersXY, [In] int[] offsets, [In] int[] counts, int queryCount,
                [Out] double[] scores, out int newTiles, [Out] StringBuilder error, int errorCapacity);
            [UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
            private delegate int BeginSparseDelegate(IntPtr context, int width, int height,
                [Out] StringBuilder error, int errorCapacity);
            [UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
            private delegate int ScoreSparseDelegate(IntPtr context, IntPtr gray, int stride,
                [In] double[] features, int featureCount, [In] double[] centersXY,
                [In] int[] offsets, [In] int[] counts, int queryCount, [Out] double[] scores,
                out int newTiles, out long uploadedPixels, [Out] StringBuilder error, int errorCapacity);
            [UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
            private delegate int TimingsDelegate(IntPtr context, [Out] double[] values, int valueCount,
                [Out] StringBuilder error, int errorCapacity);

            [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr LoadLibraryEx(string fileName, IntPtr file, uint flags);
            [DllImport("kernel32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr GetProcAddress(IntPtr module, string procedureName);
            [DllImport("kernel32.dll", SetLastError = true)]
            [return: MarshalAs(UnmanagedType.Bool)]
            private static extern bool FreeLibrary(IntPtr module);

            public CudaRefinementBackend()
            {
                try
                {
                    if (IntPtr.Size != 8) throw new NotSupportedException("GPU 정밀화는 64비트 프로그램에서 사용할 수 있습니다.");
                    string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Drv.OpenCv.Cuda.Native.dll");
                    if (!File.Exists(path)) throw new FileNotFoundException("실행 폴더에 CUDA 네이티브 DLL이 없습니다.");
                    mLibrary = LoadLibraryEx(path, IntPtr.Zero, 0x00000100 | 0x00001000);
                    if (mLibrary == IntPtr.Zero) throw new Win32Exception(Marshal.GetLastWin32Error());
                    VersionDelegate version = OptionalEntry<VersionDelegate>("mf_cuda_abi_version");
                    if (version == null || version() != 1) throw new InvalidOperationException("CUDA 모듈 연결 규격이 다릅니다.");
                    CreateDelegate create = OptionalEntry<CreateDelegate>("mf_cuda_refine_create");
                    mDestroy = OptionalEntry<DestroyDelegate>("mf_cuda_refine_destroy");
                    mUpload = OptionalEntry<UploadDelegate>("mf_cuda_refine_upload_gray");
                    mScore = OptionalEntry<ScoreDelegate>("mf_cuda_refine_score");
                    // 선택 확장이 없는 기존 DLL도 전체 영상 전송 경로로 사용할 수 있습니다.
                    mBeginSparse = OptionalEntry<BeginSparseDelegate>("mf_cuda_refine_begin_sparse_gray");
                    mScoreSparse = OptionalEntry<ScoreSparseDelegate>("mf_cuda_refine_score_sparse_gray");
                    mReadTimings = OptionalEntry<TimingsDelegate>("mf_cuda_refine_last_timings");
                    Supported = create != null && mDestroy != null && mUpload != null && mScore != null;
                    if (!Supported) return;
                    var device = new StringBuilder(256);
                    Check(create(out mContext, device, device.Capacity, mError, ErrorCapacity));
                    if (mContext == IntPtr.Zero) throw new InvalidOperationException("GPU 정밀화 연결이 생성되지 않았습니다.");
                    DeviceName = device.ToString();
                }
                catch { Dispose(); throw; }
            }

            private T OptionalEntry<T>(string name) where T : class
            {
                IntPtr address = GetProcAddress(mLibrary, name);
                return address == IntPtr.Zero ? null : (T)(object)Marshal.GetDelegateForFunctionPointer(address, typeof(T));
            }

            private void Check(int status)
            {
                if (status != 0) throw new InvalidOperationException(mError.Length == 0 ? "CUDA 오류 코드 " + status : mError.ToString());
            }

            public void UploadGray(IntPtr gray, int width, int height, int stride)
            {
                mError.Clear();
                Check(mUpload(mContext, gray, width, height, stride, mError, ErrorCapacity));
            }

            public void Score(double[] features, int featureCount, double[] centersXY,
                int[] offsets, int[] counts, int queryCount, double[] scores, out int newTiles)
            {
                mError.Clear();
                Check(mScore(mContext, features, featureCount, centersXY, offsets, counts, queryCount,
                    scores, out newTiles, mError, ErrorCapacity));
            }

            public void BeginSparseGray(int width, int height)
            {
                if (!SparseSupported) throw new NotSupportedException("현재 CUDA DLL은 영상 타일 전송을 지원하지 않습니다.");
                mError.Clear();
                Check(mBeginSparse(mContext, width, height, mError, ErrorCapacity));
            }

            public void ScoreSparseGray(IntPtr gray, int stride, double[] features, int featureCount,
                double[] centersXY, int[] offsets, int[] counts, int queryCount,
                double[] scores, out int newTiles, out long uploadedPixels)
            {
                if (!SparseSupported) throw new NotSupportedException("현재 CUDA DLL은 영상 타일 전송을 지원하지 않습니다.");
                mError.Clear();
                Check(mScoreSparse(mContext, gray, stride, features, featureCount, centersXY,
                    offsets, counts, queryCount, scores, out newTiles, out uploadedPixels, mError, ErrorCapacity));
            }

            public bool TryReadTimings(double[] values, out string reason)
            {
                reason = string.Empty;
                if (mReadTimings == null)
                {
                    reason = "현재 CUDA DLL은 전송·계산·대기의 세부 계측을 지원하지 않습니다.";
                    return false;
                }
                try
                {
                    mTimingError.Clear();
                    int status = mReadTimings(mContext, values, values.Length, mTimingError, ErrorCapacity);
                    if (status == 0) return true;
                    reason = mTimingError.Length == 0 ? "CUDA 세부 계측 조회 오류 코드 " + status : mTimingError.ToString();
                }
                catch (Exception error) { reason = "CUDA 세부 계측 조회 실패: " + error.Message; }
                reason = reason.Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ');
                return false;
            }

            ~CudaRefinementBackend() { Release(); }
            private void Release()
            {
                IntPtr context = mContext; mContext = IntPtr.Zero;
                try { if (context != IntPtr.Zero && mDestroy != null) mDestroy(context); }
                catch { /* 장치 해제 오류가 CPU 처리와 프로그램 종료를 막지 않도록 합니다. */ }
                IntPtr library = mLibrary; mLibrary = IntPtr.Zero;
                if (library != IntPtr.Zero) FreeLibrary(library);
            }
            public void Dispose() { Release(); GC.SuppressFinalize(this); }
        }
    }
}
