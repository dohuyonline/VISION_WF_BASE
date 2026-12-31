using System.Text;

namespace ProjectCommon.Points
{

    public struct sPoint6D
    {
        private double mX;
        private double mY;
        private double mZ;
        private double mT;
        private double mA;
        private double mB;

        public double X     { get { return mX;  } set { mX = value; } }
        public double Y     { get { return mY;  } set { mY = value; } }
        public double Z     { get { return mZ;  } set { mZ = value; } }
        public double T     { get { return mT;  } set { mT = value; } }
        public double A     { get { return mA;  } set { mA = value; } }
        public double B     { get { return mB;  } set { mB = value; } }

        public sPoint6D(double pX, double pY, double pZ, double pT, double pA, double pB) { mX = pX; mY = pY; mZ = pZ; mT = pT; mA = pA; mB = pB; }
        public sPoint6D(double pX, double pY, double pZ, double pT, double pA)            { mX = pX; mY = pY; mZ = pZ; mT = pT; mA = pA; mB = 00; }
        public sPoint6D(double pX, double pY, double pZ, double pT)                       { mX = pX; mY = pY; mZ = pZ; mT = pT; mA = 00; mB = 00; }
        public sPoint6D(double pX, double pY, double pZ)                                  { mX = pX; mY = pY; mZ = pZ; mT = 00; mA = 00; mB = 00; }
        public sPoint6D(double pX, double pY)                                             { mX = pX; mY = pY; mZ = 00; mT = 00; mA = 00; mB = 00; }
        public sPoint6D(double pX)                                                        { mX = pX; mY = 00; mZ = 00; mT = 00; mA = 00; mB = 00; }

      
        public void Clear()
        {
            X = 0; Y = 0; Z = 0; T = 0; A = 0; B = 0;
        }

        
        public static bool TryParse(string pSource, out sPoint6D pResult)
        {
            sPoint6D result = new sPoint6D();
            pResult = new sPoint6D();
            string[] strArray1 = pSource.Split(',');

            if(strArray1.Length < 8) return false;

            void Set(int idx, double value)
            {
                if (idx == 0)
                    result.X = value;
                else if (idx == 1)
                    result.Y = value;
                else if (idx == 2)
                    result.Z = value;
                else if (idx == 3)
                    result.T = value;
                else if (idx == 4)
                    result.A = value;
                else if (idx == 5)
                    result.B = value;
            }

            for (int i= 0; i< strArray1.Length; i++)
            {
                string[] strArray2 = strArray1[i].Split(':');
                double temp;
                if (strArray2.Length == 1)
                {
                    if(double.TryParse(strArray2[0],out temp)) Set(i, temp);
                    else return false;
                }
                else if(strArray2.Length == 2)
                {
                    if(double.TryParse(strArray2[1],out temp)) Set(i, temp);
                    else return false;
                }
                else return false;
            }

            pResult = result;
            return true;
        }

        public override string ToString()
        {
            string[] name = { "X", "Y", "Z", "T", "A", "B" };
            double[] value = { X, Y, Z, T, A, B };

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < 6; i++) sb.Append(string.Format("{0}: {1}{2}", name[i], value[i], i + 1 < 6 ? "," : ""));

            return sb.ToString();
        }

        public sPoint8D ToPoint8D() { return new sPoint8D( X, Y, Z, T, A, B, 0, 0); }
        public sPoint7D ToPoint7D() { return new sPoint7D( X, Y, Z, T, A, B, 0   ); }
        public sPoint5D ToPoint5D() { return new sPoint5D( X, Y, Z, T, A         ); }
        public sPoint4D ToPoint4D() { return new sPoint4D( X, Y, Z, T            ); }
        public sPoint3D ToPoint3D() { return new sPoint3D( X, Y, Z               ); }
        public sPoint2D ToPoint2D() { return new sPoint2D( X, Y                  ); }

