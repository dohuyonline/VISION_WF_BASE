using System;
using System.Drawing;


namespace ImageDisplayPlus
{
    public class cCalculate
    {
        public static double CutAngle(double pAngle)
        {
            if (pAngle > 360) pAngle %= 360;
            if (pAngle < -360) pAngle %= 360;

            if (pAngle > 180) pAngle = -(360 - pAngle);
            if (pAngle < -180) pAngle = 360 + pAngle;

            return pAngle;
        }


        /// <summary>
        ///     범위 내의 각도를 계산
        /// </summary>
        /// <param name="pDegree">연산할 각도값</param>
        /// <param name="pRange">최소값에서 사용할 수 있는 범위</param>
        /// <param name="pMinValue">각도범위의 최소값</param>
        /// <returns></returns>
        public static double InnerDegree(double pDegree, double pRange = 360, double pMinValue = 0)
        {
            while (pMinValue > pDegree) pDegree += pRange;
            while (pMinValue + pRange <= pDegree) pDegree -= pRange;
            return pDegree;
        }

        /// <summary>
        ///     범위 내의 각도를 계산
        /// </summary>
        /// <param name="pDegree">연산할 각도값</param>
        /// <param name="pRange">최소값에서 사용할 수 있는 범위</param>
        /// <param name="pMinValue">각도범위의 최소값</param>
        public static void InnerDegree(ref double pDegree, double pRange = 360, double pMinValue = 0)
        {
            while (pMinValue > pDegree) pDegree += pRange;
            while (pMinValue + pRange <= pDegree) pDegree -= pRange;
        }

        /// <summary>
        ///     Radian값을 Degree값으로 변환
        /// </summary>
        /// <param name="pRadian"></param>
        /// <returns></returns>
        public static double GetDegree(double pRadian)
        {
            return pRadian * 180 / Math.PI;
        }

        /// <summary>
        ///     Degree값을 Radian값으로 변환
        /// </summary>
        /// <param name="pDegree"></param>
        /// <returns></returns>
        public static double GetRadian(double pDegree)
        {
            return pDegree * Math.PI / 180;
        }

        /// <summary>
        ///     대각선 길이
        /// </summary>
        /// <param name="a">가로</param>
        /// <param name="b">세로</param>
        /// <returns></returns>
        public static double PythagoreanTheorem(double pWidth, double pHeight)
        {
            return Math.Sqrt(pWidth * pWidth + pHeight * pHeight);
        }

        /// <summary>
        ///     가장 근접한 포인트 찾기
        /// </summary>
        /// <param name="pOst"></param>
        /// <param name="pOints"></param>
        /// <returns></returns>
        public static sPointD NearestPoint(sPointD pOst, sPointD[] pOints)
        {
            double len, len2;
            sPointD nearPoint;

            len = cCalculate.Ruler(pOst, pOints[0]);
            nearPoint = pOints[0];

            foreach (var p in pOints)
            {
                len2 = cCalculate.Ruler(pOst, p);

                if (len > len2)
                {
                    len = len2;
                    nearPoint = p;
                }
            }

            return nearPoint;
        }


        /// <summary>
        /// 두 점사이의 중점을 구하는 메서드
        /// </summary>
        /// <param name="x1"></param>
        /// <param name="x2"></param>
        /// <returns></returns>
        public static sPointD GetMidpoint(sPointD x1, sPointD x2) //
        {
            return new sPointD((x1.X + x2.X) / 2, (x1.Y + x2.Y) / 2);
        }
        /// <summary>
        /// 두 점의 벡터를 구해서 그 벡터의 1/n 지점을 구하는 메서드 
        /// </summary>
        /// <param name="x1"></param>
        /// <param name="x2"></param>
        /// <param name="i"></param>
        /// <returns></returns>
        public static sPointD GetNdivedPoint(sPointD x1, sPointD x2, int i) //
        {
            sPointD vector = new sPointD(x2.X - x1.X, x2.Y - x1.Y);
            return new sPointD(x1.X + (int)(vector.X / i), x1.Y + (int)(vector.Y / i));
        }

