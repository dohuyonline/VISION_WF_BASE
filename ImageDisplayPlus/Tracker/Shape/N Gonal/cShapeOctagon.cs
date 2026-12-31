using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.Serialization;


namespace ImageDisplayPlus
{
    [Serializable]
    public sealed class cShapeOctagon : cShapeBaseNgon, IShape
    {
        protected override double GetStart_Angle() { return 337.5; }
        protected override double GetN_Angle() { return 45; }


        protected override double GetAngleOffset(int HandleIdx){return 67.5 + 45 * (HandleCount- HandleIdx);}

        public cShapeOctagon() : base(eInShape.Octagon)
        {

        }

        public cShapeOctagon(int pX, int pY, double pWidth,  double pAngle)
            : base(pX, pY, pWidth, pAngle, string.Empty, eInShape.Octagon)
        {
        }

        public cShapeOctagon(int pX, int pY, double pWidth, double pAngle, string pName)
            : base(pX, pY, pWidth, pAngle, string.Empty, eInShape.Octagon)
        {

        }
    }
}