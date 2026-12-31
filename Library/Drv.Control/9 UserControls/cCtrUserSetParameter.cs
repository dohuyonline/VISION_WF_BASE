using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;


namespace Drv.Control
{
    public partial class cCtrUserSetParameter : Drv.Control.cThemedUserControl
    {
        private bool mDataVaild = true;

        public override Font Font
        {
            get
            {
                return base.Font;
            }
            set
            {
                Title.Font = value;
                TBtn.Font = value;
                base.Font = value;
            }
        }

        public Color LabelBackColor
        {
            get
            {
                return Title.BackColor;
            }
            set
            {
                Title.BackColor = value;
            }
        }

        public Color DesignForeColor { get; set; }

        public Color LabelForeColor
        {
            get
            {
                return Title.ForeColor;
            }
            set
            {
                Title.ForeColor = value;
            }
        }

        public string LabelText
        {
            get
            {
                return Title.Text;
            }
            set
            {
                Title.Text = value;
            }
        }

        public Color BtnForColor
        {
            get
            {
                return TBtn.ForeColor;
            }
            set
            {
                TBtn.ForeColor = value;
            }
        }

         [Browsable(false)]
        public long ParameterType { get; set; }

        public bool DataVaild
        {
            get
            {
                return mDataVaild;
            }
            set
            {
                mDataVaild = value;

                cControlTheme.SetRole(Title, mDataVaild ? eControlThemeRole.Surface : eControlThemeRole.Error);
                LabelForeColor = mDataVaild ? (cControlTheme.Enabled ? cControlTheme.Current.Text : DesignForeColor)
                    : (cControlTheme.Enabled ? cControlTheme.Current.Error : Color.Red);
            }
        }
        public cCtrUserSetParameter() 
        { 
            InitializeComponent();
            cControlTheme.SetRole(TBtn, eControlThemeRole.Button);
        }

        public void SetToolTip(string pMessage)
        {
            toolTip1.RemoveAll();
            if(pMessage != null)  toolTip1.SetToolTip(Title,pMessage);
        }

        public void SetUnderLine(bool pVisible)
        {
            if (!pVisible) Height = MaximumSize.Height - 5;
            else Height = MaximumSize.Height;

        }

        private void UserSetParameter_Load(object pSender, EventArgs p)
        {
            //if (cLanguage.SelectedLanguage == cLanguage.eSelectedLanguage.Chinese)
            //{
            //    Title.Font = new Font(new FontFamily("Kaiti"), this.Title.Font.Size, FontStyle.Bold);
            //    using (var g = this.CreateGraphics())
            //    {
            //        var size = g.MeasureString(Title.Text, Title.Font);
            //        if (size.Width > Title.Width) Title.Font = new Font(Title.Font.FontFamily, 14.25f*(Title.Width/size.Width) - 1);
            //    }
            //}
            //else Title.Font = new Font("HY헤드라인M", 14.25f);
        }
    }
}
