using System;


namespace ImageDisplayPlus
{
    public class cTriangle
    {
          public static double GetHypotenuse(double pA, double pB)
          {
              return Math.Sqrt(pA * pA + pB * pB);
          }

        /// <summary>
        /// 삼각형 빗변 얻기
        /// </summary>
        /// <param name="pA"></param>
        /// <returns></returns>
          public static double GetHypotenuse(double pA)
          {
              return GetHypotenuse(pA, pA);
          }

        /// <summary>
        ///     삼각형 3면의 길이로 각도 얻기
        /// </summary>
        /// <param name="pA">선분 a</param>
        /// <param name="pB">선분 b</param>
        /// <param name="pC">선분 c</param>
        /// <returns>[0] = B-C,[1] = A-B,[2] = C-A</returns>
        public static double[] GetAngleBy3Length(double pA, double pB, double pC)
        {
            var angles = new double[3];

            angles[0] = (Math.Pow(pB, 2) + Math.Pow(pC, 2) - Math.Pow(pA, 2))/(2*pB*pC);
            angles[1] = (Math.Pow(pA, 2) + Math.Pow(pC, 2) - Math.Pow(pB, 2))/(2*pA*pC);
            angles[2] = (Math.Pow(pA, 2) + Math.Pow(pB, 2) - Math.Pow(pC, 2))/(2*pA*pB);

            angles[0] = Math.Acos(angles[0])*180/Math.PI;
            angles[1] = Math.Acos(angles[1])*180/Math.PI;
            angles[2] = Math.Acos(angles[2])*180/Math.PI;

            return angles;
        }

        public static double[] GetAngleBy3Point(sPointD pA, sPointD pB, sPointD pC)
        {
            return GetAngleBy3Length(cCalculate.Ruler(pA, pB), cCalculate.Ruler(pB, pC), cCalculate.Ruler(pC, pA));
        }
    }
}