using DownloadControls.ToggleSwitch.Renders;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;


/**********************************************************************************/
/*                          ToggleSwitch - Version  1.1                           */
/**********************************************************************************/
/*   http://www.codeproject.com/Articles/1029499/ToggleSwitch-Winforms-Control    */
/**********************************************************************************/


namespace DownloadControls.ToggleSwitch
{
    [DefaultValue("Checked"), DefaultEvent("CheckedChanged"), ToolboxBitmap(typeof(CheckBox))]
    public class cCtrSwitch : Control
    {
        #region Delegate and Event declarations

        public delegate void CheckedChangedDelegate(object sender, EventArgs e);
        [Description("Raised when the ToggleSwitch has changed state")]
        public event CheckedChangedDelegate CheckedChanged;

        public delegate void BeforeRenderingDelegate(object sender, cBeforeRenderingEventArgs e);
        [Description("Raised when the ToggleSwitch renderer is changed")]
        public event BeforeRenderingDelegate BeforeRendering;

        #endregion Delegate and Event declarations

        #region Enums

        public enum eToggleSwitchStyle
        {
            Metro,
            Android,
            IOS5,
            BrushedMetal,
            OSX,
            Carbon,
            Iphone,
            Fancy,
            Modern,
            PlainAndSimpel
        }

        public enum eToggleSwitchAlignment
        {
            Near,
            Center,
            Far
        }

        public enum eToggleSwitchButtonAlignment
        {
            Left,
            Center,
            Right
        }

        #endregion Enums

        #region Private Members

        private readonly Timer mAnimationTimer = new Timer();
        private cToggleSwitchRendererBase mRenderer;

        private eToggleSwitchStyle mStyle = eToggleSwitchStyle.Metro;
        private bool mChecked = false;
        private bool mMoving = false;
        private bool mAnimating = false;
        private bool mAnimationResult = false;
        private int  mAnimationTarget = 0;
        private bool mUseAnimation = true;
        private int  mAnimationInterval = 1;
        private int  mAnimationStep = 10;
        private bool mAllowUserChange = true;

        private bool mIsLeftFieldHovered = false;
        private bool mIsButtonHovered = false;
        private bool mIsRightFieldHovered = false;
        private bool mIsLeftFieldPressed = false;
        private bool mIsButtonPressed = false;
        private bool mIsRightFieldPressed = false;

        private int  mButtonValue = 0;
        private int  mSavedButtonValue = 0;
        private int  mXOffset = 0;
        private int  mXValue = 0;
        private int  mThresholdPercentage = 50;
        private bool mGrayWhenDisabled = true;
        private bool mToggleOnButtonClick = true;
        private bool mToggleOnSideClick = true;

        private MouseEventArgs mLastMouseEventArgs = null;

        private bool                         mButtonScaleImage;
        private eToggleSwitchButtonAlignment mButtonAlignment = eToggleSwitchButtonAlignment.Center;
        private Image                        mButtonImage = null;

        private string                       mOffText = "";
        private Color                        mOffForeColor = Color.Black;
        private Font                         mOffFont;
        private Image                        mOffSideImage = null;
        private bool                         mOffSideScaleImage;
        private eToggleSwitchAlignment       mOffSideAlignment = eToggleSwitchAlignment.Center;
        private Image                        mOffButtonImage = null;
        private bool                         mOffButtonScaleImage;
        private eToggleSwitchButtonAlignment mOffButtonAlignment = eToggleSwitchButtonAlignment.Center;

        private string                       mOnText = "";
        private Color                        mOnForeColor = Color.Black;
        private Font                         mOnFont;
        private Image                        mOnSideImage = null;
        private bool                         mOnSideScaleImage;
        private eToggleSwitchAlignment       mOnSideAlignment = eToggleSwitchAlignment.Center;
        private Image                        mOnButtonImage = null;
        private bool                         mOnButtonScaleImage;
        private eToggleSwitchButtonAlignment mOnButtonAlignment = eToggleSwitchButtonAlignment.Center;

        #endregion Private Members

        #region Constructor Etc.

