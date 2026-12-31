
using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using Alarm;
using ControlTreeView;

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
    public partial class cPopupAlarmSetting : cPopupBase
    {
        #region < Fields >

        #endregion

        #region < Properties >
        public cDBAlarmProc.cData AlarmData {get; private set; }
        #endregion

        private readonly cFrmMain mMain;

        #region < Constructors >
        public cPopupAlarmSetting(cFrmMain pMain)
        {
            mMain = pMain;
            InitializeComponent();
        }
        #endregion

        #region < Event Methods >
        private void PopupAlarm_Load(object sender, EventArgs e)
        {
            
        }
        private void PopupAlarm_Shown(object sender, EventArgs e)
        {

        }

        #endregion

        #region < Private Methods >

        private void UpdateDiscriptionImage()
        {
            if (AlarmData == null)
            {
                picAlarmImage.BackgroundImage = null;
                return;
            }

            try
            {
                byte[] lowData = Convert.FromBase64String(AlarmData.ImageData);

                if(lowData == null || lowData.Length == 0) return;

                Image img = null;
                using (var ms = new MemoryStream(lowData))
                {
                    img = Image.FromStream(ms);
                }
                picAlarmImage.BackgroundImage = img;
            }
            catch(Exception ex) { picAlarmImage.Image = null; System.Diagnostics.Debug.WriteLine(ex); }
        }

        private void UpdateSolutionFlow()
        {
            cCodeToFlow.Make(ctrControlTreeView1, AlarmData.SolutionTreeText);
            
            ctrControlTreeView1.Refresh();
        }
        #endregion

        private void btnChangeImage_Click(object sender, EventArgs e)
        {
            using(OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "Image files (*.jpg, *.jpeg, *.jpe, *.jfif, *.png) | *.jpg; *.jpeg; *.jpe; *.jfif; *.png";
                dlg.RestoreDirectory = true;

                if(dlg.ShowDialog() == DialogResult.OK)
                {
                    Image img = Image.FromFile(dlg.FileName,true);

                       using (var ms = new MemoryStream())
                       {
                          img.Save(ms,img.RawFormat);

                        byte[] file = ms.ToArray();

                        string s = Convert.ToBase64String(file);
                        AlarmData.ImageData = s;
                        UpdateDiscriptionImage();
                    }
                   
                }
            }
        }

        private void btnEditScript_Click(object sender, EventArgs e)
        {
            using(cPopupAlarmSolutionFlow flow = new cPopupAlarmSolutionFlow(mfrmMain))
            {
                flow.SetCodeText(AlarmData.SolutionTreeText);
                if(flow.ShowDialog() == DialogResult.OK)
                {
                    AlarmData.SolutionTreeText = flow.GetCodeText();
                    UpdateSolutionFlow();
                }
            }
        }

        public void SetAlarmInfo(cDBAlarmProc.cData pAlarm)
        {
            AlarmData = pAlarm;
            UpdateDiscriptionImage();
            UpdateSolutionFlow();

            lbtext     .Text = AlarmData.Text;
            txtSolution.Text = AlarmData.Discription;
        }


        private void panel2_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && WindowState != FormWindowState.Maximized)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void lbClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(cDBAlarmProc.Instance.UpdateRows(AlarmData,$"AlarmNumber = '{AlarmData.AlarmNumber}'"))
            {
                cPopupMsgBox.Show("Save Completed");
            }
        }


    }
}
