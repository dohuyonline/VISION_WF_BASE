using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using DBProc.SysConfig;
using Drv.Control;
using Drv.Control.Input;
using Drv.Log;
using Drv.Util;
using ProjectCommon.Parameters;
using VisionBase._Comunication_CTR;


namespace VisionBase
{
    public partial class cFrmRecipe : cFrmScreenMenuBase
    {
        public interface IRecipeForm
        {
            void SetParent(cFrmRecipe pParams);
            void LoadView(cParameter pRcp);
            void SaveView();
        }


        private cParameter mRecipe = new cParameter();
        private readonly cPosition mPosition = new cPosition();

        private string mSelectedRecipeName
        {
            get
            {
                if (lstPPLIST.SelectedItems == null || lstPPLIST.SelectedItems.Count < 1) return null;
                else return lstPPLIST.SelectedItems[0].SubItems[1].Text;
            }
        }
        private int mSelectedRecipeNumber
        {
            get
            {
                if (lstPPLIST.SelectedItems == null || lstPPLIST.SelectedItems.Count < 1) return 1;
                else return int.Parse(lstPPLIST.SelectedItems[0].SubItems[0].Text);
            }
        }

        private int mOldRecipeNumber = 1;

        private string mSelectedNodeName = null;

        //private int mSelectedRecipeNumber = 1;


        public cParameter Recipe
        {
            get
            {
                return mRecipe;
            }
        }
        public cPosition Position
        {
            get
            {
                return mPosition;
            }
        }


        public cFrmRecipe()
        {
            InitializeComponent();

            cControlUtill.SetBorderStyleClickEvent(btnNewRecipe);
            cControlUtill.SetBorderStyleClickEvent(btnRemoveRecipe);
            cControlUtill.SetBorderStyleClickEvent(btnSaveRecipe);
            cControlUtill.SetBorderStyleClickEvent(btnSelectRecipe);
            
            pnRcpList.BackColor = cStyle.Menu;
            lstPPLIST.BackColor = cStyle.Menu;

            btnNewRecipe.ForeColor = cStyle.Text;
            btnRemoveRecipe.ForeColor = cStyle.Text;
            btnSaveRecipe.ForeColor = cStyle.Text;
            btnSelectRecipe.ForeColor = cStyle.Text;
        }

        private void frmRecipe_Load(object sender, EventArgs e)
        {
            lstPPLIST.Items.Clear();
            for (int i = 1; i <= 99; i++)
            {
                ListViewItem item = new ListViewItem(i.ToString("00"));
                item.SubItems.Add("");
                lstPPLIST.Items.Add(item);
            }

            mRecipe.InitRecipeParameter();
            cFrmBase[] screens = GetAllScreen();

            foreach (cFrmBase frm in screens)
            {
                if (frm is IRecipeForm)
                {
                    (frm as IRecipeForm).SetParent(this);
                }
            }

            LoadRecipeFileList();
            LoadCurrentRcp();

            ScreenChangedEvent += CFrmRecipe_ScreenChangedEvent;

            //cSequenceProc.Instance.RecipeControlEvent += Instance_RecipeControlEvent;

        }

        //private void Instance_RecipeControlEvent(object pSender, cCTRComMessages.ToETS.RequestRecipeControl pMsgRcpCtr)
        //{
        //    //CREATE,DELETE,SELECT
        //    if (pMsgRcpCtr.Command == "CREATE")
        //    {
        //        CreateRecipeByControl(pMsgRcpCtr);
        //    }
        //    else if (pMsgRcpCtr.Command == "SELECT")
        //    {
        //        SelectRecipeByControl(pMsgRcpCtr);
        //    }
        //    else if (pMsgRcpCtr.Command == "DELETE")
        //    {
        //        DeleteRecipeByControl(pMsgRcpCtr);
        //    }
        //}

        //private void CreateRecipeByControl(cCTRComMessages.ToETS.RequestRecipeControl pMsgRcpCtr)
        //{
        //    string errorMsg = string.Empty;
        //    try
        //    {

