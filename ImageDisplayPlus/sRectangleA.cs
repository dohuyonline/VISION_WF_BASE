using System;
using System.Drawing;

namespace ImageDisplayPlus
{

    [Serializable]
    public struct sRectangleA
    {
        public double CenterX { get; set; }
        public double CenterY { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public double Angle { get; set; }


        public double X
        {
            get
            {
                sPointD pt = new sPointD(CenterX - Width / 2, CenterY - Height / 2);
                return cCalculate.Rotate(cCalculate.GetRadian(Angle), pt, new sPointD(CenterX, CenterY)).X;

            }
        }

        public double Y
        {
            get
            {
                sPointD pt = new sPointD(CenterX - Width / 2, CenterY - Height / 2);
                return cCalculate.Rotate(cCalculate.GetRadian(Angle), pt, new sPointD(CenterX, CenterY)).Y;
            }
        }

        public double Left
        {
            get
            {
                return X;

            }
        }

        public double Top
        {
            get
            {
                return Y;

            }
        }

        public double Right
        {
            get
            {
                sPointD pt = new sPointD(CenterX + Width / 2, CenterY + Height / 2);
                return cCalculate.Rotate(cCalculate.GetRadian(Angle), pt, new sPointD(CenterX, CenterY)).X;
            }
        }
        public double Bottom
        {
            get
            {
                sPointD pt = new sPointD(CenterX + Width / 2, CenterY + Height / 2);
                return cCalculate.Rotate(cCalculate.GetRadian(Angle), pt, new sPointD(CenterX, CenterY)).Y;
            }
        }

        public sPointD LeftTop
        {
            get
            {
                sPointD pt = new sPointD(Left, Top);
                return pt;
            }
        }

        public sRectangleA(double pCenterX, double pCenterY, double pWidth, double pHeight, double pAngle)
        {
            CenterX = pCenterX;
            CenterY = pCenterY;
            Width = pWidth;
            Height = pHeight;
            Angle = pAngle;
        }

        public RectangleF ToRectangleF()
        {
            return new RectangleF(Convert.ToSingle( X), Convert.ToSingle(Y), Convert.ToSingle(Width), Convert.ToSingle(Height));
        }

        public Rectangle ToRectangle()
        {
            return  Rectangle.Round(ToRectangleF());
        }

    }
}
