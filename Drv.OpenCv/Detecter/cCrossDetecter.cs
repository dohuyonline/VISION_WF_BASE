using System;
using System.Collections.Generic;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using ProjectCommon.Points;

namespace Drv.OpenCv
{
    public class cCrossDetecter
    {
        public Point2f ROICenter { get; set; }
        public Rect ROI { get; set; }

        public double ROIAngle { get; set; }

        public cCrossDetecter()
        {
        }


        public void SetROI(System.Drawing.Rectangle pRect, System.Drawing.PointF pCenter )
        {
            //ROILocation = new Point2f(pRect.X, pRect.Y);
            ROICenter = new Point2f(pCenter.X, pCenter.Y);
            ROI = new Rect(pRect.X, pRect.Y, pRect.Width, pRect.Height);
        }

        public sPoint2D Run(System.Drawing.Bitmap pBmp, out System.Drawing.Bitmap pOverlay)
        {
            DateTime startTime = DateTime.Now;
            pOverlay = new System.Drawing.Bitmap(pBmp.Width, pBmp.Height);

            try
            {

                Mat src = BitmapConverter.ToMat(pBmp);

                if(src.Depth() != MatType.CV_8U || src.Channels() != 1)
                {
                 
                    Cv2.CvtColor(src, src, ColorConversionCodes.BGR2GRAY);


                }
                Cv2.ImShow("result", src);


                List <Point> pointsY = new List<Point>();
                int excludeCountY = Convert.ToInt32( pBmp.Height * 0.05D);
                pointsY.AddRange(cCvUtil.GetCenterPixels(src, excludeCountY, pBmp.Height - excludeCountY, 40));
             
                List<Point> pointsX = new List<Point>();
                int excludeCountX = Convert.ToInt32(pBmp.Width * 0.05D);
                pointsX.AddRange(cCvUtil.GetCenterPixels(src, excludeCountX, pBmp.Width - excludeCountX, 40, false));
              

                Mat result = new Mat(new Size(src.Width, src.Height), MatType.CV_8UC4);


                int usePointCount = 10;

                List<Point> pointsYY = new List<Point>();
                List<Point> pointsXX = new List<Point>();

                pointsYY.AddRange(pointsY.GetRange(10, usePointCount));
                pointsYY.AddRange(pointsY.GetRange(pointsY.Count - usePointCount, usePointCount));

                pointsXX.AddRange(pointsX.GetRange(10, usePointCount));
                pointsXX.AddRange(pointsX.GetRange(pointsX.Count - usePointCount, usePointCount));

                Point pt1;
                Point pt2;

                Line2D lineY = Cv2.FitLine(pointsYY, DistanceTypes.L2, 0, 0.01, 0.01);
                Line2D lineX = Cv2.FitLine(pointsXX, DistanceTypes.L2, 0, 0.01, 0.01);

                lineY.FitSize(src.Width, src.Height, out pt1, out pt2);
                // Cv2.Line(result, pt1, pt2, new Scalar(0, 255, 0), 2);
                double m = lineY.Vy / lineY.Vx;
                double b = lineY.Y1 - m * lineY.X1;
                pointsYY = cCvUtil.FilterPoints(pointsY, m, b, 15);

                lineX.FitSize(src.Width, src.Height, out pt1, out pt2);
                //Cv2.Line(result, pt1, pt2, new Scalar(0, 255, 0), 2);
                m = lineX.Vy / lineX.Vx;
                b = lineX.Y1 - m * lineX.X1;
                pointsXX = cCvUtil.FilterPoints(pointsX, m, b, 15);


                for (int i = 0; i < pointsXX.Count; i++) Cv2.Circle(result, pointsXX[i], 1, Scalar.Red, -1);
                for (int i = 0; i < pointsYY.Count; i++) Cv2.Circle(result, pointsYY[i], 1, Scalar.Red, -1);


                Line2D line = Cv2.FitLine(pointsYY, DistanceTypes.L2, 0, 0.01, 0.01);
                line.FitSize(src.Width, src.Height, out pt1, out pt2);
                Cv2.Line(result, pt1, pt2, new Scalar(255, 0, 0), 2);

                //double m = line.Vy / line.Vx;
                //double b = line.Y1 - m * line.X1;
                //double y1 = 100;
                //double x1 = (y1 - b) / m;
                //double y2 = pBmp.Height - 100;
                //double x2 = (y2 - b) / m;
                //Cv2.Line(result,new Point( x1,y1),new Point( x2,y2), new Scalar(0, 0, 255), 2);

                Point pt3;
                Point pt4;
                Line2D line2 = Cv2.FitLine(pointsXX, DistanceTypes.L2, 0, 0.01, 0.01);
                line2.FitSize(src.Width, src.Height, out pt3, out pt4);
                Cv2.Line(result, pt3, pt4, new Scalar(255, 0, 0), 2);

                double processingTime = (DateTime.Now - startTime).TotalMilliseconds;
                Point2d centerPoint = cCvUtil.GetCrossPoint(pt1, pt2, pt3, pt4);
                double xAngle = cCvUtil.GetAngle(pt3.X, pt3.Y, pt4.X, pt4.Y);
                double yAngle = cCvUtil.GetAngle(pt1.X, pt1.Y, pt2.X, pt2.Y);

                double anglecheck = yAngle - xAngle;

                int textY = 30;

                Cv2.PutText(result, $"TIME: {processingTime}ms", new Point(10, textY), HersheyFonts.Italic,1, Scalar.Yellow,2); textY += 30;
                Cv2.PutText(result, $"CENTER: {centerPoint.X:0.000}, {centerPoint.Y:0.000}", new Point(10, textY), HersheyFonts.Italic, 1, Scalar.Yellow, 2); textY += 30;
                Cv2.PutText(result, $"ANGLE X: {xAngle:0.000}", new Point(10, textY), HersheyFonts.Italic, 1, Scalar.Yellow, 2); textY += 30;
                Cv2.PutText(result, $"ANGLE Y: {yAngle:0.000}", new Point(10, textY), HersheyFonts.Italic, 1, Scalar.Yellow, 2); textY += 30;
                Cv2.PutText(result, $"ANGLE Y - X: {yAngle - xAngle:0.000}", new Point(10, textY), HersheyFonts.Italic, 1, Scalar.Yellow, 2); textY += 30;

                //m = line2.Vy / line2.Vx;
                //b = line2.Y1 - m * line2.X1;
                //x1 = 100;
                //y1 = m * x1 + b;
                //x2 = pBmp.Width - 100;
                //y2 = m * x2 + b;
                //Cv2.Line(result, new Point(x1, y1), new Point(x2, y2), new Scalar(255, 0, 0), 2);
                //Cv2.ImShow("result", result);
                //result.ToBitmap(pOverlay);

                pOverlay = BitmapConverter.ToBitmap(result);
                src.Dispose();
                result.Dispose();
                return new sPoint2D(0, 0);
            }
            catch (Exception ex) { return new sPoint2D(); }
        }

    }
}
