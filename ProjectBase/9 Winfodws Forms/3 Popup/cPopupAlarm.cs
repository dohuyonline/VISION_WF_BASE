
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Alarm;
using DBProc.SysConfig;
using Drv.Log;

namespace VisionBase
{
    public partial class cPopupAlarm : cPopupBase
    {
        #region < Fields >

        //private bool mResetProgress = false;
        //private DateTime mResetStartTime = DateTime.Now;

        private bool mBackColorChangeBit = false;
        #endregion

        #region < Properties >
        public bool IsAlarm { get; private set; }
        #endregion

        private readonly cFrmMain mMain;

        #region < Constructors >
        public cPopupAlarm(cFrmMain pMain)
        {
            mMain = pMain;
            InitializeComponent();
            timerAlarmCheck.Start();
            cAlarmProc.Instance.AlarmLogReleasedEvent += Instance_AlarmReleasedEvent;
            cAlarmProc.Instance.AlarmLogOccuredEvent += Instance_AlarmOccuredEvent;
        }
        #endregion

        #region < Event Methods >
        private void PopupAlarm_Load(object sender, EventArgs e)
        {
            
        }
        private void PopupAlarm_Shown(object sender, EventArgs e)
        {

        }

        private void Instance_AlarmOccuredEvent(object pData, string pLog)
        {
            if (mMain.InvokeRequired)
            {
                Invoke(new MethodInvoker(delegate() { Instance_AlarmOccuredEvent(pData, pLog); }));
                return;
            }

            if(pData == null) return;
            if(pData is cAlarmInfo == false) return;
            cAlarmInfo info = pData as cAlarmInfo;

            DataGridViewRow row = new DataGridViewRow();
            row.Cells.Add(new DataGridViewTextBoxCell(){Value = info.RaiseTime.ToString("yyyy-MM-dd HH:mm:ss:ff")});
            row.Cells.Add(new DataGridViewTextBoxCell(){Value = info.Number   .ToString("00000"                 )});
            row.Cells.Add(new DataGridViewTextBoxCell(){Value = info.Level    .ToString(                        )});
            row.Cells.Add(new DataGridViewTextBoxCell(){Value = info.Type     .ToString(                        )});
            row.Cells.Add(new DataGridViewTextBoxCell(){Value = info.Text                                        });
            row.Tag = info;

            dgAlarmList.Rows.Add(row);
           
            row.Selected = true;

            cLog.Instance.Write(eLogKind.ALARM,pLog);

            Visible = true;

        }

        private void Instance_AlarmReleasedEvent(object pData, string pLog)
        {
            if(pData == null) return;
            if(pData is cAlarmInfo == false) return;
            cAlarmInfo info = pData as cAlarmInfo;

            DataGridViewRow deleteRow = null;

            foreach(DataGridViewRow row in dgAlarmList.Rows)
            {
                cAlarmInfo rowInfo = row.Tag as cAlarmInfo;

                if(rowInfo.Number == info.Number) deleteRow = row;
            }
            
            if(deleteRow != null)
            {
                if(InvokeRequired)
                {
                    Invoke(new MethodInvoker(delegate()
                    {
                        dgAlarmList.Rows.Remove(deleteRow); 
                        if(cAlarmProc.Instance.IsLocalAlarm() == false) Hide();
                    }));
                }
                else
                {
                    dgAlarmList.Rows.Remove(deleteRow);
                    if(cAlarmProc.Instance.IsLocalAlarm() == false) Hide();
                }
            }
            
            cLog.Instance.Write(eLogKind.ALARM,pLog);
        }

        private void timerAlarmCheck_Tick(object sender, EventArgs e)
        {
           BackColor = mBackColorChangeBit ? cStyle.Error : cStyle.BackGround;
            mBackColorChangeBit = !mBackColorChangeBit;

            //if(cAlarmProc.Instance.IsLocalAlarm())
            //{
                
            //}
        }
        private void btnBuzzerOFF_Click(object sender, EventArgs e)
        {
            cLog.Instance.Write(eLogKind.OPERATION, "CLICK\t PopAlarm \t btnBuzzerOFF_Click");
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            cLog.Instance.Write(eLogKind.OPERATION, "CLICK\t PopAlarm \t btnReset_Click");

            if (InvokeRequired)
            {
                Invoke(new MethodInvoker(delegate { btnReset_Click(sender, e); }));
                return;
            }
            
            cAlarmProc.Instance.SetConfirm();
            if(cAlarmProc.Instance.IsLocalAlarm() == false) Hide();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            cLog.Instance.Write(eLogKind.OPERATION, "CLICK\t PopAlarm \t btnClose_Click");
            Hide();
        }

        private void dgAlarmList_SelectionChanged(object sender, EventArgs e)
        {
            if(picAlarmImage.Image != null)
            {
                picAlarmImage.Image.Dispose();
            }

            if (dgAlarmList.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgAlarmList.SelectedRows[0];
                cAlarmInfo info = row.Tag as cAlarmInfo;

                lblRaiseTime .Text  = info.RaiseTime.ToString("yyyy-MM-dd HH:mm:ss:ff");
                lblAlarmID   .Text  = info.Number.ToString("00000");
                lblAlarmCode .Text  = info.Level.ToString();
                lblAlarmType .Text  = info.Type.ToString();
                lbtext       .Text  = info.Text;
                txtSolution  .Text  = string.Format("{0}\r\n{1}",info.Solution,info.Tag) ;

                cDBAlarmProc.cData[] data = cDBAlarmProc.Instance.GetRows($"AlarmNumber = {info.Number}");
                if(data.Length > 0)
                {
                     byte[] lowData = Convert.FromBase64String(data[0].ImageData);

                    if(lowData == null || lowData.Length == 0) return;

                    Image img = null;
                    using (var ms = new MemoryStream(lowData))
                    {
                        img = Image.FromStream(ms);
                        picAlarmImage.Image = img;
                    }
                }
                else
                {
                    picAlarmImage.Image = null;
                }
            }
            else
            {
                lblRaiseTime .Text  = null;
                lblAlarmID   .Text  = null;
                lblAlarmCode .Text  = null;
                lblAlarmType .Text  = null;
                lbtext       .Text  = null;
                txtSolution  .Text  = null;
                picAlarmImage.Image = null;
            }
        } 
        #endregion

        #region < Private Methods >


        #endregion

        public void AlarmReset()
        {
            btnReset_Click(btnReset, null);
        }
    }
}
