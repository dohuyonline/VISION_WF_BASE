using System;
using System.Drawing;
using System.Windows.Forms;
using DBProc.SysConfig;
using Drv.Control;
using Drv.Log;
using ProjectCommon.Parameters;

namespace VisionBase
{
    public partial class cFrmRecipeParameters : cFrmScreenBase , cFrmRecipe.IRecipeForm
    {
        public static bool MustUpdate = false;
        #region # FIELDS #
        private cParameter mRecipe = new cParameter();
        private string mLoadFilePath = null;
        #endregion

        #region # CONSTRUCTOR #
        public cFrmRecipeParameters()
        {
            InitializeComponent();
        } 
        #endregion

        #region # EVENT METHODS #

        public void SetParent(cFrmRecipe pParams)
        {
            mRecipe = pParams.Recipe;
            InitRecipeEdit();

            cGlobalEvents.LoadRcpParameterDataEvent +=CGlobalEvents_LoadRcpParameterDataEvent;
        }

        private void lbCurrentName_Click(object sender, EventArgs e)
        {

        }

        private void CGlobalEvents_LoadRcpParameterDataEvent()
        {
            mRecipe.InitRecipeParameter();
            InitRecipeEdit();
        }

        public  void LoadView(cParameter pRcp)
        {
            mRecipe = pRcp;
            int currentNumber = cParameter.Instance.Get(cParams.eEquipment.WORK_RECIPE);
            lbCurrentID.Text = currentNumber.ToString("00");
            lbCurrentName.Text = cGlobal.GetRecipeName(currentNumber);


            foreach (cCtrExpanderItem exPanel in pnExp.Items)
            {
                if(exPanel.Tag == null) continue;
                string gKey = exPanel.Tag.ToString();
                cParameterGroup group = mRecipe[gKey];

                if (group == null || group.VisibleCount() == 0) continue;

                foreach (cDataStruct p in group)
                {
                    try
                    {
                        if(p.StrValue == null) p.StrValue = p.Default.ToString();
                        cParamScreenMaker.SetValue(exPanel, gKey, p.Key, p.StrValue);
                    }
                    catch(Exception ex)
                    { 
                        cLog.Instance.Write(eLogKind.EXCEPTION, ex);
                    }

                }
                cParamScreenMaker.ResetButtonStyle(exPanel);
            }
        }


        public void SaveView()
        {
            //_ = cDBParamsProc.Instance.GetRecipeGroupList();


            foreach (cCtrExpanderItem item in pnExp.Items)
            {
                string gKey = item.Tag.ToString();
                cParameterGroup group = mRecipe[gKey];

                if (group == null) continue;

                foreach (cDataStruct p in group)
                {
                    object value = cParamScreenMaker.GetValue(item, gKey, p.Key);
                    if (value != null)
                    {
                        p.Update(value);
                    }
                }
            }


            foreach (cCtrExpanderItem item in pnExp.Items) cParamScreenMaker.ResetButtonStyle(item);
        }

        #endregion

        #region # METHODS #
        public void InitRecipeEdit()
        {
            string[] groupKeys = cDBParamsProc.Instance.GetRecipeGroupList();

            pnExp.Items.Clear();

            for (int i = 0; i < groupKeys.Length; i++)
            {
                cCtrExpanderItem expn = new cCtrExpanderItem
                {
                    Tag       = groupKeys[i],
                    TitleText = string.Format("  {0}", groupKeys[i]),
                    TextFont  = new System.Drawing.Font("맑은 고딕", 11.25F)
                };

                cParamScreenMaker.cParamDesign design = new cParamScreenMaker.cParamDesign
                {
                    Width      = pnExp.Width - 20,
                    StartPoint = new System.Drawing.Point(10, 40),
                     ForeColor = cStyle.Text
                   
                };

                int itemCnt =cParamScreenMaker.Create(mRecipe, expn, design, groupKeys[i]);

                if(itemCnt > 0)
                {
                    int bottom = 0;
                    foreach (Control ctr in expn.Controls) if (ctr.Bottom > bottom) bottom = ctr.Bottom;

                    expn.ExpanderSize = new Size(pnExp.Width, bottom + 10);

                    pnExp.Items.Add(expn);
                }

            }

            pnExp.Items.Reverse();
            if(pnExp.Items.Count > 0) pnExp.Items[0].Extend = true;
            
        }

        public void LoadRecipe(string pRecipePath)
        {
            string[] groupKeys = cDBParamsProc.Instance.GetRecipeGroupList();
            mRecipe.Load(pRecipePath, groupKeys);

            foreach (cCtrExpanderItem exPanel in pnExp.Items)
            {
                string gKey = exPanel.Tag.ToString();
                cParameterGroup group = mRecipe[gKey];

                if (group == null || group.VisibleCount() == 0) continue;

                foreach (cDataStruct p in group)
                {
                    cParamScreenMaker.SetValue(exPanel, gKey, p.Key, p.StrValue);

                }
                cParamScreenMaker.ResetButtonStyle(exPanel);
            }
            mLoadFilePath = pRecipePath;
        }

        public bool SaveRecipe(string pRecipePath)
        {
            string[] groupKeys = cDBParamsProc.Instance.GetRecipeGroupList();

            foreach (cCtrExpanderItem item in pnExp.Items)
            {
                string gKey = item.Tag.ToString();
                cParameterGroup group = mRecipe[gKey];

                if (group == null) continue;

                foreach (cDataStruct p in group)
                {
                    object value = cParamScreenMaker.GetValue(item, gKey, p.Key);
                    if (value != null)
                    {
                        p.Update(value);
                    }
                }
            }
            
            bool saveComplete = mRecipe.Save(pRecipePath, groupKeys);
            if (saveComplete)
            {
                foreach (cCtrExpanderItem item in pnExp.Items) cParamScreenMaker.ResetButtonStyle(item);
            }
            return saveComplete;
        }
        #endregion

        private void frmRecipeParameters_VisibleChanged(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Normal;
            Location = new Point(1414 - Size.Width,Location.Y);
            if (MustUpdate)
            {
                InitRecipeEdit();
                if(mLoadFilePath != null)
                {
                    LoadRecipe(mLoadFilePath);
                }
            }

            int currentNumber = cParameter.Instance.Get(cParams.eEquipment.WORK_RECIPE);
            lbCurrentID.Text = currentNumber.ToString("00");
            lbCurrentName.Text = cGlobal.GetRecipeName(currentNumber);
        }


    }
}