        public cCtrSwitch()
        {
            SetStyle(ControlStyles.ResizeRedraw |
                        ControlStyles.SupportsTransparentBackColor |
                        ControlStyles.AllPaintingInWmPaint |
                        ControlStyles.UserPaint |
                        ControlStyles.OptimizedDoubleBuffer |
                        ControlStyles.DoubleBuffer, true);

            OnFont = base.Font;
            OffFont = base.Font;

            SetRenderer(new  cToggleSwitchCarbonRenderer());

            mAnimationTimer.Enabled = false;
            mAnimationTimer.Interval = mAnimationInterval;
            mAnimationTimer.Tick += AnimationTimer_Tick;
        }

        public void SetRenderer(cToggleSwitchRendererBase renderer)
        {
            renderer.SetToggleSwitch(this);
            mRenderer = renderer;

            if (mRenderer != null)
                Refresh();
        }

        #endregion Constructor Etc.

        #region Public Properties

        [Bindable(false)]
        [DefaultValue(typeof(eToggleSwitchStyle), "Metro")]
        [Category("Appearance")]
        [Description("Gets or sets the style of the ToggleSwitch")]
        public eToggleSwitchStyle Style
        {
            get { return mStyle; }
            set
            {
                if (value != mStyle)
                {
                    mStyle = value;

                    switch (mStyle)
                    {
                        case eToggleSwitchStyle.Metro:
                            SetRenderer(new cToggleSwitchMetroRenderer());
                            break;
                        case eToggleSwitchStyle.Android:
                            SetRenderer(new cToggleSwitchAndroidRenderer());
                            break;
                        case eToggleSwitchStyle.IOS5:
                            SetRenderer(new cToggleSwitchIOS5Renderer());
                            break;
                        case eToggleSwitchStyle.BrushedMetal:
                            SetRenderer(new cToggleSwitchBrushedMetalRenderer());
                            break;
                        case eToggleSwitchStyle.OSX:
                            SetRenderer(new cToggleSwitchOSXRenderer());
                            break;
                        case eToggleSwitchStyle.Carbon:
                            SetRenderer(new cToggleSwitchCarbonRenderer());
                            break;
                        case eToggleSwitchStyle.Iphone:
                            SetRenderer(new cToggleSwitchIphoneRenderer());
                            break;
                        case eToggleSwitchStyle.Fancy:
                            SetRenderer(new cToggleSwitchFancyRenderer());
                            break;
                        case eToggleSwitchStyle.Modern:
                            SetRenderer(new cToggleSwitchModernRenderer());
                            break;
                        case eToggleSwitchStyle.PlainAndSimpel:
                            SetRenderer(new cToggleSwitchPlainAndSimpleRenderer());
                            break;
                    }
                }

                Refresh();
            }
        }

        [Bindable(true)]
        [DefaultValue(false)]
        [Category("Data")]
        [Description("Gets or sets the Checked value of the ToggleSwitch")]
        public bool Checked
        {
            get { return mChecked; }
            set
            {
                if (value != mChecked)
                {
                    while (mAnimating)
                    {
                        Application.DoEvents();
                    }

                    if (value == true)
                    {
                        int buttonWidth = mRenderer.GetButtonWidth();
                        mAnimationTarget = Width - buttonWidth;
                        BeginAnimation(true);
                    }
                    else
                    {
                        mAnimationTarget = 0;
                        BeginAnimation(false);
                    }
                }
            }
        }

