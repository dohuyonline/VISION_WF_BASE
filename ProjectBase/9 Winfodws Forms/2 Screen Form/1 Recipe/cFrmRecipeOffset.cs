using System;
using System.Drawing;
using System.Windows.Forms;
using DBProc.SysConfig;
using Drv.Control;
using Motion.UserDefine;

namespace VisionBase
{
    public partial class cFrmRecipeOffset : cFrmScreenBase , cFrmRecipe.IRecipeForm
    {
        public static bool MustUpdate = false;

        private cParameter mRecipe = new cParameter();
        private cPosition mPosition = new cPosition();

        #region # FIELDS #
      
        private string mLoadFilePath = null;
        #endregion

        #region # CONSTRUCTOR #
        public cFrmRecipeOffset()
        {
            InitializeComponent();
        } 
        #endregion

        #region # EVENT METHODS #
        private void frmSysConfigMotorAxes_Load(object sender, EventArgs e)
        {
             
        }


        #endregion

        public void SetParent(cFrmRecipe pParams)
        {
            mRecipe = pParams.Recipe;
            mPosition.LoadPosition(cFilePaths.PositionFilePath);
            mPosition = pParams.Position;
            InitRecipeEdit();
        }
        public  void LoadView(cParameter pRcp)
        {
            mRecipe = pRcp;
            mPosition.SetRecipeOffset(mRecipe);

            try
            {
                foreach (ePosition pt in Enum.GetValues(typeof(ePosition)))
                {
                    if (pnOffset.Controls.ContainsKey(pt.ToString()) == false) continue;

                    cCtrOffset offset = pnOffset.Controls[pt.ToString()] as cCtrOffset;

                    if (mPosition.ContainsKey(pt))
                    {
                        offset.Value = mPosition.GetOffset(pt);
                    }
                    else
                    {
                        offset.Value = 0;
                    }
                }
            }
            catch{ }
        }
        public void SaveView()
        {
            //_ = cDBParamsProc.Instance.GetRecipeGroupList();

            foreach (ePosition pt in Enum.GetValues(typeof(ePosition)))
            {
                if (pnOffset.Controls.ContainsKey(pt.ToString()) == false) continue;

                cCtrOffset offset = pnOffset.Controls[pt.ToString()] as cCtrOffset;

                mRecipe.SetValue<double>("OFFSET", pt.ToString(), offset.Value);
            }
        }

        #region # METHODS #
        public void InitRecipeEdit()
        {
            cDBPositionProc.cData[] ptDatas = cDBPositionProc.Instance.GetRows("UseOffset = 'TRUE'");

            int ptY = 0;
            for (int i = 0; i < ptDatas.Length; i++)
            {
                if (Enum.TryParse(ptDatas[i].Key, out ePosition pt) == false)
                    continue;

                cCtrOffset offset = new cCtrOffset
                {
                    Name         = pt.ToString(),
                    Title        = ptDatas[i].Name,
                    Min          = cParameter.Instance["OFFSET"][pt.ToString()].Min,
                    Max          = cParameter.Instance["OFFSET"][pt.ToString()].Max,
                    DefaultValue = cPosition.Instance.GetOriginal(pt),
                    Value        = cPosition.Instance.GetOffset(pt),
                    Location     = new Point(0, ptY)
                };

                offset.Visible = true;
                ptY             = ptY + offset.Height + 5;

                pnOffset.Controls.Add(offset);

            }
        }

        public void LoadRecipe(string pRecipePath)
        {
            string[] groupKeys = cDBParamsProc.Instance.GetRecipeGroupList();
          
            mRecipe  .Load(pRecipePath, groupKeys);
            mPosition.SetRecipeOffset(mRecipe);

            foreach (ePosition pt in Enum.GetValues(typeof(ePosition)))
            {
                if(pnOffset.Controls.ContainsKey(pt.ToString()) == false) continue;

                cCtrOffset offset = pnOffset.Controls[pt.ToString()] as cCtrOffset;

                offset.Value = mPosition.GetOffset(pt);
            }
            mLoadFilePath = pRecipePath;
            pnOffset.Enabled = true;
        }

        public bool SaveRecipe(string pRecipePath)
        {
            if(mRecipe == null) return false;

            string[] groupKeys = cDBParamsProc.Instance.GetRecipeGroupList();

            foreach (ePosition pt in Enum.GetValues(typeof(ePosition)))
            {
                if(pnOffset.Controls.ContainsKey(pt.ToString()) == false) continue;

                cCtrOffset offset = pnOffset.Controls[pt.ToString()] as cCtrOffset;

                mRecipe.SetValue<double>("OFFSET", pt.ToString(), offset.Value);
            }

            
            bool saveComplete = mRecipe.Save(pRecipePath, groupKeys);
            if (saveComplete)
            {
               
            }
            return saveComplete;

        }
        #endregion

        private void frmRecipeParameters_VisibleChanged(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Normal;
            Location = new Point(1414 - Size.Width, Location.Y);
            if (MustUpdate)
            {
                InitRecipeEdit();
                if(mLoadFilePath != null)
                {
                    LoadRecipe(mLoadFilePath);
                }
            }

            if(mRecipe == null) pnOffset.Enabled = false;
        }
       
    }
}
