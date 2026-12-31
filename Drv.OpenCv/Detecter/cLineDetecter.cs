using System;
using System.Linq;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using ProjectCommon.Points;

namespace Drv.OpenCv
{
    public class cLineDetecter
    {
        public Point2f ROICenter { get; set; }
        public Rect ROI { get; set; }

        public double ROIAngle { get; set; }

        public cLineDetecter()
        {
        }


        public void SetROI(System.Drawing.Rectangle pRect, System.Drawing.PointF pCenter )
        {
            //ROILocation = new Point2f(pRect.X, pRect.Y);
            ROICenter = new Point2f(pCenter.X, pCenter.Y);
            ROI = new Rect(pRect.X, pRect.Y, pRect.Width, pRect.Height);
        }


        private Mat ApplyNonMaximumSuppression(Mat grayscaleImage)
        {
            // Sobel 필터를 사용하여 Gradient 계산
            Mat gradX = new Mat();
            Mat gradY = new Mat();
            Cv2.Sobel(grayscaleImage, gradX, MatType.CV_32F, 1, 0, ksize: 3); // X 방향 기울기
            Cv2.Sobel(grayscaleImage, gradY, MatType.CV_32F, 0, 1, ksize: 3); // Y 방향 기울기

            // Gradient Magnitude와 Direction 계산
            Mat magnitude = new Mat();
            Mat angle = new Mat();
            Cv2.CartToPolar(gradX, gradY, magnitude, angle, angleInDegrees: true);

            // NMS 적용
            Mat nmsResult = Mat.Zeros(grayscaleImage.Size(), MatType.CV_8UC1); // 결과 이미지
            for (int y = 1; y < grayscaleImage.Rows - 1; y++)
            {
                for (int x = 1; x < grayscaleImage.Cols - 1; x++)
                {
                    // 현재 픽셀의 기울기 강도와 방향
                    float currentMagnitude = magnitude.At<float>(y, x);
                    float currentAngle = angle.At<float>(y, x);

                    // Gradient 방향 정규화 (0°, 45°, 90°, 135°)
                    currentAngle = currentAngle % 180; // 0~180도로 변환
                    float q = 0, r = 0;

                    // 주변 픽셀의 기울기 강도를 비교
                    if ((currentAngle >= 0 && currentAngle < 22.5) || (currentAngle >= 157.5 && currentAngle <= 180))
                    {
                        q = magnitude.At<float>(y, x + 1);
                        r = magnitude.At<float>(y, x - 1);
                    }
                    else if (currentAngle >= 22.5 && currentAngle < 67.5)
                    {
                        q = magnitude.At<float>(y - 1, x + 1);
                        r = magnitude.At<float>(y + 1, x - 1);
                    }
                    else if (currentAngle >= 67.5 && currentAngle < 112.5)
                    {
                        q = magnitude.At<float>(y - 1, x);
                        r = magnitude.At<float>(y + 1, x);
                    }
                    else if (currentAngle >= 112.5 && currentAngle < 157.5)
                    {
                        q = magnitude.At<float>(y + 1, x + 1);
                        r = magnitude.At<float>(y - 1, x - 1);
                    }

                    // 현재 픽셀이 지역 최대값인지 확인
                    if (currentMagnitude >= q && currentMagnitude >= r)
                    {
                        nmsResult.Set<byte>(y, x, (byte)Math.Min(currentMagnitude, 255));
                    }
                }
            }

            return nmsResult;
        }

