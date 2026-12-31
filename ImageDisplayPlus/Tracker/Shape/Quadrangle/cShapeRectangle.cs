using System;
using System.Drawing;


namespace ImageDisplayPlus
{
    [Serializable]
    public sealed class cShapeRectangle : cShapeBaseQuadrangle, IShape
    {

        public cShapeRectangle() : base(eInShape.Rectangle)
        {

        }

        public cShapeRectangle(double pX, double pY, double pWidth, double pHeight, double pAngle)
            : base(pX, pY, pWidth, pHeight, pAngle, string.Empty, eInShape.Rectangle)
        {
        }

        public cShapeRectangle(double pX, double pY, double pWidth, double pHeight, double pAngle, string pName) : base(pX, pY, pWidth, pHeight, pAngle, string.Empty, eInShape.Rectangle)
        {

        }

        protected override void UpdateBorder(PointF[] pHandlePoint)
        {
            BorderGeometry?.Dispose();
            base.UpdateBorder(pHandlePoint);
        }
    }
}