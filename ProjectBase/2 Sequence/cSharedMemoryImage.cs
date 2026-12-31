using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO.MemoryMappedFiles;
using System.Threading.Tasks;

namespace VisionBase
{
    public class cSharedMemoryImage : IDisposable
    {
        private MemoryMappedFile mMemoryMappedFile;
        private MemoryMappedViewAccessor mAccessor;

        private bool IsInitialized = false;


        public readonly string MapName;
        public readonly int Width;
        public readonly int Height;
        public readonly int TotalSlots;

        private readonly PixelFormat mPixelFormat;

        private int mStride;
        private long mSingleSlotSize;
        private long mTotalMemorySize;



        public cSharedMemoryImage(string pMapName, int pWidth, int pHeight, int pTotalSlots, PixelFormat pFormat)
        {
            MapName = pMapName;


            if (pWidth == 0) pWidth = 10;
            if (pHeight == 0) pHeight = 10;
            if (pTotalSlots == 0) pTotalSlots = 1;
            Width = pWidth;
            Height = pHeight;

            TotalSlots = pTotalSlots;
            mPixelFormat = pFormat;

        }

        /// <summary>
        /// 공유 메모리를 초기화하고 개방합니다.
        /// </summary>
        public void Initialize()
        {
            if (IsInitialized) return;

            try
            {


                using (Bitmap tempBmp = new Bitmap(Width, Height, mPixelFormat))
                {
                    BitmapData data = tempBmp.LockBits(new Rectangle(0, 0, 1, 1), ImageLockMode.ReadOnly, mPixelFormat);
                    mStride = data.Stride;
                    //mSingleSlotSize = (long)mStride * mHeight;

                    mSingleSlotSize = (long)mStride * Height;
                    tempBmp.UnlockBits(data);
                }

                mTotalMemorySize = mSingleSlotSize * TotalSlots;

                // 공유 메모리 생성 (이미 존재하면 오픈)
                mMemoryMappedFile = MemoryMappedFile.CreateOrOpen(MapName, mTotalMemorySize, MemoryMappedFileAccess.ReadWrite);
                mAccessor = mMemoryMappedFile.CreateViewAccessor(0, mTotalMemorySize, MemoryMappedFileAccess.Write);
                IsInitialized = true;
            }
            catch (Exception ex)
            {
                throw new Exception($"공유 메모리 초기화 실패: {ex.Message}");
            }
        }

