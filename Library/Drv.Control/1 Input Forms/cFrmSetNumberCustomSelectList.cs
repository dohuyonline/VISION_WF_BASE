using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Drv.Control.CustomType;
using static DownloadControls.ToggleSwitch.cCtrSwitch;

namespace Drv.Control.Input
{
    public partial class cFrmSetNumberCustomSelectList : cFrmSetNumber
    {
        public cFrmSetNumberCustomSelectList()
        {
            InitializeComponent();
        }

        public cFrmSetNumberCustomSelectList(sNumber pValue) : base(pValue)
        {
        }

        public cFrmSetNumberCustomSelectList(sNumber pValue, string pDisciption) : base(pValue, pDisciption)
        {
        }

        public cFrmSetNumberCustomSelectList(sNumber pValue, string pDisciption, Image pImg) : base(pValue, pDisciption, pImg)
        {
        }

        public void SetSelectValue(int Index, sNumber Value)
        {
            SetSelectValue(Index, Value.ToString(), Value);
        }

        public void SetSelectValue(int Index, string pText, sNumber Value)
        {
            if (pnUserArea.Controls[string.Format("btnSelect{0}", Index)] is Button btn)
            {
                btn.Enabled = (Value <= Max);
                btn.Text = pText;
                btn.Tag = Value;
            }
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                if (btn.Tag is sNumber num)
                {
                    txtNum.Text = num.ToString();
                }
            }
        }
    }
}
