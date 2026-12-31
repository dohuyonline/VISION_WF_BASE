using System.Text;

namespace ProjectCommon.Points
{
    public struct sPoint4D
    {
        private double mX;
        private double mY;
        private double mZ;
        private double mT;

        public double X     { get { return mX;  } set { mX = value; } }
        public double Y     { get { return mY;  } set { mY = value; } }
        public double Z     { get { return mZ;  } set { mZ = value; } }
        public double T     { get { return mT;  } set { mT = value; } }

        //public sPoint4D(double pX, double pY, double pZ, double pT, double pA) { mX = pX; mY = pY; mZ = pZ; mT = pT; }
        public sPoint4D(double pX, double pY, double pZ, double pT)            { mX = pX; mY = pY; mZ = pZ; mT = pT; }
        public sPoint4D(double pX, double pY, double pZ)                       { mX = pX; mY = pY; mZ = pZ; mT = 00; }
        public sPoint4D(double pX, double pY)                                  { mX = pX; mY = pY; mZ = 00; mT = 00; }
        public sPoint4D(double pX)                                             { mX = pX; mY = 00; mZ = 00; mT = 00; }

      
        public void Clear()
        {
            X = 0; Y = 0; Z = 0; T = 0; 
        }

        
        public static bool TryParse(string pSource, out sPoint4D pResult)
        {
            sPoint4D result = new sPoint4D();
            pResult = new sPoint4D();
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
            string[] name = { "X", "Y", "Z", "T", "A", "B", "C", "D" };
            double[] value = { X, Y, Z, T };

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < 4; i++) sb.Append(string.Format("{0}: {1}{2}", name[i], value[i], i + 1 < 4 ? "," : ""));

            return sb.ToString();
        }

        public sPoint8D ToPoint8D() { return new sPoint8D( X, Y, Z, T, 0, 0, 0, 0); }
        public sPoint7D ToPoint7D() { return new sPoint7D( X, Y, Z, T, 0, 0, 0   ); }
        public sPoint6D ToPoint6D() { return new sPoint6D( X, Y, Z, T, 0, 0      ); }
        public sPoint5D ToPoint5D() { return new sPoint5D( X, Y, Z, T, 0         ); }
        public sPoint3D ToPoint3D() { return new sPoint3D( X, Y, Z               ); }
        public sPoint2D ToPoint2D() { return new sPoint2D( X, Y                  ); }

        public static sPoint4D operator +(sPoint4D pO, sPoint4D pT) { return new sPoint4D(pO.X + pT.X, pO.Y + pT.Y, pO.Z + pT.Z, pO.T + pT.T ); }
        public static sPoint4D operator +(sPoint4D pO, sPoint3D pT) { return new sPoint4D(pO.X + pT.X, pO.Y + pT.Y, pO.Z + pT.Z, pO.T        ); }
        public static sPoint4D operator +(sPoint4D pO, sPoint2D pT) { return new sPoint4D(pO.X + pT.X, pO.Y + pT.Y, pO.Z       , pO.T        ); }
                                                                                                                                             
        public static sPoint4D operator -(sPoint4D pO, sPoint4D pT) { return new sPoint4D(pO.X - pT.X, pO.Y - pT.Y, pO.Z - pT.Z, pO.T - pT.T ); }
        public static sPoint4D operator -(sPoint4D pO, sPoint3D pT) { return new sPoint4D(pO.X - pT.X, pO.Y - pT.Y, pO.Z - pT.Z, pO.T        ); }
        public static sPoint4D operator -(sPoint4D pO, sPoint2D pT) { return new sPoint4D(pO.X - pT.X, pO.Y - pT.Y, pO.Z       , pO.T        ); }
                                                                                                                                             
        public static sPoint4D operator +(sPoint3D pO, sPoint4D pT) { return new sPoint4D(pO.X + pT.X, pO.Y + pT.Y, pO.Z + pT.Z, pT.T        ); }
        public static sPoint4D operator +(sPoint2D pO, sPoint4D pT) { return new sPoint4D(pO.X + pT.X, pO.Y + pT.Y, pT.Z       , pT.T        ); }
                                                                                                                                             
        public static sPoint4D operator -(sPoint3D pO, sPoint4D pT) { return new sPoint4D(pO.X - pT.X, pO.Y - pT.Y, pO.Z - pT.Z, pT.T        ); }
        public static sPoint4D operator -(sPoint2D pO, sPoint4D pT) { return new sPoint4D(pO.X - pT.X, pO.Y - pT.Y, pT.Z       , pT.T        ); }

    }
}
