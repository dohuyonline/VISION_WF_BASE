using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using DBProc.SysConfig;
using Drv.Control;
using Drv.Log;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace VisionBase
{
    public partial class cFrmSysConfigSignalVirtualOutAciton : cFrmScreenBase
    {
        private readonly int mSelectedBoardID = -1;
        private string mSelectedVirtualKey = null;
        private readonly cDBSOutputVirtualProc mDBVirtualProc;

        public cFrmSysConfigSignalVirtualOutAciton()
        {
            InitializeComponent();
            mDBVirtualProc = cDBSOutputVirtualProc.Instance;
            InitParameter();

             Rectangle Rect = new Rectangle(tabPage1.Left, tabPage1.Top, tabPage1.Width, tabPage1.Height - 1);
            tabControl1.Region = new Region(Rect); 
            
            cCtrEffectLabel firstBtn = null;
            for(int i=0; i< tabControl1.TabCount; i++)
            {
                int sizeWidth = Rect.Width / tabControl1.TabCount;

                cCtrEffectLabel tabButton = new cCtrEffectLabel
                {
                    Text               = tabControl1.TabPages[i].Text,
                    Tag                = i,


                    Font               = new Font("맑은 고딕", 9F, FontStyle.Bold, GraphicsUnit.Point, 129),
                    Location           = new Point(tabControl1.Left + Rect.Left + sizeWidth * i, tabControl1.Top + Rect.Bottom),
                    Size               = new Size(sizeWidth, 30),
                    TextAlign          = ContentAlignment.MiddleCenter,

                    BorderStyle        = Border3DStyle.Adjust,
                    GradientMode       = LinearGradientMode.Vertical,
                    EndGradientColor   = Color.LightGray,
                    StartGradientColor = Color.FromArgb(168, 160, 162)
                };

                tabButton.Click += new EventHandler(TapPageChangeButtonClickEvent);

                tabControl1.Parent.Controls.Add(tabButton);
                if(firstBtn == null) firstBtn = tabButton;
            }
            TapPageChangeButtonClickEvent(firstBtn,new EventArgs());

           

        }

         private void TapPageChangeButtonClickEvent(object sender, EventArgs e)
        {
            SetButtonStyle(sender);
            Control ctr = sender as Control;
            int selectedIdx = Convert.ToInt32(ctr.Tag);

            tabControl1.SelectedIndex = selectedIdx;
        }

        private void cmbBoard_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgSignalList.Rows.Clear();

            if (!(cmbBoard.SelectedItem is cDBSBoardProc.cData selelctedBoard))
                return;


            cDBSignalBase sigDbProc =  cDBSInputProc.Instance;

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

                cDBSBoardProc.cData[] datas          = cDBSBoardProc.Instance.GetRows(string.Format("ID > 0 OR ID = {0}", -2).ToString());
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

                row.Cells.Add(new DataGridViewComboBoxCell() { DataSource = new string[] { "ON", "OFF" }, Value = "ON", DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing } );
                row.Cells.Add(new DataGridViewTextBoxCell() { Value = dgSignalList.SelectedRows[0].Cells[1].Value.ToString() });

                if(tabControl1.SelectedIndex == 0) dgOn.Rows.Add(row);
                else dgOff.Rows.Add(row);
                
            }
            else
            {
                if(tabControl1.SelectedIndex == 0)
                {
                    if (dgOn.SelectedRows.Count == 0) return;
                    dgOn.Rows.Remove(dgOn.SelectedRows[0]);
                }
                else
                {
                    if (dgOff.SelectedRows.Count == 0) return;
                    dgOff.Rows.Remove(dgOff.SelectedRows[0]);
                }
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

        private void dgLogical_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
        }

        private void trVirtual_BeforeSelect(object sender, TreeViewCancelEventArgs e)
        {
            try
            {
                //if(trVirtual.SelectedNode == null)
                //{
                //    mSelectedVirtualKey = null;
                //    InitList();
                //    dgOn.Rows.Clear();
                //    dgOff.Rows.Clear();
                    
                //    pnInfo.Enabled = false;
                //    return;
                //}
                 pnInfo.Enabled = true;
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

        private void SetButtonStyle(object pLabelButton)
        {
            if (!(pLabelButton is cCtrEffectLabel btn))
                return;

            foreach (cCtrEffectLabel lb in btn.Parent.Controls.OfType<cCtrEffectLabel>())
            {
                cControlTheme.SetRole(lb, eControlThemeRole.Button);
                cControlTheme.SetSelected(lb, lb.Equals(btn));
                if (lb.Equals(btn))
                {
                    lb.BorderStyle      = Border3DStyle.Adjust;
                }
                else
                {
                    lb.BorderStyle      = Border3DStyle.SunkenInner;
                }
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
            dgOff.Rows.Clear();

            if(mSelectedVirtualKey == null) return;
             TreeNode oldSelectedNode = trVirtual.Nodes[mSelectedVirtualKey];
            if (oldSelectedNode     == null) return;
            if (oldSelectedNode.Tag == null) return;
            cDBSVirtualBase.cData data = oldSelectedNode.Tag as cDBSVirtualBase.cData;
            SetParameter(data);
            SetLink(data);
            trVirtual.SelectedNode = oldSelectedNode;

        }

        private void ResetParameter()
        {
            if(dgParameter.Rows.Count == 0) return;
            dgParameter[1, 0].Value = "0";
            dgParameter[1, 1].Value = "0";
        }

        private void InitParameter()
        {
            dgParameter.Visible = false;
            dgParameter.Rows.Clear();
            dgParameter.Rows.Add("On Delay","");
            dgParameter.Rows.Add("Off Delay","");
            dgParameter.Visible = true;
        }

        private void SetParameter(cDBSVirtualBase.cData pData)
        {
            dgParameter[1, 0].Value = pData.OnDelay;
            dgParameter[1, 1].Value = pData.OffDelay;
        }

        private void SetdgAction(DataGridView pDg, string ptxt)
        {
             pDg.Rows.Clear();

            if (ptxt == null) return;
            if (ptxt.Length == 0) return;

            string linkText = ptxt.Replace('\r', ' ').Trim(' ');

            string[] allLine = linkText.Split('\n');

            cDBSignalBase mDBSignalProc = cDBSInputProc.Instance;

            foreach (string line in allLine)
            {
                string linetxt = line.Trim(' ');

                string[] dataTxt = linetxt.Split(',');
                string key = (dataTxt.Length == 1) ? dataTxt[0] : dataTxt[1];
                if (mDBSignalProc.GetRowCount("Key = '{0}'", key) > 0)
                {
                    DataGridViewRow row = new DataGridViewRow();

                    if (dataTxt.Length == 2)
                    {
                        row.Cells.Add(new DataGridViewComboBoxCell() { DataSource = new string[] { "ON", "OFF" }, Value = dataTxt[0], DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing });
                        row.Cells.Add(new DataGridViewTextBoxCell() { Value = dataTxt[1] });
                    }
                    else continue;

                    pDg.Rows.Add(row);
                }
            }
        }

        private void SetLink(cDBSVirtualBase.cData pData)
        {
           SetdgAction(dgOn, pData.OnCheckInput);
           SetdgAction(dgOff, pData.OffCheckInput);
        }

        private cDBSVirtualBase.cData GetSettingData(string pID)
        {
            cDBSVirtualBase.cData[] dbDatas = mDBVirtualProc.GetRows(string.Format("ID = {0}",pID));
            if(dbDatas.Length == 0) return null;
            cDBSVirtualBase.cData saveData = dbDatas[0];

            saveData.OnDelay  = dgParameter[1, 0].Value.ToString();
            saveData.OffDelay = dgParameter[1, 1].Value.ToString();

            StringBuilder sb = new StringBuilder();

            foreach (DataGridViewRow row in dgOn.Rows)
            {
                if (row.Cells[0].ReadOnly == false)
                {
                    sb.Append(row.Cells[0].Value.ToString());
                    sb.Append(",");
                }
                sb.AppendLine(row.Cells[1].Value.ToString());
            }

            saveData.OnCheckInput = sb.ToString();

            sb.Clear();
            foreach (DataGridViewRow row in dgOff.Rows)
            {
                if (row.Cells[0].ReadOnly == false)
                {
                    sb.Append(row.Cells[0].Value.ToString());
                    sb.Append(",");
                }
                sb.AppendLine(row.Cells[1].Value.ToString());
            }

            saveData.OffCheckInput = sb.ToString();

            return saveData;
        }


        private void btnVirtualDataSave_Click(object sender, EventArgs e)
        {
            dgOn.EndEdit();
            dgOff.EndEdit();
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
                node.Tag = saveData;
            }
            InitList();
            cPopupMsgBox.Show("저장 되었습니다.");
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(tabControl1.SelectedIndex == 0) ctrShadowLabel5.Text = "IF OUTPUT IS [ON] INPUT TO CHECK";
            else ctrShadowLabel5.Text = "IF OUTPUT IS [OFF] INPUT TO CHECK";
            
        }


    }
}
