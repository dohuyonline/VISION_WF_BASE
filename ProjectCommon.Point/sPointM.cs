using System;
using System.Text;

namespace ProjectCommon.Points
{

    public struct sPointM
    {
        private readonly int mCount;
        private double mX;
        private double mY;
        private double mZ;
        private double mT;
        private double mA;
        private double mB;
        private double mC;
        private double mD;

        public int    Count { get { return mCount; } }
        public double X     { get { return mX;  } set { if(Count == 1) mX = value; } }
        public double Y     { get { return mY;  } set { if(Count == 2) mY = value; } }
        public double Z     { get { return mZ;  } set { if(Count == 3) mZ = value; } }
        public double T     { get { return mT;  } set { if(Count == 4) mT = value; } }
        public double A     { get { return mA;  } set { if(Count == 5) mA = value; } }
        public double B     { get { return mB;  } set { if(Count == 6) mB = value; } }
        public double C     { get { return mC;  } set { if(Count == 7) mC = value; } }
        public double D     { get { return mD;  } set { if(Count == 8) mD = value; } }


        public sPointM(double pX, double pY, double pZ, double pT, double pA, double pB, double pC, double pD, int pCnt)    { mX = pX; mY = pY; mZ = pZ; mT = pT; mA = pA; mB = pB; mC = pC; mD = pD; mCount = pCnt; }
        public sPointM(double pX, double pY, double pZ, double pT, double pA, double pB, double pC, double pD)              { mX = pX; mY = pY; mZ = pZ; mT = pT; mA = pA; mB = pB; mC = pC; mD = pD; mCount = 1; }
        public sPointM(double pX, double pY, double pZ, double pT, double pA, double pB, double pC)                         { mX = pX; mY = pY; mZ = pZ; mT = pT; mA = pA; mB = pB; mC = pC; mD = 00; mCount = 2; }
        public sPointM(double pX, double pY, double pZ, double pT, double pA, double pB)                                    { mX = pX; mY = pY; mZ = pZ; mT = pT; mA = pA; mB = pB; mC = 00; mD = 00; mCount = 3; }
        public sPointM(double pX, double pY, double pZ, double pT, double pA)                                               { mX = pX; mY = pY; mZ = pZ; mT = pT; mA = pA; mB = 00; mC = 00; mD = 00; mCount = 4; }
        public sPointM(double pX, double pY, double pZ, double pT)                                                          { mX = pX; mY = pY; mZ = pZ; mT = pT; mA = 00; mB = 00; mC = 00; mD = 00; mCount = 5; }
        public sPointM(double pX, double pY, double pZ)                                                                     { mX = pX; mY = pY; mZ = pZ; mT = 00; mA = 00; mB = 00; mC = 00; mD = 00; mCount = 6; }
        public sPointM(double pX, double pY)                                                                                { mX = pX; mY = pY; mZ = 00; mT = 00; mA = 00; mB = 00; mC = 00; mD = 00; mCount = 7; }
        //public sPointM(double pX)                                                                                           { mX = pX; mY = 00; mZ = 00; mT = 00; mA = 00; mB = 00; mC = 00; mD = 00; mCount = 8; }
        public sPointM(int pCount)                                                                                          { mX = 00; mY = 00; mZ = 00; mT = 00; mA = 00; mB = 00; mC = 00; mD = 00; mCount = pCount; }
        //public sPointM()                                                                                                    { mX = 00; mY = 00; mZ = 00; mT = 00; mA = 00; mB = 00; mC = 00; mD = 00; mCount = 8; }

        //public dynamic Value
        //{
        //    get
        //    {

        //    }
        //}

      
        public void Clear()
        {
            X = 0; Y = 0; Z = 0; T = 0; A = 0; B = 0; C = 0; D = 0; 
        }


        public override string ToString()
        {
            if(Count == 0) return "IsEmpty";
            string[] name = { "X", "Y", "Z", "T", "A", "B", "C", "D" };
            double[] value = { X, Y, Z, T, A, B, C, D };

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < Count; i++) sb.Append(string.Format("{0}: {1}{2}", name[i], value[i], i + 1 < Count ? "," : ""));

            return sb.ToString();
        }

        public static sPointM operator +(sPointM pO, sPointM pT)
        {
            return new sPointM(pO.X + pT.X, pO.Y + pT.Y, pO.Z + pT.Z, pO.T + pT.T, pO.A + pT.A, pO.B + pT.B, pO.C + pT.C, pO.D + pT.D, Math.Max(pO.Count, pT.Count));
        }

        public static sPointM operator -(sPointM pO, sPointM pT)
        {
            return new sPointM(pO.X - pT.X, pO.Y - pT.Y, pO.Z - pT.Z, pO.T - pT.T, pO.A - pT.A, pO.B - pT.B, pO.C - pT.C, pO.D - pT.D, Math.Max(pO.Count, pT.Count));
        }

        public static sPointM operator *(sPointM pO, sPointM pT)
        {
            return new sPointM(pO.X * pT.X, pO.Y * pT.Y, pO.Z * pT.Z, pO.T * pT.T, pO.A * pT.A, pO.B * pT.B, pO.C * pT.C, pO.D * pT.D, Math.Max(pO.Count, pT.Count));
        }

        public void SwapXY()
        {
            var temp = X;
            X = Y;
            Y = temp;
        }
    }
}
