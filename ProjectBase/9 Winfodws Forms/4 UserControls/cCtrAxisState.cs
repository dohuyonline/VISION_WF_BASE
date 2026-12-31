using System;
using System.Drawing;
using System.Windows.Forms;
using VisionBase.Properties;
using MotionController;

namespace VisionBase
{
    public partial class cCtrAxisState : Drv.Control.cThemedUserControl
    {
        public event EventHandler SelectEvent = null;

        private bool mIsSelected = false;

        public bool IsSelected
        {
            get
            {
                return mIsSelected;
            }
            set
            {
                if(mIsSelected != value)
                {
                    mIsSelected = value;
                    Drv.Control.cControlTheme.SetSelected(this, mIsSelected, true);
                    
                    lbNumber.Image = mIsSelected? Resources.Favourite_20:null;
                    if (mIsSelected && SelectEvent != null) SelectEvent(this, new EventArgs());

                    
                }
            }
        }

        public string AxisName
        {
            get {
                return lbAxisKey.Text;
            }
        }
        public int  AxisNumber {get; private set;}


        public cCtrAxisState()
        {
            InitializeComponent();
        }
        public void SetAxisNumber(int pNumber)
        {
            AxisNumber = pNumber;
            lbNumber.Text = $"      {pNumber:000}";
        }
        public void SetAxisName(string pName)
        {
            lbAxisKey.Text = pName;
        }

        public void SetCommandPosition(double pCPt)
        {
            lbCommand.Text = Math.Round(pCPt, 4).ToString();
        }

        public void SetFeedbackPosition(double pFPt)
        {
            lbFPosition.Text = Math.Round(pFPt, 4).ToString();
        }

        public void SetTorque(double pTorque)
        {
            lbTorque.Text = pTorque.ToString();
        }

        public void SetSignalState(sAxisSignalStatus pSignal)
        {
            lbServo  .Image = pSignal.ServoOn             ? Resources._Green15 : Resources._Gray15;
            lbHome   .Image = pSignal.IsHome              ? Resources._Green15 : Resources._Gray15;
            lbAlarm  .Image = pSignal.IsAlarm             ? Resources._Red15   : Resources._Gray15;
            lbSLimitN.Image = pSignal.NegativeSoftLimit   ? Resources._Red15   : Resources._Gray15;
            lbSLimitP.Image = pSignal.PositiveSoftLimit   ? Resources._Red15   : Resources._Gray15;
            lbHLimitN.Image = pSignal.NegativeLimitSwitch ? Resources._Red15   : Resources._Gray15;
            lbHLimitP.Image = pSignal.PositiveLimitSwitch ? Resources._Red15   : Resources._Gray15;
        }

        public void SetAxisState(sAxisStatus pSignal)
        {
            lbMoving.Image = pSignal.Moving ? Resources._Green15 : Resources._Gray15;
            lbAcc.Image = pSignal.Accelerating ? Resources._Green15 : Resources._Gray15;
            lbInPos.Image = pSignal.InPosition ? Resources._Green15 : Resources._Gray15;

            //lbServo.Image = pSignal.ServoOn ? Resources._Green15 : Resources._Gray15;
            //lbHome.Image = pSignal.IsHome ? Resources._Green15 : Resources._Gray15;
            //lbAlarm.Image = pSignal.IsAlarm ? Resources._Red15 : Resources._Gray15;
            //lbSLimitN.Image = pSignal.NegativeSoftLimit ? Resources._Red15 : Resources._Gray15;
            //lbSLimitP.Image = pSignal.PositiveSoftLimit ? Resources._Red15 : Resources._Gray15;
            //lbHLimitN.Image = pSignal.NegativeLimitSwitch ? Resources._Red15 : Resources._Gray15;
            //lbHLimitP.Image = pSignal.PositiveLimitSwitch ? Resources._Red15 : Resources._Gray15;
        }

        private void lbAxisKey_Click(object sender, System.EventArgs e)
        {
            IsSelected = true;
        }

    }
}