        //        string rcpName = pMsgRcpCtr.RecipeName.Trim();
        //        if (int.TryParse(pMsgRcpCtr.RecipeNumber, out int rcpNum) == false)
        //        {
        //            errorMsg = "Invalid recipe number.";
        //            return;
        //        }

        //        if (cSequenceProc.Instance.RunState != eRunState.Stop)
        //        {
        //            errorMsg = "It cannot be changed during run.";
        //            return;
        //        }

        //        if (string.IsNullOrWhiteSpace(lstPPLIST.Items[rcpNum - 1].SubItems[1].Text) == false)
        //        {
        //            errorMsg = "Recipe already exists in the slot.";
        //            return;
        //        }


        //        if (string.IsNullOrEmpty(rcpName))
        //        {
        //            errorMsg = "The recipe name is null or empty.";
        //            return;
        //        }
        //        else
        //        {
        //            for (int i = 0; i < 99; i++)
        //            {
        //                if (lstPPLIST.Items[i].SubItems[1].Text.Trim() == rcpName)
        //                {
        //                    errorMsg = "The same recipe name is already exist.";
        //                    return;
        //                }
        //            }
        //        }

        //        string rcpFilePath = $@"{cFilePaths.Recipe}\RCP_{mSelectedRecipeNumber:00}.xml";

        //        cParameter parameter = new cParameter();
        //        parameter.InitRecipeParameter();
        //        parameter.Set(cParams.cRcp.eDefault.PPID, rcpName);
        //        if (SavedRcp(mSelectedRecipeNumber, parameter))
        //        {
        //            LoadRecipeFileList();
        //        }

        //        cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t RECIPE\t CreateRecipeByControl\t{0}. {1}", rcpNum, rcpName));
        //    }
        //    catch
        //    {
        //        cSequenceProc.Instance.CtrCom.SendMessage(new cCTRComMessages.ToControl.ResponseRecipeControl(){ ErrorMessage = errorMsg, Result = "NG" });
        //    }
        //    finally
        //    {
        //        cSequenceProc.Instance.CtrCom.SendMessage(new cCTRComMessages.ToControl.ResponseRecipeControl() { ErrorMessage = errorMsg, Result = string.IsNullOrEmpty(errorMsg)? "OK":"NG" });
        //    }
        //}

        //private void SelectRecipeByControl(cCTRComMessages.ToETS.RequestRecipeControl pMsgRcpCtr)
        //{
        //    string errorMsg = string.Empty;

        //    try
        //    {
        //        if (int.TryParse(pMsgRcpCtr.RecipeNumber, out int rcpNum) == false)
        //        {
        //            errorMsg = "Invalid recipe number.";
        //            return;
        //        }

        //        if (cSequenceProc.Instance.RunState != eRunState.Stop)
        //        {
        //            errorMsg = "It cannot be changed during run.";
        //            return;
        //        }

        //        if (string.IsNullOrWhiteSpace(lstPPLIST.Items[rcpNum - 1].SubItems[1].Text))
        //        {
        //            errorMsg = "The slot is empty.";
        //            return;
        //        }

        //        int currentNumber = cParameter.Instance.Get(cParams.eEquipment.WORK_RECIPE);

        //        if (rcpNum == currentNumber)
        //        {
        //           // errorMsg = "You can`t select the same recipe.";
        //            return;
        //        }

        //        cParameter.Instance.Set(cParams.eEquipment.WORK_RECIPE, mSelectedRecipeNumber);
        //        cParameter.Instance.Save(cFilePaths.ConfigFilePathEQ, "EQUIPMENT");

        //        LoadCurrentRcp();

        //        string oldtRcpName = cGlobal.GetRecipeName(currentNumber);
        //        string currentRcpName = cGlobal.GetRecipeName(mSelectedRecipeNumber);

        //        cSequenceProc.Instance.LoadSelectedRecipe();
        //        cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t RECIPE\t SelectRecipeByControl\t {0}. {1} ", rcpNum, currentRcpName));
        //    }