        /// <summary>
        /// 포인트들의 중심점을 구하는 메서드
        /// </summary>
        /// <param name="pPointArray"></param>
        /// <returns></returns>
        public static sPointD GetMidpointOfPoints(sPointD[] pPointArray)
        {
            //Point temp;
            sPointD[] temp = new sPointD[pPointArray.Length - 1];
            int i = 2;

            temp[0] = GetMidpoint(pPointArray[0], pPointArray[1]); //첨엔 1/2

            while (i < pPointArray.Length) //중점을 찾아가는 과정에서의 좌표값들을 얻기
            {
                temp[i - 1] = GetNdivedPoint(temp[i - 2], pPointArray[i], ++i); //담엔 1/n
            }
            return temp[temp.Length - 1];
        }

        public static bool GetLineIntersection(sPointD p1, sPointD p2, sPointD p3, sPointD p4, out sPointD intersection)
        {
            intersection = new sPointD();

            double A1 = p2.Y - p1.Y;
            double B1 = p1.X - p2.X;
            double C1 = A1 * p1.X + B1 * p1.Y;

            double A2 = p4.Y - p3.Y;
            double B2 = p3.X - p4.X;
            double C2 = A2 * p3.X + B2 * p3.Y;

            double det = A1 * B2 - A2 * B1;

            if (Math.Abs(det) < 1e-6) // 평행
                return false;

            intersection.X = (B2 * C1 - B1 * C2) / det;
            intersection.Y = (A1 * C2 - A2 * C1) / det;
            return true;
        }

        #region # Protractor #

        /// <summary>
        ///     A에서 B로 향하는 선분의 각도
        /// </summary>
        /// <param name="pA"></param>
        /// <param name="pB"></param>
        /// <returns></returns>
        public static double GetAngle(Point pA, Point pB)
        {
            return cCalculate.Protractor(pA.X, pA.Y, pB.X, pB.Y);
        }

        /// <summary>
        ///     A에서 B로 향하는 선분의 각도
        /// </summary>
        /// <param name="pA"></param>
        /// <param name="pB"></param>
        /// <returns></returns>
        public static double GetAngle(sPointD pA, sPointD pB)
        {
            return cCalculate.Protractor(pA.X, pA.Y, pB.X, pB.Y);
        }

        /// <summary>
        ///     A에서 B로 향하는 선분의 각도
        /// </summary>
        /// <returns></returns>
        public static double GetAngle(double pX1, double pY1, double pX2, double pY2)
        {
            return cCalculate.Protractor(pX1, pY1, pX2, pY2);
        }

        /// <summary>
        ///     A에서 B로 향하는 선분의 각도
        /// </summary>
        /// <param name="pA"></param>
        /// <param name="pB"></param>
        /// <returns></returns>
        public static double Protractor(Point pA, Point pB)
        {
            return cCalculate.Protractor(pA.X, pA.Y, pB.X, pB.Y);
        }

        /// <summary>
        ///     A에서 B로 향하는 선분의 각도
        /// </summary>
        /// <param name="pA"></param>
        /// <param name="pB"></param>
        /// <returns></returns>
        public static double Protractor(sPointD pA, sPointD pB)
        {
            return cCalculate.Protractor(pA.X, pA.Y, pB.X, pB.Y);
        }

        /// <summary>
        ///     A에서 B로 향하는 선분의 각도
        /// </summary>
        /// <returns></returns>
        public static double Protractor(double pAx, double pAy, double pBx, double pBy)
        {
            double width, hieght, angle;

            hieght = pBy - pAy;
            width = pBx - pAx;
            angle = cCalculate.GetDegree(Math.Atan(hieght / width));

            //if (width < 0) angle += 180;
            //while (angle < 0)
            //{
            //    angle += 360;
            //    angle %= 360;
            //}

            return angle;
        }

        #endregion # Protractor #

        #region # Ruler #

        /// <summary>
        ///     점A와 점B 사이의 길이.
        /// </summary>
        public static double Ruler(double pA, double pB)
        {
            return Math.Abs(pB - pA);
        }

