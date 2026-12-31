using System;
using System.Drawing;


namespace ImageDisplayPlus
{
    [Serializable]
    public sealed class cShapeSquare : cShapeBaseQuadrangle, IShape
    {

        public cShapeSquare() : base(eInShape.Square)
        {
            AvailableHeight = false;
        }

        public cShapeSquare(int pX, int pY, double pWidth, double pAngle)
            : base(pX, pY, pWidth, pWidth, pAngle, string.Empty, eInShape.Square)
        {
            AvailableHeight = false;
        }

        public cShapeSquare(int pX, int pY, double pWidth, double pAngle, string pName)
            : base(pX, pY, pWidth, pWidth, pAngle, string.Empty, eInShape.Square)
        {
            AvailableHeight = false;
        }

        protected override void UpdateBorder(PointF[] pHandlePoint)
        {
            BorderGeometry?.Dispose();
            base.UpdateBorder(pHandlePoint);
        }
    }
}