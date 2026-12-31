using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DBProc.SysConfig;

namespace VisionBase
{
    public partial class cFrmSysConfigMotorAxes : cFrmScreenBase
    {
        #region # FIELDS #
        private readonly List<string> mAxesRemoved = new List<string>(); 
        #endregion

        #region # CONSTRUCTOR #
        public cFrmSysConfigMotorAxes()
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

        private void btnAxisAdd_Click(object sender, EventArgs e)
        {
            for (int id = 0; id < int.MaxValue; id++)
            {
                bool next = false;
                foreach(DataGridViewRow row in dgAxes.Rows)
                {
                    string strViewId = row.Tag.ToString();

                    if(int.TryParse(strViewId, out int viewId))
                    {
                       if(id == viewId) 
                       {
                            next = true;
                            break;
                        }
                    }

                }

                if(next) continue;
                if(mAxesRemoved.Any(p => p == id.ToString())) continue;

                AddAxis(new cDBMAxesProc.cData() { ID = id.ToString() });
                break;
            }
            return;
        }

        private void btnAxisRemove_Click(object sender, EventArgs e)
        {
            if (dgAxes.SelectedCells.Count > 0)
            {
                DataGridViewCell cell = dgAxes.SelectedCells[0];
                DataGridViewRow row = dgAxes.Rows[cell.RowIndex];

                if (cPopupMsgBox.Show(string.Format("{0}을 삭제 하시겠습니까?", row.Cells[2].Value), MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
                {
                    mAxesRemoved.Add(row.Tag.ToString());
                    dgAxes.Rows.Remove(row);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dgAxes.Rows.Count == 0) return;
            dgAxes.EndEdit();

            cDBMAxesProc.cData[] data = new cDBMAxesProc.cData[dgAxes.Rows.Count];

            bool isError = false;
            for (int i = 0; i < data.Length; i++)
            {
                DataGridViewRow row = dgAxes.Rows[i];

                for (int j = 0; j < data.Length; j++)
                {
                    if (row.Equals(dgAxes.Rows[j]) == false)
                     {
                        if (dgAxes.Rows[j].Cells[1].Value.ToString() == row.Cells[1].Value.ToString())
                        {
                            dgAxes.Rows[j].Cells[1].Style.ForeColor = cStyle.Error;
                            row.Cells[1].Style.ForeColor = cStyle.Error;
                            isError = true;
                        }

                        if (dgAxes.Rows[j].Cells[2].Value.ToString() == row.Cells[2].Value.ToString())
                        {
                            dgAxes.Rows[j].Cells[2].Style.ForeColor = cStyle.Error;
                            row.Cells[2].Style.ForeColor = cStyle.Error;
                            isError = true;
                        }
                    }
                }
            }
           
            if(isError) return;

            for (int i = 0; i < data.Length; i++)
            {
                DataGridViewRow row = dgAxes.Rows[i];


                foreach (DataGridViewCell cell in row.Cells) cell.Style.ForeColor = cStyle.InputText;
                string id = row.Tag.ToString();

                if(cDBMAxesProc.Instance.GetRowCount($"ID = '{id}'") > 0)
                {
                    data[i] = cDBMAxesProc.Instance.GetRows($"ID = '{id}'")[0];
                    data[i].PulsePerRev = row.Cells[5].Value.ToString();
                    data[i].AxisIndex = row.Cells[1].Value.ToString();
                    data[i].AxisKey = row.Cells[2].Value.ToString();
                    cDBMAxesProc.Instance.UpdateRows(data[i], string.Format("ID = '{0}'", data[i].ID));
                }
                else
                {
                    data[i] = new cDBMAxesProc.cData
                    {
                        ControlBoardKey = row.Cells[0].Value.ToString(),
                        AxisIndex = row.Cells[1].Value.ToString(),
                        AxisKey = row.Cells[2].Value.ToString(),
                        ID = row.Tag.ToString()
                    };
                    cDBMAxesProc.Instance.InsertRow(data[i]);
                }

            }

            for (int i = 0; i < mAxesRemoved.Count; i++)
            {
                cDBMAxesProc.Instance.DeleteRows(string.Format("ID = '{0}'", mAxesRemoved[i]));
            }
            mAxesRemoved.Clear();

            LoadAxes();
            cGlobalEvents.LoadAxisData();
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
            cDBMBoardProc.cData[] datas = cDBMBoardProc.Instance.GetRows("ID >= 0");

            if (datas.Length == 0) return;

            string[] controllerKeys = datas.Select(p => p.Key).ToArray();
            string[] indexKey = new string[128];
            for (int i = 0; i < 128; i++) indexKey[i] = i.ToString();


            if (string.IsNullOrWhiteSpace(pData.ControlBoardKey       )) pData.ControlBoardKey = controllerKeys[0];
            if (string.IsNullOrWhiteSpace(pData.AxisIndex             )) pData.AxisIndex       = "0";
            if (string.IsNullOrWhiteSpace(pData.AxisKey               )) pData.AxisKey         = "NEW AXIS";
            if (datas.Any(p => p.Key == pData.ControlBoardKey) == false) pData.ControlBoardKey = "";

            DataGridViewRow row = new DataGridViewRow();
            row.Cells.Add(new DataGridViewComboBoxCell() { Value = pData.ControlBoardKey, DataSource = controllerKeys, DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing });
            row.Cells.Add(new DataGridViewComboBoxCell() { Value = pData.AxisIndex, DataSource = indexKey, DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing });
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.AxisKey });
            row.Cells.Add(new DataGridViewComboBoxCell());
            row.Cells.Add(new DataGridViewComboBoxCell());
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.PulsePerRev == null? "1":pData.PulsePerRev.ToString() });
            row.Tag = pData.ID;

            dgAxes.Rows.Add(row);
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
