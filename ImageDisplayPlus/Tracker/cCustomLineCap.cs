using System.Drawing;
using System.Drawing.Drawing2D;


namespace ImageDisplayPlus
{
    internal class cCustomLineCap
    {
        public enum eCapType
        {
            HalfArrow,

            FillArrow,

            Arrow,

            Circle,

            Square,

            Diamond,

            Bar
        }
        private static readonly int mN = 2;

        public static CustomLineCap HalfArrow, FillArrow, Arrow, Circle, Square, Diamond, Bar;
        
        public static CustomLineCap GetCustomLineCap(eCapType pCapType)
        {
            using (var path = new GraphicsPath())
                switch (pCapType)
                {
                    case eCapType.Arrow:
                        if (cCustomLineCap.Arrow != null) return cCustomLineCap.Arrow;
                        path.AddLine(new Point(2*cCustomLineCap.mN, -2*cCustomLineCap.mN), new Point(0*cCustomLineCap.mN, 1*cCustomLineCap.mN));
                        path.AddLine(new Point(0*cCustomLineCap.mN, 1*cCustomLineCap.mN), new Point(-2*cCustomLineCap.mN, -2*cCustomLineCap.mN));
                        cCustomLineCap.Arrow = new CustomLineCap(null, path);
                        cCustomLineCap.Arrow.SetStrokeCaps(System.Drawing.Drawing2D.LineCap.Round,
                            System.Drawing.Drawing2D.LineCap.Round);
                        return cCustomLineCap.Arrow;

                    case eCapType.Circle:
                        if (cCustomLineCap.Circle != null) return cCustomLineCap.Circle;
                        path.AddEllipse(-2*cCustomLineCap.mN, -2*cCustomLineCap.mN, 4*cCustomLineCap.mN, 4*cCustomLineCap.mN);
                        cCustomLineCap.Circle = new CustomLineCap(path, null);
                        return cCustomLineCap.Circle;
                    case eCapType.Diamond:
                        if (cCustomLineCap.Diamond != null) return cCustomLineCap.Diamond;
                        path.AddLine(new Point(-2*cCustomLineCap.mN, 0*cCustomLineCap.mN), new Point(0*cCustomLineCap.mN, -2*cCustomLineCap.mN));
                        path.AddLine(new Point(0*cCustomLineCap.mN, -2*cCustomLineCap.mN), new Point(2*cCustomLineCap.mN, 0*cCustomLineCap.mN));
                        path.AddLine(new Point(2*cCustomLineCap.mN, 0*cCustomLineCap.mN), new Point(0*cCustomLineCap.mN, 2*cCustomLineCap.mN));
                        path.AddLine(new Point(0*cCustomLineCap.mN, 2*cCustomLineCap.mN), new Point(-2*cCustomLineCap.mN, 0*cCustomLineCap.mN));
                        cCustomLineCap.Diamond = new CustomLineCap(path, null);
                        return cCustomLineCap.Diamond;
                    case eCapType.FillArrow:
                        if (cCustomLineCap.FillArrow != null) return cCustomLineCap.FillArrow;
                        path.AddLine(new Point(0*cCustomLineCap.mN, -2*cCustomLineCap.mN), new Point(2*cCustomLineCap.mN, -2*cCustomLineCap.mN));
                        path.AddLine(new Point(2*cCustomLineCap.mN, -2*cCustomLineCap.mN), new Point(0*cCustomLineCap.mN, 1*cCustomLineCap.mN));
                        path.AddLine(new Point(0*cCustomLineCap.mN, 1*cCustomLineCap.mN), new Point(-2*cCustomLineCap.mN, -2*cCustomLineCap.mN));
                        path.AddLine(new Point(-2*cCustomLineCap.mN, -2*cCustomLineCap.mN), new Point(0*cCustomLineCap.mN, -2*cCustomLineCap.mN));
                        cCustomLineCap.FillArrow = new CustomLineCap(path, null);
                        return cCustomLineCap.FillArrow;
                    case eCapType.HalfArrow:
                        if (cCustomLineCap.HalfArrow != null) return cCustomLineCap.HalfArrow;
                        path.AddLine(new Point(0*cCustomLineCap.mN, -1*cCustomLineCap.mN), new Point(2*cCustomLineCap.mN, -2*cCustomLineCap.mN));
                        path.AddLine(new Point(2*cCustomLineCap.mN, -2*cCustomLineCap.mN), new Point(0*cCustomLineCap.mN, 1*cCustomLineCap.mN));
                        path.AddLine(new Point(0*cCustomLineCap.mN, 1*cCustomLineCap.mN), new Point(-2*cCustomLineCap.mN, -2*cCustomLineCap.mN));
                        path.AddLine(new Point(-2*cCustomLineCap.mN, -2*cCustomLineCap.mN), new Point(0*cCustomLineCap.mN, -1*cCustomLineCap.mN));
                        cCustomLineCap.HalfArrow = new CustomLineCap(path, null);
                        return cCustomLineCap.HalfArrow;
                    case eCapType.Square:
                        if (cCustomLineCap.Square != null) return cCustomLineCap.Square;
                        path.AddRectangle(new Rectangle(-2*cCustomLineCap.mN, -2*cCustomLineCap.mN, 4*cCustomLineCap.mN, 4*cCustomLineCap.mN));
                        cCustomLineCap.Square = new CustomLineCap(path, null);
                        return cCustomLineCap.Square;

                    case eCapType.Bar:
                        if (cCustomLineCap.Bar != null) return cCustomLineCap.Bar;
                        path.AddLine(new Point(2*cCustomLineCap.mN, 0*cCustomLineCap.mN), new Point(-2*cCustomLineCap.mN, 0*cCustomLineCap.mN));
                        cCustomLineCap.Bar = new CustomLineCap(null, path);
                        return cCustomLineCap.Bar;
                }

            return null;
        }
    }
}