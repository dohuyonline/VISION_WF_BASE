using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.Serialization;


namespace ImageDisplayPlus
{
    [Serializable]
    public sealed class cShapeHexagon : cShapeBaseNgon, IShape
    {
        protected override double GetStart_Angle() {return 360; } 
        protected override double GetN_Angle() {  return 60; }

        protected override double GetAngleOffset(int HandleIdx)
        {
             return 90 + 60 * (HandleCount - HandleIdx); 
        }

        public cShapeHexagon() : base(eInShape.Hexagon)
        {

        }

        public cShapeHexagon(int pX, int pY, double pWidth,  double pAngle)
            : base(pX, pY, pWidth,  pAngle, string.Empty, eInShape.Hexagon)
        {
        }

        public cShapeHexagon(int pX, int pY, double pWidth, double pAngle, string pName)
            : base(pX, pY, pWidth,  pAngle, string.Empty, eInShape.Hexagon)
        {

        }
    }
}