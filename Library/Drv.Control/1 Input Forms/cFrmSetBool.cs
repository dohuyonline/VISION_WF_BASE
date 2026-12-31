using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DownloadControls.ToggleSwitch.cCtrSwitch;

namespace Drv.Control.Input
{
    public partial class cFrmSetBool : cFrmSettingFormBase<bool>
    {
        public cFrmSetBool()
        {
            InitializeComponent();
        }

        public cFrmSetBool(bool pValue) :this()
        {
            OriginalValue = pValue;
            Value = pValue;
            
        }

        public cFrmSetBool(bool pValue, string pDiscription) :this(pValue)
        {
            DiscriptionText = pDiscription;
        }

        public cFrmSetBool(bool pValue, string pDiscription, Image pImg) : this(pValue, pDiscription)
        {
            Setimage(pImg);
        }

        private void frmSetBool_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(DialogResult == DialogResult.OK) Value = ctrSwitch1.Checked;
            else Value = OriginalValue;
        }

        private void cFrmSetBool_Load(object sender, EventArgs e)
        {
            ctrSwitch1.Checked = Value;
        }
    }
}