        public unsafe bool WriteBitmap(int pIndex, Bitmap pBmp)
        {
            if (!IsInitialized)
                throw new InvalidOperationException("Initialize()를 먼저 호출해야 합니다.");

            if (pBmp == null) return false;

            //// 입력받은 이미지와 타겟(공유메모리)의 크기 및 포맷이 일치하는지 검증 (성능과 안전 보장)
            //if (pBmp.Width != mWidth || pBmp.Height != mHeight || pBmp.PixelFormat != mPixelFormat)
            //{
            //    throw new ArgumentException("입력된 비트맵의 규격(크기/포맷)이 공유 메모리 설정과 일치하지 않습니다.");
            //}

            byte* accessorPtr = null;
            try
            {
                long targetOffset = mSingleSlotSize * pIndex;
                mAccessor.SafeMemoryMappedViewHandle.AcquirePointer(ref accessorPtr);

                // 공유 메모리의 목적지 포인터
                byte* destPtr = accessorPtr + targetOffset;

                // 원본 비트맵의 메모리를 락 걸고 포인터 획득
                BitmapData srcData = pBmp.LockBits(
                    new Rectangle(0, 0, Width, Height),
                    ImageLockMode.ReadOnly,
                    mPixelFormat
                );

                try
                {
                    // 원본 비트맵의 시작 주소 포인터
                    byte* srcPtr = (byte*)srcData.Scan0;
                    Buffer.MemoryCopy(srcPtr, destPtr, mSingleSlotSize, mSingleSlotSize);
                }
                finally
                {
                    // 원본 비트맵 락 해제
                    pBmp.UnlockBits(srcData);
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                // 공유 메모리 뷰 포인터 해제
                if (accessorPtr != null)
                {
                    mAccessor.SafeMemoryMappedViewHandle.ReleasePointer();
                }
            }
        }

        /// <summary>
        /// 공유 메모리로부터 데이터를 읽어서 새로운 Bitmap 객체로 만들어 리턴합니다.
        /// </summary>
        public unsafe Bitmap ReadBitmap(int pIndex)
        {
            if (!IsInitialized)
                throw new InvalidOperationException("Initialize()를 먼저 호출해야 합니다.");

            // 1. 빈 비트맵을 먼저 생성 (이 시점엔 메모리 할당만 됨)
            Bitmap destBmp = new Bitmap(Width, Height, mPixelFormat);

            byte* accessorPtr = null;
            try
            {
                long targetOffset = mSingleSlotSize * pIndex;
                mAccessor.SafeMemoryMappedViewHandle.AcquirePointer(ref accessorPtr);
                byte* srcPtr = accessorPtr + targetOffset;

                if (mPixelFormat == PixelFormat.Format8bppIndexed)
                {
                    ColorPalette pal = destBmp.Palette;
                    for (int i = 0; i < 256; i++)
                    {
                        pal.Entries[i] = Color.FromArgb(i, i, i);
                    }
                    destBmp.Palette = pal; // 변경한 팔레트를 다시 비트맵에 덮어써야 적용됩니다.
                }

                // 2. 대상 비트맵의 메모리를 락 걸고 포인터 획득
                BitmapData destData = destBmp.LockBits(
                    new Rectangle(0, 0, Width, Height),
                    ImageLockMode.WriteOnly,
                    mPixelFormat
                );

                try
                {
                    // 3. 고속 메모리 복사 (GDI+ 변환 오버헤드 없음)
                    byte* destPtr = (byte*)destData.Scan0;
                    Buffer.MemoryCopy(srcPtr, destPtr, mSingleSlotSize, mSingleSlotSize);
                }
                finally
                {
                    destBmp.UnlockBits(destData);
                }

                return destBmp; // 완전히 독립된 비트맵 반환
            }
            catch (Exception)
            {
                destBmp?.Dispose();
                return null;
            }
            finally
            {
                if (accessorPtr != null)
                    mAccessor.SafeMemoryMappedViewHandle.ReleasePointer();
            }

        }

        public unsafe Bitmap ReadBitmap(int pIndex, Rectangle pRoi)
        {
            if (!IsInitialized)
                throw new InvalidOperationException("Initialize()를 먼저 호출해야 합니다.");

            // 0. ROI 영역 유효성 검사 및 보정 (원본 크기를 벗어나지 않도록)
            int roiX = Math.Max(0, pRoi.X);
            int roiY = Math.Max(0, pRoi.Y);
            int roiWidth = Math.Min(Width - roiX, pRoi.Width);
            int roiHeight = Math.Min(Height - roiY, pRoi.Height);

            if (roiWidth <= 0 || roiHeight <= 0) return null;

            // 1. 픽셀 포맷별 '1픽셀당 바이트 수' 계산
            int bytesPerPixel = 1;
            if (mPixelFormat == PixelFormat.Format32bppArgb || mPixelFormat == PixelFormat.Format32bppRgb)
            {
                bytesPerPixel = 4;
            }
            else if (mPixelFormat == PixelFormat.Format16bppGrayScale)
            {
                bytesPerPixel = 2;
            }

            // 원본 이미지의 한 행(Row)이 차지하는 실제 바이트 수 (중요!)
            // ※ 만약 공유 메모리에 저장될 때 4바이트 정렬(Padding)이 적용되어 있다면 
            //   mSingleSlotSize / Height 등으로 실제 가로 보폭(Stride)을 계산해 써야 합니다.
            int srcStride = Width * bytesPerPixel;

            // 2. ROI 크기에 딱 맞는 새 빈 비트맵 생성
            Bitmap destBmp = new Bitmap(roiWidth, roiHeight, mPixelFormat);

            byte* accessorPtr = null;
            try
            {
                // 3. 공유 메모리의 해당 슬롯(Index) 시작 주소 계산
                long slotOffset = mSingleSlotSize * pIndex;
                mAccessor.SafeMemoryMappedViewHandle.AcquirePointer(ref accessorPtr);
                byte* slotStartPtr = accessorPtr + slotOffset;

                // 4. [핵심] 공유 메모리 내에서 'ROI의 시작점(X, Y)' 주소 포인터 정밀 계산
                // (Y 시작점 * 원본 한 줄 바이트 수) + (X 시작점 * 1픽셀당 바이트 수)
                byte* roiSrcStartPtr = slotStartPtr + (roiY * srcStride) + (roiX * bytesPerPixel);

                // 5. 8비트 인덱스 이미지일 경우 흑백 팔레트 세팅
                if (mPixelFormat == PixelFormat.Format8bppIndexed)
                {
                    ColorPalette pal = destBmp.Palette;
                    for (int i = 0; i < 256; i++)
                    {
                        pal.Entries[i] = Color.FromArgb(i, i, i);
                    }
                    destBmp.Palette = pal;
                }

                // 6. 대상 비트맵 LockBits 개방
                BitmapData destData = destBmp.LockBits(
                    new Rectangle(0, 0, roiWidth, roiHeight),
                    ImageLockMode.WriteOnly,
                    mPixelFormat
                );

                try
                {
                    unsafe
                    {
                        // 로컬 변수로 스레드 안전하게 캡처하기 위해 상단에 포인터 선언 확인

                        byte* destPtr = (byte*)destData.Scan0;
                        int destStride = destData.Stride; // 새 비트맵의 행당 보폭
                        int bytesToCopyPerRow = roiWidth * bytesPerPixel;

                        byte* baseSrcPtr = roiSrcStartPtr;
                        byte* baseDestPtr = destPtr;

                        ParallelOptions options = new ParallelOptions
                        {
                            MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount - 2)
                        };

                        Parallel.For(0, roiHeight, options, y =>
                        {
                            // 각 스레드가 고유한 y 값을 가지고 독립된 행의 주소를 계산합니다.
                            byte* currentSrcRow = baseSrcPtr + (y * srcStride);
                            byte* currentDestRow = baseDestPtr + (y * destStride);

                            // 메모리 고속 복사 (스레드 안전)
                            Buffer.MemoryCopy(currentSrcRow, currentDestRow, bytesToCopyPerRow, bytesToCopyPerRow);
                        });
                    }

                    //byte* destPtr = (byte*)destData.Scan0;
                    //int destStride = destData.Stride; // 새 비트맵의 행당 보폭

                    //// ROI의 가로 한 줄이 가질 실제 데이터 바이트 크기
                    //int bytesToCopyPerRow = roiWidth * bytesPerPixel;

                    //// 7. [핵심] 통째로 카피하지 않고, ROI 높이만큼 '행(Row) 단위 쪼개기 카피' 진행
                    //for (int y = 0; y < roiHeight; y++)
                    //{
                    //    // 원본 공유메모리에서의 현재 행 주소
                    //    byte* currentSrcRow = roiSrcStartPtr + (y * srcStride);
                    //    // 목적지 비트맵에서의 현재 행 주소
                    //    byte* currentDestRow = destPtr + (y * destStride);

                    //    // 한 줄씩 고속 메모리 복사
                    //    Buffer.MemoryCopy(currentSrcRow, currentDestRow, bytesToCopyPerRow, bytesToCopyPerRow);
                    //}
                }
                finally
                {
                    destBmp.UnlockBits(destData);
                }

                return destBmp; // ROI 크기만큼 크롭된 독립 비트맵 반환
            }
            catch (Exception)
            {
                destBmp?.Dispose();
                return null;
            }
            finally
            {
                if (accessorPtr != null)
                    mAccessor.SafeMemoryMappedViewHandle.ReleasePointer();
            }
        }

        public void Dispose()
        {
            mAccessor?.Dispose();
            mMemoryMappedFile?.Dispose();
            IsInitialized = false;
        }
    }
}
