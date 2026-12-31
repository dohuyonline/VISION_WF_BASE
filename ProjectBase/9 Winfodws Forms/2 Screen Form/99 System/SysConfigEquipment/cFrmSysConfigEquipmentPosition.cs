using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DBProc.SysConfig;
using Drv.Log;

namespace VisionBase
{
    public partial class cFrmSysConfigEquipmentPosition : cFrmScreenBase
    {
        #region # FIELDS #
        private readonly List<string> mAxesRemoved = new List<string>(); 
        #endregion

        #region # CONSTRUCTOR #
        public cFrmSysConfigEquipmentPosition()
        {
            InitializeComponent();
        } 
        #endregion

        #region # EVENT METHODS #
        private void frmSysConfigMotorAxes_Load(object sender, EventArgs e)
        {
            LoadPosition();
            cGridViewStyle.SetGridViewStyle(dgList);
        }

        private void btnPositionAdd_Click(object sender, EventArgs e)
        {
            for (int id = 0; id < int.MaxValue; id++)
            {
                bool next = false;
                foreach (DataGridViewRow row in dgList.Rows)
                {
                    string strViewId = row.Tag.ToString();

                    if (int.TryParse(strViewId, out int viewId))
                    {
                        if (id == viewId)
                        {
                            next = true;
                            break;
                        }
                    }

                }

                if (next) continue;
                if (mAxesRemoved.Any(p => p == id.ToString())) continue;

                Add(new cDBPositionProc.cData() { ID = id.ToString(), Name = "NEW POSITION", Key = "NEW" });
                break;
            }

            //for (int id = 0; id < int.MaxValue; id++)
            //{
            //    if (cDBPositionProc.Instance.GetRowCount(string.Format("ID = '{0}'", id)) <= 0)
            //    {
            //        Add(new cDBPositionProc.cData() { ID = id.ToString(), Name = "NEW POSITION", Key = "NEW" });
            //        break;
            //    }
            //}
            //return;
        }
        private void btnSortUpDown(object sender, EventArgs e)
        {
            if (dgList.SelectedCells.Count <= 0) return;

            bool isUp           = sender.Equals(btnSortUp);
            bool isDn           = sender.Equals(btnSortDown);
            int  selectedRowIdx = dgList.SelectedCells[0].RowIndex;
            int  selectedColIdx = dgList.SelectedCells[0].ColumnIndex;
            int  direction      = isUp ? -1 : +1;

            DataGridViewRow row = dgList.Rows[selectedRowIdx];
            if (isUp && row.Index <= 0) return;
            if (isDn && row.Index >= dgList.Rows.Count - 1) return;

            dgList.Rows.Remove(row);
            dgList.Rows.Insert(selectedRowIdx + direction, row);
            dgList[selectedColIdx, selectedRowIdx + direction].Selected = true;
            
        }

