
using Alarm;
using DBProc.SysConfig;
using Drv.Log;
using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using TextToFlow;

namespace VisionBase
{
    public partial class cPopupAlarmSolutionFlow : cPopupBase
    {
        #region < Fields >

        #endregion

        #region < Properties >

        #endregion

        private readonly cFrmMain mMain;

        #region < Constructors >
        public cPopupAlarmSolutionFlow(cFrmMain pMain)
        {
            InitializeComponent();
            mMain = pMain;

        }
        #endregion

        #region < Event Methods >
        private void PopupAlarm_Load(object sender, EventArgs e)
        {
            if(mMain != null)
            {
            }
        }
        private void PopupAlarm_Shown(object sender, EventArgs e)
        {

        }

        #endregion

        #region < Private Methods >


        #endregion

        public string GetCodeText()
        {
            return ctrCodeToFlow1.GetCodeText();
        }

        public void SetCodeText(string pText)
        {
            ctrCodeToFlow1.SetCodeText(pText);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            rtxtHelpText.Visible = !rtxtHelpText.Visible;
            ctrCodeToFlow1.Enabled = !rtxtHelpText.Visible;
            btnSave.Enabled =!rtxtHelpText.Visible;
        }
    }
}
