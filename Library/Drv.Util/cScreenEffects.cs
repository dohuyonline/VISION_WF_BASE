using BigMansStuff.LocusEffects;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Drv.Util
{
    public class cScreenEffects
    {
        public enum eEffectType
        {
            FullTextLocusEffect,

            BeaconLocusEffect,

            TextLocusEffect,

            BitmapLocusEffect
        }

        private readonly TextLocusEffect      mDefaultLocusEffectText = new TextLocusEffect();
        private readonly BitmapLocusEffect    mImageEffect            = new BitmapLocusEffect();
        private readonly LocusEffectsProvider mLocusEffectsProvider;
        private readonly TextLocusEffect      mScreenTextEffect       = new TextLocusEffect();                                    
        private BeaconLocusEffect             mBeacon                 = new BeaconLocusEffect(); 
        private BaseLocusEffect               mEffect;

        public bool Active = true;

        public cScreenEffects(IContainer pComponents, int pFramesPerSecond)
        {
            // 스크린 텍스트 등록
            mLocusEffectsProvider = new LocusEffectsProvider(pComponents);
            mLocusEffectsProvider.Initialize();

            mLocusEffectsProvider.FramesPerSecond = pFramesPerSecond;
            mDefaultLocusEffectText.Name          = "DefaultLocusEffectText";
            mScreenTextEffect.Name                = "FullScreenText";
            mBeacon.Name                          = "CustomBeacon_Shrinking";

            mLocusEffectsProvider.AddLocusEffect(mScreenTextEffect);
            mLocusEffectsProvider.AddLocusEffect(mBeacon);
            mLocusEffectsProvider.AddLocusEffect(mDefaultLocusEffectText);
        }


        /// <summary>
        ///     풀스크린 텍스트 설정
        /// </summary>
        /// <param name="pText"></param>
        /// <param name="pSe"></param>
        /// <param name="pFont"></param>
        /// <param name="pAngle"></param>
        public void SetTextEffect(string pText, Color[] pSe, Font pFont, int pAngle)
        {
            mScreenTextEffect.Text                = pText;
            mScreenTextEffect.AnimationStartColor = pSe[0];
            mScreenTextEffect.AnimationEndColor   = pSe[1];
            mScreenTextEffect.AnchoringMode       = AnchoringMode.CenterMonitor;
            mScreenTextEffect.Font                = pFont;
            mScreenTextEffect.RotationAngle       = pAngle;
        }

        /// <summary>
        ///     init_BeaconEffect
        /// </summary>
        /// <param name="pStyle"></param>
        public void initBeaconEffect(BeaconEffectStyles pStyle)
        {
            mBeacon = new BeaconLocusEffect { Style = pStyle };

            if (pStyle == BeaconEffectStyles.Shrink)
            {
                mBeacon.InitialSize         = new Size(60, 60);
                mBeacon.AnimationTime       = 1500;
                mBeacon.AnimationStartColor = Color.Black;
                mBeacon.AnimationEndColor   = Color.LightBlue;
                mBeacon.AnimationOuterColor = Color.Crimson;
                mBeacon.BrokenRing          = true;
                mBeacon.RingWidth           = 5;
                mBeacon.OuterRingWidth      = 3;
                mBeacon.Rotate              = false;
                mBeacon.RotatationSpeed     = 120;
                mBeacon.ShowShadow          = true;
            }
            else if (pStyle == BeaconEffectStyles.None)
                mBeacon = new BeaconLocusEffect
                               {
                                   Name                = "CustomBeacon2",
                                   InitialSize         = new Size(100, 100),
                                   AnimationTime       = 2500,
                                   LeadInTime          = 0,
                                   LeadOutTime         = 0,
                                   AnimationStartColor = Color.HotPink,
                                   AnimationEndColor   = Color.HotPink,
                                   AnimationOuterColor = Color.Pink,
                                   RingWidth           = 6,
                                   OuterRingWidth      = 3,
                                   BodyFadeOut         = true,
                                   Style               = BeaconEffectStyles.HeartBeat
                               };
            else if (pStyle == BeaconEffectStyles.HeartBeat)
                mBeacon = new BeaconLocusEffect
                               {
                                   Name                = "CustomBeacon3",
                                   InitialSize         = new Size(100, 100),
                                   AnimationTime       = 2500,
                                   LeadInTime          = 0,
                                   LeadOutTime         = 0,
                                   AnimationStartColor = Color.Red,
                                   AnimationEndColor   = Color.DarkRed,
                                   AnimationOuterColor = Color.HotPink,
                                   RingWidth           = 6,
                                   OuterRingWidth      = 2,
                                   BodyFadeOut         = true,
                                   Style               = BeaconEffectStyles.HeartBeat
                               };
            mLocusEffectsProvider.AddLocusEffect(mBeacon);
        }

        /// <summary>
        ///     이미지 Effect
        /// </summary>
        /// <param name="pImg"></param>
        public void initImageEffect(Image pImg)
        {
            mImageEffect.Name                = "CustomImage";
            mImageEffect.AnimationStartColor = Color.DimGray;
            mImageEffect.AnimationEndColor   = Color.Lime;
            mImageEffect.AnimationTime       = 2500; // msec
            mImageEffect.Bitmap              = pImg as Bitmap;
            mImageEffect.ShadowOpacity       = 0; // %
            mImageEffect.ShadowOffset        = new Point(1, 1); // %
            mImageEffect.AnchoringMode       = AnchoringMode.CenterOffset;
            mImageEffect.AnchoringOffset     = new Point(0, 0);
            mImageEffect.MovementMode        = MovementMode.Custom;
            mImageEffect.LeadInTime          = 500;
            mImageEffect.BodyFadeOut         = true;
            mImageEffect.MovementAmplitude   = 10;

            mLocusEffectsProvider.AddLocusEffect(mImageEffect);
        }

        public void InitText(Font pFont)
        {
            InitText(Color.Red, Color.DarkRed, pFont);
        }

        public void InitText(Color pStartColor,Color pEndColor, Font pFont)
        {
            mDefaultLocusEffectText.AnimationStartColor = pStartColor;
            mDefaultLocusEffectText.AnimationEndColor   = pEndColor;
            mDefaultLocusEffectText.LeadInTime          = 500;
            mDefaultLocusEffectText.AnimationTime       = 1000;
            mDefaultLocusEffectText.LeadOutTime         = 500;
            mDefaultLocusEffectText.Font                = pFont;
            mDefaultLocusEffectText.ShadowOffset        = new Point(1, 1);
        }

        public void InitText(TextLocusEffect pTextEffect)
        {
            mDefaultLocusEffectText.AnimationStartColor = pTextEffect.AnimationStartColor;
            mDefaultLocusEffectText.AnimationEndColor   = pTextEffect.AnimationEndColor;
            mDefaultLocusEffectText.LeadInTime          = pTextEffect.LeadInTime;
            mDefaultLocusEffectText.AnimationTime       = pTextEffect.AnimationTime;
            mDefaultLocusEffectText.LeadOutTime         = pTextEffect.LeadOutTime;
            mDefaultLocusEffectText.Font                = pTextEffect.Font;
            mDefaultLocusEffectText.Text                = pTextEffect.Text;
            mDefaultLocusEffectText.ShadowOffset        = pTextEffect.ShadowOffset;
        }

        #region # Show Effects #

        public void ShowEffect(Point pP, eEffectType pType, bool pEnd)
        {
            try
            {
                if (!Active) return;
                if (mEffect != null && mEffect.IsAnimating)
                {
                    if (!pEnd) return;
                    mEffect.StopEffect();
                }

                switch (pType)
                {
                    case eEffectType.BeaconLocusEffect:
                        mEffect = mBeacon;
                        break;
                    case eEffectType.TextLocusEffect:
                        mEffect = mScreenTextEffect;
                        break;
                    case eEffectType.BitmapLocusEffect:
                        mEffect = mImageEffect;
                        break;
                    default:
                        mEffect = mBeacon;
                        break;
                }
                if (Form.ActiveForm != null) mEffect.ShowEffect(Form.ActiveForm, new Rectangle(new Point(pP.X, pP.Y), new Size(10, 10)));
            }
            catch (Exception)
            {
                // ignored
            }
        }

        public void ShowEffect(Point pP, eEffectType pType, string pText, Form pActiveForm = null)
        {
            try
            {
                if (!Active) return;
                if (mEffect != null && mEffect.IsAnimating) mEffect.StopEffect();

                switch (pType)
                {
                    case eEffectType.BeaconLocusEffect:
                        mEffect                      = mBeacon;
                        break;
                    case eEffectType.FullTextLocusEffect:
                        mScreenTextEffect.Text       = pText;
                        mEffect                      = mScreenTextEffect;
                        break;
                    case eEffectType.TextLocusEffect:
                        mDefaultLocusEffectText.Text = pText;
                        mEffect                      = mDefaultLocusEffectText;
                        break;
                    default:
                        mEffect                      = mBeacon;
                        break;
                }
                if (pActiveForm == null) pActiveForm = Form.ActiveForm;
                if (pActiveForm != null) mEffect.ShowEffect(pActiveForm, new Rectangle(new Point(pP.X, pP.Y), new Size(10, 10)));
            }
            catch (Exception)
            {
                // ignored
            }
        }

        public void ShowEffect(Point pP, eEffectType pType, Color pCol, bool pEnd)
        {
            try
            {
                if (!Active) return;
                if (mEffect != null && mEffect.IsAnimating)
                {
                    if (!pEnd) return;
                    mEffect.StopEffect();
                }

                switch (pType)
                {
                    case eEffectType.BeaconLocusEffect:
                        mEffect = mBeacon;
                        break;
                    case eEffectType.TextLocusEffect:
                        mEffect = mScreenTextEffect;
                        break;
                    case eEffectType.BitmapLocusEffect:
                        mImageEffect.AnimationEndColor = pCol;
                        mEffect = mImageEffect;
                        break;
                    default:
                        mEffect = mBeacon;
                        break;
                }
                if (Form.ActiveForm != null) mEffect.ShowEffect(Form.ActiveForm, new Rectangle(new Point(pP.X, pP.Y), new Size(10, 10)));
            }
            catch (Exception)
            {
                // ignored
            }
        }

        #endregion
    }
}