        [Bindable(true)]
        [DefaultValue(true)]
        [Category("Behavior")]
        [Description("Gets or sets whether the user can change the value of the button or not")]
        public bool AllowUserChange
        {
            get { return mAllowUserChange; }
            set { mAllowUserChange = value; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CheckedString
        {
            get
            {
                return Checked ? (string.IsNullOrEmpty(OnText) ? "ON" : OnText) : (string.IsNullOrEmpty(OffText) ? "OFF" : OffText);
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Rectangle ButtonRectangle
        {
            get
            {
                return mRenderer.GetButtonRectangle();
            }
        }

        [Bindable(false)]
        [DefaultValue(true)]
        [Category("Appearance")]
        [Description("Gets or sets if the ToggleSwitch should be grayed out when disabled")]
        public bool GrayWhenDisabled
        {
            get { return mGrayWhenDisabled; }
            set
            {
                if (value != mGrayWhenDisabled)
                {
                    mGrayWhenDisabled = value;

                    if (!Enabled)
                        Refresh();
                }
            }
        }

        [Bindable(false)]
        [DefaultValue(true)]
        [Category("Behavior")]
        [Description("Gets or sets if the ToggleSwitch should toggle when the button is clicked")]
        public bool ToggleOnButtonClick
        {
            get { return mToggleOnButtonClick; }
            set { mToggleOnButtonClick = value; }
        }

        [Bindable(false)]
        [DefaultValue(true)]
        [Category("Behavior")]
        [Description("Gets or sets if the ToggleSwitch should toggle when the track besides the button is clicked")]
        public bool ToggleOnSideClick
        {
            get { return mToggleOnSideClick; }
            set { mToggleOnSideClick = value; }
        }

        [Bindable(false)]
        [DefaultValue(50)]
        [Category("Behavior")]
        [Description("Gets or sets how much the button need to be on the other side (in peercept) before it snaps")]
        public int ThresholdPercentage
        {
            get { return mThresholdPercentage; }
            set { mThresholdPercentage = value; }
        }

        [Bindable(false)]
        [DefaultValue(typeof(Color), "Black")]
        [Category("Appearance")]
        [Description("Gets or sets the forecolor of the text when Checked=false")]
        public Color OffForeColor
        {
            get { return mOffForeColor; }
            set
            {
                if (value != mOffForeColor)
                {
                    mOffForeColor = value;
                    Refresh();
                }
            }
        }

        [Bindable(false)]
        [DefaultValue(typeof(Font), "Microsoft Sans Serif, 8.25pt")]
        [Category("Appearance")]
        [Description("Gets or sets the font of the text when Checked=false")]
        public Font OffFont
        {
            get { return mOffFont; }
            set
            {
                if (!value.Equals(mOffFont))
                {
                    mOffFont = value;
                    Refresh();
                }
            }
        }

        [Bindable(false)]
        [DefaultValue("")]
        [Category("Appearance")]
        [Description("Gets or sets the text when Checked=true")]
        public string OffText
        {
            get { return mOffText; }
            set
            {
                if (value != mOffText)
                {
                    mOffText = value;
                    Refresh();
                }
            }
        }

        [Bindable(false)]
        [DefaultValue(null)]
        [Category("Appearance")]
        [Description("Gets or sets the side image when Checked=false - Note: Settings the OffSideImage overrules the OffText property. Only the image will be shown")]
        public Image OffSideImage
        {
            get { return mOffSideImage; }
            set
            {
                if (value != mOffSideImage)
                {
                    mOffSideImage = value;
                    Refresh();
                }
            }
        }

        [Bindable(false)]
        [DefaultValue(false)]
        [Category("Behavior")]
        [Description("Gets or sets whether the side image visible when Checked=false should be scaled to fit")]
        public bool OffSideScaleImageToFit
        {
            get { return mOffSideScaleImage; }
            set
            {
                if (value != mOffSideScaleImage)
                {
                    mOffSideScaleImage = value;
                    Refresh();
                }
            }
        }

        [Bindable(false)]
        [DefaultValue(typeof(eToggleSwitchAlignment), "Center")]
        [Category("Appearance")]
        [Description("Gets or sets how the text or side image visible when Checked=false should be aligned")]
        public eToggleSwitchAlignment OffSideAlignment
        {
            get { return mOffSideAlignment; }
            set
            {
                if (value != mOffSideAlignment)
                {
                    mOffSideAlignment = value;
                    Refresh();
                }
            }
        }

        [Bindable(false)]
        [DefaultValue(null)]
        [Category("Appearance")]
        [Description("Gets or sets the button image when Checked=false and ButtonImage is not set")]
        public Image OffButtonImage
        {
            get { return mOffButtonImage; }
            set
            {
                if (value != mOffButtonImage)
                {
                    mOffButtonImage = value;
                    Refresh();
                }
            }
        }

        [Bindable(false)]
        [DefaultValue(false)]
        [Category("Behavior")]
        [Description("Gets or sets whether the button image visible when Checked=false should be scaled to fit")]
        public bool OffButtonScaleImageToFit
        {
            get { return mOffButtonScaleImage; }
            set
            {
                if (value != mOffButtonScaleImage)
                {
                    mOffButtonScaleImage = value;
                    Refresh();
                }
            }
        }

        [Bindable(false)]
        [DefaultValue(typeof(eToggleSwitchButtonAlignment), "Center")]
        [Category("Appearance")]
        [Description("Gets or sets how the button image visible when Checked=false should be aligned")]
        public eToggleSwitchButtonAlignment OffButtonAlignment
        {
            get { return mOffButtonAlignment; }
            set
            {
                if (value != mOffButtonAlignment)
                {
                    mOffButtonAlignment = value;
                    Refresh();
                }
            }
        }

        [Bindable(false)]
        [DefaultValue(typeof(Color), "Black")]
        [Category("Appearance")]
        [Description("Gets or sets the forecolor of the text when Checked=true")]
        public Color OnForeColor
        {
            get { return mOnForeColor; }
            set
            {
                if (value != mOnForeColor)
                {
                    mOnForeColor = value;
                    Refresh();
                }
            }
        }

        [Bindable(false)]
        [DefaultValue(typeof(Font), "Microsoft Sans Serif, 8,25pt")]
        [Category("Appearance")]
        [Description("Gets or sets the font of the text when Checked=true")]
        public Font OnFont
        {
            get { return mOnFont; }
            set
            {
                if (!value.Equals(mOnFont))
                {
                    mOnFont = value;
                    Refresh();
                }
            }
        }

        [Bindable(false)]
        [DefaultValue("")]
        [Category("Appearance")]
        [Description("Gets or sets the text when Checked=true")]
        public string OnText
        {
            get { return mOnText; }
            set
            {
                if (value != mOnText)
                {
                    mOnText = value;
                    Refresh();
                }
            }
        }

        [Bindable(false)]
        [DefaultValue(null)]
        [Category("Appearance")]
        [Description("Gets or sets the side image visible when Checked=true - Note: Settings the OnSideImage overrules the OnText property. Only the image will be shown.")]
        public Image OnSideImage
        {
            get { return mOnSideImage; }
            set
            {
                if (value != mOnSideImage)
                {
                    mOnSideImage = value;
                    Refresh();
                }
            }
        }

        [Bindable(false)]
        [DefaultValue(false)]
        [Category("Behavior")]
        [Description("Gets or sets whether the side image visible when Checked=true should be scaled to fit")]
        public bool OnSideScaleImageToFit
        {
            get { return mOnSideScaleImage; }
            set
            {
                if (value != mOnSideScaleImage)
                {
                    mOnSideScaleImage = value;
                    Refresh();
                }
            }
        }

        [Bindable(false)]
        [DefaultValue(null)]
        [Category("Appearance")]
        [Description("Gets or sets the button image")]
        public Image ButtonImage
        {
            get { return mButtonImage; }
            set
            {
                if (value != mButtonImage)
                {
                    mButtonImage = value;
                    Refresh();
                }
            }
        }

        [Bindable(false)]
        [DefaultValue(false)]
        [Category("Behavior")]
        [Description("Gets or sets whether the button image should be scaled to fit")]
        public bool ButtonScaleImageToFit
        {
            get { return mButtonScaleImage; }
            set
            {
                if (value != mButtonScaleImage)
                {
                    mButtonScaleImage = value;
                    Refresh();
                }
            }
        }

        [Bindable(false)]
        [DefaultValue(typeof(eToggleSwitchButtonAlignment), "Center")]
        [Category("Appearance")]
        [Description("Gets or sets how the button image should be aligned")]
        public eToggleSwitchButtonAlignment ButtonAlignment
        {
            get { return mButtonAlignment; }
            set
            {
                if (value != mButtonAlignment)
                {
                    mButtonAlignment = value;
                    Refresh();
                }
            }
        }

        [Bindable(false)]
        [DefaultValue(typeof(eToggleSwitchAlignment), "Center")]
        [Category("Appearance")]
        [Description("Gets or sets how the text or side image visible when Checked=true should be aligned")]
        public eToggleSwitchAlignment OnSideAlignment
        {
            get { return mOnSideAlignment; }
            set
            {
                if (value != mOnSideAlignment)
                {
                    mOnSideAlignment = value;
                    Refresh();
                }
            }
        }
        
        [Bindable(false)]
        [DefaultValue(null)]
        [Category("Appearance")]
        [Description("Gets or sets the button image visible when Checked=true and ButtonImage is not set")]
        public Image OnButtonImage
        {
            get { return mOnButtonImage; }
            set
            {
                if (value != mOnButtonImage)
                {
                    mOnButtonImage = value;
                    Refresh();
                }
            }
        }

        [Bindable(false)]
        [DefaultValue(false)]
        [Category("Behavior")]
        [Description("Gets or sets whether the button image visible when Checked=true should be scaled to fit")]
        public bool OnButtonScaleImageToFit
        {
            get { return mOnButtonScaleImage; }
            set
            {
                if (value != mOnButtonScaleImage)
                {
                    mOnButtonScaleImage = value;
                    Refresh();
                }
            }
        }

        [Bindable(false)]
        [DefaultValue(typeof(eToggleSwitchButtonAlignment), "Center")]
        [Category("Appearance")]
        [Description("Gets or sets how the button image visible when Checked=true should be aligned")]
        public eToggleSwitchButtonAlignment OnButtonAlignment
        {
            get { return mOnButtonAlignment; }
            set
            {
                if (value != mOnButtonAlignment)
                {
                    mOnButtonAlignment = value;
                    Refresh();
                }
            }
        }

        [Bindable(false)]
        [DefaultValue(true)]
        [Category("Behavior")]
        [Description("Gets or sets whether the toggle change should be animated or not")]
        public bool UseAnimation
        {
            get { return mUseAnimation; }
            set { mUseAnimation = value; }
        }

        [Bindable(false)]
        [DefaultValue(1)]
        [Category("Behavior")]
        [Description("Gets or sets the interval in ms between animation frames")]
        public int AnimationInterval
        {
            get { return mAnimationInterval; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException("AnimationInterval must larger than zero!");
                }

                mAnimationInterval = value;
            }
        }

        [Bindable(false)]
        [DefaultValue(10)]
        [Category("Behavior")]
        [Description("Gets or sets the step in pixes the button shouldbe moved between each animation interval")]
        public int AnimationStep
        {
            get { return mAnimationStep; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException("AnimationStep must larger than zero!");
                }

                mAnimationStep = value;
            }
        }

        #region Hidden Base Properties

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new string Text
        {
            get { return ""; }
            set { base.Text = ""; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new Color ForeColor
        {
            get { return Color.Black; }
            set { base.ForeColor = Color.Black; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new Font Font
        {
            get { return base.Font; }
            set { base.Font = new Font(base.Font, FontStyle.Regular); }
        }

        #endregion Hidden Base Properties

        #endregion Public Properties

        #region Internal Properties

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal bool IsButtonHovered
        {
            get { return mIsButtonHovered && !mIsButtonPressed; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal bool IsButtonPressed
        {
            get { return mIsButtonPressed; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal bool IsLeftSideHovered
        {
            get { return mIsLeftFieldHovered && !mIsLeftFieldPressed; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal bool IsLeftSidePressed
        {
            get { return mIsLeftFieldPressed; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal bool IsRightSideHovered
        {
            get { return mIsRightFieldHovered && !mIsRightFieldPressed; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal bool IsRightSidePressed
        {
            get { return mIsRightFieldPressed; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal int ButtonValue
        {
            get
            {
                if (mAnimating || mMoving)
                    return mButtonValue;
                else if (mChecked)
                    return Width - mRenderer.GetButtonWidth();
                else
                    return 0;
            }
            set
            {
                if (value != mButtonValue)
                {
                    mButtonValue = value;
                    Refresh();
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal bool IsButtonOnLeftSide
        {
            get { return (ButtonValue <= 0); }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal bool IsButtonOnRightSide
        {
            get { return (ButtonValue >= (Width - mRenderer.GetButtonWidth())); }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal bool IsButtonMovingLeft
        {
            get { return (mAnimating && !IsButtonOnLeftSide && mAnimationResult == false); }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal bool IsButtonMovingRight
        {
            get { return (mAnimating && !IsButtonOnRightSide && mAnimationResult == true); }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal bool AnimationResult
        {
            get { return mAnimationResult; }
        }

        #endregion Private Properties

        #region Overridden Control Methods

        protected override Size DefaultSize
        {
            get { return new Size(50, 19); }
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            pevent.Graphics.ResetClip();

            base.OnPaintBackground(pevent);

            if (mRenderer != null)
                mRenderer.RenderBackground(pevent);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.ResetClip();

            base.OnPaint(e);

            if (mRenderer != null)
            {
                BeforeRendering?.Invoke(this, new cBeforeRenderingEventArgs(mRenderer));

                mRenderer.RenderControl(e);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            mLastMouseEventArgs = e;

            int buttonWidth = mRenderer.GetButtonWidth();
            Rectangle buttonRectangle = mRenderer.GetButtonRectangle(buttonWidth);

            if (mMoving)
            {
                int val = mXValue + (e.Location.X - mXOffset);

                if (val < 0)
                    val = 0;

                if (val > Width - buttonWidth)
                    val = Width - buttonWidth;

                ButtonValue = val;
                Refresh();
                return;
            }

            if (buttonRectangle.Contains(e.Location))
            {
                mIsButtonHovered = true;
                mIsLeftFieldHovered = false;
                mIsRightFieldHovered = false;
            }
            else
            {
                if (e.Location.X > buttonRectangle.X + buttonRectangle.Width)
                {
                    mIsButtonHovered = false;
                    mIsLeftFieldHovered = false;
                    mIsRightFieldHovered = true;
                }
                else if (e.Location.X < buttonRectangle.X)
                {
                    mIsButtonHovered = false;
                    mIsLeftFieldHovered = true;
                    mIsRightFieldHovered = false;
                }
            }

            Refresh();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (mAnimating || !AllowUserChange)
                return;

            int buttonWidth = mRenderer.GetButtonWidth();
            Rectangle buttonRectangle = mRenderer.GetButtonRectangle(buttonWidth);
            
            mSavedButtonValue = ButtonValue;

            if (buttonRectangle.Contains(e.Location))
            {
                mIsButtonPressed = true;
                mIsLeftFieldPressed = false;
                mIsRightFieldPressed = false;

                mMoving = true;
                mXOffset = e.Location.X;
                mButtonValue = buttonRectangle.X;
                mXValue = ButtonValue;
            }
            else
            {
                if (e.Location.X > buttonRectangle.X + buttonRectangle.Width)
                {
                    mIsButtonPressed = false;
                    mIsLeftFieldPressed = false;
                    mIsRightFieldPressed = true;
                }
                else if (e.Location.X < buttonRectangle.X)
                {
                    mIsButtonPressed = false;
                    mIsLeftFieldPressed = true;
                    mIsRightFieldPressed = false;
                }
            }

            Refresh();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (mAnimating || !AllowUserChange)
                return;

            int buttonWidth = mRenderer.GetButtonWidth();

            bool wasLeftSidePressed = IsLeftSidePressed;
            bool wasRightSidePressed = IsRightSidePressed;

            mIsButtonPressed = false;
            mIsLeftFieldPressed = false;
            mIsRightFieldPressed = false;

            if (mMoving)
            {
                int percentage = (int)((100*(double)ButtonValue)/((double) Width - (double) buttonWidth));

                if (mChecked)
                {
                    if (percentage <= (100 - mThresholdPercentage))
                    {
                        mAnimationTarget = 0;
                        BeginAnimation(false);
                    }
                    else if (ToggleOnButtonClick && mSavedButtonValue == ButtonValue)
                    {
                        mAnimationTarget = 0;
                        BeginAnimation(false);
                    }
                    else
                    {
                        mAnimationTarget = Width - buttonWidth;
                        BeginAnimation(true);
                    }
                }
                else
                {
                    if (percentage >= mThresholdPercentage)
                    {
                        mAnimationTarget = Width - buttonWidth;
                        BeginAnimation(true);
                    }
                    else if (ToggleOnButtonClick && mSavedButtonValue == ButtonValue)
                    {
                        mAnimationTarget = Width - buttonWidth;
                        BeginAnimation(true);
                    }
                    else
                    {
                        mAnimationTarget = 0;
                        BeginAnimation(false);
                    }
                }

                mMoving = false;
                return;
            }

            if (IsButtonOnRightSide)
            {
                mButtonValue = Width - buttonWidth;
                mAnimationTarget = 0;
            }
            else
            {
                mButtonValue = 0;
                mAnimationTarget = Width - buttonWidth;
            }

            if (wasLeftSidePressed && ToggleOnSideClick)
            {
                SetValueInternal(false);
            }
            else if (wasRightSidePressed && ToggleOnSideClick)
            {
                SetValueInternal(true);
            }

            Refresh();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            mIsButtonHovered = false;
            mIsLeftFieldHovered = false;
            mIsRightFieldHovered = false;
            mIsButtonPressed = false;
            mIsLeftFieldPressed = false;
            mIsRightFieldPressed = false;

            Refresh();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Refresh();
        }

        protected override void OnRegionChanged(EventArgs e)
        {
            base.OnRegionChanged(e);
            Refresh();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            if (mAnimationTarget > 0)
            {
                int buttonWidth = mRenderer.GetButtonWidth();
                mAnimationTarget = Width - buttonWidth;
            }
            
            base.OnSizeChanged(e);
        }

        #endregion Overridden Control Methods

        #region Private Methods

        private void SetValueInternal(bool checkedValue)
        {
            if (checkedValue == mChecked)
                return;

            while (mAnimating)
            {
                Application.DoEvents();
            }

            BeginAnimation(checkedValue);
        }

        private void BeginAnimation(bool checkedValue)
        {
            mAnimating = true;
            mAnimationResult = checkedValue;

            if (mAnimationTimer != null && mUseAnimation)
            {
                mAnimationTimer.Interval = mAnimationInterval;
                mAnimationTimer.Enabled = true;
            }
            else
            {
                AnimationComplete();       
            }
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            mAnimationTimer.Enabled = false;

            int newButtonValue;


            bool animationDone;
            if (IsButtonMovingRight)
            {
                newButtonValue = ButtonValue + mAnimationStep;

                if (newButtonValue > mAnimationTarget)
                    newButtonValue = mAnimationTarget;

                ButtonValue = newButtonValue;

                animationDone = ButtonValue >= mAnimationTarget;
            }
            else
            {
                newButtonValue = ButtonValue - mAnimationStep;

                if (newButtonValue < mAnimationTarget)
                    newButtonValue = mAnimationTarget;

                ButtonValue = newButtonValue;

                animationDone = ButtonValue <= mAnimationTarget;
            }

            if (animationDone)
                AnimationComplete();
            else
                mAnimationTimer.Enabled = true;
        }

        private void AnimationComplete()
        {
            mAnimating = false;
            mMoving = false;
            mChecked = mAnimationResult;

            mIsButtonHovered = false;
            mIsButtonPressed = false;
            mIsLeftFieldHovered = false;
            mIsLeftFieldPressed = false;
            mIsRightFieldHovered = false;
            mIsRightFieldPressed = false;

            Refresh();

            CheckedChanged?.Invoke(this, new EventArgs());

            if (mLastMouseEventArgs != null)
                OnMouseMove(mLastMouseEventArgs);

            mLastMouseEventArgs = null;
        }

        #endregion Private Methods
    }
}
