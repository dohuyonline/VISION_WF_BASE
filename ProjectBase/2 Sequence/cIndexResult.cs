using ImageDisplayPlus;
using System.Drawing;

namespace VisionBase
{
    public class cIndexResult
    {
        public int Index;
        public CogVision.sPMAlignDetectResult Result;
        public sPointD OriginAfterCrop;
        public Bitmap[] Image1Step;
        public Bitmap[] Image2Step;


        public RectangleF CheckRect;
    }
}