        //    catch
        //    {
        //        cSequenceProc.Instance.CtrCom.SendMessage(new cCTRComMessages.ToControl.ResponseRecipeControl() { ErrorMessage = errorMsg, Result = "NG" });
        //    }
        //    finally
        //    {
        //        cSequenceProc.Instance.CtrCom.SendMessage(new cCTRComMessages.ToControl.ResponseRecipeControl() { ErrorMessage = errorMsg, Result = string.IsNullOrEmpty(errorMsg) ? "OK" : "NG" });
        //    }
        //}

        //private void DeleteRecipeByControl(cCTRComMessages.ToETS.RequestRecipeControl pMsgRcpCtr)
        //{
        //    string errorMsg = string.Empty;

        //    try
        //    {

        //        if (int.TryParse(pMsgRcpCtr.RecipeNumber, out int rcpNum) == false)
        //        {
        //            errorMsg = "Invalid recipe number.";
        //            return;
        //        }

        //        if (cSequenceProc.Instance.RunState != eRunState.Stop)
        //        {
        //            errorMsg = "It cannot be changed during run.";
        //            return;
        //        }

        //        int currentNumber = cParameter.Instance.Get(cParams.eEquipment.WORK_RECIPE);

        //        if (currentNumber == rcpNum)
        //        {
        //            errorMsg = "Can't delete the current recipe.";
        //            return;
        //        }

        //        cParameter rcp = LoadRcp(mSelectedRecipeNumber);

        //        string oldRcpName = lstPPLIST.SelectedItems[0].SubItems[1].Text;
        //        if (rcp != null)
        //        {

        //            rcp.Set(cParams.cRcp.eDefault.PPID, string.Empty);

        //            if (SavedRcp(rcpNum, rcp))
        //            {
        //                lstPPLIST.SelectedItems[0].SubItems[1].Text = string.Empty;

        //            }

        //        }
        //        cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t RECIPE\t DeleteRecipeByControl\t {0}. {1}", rcpNum, oldRcpName));

        //    }
        //    catch
        //    {
        //        cSequenceProc.Instance.CtrCom.SendMessage(new cCTRComMessages.ToControl.ResponseRecipeControl() { ErrorMessage = errorMsg, Result = "NG" });
        //    }
        //    finally
        //    {
        //        cSequenceProc.Instance.CtrCom.SendMessage(new cCTRComMessages.ToControl.ResponseRecipeControl() { ErrorMessage = errorMsg, Result = string.IsNullOrEmpty(errorMsg) ? "OK" : "NG" });
        //    }
        //}


        private void CFrmRecipe_ScreenChangedEvent(object sender, EventArgs e)
        {
            cFrmBase topForm = GetTopScreen();

            bool isRcpForm = topForm is IRecipeForm;
            btnSaveRecipe.Visible = isRcpForm;
            btnSaveAsRecipe.Visible = isRcpForm;

            pnRcpList.Enabled = isRcpForm;
        }

        private void frmRecipe_Shown(object sender, EventArgs e)
        {

        }

        private string[] GetPPList()
        {
            string[] returnValue = new string[0];
            if (InvokeRequired) { Invoke(new MethodInvoker(delegate () { returnValue = GetPPList(); })); }
            else
            {
                List<string> list = new List<string>();
                foreach (ListViewItem item in lstPPLIST.Items)
                {
                    if (string.IsNullOrWhiteSpace(item.SubItems[1].Text) == false && item.SubItems[1].Text != "UNKNOWN")
                    {
                        list.Add(item.SubItems[1].Text);
                    }
                    else list.Add("");
                }
                returnValue = list.ToArray();
            }

            return returnValue;
        }



        private string[,] Instance_GetPpParameter(string pID)
        {
            for (int i = 1; i <= 99; i++)
            {
                string rcpName = cGlobal.GetRecipeName(i);

                if (rcpName != null && rcpName.Trim() == pID.Trim())
                {
                    cParameter param = LoadRcp(i);

                    string[] names = Enum.GetNames(typeof(cParams.cRcp.eRcpParameters));

                    string[,] data = new string[names.Length, 2];

                    for (int row = 0; row < names.Length; row++)
                    {
                        data[row, 0] = names[row];

                        if (Enum.TryParse(data[row, 0], out cParams.cRcp.eRcpParameters rcpParm))
                        {
                            data[row, 1] = param.Get(rcpParm).ToString();
                        }
                    }

                    return data;
                }
            }

            return null;

        }


