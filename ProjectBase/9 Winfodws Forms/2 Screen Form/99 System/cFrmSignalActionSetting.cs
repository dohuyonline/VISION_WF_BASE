using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DBProc.SysConfig;
using Drv.Util;
using FlowChartPanel;
using IO;
using IO.UserDefine.Address;
using SignalController.Attributes;

namespace VisionBase
{
    /// <summary>
    /// I/O 영역 모니터링 폼
    /// </summary>
    public partial class cFrmSignalActionSetting : cFrmSignalBase
    {

        #region # MEMBERS #
        private TreeNode mSelectedNode = null;

        private bool mIsOnPage = true;

        private cActionItem mRunAction = null;
        #endregion # MEMBERS #

        #region # PROPERTIES #

        #endregion # PROPERTIES #

        #region # CONSTRUCTOR & DISTRUCTOR #

        public cFrmSignalActionSetting()
        {
            mDATA_PARSING_LEN = 16;
        }

        public cFrmSignalActionSetting(eIOBoard pBoardKey)
        {
            InitializeComponent();
            mDATA_PARSING_LEN = 16;
            mBoardKey = pBoardKey;
        }


        private void cFrmSignalAction_Load(object sender, EventArgs e)
        {
            LoadAction();
        }

        #endregion # CONSTRUCTOR & DISTRUCTOR #

        private void pnSave_Click(object sender, EventArgs e)
        {
            if(trList.SelectedNode == null) return;
            if(pnFlow.Function == null) return;
            cSaveFunctionData   fun                = new cSaveFunctionData(pnFlow.Function);
            cSaveFunctionData[] selectedActionData = trList.SelectedNode.Tag as cSaveFunctionData[];

            string name     = trList.SelectedNode.Name;
            string xmlData  = cXml.ObjectXmlString(fun);
             
            cDBActionProc.cData[] datas = cDBActionProc.Instance.GetRows($"Name = '{name}'");

            if(datas.Length > 0)
            {
                cDBActionProc.cData actionDB = datas[0];

                if (mIsOnPage)
                {
                    selectedActionData[0] = fun;
                    actionDB.XmlDataON = xmlData;
                }
                else
                {
                    selectedActionData[1] = fun;
                    actionDB.XmlDataOFF = xmlData;
                }

                bool result = cDBActionProc.Instance.UpdateRows(actionDB, $"Name = '{name}'");

                if(result)
                {
                    cPopupMsgBox.Show("Save Completed");
                }
            }
        }

        private void pnCopy_Click(object sender, EventArgs e)
        {
            if (trList.SelectedNode == null)
                return;

            if (trList.SelectedNode.Tag is cSaveFunctionData[] datas)
            {
                if (mIsOnPage)
                {
                    datas[1] = datas[0];
                    lbModeOn_Click(lbModeOff, new EventArgs());
                }
                else
                {
                    datas[0] = datas[1];
                    lbModeOn_Click(lbModeOn, new EventArgs());
                }
                trList.SelectedNode.Tag = datas;
            }

        }

        private void picDelay_MouseDown(object sender, MouseEventArgs e)
        {
            cFlowItem item = new FlowChartPanel.cWait(1000);
            picDelay.DoDragDrop(item, DragDropEffects.Copy);
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            if(sender.Equals(btnRun))
            {
                cFunction function = pnFlow.Function;
                if(function == null) return;
                //pnFlow.SetFunction(function);
                mRunAction = new cActionItem(function.Name, function, function);
                mRunAction.Reset();
                timer1.Start();
            }
            else
            {
                timer1.Stop();
            }
            pnFlow .IsRun   = sender.Equals(btnRun) == true;
            btnRun .Visible = sender.Equals(btnRun) == false;
            btnStop.Visible = sender.Equals(btnRun) == true;
            btnStop    .Enabled = sender.Equals(btnRun) == true;
            btnRun     .Enabled = sender.Equals(btnRun) == false;
            trList     .Enabled = sender.Equals(btnRun) == false;
            pnGroupPage.Enabled = sender.Equals(btnRun) == false;
            pnInput    .Enabled = sender.Equals(btnRun) == false;
            pnOutput   .Enabled = sender.Equals(btnRun) == false;
            pnSave     .Enabled = sender.Equals(btnRun) == false;
            pnCopy     .Enabled = sender.Equals(btnRun) == false;
            picDelay   .Enabled = sender.Equals(btnRun) == false;
            lbModeOn   .Enabled = sender.Equals(btnRun) == false;
            lbModeOff  .Enabled = sender.Equals(btnRun) == false;

        }

