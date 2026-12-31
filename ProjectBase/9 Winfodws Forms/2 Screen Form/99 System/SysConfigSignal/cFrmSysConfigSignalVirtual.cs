using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using DBProc.SysConfig;
using Drv.Log;
using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace VisionBase
{
    public partial class cFrmSysConfigSignalVirtual : cFrmScreenBase
    {
        private readonly bool mIsInput = false;
        private readonly int mSelectedBoardID = -1;
        private string mSelectedVirtualKey = null;
        private readonly cDBSVirtualBase mDBVirtualProc;

        public cFrmSysConfigSignalVirtual(bool pIsInput)
        {
            InitializeComponent();

            mIsInput = pIsInput;
            mDBVirtualProc = mIsInput? cDBSInputVirtualProc.Instance : cDBSOutputVirtualProc.Instance as cDBSVirtualBase;
            InitParameter();
        }

        private void cmbBoard_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgSignalList.Rows.Clear();

            if (!(cmbBoard.SelectedItem is cDBSBoardProc.cData selelctedBoard))
                return;

            cDBSignalBase sigDbProc = mIsInput ? cDBSInputProc.Instance : cDBSOutputProc.Instance as cDBSignalBase;

            cDBSignalBase.cData[] datas = sigDbProc.GetRows(string.Format("BoardID = '{0}'", selelctedBoard.ID)) ;

            dgSignalList.Visible = false;
            foreach(cDBSignalBase.cData s in datas)
            {
                Application.DoEvents();
                dgSignalList.Rows.Add(s.BitAddress,s.Key);
            }
            dgSignalList.Visible = true;
            
        }

        private void frmSysConfigSignalInVirtual_VisibleChanged(object sender, EventArgs e)
        {
            if(Visible)
            {
                Enabled = true;
                cmbBoard.Items.Clear();

                cDBSBoardProc.cData[] datas          = cDBSBoardProc.Instance.GetRows(string.Format("ID > 0 OR ID = {0}", (mIsInput? -1:-2).ToString()));
                cmbBoard.Items.AddRange(datas);


                cDBSBoardProc.cData oldSelectedItem = datas.FirstOrDefault(p => p.ID == mSelectedBoardID.ToString());

                if(oldSelectedItem != null) cmbBoard.SelectedItem = oldSelectedItem;
                else if(cmbBoard.Items.Count > 0) cmbBoard.SelectedIndex = 0;
                else Enabled = false;

                ResetParameter();
                InitList();
            }
        }

        private void btnLink_Click(object sender, EventArgs e)
        {
            if (sender.Equals(btnLink))
            {
                if (dgSignalList.SelectedRows.Count == 0) return;

                DataGridViewRow row = new DataGridViewRow();
                if(mIsInput)    row.Cells.Add(new DataGridViewComboBoxCell() { DataSource = new string[] { "AND", "OR" }, Value = "AND", DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing } );
                else            row.Cells.Add(new DataGridViewComboBoxCell() { DataSource = new string[] { "EQUAL", "REVERS" }, Value = "REVERS", DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing});      

                                row.Cells.Add(new DataGridViewTextBoxCell() { Value = dgSignalList.SelectedRows[0].Cells[1].Value.ToString() });

                dgLogical.Rows.Add(row);
            }
            else
            {
                if(dgLogical.SelectedRows.Count == 0) return;
                dgLogical.Rows.Remove(dgLogical.SelectedRows[0]);
            }
        }

        private void dgSignalList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnLink_Click(btnLink,new EventArgs());
        }
        
        private void dgLogical_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            btnLink_Click(btnUnLink,new EventArgs());
        }

        private void dgLogical_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if(dgLogical.Rows.Count > 0)
            {
                dgLogical[0,0].ReadOnly = true;
                dgLogical[0,0].Value = "";
            }
        }

        private void dgLogical_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if(dgLogical.Rows.Count > 0)
            {
                dgLogical[0,0].ReadOnly = true;
                dgLogical[0,0].Value = "";
            }
        }

        private void dgLogical_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
        }

        private void dgParameter_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
            if(e.ColumnIndex == 1)
            {
                if (!(dgParameter[e.ColumnIndex, e.RowIndex] is DataGridViewComboBoxCell cmbCell))
                    return;
                for (int i=0; i< cmbCell.Items.Count; i++)
                {
                    if(cmbCell.Items[i].ToString() ==  cmbCell.Value.ToString())
                    {
                        cmbCell.Value = cmbCell.Items[i];
                        break;
                    }
                    
                }
            }
        }

        private void btnVirtualDataSave_Click(object sender, EventArgs e)
        {
            dgLogical.EndEdit();
            dgParameter.EndEdit();
            dgSignalList.EndEdit();
            
            if(trVirtual.SelectedNode != null)
            {
                pnInfo.Enabled = false;
                trVirtual_BeforeSelect(trVirtual,new TreeViewCancelEventArgs(trVirtual.SelectedNode,false, TreeViewAction.ByMouse));
                pnInfo.Enabled = true;
                
            }

            trVirtual_BeforeSelect(trVirtual,null);
            foreach(TreeNode node in trVirtual.Nodes)
            {
                if (node     == null) return;
                if (node.Tag == null) return;

                if (!(node.Tag is cDBSVirtualBase.cData saveData))
                    return;

                if (mDBVirtualProc.GetRowCount("ID = '{0}'",saveData.ID) > 0)
                {
                    mDBVirtualProc.UpdateRows(saveData,string.Format("ID = '{0}'",saveData.ID));
                }
                else
                {
                    for(int i=0; i < int.MaxValue; i++)
                    {
                        if(mDBVirtualProc.GetRowCount("ID = '{0}'",i) == 0) 
                        {
                            saveData.ID = i.ToString();
                            break;
                        }
                    }

                    mDBVirtualProc.InsertRow(saveData);
                }

                node.Name = saveData.Key;
                node.Text = saveData.Name;
                node.Tag = saveData;

            }
            InitList();
            cPopupMsgBox.Show("저장 되었습니다.");
        }

        private void btnVirtualAddRemove_Click(object sender, EventArgs e)
        {
            if(sender.Equals(btnVirtualAdd))
            {
                string key = "V0";

                for(int i=0; i< int.MaxValue; i++)
                {
                    if(trVirtual.Nodes.ContainsKey(key)) key = string.Format("V{0}",i);
                    else break;
                }
                string id = "0";

                 for(int i=0; i < int.MaxValue; i++)
                    {
                        if(mDBVirtualProc.GetRowCount("ID = '{0}'",i) == 0) 
                        {
                            id = i.ToString();
                            break;
                        }
                    }

                cDBSVirtualBase.cData data = new cDBSVirtualBase.cData()
                {
                    ID = id,
                    Part      = eParts.SYSTEM.ToString(),
                    Name      = key,
                    Key       = key,
                    Enable    = "TRUE",
                    Visible   = "TRUE",
                    Revers    = "FALSE",
                    Timeout   = "5000"
                };

                if (mDBVirtualProc.InsertRow(data))
                {
                    TreeNode node = new TreeNode(data.Name)
                    {
                        Name = data.Key,
                        Tag = data
                    };
                    trVirtual.Nodes.Add(node);
                }


            }
            else if(sender.Equals(btnVirtualRemove))
            {
                TreeNode node = trVirtual.SelectedNode;
                if (!(node.Tag is cDBSVirtualBase.cData data))
                    return;

                if (node == null) return;
                if (cPopupMsgBox.Show(string.Format("{0}을 삭제 하시겠습니까?", node.Text), MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                if (mDBVirtualProc.DeleteRows(string.Format("ID = '{0}'", data.ID)))
                {
                    trVirtual.Nodes.Remove(node);
                }
            }
        }

        private void trVirtual_BeforeSelect(object sender, TreeViewCancelEventArgs e)
        {
            try
            {
                if(mSelectedVirtualKey == null) return;
                TreeNode node = trVirtual.Nodes[mSelectedVirtualKey];
                if (node     == null) return;
                if (node.Tag == null) return;

                if (node.Tag is cDBSVirtualBase.cData data)
                {
                    cDBSVirtualBase.cData saveData = GetSettingData(data.ID);

                    if (saveData == null)
                        return;
                    if (data.Compare(saveData) == true)
                        return;
                    if (cPopupMsgBox.Show("변경 사항을 저장 하시겠습니까?", MessageBoxButtons.YesNo) == DialogResult.No)
                        return;

                    node.Name = saveData.Key;
                    node.Text = saveData.Name;
                    node.Tag = saveData;
                }
            }
            catch(Exception ex)
            {
                cLog.Instance.Write(eLogKind.EXCEPTION,ex);
            }
        }

        private void trVirtual_AfterSelect(object sender, TreeViewEventArgs e)
        {
            try
            {
                TreeNode node = trVirtual.SelectedNode;
                if (node     == null) return;
                if (node.Tag == null) return;

                mSelectedVirtualKey = node.Name;

                if (node.Tag is cDBSVirtualBase.cData data)
                {
                    pnInfo.Enabled = true;
                    SetParameter(data);
                    SetLink(data);
                }
            }
            catch(Exception ex)
            {
                cLog.Instance.Write(eLogKind.EXCEPTION,ex);
            }
        }

        private void InitList()
        {
            trVirtual.Nodes.Clear();
            cDBSVirtualBase.cData[] virtualData = mDBVirtualProc.GetRows();
            foreach (cDBSVirtualBase.cData s in virtualData)
            {
                TreeNode node = new TreeNode(s.Name)
                {
                    Name = s.Key,
                    Tag = s
                };
                trVirtual.Nodes.Add(node);
            }

            ResetParameter();
            dgLogical.Rows.Clear();

            if(mSelectedVirtualKey == null) return;
             TreeNode oldSelectedNode = trVirtual.Nodes[mSelectedVirtualKey];
            if (oldSelectedNode     == null) return;
            if (oldSelectedNode.Tag == null) return;
            trVirtual.SelectedNode = oldSelectedNode;

        }

        private void ResetParameter()
        {
            if(dgParameter.Rows.Count == 0) return;
            dgParameter[1, 0].Value = "";
            dgParameter[1, 1].Value = "";
            dgParameter[1, 2].Value = "";
            dgParameter[1, 3].Value = false;
            dgParameter[1, 4].Value = false;
            dgParameter[1, 5].Value = false;
            dgParameter[1, 6].Value = "";
        }

        private void InitParameter()
        {
            DataGridViewRow rowGroup   = new DataGridViewRow();
            DataGridViewRow rowEnable  = new DataGridViewRow();
            DataGridViewRow rowVisible = new DataGridViewRow();
            DataGridViewRow rowRevers  = new DataGridViewRow();

            rowGroup  .Cells.Add(new DataGridViewTextBoxCell() { Value = "Group"});
            rowGroup  .Cells.Add(new DataGridViewComboBoxCell());
            

            rowEnable .Cells.Add(new DataGridViewTextBoxCell() { Value = "Enable"});
            rowEnable .Cells.Add(new DataGridViewCheckBoxCell());

            rowVisible.Cells.Add(new DataGridViewTextBoxCell() { Value = "Visible"});
            rowVisible.Cells.Add(new DataGridViewCheckBoxCell());

            rowRevers .Cells.Add(new DataGridViewTextBoxCell() { Value = "Revers"});
            rowRevers .Cells.Add(new DataGridViewCheckBoxCell());

            dgParameter.Visible = false;
            dgParameter.Rows.Clear();
            dgParameter.Rows.Add(rowGroup);
            dgParameter.Rows.Add("Key","");
            dgParameter.Rows.Add("Text","");
            dgParameter.Rows.Add(rowVisible);
            dgParameter.Rows.Add(rowEnable);
            dgParameter.Rows.Add(rowRevers);
            dgParameter.Rows.Add("Timeout","");
            dgParameter.Visible = true;

            string[] partList = Enum.GetNames(typeof(eParts));
            DataGridViewComboBoxCell cmbCell = dgParameter[1, 0] as DataGridViewComboBoxCell;
            cmbCell.Items.Clear();
            cmbCell.Items.AddRange(partList);
            cmbCell.Value = partList[0];

            cmbCell.AutoComplete = false; 
        }

        private void SetParameter(cDBSVirtualBase.cData pData)
        {
            dgParameter[1, 0].Value = pData.Part;
            dgParameter[1, 1].Value = pData.Key;
            dgParameter[1, 2].Value = pData.Name;
            dgParameter[1, 3].Value = pData.Visible.ToString().ToUpper() == "TRUE";
            dgParameter[1, 4].Value = pData.Enable.ToString().ToUpper()  == "TRUE";
            dgParameter[1, 5].Value = pData.Revers.ToString().ToUpper()  == "TRUE";
            dgParameter[1, 6].Value = pData.Timeout;
        }

        private void SetLink(cDBSVirtualBase.cData pData)
        {
            dgLogical.Rows.Clear();

            if(pData.LinkText == null) return;
            if(pData.LinkText.Length == 0) return;

            string linkText = pData.LinkText.Replace('\r',' ').Trim(' ');

           string[] allLine = linkText.Split('\n');
            
           cDBSignalBase mDBSignalProc = mIsInput? cDBSInputProc.Instance : cDBSOutputProc.Instance as cDBSignalBase;

            foreach(string line in allLine)
            {
               string linetxt = line.Trim(' ');

               string[] dataTxt = linetxt.Split(',');
                string key = (dataTxt.Length == 1)? dataTxt[0]:dataTxt[1];
               if(mDBSignalProc.GetRowCount("Key = '{0}'",key) > 0)
               {
                   DataGridViewRow row = new DataGridViewRow();

                   if(dataTxt.Length == 1)
                   {
                       row.Cells.Add(new DataGridViewComboBoxCell() { DataSource = new string[] { "AND", "OR" }, Value = "", DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing });
                       row.Cells.Add(new DataGridViewTextBoxCell() { Value = dataTxt[0] });
                   }
                   else if(dataTxt.Length == 2)
                   {
                       if (mIsInput) row.Cells.Add(new DataGridViewComboBoxCell() { DataSource = new string[] { "AND", "OR",  }, Value = dataTxt[0],  DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing  });
                       else row.Cells.Add(new DataGridViewComboBoxCell() { DataSource = new string[] { "EQUAL", "REVERS" }, Value = dataTxt[0] ,  DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing  });

                       row.Cells.Add(new DataGridViewTextBoxCell() { Value = dataTxt[1] });
                   }
                   else continue;

                   dgLogical.Rows.Add(row);
               }
            }
        }

        private cDBSVirtualBase.cData GetSettingData(string pID)
        {

            if(dgParameter[1, 1].Value == null) return null;

            cDBSVirtualBase.cData saveData = new cDBSVirtualBase.cData();

            if(dgParameter[1, 3].Value == null) return null;
            saveData.Part       = dgParameter[1, 0].Value.ToString();
            saveData.Key        = dgParameter[1, 1].Value.ToString();
            saveData.Name       = dgParameter[1, 2].Value.ToString();
            saveData.Visible    = dgParameter[1, 3].Value.ToString().ToUpper();
            saveData.Enable     = dgParameter[1, 4].Value.ToString().ToUpper();
            saveData.Revers     = dgParameter[1, 5].Value.ToString().ToUpper();
            saveData.Timeout    = dgParameter[1, 6].Value.ToString();

            if(saveData.ID == null) saveData.ID = pID;

            StringBuilder sb = new StringBuilder();

            foreach (DataGridViewRow row in dgLogical.Rows)
            {
                if (row.Cells[0].ReadOnly == false)
                {
                    sb.Append(row.Cells[0].Value.ToString());
                    sb.Append(",");
                }
                sb.AppendLine(row.Cells[1].Value.ToString());
            }
            saveData.LinkText = sb.ToString();

            return saveData;
        }


    }
}
