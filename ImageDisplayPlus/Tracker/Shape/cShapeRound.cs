using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.Serialization;


namespace ImageDisplayPlus
{
    
    [Serializable]
    public sealed class cShapeRound : cShapeBaseQuadrangle, IShape
    {

        public cShapeRound()
            : base(eInShape.Circle)
        {
            AvailableHeight = false;
        }

        public cShapeRound(double pX, double pY, double pWidth)
            : base(pX, pY, pWidth, pWidth,0, string.Empty, eInShape.Circle)
        {
            AvailableHeight = false;
        }

        public cShapeRound(double pX, double pY, double pWidth, string pName)
            : base(pX, pY, pWidth, pWidth, 0, string.Empty, eInShape.Circle)
        {
            AvailableHeight = false;

        }
    }
}