using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using DBProc.SysConfig;
using ProjectCommon.Parameters;

namespace VisionBase
{
    public partial class cFrmParameterEdit : cFrmScreenBase
    {
        public enum eKindParam {SYSTEM,EQUIPMENT,RECIPE};

        [DllImport("User32.dll", EntryPoint = "SendMessage", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);
        
        private readonly eKindParam mParameterType = eKindParam.SYSTEM;
        private readonly bool mIsRecipe = false;
        public cFrmParameterEdit(eKindParam pParameterType)
        {
            InitializeComponent();

            mParameterType = pParameterType;
            mIsRecipe = pParameterType == eKindParam.RECIPE;

            LoadParameter();
            
            cGridViewStyle.SetGridViewStyle(dgParam);

            if(mIsRecipe)  dgParam.Columns[0].ReadOnly = false;
        }


        public static bool CheckValidation(eKindParam pParameterType)
        {
            while (true)
            {
                cFrmParameterEdit parameterEdit = new cFrmParameterEdit(pParameterType);

                if (parameterEdit.IsAlarm == false) return true;
                else
                {
                    cPopupMsgBox.Show($"{pParameterType} Parameter 설정이 완료 되지 않았습니다.");
                    parameterEdit.TopLevel = true;
                    parameterEdit.WindowState = FormWindowState.Normal;
                    parameterEdit.FormBorderStyle = FormBorderStyle.SizableToolWindow;
                    parameterEdit.Size = new System.Drawing.Size(parameterEdit.Size.Width, parameterEdit.Size.Height + 30);
                    parameterEdit.ShowDialog();
                }
            }

        }
        private void btnExport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "(.csv)|*.csv";
                dlg.Title = "Save File";

                if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();

                    foreach(DataGridViewColumn col in dgParam.Columns) sb.Append(string.Format("{0},", col.HeaderText));

                    
                    foreach(DataGridViewRow row in dgParam.Rows) 
                    {
                        sb.Append("\r\n");
                        foreach(DataGridViewCell cell in row.Cells) sb.Append(string.Format("{0},",  cell.Value));
                    }

                    if (File.Exists(dlg.FileName)) System.IO.File.Delete(dlg.FileName);

                    File.AppendAllText(dlg.FileName, sb.ToString(), Encoding.Default);
                }
            }
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "(.csv)|*.csv";
                dlg.Title = "Open File";

                if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    dgParam.Rows.Clear();
                    string filePath =  string.Format("{0}temp",dlg.FileName);
                    File.Copy(dlg.FileName,filePath);


                    string[] allText = File.ReadAllLines(filePath,Encoding.Default);

                    if (File.Exists(filePath)) System.IO.File.Delete(filePath);