        public cLinePoints[] Run(System.Drawing.Bitmap pBmp)
        {
            try
            {
                DateTime startTime = DateTime.Now;
                Mat src = BitmapConverter.ToMat(pBmp);
               // Mat image = new Mat(src.Rows, src.Cols, MatType.CV_8UC1);
                //Cv2.CvtColor(src, image, ColorConversionCodes.BGR2GRAY);

                Point2f center = new Point2f(ROICenter.X, ROICenter.Y); // 중심점
                Mat rotationMatrix = Cv2.GetRotationMatrix2D(center, ROIAngle, 1);
                Mat rotatedImage = new Mat();
                Cv2.WarpAffine(src, rotatedImage, rotationMatrix, src.Size());
                Mat croppedImage = new Mat(rotatedImage,ROI);
                //  Cv2.ImShow("croppedImage", croppedImage);


                // 2. Sobel 필터로 밝기 변화 감지
                Mat gradX = new Mat();
                Mat gradY = new Mat();

                Cv2.Sobel(croppedImage, gradX, MatType.CV_64F, 1, 0, ksize: 3); // X 방향의 변화
                Cv2.Sobel(croppedImage, gradY, MatType.CV_64F, 0, 1, ksize: 3); // Y 방향의 변화
                                                                                //Cv2.ImShow("gradX", gradX);
                                                                                // Cv2.ImShow("gradY", gradY);

                // 그라디언트의 크기 계산
                Mat gradient = new Mat();
                Cv2.Magnitude(gradX, gradY, gradient);
                //Cv2.ImShow("gradient", gradient);

                //Mat gradient = ApplyNonMaximumSuppression(croppedImage);
                //System.Diagnostics.Debug.WriteLine((DateTime.Now - startTime).TotalMilliseconds);
                //Cv2.ImShow("gradient", gradient);

                // 밝기 변화가 큰 영역만 유지
                Mat binary = new Mat();
                Cv2.Threshold(gradient, binary, 50, 255, ThresholdTypes.Binary);
                //Cv2.ImShow("binary", binary);

                Mat lineImage = new Mat(binary.Rows, binary.Cols, MatType.CV_8UC1);
                //Cv2.CvtColor(binary, lineImage, ColorConversionCodes.BGR2GRAY);

                double minVal, maxVal;
                Cv2.MinMaxLoc(binary, out minVal, out maxVal);
                binary.ConvertTo(lineImage, MatType.CV_8UC1, 255.0 / (maxVal - minVal), -minVal * 255.0 / (maxVal - minVal));
                // Mat lineImage = new Mat(binary.Rows, binary.Cols, MatType.CV_8UC1);
                //Cv2.ImShow("lineImage", lineImage);
             
                //int[] histX = new int[lineImage.Cols];
                //for (int x = 0; x < lineImage.Cols; x++)
                //{
                //    histX[x] = 0;
                //    for (int y = 0; y < lineImage.Rows; y++)
                //    {
                //        histX[x] += lineImage.At<byte>(y, x); // x 열의 픽셀 값을 누적
                //    }
                //}
                // Cv2.ImShow("Histogram", lineImage);
                // VisualizeHistogram(histX);

                // 3. 허프 변환으로 라인 찾기
                LineSegmentPoint[] lines = Cv2.HoughLinesP
                    (
                    image        : lineImage,        // 전처리된 바이너리 이미지
                    rho          : 1,             // 거리 해상도 (픽셀 단위)
                    theta        : Math.PI / 180, // 각도 해상도 (라디안 단위)
                    threshold    : 150,           // 교차점 임계값
                                                  //  minLineLength: Math.Min( ROI.Width, ROI.Height),            // 최소 라인 길이
                    minLineLength: 200,
                    maxLineGap   : 10             // 최대 간격
                    );
              
                cLinePoints[] result = new cLinePoints[lines.Length];

                for (int i = 0; i < lines.Length; i++)
                {
                    result[i] = new cLinePoints()
                    {
                        P1 = new ProjectCommon.Points.sPoint2D(lines[i].P1.X + ROI.X, lines[i].P1.Y + ROI.Y),
                        P2 = new ProjectCommon.Points.sPoint2D(lines[i].P2.X + ROI.X, lines[i].P2.Y + ROI.Y)
                    };

                    result[i].P1 = Rotate(ROIAngle * Math.PI / 180, result[i].P1.X, result[i].P1.Y, ROICenter.X, ROICenter.Y);
                    result[i].P2 = Rotate(ROIAngle * Math.PI / 180, result[i].P2.X, result[i].P2.Y, ROICenter.X, ROICenter.Y);


                    result[i].LineLength =  Ruler(result[i].P1.X, result[i].P1.Y, result[i].P2.X, result[i].P2.Y);

                    result[i].LineAngleP1 = GetAngle(result[i].P1.X, result[i].P1.Y, result[i].P2.X, result[i].P2.Y);
                    result[i].LineAngleP2 = GetAngle(result[i].P2.X, result[i].P2.Y, result[i].P1.X, result[i].P1.Y);

                    //bool isY = Math.Abs(result[i].P1.X - result[i].P2.X) < Math.Abs(result[i].P1.Y - result[i].P2.Y);

                    //if(isY && result[i].P1.Y > result[i].P2.Y)
                    //{
                    //    result[i].LineAngleP1 = GetAngle(result[i].P2.X, result[i].P2.Y, result[i].P1.X, result[i].P1.Y);
                    //}
                    //else result[i].LineAngleP1 = GetAngle(result[i].P1.X, result[i].P1.Y, result[i].P2.X, result[i].P2.Y);

                }

              //  System.Diagnostics.Debug.WriteLine((DateTime.Now - startTime).TotalMilliseconds);
                return result;
            }
            catch(Exception ex) {return null; }
        }

