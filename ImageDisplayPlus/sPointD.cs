using System;
using System.Drawing;


namespace ImageDisplayPlus
{
    [Serializable]
    public struct sPointD
    {
        public double X
        {
            get { return mX; }
            set
            {
                mX = value;
                mHasValue = true;
            }
        }

        public double Y
        {
            get { return mY; }
            set
            {
                mY = value;
                mHasValue = true;
            }
        }

        public bool IsEmpty { get { return !mHasValue; } }

        public bool HasValue { get { return mHasValue; } }

        private double mX;

        private double mY;

        private bool mHasValue;

        /// <summary>
        /// </summary>
        /// <param name="pX">점의 가로 위치입니다.</param>
        /// <param name="pY">점의 세로 위치입니다.</param>
        public sPointD(double pX, double pY)
        {
            mX = pX;
            mY = pY;
            mHasValue = true;
        }

        public sPointD(float pX, float pY)
        {
            mX = pX;
            mY = pY;
            mHasValue = true;
        }
        public sPointD(PointF pt)
        {
            mX = pt.X;
            mY = pt.Y;
            mHasValue = true;
        }

        public override bool Equals(object obj)
        {
            return (sPointD)obj == this;
        }
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public static bool operator !=(sPointD pOne, sPointD pTwo)
        {
            return !(pOne.X == pTwo.X && pOne.Y == pTwo.Y);
        }
        public static bool operator ==(sPointD pOne, sPointD pTwo)
        {
            return pOne.X == pTwo.X && pOne.Y == pTwo.Y;
        }

        public static sPointD operator +(sPointD pOne, sPointD pTwo)
        {
            return new sPointD(pOne.X + pTwo.X, pOne.Y + pTwo.Y);
        }

        public static sPointD operator -(sPointD pOne, sPointD pTwo)
        {
            return new sPointD(pOne.X - pTwo.X, pOne.Y - pTwo.Y);
        }

        public static sPointD operator /(sPointD pOne, sPointD pTwo)
        {
            return new sPointD(pOne.X / pTwo.X, pOne.Y / pTwo.Y);
        }

        public static sPointD operator /(sPointD pOne, double pTwo) { return new sPointD(pOne.X / pTwo, pOne.Y / pTwo); }


        public static sPointD operator *(sPointD pOne, sPointD pTwo)
        {
            return new sPointD(pOne.X * pTwo.X, pOne.Y * pTwo.Y);
        }
        public static sPointD operator *(sPointD pOne, double pTwo) { return new sPointD(pOne.X * pTwo, pOne.Y * pTwo); }

        //public static explicit operator sPointI(sPointD pSource)
        //{
        //    return new sPointI(Convert.ToInt32(pSource.X), Convert.ToInt32(pSource.Y));
        //}

        //public static implicit operator sPointA(sPointD pSource) { return new sPointA(pSource.X, pSource.Y, 0); }


        public static explicit operator Point(sPointD pSource)
        {
            return new Point(Convert.ToInt32(pSource.X), Convert.ToInt32(pSource.Y));
        }

        public static explicit operator PointF(sPointD pSource)
        {
            return new PointF(Convert.ToSingle(pSource.X), Convert.ToSingle(pSource.Y));
        }

        public static implicit operator sPointD(Point pSource) { return new sPointD(pSource.X, pSource.Y); }

        public static implicit operator sPointD(PointF pSource) { return new sPointD(pSource.X, pSource.Y); }

        public override string ToString()
        {
            if (HasValue) return string.Format("X:{0}, Y:{1}", X, Y);
            return "is Empty.";
        }

        /// <summary>
        ///     파라미터 값을 더함
        /// </summary>
        /// <param name="pX"></param>
        /// <param name="pY"></param>
        public void Add(int pX, int pY)
        {
            X += pX;
            Y += pY;
        }

        /// <summary>
        ///     파라미터 값을 더함
        /// </summary>
        /// <param name="pX"></param>
        /// <param name="pY"></param>
        public void Add(double pX, double pY)
        {
            X += pX;
            Y += pY;
        }

        /// <summary>
        ///     파라미터 값을 더함
        /// </summary>
        /// <param name="pOintD"></param>
        public void Add(sPointD pOintD)
        {
            X += pOintD.X;
            Y += pOintD.Y;
        }

        /// <summary>
        ///     파라미터 값을 뺌
        /// </summary>
        /// <param name="pX"></param>
        /// <param name="pY"></param>
        public void Sub(double pX, double pY)
        {
            X -= pX;
            Y -= pY;
        }

        /// <summary>
        ///     파라미터 값을 뺌
        /// </summary>
        /// <param name="pX"></param>
        /// <param name="pY"></param>
        public void Sub(int pX, int pY)
        {
            X -= pX;
            Y -= pY;
        }

        /// <summary>
        ///     파라미터 값을 뺌
        /// </summary>
        /// <param name="pOintD"></param>
        public void Sub(sPointD pOintD)
        {
            X -= pOintD.X;
            Y -= pOintD.Y;
        }

        public PointF ToPointF()
        {
            return new PointF(Convert.ToSingle(X), Convert.ToSingle(Y));
        }
    }
}