using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Drv.Control.CustomType;
using static DownloadControls.ToggleSwitch.cCtrSwitch;

namespace Drv.Control.Input
{
    public partial class cFrmSetStringPath : cFrmSetString
    {
        public cFrmSetStringPath()
        {
            InitializeComponent();
        }

        public cFrmSetStringPath(string pValue) : base(pValue)
        {
        }

        public cFrmSetStringPath(string pValue, string pDisciption) : base(pValue, pDisciption)
        {
        }

        public cFrmSetStringPath(string pValue, string pDisciption, Image pImg) : base(pValue, pDisciption, pImg)
        {
        }


        private void btnFolder_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dlg = new FolderBrowserDialog())
            {
                if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    lbTextValue.Text = dlg.SelectedPath;
                }
            }
        }

        private void lbTextValue_TextChanged(object sender, EventArgs e)
        {
            if (Directory.Exists(lbTextValue.Text))
            {
                cControlTheme.SetRole(lbTextValue, eControlThemeRole.Input);
                lbTextValue.ForeColor = cControlTheme.Current.InputText;
            }
            else
            {
                cControlTheme.SetRole(lbTextValue, eControlThemeRole.Error);
                lbTextValue.ForeColor = cControlTheme.Current.Error;
            }
        }
    }
}
