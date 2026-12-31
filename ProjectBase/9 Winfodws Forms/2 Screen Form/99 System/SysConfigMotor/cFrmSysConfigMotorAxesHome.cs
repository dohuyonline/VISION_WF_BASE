using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using DBProc.SysConfig;

using MotionController;

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace VisionBase
{
    public partial class cFrmSysConfigMotorAxesHome : cFrmScreenBase
    {
        #region # FIELDS #

        #endregion

        #region # CONSTRUCTOR #
        public cFrmSysConfigMotorAxesHome()
        {
            InitializeComponent();
        } 
        #endregion

        #region # EVENT METHODS #
        private void frmSysConfigMotorAxes_Load(object sender, EventArgs e)
        {
            LoadAxes();
            cGridViewStyle.SetGridViewStyle(dgAxes);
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



                double.TryParse(row.Cells[3].Value == null ? "0" : row.Cells[3].Value.ToString(), out double homeSearchSpeed);
                double.TryParse(row.Cells[4].Value == null ? "0" : row.Cells[4].Value.ToString(), out double homeSpeed);
                double.TryParse(row.Cells[5].Value == null ? "0" : row.Cells[5].Value.ToString(), out double homeOffset);
                int   .TryParse(row.Cells[6].Value == null ? "0" : row.Cells[6].Value.ToString(), out int homingTimeout);

                //if (homeSearchSpeed < 1) homeSpeed = 1;
                if (homingTimeout < 1000) homingTimeout = 1000;

                data.HomeMethod      = GetSelectedIndexFromDataGridViewComboBoxCell(row.Cells[1]).ToString();
                data.HomeDirection   = GetSelectedIndexFromDataGridViewComboBoxCell(row.Cells[2]).ToString();
                data.HomeSpeed       = homeSpeed.ToString();
                data.HomeSearchSpeed = homeSearchSpeed.ToString();
                data.HomeOffset      = homeOffset.ToString();
                data.HomingTimeout   = homingTimeout.ToString();

                if (cDBMAxesProc.Instance.GetRowCount(string.Format("ID = '{0}'", data.ID)) > 0)
                {
                    cDBMAxesProc.Instance.UpdateRows(data, string.Format("ID = '{0}'", data.ID));
                }

            }
            cGlobalEvents.LoadAxisHomeData();
            LoadAxes();
            cPopupMsgBox.Show("저장 완료 되었습니다.");

        }

        private int GetSelectedIndexFromDataGridViewComboBoxCell(DataGridViewCell pCell)
        {
            if (pCell is DataGridViewComboBoxCell cmbCell)
            {
                for (int i = 0; i< cmbCell.Items.Count; i++)
                {
                    if (cmbCell.Items[i].Equals(cmbCell.Value))
                        return i;
                }
            }
            return -1;
        }
        private void SetSelectedIndexFromDataGridViewComboBoxCell(DataGridViewCell pCell, object pValue)
        {
            if (pCell is DataGridViewComboBoxCell cmbCell)
            {
                for (int i = 0; i< cmbCell.Items.Count; i++)
                {
                    if (cmbCell.Items[i].Equals(pValue))
                    {
                        cmbCell.Value = pValue;
                        break;
                    }
                }
            }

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
            string[] homeMethods = new string[] { "+ Limit Sensor", "- Limit Sensor", "Home Sensor" };
            string[] homeDirections = new string[] { "Negative", "Positive" };

            string boardKey = pData.ControlBoardKey;
            cDBMBoardProc.cData[] datas = cDBMBoardProc.Instance.GetRows($"Key = '{boardKey}'");
            if(datas.Length > 0)
            {
                if(Enum.TryParse(datas[0].ControlBoardType, out eControllerType ctrType))
                {
                    if(ctrType == eControllerType.EzMotionE)
                    {
                        homeMethods    = new string[] { "ORG", "ORG +Z", "LIMIT", "LIMIT + Z", "SET", "Z ORG", "TOQUE", "TOQUE + Z" };
                        homeDirections = new string[] { "Positive", "Negative" };
                    }
                }
            }
                
            DataGridViewRow row = new DataGridViewRow();
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.AxisKey });
            row.Cells.Add(new DataGridViewComboBoxCell() { DataSource = homeMethods, DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing });
            row.Cells.Add(new DataGridViewComboBoxCell() { DataSource = homeDirections, DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing });
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.HomeSearchSpeed });
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.HomeSpeed });
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.HomeOffset });
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.HomingTimeout });

            
            row.Tag = pData.ID;

            dgAxes.Rows.Add(row);

            if(uint.TryParse(pData.HomeMethod   , out uint idx1) && idx1 < homeMethods   .Length) SetSelectedIndexFromDataGridViewComboBoxCell(row.Cells[1], homeMethods[idx1]);
            if(uint.TryParse(pData.HomeDirection, out uint idx2) && idx2 < homeDirections.Length) SetSelectedIndexFromDataGridViewComboBoxCell(row.Cells[2], homeDirections[idx2]);
        }

        private void LoadAxes()
        {
            cDBMAxesProc.cData[] data = cDBMAxesProc.Instance.GetRows();

            dgAxes.Rows.Clear();

            for (int i = 0; i < data.Length; i++) AddAxis(data[i]);
        } 
        #endregion
       
    }
}