        static void VisualizeHistogram(int[] histX)
        {
            int width = histX.Length;
            int height = 400; // 히스토그램 높이

            // 히스토그램 이미지를 생성
            Mat histImage = new Mat(new Size(width, height), MatType.CV_8UC3, Scalar.All(255));

            // 정규화 (0~height 범위로 조정)
            int maxValue = histX.Max();
            double scale = (double)height / maxValue;

            for (int x = 0; x < width; x++)
            {
                int value = (int)(histX[x] * scale);
                Cv2.Line(histImage, new Point(x, height - 1), new Point(x, height - value), Scalar.Black, 1);
            }

            // 히스토그램 창에 표시
            Cv2.ImShow("Histogram", histImage);

            // Cv2.WaitKey(0);
            // Cv2.DestroyAllWindows();
        }
        public sPoint2D Rotate(double pRadian, sPoint2D pPoint, sPoint2D pAncher)
        {
            var val = new sPoint2D();

            //pPoint.Sub(pAncher);

            pPoint.X -= pAncher.X;
            pPoint.Y -= pAncher.Y;

            // 영점기준으로 회전
            val.X = pPoint.X * Math.Cos(pRadian) + -pPoint.Y * Math.Sin(pRadian);
            val.Y = pPoint.X * Math.Sin(pRadian) + pPoint.Y * Math.Cos(pRadian);

            // 기준점 더하기
           // val.Add(pAncher);

            val.X += pAncher.X;
            val.Y += pAncher.Y;
            return val;
        }

        public sPoint2D Rotate(double pRadian, double pOintX, double pOintY, double pAncherX, double pAncherY)
        {
            var point = new sPoint2D(pOintX, pOintY);
            var ancher = new sPoint2D(pAncherX, pAncherY);

            return Rotate(pRadian, point, ancher);

        }

        public double Ruler(double pAx, double pAy, double pBx, double pBy)
        {
            double a = Math.Abs(pBx - pAx);
            double b = Math.Abs(pBy - pAy);

            return Math.Sqrt(a * a + b * b);

        }
        public static double GetAngle(double pAx, double pAy, double pBx, double pBy)
        {
            double dy, dx, angle;

            //dx = Math.Abs( pBx - pAx);
            //dy = Math.Abs( pBy - pAy);

            dx = pBx - pAx;
            dy = pBy - pAy;


            angle = Math.Atan2(dy, dx) * (180 / Math.PI);

           // if (dx < 0) angle += 180;
            //if (dy < 0) angle += 180;
            return angle;
        }

    }
}
