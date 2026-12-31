using System;
using System.Collections.Generic;
using System.Linq;
using OpenCvSharp;

namespace Drv.OpenCv
{
    public class cCvUtil
    {
        

        //public void GetEquationofLine(Point2d pA, Point2d pB, )
        //{
        //    double x1 = pA.X;
        //    double y1 = pA.Y;
        //    double x2 = pB.X;
        //    double y2 = pB.Y;

        //    // 직선 방정식 구하기
        //    if (pA.X == pB.X && pA.Y == pB.Y) // 수직선의 경우
        //    {
        //        return;
        //    }
        //    else
        //    {
        //        // 기울기 계산
        //        double m = (y2 - y1) / (x2 - x1);

        //        // y절편 계산
        //        double b = y1 - m * x1;

        //        // 기울기-절편 형태 출력
        //        Console.WriteLine($"기울기-절편 형태: y = {m}x + {b}");

        //        // 일반형 방정식 구하기
        //        double A = y1 - y2;
        //        double B = x2 - x1;
        //        double C = x1 * y2 - x2 * y1;

        //        Console.WriteLine($"일반형 방정식: {A}x + {B}y + {C} = 0");
        //    }
        //}
        public static Tuple<double, double> FindLineLeastSquares(List<Point2d> points)
        {
            // 최소 제곱법을 사용하여 직선의 기울기(m)와 y절편(b) 구하기
            double sumX = 0, sumY = 0, sumXY = 0, sumX2 = 0;

            int n = points.Count;

            foreach (var point in points)
            {
                sumX += point.X;
                sumY += point.Y;
                sumXY += point.X * point.Y;
                sumX2 += point.X * point.X;
            }

            // 기울기 (m) 계산
            double m = (n * sumXY - sumX * sumY) / (n * sumX2 - sumX * sumX);

            // y 절편 (b) 계산
            double b = (sumY - m * sumX) / n;

            // 결과 출력
            Console.WriteLine($"직선 방정식: y = {m:F2}x + {b:F2}");

            return new Tuple<double, double>(m, b);
        }

        public static Point[] GetCenterPixels(Mat src, int pStart, int pEnd, int pThreshold, bool pYDir = true)
        {
            DateTime startTime = DateTime.Now;
            List<Point> points = new List<Point>();
            int distance = 1;

            for (int i = pStart; i < pEnd; i += distance)
            {
                try
                {
                    if (pYDir == true  && i + distance > src.Height) break;
                    if (pYDir == false && i + distance > src.Width) break;
                  
                   
                    int width = pYDir? src.Width : 1;
                    int height = pYDir ? 1 : src.Height; ;

                    int srcOffsetX = pYDir ? 0 : i;
                    int srcOffsetY = pYDir ? i : 0;

                    // 그레이 레벨 가중 중심 계산
                    double totalIntensity = 0;
                    double weightedSumX = 0;
                    double weightedSumY = 0;

                    for (int y = 0; y < height; y++)
                    {
                        for (int x = 0; x < width; x++)
                        {
                            byte intensity = src.At<byte>(y + srcOffsetY, x + srcOffsetX);
                            if (intensity >= pThreshold)
                            {
                                totalIntensity += intensity;
                                weightedSumX += x * intensity;
                                weightedSumY += y * intensity;
                            }
                        }
                    }

                    if (totalIntensity > 0)
                    {
                        double centerX = weightedSumX / totalIntensity + (pYDir ? 0 : i);
                        double centerY = weightedSumY / totalIntensity + (pYDir ? i : 0);

                        points.Add(new Point(centerX, centerY));
                    }
                }
                catch (Exception e) { return new Point[0]; }
            }
           // System.Diagnostics.Debug.WriteLine((DateTime.Now - startTime).TotalMilliseconds);
            return points.ToArray();
        }

        public static List<Point> FilterPoints(List<Point> points, double slope, double intercept, double maxDistance)
        {
            List<Point> result = new List<Point>();

            foreach (var point in points)
            {
                // 직선에서 점까지의 거리 계산
                double distance = Math.Abs(slope * point.X - point.Y + intercept) / Math.Sqrt(slope * slope + 1);

                // 일정 거리 이상인 점만 결과에 추가
                if (distance < maxDistance)
                {
                    result.Add(point);
                }
                else
                {
                    // System.Diagnostics.Debug.WriteLine(distance);
                }
            }

            return result;
        }

        public static double GetDisTanceLineToPoint(Point2d point, double slope, double intercept)
        {

            double distance = Math.Abs(slope * point.X - point.Y + intercept) / Math.Sqrt(slope * slope + 1);

            return distance;
        }


        public static Point2d Rotate(double pRadian, Point2d pPoint, Point2d pAncher)
        {
           

            //pPoint.Sub(pAncher);

            pPoint.X -= pAncher.X;
            pPoint.Y -= pAncher.Y;

            Point2d val = new Point2d(pPoint.X * Math.Cos(pRadian) + -pPoint.Y * Math.Sin(pRadian), pPoint.X * Math.Sin(pRadian) + pPoint.Y * Math.Cos(pRadian));

            // 기준점 더하기
            // val.Add(pAncher);

            val.X += pAncher.X;
            val.Y += pAncher.Y;
            return val;
        }