        private int SetParameterValuses(cParameter pRcp, string[] pNames, string[] pValues)
        {
            for (int i = 0; i < pNames.Length; i++)
            {
                if (Enum.TryParse(pNames[i], out cParams.cRcp.eRcpParameters param))
                {
                    cParameterAttribute attr = cParameterAttribute.GetAttribute(param);

                    if (attr.Type == eParamType.BOOL)
                    {
                        if (bool.TryParse(pValues[i], out bool v1)) pRcp.Set(param, v1);
                        else return 2;
                    }

                    else if (attr.Type == eParamType.INT)
                    {
                        if (int.TryParse(pValues[i], out int v1)) pRcp.Set(param, v1);
                        else return 2;
                    }


                }
                else
                {
                    return 2;
                }
            }
            return 0;
        }



        private void btnNewRecipe_Click(object sender, EventArgs e)
        {
            if (cSequenceProc.Instance.RunState != eRunState.Stop)
            {
                cPopupMsgBox.Show("It cannot be changed during run.");
                return;
            }

            if (string.IsNullOrWhiteSpace(mSelectedRecipeName) == false)
            {
                cPopupMsgBox.Show("Recipe already exists in the slot.");
                return;
            }

            string name = null;
            using (cFrmSetString setString = new cFrmSetString("NEW_RCP"))
            {
                DialogResult result = setString.ShowDialog();
                if (result == DialogResult.OK)
                {
                    name = setString.Value;
                }
                else
                {
                    return;
                }
            }
            if (string.IsNullOrEmpty(name.Trim()))
            {
                cPopupMsgBox.Show("The recipe name is null or empty.");
                return;
            }
            else
            {
                for (int i = 0; i < 99; i++)
                {
                    if (lstPPLIST.Items[i].SubItems[1].Text.Trim() == name.Trim())
                    {
                        cPopupMsgBox.Show("The same recipe name is already exist.");
                        return;
                    }
                }
            }

            string rcpFilePath = $@"{cFilePaths.Recipe}\RCP_{mSelectedRecipeNumber:00}.xml";

            cParameter parameter = new cParameter();
            parameter.InitRecipeParameter();
            parameter.Set(cParams.cRcp.eDefault.PPID, name);
            if (SavedRcp(mSelectedRecipeNumber, parameter))
            {
                LoadRecipeFileList();

            }
            cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t RECIPE\t btnNewRecipe_Click\t {0}", name));

        }