        private void lbModeOn_Click(object sender, EventArgs e)
        {
            if(trList.SelectedNode == null) return;
             mIsOnPage = sender.Equals(lbModeOn);

            lbModeOn .BorderStyle = mIsOnPage ? Border3DStyle.Adjust      : Border3DStyle.SunkenOuter;
            lbModeOff.BorderStyle = mIsOnPage ? Border3DStyle.SunkenOuter : Border3DStyle.Adjust;
            lbModeOn .ForeColor   = mIsOnPage ? Color.White               : Color.Silver;
            lbModeOff.ForeColor   = mIsOnPage ? Color.Silver              : Color.White;

            lbModeOn .Font = new Font(lbModeOn .Font.FontFamily, mIsOnPage ? 16 : 09, lbModeOn .Font.Style);
            lbModeOff.Font = new Font(lbModeOff.Font.FontFamily, mIsOnPage ? 09 : 16, lbModeOff.Font.Style);
                
            if (trList.SelectedNode.Tag is cSaveFunctionData[] data)
            {
                cFunction function = cFunction.ToFuction(mIsOnPage ? data[0] : data[1]);
                pnFlow.SetFunction(function);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (mRunAction != null)
            {
                cActionProc.eState state = mRunAction.Run(true);

                if(state == cActionProc.eState.COMPLETE)
                {
                    btnRun_Click(btnStop, new EventArgs());
                    pnFlow.DrawFlowChartBuffer();
                    pnFlow.Invalidate();
                }
                else
                {
                    pnFlow.SelectItem(pnFlow.Function.Items[mRunAction.StepNumber], pnFlow.Function.Items);
                    pnFlow.DrawFlowChartBuffer();
                    pnFlow.Invalidate();
                }
            }
            else
            {
                btnRun_Click(btnStop, new EventArgs());
            }
        }

        private void trList_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if(trList.SelectedNode == null) return;

            if(e.Node.Level == 0)
            {
                trList.SelectedNode = mSelectedNode;
            }
            else
            {
                if (trList.SelectedNode.Tag is cSaveFunctionData[] data)
                {
                    cFunction function = cFunction.ToFuction(mIsOnPage ? data[0] : data[1]);
                    pnFlow.SetFunction(function);
                }
                mSelectedNode = trList.SelectedNode;
            }
        }

        //private cFunction GetFuntionFromNode()
        //{
        //    if (trList.SelectedNode == null) return null;
        //    cSaveFunctionData[] selectedActionData = trList.SelectedNode.Tag as cSaveFunctionData[];
        //    cSaveFunctionData   selectedFunData    = mIsOnPage ? selectedActionData[0] : selectedActionData[1];
        //    cFunction           funtion            = cFunction.ToFuction(selectedFunData);
        //    return funtion;
        //}

        //private cFunction GetFuntionFromDesign()
        //{
        //    if(pnFlow.MainFunction == null) return null;
        //    cSaveFunctionData fun = new cSaveFunctionData(pnFlow.MainFunction);
        //    cFunction         funtion            = cFunction.ToFuction(fun);
        //    return funtion;
        //}
        private void SetGroupNameSync(cSaveFunctionData pData)
        {
            if (pData == null) return;
            foreach (var item in pData.Items)
            {
                switch (item.Type)
                {

                    case eItemType.SetOutput:
                        if (Enum.TryParse<eY>(item.DataString[1], out eY OutDefineEnum))
                            item.DataString[3] = cAddressAttribute.GetAttribute(OutDefineEnum).GroupName;

                        break;

                    case eItemType.GetInput:
                        if (Enum.TryParse<eX>(item.DataString[1], out eX inDefineEnum))
                            item.DataString[4] = cAddressAttribute.GetAttribute(inDefineEnum).GroupName;
                        break;
                }
            }
        }

