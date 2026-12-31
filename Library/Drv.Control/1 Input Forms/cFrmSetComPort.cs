using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Drv.Control.CustomType;
using static DownloadControls.ToggleSwitch.cCtrSwitch;

namespace Drv.Control.Input
{
    public partial class cFrmSetComPort : cFrmSettingFormBase<SerialPort>
    {
        private readonly int[] mBAUDRATE_LIST = { 2400, 4800, 9600, 19200, 38400, 57600, 115200 };
        private readonly int[] mDATABIT_LIST  = { 5, 6, 7, 8 };

        #region # CONSTRUCTOR #
        public cFrmSetComPort()
        {
            InitializeComponent();
            if (Value == null)
                Value = new SerialPort();

            ctrParamComPort .TBtn.Value = Value.PortName;
            ctrParamBaudrate.TBtn.Value = Value.BaudRate;
            ctrParamDatabits.TBtn.Value = Value.DataBits;
            ctrParamParity  .TBtn.Value = Value.Parity;
            ctrParamStopBits.TBtn.Value = Value.StopBits;

            ctrParamComPort .TBtn.Click += TBtn_Click;
            ctrParamBaudrate.TBtn.Click += TBtn_Click;
            ctrParamDatabits.TBtn.Click += TBtn_Click;
            ctrParamParity  .TBtn.Click += TBtn_Click;
            ctrParamStopBits.TBtn.Click += TBtn_Click;

            ctrParamComPort .TBtn.ChangeValue += TBtn_ChangeValue;
            ctrParamBaudrate.TBtn.ChangeValue += TBtn_ChangeValue;
            ctrParamDatabits.TBtn.ChangeValue += TBtn_ChangeValue;
            ctrParamParity  .TBtn.ChangeValue += TBtn_ChangeValue;
            ctrParamStopBits.TBtn.ChangeValue += TBtn_ChangeValue;
        }

        public cFrmSetComPort(SerialPort pValue) : this()
        {
            OriginalValue = pValue;

            Value = new SerialPort
            {
                PortName = pValue.PortName,
                BaudRate = pValue.BaudRate,
                DataBits = pValue.DataBits,
                Parity = pValue.Parity,
                StopBits = pValue.StopBits
            };
        }

        public cFrmSetComPort(SerialPort pValue, string pDiscription) : this(pValue)
        {
            DiscriptionText = pDiscription;
        }

        public cFrmSetComPort(SerialPort pValue, string pDiscription, Image pImg) : this(pValue, pDiscription)
        {
            Setimage(pImg);
        }
        #endregion

        #region # EVENTS #
        private void TBtn_Click(object sender, EventArgs e)
        {
            cCtrValueButton btn = sender as cCtrValueButton;

            if (btn.Parent.Equals(ctrParamComPort))
            {
                using (cPopupSelectEnum selectPopup = new cPopupSelectEnum(btn.Value, SerialPort.GetPortNames()))
                {
                    if (selectPopup.ShowDialog(this) == DialogResult.Cancel)
                        return;
                    // Value.PortName = selectPopup.Selected;
                    btn.Value = selectPopup.Selected;
                }
            }
            else if (btn.Parent.Equals(ctrParamBaudrate))
            {

                using (cPopupSelectEnum selectPopup = new cPopupSelectEnum(btn.Value, mBAUDRATE_LIST))
                {
                    if (selectPopup.ShowDialog(this) == DialogResult.Cancel)
                        return;
                    //Value.BaudRate = selectPopup.Selected;
                    btn.Value = selectPopup.Selected;
                }
            }
            else if (btn.Parent.Equals(ctrParamDatabits))
            {

                using (cPopupSelectEnum selectPopup = new cPopupSelectEnum(btn.Value, mDATABIT_LIST))
                {
                    if (selectPopup.ShowDialog(this) == DialogResult.Cancel)
                        return;
                    // Value.DataBits = selectPopup.Selected;
                    btn.Value = selectPopup.Selected;
                }
            }
            else if (btn.Parent.Equals(ctrParamParity))
            {
                using (cPopupSelectEnum selectPopup = new cPopupSelectEnum(typeof(Parity), btn.Value))
                {
                    if (selectPopup.ShowDialog(this) == DialogResult.Cancel)
                        return;
                    // Value.Parity = selectPopup.Selected;
                    btn.Value = selectPopup.Selected;
                }
            }
            else if (btn.Parent.Equals(ctrParamStopBits))
            {
                using (cPopupSelectEnum selectPopup = new cPopupSelectEnum(typeof(StopBits), btn.Value))
                {
                    if (selectPopup.ShowDialog(this) == DialogResult.Cancel)
                        return;
                    // Value.StopBits = selectPopup.Selected;
                    btn.Value = selectPopup.Selected;
                }
            }
        }

        private void TBtn_ChangeValue(object pSender, object pValue)
        {
            cCtrValueButton btn = pSender as cCtrValueButton;

            if (btn.Parent == ctrParamComPort)
                Value.PortName = btn.Value;
            else if (btn.Parent == ctrParamBaudrate)
                Value.BaudRate = btn.Value;
            else if (btn.Parent == ctrParamDatabits)
                Value.DataBits = btn.Value;
            else if (btn.Parent == ctrParamParity)
                Value.Parity = btn.Value;
            else if (btn.Parent == ctrParamStopBits)
                Value.StopBits = btn.Value;

        }

        private void frmSetComPort_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (DialogResult == DialogResult.OK)
            {

            }
            else
                Value = OriginalValue;
        } 
        #endregion
    }
}
