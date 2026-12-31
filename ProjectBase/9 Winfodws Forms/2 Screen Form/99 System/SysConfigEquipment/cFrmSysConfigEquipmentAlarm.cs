using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Alarm;
using DBProc.SysConfig;

namespace VisionBase
{
    public partial class cFrmSysConfigEquipmentAlarm : cFrmScreenBase
    {
        private cPopupAlarmSetting mAlarmSolutionSetting = null;

        #region # CONSTRUCTOR #
        public cFrmSysConfigEquipmentAlarm()
        {
            InitializeComponent();
        } 
        #endregion

        #region # EVENT METHODS #
        private void frmSysConfigMotorAxes_Load(object sender, EventArgs e)
        {

        }

        private void frmSysConfigEquipmentAlarm_Shown(object sender, EventArgs e)
        {

            LoadAlarm();
        }

        private void btnPositionAdd_Click(object sender, EventArgs e)
        {

        }

        private void btnPositionRemove_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            prgBar.Maximum = 2000;
            prgBar.Visible = true;
            prgBar.Value = 0;
            dgList.EndEdit();
            //StringBuilder inserQuery = new StringBuilder();

            foreach (DataGridViewRow row in dgList.Rows)
            {
                try
                {
                    prgBar.Value += 1;
                    Application.DoEvents();

                    foreach (DataGridViewCell cell in row.Cells) cell.Style.ForeColor = cStyle.InputText;

                    if (int.TryParse(row.Cells[0].Value.ToString(), out int num) == false) continue;
                        
                    if (num > 9999) break;

                    if(row.Cells[4].Value == null) row.Cells[4].Value = "";
                    if(row.Cells[5].Value == null) row.Cells[5].Value = "";

                    cDBAlarmProc.cData oldData = cAlarmProc.Instance.GetDBData(num);
                    cDBAlarmProc.cData newData = new cDBAlarmProc.cData()
                    {
                        AlarmNumber = row.Cells[0].Value.ToString(),
                        AlarmLevel  = row.Cells[1].Value.ToString(),
                        Enable      = row.Cells[2].Value.ToString(),
                        Kind        = row.Cells[3].Value.ToString(),
                        Text        = row.Cells[4].Value.ToString(),
                        Discription = row.Cells[5].Value.ToString(),
                    };

                   // if(oldData == null || newData == null) continue;
                    if (string.IsNullOrWhiteSpace(newData.Text))
                    {
                        if(oldData != null)
                        {
                            cDBAlarmProc.Instance.DeleteRows(string.Format("AlarmNumber = '{0}'", newData.AlarmNumber));
                        }
                        continue;
                    }
                    if (oldData != null && oldData.ToString() == newData.ToString()) continue;

                    if (cDBAlarmProc.Instance.GetRowCount(string.Format("AlarmNumber = '{0}'", newData.AlarmNumber)) == 0)
                    {
                        cDBAlarmProc.Instance.InsertRow(newData);
                    }
                    else
                    {
                        bool r1 = oldData.AlarmLevel != newData.AlarmLevel;
                        bool r2 = oldData.Enable.ToUpper() != newData.Enable.ToUpper();
                        bool r3 = oldData.Kind != newData.Kind;
                        bool r4 = oldData.Text != newData.Text;
                        bool r5 = oldData.Discription != newData.Discription;

                        if(r1 || r2 || r3 || r4 || r5)
                        cDBAlarmProc.Instance.UpdateRows(newData, string.Format("AlarmNumber = '{0}'", newData.AlarmNumber));
                    }
                   
                    
                    
                }
                catch (Exception)
                {
                }

            }
            cAlarmProc.Instance.Initialize();

            prgBar.Visible = false;
            cGlobalEvents.LoadAlarmData();
            cPopupMsgBox.Show("저장 완료 되었습니다.");


        }

