using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.Serialization;


namespace ImageDisplayPlus
{
    [Serializable]
    public sealed class cShapePentagonal : cShapeBaseNgon, IShape
    {
        protected override double GetStart_Angle() {return 270; } 
        protected override double GetN_Angle() {  return 72; }


        protected override double GetAngleOffset(int HandleIdx){return 0 + 72 * (HandleCount- HandleIdx);}

        public cShapePentagonal()
            : base(eInShape.Pentagon)
        {

        }

        public cShapePentagonal(int pX, int pY, double pWidth,  double pAngle)
            : base(pX, pY, pWidth, pAngle, string.Empty, eInShape.Pentagon)
        {
        }

        public cShapePentagonal(int pX, int pY, double pWidth, double pAngle, string pName)
            : base(pX, pY, pWidth,  pAngle, string.Empty, eInShape.Pentagon)
        {

        }
    }
}