        private void btnPositionRemove_Click(object sender, EventArgs e)
        {
            if (dgList.SelectedCells.Count > 0)
            {
                DataGridViewRow row = dgList.Rows[dgList.SelectedCells[0].RowIndex];

                if (cPopupMsgBox.Show(string.Format("{0}을 삭제 하시겠습니까?", row.Cells[0].Value), MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
                {
                    mAxesRemoved.Add(row.Tag.ToString());
                    dgList.Rows.Remove(row);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dgList.Rows.Count == 0) return;
            dgList.EndEdit();

            if (Validation() == false) return;

            bool isError = false;
            
            for (int i = 0; i < dgList.RowCount; i++)
            {
                DataGridViewRow row = dgList.Rows[i];

                for (int j = 0; j < dgList.RowCount; j++)
                {
                    if (row.Equals(dgList.Rows[j]) == false)
                    {
                        if (dgList.Rows[j].Cells[0].Value.ToString() == row.Cells[0].Value.ToString())
                        {
                            dgList.Rows[j].Cells[0].Style.ForeColor = cStyle.Error;
                            row.Cells[0].Style.ForeColor = cStyle.Error;
                            isError = true;
                        }

                        //if (dgAxes.Rows[j].Cells[2].Value.ToString() == row.Cells[2].Value.ToString())
                        //{
                        //    dgAxes.Rows[j].Cells[2].Style.ForeColor = cStyle.Error;
                        //    row.Cells[2].Style.ForeColor = cStyle.Error;
                        //    isError = true;
                        //}
                    }
                }
            }

            if (isError) return;

            cDBPositionProc.cData[] data = new cDBPositionProc.cData[dgList.Rows.Count];

            for (int i = 0; i < data.Length; i++)
            {
                try
                {
                DataGridViewRow row = dgList.Rows[i];
                foreach (DataGridViewCell cell in row.Cells) cell.Style.ForeColor = cStyle.InputText;

                int   .TryParse(row.Cells[4].Value == null ? "0" : row.Cells[4].Value.ToString(), out int      velocity         );
                int   .TryParse(row.Cells[5].Value == null ? "0" : row.Cells[5].Value.ToString(), out int      acceletation     );
                int   .TryParse(row.Cells[6].Value == null ? "0" : row.Cells[6].Value.ToString(), out int      deceletation     );
                double.TryParse(row.Cells[8].Value == null ? "0" : row.Cells[8].Value.ToString(), out double   negativeMaxOffset);
                double.TryParse(row.Cells[9].Value == null ? "0" : row.Cells[9].Value.ToString(), out double   positiveMaxOffset);

                data[i] = new cDBPositionProc.cData
                {
                    Key               = row.Cells[0].Value == null ? "" : row.Cells[0].Value.ToString(),
                    Name              = row.Cells[1].Value == null ? "" : row.Cells[1].Value.ToString(),
                    Discription       = row.Cells[2].Value == null ? "" : row.Cells[2].Value.ToString(),
                    AxisKey           = row.Cells[3].Value == null ? "" : row.Cells[3].Value.ToString(),
                    Velocity          = velocity.ToString(),
                    Acceletation      = acceletation.ToString(),
                    Deceletation      = deceletation.ToString(),
                    UseOffset         = row.Cells[7].Value.ToString().ToUpper(),
                    NegativeMaxOffset = negativeMaxOffset.ToString(),
                    PositiveMaxOffset = positiveMaxOffset.ToString(),

                    ID                = row.Tag.ToString()
                };

                if (cDBPositionProc.Instance.GetRowCount(string.Format("ID = '{0}'", data[i].ID)) > 0)
                {
                    cDBPositionProc.Instance.UpdateRows(data[i], string.Format("ID = '{0}'", data[i].ID));
                }
                else
                {
                    cDBPositionProc.Instance.InsertRow(data[i]);
                }
                }
                catch (Exception ex)
                {
                    cLog.Instance.Write(eLogKind.EXCEPTION,ex);
                }
            }

            for (int i = 0; i < mAxesRemoved.Count; i++)
            {
                cDBPositionProc.Instance.DeleteRows(string.Format("ID = '{0}'", mAxesRemoved[i]));
            }
            mAxesRemoved.Clear();
            LoadPosition();
            cPopupMsgBox.Show("저장 완료 되었습니다.");

        }

        private void btnReLoad_Click(object sender, EventArgs e)
        {
            if (cPopupMsgBox.Show("저장 하기 전 작업 내용이 모두 제거 됩니다.\r\n진행 하시겠습니까?", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
            {
                LoadPosition();
            }
        } 
        #endregion

        #region # METHODS #
        private void Add(cDBPositionProc.cData pData)
        {
            cDBMAxesProc.cData[] axesDB = cDBMAxesProc.Instance.GetRows();
            string[] axisKey = axesDB.Select(p => p.AxisKey).ToArray();


            bool.TryParse(pData.UseOffset, out bool useOffset);

            DataGridViewRow row = new DataGridViewRow();
            
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.Key                                                                                    });
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.Name                                                                                   });
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.Discription                                                                            });
            row.Cells.Add(new DataGridViewComboBoxCell() { Value = pData.AxisKey, DataSource = axisKey, DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing });
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.Velocity                                                                               });
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.Acceletation                                                                           });
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.Deceletation                                                                           });
            row.Cells.Add(new DataGridViewCheckBoxCell() { Value = useOffset                                                                                    });
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.NegativeMaxOffset                                                                      });
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.PositiveMaxOffset                                                                      });
            row.Tag = pData.ID;

            dgList.Rows.Add(row);

            row.Cells[0].ReadOnly = true;
        }

        private void LoadPosition()
        {
            cDBPositionProc.cData[] data = cDBPositionProc.Instance.GetRows().OrderBy(p => p.GroupKey).ToArray();

            dgList.Rows.Clear();

            for (int i = 0; i < data.Length; i++) Add(data[i]);
        }

        private bool Validation()
        {
            dgList.EndEdit();
            dgList.ClearSelection();

            try
            {
                for (int i = 0; i < dgList.RowCount; i++)
                {
                    DataGridViewRow row = dgList.Rows[i];
                    if (row.Cells[0].Value == null || string.IsNullOrWhiteSpace(row.Cells[0].Value.ToString())) { cPopupMsgBox.Show("Position Key를 입력해 주세요" ); row.Cells[0].Selected = true; return false; }
                    if (row.Cells[1].Value == null || string.IsNullOrWhiteSpace(row.Cells[1].Value.ToString())) { cPopupMsgBox.Show("Position Name을 입력해 주세요"); row.Cells[1].Selected = true; return false; }
                    if (row.Cells[3].Value == null || string.IsNullOrWhiteSpace(row.Cells[3].Value.ToString())) { cPopupMsgBox.Show("Axis를 선택 하세요."          ); row.Cells[3].Selected = true; return false; }

                    if (int   .TryParse(row.Cells[4].Value?.ToString()   , out int  velocity         ) == false) { cPopupMsgBox.Show("Velocity 입력 값이 잘못 되었습니다."    ); row.Cells[4].Selected = true; return false; }
                    if (int   .TryParse(row.Cells[5].Value?.ToString()   , out int  acceletation     ) == false) { cPopupMsgBox.Show("Acceleration 입력 값이 잘못 되었습니다."); row.Cells[5].Selected = true; return false; }
                    if (int   .TryParse(row.Cells[6].Value?.ToString()   , out int  deceletation     ) == false) { cPopupMsgBox.Show("Deceleration 입력 값이 잘못 되었습니다."); row.Cells[6].Selected = true; return false; }
                    if (double.TryParse(row.Cells[8].Value?.ToString(), out double  negativeMaxOffset) == false) { cPopupMsgBox.Show("- Offset 입력 값이 잘못 되었습니다."    ); row.Cells[8].Selected = true; return false; }
                    if (double.TryParse(row.Cells[9].Value?.ToString(), out double  positiveMaxOffset) == false) { cPopupMsgBox.Show("+Offset 입력 값이 잘못 되었습니다."     ); row.Cells[9].Selected = true; return false; }

                    if (velocity > 100    ) { cPopupMsgBox.Show("Velocity 값은 100보다 클 수 없습니다."    ); row.Cells[4].Selected = true; return false; }
                    if (velocity < 000    ) { cPopupMsgBox.Show("Velocity 값은 0보다 작을 수 없습니다."    ); row.Cells[4].Selected = true; return false; }
                    if (acceletation > 100) { cPopupMsgBox.Show("Acceletation 값은 100보다 클 수 없습니다."); row.Cells[5].Selected = true; return false; }
                    if (acceletation < 000) { cPopupMsgBox.Show("Acceletation 값은 0보다 작을 수 없습니다."); row.Cells[5].Selected = true; return false; }
                    if (deceletation > 100) { cPopupMsgBox.Show("Deceletation 값은 100보다 클 수 없습니다."); row.Cells[6].Selected = true; return false; }
                    if (deceletation < 000) { cPopupMsgBox.Show("Deceletation 값은 0보다 작을 수 없습니다."); row.Cells[6].Selected = true; return false; }

                }
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                if(dgList.SelectedCells.Count > 0) dgList.BeginEdit(true);
            }
        } 
        #endregion
       
    }
}
