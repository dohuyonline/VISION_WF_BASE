using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Drv.Control.CustomType;
using static DownloadControls.ToggleSwitch.cCtrSwitch;

namespace Drv.Control.Input
{
    public partial class cFrmSetIPAddress : cFrmSettingFormBase<IPAddress>
    {
        private TextBox mFocusedTextBox;

        #region # CONSTRUCTOR #
        public cFrmSetIPAddress()
        {
            InitializeComponent();
        }

        public cFrmSetIPAddress(IPAddress pValue) : this()
        {
            OriginalValue = pValue;
            Value = pValue;

            txtAddr1.Text = pValue.GetAddressBytes()[0].ToString();
            txtAddr2.Text = pValue.GetAddressBytes()[1].ToString();
            txtAddr3.Text = pValue.GetAddressBytes()[2].ToString();
            txtAddr4.Text = pValue.GetAddressBytes()[3].ToString();
            mFocusedTextBox = txtAddr1;
        }
        public cFrmSetIPAddress(IPAddress pValue, string pDiscription) : this(pValue)
        {
            DiscriptionText = pDiscription;
        }

        public cFrmSetIPAddress(IPAddress pValue, string pDiscription, Image pImg) : this(pValue, pDiscription)
        {
            Setimage(pImg);
        } 
        #endregion

        private void frmSetBool_FormClosing(object sender, FormClosingEventArgs e)
        {
            
            if (DialogResult == DialogResult.OK)
            {
                string ipAddress = $"{txtAddr1.Text}.{txtAddr2.Text}.{txtAddr3.Text}.{txtAddr4.Text}";

                if (IPAddress.TryParse(ipAddress, out IPAddress result))
                    Value = result;
            }
            else
                Value = OriginalValue;
        }

        private void NumClickEvents(object pSender, EventArgs e)
        {
            string inputvalue;

            string txt =  ((Button) pSender).Text;
            switch (txt)
            {
                case "CLEAR": 
                    txtAddr1.Text = ""; 
                    txtAddr2.Text = "";
                    txtAddr3.Text = "";
                    txtAddr4.Text = "";
                    return;
                case "BACK" : 
                    inputvalue = "\b";
                    break;
                default :
                    inputvalue = txt;
                    break;
            }
            mFocusedTextBox.Focus();
            SendKeys.Send(string.Format("{{{0}}}",inputvalue));
        }

        private void txtAddr_Enter(object sender, EventArgs e)
        {
            if (!(sender is TextBox AddrBox))
                return;

            mFocusedTextBox = AddrBox;
        }

        private void BtnAddr_KeyPressEvents(object sender, KeyPressEventArgs e)
        {
            bool IsValid(string pStr)
            {
                if (byte.TryParse(pStr, out _))
                    return true;
                else
                    return false;

            }

            if (!(sender is TextBox AddrBox))   return;
            
            TextBox nextBox     = null;
            bool    allSelected = AddrBox.Text.Length == AddrBox.SelectionLength;

            if(AddrBox.Equals(txtAddr1)) nextBox = txtAddr2;
            if(AddrBox.Equals(txtAddr2)) nextBox = txtAddr3;
            if(AddrBox.Equals(txtAddr3)) nextBox = txtAddr4;

            if (e.KeyChar == '.' || char.IsDigit(e.KeyChar) || e.KeyChar == '\b')
            {
                if (e.KeyChar == '.')
                {
                    if (string.IsNullOrWhiteSpace(AddrBox.Text) == false && allSelected == false)
                    {
                        if (IsValid(AddrBox.Text))
                        {
                            nextBox?.Focus();
                            nextBox?.SelectAll();
                        }
                        else
                        {
                            AddrBox.SelectAll();
                        }
                    }
                    e.Handled = true;
                }
                else if ((AddrBox.Text.Length == 2) && allSelected == false)
                {
                    if (IsValid(AddrBox.Text + e.KeyChar.ToString()))
                    {
                        nextBox?.Focus();
                        nextBox?.SelectAll();
                    }
                    else
                    {
                        AddrBox.SelectAll();
                        e.Handled = true;
                    }
                }
            }
            else
            {
                e.Handled = true;
            }
        }




    }
}
