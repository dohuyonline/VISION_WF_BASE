using VisionBase.Properties;
using Drv.Control;
using Drv.Util;
using MotionController;
using System;
using System.Windows.Forms;
using Drv.Control.CustomType;
using Drv.Control.Input;

namespace VisionBase
{
    public partial class cPopupTeaching:Drv.Control.cThemedPopupForm
    {
        public cPopupTeaching()
        {
            InitializeComponent();
        }


        private void timer1_Tick(object sender, EventArgs e)
        {
             if (Visible == false) return;

           // foreach (ctrAxisState ctrAxis in pnAxes.Controls)
            {
                IAxis axis = cMotion.Instance["Z"];

                sAxisSignalStatus axisSignal = axis.SignalStatus;
                sAxisStatus axisState = axis.AxisStatus;

                //if (ctrAxis.IsSelected)
                {
                    lbSelectedAxisName    .Text  = axis.AxisName;
                    lbSelectedAxisPosition.Text  = Math.Round(axis.Position, 4).ToString();
                    lbSelectedAxisIsMoving.Image = axisState.Moving       ? Resources._Green15 : Resources._Gray15;
                    lbSelectedAxisAcc     .Image = axisState.Accelerating ? Resources._Green15 : Resources._Gray15;
                    lbSelectedAxisInpos   .Image = axisState.InPosition   ? Resources._Green15 : Resources._Gray15;
                    btnServoOn           .Image = axisState.Enable   ? Resources._Green15 : Resources._Gray15;

                    lbSelectedAxisIsHome .Image = axisSignal.IsHome  ? Resources._Green15 : Resources._Gray15;
                    lbSelectedAxisIsAlarm.Image = axisSignal.IsAlarm ? Resources._Red15   : Resources._Gray15;

                    lbSelectedAxisIsSLN  .Image = axisSignal.NegativeSoftLimit   ? Resources._Red15 : Resources._Gray15;
                    lbSelectedAxisIsSLP  .Image = axisSignal.PositiveSoftLimit   ? Resources._Red15 : Resources._Gray15;
                    lbSelectedAxisIsHLN  .Image = axisSignal.NegativeLimitSwitch ? Resources._Red15 : Resources._Gray15;
                    lbSelectedAxisIsHLP  .Image = axisSignal.PositiveLimitSwitch ? Resources._Red15 : Resources._Gray15;
                }

                //ctrAxis.SetCommandPosition(axis.TargetPosition);
                //ctrAxis.SetFeedbackPosition(axis.Position);
                //ctrAxis.SetSignalState(axisSignal);
            }
        }

        private void btnServoOn_Click(object sender, EventArgs e)
        {
            IAxis axis       = cMotion.Instance["Z"];
            axis.SetServoOn(!axis.AxisStatus.Enable);
        }

        private void btnIncreaseL_Click(object sender, EventArgs e)
        {
            string axisKey = lbSelectedAxisName.Text;
            if (axisKey == "None") return;

            bool validSpeed = int.TryParse(btnIncreaseSpeed.Tag.ToString(), out int speed);
            bool  validvalue = double .TryParse(btnIncreaseValue.Tag.ToString(), out double value);
            if(validSpeed == false || validvalue) return;

            IAxis axis       = cMotion.Instance[axisKey];

            if(sender.Equals(btnIncreaseL)) value *=  -1;

            axis.MoveIncrease(value,speed);
            while(axis.GetInPosition() == false) Application.DoEvents();
        }

        private void btnIncreaseValue_Click(object sender, EventArgs e)
        {
            Control ctr = sender as Control;

            double.TryParse(ctr.Text, out double value);

            using(cFrmSetNumber frm = new cFrmSetNumber(value,"이동 값을 설정 합니다."))
            {
                frm.SetMinMax(-10, 10, "Cycle");
                ctr.Text = frm.Value.Number.ToString();
                ctr.Tag = frm.Value.Number;
            }

        }

        private void btnSpeed_Click(object sender, EventArgs e)
        {
             Control ctr = sender as Control;

            string[] speed = { "1%", "3%", "5%", "10%", "15%", "20%"};

            using(cPopupListSet list = new cPopupListSet(ctr.Text,speed))
            {
                list.Location = ctr.RectangleToScreen(Bounds).Location;
                if (list.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    int selectedIdx = list.SelectedItemIdx;
                    ctr.Text = speed[selectedIdx];

                    int.TryParse(ctr.Text.Substring(0, ctr.Text.IndexOf("%")), out int speedValue);
                    ctr.Tag = speedValue;
                }
            }

        }

        private void btnJogL_MouseDown(object sender, MouseEventArgs e)
        {
             if(e.Button != MouseButtons.Left) return;


            string axisKey = lbSelectedAxisName.Text;
            if (axisKey == "None") return;

            _ = int.TryParse(btnJogSpeed.Tag.ToString(), out int speed);

            IAxis axis       = cMotion.Instance[axisKey];

            if(sender.Equals(btnJogL)) speed *=  -1;
            
            axis.MoveJog(speed);

           
            while(true)
            {
                Application.DoEvents();
                int downState = cUser32.GetAsyncKeyState(0x01);
                if(downState == 0)
                {
                    axis.Halt();
                    return;
                }
            }
        }
    }
}