        private void LoadAction()
        {
            trList.Nodes.Clear();
            cDBActionProc.cData[] datas = cDBActionProc.Instance.GetRows();


            foreach(eAction action in Enum.GetValues(typeof(eAction))) 
            {
                cDBActionProc.cData actiondata = datas.FirstOrDefault(p => p.Name == action.ToString());
                if(actiondata == null) continue;

                string part = cPartAttribute.GetAttribute(action).Part.ToString();

                if (trList.Nodes.ContainsKey(part) == false)
                {
                    TreeNode n = new TreeNode(part);
                    n.Name = part;
                    n.ForeColor = Color.White;
                    trList.Nodes.Add(n);
                   // trList.Nodes.Add(part, part);
                }

                {
                    TreeNode partNode = trList.Nodes[part];
                    TreeNode actionNode = partNode.Nodes.Add(actiondata.Name, actiondata.Name);

                    cSaveFunctionData[] functions =
                    {
                        cXml.XmlStringToObject<cSaveFunctionData>(actiondata.XmlDataON),
                        cXml.XmlStringToObject<cSaveFunctionData>(actiondata.XmlDataOFF),
                    };

                    SetGroupNameSync(functions[0]);
                    SetGroupNameSync(functions[1]);

                    if (functions[0] == null) functions[0] = new cSaveFunctionData(new cFunction(actiondata.Name, null));
                    if (functions[1] == null) functions[1] = new cSaveFunctionData(new cFunction(actiondata.Name, null));
                    actionNode.Tag = functions;
                }

            }

            //for (int i = 0; i < datas.Length; i++)
            //{
            //    string part = datas[i].Part;
            //    if(trList.Nodes.ContainsKey(part) == false)
            //    {
            //        trList.Nodes.Add(part,part);
            //    }
                
            //    {
            //        TreeNode partNode = trList.Nodes[part];
            //        TreeNode actionNode = partNode.Nodes.Add(datas[i].Name, datas[i].Name);

            //        cSaveFunctionData[] functions =
            //        {
            //            cXml.XmlStringToObject<cSaveFunctionData>(datas[i].XmlDataON),
            //            cXml.XmlStringToObject<cSaveFunctionData>(datas[i].XmlDataOFF),
            //        };

            //        if(functions[0] == null) functions[0] = new cSaveFunctionData(new cFunction(datas[i].Name, null));
            //        if(functions[1] == null) functions[1] = new cSaveFunctionData(new cFunction(datas[i].Name, null));
            //        actionNode.Tag = functions;
            //    }
            //}
            trList.ExpandAll();
        }

        private void FlowStateUpdate()
        {
            if(Visible             == false) return;
            if(trList.SelectedNode == null ) return;
            if(pnFlow.IsRun        == true ) return;
            if(pnFlow.Function == null ) return;

            foreach(cFlowItem item in pnFlow.Function.Items.ItemArray)
            {
                if (item is cOutSignalDataItem)
                {
                    var Out = item as cOutSignalDataItem;
                    bool state = cIO.Instance[Out.BoardKey].OutGroup[Out.Group][Out.Key].Get();

                    item.SetLamp(state ? cFlowItem.eLamp.Green : cFlowItem.eLamp.Gray);
                }
                else if (item is cInSignalDataItem)
                {
                    var In = item as cInSignalDataItem;
                    bool state = cIO.Instance[In.BoardKey].InGroup[In.Group][In.Key].Get();
                    item.SetLamp(state ? cFlowItem.eLamp.Green : cFlowItem.eLamp.Gray);
                }
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
           // FlowStateUpdate();
        }
    }
}