        /// <summary>
        ///     점A와 점B 사이의 길이.
        /// </summary>
        public static double Ruler(Point pA, Point pB)
        {
            return cCalculate.PythagoreanTheorem(cCalculate.Ruler(pA.X, pB.X), cCalculate.Ruler(pA.Y, pB.Y));
        }

        /// <summary>
        ///     점A와 점B 사이의 길이.
        /// </summary>
        public static double Ruler(sPointD pA, sPointD pB)
        {
            return cCalculate.PythagoreanTheorem(cCalculate.Ruler(pA.X, pB.X), cCalculate.Ruler(pA.Y, pB.Y));
        }

        /// <summary>
        ///     점A와 점B 사이의 길이.
        /// </summary>
        public static double Ruler(double pAx, double pAy, double pBx, double pBy)
        {
            return cCalculate.PythagoreanTheorem(cCalculate.Ruler(pAx, pBx), cCalculate.Ruler(pAy, pBy));
        }

        #endregion # Ruler #

        #region # Rotate #

        /// <summary>
        ///     point를 degree만큼 회전한 위치
        ///     각도는 시계방향으로 플러스
        /// </summary>
        public static sPointD Rotate(double pRadian, sPointD pOint)
        {
            var val = new sPointD
            {
                X = pOint.X * Math.Cos(pRadian) + -pOint.Y * Math.Sin(pRadian),
                Y = pOint.X * Math.Sin(pRadian) + pOint.Y * Math.Cos(pRadian)
            };

            return val;
        }

        /// <summary>
        ///     point를 degree만큼 회전한 위치
        ///     각도는 시계방향으로 플러스
        /// </summary>
        public static sPointD Rotate(double pRadian, double pOintX, double pOintY)
        {
            var val = new sPointD
            {
                X = pOintX * Math.Cos(pRadian) + -pOintY * Math.Sin(pRadian),
                Y = pOintX * Math.Sin(pRadian) + pOintY * Math.Cos(pRadian)
            };

            return val;
        }

        /// <summary>
        ///     point를 ancher기준으로 degree만큼 회전한 위치
        ///     각도는 시계방향으로 플러스
        /// </summary>
        public static sPointD Rotate(double pRadian, sPointD pPoint, sPointD pAncher)
        {
            var val = new sPointD();

            pPoint.Sub(pAncher);

            // 영점기준으로 회전
            val.X = pPoint.X * Math.Cos(pRadian) + -pPoint.Y * Math.Sin(pRadian);
            val.Y = pPoint.X * Math.Sin(pRadian) + pPoint.Y * Math.Cos(pRadian);

            // 기준점 더하기
            val.Add(pAncher);

            return val;
        }

        ///// <summary>
        /////     point를 ancher기준으로 degree만큼 회전한 위치
        /////     각도는 시계방향으로 플러스
        ///// </summary>
        //public static PointF Rotate(double pRadian, PointF pOint, PointF pAncher)
        //{
        //    var val = Rotate(pRadian, new sPointD(pOint.X, pOint.Y), new sPointD(pAncher.X, pAncher.Y));

        //    return new PointF(val.X,val.Y);
        //}

        /// <summary>
        ///     point를 ancher기준으로 degree만큼 회전한 위치
        ///     각도는 시계방향으로 플러스
        /// </summary>
        public static sPointD Rotate(double pRadian, double pOintX, double pOintY, double pAncherX, double pAncherY)
        {
            var point = new sPointD(pOintX, pOintY);
            var ancher = new sPointD(pAncherX, pAncherY);

            return Rotate(pRadian, point, ancher);

        }

        /// <summary>
        ///     radian각도로 length만큼 진행한 위치
        ///     각도는 시계방향으로 플러스
        /// </summary>
        public static sPointD Rotate(double pRadian, double pLength)
        {
            var val = new sPointD
            {
                X = pLength * Math.Cos(pRadian),
                Y = pLength * Math.Sin(pRadian)
            };

            return val;
        }