        private void btnReLoad_Click(object sender, EventArgs e)
        {
            if (cPopupMsgBox.Show("저장 하기 전 작업 내용이 모두 제거 됩니다.\r\n진행 하시겠습니까?", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
            {
                cAlarmProc.Instance.LoadDBAlarmData();
                LoadAlarm();
            }
        }

        private void chbAlarmVisible_CheckedChanged(object sender, EventArgs e)
        {
            LoadAlarm();
        } 

        #endregion

        #region # METHODS #
        private void LoadAlarm()
        {
            DataGridViewRow row = new DataGridViewRow();
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = "" });
            row.Cells.Add(new DataGridViewComboBoxCell() { DataSource = new string[] { "Low", "Middle", "High"}, DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing });
            row.Cells.Add(new DataGridViewCheckBoxCell());
            row.Cells.Add(new DataGridViewComboBoxCell() { DataSource = new string[] { "Machine", "Material", "Man", "Method" }, DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing });
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = "" });
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = "" });

            List<DataGridViewRow> rows = new List<DataGridViewRow>();

            
            dgList.Visible = false;
            dgList.Rows.Clear();

            prgBar.Maximum = 10000;
            prgBar.Visible = true;

            int maxAlarmNumber = 0;

            foreach(eAlarm a in Enum.GetValues(typeof(eAlarm)))
            {
                if(a > 0) maxAlarmNumber = Convert.ToInt32(a);
            }
            
            for (int i = 1; i <= maxAlarmNumber; i++)
            {
                prgBar.Value = i;
                Application.DoEvents();


                DataGridViewRow cloneRow = row.Clone() as DataGridViewRow;

                cDBAlarmProc.cData data = cAlarmProc.Instance.GetDBData(i);

                if(data == null)
                {
                    data = new cDBAlarmProc.cData
                    {
                        AlarmNumber = i.ToString(),
                        AlarmLevel  = "High",
                        Enable      = "FALSE",
                        Kind   = "Machine"
                    };
                }

                bool.TryParse(data.Enable, out bool enable);
                cloneRow.Cells[0].Value = data.AlarmNumber;
                cloneRow.Cells[1].Value = data.AlarmLevel;
                cloneRow.Cells[2].Value = enable;
                cloneRow.Cells[3].Value = data.Kind;
                cloneRow.Cells[4].Value = data.Text;
                cloneRow.Cells[5].Value = data.Discription;
                rows.Add(cloneRow);
            }

            dgList.Rows.AddRange(rows.ToArray());
            dgList.Visible = true;
            prgBar.Visible = false;
        } 
        #endregion

        private void tsMenuOccur_Click(object sender, EventArgs e)
        {
            if (dgList.SelectedCells.Count == 0) return;

            DataGridViewCell cell = dgList.SelectedCells[0];
            DataGridViewRow row = dgList.Rows[cell.RowIndex];

            if (int.TryParse(row.Cells[0].Value.ToString(), out int num))
            {
                cAlarmProc.Instance.SetLocalAlarmOccur(num, "[Manual Test]");
            }
        }

        private void solutionSettingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(dgList.SelectedCells.Count == 0) return;

            string numberStr = dgList[0,dgList.SelectedCells[0].RowIndex].Value.ToString();

            if(int.TryParse(numberStr,out int number) == false) return;

            cDBAlarmProc.cData[] dataArray = cDBAlarmProc.Instance.GetRows($"AlarmNumber = '{number}'");
            if(dataArray.Length == 0) return;

            cDBAlarmProc.cData data = dataArray[0];

            if(mAlarmSolutionSetting != null)
            {
                if(mAlarmSolutionSetting.Visible)
                {
                    mAlarmSolutionSetting.SetAlarmInfo(data);
                    return;
                }
                else
                {
                    mAlarmSolutionSetting.Dispose();
                    mAlarmSolutionSetting = null;
                }
            }

            mAlarmSolutionSetting = new cPopupAlarmSetting(null);
            mAlarmSolutionSetting.Show();
            mAlarmSolutionSetting.SetAlarmInfo(data);
        }

        private void dgList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }


    }
}