        private void btnRemoveRecipe_Click(object sender, EventArgs e)
        {

            if (mSelectedRecipeName == null) return;
            if (cSequenceProc.Instance.RunState != eRunState.Stop)
            {
                cPopupMsgBox.Show("It cannot be changed during run.");
                return;
            }

            int currentNumber = cParameter.Instance.Get(cParams.eEquipment.WORK_RECIPE);

            int selectNumber = mSelectedRecipeNumber;

            if (currentNumber == selectNumber)
            {
                cPopupMsgBox.Show("Can't delete the current recipe.");
                return;
            }

            if (cPopupMsgBox.Show(string.Format("Are you sure you want to delete {0}?", mSelectedRecipeName), MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                cParameter rcp = LoadRcp(mSelectedRecipeNumber);

                if (rcp != null)
                {

                    rcp.Set(cParams.cRcp.eDefault.PPID, string.Empty);

                    if (SavedRcp(selectNumber, rcp))
                    {
                        lstPPLIST.SelectedItems[0].SubItems[1].Text = string.Empty;

                    }

                }
                cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t RECIPE\t btnRemoveRecipe_Click\t {0}", mSelectedRecipeName));
            }
        }

        private void btnSelectRecipe_Click(object sender, EventArgs e)
        {
            if (mSelectedRecipeName == null)
            {
                cPopupMsgBox.Show("None selected recipe.");
                return;
            }

            if (cSequenceProc.Instance.RunState != eRunState.Stop)
            {
                cPopupMsgBox.Show("It cannot be changed during run.");
                return;
            }

            if (string.IsNullOrWhiteSpace(mSelectedRecipeName))
            {
                cPopupMsgBox.Show("The slot is empty.");
                return;
            }

            int currentNumber = cParameter.Instance.Get(cParams.eEquipment.WORK_RECIPE);

            if (mSelectedRecipeNumber == currentNumber)
            {
                cPopupMsgBox.Show("You can`t select the same recipe.");
                return;
            }

            if (cPopupMsgBox.Show("Want to change the recipe?", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
            {
                cParameter.Instance.Set(cParams.eEquipment.WORK_RECIPE, mSelectedRecipeNumber);
                cParameter.Instance.Save(cFilePaths.ConfigFilePathEQ, "EQUIPMENT");

                LoadCurrentRcp();

                string oldtRcpName = cGlobal.GetRecipeName(currentNumber);
                string currentRcpName = cGlobal.GetRecipeName(mSelectedRecipeNumber);

                cSequenceProc.Instance.LoadSelectedRecipe();
               // cSequenceProc.Instance.LoadParameters();
                cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t RECIPE\t btnSelectRecipe_Click\t {0}", currentRcpName));
                //string[] groupKeys = cDBParamsProc.Instance.GetRecipeGroupList();

                //string rcpFilePath = $@"{cFilePaths.Recipe}\RCP_{mSelectedRecipeNumber:00}.xml";

                //if (File.Exists(rcpFilePath))
                //{
                //    mRecipe.Load(rcpFilePath, groupKeys);
                //    mPosition.SetRecipeOffset(mRecipe);

                //    foreach (cFrmBase frm in GetAllScreen())
                //    {
                //        if (frm is IRecipeForm) (frm as IRecipeForm).LoadView();
                //    }

                //    LoadRecipeFileList();
                //    cGlobalEvents.SetRecipeSelectedEvent();
                //}
                //else                
                //{
                //    cPopupMsgBox.Show("Empty Receip Slot Selcte");
                //    return;
                //}


            }
        }

        private void btnSaveRecipe_Click(object sender, EventArgs e)
        {

            int currentNumber = cParameter.Instance.Get(cParams.eEquipment.WORK_RECIPE);
            if (currentNumber == 0)
            {
                cPopupMsgBox.Show("None selected recipe.");
                return;
            }

            if (cSequenceProc.Instance.RunState != eRunState.Stop)
            {
                cPopupMsgBox.Show("It cannot be changed during run.");
                return;
            }

            //int current = cParameter.Instance.Get(cParams.eEquipment.WORK_RECIPE);
            //int select = mSelectedRecipeNumber;

            //if(current != select)
            //{
            //    cPopupMsgBox.Show("is not current recipe.");
            //    return;
            //}

            if (!(GetTopScreen() is IRecipeForm topScreen))
                return;

            cPopupEfectMessage.AddMessage("SAVE...");
            topScreen.SaveView();



            string[] groupKeys = cDBParamsProc.Instance.GetRecipeGroupList();

            string rcpFilePath = $@"{cFilePaths.Recipe}\RCP_{currentNumber:00}.xml";

            bool saveComplete = mRecipe.Save(rcpFilePath, groupKeys);

            if (saveComplete == false) return;

            cSequenceProc.Instance.LoadSelectedRecipe();

            cPopupEfectMessage.ClearMessage("SAVE...");
            cLog.Instance.Write(eLogKind.OPERATION, "CLICK\t RECIPE\t btnSaveRecipe_Click");
            cPopupMsgBox.Show("Save Complete");
        }

        private cParameter LoadRcp(int pNumber)
        {
            string[] groupKeys = cDBParamsProc.Instance.GetRecipeGroupList();
            string rcpFilePath = $@"{cFilePaths.Recipe}\RCP_{pNumber:00}.xml";
            cParameter rcp = new cParameter();
            rcp.InitRecipeParameter();

            if (File.Exists(rcpFilePath))
            {
                rcp.Load(rcpFilePath, groupKeys);

                return rcp;
            }
            return null;
        }
        private bool SavedRcp(int pNumber, cParameter pRcp)
        {
            string rcpFilePath = $@"{cFilePaths.Recipe}\RCP_{pNumber:00}.xml";
            string[] groupKeys = cDBParamsProc.Instance.GetRecipeGroupList();
            return pRcp.Save(rcpFilePath, groupKeys);
        }
        private void LoadCurrentRcp()
        {
            int currentNumber = cParameter.Instance.Get(cParams.eEquipment.WORK_RECIPE);

            cParameter rcp = LoadRcp(currentNumber);

            if (rcp != null)
            {
                mRecipe = rcp;
                mPosition.LoadPosition(cFilePaths.PositionFilePath);
                mPosition.SetRecipeOffset(mRecipe);

                foreach (cFrmBase frm in GetAllScreen())
                {
                    if (frm is IRecipeForm) (frm as IRecipeForm).LoadView(mRecipe);
                }

                cGlobalEvents.SetRecipeSelectedEvent();
                pnScreen.Enabled = true;

            }
            else
            {
                cPopupMsgBox.Show("Empty Receip Slot Selcte");
                pnScreen.Enabled = false;
                return;
            }

            lstPPLIST.Items[currentNumber - 1].Selected = true;
        }
        private void trRecipeList_NodeLabelEditEvent(object sender, NodeLabelEditEventArgs e)
        {
            //if(cPopupMsgBox.Show("레시피 이름을 변경 하시겠습니까?", MessageBoxButtons.YesNo) == DialogResult.Yes)
            //{

            //    string oldPath =   e.Node.Name;
            //    string path = oldPath.Substring(0,oldPath.LastIndexOf("\\") +1);
            //    string newPath = string.Format("{0}{1}.xml",path,e.Node.Text);

            //    try
            //    {
            //        File.Copy(oldPath,newPath);
            //        File.Delete(oldPath);
            //        LoadRecipeFileList();
            //    }
            //    catch
            //    {
            //        cPopupMsgBox.Show("변경할 수 없습니다.");
            //        e.CancelEdit = true;
            //    }
            //}
            //else
            //{
            //    e.CancelEdit = true;
            //}



        }

        private void LoadRecipeFileList()
        {
            try
            {

                int selectedIndex = mSelectedRecipeNumber - 1;


                var dir = new DirectoryInfo(cFilePaths.Recipe);
                var Recipefiles = dir.GetFiles("*.xml");

                for (int i = 1; i <= 99; i++)
                {
                    string str = cGlobal.GetRecipeName(i);

                    if (str == "UNKNOWN") str = "";
                    lstPPLIST.Items[i - 1].SubItems[1].Text = str;
                }

                lstPPLIST.Items[selectedIndex].Selected = true;
            }
            catch (Exception)
            {

            }
        }

        private void trRecipeList_AfterSelect(object sender, TreeViewEventArgs e)
        {
            try
            {

                //    string[] groupKeys = cDBParamsProc.Instance.GetRecipeGroupList();

                //    string rcpFilePath = $@"{cFilePaths.Recipe}\RCP_{mSelectedRecipeNumber:00}.xml";

                //    if (File.Exists(rcpFilePath))
                //    {
                //        mRecipe.Load(rcpFilePath, groupKeys);
                //        mPosition.SetRecipeOffset(mRecipe);

                //        foreach (cFrmBase frm in GetAllScreen())
                //        {
                //            if (frm is IRecipeForm) (frm as IRecipeForm).LoadView();
                //        }
                //        pnScreen.Enabled = true;
                //    }
                //    else
                //    {
                //        pnScreen.Enabled = false;
                //    }
            }
            catch
            {
            }
        }

        private void frmRecipe_VisibleChanged(object sender, EventArgs e)
        {
            if (Visible)
            {
                Refresh();
                CFrmRecipe_ScreenChangedEvent(this, EventArgs.Empty);
                cFrmBase[] screens = GetAllScreen();

                foreach (cFrmBase frm in screens)
                {
                    if (frm is IRecipeForm)
                    {
                        (frm as IRecipeForm).SetParent(this);
                    }
                }
            }
        }

        private void lstPPLIST_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (mSelectedRecipeName == null) return;

            label2.Text = mSelectedRecipeNumber.ToString();
            label3.Text = mSelectedRecipeName;
        }
    }
}