        public static sPoint6D operator +(sPoint6D pO, sPoint6D pT) { return new sPoint6D(pO.X + pT.X, pO.Y + pT.Y, pO.Z + pT.Z, pO.T + pT.T, pO.A + pT.A, pO.B + pT.B ); }
        public static sPoint6D operator +(sPoint6D pO, sPoint5D pT) { return new sPoint6D(pO.X + pT.X, pO.Y + pT.Y, pO.Z + pT.Z, pO.T + pT.T, pO.A + pT.A, pO.B        ); }
        public static sPoint6D operator +(sPoint6D pO, sPoint4D pT) { return new sPoint6D(pO.X + pT.X, pO.Y + pT.Y, pO.Z + pT.Z, pO.T + pT.T, pO.A       , pO.B        ); }
        public static sPoint6D operator +(sPoint6D pO, sPoint3D pT) { return new sPoint6D(pO.X + pT.X, pO.Y + pT.Y, pO.Z + pT.Z, pO.T       , pO.A       , pO.B        ); }
        public static sPoint6D operator +(sPoint6D pO, sPoint2D pT) { return new sPoint6D(pO.X + pT.X, pO.Y + pT.Y, pO.Z       , pO.T       , pO.A       , pO.B        ); }
                                                                                                                                                                       
        public static sPoint6D operator -(sPoint6D pO, sPoint6D pT) { return new sPoint6D(pO.X - pT.X, pO.Y - pT.Y, pO.Z - pT.Z, pO.T - pT.T, pO.A - pT.A, pO.B - pT.B ); }
        public static sPoint6D operator -(sPoint6D pO, sPoint5D pT) { return new sPoint6D(pO.X - pT.X, pO.Y - pT.Y, pO.Z - pT.Z, pO.T - pT.T, pO.A - pT.A, pO.B        ); }
        public static sPoint6D operator -(sPoint6D pO, sPoint4D pT) { return new sPoint6D(pO.X - pT.X, pO.Y - pT.Y, pO.Z - pT.Z, pO.T - pT.T, pO.A       , pO.B        ); }
        public static sPoint6D operator -(sPoint6D pO, sPoint3D pT) { return new sPoint6D(pO.X - pT.X, pO.Y - pT.Y, pO.Z - pT.Z, pO.T       , pO.A       , pO.B        ); }
        public static sPoint6D operator -(sPoint6D pO, sPoint2D pT) { return new sPoint6D(pO.X - pT.X, pO.Y - pT.Y, pO.Z       , pO.T       , pO.A       , pO.B        ); }
                                                                                                                                                                       
        public static sPoint6D operator +(sPoint5D pO, sPoint6D pT) { return new sPoint6D(pO.X + pT.X, pO.Y + pT.Y, pO.Z + pT.Z, pO.T + pT.T, pO.A + pT.A, pT.B        ); }
        public static sPoint6D operator +(sPoint4D pO, sPoint6D pT) { return new sPoint6D(pO.X + pT.X, pO.Y + pT.Y, pO.Z + pT.Z, pO.T + pT.T, pT.A       , pT.B        ); }
        public static sPoint6D operator +(sPoint3D pO, sPoint6D pT) { return new sPoint6D(pO.X + pT.X, pO.Y + pT.Y, pO.Z + pT.Z, pT.T       , pT.A       , pT.B        ); }
        public static sPoint6D operator +(sPoint2D pO, sPoint6D pT) { return new sPoint6D(pO.X + pT.X, pO.Y + pT.Y, pT.Z       , pT.T       , pT.A       , pT.B        ); }
                                                                                                                                                                       
        public static sPoint6D operator -(sPoint5D pO, sPoint6D pT) { return new sPoint6D(pO.X - pT.X, pO.Y - pT.Y, pO.Z - pT.Z, pO.T - pT.T, pO.A - pT.A, pT.B        ); }
        public static sPoint6D operator -(sPoint4D pO, sPoint6D pT) { return new sPoint6D(pO.X - pT.X, pO.Y - pT.Y, pO.Z - pT.Z, pO.T - pT.T, pT.A       , pT.B        ); }
        public static sPoint6D operator -(sPoint3D pO, sPoint6D pT) { return new sPoint6D(pO.X - pT.X, pO.Y - pT.Y, pO.Z - pT.Z, pT.T       , pT.A       , pT.B        ); }
        public static sPoint6D operator -(sPoint2D pO, sPoint6D pT) { return new sPoint6D(pO.X - pT.X, pO.Y - pT.Y, pT.Z       , pT.T       , pT.A       , pT.B        ); }

    }
}
