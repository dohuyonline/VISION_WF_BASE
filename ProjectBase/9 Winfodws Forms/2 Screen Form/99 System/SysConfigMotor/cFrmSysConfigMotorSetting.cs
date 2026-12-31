using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using DBProc.SysConfig;
using MotionController;

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace VisionBase
{
    public partial class cFrmSysConfigMotorSetting : cFrmScreenBase
    {
        #region # DEFINED #
        public class cBoardInfoCellDesign
        {
            public bool Removed { get; set; }
            public int ID { get; set; }
            public int StartRowIdx { get; set; }
            public int RowCount { get; set; }
            public string Key { get; set; }
            public eControllerType BoardType { get; set; }
            public string[] ParameterNames { get; set; }
            public string[] ParameterValues { get; set; }
        } 
        #endregion

        #region # Fields #
        public List<cBoardInfoCellDesign> mCellDesign = new List<cBoardInfoCellDesign>(); 
        #endregion

        #region # Constructor #
        public cFrmSysConfigMotorSetting()
        {
            InitializeComponent();
            LoadBoardInfo();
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
            if (dgMotionBoard.SelectedCells.Count > 0)
            {
                DataGridViewCell cell = dgMotionBoard.SelectedCells[0];
                if (cell.ColumnIndex == 0 && mCellDesign.Any(p => p.Removed == false && p.StartRowIdx == cell.RowIndex) == false)
                {
                    dgMotionBoard.ClearSelection();
                    cBoardInfoCellDesign design = mCellDesign.FirstOrDefault(p => p.Removed == false && cell.RowIndex > p.StartRowIdx && cell.RowIndex <= p.StartRowIdx + p.RowCount);
                    if (design != null)
                    {
                        dgMotionBoard[cell.ColumnIndex, design.StartRowIdx].Selected = true;
                    }
                }
                else if (cell.ColumnIndex == 1)
                {
                    dgMotionBoard.ClearSelection();
                    dgMotionBoard[cell.ColumnIndex + 1, cell.RowIndex].Selected = true;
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
                        AddBoard(new cBoardInfoCellDesign() 
                        { 
                            ID = -1, 
                            Key = key, 
                            BoardType = eControllerType.TEST_CTR,
                            ParameterNames = GetParameterNames(eControllerType.TEST_CTR),
                            ParameterValues = new string[]{"","","",""}
                        });
                        break;
                    }
                }
            }
            else if (sender.Equals(btnSignalBoardRemove))
            {
                if (dgMotionBoard.SelectedCells.Count > 0)
                {
                    DataGridViewCell cell = dgMotionBoard.SelectedCells[0];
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
                dgMotionBoard.EndEdit();
                for (int i = 0; i < mCellDesign.Count; i++)
                {
                    cBoardInfoCellDesign design = mCellDesign[i];

                    if (design.Removed)
                    {
                        cDBMBoardProc.Instance.DeleteRows(string.Format("ID = {0}", design.ID));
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
                    cDBMBoardProc boardProc = cDBMBoardProc.Instance;

                    cDBMBoardProc.cData data = ToDBSBoardProcData(design);

                    if (cDBMBoardProc.Instance.GetRowCount(string.Format("ID = '{0}'", data.ID)) > 0)
                    {
                        cDBMBoardProc.Instance.UpdateRows(data, string.Format("ID = '{0}'", data.ID));
                    }
                    else
                    {
                        for (int id = 0; id < int.MaxValue; id++)
                        {
                            if (cDBMBoardProc.Instance.GetRowCount(string.Format("ID = '{0}'", id)) <= 0)
                            {
                                data.ID = id.ToString();
                                break;
                            }
                        }
                        cDBMBoardProc.Instance.InsertRow(data);
                    }
                }

                LoadBoardInfo();
                cPopupMsgBox.Show("저장 완료 되었습니다.");
            }
        } 
        #endregion

        #region # Board Methods #
        private string[] GetParameterNames(eControllerType pBoardType)
        {
            switch(pBoardType)
            {
                case eControllerType.TEST_CTR : return new string[0];;
                case eControllerType.AJIN     : return new string[]{"ConfigFile Path"};
                case eControllerType.EzMotionE: return new string[]{"IP HOST"};
            }
            return null;
        }

        private cDBMBoardProc.cData ToDBSBoardProcData(cBoardInfoCellDesign pCellDesign)
        {
            
            cDBMBoardProc.cData board = new cDBMBoardProc.cData()
            {
                ID = pCellDesign.ID.ToString(),
                ControlBoardType = pCellDesign.BoardType.ToString(),
                Key = pCellDesign.Key
            };

            for(int i=0; i< pCellDesign.ParameterNames.Length; i++)
            {
                switch(i)
                {
                    //case 0: board.Parameter1 = string.Format("{0},{1}", pCellDesign.ParameterNames[i], pCellDesign.ParameterValues[i]); break;
                    //case 1: board.Parameter2 = string.Format("{0},{1}", pCellDesign.ParameterNames[i], pCellDesign.ParameterValues[i]); break;
                    //case 2: board.Parameter3 = string.Format("{0},{1}", pCellDesign.ParameterNames[i], pCellDesign.ParameterValues[i]); break;
                    //case 3: board.Parameter4 = string.Format("{0},{1}", pCellDesign.ParameterNames[i], pCellDesign.ParameterValues[i]); break;
                    case 0: board.Parameter1 = pCellDesign.ParameterValues[i]; break;
                    case 1: board.Parameter2 = pCellDesign.ParameterValues[i]; break;
                    case 2: board.Parameter3 = pCellDesign.ParameterValues[i]; break;
                    case 3: board.Parameter4 = pCellDesign.ParameterValues[i]; break;
                }
            }

            return board;
        }

        private bool UpdateData(cBoardInfoCellDesign pCellDesign)
        {
            try
            {
                pCellDesign.Key = dgMotionBoard[0, pCellDesign.StartRowIdx].Value.ToString();
                
                eControllerType boardType = eControllerType.TEST_CTR;

                if (Enum.TryParse<eControllerType>(dgMotionBoard[2, pCellDesign.StartRowIdx].Value.ToString(), out boardType))
                {
                    pCellDesign.BoardType = boardType;
                    dgMotionBoard[2, pCellDesign.StartRowIdx].Style.ForeColor = cStyle.InputText;
                }
                else
                {
                    dgMotionBoard[2, pCellDesign.StartRowIdx].Selected = true;
                    dgMotionBoard[2, pCellDesign.StartRowIdx].Style.ForeColor = cStyle.Error;
                    return false;
                }

                for (int i = 0; i < pCellDesign.ParameterNames.Length; i++)
                {
                    object value = dgMotionBoard[2, pCellDesign.StartRowIdx + i + 1].Value;

                    pCellDesign.ParameterValues[i] = value == null? "": value.ToString();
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
            dgMotionBoard.Rows.Clear();
            mCellDesign.Clear();

            cDBMBoardProc.cData[] datas = cDBMBoardProc.Instance.GetRows("ID >= 0");

            for (int i = 0; i < datas.Length; i++)
            {
                Enum.TryParse(datas[i].ControlBoardType, out eControllerType boardType);

                cBoardInfoCellDesign design = new cBoardInfoCellDesign()
                {
                    ID = Convert.ToInt32(datas[i].ID),
                    Key = datas[i].Key,
                    BoardType = boardType,
                };

                design.ParameterNames  = GetParameterNames(boardType);
                design.ParameterValues = new string[4];

                if(design.ParameterNames != null)
                {
                    for (int paramIdx = 0; paramIdx < design.ParameterNames.Length; paramIdx++)
                    {
                        string parameterStr = "";
                        switch (i)
                        {
                            case 0: parameterStr = datas[i].Parameter1.ToString(); break;
                            case 1: parameterStr = datas[i].Parameter2.ToString(); break;
                            case 2: parameterStr = datas[i].Parameter3.ToString(); break;
                            case 3: parameterStr = datas[i].Parameter4.ToString(); break;
                        }

                        if(string.IsNullOrWhiteSpace(parameterStr) == false)
                        {
                            //string[] value = parameterStr.Split(',');

                            //if(value.Length == 2)
                            {
                                design.ParameterValues[paramIdx] = parameterStr;
                            }
                        }

                        
                    }
                }

                AddBoard(design);
            }
        }

        public void AddBoard(cBoardInfoCellDesign pCellDesign)
        {
            //if(mCellDesign.Any(p => p.ID == pCellDesign.ID)) return;

            pCellDesign.StartRowIdx = dgMotionBoard.Rows.Count;
            pCellDesign.RowCount = 1 + ((pCellDesign.ParameterNames == null) ? 0 : pCellDesign.ParameterNames.Length);

            DataGridViewRow firstRow = new DataGridViewRow();
            firstRow.Cells.Add(new DataGridViewTextBoxCell () { Value = pCellDesign.Key });
            firstRow.Cells.Add(new DataGridViewTextBoxCell () { Value = "Board Type" });
            firstRow.Cells.Add(new DataGridViewComboBoxCell() { DataSource = Enum.GetNames(typeof(eControllerType)), Value = pCellDesign.BoardType.ToString(), DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing });

            dgMotionBoard.Rows.Add(firstRow);

            if (pCellDesign.ParameterNames != null)
            {
                for (int i = 0; i < pCellDesign.ParameterNames.Length; i++)
                {
                    string value = (pCellDesign.ParameterValues != null && pCellDesign.ParameterValues.Length > i) ? pCellDesign.ParameterValues[i] : "";
                    dgMotionBoard.Rows.Add("", pCellDesign.ParameterNames[i], value);
                }
            }

            mCellDesign.Add(pCellDesign);
        }

        public void DeleteBoard(cBoardInfoCellDesign pCellDesign)
        {
            List<DataGridViewRow> deleteTaget = new List<DataGridViewRow>();

            for (int i = pCellDesign.StartRowIdx; i < pCellDesign.StartRowIdx + pCellDesign.RowCount; i++)
            {
                deleteTaget.Add(dgMotionBoard.Rows[i]);
            }

            for (int i = 0; i < deleteTaget.Count; i++)
            {
                dgMotionBoard.Rows.Remove(deleteTaget[i]);
            }

            cBoardInfoCellDesign[] target = mCellDesign.Where(p => p.Removed == false && p.StartRowIdx > pCellDesign.StartRowIdx).ToArray();

            for (int i = 0; i < target.Length; i++)
            {
                target[i].StartRowIdx = target[i].StartRowIdx - deleteTaget.Count;
            }

            pCellDesign.Removed = true;
        } 
        #endregion

    }
}


