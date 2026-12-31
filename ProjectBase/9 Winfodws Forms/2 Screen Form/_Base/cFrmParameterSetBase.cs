
using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.Windows.Forms;
using Drv.Control;
using ProjectCommon.Parameters;

namespace VisionBase
{
    public partial class cFrmParameterSetBase : cFrmScreenBase
    {
        public event EventHandler<Control> ValueChangedEvent;

        public  string GroupKey;
        public  string FilePath;

        public cFrmParameterSetBase(string pFilePath, string pGroupKey)
        {
            InitializeComponent();
            FilePath = pFilePath;
            GroupKey = pGroupKey;
            LoadParameters();

            if(GroupKey == "SYSTEM")
            {
                cGlobalEvents.LoadSysParameterDataEvent += LoadParameterDataEvent1;
            }
            else if(GroupKey == "EQUIPMENT")
            {
                cGlobalEvents.LoadEqpParameterDataEvent += LoadParameterDataEvent1;
            }
            
        }

        private void LoadParameterDataEvent1()
        {
            cParameter.Instance.InitRecipeParameter();

                 if(GroupKey == "SYSTEM"   )  cParameter.Instance.Load(cFilePaths.ConfigFilePathSystem, "SYSTEM"   );
            else if(GroupKey == "EQUIPMENT")  cParameter.Instance.Load(cFilePaths.ConfigFilePathEQ    , "EQUIPMENT");

            if (GroupKey == "SYSTEM" || GroupKey == "EQUIPMENT")
            {
                pnParams.AutoScroll= true;
            }
             pnParams.Controls.Clear();
            LoadParameters();
        }



        //public cFrmParameterSetBase(string[] pGroupKey)
        //{
        //    InitializeComponent();
        //    GroupKeys = pGroupKey;
        //    LoadParameters();
        //}

        //public cFrmParameterSetBase()
        //{
        //    InitializeComponent();
        //}

        //public void SetGroupKey(string[] pGroupKey)
        //{
        //    GroupKeys = pGroupKey;
        //    //cParamScreenMaker.cParamDesign design = new cParamScreenMaker.cParamDesign
        //    //{
        //    //    Width = Width
        //    //};
        //    LoadParameters();
        //}

        public void SetFilePaths(string pFilePath)
        {
            FilePath = pFilePath;
        }

        private void btnSave_Click(object sender, System.EventArgs e)
        {
            try
            {
                cParameterGroup group = cParameter.Instance[GroupKey];

                if (group == null) return;

                foreach (cDataStruct p in group)
                {
                    object value = cParamScreenMaker.GetValue(pnParams, GroupKey, p.Key);
                    if (value != null)
                    {
                        p.Update(value);
                    }
                }
                
                cParamScreenMaker.ResetButtonStyle(pnParams);

                if (cParameter.Instance.Save(FilePath, GroupKey) == true)
                {
                    btnReload_Click(btnReload, new EventArgs());

                    cPopupMsgBox.Show("저장 되었습니다.");
                }
            }
            catch (Exception)
            {
                
            }
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            LoadParameters();
        }

        private void TBtn_ChangeValue(object pSender, object pValue)
        {
            CheckDataValid();
        }

        private void frmParameterSetBase_VisibleChanged(object sender, EventArgs e)
        {
            //if(this.Visible)
            //{
            //    cParamScreenMaker.Create(pnParams,new cParamScreenMaker.sParamDesign(),GroupKeys);
            //}
        }

        private void LoadParameters()
        {
            cParamScreenMaker.Create(cParameter.Instance, pnParams, new cParamScreenMaker.cParamDesign(), GroupKey);
            CheckDataValid();

            foreach(Control ctr in pnParams.Controls)
            {
                if (!(ctr is cCtrUserSetParameter setCtr))
                    continue;

                setCtr.TBtn.ChangeValue += TBtn_ChangeValue;
            }
        }
        private void CheckDataValid()
        {
            ValueChangedEvent?.Invoke(this, pnParams);
            IsAlarm = cParamScreenMaker.GetDataValid(pnParams) == false;
        }
    }
}
