using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DBProc.SysConfig;
using SignalController;

namespace VisionBase
{
    public partial class cFrmSysConfigSignalList : cFrmScreenBase
    {
        private int mSelectedBoardID = -1;
        private readonly bool mIsInput;
        private readonly bool mIsBit;

        private bool IsInput  { get => mIsInput; }
        private bool IsOutput { get => !mIsInput; }

        private bool IsBit { get => mIsBit; }
        private bool IsWordBit { get => !mIsBit; }

        public cFrmSysConfigSignalList(bool pIsInput,bool pIsBit)
        {
            InitializeComponent();
            mIsInput = pIsInput;
            mIsBit = pIsBit;
            if (IsOutput)
            {
                DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                col.Width = 100;
                col.HeaderText = "AutoOff (ms)";
                dgSignal.Columns.Add(col);
            }
            if (IsInput)
            {
                DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                col.Width = 100;
                col.HeaderText = "DryRunTime (ms)";
                dgSignal.Columns.Add(col);
            }
            cGridViewStyle.SetGridViewStyle(dgSignal);
        }

        private void frmSysConfigSignalIn_VisibleChanged(object sender, EventArgs e)
        {
            if(Visible)
            {
                Enabled = true;
                cmbBoard.Items.Clear();

                cDBSBoardProc.cData[] datas          = cDBSBoardProc.Instance.GetRows("ID >= 0");
                cmbBoard.Items.AddRange(datas);

                cDBSBoardProc.cData oldSelectedItem = datas.FirstOrDefault(p => p.ID == mSelectedBoardID.ToString());

                if(oldSelectedItem != null) cmbBoard.SelectedItem = oldSelectedItem;
                else if(cmbBoard.Items.Count > 0) cmbBoard.SelectedIndex = 0;
                else Enabled = false;
            }
        }

        private void cmbBoard_SelectedIndexChanged(object sender, EventArgs e)
        {
            mSelectedBoardID = cmbBoard.SelectedIndex;
            btnReload_Click(btnReload,new EventArgs());
        }

        private void UpdataDataGridView(cDBSignalBase.cData[] list)
        {
            dgSignal.Visible = false;
            prgBar.Visible = true;

            string[] groupStrList = Enum.GetNames(typeof(eParts));
           
            prgBar.Maximum = list.Length;
            dgSignal.Rows.Clear();
            for(int i=0; i< list.Length; i++)
            {
                Application.DoEvents();

                prgBar.Value = i;
                if(list[i] == null)
                {
                    list[i] = new cDBSignalBase.cData()
                    {
                        Part        = eParts.SYSTEM.ToString(),
                        BitAddress  = i.ToString(),
                        AddressName = string.Format("{0}{1}",mIsInput? "X":"Y", i.ToString("000")),
                        Key         = string.Format("KEY_{0}",i.ToString("000")),
                        Name        = string.Format("{0}_{1}",mIsInput? "IN":"OUT", i.ToString("000")),
                        Visible     = "TRUE",
                        Enable      = "TRUE",
                        Revers      = "FALSE",
                        Timeout     = "5000",
                        AutoOff     = "0",
                        DryRunTime  = "500", 
                    };
                }
                    

                DataGridViewRow row = new DataGridViewRow();
                row.Cells.Add(new DataGridViewComboBoxCell() {DataSource = groupStrList, DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing, Value = list[i].Part });
                row.Cells.Add(new DataGridViewTextBoxCell () { Value = list[i].BitAddress });
                row.Cells.Add(new DataGridViewTextBoxCell () { Value = list[i].AddressName });
                row.Cells.Add(new DataGridViewTextBoxCell () { Value = list[i].Key });
                row.Cells.Add(new DataGridViewTextBoxCell () { Value = list[i].Name });
                row.Cells.Add(new DataGridViewCheckBoxCell() { Value = list[i].Visible.ToUpper() == "TRUE" });
                row.Cells.Add(new DataGridViewCheckBoxCell() { Value = list[i].Enable.ToUpper() == "TRUE" });
                row.Cells.Add(new DataGridViewCheckBoxCell() { Value = list[i].Revers.ToUpper() == "TRUE" });
                row.Cells.Add(new DataGridViewTextBoxCell () { Value = list[i].Timeout });

                if (IsOutput) row.Cells.Add(new DataGridViewTextBoxCell() { Value = list[i].AutoOff });
                if (IsInput)
                {
                    int.TryParse(list[i].DryRunTime, out int dryRunTime);
                    if (dryRunTime == 0) dryRunTime = 500;
                    row.Cells.Add(new DataGridViewTextBoxCell() { Value = dryRunTime.ToString() });
                }
                dgSignal.Rows.Add(row);
            }
             
            while(dgSignal.RowCount > list.Length) dgSignal.Rows.RemoveAt(list.Length -1);
            dgSignal.Visible = true;
            prgBar.Visible = false;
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

                    foreach(DataGridViewColumn col in dgSignal.Columns) sb.Append(string.Format("{0},", col.HeaderText));

                    
                    foreach(DataGridViewRow row in dgSignal.Rows) 
                    {
                        sb.Append("\r\n");
                        foreach(DataGridViewCell cell in row.Cells) sb.Append(string.Format("{0},",  cell.Value));
                    }

                    if (File.Exists(dlg.FileName)) System.IO.File.Delete(dlg.FileName);

                    File.AppendAllText(dlg.FileName, sb.ToString());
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
                    string filePath =  string.Format("{0}temp",dlg.FileName);
                    File.Copy(dlg.FileName,filePath);

                    string[] allText = File.ReadAllLines(filePath);

                    if (File.Exists(filePath)) System.IO.File.Delete(filePath);

                    List<cDBSignalBase.cData> list          = new List<cDBSignalBase.cData>();
                    for(int i=1; i< allText.Length; i++)
                    {
                        string[] txtData = allText[i].Split(',');

                        if(txtData.Length >= 9 )
                        {
                            cDBSignalBase.cData data = new cDBSignalBase.cData()
                            {
                                Part        = txtData[0],
                                BitAddress  = txtData[1],
                                AddressName = txtData[2],
                                Key         = txtData[3],
                                Name        = txtData[4],
                                Visible     = txtData[5],
                                Enable      = txtData[6],
                                Revers      = txtData[7],
                                Timeout     = txtData[8]
                            };

                            list.Add(data);
                        }
                    }

                    UpdataDataGridView(list.ToArray());
                }
            }
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            if (!(cmbBoard.SelectedItem is cDBSBoardProc.cData selelctedBoard)) return;
                
