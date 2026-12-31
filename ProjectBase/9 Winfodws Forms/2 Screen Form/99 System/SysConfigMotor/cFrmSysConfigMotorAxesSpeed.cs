
using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using DBProc.SysConfig;

using MotionController;

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace VisionBase
{
    public partial class cFrmSysConfigMotorAxesSpeed : cFrmScreenBase
    {
        #region # FIELDS #
        #endregion

        #region # CONSTUCTOR #
        public cFrmSysConfigMotorAxesSpeed()
        {
            InitializeComponent();
        } 
        #endregion

        #region # EVENT METHODS #
        private void frmSysConfigMotorAxes_Load(object sender, EventArgs e)
        {
            cDBMBoardProc.cData[] datas = cDBMBoardProc.Instance.GetRows();
            foreach(var data in datas)
            {
                cmbBoard.Items.Add(data.Key);
            }
            if(cmbBoard.Items.Count > 0) cmbBoard.SelectedIndex = 0;
            //LoadAxes();
            cGridViewStyle.SetGridViewStyle(dgAxes);
        }
        private void cmbBoard_SelectedIndexChanged(object sender, EventArgs e)
        {
            string boardKey = cmbBoard.SelectedItem.ToString();
            cDBMBoardProc.cData data = cDBMBoardProc.Instance.GetRowsOne($"Key = '{boardKey}'");
            if(data != null)
            {
                if(Enum.TryParse(data.ControlBoardType, out eControllerType ctrType))
                {
                    if(ctrType == eControllerType.EzMotionE)
                    {
                        dgAxes.Columns[2].HeaderText = "Max Acc/Dec\r\n(mecs)";
                        dgAxes.Columns[3].HeaderText = "";
                        dgAxes.Columns[4].HeaderText = "";
                        dgAxes.Columns[5].HeaderText = "";
                    }
                }
            }

            LoadAxes();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dgAxes.Rows.Count == 0) return;

            dgAxes.EndEdit();

            // cDBMAxesProc.cData[] data = new cDBMAxesProc.cData[dgAxes.Rows.Count];

            for (int i = 0; i < dgAxes.Rows.Count; i++)
            {
                DataGridViewRow row = dgAxes.Rows[i];
                foreach (DataGridViewCell cell in row.Cells) cell.Style.ForeColor = cStyle.InputText;
                cDBMAxesProc.cData[] datas = cDBMAxesProc.Instance.GetRows(string.Format("ID = '{0}'", row.Tag.ToString()));
                if (datas.Length == 0) break;
                cDBMAxesProc.cData data = datas[0];

                int.TryParse(row.Cells[1].Value == null ? "0" : row.Cells[1].Value.ToString(), out int v);
                int.TryParse(row.Cells[2].Value == null ? "0" : row.Cells[2].Value.ToString(), out int a);
                int.TryParse(row.Cells[3].Value == null ? "0" : row.Cells[3].Value.ToString(), out int d);
                int.TryParse(row.Cells[4].Value == null ? "0" : row.Cells[4].Value.ToString(), out int j);
                int.TryParse(row.Cells[5].Value == null ? "0" : row.Cells[5].Value.ToString(), out int k);

                if(v > 1000)
                    v=1000;
                data.MaxVelocity         = v.ToString();
                data.MaxAcceleration     = a.ToString();
                data.MaxDeceleration     = d.ToString();
                data.MaxJerk             = j.ToString();
                data.MaxKillDeceleration = k.ToString();

                if (cDBMAxesProc.Instance.GetRowCount(string.Format("ID = '{0}'", data.ID)) > 0)
                {
                    cDBMAxesProc.Instance.UpdateRows(data, string.Format("ID = '{0}'", data.ID));
                }

            }

            LoadAxes();
            cGlobalEvents.LoadAxisSpeedData();
            cPopupMsgBox.Show("저장 완료 되었습니다.");

        }

        private void btnAxesReLoad_Click(object sender, EventArgs e)
        {
            if (cPopupMsgBox.Show("저장 하기 전 작업 내용이 모두 제거 됩니다.\r\n진행 하시겠습니까?", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
            {
                LoadAxes();
            }
        } 
        #endregion

        #region # METHODS #
        private void AddAxis(cDBMAxesProc.cData pData)
        {
            DataGridViewRow row = new DataGridViewRow();
            row.Cells.Add(new DataGridViewTextBoxCell() { Value = pData.AxisKey });
            row.Cells.Add(new DataGridViewTextBoxCell() { Value = pData.MaxVelocity });
            row.Cells.Add(new DataGridViewTextBoxCell() { Value = pData.MaxAcceleration });
            row.Cells.Add(new DataGridViewTextBoxCell() { Value = pData.MaxDeceleration });
            row.Cells.Add(new DataGridViewTextBoxCell() { Value = pData.MaxJerk });
            row.Cells.Add(new DataGridViewTextBoxCell() { Value = pData.MaxKillDeceleration });
            row.Tag = pData.ID;

            for(int i=3; i< dgAxes.Columns.Count; i++)
            if(string.IsNullOrWhiteSpace( dgAxes.Columns[i].HeaderText))
            {
                row.Cells[i].Value = "";
                row.Cells[i].ReadOnly = true;
            }
           

            dgAxes.Rows.Add(row);

            
        }

        private void LoadAxes()
        {
            cDBMAxesProc.cData[] data = cDBMAxesProc.Instance.GetRows();

            dgAxes.Rows.Clear();

            for (int i = 0; i < data.Length; i++) 
            {
                if(data[i].ControlBoardKey == cmbBoard.SelectedItem.ToString())
                {
                    AddAxis(data[i]);
                }
            }
        }
        #endregion


    }
}
