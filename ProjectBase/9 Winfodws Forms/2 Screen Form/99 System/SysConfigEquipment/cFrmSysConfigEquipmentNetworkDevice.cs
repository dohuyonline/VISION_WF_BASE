using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Windows.Forms;
using DBProc.SysConfig;

namespace VisionBase
{
    public partial class cFrmSysConfigEquipmentNetworkDevice : cFrmScreenBase
    {
        #region # DEFINED #
        public class cCellDesign
        {
            public bool Removed { get; set; }
            public string OrgKey { get; set; }
            public string Key { get; set; }
            public int StartRowIdx { get; set; }
            public int RowCount { get; set; }
        } 
        #endregion

        #region # FIELDS #
        public List<cCellDesign> mCellDesign = new List<cCellDesign>();  
        #endregion

        #region # CONSTRUCTOR #
        public cFrmSysConfigEquipmentNetworkDevice()
        {
            InitializeComponent();
        } 
        #endregion

        #region # EVENT METHODS #
        private void Form_LoadEvent(object sender, EventArgs e)
        {
            LoadDevice();
            cGridViewStyle.SetGridViewStyle(dgList);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            for (int id = 0; id < int.MaxValue; id++)
            {
                string key = $"NEW_{id}";
                bool r1 = cDBDeviceProc.Instance.GetRowCount(string.Format("Key = '{0}'", key)) <= 0;
                bool r2 = mCellDesign.Any(p => p.Key == key) == false;
                if (r1 && r2)
                {
                    Add(new cDBDeviceProc.cData() { Key = key, NetworkType = "TCP/IP", });
                    break;
                }
            }
            return;
        }


        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgList.SelectedCells.Count > 0)
            {
                DataGridViewRow row = dgList.Rows[dgList.SelectedCells[0].RowIndex];

                string key = row.Cells[0].Value.ToString();
                if (cPopupMsgBox.Show(string.Format("{0}을 삭제 하시겠습니까?", key), MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
                {
                    cCellDesign design = mCellDesign.FirstOrDefault(p => p.Key == key);
                    List<DataGridViewRow> deleteTaget = new List<DataGridViewRow>();

                    for (int i = design.StartRowIdx; i < design.StartRowIdx + design.RowCount; i++)
                    {
                        deleteTaget.Add(dgList.Rows[i]);
                    }

                    for (int i = 0; i < deleteTaget.Count; i++)
                    {
                        dgList.Rows.Remove(deleteTaget[i]);
                    }

                    cCellDesign[] target = mCellDesign.Where(p => p.Removed == false && p.StartRowIdx > design.StartRowIdx).ToArray();

                    for (int i = 0; i < target.Length; i++)
                    {
                        target[i].StartRowIdx = target[i].StartRowIdx - deleteTaget.Count;
                    }

                    design.Removed = true;

                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //if (dgList.Rows.Count == 0) return;
            dgList.EndEdit();

            if (Validation() == false) return;

            for (int i = 0; i < mCellDesign.Count; i++)
            {
                if (mCellDesign[i].Removed)
                {
                    cDBDeviceProc.Instance.DeleteRows(string.Format("Key = '{0}'", mCellDesign[i].Key));
                    mCellDesign.RemoveAt(i);
                    i = -1;
                    continue;
                }
            }

            for (int i = 0; i < mCellDesign.Count; i++)
            {
                DataGridViewRow row = dgList.Rows[mCellDesign[i].StartRowIdx];
                cDBDeviceProc.cData data = new cDBDeviceProc.cData
                {
                    Key         = row.Cells[0].Value.ToString(),
                    NetworkType = row.Cells[1].Value.ToString(),
                    Enable      = row.Cells[2].Value.ToString()
                };

                string ToString(object s)
                {
                    if (s != null)
                        return s.ToString();
                    else
                        return "";
                }

                if (mCellDesign[i].RowCount == 2)   //TCP
                {
                    data.Parameter1 = ToString(dgList[4, mCellDesign[i].StartRowIdx + 0].Value);
                    data.Parameter2 = ToString(dgList[4, mCellDesign[i].StartRowIdx + 1].Value);
                }
                else if (mCellDesign[i].RowCount == 5) //COM
                {
                    data.Parameter3 = ToString(dgList[4, mCellDesign[i].StartRowIdx + 0].Value);
                    data.Parameter4 = ToString(dgList[4, mCellDesign[i].StartRowIdx + 1].Value);
                    data.Parameter5 = ToString(dgList[4, mCellDesign[i].StartRowIdx + 2].Value);
                    data.Parameter6 = ToString(dgList[4, mCellDesign[i].StartRowIdx + 3].Value);
                    data.Parameter7 = ToString(dgList[4, mCellDesign[i].StartRowIdx + 4].Value);
                }

                if (cDBDeviceProc.Instance.GetRowCount(string.Format("Key = '{0}'", data.Key)) > 0)
                {
                    cDBDeviceProc.Instance.UpdateRows(data, string.Format("Key = '{0}'", data.Key));
                }
                else
                {
                    cDBDeviceProc.Instance.InsertRow(data);
                }
            }

            LoadDevice();
            cPopupMsgBox.Show("저장 완료 되었습니다.");

        }

        private void btnReLoad_Click(object sender, EventArgs e)
        {
            if (cPopupMsgBox.Show("저장 하기 전 작업 내용이 모두 제거 됩니다.\r\n진행 하시겠습니까?", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
            {
                LoadDevice();
            }
        }

        private void dgList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgList_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex == 0 || e.ColumnIndex == 1 || e.ColumnIndex == 2 || e.ColumnIndex == 3)
            {
                if (mCellDesign.Any(p => p.Removed == false && p.StartRowIdx == e.RowIndex))
                {
                    e.AdvancedBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.Single;
                    e.AdvancedBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.None;
                }
                else
                {
                    e.AdvancedBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
                    e.AdvancedBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.None;
                }
            }
        }

        private void dgList_SelectionChanged(object sender, EventArgs e)
        {
            if (dgList.SelectedCells.Count > 0)
            {
                DataGridViewCell cell = dgList.SelectedCells[0];
                if (cell.ColumnIndex <= 3 && mCellDesign.Any(p => p.Removed == false && p.StartRowIdx == cell.RowIndex) == false)
                {
                    dgList.ClearSelection();
                    cCellDesign design = mCellDesign.FirstOrDefault(p => p.Removed == false && cell.RowIndex > p.StartRowIdx && cell.RowIndex <= p.StartRowIdx + p.RowCount);
                    if (design != null)
                    {
                        dgList[cell.ColumnIndex, design.StartRowIdx].Selected = true;
                    }
                }
                else if (cell.ColumnIndex == 3)
                {
                    dgList.ClearSelection();
                    dgList[cell.ColumnIndex + 1, cell.RowIndex].Selected = true;
                }
            }
        } 
        #endregion

        #region # METHODS #
        private void Add(cDBDeviceProc.cData pData)
        {
            cDBMAxesProc.cData[] axesDB = cDBMAxesProc.Instance.GetRows();
            string[] axisKey = axesDB.Select(p => p.AxisKey).ToArray();

            bool.TryParse(pData.Enable, out bool enable);
            int rowCnt = pData.NetworkType == "Serial" ? 5 : 2;

            mCellDesign.Add(new cCellDesign()
            {
                StartRowIdx = dgList.RowCount,
                RowCount = rowCnt,
                Key = pData.Key,
                OrgKey = pData.Key,
            });

            DataGridViewRow firstRow = new DataGridViewRow();
            firstRow.Cells.Add(new DataGridViewTextBoxCell() { Value = pData.Key });
            firstRow.Cells.Add(new DataGridViewComboBoxCell() { Value = pData.NetworkType, DataSource = new string[] { "Serial", "TCP/IP" }, DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing });
            firstRow.Cells.Add(new DataGridViewCheckBoxCell() { Value = enable });
            firstRow.Cells.Add(new DataGridViewTextBoxCell() { Value = rowCnt == 2 ? "IP" : "ComPort" });
            if(rowCnt == 2) firstRow.Cells.Add(new DataGridViewTextBoxCell() {Value = pData.Parameter1});
            else 
            {
                string[] comPortNames = SerialPort.GetPortNames();

                if(comPortNames.Length == 0)
                {
                    comPortNames = new string[9];
                    for (int i = 0; i < comPortNames.Length; i++) comPortNames[i] = string.Format("COM{0}", i + 1);
                }
                firstRow.Cells.Add(new DataGridViewComboBoxCell()
                           {
                               Value = pData.Parameter3,
                               DataSource = comPortNames,
                               DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                           });
            }
            dgList.Rows.Add(firstRow);

            for (int i = 1; i < rowCnt; i++)
            {
                DataGridViewRow row = new DataGridViewRow();

                //row.Cells.Add(new DataGridViewTextBoxCell());
                row.Cells.Add(new DataGridViewTextBoxCell());
                row.Cells.Add(new DataGridViewTextBoxCell());
                row.Cells.Add(new DataGridViewTextBoxCell());
                if (rowCnt == 2)
                {

                    row.Cells.Add(new DataGridViewTextBoxCell() { Value = "PORT" });
                    row.Cells.Add(new DataGridViewTextBoxCell() { Value = pData.Parameter2 });
                }
                else
                {
                    switch (i)
                    {
                        case 1:
                            row.Cells.Add(new DataGridViewTextBoxCell() { Value = "BaudRate" });
                            row.Cells.Add(new DataGridViewComboBoxCell()
                            {
                                Value = pData.Parameter4,
                                DataSource = new string[] { "2400", "4800", "9600", "19200", "38400", "57600", "115200" },
                                DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                            });
                            break;
                        case 2:
                            row.Cells.Add(new DataGridViewTextBoxCell() { Value = "StopBit" });
                            row.Cells.Add(new DataGridViewComboBoxCell()
                            {
                                Value = pData.Parameter5,
                                DataSource = new string[] { "None", "One", "Two", "OnePointFive" },
                                DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                            });
                            break;
                        case 3:
                            row.Cells.Add(new DataGridViewTextBoxCell() { Value = "DataBits" });
                            row.Cells.Add(new DataGridViewComboBoxCell()
                            {
                                Value = pData.Parameter6,
                                DataSource = new string[] { "5", "6", "7", "8" },
                                DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                            });
                            break;
                        case 4:
                            row.Cells.Add(new DataGridViewTextBoxCell() { Value = "Parity" });
                            row.Cells.Add(new DataGridViewComboBoxCell()
                            {
                                Value = pData.Parameter7,
                                DataSource = new string[] { "None", "Odd", "Even", "Mark", "Space" },
                                DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                            });
                            break;
                    }
                }
                dgList.Rows.Add(row);
            }



        }

        private void LoadDevice()
        {
            cDBDeviceProc.cData[] data = cDBDeviceProc.Instance.GetRows();

            dgList.Rows.Clear();
            mCellDesign.Clear();
            for (int i = 0; i < data.Length; i++) Add(data[i]);
        }

        private bool Validation()
        {
            dgList.EndEdit();
            dgList.ClearSelection();

            for (int i = 0; i < mCellDesign.Count; i++)
            {
                if(mCellDesign[i].Removed) continue;

                DataGridViewRow startRow = dgList.Rows[mCellDesign[i].StartRowIdx];

               // if (startRow.Cells[0].Value == null || string.IsNullOrWhiteSpace(startRow.Cells[0].Value.ToString())) { cPopupMsgBox.Show("Device Name을 입력해 주세요"  ); startRow.Cells[0].Selected = true; return false; }
                if (startRow.Cells[1].Value == null || string.IsNullOrWhiteSpace(startRow.Cells[1].Value.ToString())) { cPopupMsgBox.Show("Key를 입력해 주세요"          ); startRow.Cells[1].Selected = true; return false; }
            }
            return true;
        } 
        #endregion

        private void dgList_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
            if(e.ColumnIndex == 5 && e.RowIndex == 0)
            {
                dgList[5,0].Value = "COM1";
            }
        }
    }
}
