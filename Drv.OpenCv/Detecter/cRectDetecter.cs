using System;
using System.Linq;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace Drv.OpenCv
{
    public class cRectDetecter
    {
        public Point2f ROICenter { get; set; }
        public Rect ROI { get; set; }

        public double ROIAngle { get; set; }

        public cRectDetecter()
        {
        }


        public void SetROI(System.Drawing.Rectangle pRect, System.Drawing.PointF pCenter )
        {
            //ROILocation = new Point2f(pRect.X, pRect.Y);
            ROICenter = new Point2f(pCenter.X, pCenter.Y);
            ROI = new Rect(pRect.X, pRect.Y, pRect.Width, pRect.Height);
        }

        public void Run(System.Drawing.Bitmap pBmp, out System.Drawing.Bitmap pOverlay)
        {
            DateTime startTime = DateTime.Now;

            pOverlay = new System.Drawing.Bitmap(pBmp.Width, pBmp.Height);
            cLineDetecter lineDetecter = new cLineDetecter();

            lineDetecter.ROICenter = ROICenter;
            lineDetecter.ROI = ROI;
            lineDetecter.ROIAngle = ROIAngle;

            cLinePoints[] pts = lineDetecter.Run(pBmp);
         
            if (pts != null && pts.Length > 0)
            {
                cLinePoints line1_1 = pts.OrderByDescending(p => p.LineLength).First();
                pts = RemoveOverlap(line1_1, pts, 5);

                cLinePoints line1_2 = cCvUtil.NearestAngleLine(line1_1.LineAngleP1, pts);
                pts = RemoveOverlap(line1_2, pts, 5);

                cLinePoints line2_1 = cCvUtil.NearestAngleLine(90 + line1_1.LineAngleP1, pts);
                pts = RemoveOverlap(line2_1, pts, 5);

                cLinePoints line2_2 = cCvUtil.NearestAngleLine(90 + line1_1.LineAngleP1, pts);
                pts = RemoveOverlap(line2_2, pts, 5);

                System.Diagnostics.Debug.WriteLine(pts.Length);

                Point2d crossPt1 = cCvUtil.GetCrossPoint(new Point(line1_1.P1.X, line1_1.P1.Y), new Point(line1_1.P2.X, line1_1.P2.Y), new Point(line2_1.P1.X, line2_1.P1.Y), new Point(line2_1.P2.X, line2_1.P2.Y));
                Point2d crossPt2 = cCvUtil.GetCrossPoint(new Point(line1_1.P1.X, line1_1.P1.Y), new Point(line1_1.P2.X, line1_1.P2.Y), new Point(line2_2.P1.X, line2_2.P1.Y), new Point(line2_2.P2.X, line2_2.P2.Y));
                Point2d crossPt3 = cCvUtil.GetCrossPoint(new Point(line1_2.P1.X, line1_2.P1.Y), new Point(line1_2.P2.X, line1_2.P2.Y), new Point(line2_1.P1.X, line2_1.P1.Y), new Point(line2_1.P2.X, line2_1.P2.Y));
                Point2d crossPt4 = cCvUtil.GetCrossPoint(new Point(line1_2.P1.X, line1_2.P1.Y), new Point(line1_2.P2.X, line1_2.P2.Y), new Point(line2_2.P1.X, line2_2.P1.Y), new Point(line2_2.P2.X, line2_2.P2.Y));
               
                Mat result = new Mat(new Size(pBmp.Width, pBmp.Height), MatType.CV_8UC4);
                DrawCross(result, crossPt1, line1_1.LineAngleP1);
                DrawCross(result, crossPt2, line1_1.LineAngleP1);
                DrawCross(result, crossPt3, line1_2.LineAngleP1);
                DrawCross(result, crossPt4, line1_2.LineAngleP1);


                result.Line(new Point(crossPt1.X, crossPt1.Y), new Point(crossPt4.X, crossPt4.Y), Scalar.Red, 2);
                result.Line(new Point(crossPt2.X, crossPt2.Y), new Point(crossPt3.X, crossPt3.Y), Scalar.Red, 2);

                result.Line(new Point(line1_1.P1.X, line1_1.P1.Y), new Point(line1_1.P2.X, line1_1.P2.Y), Scalar.Red, 2);
                result.Line(new Point(line1_2.P1.X, line1_2.P1.Y), new Point(line1_2.P2.X, line1_2.P2.Y), Scalar.Red, 2);
                result.Line(new Point(line2_1.P1.X, line2_1.P1.Y), new Point(line2_1.P2.X, line2_1.P2.Y), Scalar.Red, 2);
                result.Line(new Point(line2_2.P1.X, line2_2.P1.Y), new Point(line2_2.P2.X, line2_2.P2.Y), Scalar.Red, 2);

                Point2d rectCenter = cCvUtil.GetCrossPoint(crossPt1, crossPt4, crossPt2, crossPt3);

               // DrawCross(result, rectCenter, line1_1.LineAngleP1);


                int textY = 30;

                double processingTime = (DateTime.Now - startTime).TotalMilliseconds;
                double Angle1 = cCvUtil.GetAngle(crossPt2.X, crossPt2.Y, crossPt3.X, crossPt3.Y);
                double Angle2 = cCvUtil.GetAngle(crossPt2.X, crossPt2.Y, crossPt3.X, crossPt3.Y);
                double l1 = cCvUtil.Ruler(crossPt1.X, crossPt1.Y, crossPt4.X, crossPt4.Y);
                double l2 = cCvUtil.Ruler(crossPt2.X, crossPt2.Y, crossPt3.X, crossPt3.Y);

                //  DrawCross(result, rectCenter, Angle2 - Angle1);
                DrawCross(result, rectCenter, line1_1.LineAngleP1);
                
                Cv2.PutText(result, $"TIME: {processingTime}ms", new Point(10, textY), HersheyFonts.Italic, 1, Scalar.Yellow, 2); textY += 30;
                Cv2.PutText(result, $"CENTER: {rectCenter.X:0.000}, {rectCenter.Y:0.000}", new Point(10, textY), HersheyFonts.Italic, 1, Scalar.Yellow, 2); textY += 30;
                Cv2.PutText(result, $"L1: {l1:0.000}", new Point(10, textY), HersheyFonts.Italic, 1, Scalar.Yellow, 2); textY += 30;
                Cv2.PutText(result, $"L2: {l2:0.000}", new Point(10, textY), HersheyFonts.Italic, 1, Scalar.Yellow, 2); textY += 30;


                
                pOverlay = BitmapConverter.ToBitmap(result);
            }

        }

        private void DrawCross(Mat pTarget, Point2d pPt, double pAngle)
        {
            int lenght = 30;
            Point2d hLine1 = new Point2d(pPt.X - lenght / 2, pPt.Y);
            Point2d hLine2 = new Point2d(pPt.X + lenght / 2, pPt.Y);
            Point2d vLine1 = new Point2d(pPt.X, pPt.Y - lenght / 2);
            Point2d vLine2 = new Point2d(pPt.X, pPt.Y + lenght / 2);

            hLine1 = cCvUtil.Rotate(pAngle * Math.PI / 180, hLine1.X, hLine1.Y, pPt.X, pPt.Y);
            hLine2 = cCvUtil.Rotate(pAngle * Math.PI / 180, hLine2.X, hLine2.Y, pPt.X, pPt.Y);
            vLine1 = cCvUtil.Rotate(pAngle * Math.PI / 180, vLine1.X, vLine1.Y, pPt.X, pPt.Y);
            vLine2 = cCvUtil.Rotate(pAngle * Math.PI / 180, vLine2.X, vLine2.Y, pPt.X, pPt.Y);

            pTarget.Line(new Point(hLine1.X, hLine1.Y), new Point(hLine2.X, hLine2.Y), Scalar.Yellow, 2);
            pTarget.Line(new Point(vLine1.X, vLine1.Y), new Point(vLine2.X, vLine2.Y), Scalar.Yellow, 2);

        }


        cLinePoints[] RemoveOverlap(cLinePoints pStandard, cLinePoints[] pSrc, double pDistance)
        {
            // 기울기 계산
            double m = (pStandard.P2.Y - pStandard.P1.Y) / (pStandard.P2.X - pStandard.P1.X);

            if(pStandard.P2.X == pStandard.P1.X) m= pStandard.P2.Y - pStandard.P1.Y;
//           
// y절편 계산
            double b = pStandard.P1.Y - m * pStandard.P1.X;


            //if(m == 0)
            //{
            //    pSrc.Where(p =>cCvUtil.GetDisTanceLineToPoint(new Point2d(p.P1.X, p.P1.Y), m, b) > 5|| cCvUtil.GetDisTanceLineToPoint(new Point2d(p.P2.X, p.P2.Y), m, b) > 5).ToArray();
            //}

            return pSrc.Where(p => 
            cCvUtil.GetDisTanceLineToPoint(new Point2d(p.P1.X, p.P1.Y),m,b) > pDistance
            || cCvUtil.GetDisTanceLineToPoint(new Point2d(p.P2.X, p.P2.Y), m, b) > pDistance).ToArray();

            // && cCvUtil.GetDisTanceLineToPoint(new Point2d(p.P2.X, p.P2.Y), m, b)
            //return pSrc.Where(p => cCvUtil.GetDisTanceLineToPoint cCvUtil.CheckOverlapLine(
            //     new Point(pStandard.P1.X, pStandard.P1.Y),
            //     new Point(pStandard.P2.X, pStandard.P2.Y),
            //    ,
            //     new Point(p.P2.X, p.P2.Y), pDistance) == false).ToArray();
        }

    }
}
