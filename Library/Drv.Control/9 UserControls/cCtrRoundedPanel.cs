using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Drv.Control
{
    /// <summary>
    /// A double-buffered panel with rounded corners. Child controls are clipped
    /// to the rounded region. Dimensions are in client pixels.
    /// </summary>
    [ToolboxItem(true)]
    public class cCtrRoundedPanel : Panel
    {
        private int mCornerRadius = 12;
        private int mBorderWidth = 1;
        private Color mBorderColor = Color.FromArgb(55, 73, 94);
        private Region mRoundedRegion;

        public cCtrRoundedPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw
                | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.FromArgb(22, 32, 46);
            Size = new Size(240, 160);
            UpdateRoundedRegion();
        }

        [Category("Appearance")]
        [Description("Corner radius in client pixels. Zero creates square corners.")]
        [DefaultValue(12)]
        public int CornerRadius
        {
            get { return mCornerRadius; }
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(value));
                if (mCornerRadius == value) return;
                mCornerRadius = value;
                UpdateRoundedRegion();
                Invalidate();
            }
        }

        [Category("Appearance")]
        [Description("Border thickness in client pixels. Zero hides the border.")]
        [DefaultValue(1)]
        public int BorderWidth
        {
            get { return mBorderWidth; }
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(value));
                if (mBorderWidth == value) return;
                mBorderWidth = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        [DefaultValue(typeof(Color), "55, 73, 94")]
        public Color BorderColor
        {
            get { return mBorderColor; }
            set
            {
                if (mBorderColor == value) return;
                mBorderColor = value;
                Invalidate();
            }
        }

        // Use BorderWidth/BorderColor instead of the native rectangular border.
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new BorderStyle BorderStyle
        {
            get { return base.BorderStyle; }
            set { base.BorderStyle = System.Windows.Forms.BorderStyle.None; }
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            UpdateRoundedRegion();
            base.OnSizeChanged(e);
        }

        private void UpdateRoundedRegion()
        {
            Region next = null;
            if (mCornerRadius > 0 && ClientSize.Width > 0 && ClientSize.Height > 0)
            {
                using (GraphicsPath path = CreateRoundedPath(
                    new RectangleF(0, 0, ClientSize.Width, ClientSize.Height), mCornerRadius))
                    next = new Region(path);
            }

            Region previous = mRoundedRegion;
            Region = next;
            mRoundedRegion = next;
            if (previous != null) previous.Dispose();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (mBorderWidth > 0 && ClientSize.Width > 1 && ClientSize.Height > 1)
            {
                // Keep the entire stroke within the client area, including on
                // very small controls or with an oversized configured border.
                float width = Math.Min(mBorderWidth, Math.Min(ClientSize.Width, ClientSize.Height) - 1);
                float inset = width / 2f;
                var bounds = new RectangleF(inset, inset,
                    ClientSize.Width - width, ClientSize.Height - width);
                float radius = Math.Min(mCornerRadius, Math.Min(ClientSize.Width, ClientSize.Height) / 2f);
                GraphicsState state = e.Graphics.Save();
                try
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    using (GraphicsPath path = CreateRoundedPath(bounds, Math.Max(0, radius - inset)))
                    using (var pen = new Pen(mBorderColor, width))
                        e.Graphics.DrawPath(pen, path);
                }
                finally
                {
                    e.Graphics.Restore(state);
                }
            }
            base.OnPaint(e);
        }

        private static GraphicsPath CreateRoundedPath(RectangleF bounds, float radius)
        {
            var path = new GraphicsPath();
            radius = Math.Min(radius, Math.Min(bounds.Width, bounds.Height) / 2f);
            if (radius <= 0)
                path.AddRectangle(bounds);
            else
            {
                float diameter = radius * 2;
                path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
                path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
                path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
            }
            return path;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && mRoundedRegion != null)
            {
                Region previous = mRoundedRegion;
                mRoundedRegion = null;
                Region = null;
                previous.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
