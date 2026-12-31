using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Drv.OpenCv
{
    public sealed partial class cModelFinder
    {
        // 검색 잠금 안에서만 사용하며 모델 학습 데이터와 독립적으로 장치 버퍼를 재사용합니다.
        private CudaCoarseBackend mCudaCoarseBackend;

        /// <summary>
        /// GPU를 요청한 검색에서만 생성합니다. 실패한 배치부터 CPU로 이어갈 수 있게 실패 사유를 보관합니다.
        /// 취소와 검색 시간 제한은 GPU 호출 전후에 확인하며 CPU 전환으로 숨기지 않습니다.
        /// </summary>
        private sealed class CudaCoarseRun : IDisposable
        {
            public const int MaximumBatchSize = 4096;
            private const int MaximumFeatures = 256;
            private const long MaximumGradientPixels = 8388608;
            private readonly cModelFinder mOwner;
            private readonly cModelFinderRunResult mResult;
            private readonly ModelFinderTimingRecorder mTimings;
            private readonly Action mBudget;
            private readonly double[] mPackedFeatures = new double[MaximumFeatures * 4];
            private long mInitializeTicks, mGradientTicks, mFeatureTicks, mBatchTicks;
            private long mPreparedPoses, mBatchAttempts, mCompletedBatches, mScoredPositions;
            private long mFeatureCacheHits, mFeatureUploads;
            private int mFeatureCount;
            private bool mDisposed, mContextReused, mFeatureCacheSupportKnown, mFeatureCacheSupported;
            public bool IsAvailable { get; private set; }

            public CudaCoarseRun(cModelFinder owner, GradientMap map, int offsetX, int offsetY,
                cModelFinderRunResult result, ModelFinderTimingRecorder timings, Action budget)
            {
                mOwner = owner; mResult = result; mTimings = timings; mBudget = budget;
                mResult.GpuRequested = true;
                mBudget();
                long started = Stopwatch.GetTimestamp();
                try
                {
                    // 큰 원본 영상으로 바로 검색하는 예외적인 경우에는 GPU 메모리를 무제한 확보하지 않습니다.
                    long pixels = map == null ? 0 : (long)map.Width * map.Height;
                    if (map == null || map.Width <= 0 || map.Height <= 0 || pixels > MaximumGradientPixels
                        || map.X == null || map.Y == null || map.X.LongLength != pixels || map.Y.LongLength != pixels)
                        throw new InvalidOperationException("GPU 초기 채점 영상 크기 또는 기울기 배열이 지원 범위를 벗어났습니다.");
                    mContextReused = mOwner.mCudaCoarseBackend != null;
                    if (mOwner.mCudaCoarseBackend == null) mOwner.mCudaCoarseBackend = new CudaCoarseBackend();
                    mResult.GpuDeviceName = mOwner.mCudaCoarseBackend.DeviceName;
                    mFeatureCacheSupported = mOwner.mCudaCoarseBackend.FeatureCacheSupported;
                    mFeatureCacheSupportKnown = true;
                    IsAvailable = true;
                }
                catch (Exception error) { Disable("GPU 초기화", error); }
                finally { mInitializeTicks += Stopwatch.GetTimestamp() - started; }
                CheckInitializationBudget();
                if (!IsAvailable) return;

                started = Stopwatch.GetTimestamp();
                try { mOwner.mCudaCoarseBackend.UploadGradient(map, offsetX, offsetY); }
                catch (Exception error) { Disable("GPU 기울기 전송", error); }
                finally { mGradientTicks += Stopwatch.GetTimestamp() - started; }
                CheckInitializationBudget();
            }

            private void CheckInitializationBudget()
            {
                // 생성자가 시간 제한으로 끝나면 using에 진입하지 못하므로 여기서 측정 내역을 남깁니다.
                try { mBudget(); }
                catch { Dispose(); throw; }
            }

            public bool Prepare(PyramidFeature[] features)
            {
                if (!IsAvailable || mDisposed) return false;
                mBudget();
                long started = Stopwatch.GetTimestamp();
                try
                {
                    if (features == null || features.Length == 0 || features.Length > MaximumFeatures)
                        throw new InvalidOperationException("GPU가 지원하는 특징 개수를 벗어났습니다.");
                    for (int i = 0; i < features.Length; i++)
                    {
                        PyramidFeature feature = features[i];
                        if (!Finite(feature.X) || !Finite(feature.Y) || !Finite(feature.Gx) || !Finite(feature.Gy))
                            throw new InvalidOperationException("GPU 특징 좌표에 유효하지 않은 값이 있습니다.");
                        int index = i * 4;
                        mPackedFeatures[index] = feature.X; mPackedFeatures[index + 1] = feature.Y;
                        mPackedFeatures[index + 2] = feature.Gx; mPackedFeatures[index + 3] = feature.Gy;
                    }
                    bool cacheHit = mOwner.mCudaCoarseBackend.PrepareFeatures(mPackedFeatures, features.Length);
                    if (cacheHit) mFeatureCacheHits++;
                    else mFeatureUploads++;
                    mFeatureCount = features.Length;
                    mPreparedPoses++;
                }
                catch (Exception error) { Disable("GPU 특징 전송", error); }
                finally { mFeatureTicks += Stopwatch.GetTimestamp() - started; }
                mBudget();
                return IsAvailable;
            }

            public bool Score(int[] xy, int positionCount, int proposalCount, double proposalCutoff,
                double fullCutoff, double retainedCutoff, double[] scores, int[] statuses)
            {
                if (!IsAvailable || mDisposed) return false;
                mBudget();
                long started = Stopwatch.GetTimestamp();
                mBatchAttempts++;
                try
                {
                    if (positionCount <= 0 || positionCount > MaximumBatchSize || xy == null
                        || xy.Length < positionCount * 2 || scores == null || scores.Length < positionCount
                        || statuses == null || statuses.Length < positionCount
                        || proposalCount <= 0 || proposalCount > mFeatureCount)
                        throw new InvalidOperationException("GPU 채점 배치의 크기가 올바르지 않습니다.");
                    if (!Finite(proposalCutoff) || proposalCutoff < 0 || proposalCutoff > 1
                        || !Finite(fullCutoff) || fullCutoff < 0 || fullCutoff > 1
                        || !Finite(retainedCutoff) || retainedCutoff < -1 || retainedCutoff > 1)
                        throw new InvalidOperationException("GPU 채점 기준이 올바르지 않습니다.");

                    mOwner.mCudaCoarseBackend.Score(xy, positionCount, proposalCount, proposalCutoff,
                        fullCutoff, retainedCutoff, scores, statuses);
                    // 손상되거나 다른 ABI에서 받은 결과를 일부만 적용하지 않고 배치 전체를 CPU로 전환합니다.
                    for (int i = 0; i < positionCount; i++)
                    {
                        if (statuses[i] < 0 || statuses[i] > 3 || !Finite(scores[i])
                            || (scores[i] != -1 && (scores[i] < 0 || scores[i] > 1))
                            || (statuses[i] == 0 && scores[i] < 0))
                            throw new InvalidOperationException("GPU 채점 결과 형식이 올바르지 않습니다.");
                    }
                    mCompletedBatches++; mScoredPositions += positionCount;
                    mResult.GpuUsed = true;
                    mResult.GpuCoarseUsed = true;
                }
                catch (Exception error) { Disable("GPU 배치 채점", error); }
                finally { mBatchTicks += Stopwatch.GetTimestamp() - started; }
                mBudget();
                return IsAvailable;
            }

            private void Disable(string operation, Exception error)
            {
                IsAvailable = false;
                // 장치 실패 뒤 같은 검색에서 다시 초기화하지 않습니다. 정상 완료한 앞선 GPU 배치는 표시로 남깁니다.
                mResult.GpuFallbackReason = operation + " 실패: " + OneLine(error.Message);
                mOwner.mCudaCoarseBackend?.Dispose();
                mOwner.mCudaCoarseBackend = null;
            }

            private static string OneLine(string value)
            {
                return (value ?? string.Empty).Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ');
            }

            public void Dispose()
            {
                if (mDisposed) return;
                mDisposed = true; IsAvailable = false;
                string details = TimingText("상위 초기 후보 탐색에 이미 포함됨(합산 제외); 요청=GPU; 실제={0}; 장치={1}; CPU 전환 사유={2}",
                    mResult.GpuUsed ? "GPU+CPU(초기 채점 GPU)" : "CPU", OneLine(mResult.GpuDeviceName),
                    string.IsNullOrEmpty(mResult.GpuFallbackReason) ? "없음" : mResult.GpuFallbackReason);
                mTimings.AddMilliseconds("포함 하위 시간: GPU 초기화", TimingMilliseconds(mInitializeTicks),
                    details + "; 장치 컨텍스트=" + (mContextReused ? "재사용" : "신규"));
                mTimings.AddMilliseconds("포함 하위 시간: GPU 기울기 전송", TimingMilliseconds(mGradientTicks), details);
                mTimings.AddMilliseconds("포함 하위 시간: GPU 특징 준비·전송", TimingMilliseconds(mFeatureTicks),
                    details + TimingText("; 준비 자세={0}; 재학습=없음; 특징 캐시={1}; 캐시 적중={2}; 새 전송={3}; 성공한 준비 기준",
                        mPreparedPoses, !mFeatureCacheSupportKnown ? "확인 불가" :
                            (mFeatureCacheSupported ? "지원" : "미지원(기존 DLL 경로)"), mFeatureCacheHits, mFeatureUploads));
                mTimings.AddMilliseconds("포함 하위 시간: GPU 배치 채점·결과 회수", TimingMilliseconds(mBatchTicks),
                    details + TimingText("; 배치 시도={0}; 완료={1}; 채점 위치={2}; 전송·대기·결과 형식 확인 포함; GPU 통과 후보는 CPU 재채점",
                        mBatchAttempts, mCompletedBatches, mScoredPositions));
            }
        }

        /// <summary>
        /// 선택형 CUDA 모듈의 명시적 수명 관리입니다. 실행 파일 폴더의 모듈만 읽고 CPU 검색은 로더도 호출하지 않습니다.
        /// </summary>
        private sealed class CudaCoarseBackend : IDisposable
        {
            private const string ModuleName = "Drv.OpenCv.Cuda.Native.dll";
            private const int ErrorCapacity = 1024;
            private IntPtr mLibrary, mContext;
            private DestroyDelegate mDestroy;
            private UploadGradientDelegate mUpload;
            private PrepareFeaturesDelegate mPrepare;
            private PrepareFeaturesCachedDelegate mPrepareCached;
            private ScoreDelegate mScore;
            private readonly StringBuilder mError = new StringBuilder(ErrorCapacity);
            public string DeviceName { get; private set; }
            public bool FeatureCacheSupported { get { return mPrepareCached != null; } }

            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            private delegate int VersionDelegate();
            [UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
            private delegate int CreateDelegate(out IntPtr context, [Out] StringBuilder deviceName, int deviceCapacity,
                [Out] StringBuilder error, int errorCapacity);
            [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
            private delegate void DestroyDelegate(IntPtr context);
            [UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
            private delegate int UploadGradientDelegate(IntPtr context, [In] float[] gx, [In] float[] gy,
                int width, int height, int offsetX, int offsetY, [Out] StringBuilder error, int errorCapacity);
            [UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
            private delegate int PrepareFeaturesDelegate(IntPtr context, [In] double[] xyGxGy, int featureCount,
                [Out] StringBuilder error, int errorCapacity);
            [UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
            private delegate int PrepareFeaturesCachedDelegate(IntPtr context, [In] double[] xyGxGy, int featureCount,
                out int cacheHit, [Out] StringBuilder error, int errorCapacity);
            [UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
            private delegate int ScoreDelegate(IntPtr context, [In] int[] xy, int positionCount, int proposalCount,
                double proposalCutoff, double fullCutoff, double retainedCutoff,
                [Out] double[] scores, [Out] int[] statuses, [Out] StringBuilder error, int errorCapacity);

            [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern IntPtr LoadLibraryEx(string fileName, IntPtr file, uint flags);
            [DllImport("kernel32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
            private static extern IntPtr GetProcAddress(IntPtr module, string procedureName);
            [DllImport("kernel32.dll", SetLastError = true)]
            [return: MarshalAs(UnmanagedType.Bool)]
            private static extern bool FreeLibrary(IntPtr module);

            public CudaCoarseBackend()
            {
                try
                {
                    if (IntPtr.Size != 8) throw new PlatformNotSupportedException("GPU 검색은 64비트 프로그램에서 사용할 수 있습니다.");
                    string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ModuleName);
                    if (!File.Exists(path)) throw new FileNotFoundException("실행 폴더에 " + ModuleName + "이 없습니다. CUDA 모듈 빌드·배포가 필요합니다.");
                    // 작업 폴더나 PATH의 같은 이름 DLL을 잘못 읽지 않도록 검색 범위를 제한합니다.
                    mLibrary = LoadLibraryEx(path, IntPtr.Zero, 0x00000100 | 0x00001000);
                    if (mLibrary == IntPtr.Zero)
                    {
                        int code = Marshal.GetLastWin32Error();
                        throw new Win32Exception(code, "CUDA 모듈을 불러오지 못했습니다. "
                            + new Win32Exception(code).Message + " (코드 " + code + ")");
                    }
                    VersionDelegate version = Entry<VersionDelegate>("mf_cuda_abi_version");
                    if (version() != 1) throw new InvalidOperationException("CUDA 모듈의 연결 규격 버전이 다릅니다.");
                    CreateDelegate create = Entry<CreateDelegate>("mf_cuda_create");
                    mDestroy = Entry<DestroyDelegate>("mf_cuda_destroy");
                    mUpload = Entry<UploadGradientDelegate>("mf_cuda_upload_gradient");
                    mPrepare = Entry<PrepareFeaturesDelegate>("mf_cuda_prepare_features");
                    // ABI 1의 선택 확장만 확인하므로 구 DLL에 함수가 없어도 기존 GPU 경로를 유지합니다.
                    mPrepareCached = OptionalEntry<PrepareFeaturesCachedDelegate>("mf_cuda_prepare_features_cached");
                    mScore = Entry<ScoreDelegate>("mf_cuda_score");
                    var device = new StringBuilder(256);
                    mError.Clear();
                    Check(create(out mContext, device, device.Capacity, mError, ErrorCapacity));
                    if (mContext == IntPtr.Zero) throw new InvalidOperationException("CUDA 모듈이 장치 연결을 반환하지 않았습니다.");
                    DeviceName = device.ToString();
                }
                catch { Dispose(); throw; }
            }

            private T Entry<T>(string name) where T : class
            {
                IntPtr address = GetProcAddress(mLibrary, name);
                if (address == IntPtr.Zero) throw new EntryPointNotFoundException("CUDA 모듈 연결 함수가 없습니다: " + name);
                return (T)(object)Marshal.GetDelegateForFunctionPointer(address, typeof(T));
            }

            private void Check(int status)
            {
                if (status != 0) throw new InvalidOperationException(mError.Length == 0
                    ? "CUDA 오류 코드 " + status : mError.ToString());
            }

            private T OptionalEntry<T>(string name) where T : class
            {
                IntPtr address = GetProcAddress(mLibrary, name);
                return address == IntPtr.Zero ? null : (T)(object)Marshal.GetDelegateForFunctionPointer(address, typeof(T));
            }

            public void UploadGradient(GradientMap map, int offsetX, int offsetY)
            {
                mError.Clear();
                Check(mUpload(mContext, map.X, map.Y, map.Width, map.Height, offsetX, offsetY, mError, ErrorCapacity));
            }

            public bool PrepareFeatures(double[] features, int count)
            {
                mError.Clear();
                if (mPrepareCached == null)
                {
                    Check(mPrepare(mContext, features, count, mError, ErrorCapacity));
                    return false;
                }
                int cacheHit;
                Check(mPrepareCached(mContext, features, count, out cacheHit, mError, ErrorCapacity));
                if (cacheHit != 0 && cacheHit != 1)
                    throw new InvalidOperationException("GPU 특징 캐시 결과 형식이 올바르지 않습니다.");
                return cacheHit == 1;
            }

            public void Score(int[] xy, int count, int proposalCount, double proposalCutoff, double fullCutoff,
                double retainedCutoff, double[] scores, int[] statuses)
            {
                mError.Clear();
                Check(mScore(mContext, xy, count, proposalCount, proposalCutoff, fullCutoff, retainedCutoff,
                    scores, statuses, mError, ErrorCapacity));
            }

            ~CudaCoarseBackend() { Release(); }

            private void Release()
            {
                IntPtr context = mContext; mContext = IntPtr.Zero;
                try { if (context != IntPtr.Zero && mDestroy != null) mDestroy(context); }
                catch { /* 장치 오류가 프로그램 종료와 CPU 전환을 막지 않도록 합니다. */ }
                IntPtr library = mLibrary; mLibrary = IntPtr.Zero;
                if (library != IntPtr.Zero) FreeLibrary(library);
            }

            public void Dispose()
            {
                Release();
                GC.SuppressFinalize(this);
            }
        }
    }
}