        public static Point2d Rotate(double pRadian, double pOintX, double pOintY, double pAncherX, double pAncherY)
        {
            var point = new Point2d(pOintX, pOintY);
            var ancher = new Point2d(pAncherX, pAncherY);

            return Rotate(pRadian, point, ancher);

        }

        public static double Ruler(double pAx, double pAy, double pBx, double pBy)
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

        public static Point2d GetCrossPoint(Point2d line1Pt1, Point2d line1Pt2, Point2d line2Pt1, Point2d line2Pt2)
        {
            // 선 1의 기울기와 y절편 계산
            double dx1 = line1Pt2.X - line1Pt1.X;
            double dy1 = line1Pt2.Y - line1Pt1.Y;
            bool isVertical1 = dx1 == 0; // 선 1이 수직인지 확인
            double m1 = isVertical1 ? 0 : dy1 / dx1; // 기울기
            double b1 = isVertical1 ? 0 : line1Pt1.Y - m1 * line1Pt1.X; // y절편

            // 선 2의 기울기와 y절편 계산
            double dx2 = line2Pt2.X - line2Pt1.X;
            double dy2 = line2Pt2.Y - line2Pt1.Y;
            bool isVertical2 = dx2 == 0; // 선 2가 수직인지 확인
            double m2 = isVertical2 ? 0 : dy2 / dx2; // 기울기
            double b2 = isVertical2 ? 0 : line2Pt1.Y - m2 * line2Pt1.X; // y절편

            // 둘 다 수직선인 경우
            if (isVertical1 && isVertical2)
            {
                if (line1Pt1.X == line2Pt1.X)
                    return new Point2d();
                else
                    return new Point2d();
            }

            // 둘 다 수평선인 경우
            if (!isVertical1 && !isVertical2 && m1 == 0 && m2 == 0)
            {
                if (line1Pt1.Y == line2Pt1.Y)
                    return new Point2d();
                else
                    return new Point2d();
            }

            // 선 1이 수직선인 경우
            if (isVertical1)
            {
                double x = line1Pt1.X;
                double y = m2 * x + b2;
                return new Point2d(x, y);
            }

            // 선 2가 수직선인 경우
            if (isVertical2)
            {
                double x = line2Pt1.X;
                double y = m1 * x + b1;
                return new Point2d(x, y);
            }

            // 평행한 경우
            if (m1 == m2)
                return new Point2d();

            // 일반적인 경우: 두 선의 교점 계산
            double xIntersect = (b2 - b1) / (m1 - m2);
            double yIntersect = m1 * xIntersect + b1;
            return new Point2d(xIntersect, yIntersect);
        }

        public static cLinePoints NearestAngleLine(double pAngle, cLinePoints[] pSrc)
        {
            var angleIn = pSrc.Select(p =>
            {
                double angledifferenceP1 = Math.Abs(p.LineAngleP1 - pAngle);
                double angledifferenceP2 = Math.Abs(p.LineAngleP2 - pAngle);

                double angledifferenceMin = Math.Min(angledifferenceP1, angledifferenceP2);
                return new { angledifferenceP1, angledifferenceP2, angledifferenceMin, p };

            }).Where(x => x.angledifferenceMin < 0.2);

            if (angleIn.Count() == 0) return new cLinePoints();
            cLinePoints line = angleIn.OrderBy(p => p.angledifferenceMin).ThenByDescending(p => p.p.LineLength).FirstOrDefault().p;

            return line;
        }


        // 두 선분의 겹침 여부 확인 함수
        public static bool CheckOverlapLine(Point2d l1Start, Point2d l1End, Point2d l2Start, Point2d l2End,
                                 double maxDistance)
        {
            // 두 선분의 끝점 간 최소 거리 계산
            double minDistance = Math.Min(
                Math.Min(DistancePointToSegment(l1Start, l1End, l2Start), DistancePointToSegment(l1Start, l1End, l2End)),
                Math.Min(DistancePointToSegment(l2Start, l2End, l1Start), DistancePointToSegment(l2Start, l2End, l1End))
            );

            // 최소 거리가 허용치 이하면 겹침으로 간주
            return minDistance <= maxDistance;
        }

        public static double DistancePointToSegment(Point2d segStart, Point2d segEnd, Point2d point)
        {
            double dx = segEnd.X - segStart.X;
            double dy = segEnd.Y - segStart.Y;

            if (dx == 0 && dy == 0) // 선분이 하나의 점으로 축소된 경우
                return Math.Sqrt(Math.Pow(point.X - segStart.X, 2) + Math.Pow(point.Y - segStart.Y, 2));

            double t = ((point.X - segStart.X) * dx + (point.Y - segStart.Y) * dy) / (dx * dx + dy * dy);

            if (t < 0) t = 0; // 선분의 시작점
            else if (t > 1) t = 1; // 선분의 끝점

            double nearestX = segStart.X + t * dx;
            double nearestY = segStart.Y + t * dy;

            return Math.Sqrt(Math.Pow(point.X - nearestX, 2) + Math.Pow(point.Y - nearestY, 2));
        }
    }
}