        /// <summary>
        ///     ancher기준으로 radian각도로 length만큼 진행한 위치
        ///     각도는 시계방향으로 플러스
        /// </summary>
        public static sPointD Rotate(double pRadian, double pLength, double pAncherX, double pAncherY)
        {
            var val = new sPointD
            {
                X = pLength * Math.Cos(pRadian),
                Y = pLength * Math.Sin(pRadian)
            };

            // 기준점 더하기
            val.Add(pAncherX, pAncherY);

            return val;
        }

        #endregion # Rotate #

        #region # Than.. #

        /// <summary>
        ///     가장 큰값을 반환
        /// </summary>
        public static double ThanBig(double pA, double pB)
        {
            if (pA > pB) return pA;
            return pB;
        }

        /// <summary>
        ///     가장 큰값을 반환
        /// </summary>
        public static int ThanBig(int pA, int pB)
        {
            if (pA > pB) return pA;
            return pB;
        }

        /// <summary>
        ///     가장 큰값을 반환
        /// </summary>
        public static double ThanBig(params double[] pAram)
        {
            double max = 0;

            for (var i = 0; i < pAram.Length; i++) if (pAram[i] > max) max = pAram[i];
            return max;
        }

        /// <summary>
        ///     가장 큰값을 반환
        /// </summary>
        public static int ThanBig(params int[] pAram)
        {
            var max = 0;
            for (var i = 0; i < pAram.Length; i++) if (pAram[i] > max) max = pAram[i];
            return max;
        }

        /// <summary>
        ///     가장 작은값을 반환
        /// </summary>
        public static double ThanSmall(double pA, double pB)
        {
            if (pA < pB) return pA;
            return pB;
        }

        /// <summary>
        ///     가장 작은값을 반환
        /// </summary>
        public static int ThanSmall(int pA, int pB)
        {
            if (pA < pB) return pA;
            return pB;
        }

        /// <summary>
        ///     가장 작은값을 반환
        /// </summary>
        public static double ThanSmall(params double[] pAram)
        {
            var min = pAram[0];

            for (var i = 0; i < pAram.Length; i++) if (pAram[i] < min) min = pAram[i];

            return min;
        }

        /// <summary>
        ///     가장 작은값을 반환
        /// </summary>
        public static int ThanSmall(params int[] pAram)
        {
            var min = pAram[0];

            for (var i = 0; i < pAram.Length; i++) if (pAram[i] < min) min = pAram[i];

            return min;
        }

        #endregion # Than.. #

        #region # Limit #

        /// <summary>
        ///     value값을 max와 min사이의 값으로나타냄.
        ///     값이 범위 밖이면 max 또는 min.
        /// </summary>
        /// <param name="pValue"></param>
        /// <param name="pMax"></param>
        /// <param name="pMin"></param>
        /// <returns></returns>
        public static double Limit(double pValue, double pMax, double pMin)
        {
            if (pValue < pMin) return pMin;
            if (pValue > pMax) return pMax;
            return pValue;
        }

        /// <summary>
        ///     value값을 max와 min사이의 값으로나타냄.
        ///     값이 범위 밖이면 max 또는 min.
        /// </summary>
        /// <param name="pValue"></param>
        /// <param name="pMax"></param>
        /// <param name="pMin"></param>
        /// <returns></returns>
        public static float Limit(float pValue, float pMax, float pMin)
        {
            if (pValue < pMin) return pMin;
            if (pValue > pMax) return pMax;
            return pValue;
        }

        /// <summary>
        ///     value값을 max와 min사이의 값으로나타냄.
        ///     값이 범위 밖이면 max 또는 min.
        /// </summary>
        /// <param name="pValue"></param>
        /// <param name="pMax"></param>
        /// <param name="pMin"></param>
        /// <returns></returns>
        public static int Limit(int pValue, int pMax, int pMin)
        {
            if (pValue < pMin) return pMin;
            if (pValue > pMax) return pMax;
            return pValue;
        }

        #endregion # Limit #
    }
}