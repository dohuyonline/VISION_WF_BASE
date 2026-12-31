using System;
using System.Drawing;
using System.Text;

namespace ProjectCommon.Points
{

    public struct sPoint2D
    {
        private double mX;
        private double mY;

        public double X     { get { return mX;  } set { mX = value; } }
        public double Y     { get { return mY;  } set { mY = value; } }


        public sPoint2D(double pX, double pY) { mX = pX; mY = pY; }
        public sPoint2D(double pX)            { mX = pX; mY = 00; }

      
        public void Clear()
        {
            X = 0; Y = 0;
        }


        public override string ToString()
        {
            string[] name = { "X", "Y"};
            double[] value = { X, Y};

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < 2; i++) sb.Append(string.Format("{0}: {1}{2}", name[i], value[i], i + 1 < 2 ? "," : ""));

            return sb.ToString();
        }
                
        
        public static bool TryParse(string pSource, out sPoint2D pResult)
        {
            sPoint2D result = new sPoint2D();
            pResult = new sPoint2D();
            string[] strArray1 = pSource.Split(',');

            if(strArray1.Length < 8) return false;

            void Set(int idx, double value)
            {
                if (idx == 0)
                    result.X = value;
                else if (idx == 1)
                    result.Y = value;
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

        public sPoint8D ToPoint8D() { return new sPoint8D( X, Y, 0, 0, 0, 0, 0, 0); }
        public sPoint7D ToPoint7D() { return new sPoint7D( X, Y, 0, 0, 0, 0, 0   ); }
        public sPoint6D ToPoint6D() { return new sPoint6D( X, Y, 0, 0, 0, 0      ); }
        public sPoint5D ToPoint5D() { return new sPoint5D( X, Y, 0, 0, 0         ); }
        public sPoint4D ToPoint4D() { return new sPoint4D( X, Y, 0, 0            ); }
        public sPoint3D ToPoint3D() { return new sPoint3D( X, Y, 0               ); }

        public PointF ToPointF()
        {
           return new PointF(Convert.ToSingle(X), Convert.ToSingle(Y));
        }

        public static sPoint2D operator +(sPoint2D pO, sPoint2D pT) { return new sPoint2D(pO.X + pT.X, pO.Y + pT.Y); }
        public static sPoint2D operator -(sPoint2D pO, sPoint2D pT) { return new sPoint2D(pO.X - pT.X, pO.Y - pT.Y); }
        public static sPoint2D operator /(sPoint2D pO, double pT)   { return new sPoint2D(pO.X / pT  , pO.Y / pT); }                                                                                                                      
        
    }
}
