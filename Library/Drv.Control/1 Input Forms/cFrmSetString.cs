using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Drv.Control.Input
{
    public partial class cFrmSetString : cFrmSettingFormBase<string>
    {
        private readonly string[] mShiftNum = { ")", "!", "@", "#", "$", "%", "^", "&&", "*", "(" };
        private bool mShiftFlag;

        public bool IsPassWord { get; private set; }
        
        public cFrmSetString()
        {
            InitializeComponent();
            cControlTheme.SetRole(lbTextValue, eControlThemeRole.Input);
        }

        public cFrmSetString(string pValue) :this()
        {
            OriginalValue = pValue;
            Value = pValue;
            lbTextValue.Text = pValue;
            //this.StartPosition = FormStartPosition.Manual;
            //this.Location = new Point(0,0);
        }

        public cFrmSetString(string pValue, string pDiscription) :this(pValue)
        {
            DiscriptionText = pDiscription;
        }

        public cFrmSetString(string pValue, string pDiscription, Image pImg) : this(pValue, pDiscription)
        {
            Setimage(pImg);
        }

        private void frmSetBool_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (DialogResult == DialogResult.OK)
                Value = lbTextValue.Text;
            else
                Value = OriginalValue;
        }

        private void Keyboad_Click(object sender, EventArgs e)
        {
            try
            {
                if (!(sender is Button clickedbtn))
                    return;
                lbTextValue.Focus();

                var txt = clickedbtn.Text;

                switch (txt)
                {
                    case "CLEAR": lbTextValue.Text = ""; return;

                    case "SHIFT":
                        mShiftFlag = !mShiftFlag;
                        for (var i = 0; i < 10; i++)
                            pnUserArea.Controls[string.Format("btn_num_{0}", i)].Text = mShiftFlag ? mShiftNum[i] : i.ToString();
                        return;

                    case "CAP"  :
                        foreach (Button btn in pnUserArea.Controls.OfType<Button>())
                        {
                            if (btn.Text.Length == 1 && (byte)btn.Text[0] >= 0x41 && (byte)btn.Text[0] <= 0x5A)
                                btn.Text = btn.Text.ToLower();
                            else if (btn.Text.Length == 1 && (byte)btn.Text[0] >= 0x61 && (byte)btn.Text[0] <= 0x7A)
                                btn.Text = btn.Text.ToUpper();
                        }
                        return;

                    case "BACK" : txt = "BACKSPACE";break;
                    case "ENTER": txt = "ENTER";    break;
                    case "SPACE": txt = " ";          break;
                }
                
                 SendKeys.Send(string.Format("{{{0}}}",txt));

                
            }
            catch
            {
                // ignored
            }
        }
        
        public void IsPasswordValue(bool pIsPassword)
        {
            IsPassWord = pIsPassword;
            //lbTextValue.HideSelection = IsPassWord;
        }
        private void frmSetString_Shown(object sender, EventArgs e)
        {
            lbTextValue.Focus();
            lbTextValue.SelectAll();
        }

    }
}
