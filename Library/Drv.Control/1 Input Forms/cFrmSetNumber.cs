using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Drv.Control.CustomType;

namespace Drv.Control.Input
{
    public partial class cFrmSetNumber : cFrmSettingFormBase<sNumber>
    {
        public static void SetShowEventByClick(System.Windows.Forms.Control pCtr,bool pIsDoubleClick, sNumber pMin, sNumber pMax, string pUnit)
        {
            void show(object sender, EventArgs e)
            {
                if (sNumber.TryParse(pCtr.Text, out sNumber result))
                {
                    using (cFrmSetNumber form = new cFrmSetNumber(result, ""))
                    {
                        form.SetMinMax(pMin, pMax, pUnit);
                        form.ShowDialog();
                        pCtr.Text = form.Value.Number.ToString();
                    }
                }
            }

            if (pIsDoubleClick) pCtr.DoubleClick += show;
            else                pCtr.Click += show;
            
        }


        public sNumber Min { get; protected set; }

        public sNumber Max { get; protected set; }

        public cFrmSetNumber()
        {
            InitializeComponent();
        }

        public cFrmSetNumber(sNumber pValue) :this()
        {
            OriginalValue = pValue;
            Value = pValue;
            txtNum.Text       = pValue.Number == null? "0": pValue.Number.ToString();
            btn_Dot.Enabled   = sNumber.IsFloatingPointNumber(pValue);
            btn_minus.Enabled = sNumber.IsUnsignedNumber     (pValue) == false;
        }
        public cFrmSetNumber(sNumber pValue, string pDiscription) :this(pValue)
        {
            DiscriptionText = pDiscription;
        }

        public cFrmSetNumber(sNumber pValue, string pDiscription, Image pImg) : this(pValue, pDiscription)
        {
            Setimage(pImg);
        }

        private void frmSetBool_FormClosing(object sender, FormClosingEventArgs e)
        {
            
            if (DialogResult == DialogResult.OK)
            {
                Value = TryGetInputValue(out sNumber result) ? result : OriginalValue;
            }
            else
                Value = OriginalValue;
        }

        private void NumClickEvents(object pSender, EventArgs e)
        {
            string inputvalue;
            string txt =  ((Button) pSender).Text;

            switch (((Button) pSender).Text)
            {
                case "CLEAR": txtNum.Text = ""; return;
                case "-":
                    inputvalue = "-";
                    break;
                case "BACK" : 
                    inputvalue = "\b";
                    break;
               default :
                    inputvalue = txt;
                    break;
            }
            txtNum.Focus();

            lbNum_KeyPress(txtNum,new KeyPressEventArgs(inputvalue[0]));
            SendKeys.Send(string.Format("{{{0}}}",inputvalue));
        }

        private void lbNum_TextChanged(object sender, EventArgs e)
        {
            bool valid = TryGetInputValue(out _);
            cControlTheme.SetRole(txtNum, valid ? eControlThemeRole.Input : eControlThemeRole.Error);
            txtNum.ForeColor = valid ? cControlTheme.Current.InputText : cControlTheme.Current.Error;
        }

        private bool TryGetInputValue(out sNumber result)
        {
            if (!sNumber.TryParse(txtNum.Text, out result)) return false;
            if (!sNumber.IsFloatingPointNumber(OriginalValue) && sNumber.IsFloatingPointNumber(result)) return false;
            if (Min.Number != null && result < Min) return false;
            if (Max.Number != null && result > Max) return false;
            return true;
        }

        public void SetMinMax(sNumber pMin, sNumber pMax, string pUnit)
        {

            Min = pMin;
            Max = pMax;
            btn_minus.Enabled = Min < 0;
            lbNum_TextChanged(this,new EventArgs());
            AdditionalText = string.Format("\r\n\r\n{0} {2} ~ {1} {2}", pMin, pMax, pUnit);
        }

        private void lbNum_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(sender is TextBox box)
            {
                char keychar = e.KeyChar;
                if (char.IsNumber(keychar))
                    return;
                if (keychar == Convert.ToChar(Keys.Back))
                    return;

                if (keychar == '.' && box.Text.IndexOf(".") < 0)
                    return;
                if (keychar == '-')
                {
                    if(box.Text.IndexOf("-") < 0)
                    {
                        box.SelectionStart = 0;
                        return;
                    }
                }
                e.Handled = true;
            }
        }
    }
}
