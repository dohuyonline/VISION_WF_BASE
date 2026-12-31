using System.Drawing;
using System.Windows.Forms;

namespace VisionBase
{
    public class cCtrArrowGraphic : Label, Drv.Control.IControlThemeAware
    {
        public enum eDirection { Left, Right, Top, Bottom }

        private eDirection mDirection = eDirection.Left;
        private Image mRenderImage = null;

        public eDirection Direction
        {
            get { return mDirection; }
            set
            {
                mDirection = value;
                UpdateArrowRegion();
            }
        }

        public Image RenderImage
        {
            get
            {
                return mRenderImage;
            }
            set
            {
                if (mRenderImage != null) mRenderImage.Dispose();

                mRenderImage = value;

                Invalidate();
            }
        }


        public cCtrArrowGraphic()
        {
            // This label's shaped background is the menu position marker.
            Drv.Control.cControlTheme.Exclude(this);
            SetStyle(ControlStyles.DoubleBuffer | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint,
               true);

            UpdateStyles();
        }

        void Drv.Control.IControlThemeAware.ApplyTheme(Drv.Control.cControlPalette palette)
        {
            BackColor = palette.BackGround;
            Invalidate();
        }

        private void UpdateArrowRegion()
        {
            using (System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                if (Direction == eDirection.Left)
                {
                    path.AddLine(new Point(Width, 0), new Point(0, Height / 2));
                    path.AddLine(new Point(0, Height / 2), new Point(Width, Height));
                    path.AddLine(new Point(Width, Height), new Point(Width, 0));
                }
                else if (Direction == eDirection.Right)
                {
                    path.AddLine(new Point(), new Point(Width, Height / 2));
                    path.AddLine(new Point(Width, Height / 2), new Point(0, Height));
                    path.AddLine(new Point(0, Height), new Point());
                }
                else if (Direction == eDirection.Top)
                {
                    path.AddLine(new Point(0, Height), new Point(Width / 2, 0));
                    path.AddLine(new Point(Width / 2, 0), new Point(Width, Height));
                    path.AddLine(new Point(Width, Height), new Point(0, Height));
                }
                else if (Direction == eDirection.Bottom)
                {
                    path.AddLine(new Point(), new Point(Width, 0));
                    path.AddLine(new Point(Width, 0), new Point(Width / 2, Height));
                    path.AddLine(new Point(Width / 2, Height), new Point());
                }

                Region = new System.Drawing.Region(path);
            }
        }

        protected override void OnLocationChanged(System.EventArgs e)
        {
            Invalidate();
            base.OnLocationChanged(e);
        }
        protected override void OnResize(System.EventArgs e)
        {
            AutoSize = false;
            UpdateArrowRegion();

            base.OnResize(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            try
            {
                if (RenderImage != null)
                {
                    e.Graphics.DrawImage(RenderImage,
                    new Rectangle(new Point(), Size),
                    new Rectangle(new Point(0, Location.Y), new Size(1,Height)), GraphicsUnit.Pixel);
                }
                else
                {
                    base.OnPaint(e);
                }
            }
            catch
            {
                 base.OnPaint(e);
            }
        }



    }
}
