using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Drv.Control
{
    public partial class cCtrEffectGroupBox : GroupBox
    {
        #region < Fields >
        private bool mDrawBorder;
        private int mBorderRadius;
        private readonly Pen mBorderPen;
        private readonly SolidBrush mBackgroundBrush;
        private readonly Pen mHeaderBorderColor;
        private readonly SolidBrush mHeaderBackgroundColor;
        private readonly SolidBrush mHeaderTextBrush;
        private readonly StringFormat mStringFormat;
        private int mHeaderBorderRadius;
        private eGroupBoxBorderType mBorderType;
        #endregion

        #region < Properties >
        [Browsable(true), Description("그룹박스 테두리 그리기 여부를 설정합니다.")]
        [Category("확장 스타일")]
        public bool DrawBorder
        {
            get { return mDrawBorder; }
            set { mDrawBorder = value; Invalidate(); }
        }

        [Browsable(true), Description("그룹박스 테두리 그리기 여부를 설정합니다.")]
        [Category("확장 스타일")]
        public int BorderRadius
        {
            get { return mBorderRadius; }
            set { mBorderRadius = value; Invalidate(); }
        }

        [Browsable(true), Description("그룹박스 테두리 색상을 가져오거나 설정합니다.")]
        [Category("확장 스타일")]
        public Color BorderColor
        {
            get { return mBorderPen.Color; }
            set { mBorderPen.Color = value; Invalidate(); }
        }

        [Browsable(true), Description("그룹박스 배경 색상을 가져오거나 설정합니다.")]
        [Category("확장 스타일")]
        public Color BackgroundColor
        {
            get { return mBackgroundBrush.Color; }
            set { mBackgroundBrush.Color = value; Invalidate(); }
        }

        [Browsable(true), Description("그룹박스 헤더 테두리 색상을 가져오거나 설정합니다.")]
        [Category("확장 스타일")]
        public Color HeaderBorderColor
        {
            get { return mHeaderBorderColor.Color; }
            set { mHeaderBorderColor.Color = value; Invalidate(); }
        }

        [Browsable(true), Description("그룹박스 헤더 배경 색상을 가져오거나 설정합니다.")]
        [Category("확장 스타일")]
        public Color HeaderBackgroundColor
        {
            get { return mHeaderBackgroundColor.Color; }
            set { mHeaderBackgroundColor.Color = value; Invalidate(); }
        }

        [Browsable(true), Description("그룹박스 헤더 텍스트 색상을 가져오거나 설정합니다.")]
        [Category("확장 스타일")]
        public Color HeaderTextColor
        {
            get { return mHeaderTextBrush.Color; }
            set { mHeaderTextBrush.Color = value; Invalidate(); }
        }

        [Browsable(true), Description("그룹박스 헤더 텍스트 색상을 가져오거나 설정합니다.")]
        [Category("확장 스타일")]
        public int HeaderBorderRadius
        {
            get { return mHeaderBorderRadius; }
            set { mHeaderBorderRadius = value; Invalidate(); }
        }

        [Browsable(true), Description("그룹박스 헤더 텍스트 색상을 가져오거나 설정합니다.")]
        [Category("확장 스타일")]
        public eGroupBoxBorderType BorderType
        {
            get { return mBorderType; }
            set { mBorderType = value; Invalidate(); }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] 
        [Obsolete("BackColor 속성은 구현되지 않습니다.", true)]
        public new Color BackColor 
        { 

            get { return base.BackColor; }
            set { ; }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Obsolete("BackgroundImage 속성은 구현되지 않습니다.", true)]
        public new Image BackgroundImage
        {
            get { return base.BackgroundImage; }
            set { ; }
        }
        #endregion

        #region < Constructors >
        public cCtrEffectGroupBox()
        {
            InitializeComponent();

            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            UpdateStyles();

            Size = new Size(200, 100);

            mBorderRadius = 5;
            mHeaderBorderRadius = 1;

            mBorderPen = new Pen(Color.Black);
            mBackgroundBrush = new SolidBrush(Color.Transparent);
            mHeaderBorderColor = new Pen(Color.Black);
            mHeaderBackgroundColor = new SolidBrush(Color.White);
            mHeaderTextBrush = new SolidBrush(Color.Black);
            mBorderType = eGroupBoxBorderType.None;
            
            mStringFormat = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };

            Paint += OnGroupBoxPaint;
        }
        #endregion

        #region < Event Methods >
        public void OnGroupBoxPaint(object sender, PaintEventArgs e)
        {
            Graphics graphis = e.Graphics;
            graphis.FillRectangle(mBackgroundBrush, 0, 0, Width, Height);
            graphis.SmoothingMode = SmoothingMode.AntiAlias;

            int nTextWidth = Convert.ToInt32(graphis.MeasureString(Text, Font).Width);
            int nTextHeight = Convert.ToInt32(graphis.MeasureString(Text, Font).Height);

            int nPosY = Convert.ToInt32(nTextHeight / 2);
            int nHeight = Height - 1 - Convert.ToInt32(nTextHeight / 2);
            Rectangle rtBorderRectangle = new Rectangle(0, nPosY, Width - 1, nHeight);

            using (GraphicsPath graphicsPen = new GraphicsPath())
            {
                if (mBorderType.Equals(eGroupBoxBorderType.RoundRectangle))
                {
                    int nRadius = BorderRadius;
                    graphicsPen.AddArc(rtBorderRectangle.Right - nRadius, rtBorderRectangle.Y, nRadius, nRadius, 270, 90);
                    graphicsPen.AddArc(rtBorderRectangle.Right - nRadius, rtBorderRectangle.Bottom - nRadius, nRadius, nRadius, 0, 90);
                    graphicsPen.AddArc(rtBorderRectangle.X, rtBorderRectangle.Bottom - nRadius, nRadius, nRadius, 90, 90);
                    graphicsPen.AddArc(rtBorderRectangle.X, rtBorderRectangle.Y, nRadius, nRadius, 180, 90);
                    graphicsPen.CloseFigure();
                }
                else
                    graphicsPen.AddRectangle(rtBorderRectangle);
                
                graphis.FillPath(mBackgroundBrush, graphicsPen);

                if (DrawBorder)
                    graphis.DrawPath(mBorderPen, graphicsPen);
            }

            if (nTextWidth > 0 & nTextHeight > 0)
            {
                Rectangle rtTextAngle = new Rectangle(7, 0, Width - 15, nTextHeight + 2);

                using (GraphicsPath graphicsPen = new GraphicsPath())
                {
                    if (mBorderType.Equals(eGroupBoxBorderType.RoundRectangle))
                    {
                        int nRadius = HeaderBorderRadius;
                        graphicsPen.AddArc(rtTextAngle.Right - nRadius, rtTextAngle.Y, nRadius, nRadius, 270, 90);
                        graphicsPen.AddArc(rtTextAngle.Right - nRadius, rtTextAngle.Bottom - nRadius, nRadius, nRadius, 0, 90);
                        graphicsPen.AddArc(rtTextAngle.X, rtTextAngle.Bottom - nRadius, nRadius, nRadius, 90, 90);
                        graphicsPen.AddArc(rtTextAngle.X, rtTextAngle.Y, nRadius, nRadius, 180, 90);
                        graphicsPen.CloseFigure();
                    }
                    else
                        graphicsPen.AddRectangle(rtTextAngle);

                    graphis.FillPath(mHeaderBackgroundColor, graphicsPen);
                    graphis.DrawPath(mHeaderBorderColor, graphicsPen);
                }

                graphis.DrawString(Text, Font, mHeaderTextBrush, rtTextAngle, mStringFormat);
            }
        }
        #endregion
    }
}
