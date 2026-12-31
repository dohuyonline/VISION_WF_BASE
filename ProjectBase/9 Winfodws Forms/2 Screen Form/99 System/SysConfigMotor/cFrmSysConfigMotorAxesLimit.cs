using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using DBProc.SysConfig;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace VisionBase
{
    public partial class cFrmSysConfigMotorAxesLimit : cFrmScreenBase
    {
        #region # FIELDS #
        //private readonly List<string> mAxesRemoved = new List<string>(); 
        #endregion

        #region # CONSTRUCTOR #
        public cFrmSysConfigMotorAxesLimit()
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


                bool useNLimitSw = Convert.ToBoolean(row.Cells[3].Value);
                bool usePLimitSw = Convert.ToBoolean(row.Cells[4].Value);
                bool useNLimitHw = Convert.ToBoolean(row.Cells[5].Value);
                bool usePLimitHw = Convert.ToBoolean(row.Cells[6].Value);


                double.TryParse(row.Cells[1].Value == null ? "0" : row.Cells[1].Value.ToString(), out double nLimit);
                double.TryParse(row.Cells[2].Value == null ? "0" : row.Cells[2].Value.ToString(), out double pLimit);


                data.NegativeSoftwareLimit = nLimit.ToString();
                data.PositiveSoftwareLimit = pLimit.ToString();
                data.UseNegativeLimitSW    = useNLimitSw.ToString();
                data.UsePositiveLimtSW     = usePLimitSw.ToString();
                data.UseNegativeLimitHW    = useNLimitHw.ToString();
                data.UsePositiveLimtHW     = usePLimitHw.ToString();

                if (cDBMAxesProc.Instance.GetRowCount(string.Format("ID = '{0}'", data.ID)) > 0)
                {
                    cDBMAxesProc.Instance.UpdateRows(data, string.Format("ID = '{0}'", data.ID));
                }

            }

            LoadAxes();
            cGlobalEvents.LoadAxisLimitData();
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

            bool.TryParse(pData.UseNegativeLimitSW, out bool UseNegativeLimitSW);
            bool.TryParse(pData.UsePositiveLimtSW, out bool UsePositiveLimtSW);
            bool.TryParse(pData.UseNegativeLimitHW, out bool UseNegativeLimitHW);
            bool.TryParse(pData.UsePositiveLimtHW, out bool UsePositiveLimtHW);

            DataGridViewRow row = new DataGridViewRow();
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.AxisKey });
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.NegativeSoftwareLimit });
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.PositiveSoftwareLimit });
            row.Cells.Add(new DataGridViewCheckBoxCell() { Value = Convert.ToBoolean(UseNegativeLimitSW) });
            row.Cells.Add(new DataGridViewCheckBoxCell() { Value = Convert.ToBoolean(UsePositiveLimtSW) });
            row.Cells.Add(new DataGridViewCheckBoxCell() { Value = Convert.ToBoolean(UseNegativeLimitHW) });
            row.Cells.Add(new DataGridViewCheckBoxCell() { Value = Convert.ToBoolean(UsePositiveLimtHW) });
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