            cDBSBoardProc.cData[] datas          = cDBSBoardProc.Instance.GetRows(string.Format("Key = '{0}'",selelctedBoard));
            if(datas.Length > 0)
            {

                cDBSignalBase sigDbProc = mIsInput? cDBSInputProc.Instance: cDBSOutputProc.Instance as cDBSignalBase;

                string where = string.Format("BoardID = '{0}'", selelctedBoard.ID);
                if (IsInput)
                {
                    where += IsBit ? $"AND Type = '{eXYType.XBIT}'" : $"AND Type = '{eXYType.XWORD_BIT}'";
                }
                else
                {
                    where += IsBit ? $"AND Type = '{eXYType.YBIT}'" : $"AND Type = '{eXYType.YWORD_BIT}'";
                }

                cDBSignalBase.cData[] listTemp      = sigDbProc.GetRows(where) ;

                int ToInt(string str)
                {
                    if(int.TryParse(str, out int addr)) return addr;
                    else return -1;
                }
                listTemp = listTemp.OrderBy(p => ToInt(p.WordAddress)).ThenBy(p => Convert.ToInt32(p.BitAddress)).ToArray();

                UpdataDataGridView(listTemp);
           }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            dgSignal.EndEdit();
            prgBar.Visible = true;
            TopLevelControl.Enabled = false;
            prgBar.Maximum = dgSignal.Rows.Count;
            cDBSignalBase sigDbProc = mIsInput? cDBSInputProc.Instance: cDBSOutputProc.Instance as cDBSignalBase;
            cDBSBoardProc.cData board = cmbBoard.SelectedItem as cDBSBoardProc.cData;
            cDBSignalBase.cData[] sigList      = sigDbProc.GetRows(string.Format("BoardID = '{0}'", board.ID)) ;

            foreach(DataGridViewRow row in dgSignal.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells) cell.Style.ForeColor = cStyle.InputText;
                prgBar.Value = row.Index;
                cDBSignalBase.cData data = new cDBSignalBase.cData()
                {
                    BoardID     = board.ID,
                    Part        = row.Cells[0].Value.ToString(),
                    BitAddress  = row.Cells[1].Value.ToString(),
                    AddressName = row.Cells[2].Value.ToString(),
                    Key         = row.Cells[3].Value.ToString(),
                    Name        = row.Cells[4].Value.ToString(),
                    Visible     = row.Cells[5].Value.ToString(),
                    Enable      = row.Cells[6].Value.ToString(),
                    Revers      = row.Cells[7].Value.ToString(),
                    Timeout     = row.Cells[8].Value.ToString(),
                   
                };

                if(IsOutput) data.AutoOff = row.Cells[9].Value.ToString();
                if(IsInput) data.DryRunTime = row.Cells[9].Value.ToString();

                string where = string.Format("BitAddress = {0} AND BoardID = {1}",data.BitAddress,data.BoardID);
                
                cDBSignalBase.cData oldData = sigList.FirstOrDefault(p => p.BoardID == data.BoardID && p.BitAddress == data.BitAddress);
                if(oldData != null)
                {
                    if(oldData.Compare(data) == false) sigDbProc.UpdateRows(data,where);
                }
                else sigDbProc.InsertRow(data);
                Application.DoEvents();
            }

            btnReload_Click(btnReload,new EventArgs());

            if(mIsInput) cGlobalEvents.LoadInputData();
            else cGlobalEvents.LoadOutputData();

            cPopupMsgBox.Show("저장 되었습니다.");

            prgBar.Visible = false;
            TopLevelControl.Enabled = true;

        }

        private void dgSignal_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
            if(e.ColumnIndex == 0)
            {
                DataGridViewComboBoxCell cmbCell = dgSignal[e.ColumnIndex,e.RowIndex] as DataGridViewComboBoxCell;

                for(int i=0; i< cmbCell.Items.Count; i++)
                {
                    if(cmbCell.Items[i].ToString() ==  cmbCell.Value.ToString())
                    {
                        cmbCell.Value = cmbCell.Items[i];
                        break;
                    }
                    
                }
            }
        }
    }
}
