using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ControlTreeView;

namespace TextToFlow
{
    public partial class cCtrCodeToFlow: Drv.Control.cThemedUserControl
    {
        private static bool     mTextChanged = false;

        public cCtrCodeToFlow()
        {
            InitializeComponent();
        }

        public void SetCodeText(string pTxt)
        {
            txtCode.Text = pTxt;
            UpdateTreeView();
        }

        public string GetCodeText()
        {
            return txtCode.Text;
        }

        private void txtCode_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                UpdateTreeView();
            }
        }

        private void UpdateTreeView()
        {
            cCodeToFlow.Make(ctrTree,txtCode.Text);
        }

        private void txtCode_TextChanged(object sender, EventArgs e)
        {
           mTextChanged = true;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if(mTextChanged)
            {
                UpdateTreeView();
                mTextChanged = false;
            }
        }

    }
}
