using System.Windows.Forms;

namespace VisionBase
{
    public partial class cCtrFDCItem : Drv.Control.cThemedUserControl
    {
        public string INDEX { get => lblItemIndex.Text; set { lblItemIndex.Text = value; } }
        public string SVID { get => lblFDCNumber.Text; set { lblFDCNumber.Text = value; } }
        public string SVNAME { get => lblItemName.Text; set { lblItemName.Text = value; } }
        public string InputValue { get => lblInputValue.Text; set { lblInputValue.Text = value; } }
        public string MiddleValue { get => lblMiddleVelue.Text; set { lblMiddleVelue.Text = value; } }
        public string OutputValue { get => lblOutputVelue.Text; set { lblOutputVelue.Text = value; } }

        public void SetValue(string value)
        {
            //if(Visible == false) return;
            lblInputValue.Text = value;
            lblMiddleVelue.Visible= false;
            lblOutputVelue.Visible = false;
           // if (tableLayoutPanel1.GetColumnSpan(lblInputValue) != 3) tableLayoutPanel1.SetColumnSpan(lblInputValue, 3);


        }
        public void SetValue(string value1, string value2, string value3)
        {
            lblInputValue.Text = value1;
            lblMiddleVelue.Text = value2;
            lblOutputVelue.Text = value3;
        }

        public string GetValue()
        {
            return lblOutputVelue.Text;
        }
        public cCtrFDCItem(bool pIsText)
        {
            InitializeComponent();
            Drv.Control.cControlTheme.SetRole(lblInputValue, Drv.Control.eControlThemeRole.Input);
            Drv.Control.cControlTheme.SetRole(lblMiddleVelue, Drv.Control.eControlThemeRole.Input);
            Drv.Control.cControlTheme.SetRole(lblOutputVelue, Drv.Control.eControlThemeRole.Input);

            lblMiddleVelue.Visible = pIsText == false;
            lblOutputVelue.Visible = pIsText == false;


            if (pIsText && tableLayoutPanel1.GetColumnSpan(lblInputValue) != 3) tableLayoutPanel1.SetColumnSpan(lblInputValue, 3);
        }

        private void lblMiddleVelue_VisibleChanged(object sender, System.EventArgs e)
        {

        }

        private void lblOutputVelue_VisibleChanged(object sender, System.EventArgs e)
        {

        }

        private void lblInputValue_VisibleChanged(object sender, System.EventArgs e)
        {

        }
    }
}