                    prgBar.Maximum = allText.Length;
                    prgBar.Visible = true;
                    for(int i=1; i< allText.Length; i++)
                    {
                        string[] txtData = allText[i].Split(',');

                        if(txtData.Length >= 14 )
                        {
                            int idx = 0;
                            cDBParamsProc.cData data = new cDBParamsProc.cData()
                            {
                                GroupKey    = txtData[idx++].ToString(),
                                Type        = txtData[idx++].ToString(),
                                TypeDetail  = txtData[idx++].ToString(),
                                Key         = txtData[idx++].ToString(),
                                Name        = txtData[idx++].ToString(),
                                Discription = txtData[idx++].ToString(),
                                Min         = txtData[idx++].ToString(),
                                Max         = txtData[idx++].ToString(),
                                DefaultValue= txtData[idx++].ToString(),
                                Unit        = txtData[idx++].ToString(),
                                AccessLevel = txtData[idx++].ToString(),
                                Underline   = txtData[idx++].ToString(),
                                UserDefine  = txtData[idx++].ToString(),
                                Visible     = txtData[idx++].ToString()
                    
                            };
                            AddRow(data);
                        }
                        prgBar.Value = i;
                    }
                    prgBar.Visible = false;
                }
            }
        }

        private void btnSortUpDown(object sender, EventArgs e)
        {
            if (dgParam.SelectedCells.Count <= 0) return;

            bool isUp           = sender.Equals(btnSortUp);
            bool isDn           = sender.Equals(btnSortDown);
            int  selectedRowIdx = dgParam.SelectedCells[0].RowIndex;
            int  selectedColIdx = dgParam.SelectedCells[0].ColumnIndex;
            int  direction      = isUp ? -1 : +1;

            DataGridViewRow row = dgParam.Rows[selectedRowIdx];
            if (isUp && row.Index <= 0) return;
            if (isDn && row.Index >= dgParam.Rows.Count - 1) return;

            dgParam.Rows.Remove(row);
            dgParam.Rows.Insert(selectedRowIdx + direction, row);
            dgParam[selectedColIdx, selectedRowIdx + direction].Selected = true;
            
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string groupKey = mParameterType == eKindParam.RECIPE? "eDefault":mParameterType.ToString();

            cDBParamsProc.cData data = new cDBParamsProc.cData(groupKey,"")
            {
                IsRecipe    = mIsRecipe.ToString().ToUpper(),
                SortNumber  = dgParam.Rows.Count.ToString(),
                Type        = eParamType.UNKNOWN.ToString(),
                AccessLevel = eAccessLevel.Maker.ToString(),

            };

            AddRow(data);
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if(dgParam.SelectedCells.Count == 0) return;
            int rowIdx = dgParam.SelectedCells[0].RowIndex;

            DataGridViewRow row = dgParam.Rows[rowIdx];

            if(cPopupMsgBox.Show(string.Format("{0}을 삭제 하시겠습니까?",row.Cells[3].Value.ToString()), MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            dgParam.Rows.Remove(row);
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            LoadParameter();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            dgParam.EndEdit();

            if(mParameterType == eKindParam.RECIPE)
            {
                if(cDBParamsProc.Instance.DeleteRows(string.Format("GroupKey <> '{0}' AND GroupKey <> '{1}'", "SYSTEM", "EQUIPMENT")) == false) return;
            }
            else
            {
                if(cDBParamsProc.Instance.DeleteRows(string.Format("GroupKey = '{0}'", mParameterType)) == false) return;
            }

            //List<cDBParamsProc.cData> dataList = new List<cDBParamsProc.cData>();

            string ToString(object s)
            {
                if (s != null)
                    return s.ToString();
                else
                    return "";
            }

            int sortNumber = 0;

            ShowPrograssBar(dgParam.Rows.Count);
            foreach (DataGridViewRow row in dgParam.Rows)
            {
                int idx = 0;
                cDBParamsProc.cData data = new cDBParamsProc.cData()
                {
                    IsRecipe    = mIsRecipe.ToString().ToUpper(),
                    GroupKey    = ToString(row.Cells[idx++].Value),
                    SortNumber  = sortNumber++.ToString(),
                    Type        = ToString(row.Cells[idx++].Value),
                    TypeDetail  = ToString(row.Cells[idx++].Value),
                    Key         = ToString(row.Cells[idx++].Value),
                    Name        = ToString(row.Cells[idx++].Value),
                    Discription = ToString(row.Cells[idx++].Value),
                    Min         = ToString(row.Cells[idx++].Value),
                    Max         = ToString(row.Cells[idx++].Value),
                    DefaultValue= ToString(row.Cells[idx++].Value),
                    Unit        = ToString(row.Cells[idx++].Value),
                    AccessLevel = ToString(row.Cells[idx++].Value),
                    Underline   = ToString(row.Cells[idx++].Value).ToUpper(),
                    UserDefine  = ToString(row.Cells[idx++].Value).ToUpper(),
                    Visible     = ToString(row.Cells[idx++].Value).ToUpper()
                };
                cDBParamsProc.Instance.InsertRow(data);
                foreach (DataGridViewCell cell in row.Cells) cell.Style.ForeColor = cStyle.InputText;
                prgBar.Value += 1;
                Application.DoEvents();
            }
            HidePrograssBar();
            //cParameter.Instance.CheckDefineRcp();
            cParameter.Instance.CheckDefineSystem();
            
            LoadParameter();

            cParameterGroup paramGroup = cParameter.Instance[mParameterType];
            if(paramGroup != null)
            {
                paramGroup.Clear();

                cDBParamsProc.cData[] datas = cDBParamsProc.Instance.GetRows(string.Format("GroupKey = '{0}' ORDER BY SortNumber",mParameterType));
                foreach(cDBParamsProc.cData param in datas) cParameter.Instance.AddParameter(param);
                
            }

            if(mParameterType == eKindParam.RECIPE)
            {
                 cGlobalEvents.LoadRcpParameterData();
            }
            else if(mParameterType == eKindParam.SYSTEM)
            {
               cGlobalEvents.LoadSysParameterData();
            }
            else if(mParameterType == eKindParam.EQUIPMENT)
            {
               cGlobalEvents.LoadEqpParameterData();
            }
           
            cPopupMsgBox.Show("저장 되었습니다.");
        }

        private void LoadParameter()
        {
            dgParam.Rows.Clear();
            
             cDBParamsProc.cData[] datas;

           if(mIsRecipe)
            {
               //datas = cDBParamsProc.Instance.GetRows(string.Format("GroupKey <> '{0}' AND GroupKey <> '{1}' ORDER BY 'SortNumber'", "SYSTEM", "EQUIPMENT"));

               datas = cDBParamsProc.Instance.GetRows("IsRecipe = 'TRUE' ORDER BY 'SortNumber' DESC");
            }
            else
            {
               datas = cDBParamsProc.Instance.GetRows(string.Format("GroupKey = '{0}' ORDER BY 'SortNumber' DESC",mParameterType));
            }

            datas = datas.OrderBy(p => Convert.ToInt32( p.SortNumber)).ToArray();

            ShowPrograssBar(datas.Length);
            foreach(cDBParamsProc.cData d in datas)
            {
                Application.DoEvents();
                AddRow(d);
                prgBar.Value += 1;
            }
            HidePrograssBar();
        }

        private void AddRow(cDBParamsProc.cData pData)
        {
            DataGridViewRow row = new DataGridViewRow();

            eAccessLevel accessLevel = eAccessLevel.None;
            Enum.TryParse<eAccessLevel>(pData.AccessLevel, out accessLevel);

            eParamType paramType = eParamType.STRING;
            Enum.TryParse<eParamType>(pData.Type, out paramType);

            if(mIsRecipe)
            {
                Type t = typeof(cParams.cRcp);
                Type[] memArray = t.GetNestedTypes().Where(p => p.BaseType == typeof(Enum)).ToArray();
                string[] recipeGroupNames = memArray.Select(p => p.Name).ToArray();
                row.Cells.Add(new DataGridViewComboBoxCell() { DataSource = recipeGroupNames, Value = pData.GroupKey, DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing });
            }
            else
            {
                row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.GroupKey});
            }
            
            row.Cells.Add(new DataGridViewComboBoxCell() { DataSource = Enum.GetValues(typeof(eParamType)), ValueType = typeof(eParamType), Value = paramType, DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing });
            row.Cells.Add(new DataGridViewTextBoxCell()  { Value = pData.TypeDetail ?? "None" });
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.Key});
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.Name });
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.Discription });
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.Min });
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.Max });
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.DefaultValue });
            row.Cells.Add(new DataGridViewTextBoxCell () { Value = pData.Unit });

            
            row.Cells.Add(new DataGridViewComboBoxCell() { DataSource = Enum.GetValues(typeof(eAccessLevel)), ValueType = typeof(eAccessLevel), Value = accessLevel, DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing });
            
            //row.Cells.Add(new DataGridViewComboBoxCell() { DataSource = Enum.GetNames(typeof(eAccessLevel)), Value = accessLevel, DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing });
            row.Cells.Add(new DataGridViewCheckBoxCell() { Value = pData.Underline.ToString().ToUpper() == "TRUE" });
            row.Cells.Add(new DataGridViewCheckBoxCell() { Value = pData.UserDefine.ToString().ToUpper() == "TRUE" });
            row.Cells.Add(new DataGridViewCheckBoxCell() { Value = pData.Visible.ToString().ToUpper() == "TRUE" });
            row.Cells[0].Tag = pData.Valid;

            dgParam.Rows.Add(row);
        }

        private void ValidationRow(DataGridViewRow row)
        {
            bool valid = false;
            bool hasAlarm = false;

            void SetValid(bool pVaild, int pCellIdx, string pToolTip)
            {
                row.Cells[pCellIdx].Style.ForeColor = pVaild ? cStyle.InputText : cStyle.Error;
                row.Cells[pCellIdx].ToolTipText     = pVaild ? ""          : pToolTip;

                if (hasAlarm == false && pVaild == false)
                    hasAlarm = true;

            }

            if (mIsRecipe)
            {
                Type t = typeof(cParams.cRcp);
                Type[] memArray = t.GetNestedTypes().Where(p => p.BaseType == typeof(Enum)).ToArray();
                string[] names = memArray.Select(p => p.Name).ToArray();
                valid = names.Any(p => p == row.Cells[0].Value.ToString());
                SetValid(valid,0, "사용할 수 없는 그룹 형식 입니다.");
            }
            else
            {
                valid = row.Cells[0].Value.ToString() == eKindParam.EQUIPMENT.ToString() || row.Cells[0].Value.ToString() == eKindParam.SYSTEM.ToString();
                SetValid(valid,0, "사용할 수 없는 그룹 형식 입니다.");
            }

            string[] enumNames = Enum.GetNames(typeof(eParamType));
            valid = enumNames.Any(p => p == row.Cells[1].Value.ToString());
            SetValid(valid,1, "사용할 수 없는 파라메터 형식 입니다.");


            valid = !row.Cells[1].Value.Equals(eParamType.UNKNOWN);
            SetValid(valid,1, "데이터 타입 형식이 지정되지 않았습니다.");

            valid = !row.Cells[1].Value.Equals(eParamType.UNKNOWN);
            SetValid(valid,1, "기본 데이터 값이 지정되지 않았습니다.");
             if (row.Cells[0].Tag.ToString() == "1")
            {
                SetValid(false, 1, "소스 코드와 데이터 형식이 일치 하지 않습니다.");
            }
            else if (row.Cells[0].Tag.ToString() == "2")
            {
                SetValid(false, 3, "소스 코드에 정의 되어 있지 않습니다.");
            }
            else
            {
                SetValid(true, 1, "");
                SetValid(true, 3, "");
            }
            
            IsAlarm = hasAlarm;
        }
        
        private void dgParam_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            dgParam.Rows[e.RowIndex].Cells[3].ReadOnly = true;
            if(mIsRecipe != false) dgParam.Rows[e.RowIndex].Cells[0].ReadOnly = true;
            ValidationRow(dgParam.Rows[e.RowIndex]);
        }


        private void dgParam_SelectionChanged(object sender, EventArgs e)
        {
            
        }

        private void ShowPrograssBar(int pCount)
        {
            btnSortUp.Visible = false;
            btnSortDown.Visible = false;
            dgParam.Visible = false;
            prgBar.Visible = true;
            prgBar.Maximum = pCount;
            prgBar.Value = 0;
        }

        private void HidePrograssBar()
        {
            btnSortUp.Visible = true;
            btnSortDown.Visible = true;
            prgBar.Visible = false;
            dgParam.Visible = true;
        }

        private void dgParam_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dg = sender as DataGridView;

            if ((e.RowIndex < 0) || (e.ColumnIndex < 0)) return;

            var cell = dg[e.ColumnIndex, e.RowIndex];

            if (cell is DataGridViewComboBoxCell)
            {
                dg.CurrentCell = cell;

                dg.BeginEdit(true);
                DataGridViewComboBoxEditingControl comboboxEdit = (DataGridViewComboBoxEditingControl)dg.EditingControl;
                if (comboboxEdit != null)
                {
                    comboboxEdit.DroppedDown = true;
                }
            }
        }


    }
}
