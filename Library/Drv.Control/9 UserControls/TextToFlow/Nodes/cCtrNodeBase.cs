using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ControlTreeView;

namespace TextToFlow
{
    [DesignTimeVisible(false)] 
    public partial class cCtrNodeBase: cNodeControl
    {
        protected GraphicsPath mShapePath;
        protected SizeF mTextSize;
        protected StringFormat mStrFormat;

        protected Rectangle TextArea 
        {
            get
            {
                return new Rectangle(1,1, Width -2, Height - 2);
            }
        }

        public int TabLevel {get; set; }

        public cCtrNodeBase(string pText)
        {
            InitializeComponent();
            MinimumSize = new Size(100, 50);

            mStrFormat = new StringFormat()
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            Text = pText;
            //UpdateSize();
        }

        private void UpdateSize(Graphics pG)
        {
            if (string.IsNullOrWhiteSpace(Text) == false)
            {
                SizeF tSize = pG.MeasureString(Text, Font);
                if (mTextSize != tSize)
                {
                    mTextSize = tSize;
                    MinimumSize = new Size(100, 50);
                }
                    mShapePath = CreatePath(TextArea);
                    Size = new SizeF(mTextSize.Width + 10, mTextSize.Height + 20).ToSize();
            }
        }
        public void UpdateSize()
        {
           UpdateSize(CreateGraphics());
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle textRegion = TextArea;

            UpdateSize(e.Graphics);
           
            if (mShapePath == null)
                return;
            using (LinearGradientBrush b = new LinearGradientBrush(textRegion, Color.White, Color.Silver, LinearGradientMode.Vertical))
            {
                e.Graphics.FillPath(b, mShapePath);
            }

            e.Graphics.DrawPath(Pens.Black, mShapePath);
            e.Graphics.DrawString(Text, Font, Brushes.DimGray, textRegion, mStrFormat);

        }

        protected virtual GraphicsPath CreatePath(Rectangle pRect)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddRectangle(pRect);
            return path;
        }

    }
}
