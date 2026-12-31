using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using DBProc.SysConfig;
using Drv.Control;
using SignalController;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace VisionBase
{
    public partial class cFrmSysConfigSignalSetting : cFrmScreenBase
    {
        public class cBoardInfoCellDesign
        {
            public bool                     Removed         { get; set;}
            public int                      ID              { get; set;}
            public int                      StartRowIdx     { get; set;}
            public int                      RowCount        { get; set;}
            public string                   Key             { get; set;}
            public eBoardType  BoardType       { get; set;}
            public int                      BitXCount      { get; set;}
            public int                      BitYCount     { get; set;}
            public string[]                 ParameterNames  { get; set;}
            public string[]                 ParameterValues { get; set;}
        }

        #region # Fields #
        public List<cBoardInfoCellDesign> mCellDesign = new List<cBoardInfoCellDesign>(); 
        public string SelectedBoardKey = "";
        #endregion

        #region # Constructor #
        public cFrmSysConfigSignalSetting()
        {
            InitializeComponent();
            LoadBoardInfo();
            //LoadGroupInfo();
        } 
        #endregion

        #region # Board Events #
        private void dgSignalBoard_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex == 0)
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

        private void dgSignalBoard_SelectionChanged(object sender, EventArgs e)
        {
            if (dgSignalBoard.SelectedCells.Count > 0)
            {
                DataGridViewCell cell = dgSignalBoard.SelectedCells[0];
                cBoardInfoCellDesign design = mCellDesign.FirstOrDefault(p => p.Removed == false &&  cell.RowIndex >= p.StartRowIdx  && cell.RowIndex < p.StartRowIdx + p.RowCount);

                if(design == null) return;
                if(SelectedBoardKey != design.Key)
                {
                    SelectedBoardKey = design.Key;
                    //LoadGroupInfo();
                }

                if (cell.ColumnIndex == 0 && mCellDesign.Any(p => p.Removed == false && p.StartRowIdx == cell.RowIndex) == false)
                {
                    dgSignalBoard.ClearSelection();
                    if (design != null)
                    {
                        dgSignalBoard[cell.ColumnIndex, design.StartRowIdx].Selected = true;
                    }
                }
                else if (cell.ColumnIndex == 1)
                {
                    dgSignalBoard.ClearSelection();
                    dgSignalBoard[cell.ColumnIndex + 1, cell.RowIndex].Selected = true;
                }
            }
        }

        private void btnSignalBoardEvent(object sender, EventArgs e)
        {
            if (sender.Equals(btnSignalBoardAdd))
            {
                string key = "NewBoard";

                for (int i = 0; i < int.MaxValue; i++)
                {
                    if (mCellDesign.Any(p => p.Removed == false && p.Key == key))
                    {
                        key = string.Format("NewBoard{0}", i);
                    }
                    else
                    {
                        AddBoard(new cBoardInfoCellDesign() { ID = -1, Key = key, BoardType = eBoardType.Simulator, BitXCount = 999, BitYCount = 999 });
                        break;
                    }
                }
            }
            else if (sender.Equals(btnSignalBoardRemove))
            {
                if (dgSignalBoard.SelectedCells.Count > 0)
                {
                    DataGridViewCell cell = dgSignalBoard.SelectedCells[0];
                    if (cell.ColumnIndex == 0 && mCellDesign.Any(p => p.Removed == false && p.StartRowIdx == cell.RowIndex))
                    {
                        cBoardInfoCellDesign design = mCellDesign.FirstOrDefault(p => p.Removed == false && cell.RowIndex == p.StartRowIdx);
                        if (cPopupMsgBox.Show(string.Format("{0}을 삭제 하시겠습니까?", design.Key), MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
                        {
                            DeleteBoard(design);
                        }
                    }
                }
            }
            else if (sender.Equals(btnSignalBoardReLoad))
            {
                if (cPopupMsgBox.Show("저장 하기 전 작업 내용이 모두 제거 됩니다.\\r\n진행 하시겠습니까?", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
                {
                    LoadBoardInfo();
                }
            }
            else if (sender.Equals(btnSignalBoardSave))
            {
                dgSignalBoard.EndEdit();
                for (int i = 0; i < mCellDesign.Count; i++)
                {
                    cBoardInfoCellDesign design = mCellDesign[i];

                    if (design.Removed)
                    {
                        cDBSBoardProc.Instance.DeleteRows(string.Format("ID = '{0}'", design.ID));
                        mCellDesign.Remove(design);
                    }
                    else
                    {
                        if (UpdateData(design) == false)
                        {
                            cPopupMsgBox.Show("값 형식이 잘못 되었습니다.");
                            return;
                        }
                    }
                }

                for (int i = 0; i < mCellDesign.Count; i++)
                {
                    cBoardInfoCellDesign design = mCellDesign[i];

                    cDBSBoardProc.cData data = ToDBSBoardProcData(design);

                    if (cDBSBoardProc.Instance.GetRowCount(string.Format("ID = '{0}'", data.ID)) > 0)
                    {
                        cDBSBoardProc.Instance.UpdateRows(data, string.Format("ID = '{0}'", data.ID));
                    }
                    else
                    {
                        for (int id = 0; id < int.MaxValue; id++)
                        {
                            if (cDBSBoardProc.Instance.GetRowCount(string.Format("ID = '{0}'", id)) <= 0)
                            {
                                data.ID = id.ToString();
                                break;
                            }
                        }
                        cDBSBoardProc.Instance.InsertRow(data);
                    }
                }

                LoadBoardInfo();
                cPopupMsgBox.Show("저장 완료 되었습니다.");
            }
        } 
        #endregion

        #region # Board Methods #
        private cDBSBoardProc.cData ToDBSBoardProcData(cBoardInfoCellDesign pCellDesign)
        {
            string[] values = pCellDesign.ParameterValues;

            cDBSBoardProc.cData board = new cDBSBoardProc.cData()
            {
                ID = pCellDesign.ID.ToString(),
                BoardType = pCellDesign.BoardType.ToString(),
                BitXCount = pCellDesign.BitXCount.ToString(),
                BitYCount = pCellDesign.BitYCount.ToString(),
                Key = pCellDesign.Key,

                Parameter1  = (values != null && values.Length > 0)? values[0]: "",
                Parameter2  = (values != null && values.Length > 1)? values[1]: "",
                Parameter3  = (values != null && values.Length > 2)? values[2]: "",
                Parameter4  = (values != null && values.Length > 3)? values[3]: "",
                Parameter5  = (values != null && values.Length > 4)? values[4]: "",
                Parameter6  = (values != null && values.Length > 5)? values[5]: "",
                Parameter7  = (values != null && values.Length > 6)? values[6]: "",
                Parameter8  = (values != null && values.Length > 7)? values[7]: "",
                Parameter9  = (values != null && values.Length > 8)? values[8]: "",
                Parameter10 = (values != null && values.Length > 9)? values[9]: "",
                
            };

            return board;
        }

        private bool UpdateData(cBoardInfoCellDesign pCellDesign)
        {
            try
            {
                pCellDesign.Key = dgSignalBoard[0, pCellDesign.StartRowIdx].Value.ToString();

                eBoardType boardType = eBoardType.Simulator;

                if (Enum.TryParse<eBoardType>(dgSignalBoard[2, pCellDesign.StartRowIdx].Value.ToString(), out boardType))
                {
                    pCellDesign.BoardType = boardType;
                    dgSignalBoard[2, pCellDesign.StartRowIdx].Style.ForeColor = cStyle.InputText;
                }
                else
                {
                    dgSignalBoard[2, pCellDesign.StartRowIdx].Selected = true;
                    dgSignalBoard[2, pCellDesign.StartRowIdx].Style.ForeColor = cStyle.Error;
                    return false;
                }



                if (int.TryParse(dgSignalBoard[2, pCellDesign.StartRowIdx + 1].Value.ToString(), out int cnt))
                {
                    pCellDesign.BitXCount = cnt;
                    dgSignalBoard[2, pCellDesign.StartRowIdx + 1].Style.ForeColor = cStyle.Error;
                }
                else
                {
                    dgSignalBoard[2, pCellDesign.StartRowIdx + 1].Selected = true;
                    dgSignalBoard[2, pCellDesign.StartRowIdx + 1].Style.ForeColor = cStyle.Error;
                    return false;
                }

                if (int.TryParse(dgSignalBoard[2, pCellDesign.StartRowIdx + 2].Value.ToString(), out cnt))
                {
                    pCellDesign.BitYCount = cnt;
                    dgSignalBoard[2, pCellDesign.StartRowIdx + 2].Style.ForeColor = cStyle.Error;
                }
                else
                {
                    dgSignalBoard[2, pCellDesign.StartRowIdx + 2].Selected = true;
                    dgSignalBoard[2, pCellDesign.StartRowIdx + 2].Style.ForeColor = cStyle.Error;
                    return false;
                }

                if(pCellDesign.ParameterValues != null)
                {
                    for(int i=0; i< pCellDesign.ParameterValues.Length ; i++)
                    {
                        int rowIdx = pCellDesign.StartRowIdx + 3 + i;

                        if(dgSignalBoard.RowCount > rowIdx) pCellDesign.ParameterValues[i] = dgSignalBoard[2, rowIdx].Value.ToString();
                    }
                }

                return true;
            }
            catch
            {
                return false;
            }

        }

        public void LoadBoardInfo()
        {
            dgSignalBoard.Rows.Clear();
            mCellDesign.Clear();

            cDBSBoardProc.cData[] datas = cDBSBoardProc.Instance.GetRows("ID >= 0");

            for (int i = 0; i < datas.Length; i++)
            {
                Enum.TryParse<eBoardType>(datas[i].BoardType, out eBoardType boardType);
                cBoardInfoCellDesign design = new cBoardInfoCellDesign()
                {
                    ID = Convert.ToInt32(datas[i].ID),
                    Key = datas[i].Key,
                    BoardType = boardType,
                    BitXCount = Convert.ToInt32(datas[i].BitXCount),
                    BitYCount = Convert.ToInt32(datas[i].BitYCount),
                    ParameterNames = null,
                    ParameterValues = null,
                };

                if(boardType == eBoardType.DeviceNet) 
                {
                }
                else if (boardType == eBoardType.CC_LINK)
                {
                    design.ParameterNames = new string[]
                    {
                       "ChannelNumber",
                       "WordXCount",
                       "WordYCount",
                       "StartXAddressBit",
                       "StartYAddressBit",
                       "StartXAddressWord",
                       "StartYAddressWord",
                       //"BitAddressType",
                       //"WordAddressType",
                    };

                    design.ParameterValues = new string[]
                    {
                        datas[i].Parameter1,
                        datas[i].Parameter2,
                        datas[i].Parameter3,
                        datas[i].Parameter4,
                        datas[i].Parameter5,
                        datas[i].Parameter6,
                        datas[i].Parameter7,
                        datas[i].Parameter8,
                        datas[i].Parameter9,
                    };
                }
                AddBoard(design);
            }
        }

        public void AddBoard(cBoardInfoCellDesign pCellDesign)
        {
            //if(mCellDesign.Any(p => p.ID == pCellDesign.ID)) return;

            pCellDesign.StartRowIdx = dgSignalBoard.Rows.Count;
            pCellDesign.RowCount = 3 + ((pCellDesign.ParameterNames == null) ? 0 : pCellDesign.ParameterNames.Length);

            DataGridViewRow firstRow = new DataGridViewRow();
            firstRow.Cells.Add(new DataGridViewTextBoxCell()  { Value = pCellDesign.Key });
            firstRow.Cells.Add(new DataGridViewTextBoxCell()  { Value = "Board Type" });
            firstRow.Cells.Add(new DataGridViewComboBoxCell() { DataSource = Enum.GetNames(typeof(eBoardType)), Value = pCellDesign.BoardType.ToString(), DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing });

            dgSignalBoard.Rows.Add(firstRow);
            dgSignalBoard.Rows.Add("", "BitX Count", pCellDesign.BitXCount.ToString());
            dgSignalBoard.Rows.Add("", "BitY Count", pCellDesign.BitYCount.ToString());

            if (pCellDesign.ParameterNames != null)
            {
                for (int i = 0; i < pCellDesign.ParameterNames.Length; i++)
                {
                    string value = (pCellDesign.ParameterValues != null && pCellDesign.ParameterValues.Length > i) ? pCellDesign.ParameterValues[i] : "";

                    dgSignalBoard.Rows.Add("", pCellDesign.ParameterNames[i], value);
                }
            }

            mCellDesign.Add(pCellDesign);
        }

        public void DeleteBoard(cBoardInfoCellDesign pCellDesign)
        {
            List<DataGridViewRow> deleteTaget = new List<DataGridViewRow>();

            for (int i = pCellDesign.StartRowIdx; i < pCellDesign.StartRowIdx + pCellDesign.RowCount; i++)
            {
                deleteTaget.Add(dgSignalBoard.Rows[i]);
            }

            for (int i = 0; i < deleteTaget.Count; i++)
            {
                dgSignalBoard.Rows.Remove(deleteTaget[i]);
            }

            cBoardInfoCellDesign[] target = mCellDesign.Where(p => p.Removed == false && p.StartRowIdx > pCellDesign.StartRowIdx).ToArray();

            for (int i = 0; i < target.Length; i++)
            {
                target[i].StartRowIdx = target[i].StartRowIdx - deleteTaget.Count;
            }

            pCellDesign.Removed = true;
        } 
        #endregion

        /*
        #region # Group Events #
        private void btnSignalGroupEvents(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(SelectedBoardKey)) 
            {
                trGroupList.Nodes.Clear();
                return;
            }

            if (sender.Equals(btnSignalGroupAdd))
            {
                string key = "New";

                for (int i = 0; i < int.MaxValue; i++)
                {
                    if (NodeTextContains(key))
                    {
                        key = string.Format("New{0}", i);
                    }
                    else
                    {
                        int idx = 0;
                        for (; idx < int.MaxValue; idx++)
                        {
                            if(cDBSGroupProc.Instance.GetRowCount(string.Format("GroupIndex = {0}",idx)) == 0) break;
                        }

                        cTreeEditNode node = new cTreeEditNode() {Name = idx.ToString(), Text = key, CanEdit = true };
                        trGroupList.Nodes.Add(node);
                        break;
                    }
                }
            }
            else if (sender.Equals(btnSignalGroupRemove))
            {
                if (trGroupList.SelectedNode != null)
                {
                    trGroupList.Nodes.Remove(trGroupList.SelectedNode);
                }
            }
            else if (sender.Equals(btnSignalGroupReload))
            {
                if (cPopupMsgBox.Show("저장 하기 전 작업 내용이 모두 제거 됩니다.\r\n진행 하시겠습니까?", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
                {
                    LoadGroupInfo();
                }
            }
            else if (sender.Equals(btnSignalGroupSave))
            {
                if (cDBSGroupProc.Instance.DeleteRows($"Boardkey = '{SelectedBoardKey}'"))
                {
                    foreach (TreeNode n in trGroupList.Nodes)
                    {
                        cDBSGroupProc.cData data = new cDBSGroupProc.cData() {GroupIndex = n.Name, Boardkey = SelectedBoardKey, GroupName = n.Text };

                        cDBSGroupProc.Instance.InsertRow(data);
                    }
                }
                LoadGroupInfo();
                cPopupMsgBox.Show("저장 되었습니다.");
            }
        } 
        #endregion

        #region # Group Methods #
        private bool NodeTextContains(string pText)
        {
            foreach (TreeNode n in trGroupList.Nodes)
            {
                if (n.Text == pText) return true;
            }
            return false;
        }

        private void LoadGroupInfo()
        {
            trGroupList.Nodes.Clear();

            cDBSGroupProc.cData[] datas = cDBSGroupProc.Instance.GetRows($"Boardkey = '{SelectedBoardKey}'");

            foreach (cDBSGroupProc.cData data in datas)
            {
                cTreeEditNode node = new cTreeEditNode() {Name = data.GroupIndex, Text = data.GroupName, CanEdit = true };

                trGroupList.Nodes.Add(node);
            }
        } 
        #endregion
        */
    }
}
