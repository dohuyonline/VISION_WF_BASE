using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Drv.Control.Input;
using Drv.Util;
using FlowChartPanel;
using IO;
using IO.UserDefine.Address;
using SignalController;
using SignalController.Attributes;

namespace VisionBase
{
    public partial class cCtrSignalControl : Drv.Control.cThemedUserControl
    {

        public int BitOffset {get ;set;}
        public int WordOffset { get; set; }
        private bool mDrag = false;

        private Point mDragStartPt = new Point();

        public InterLockCheck InterlockCheck = null;

        private cAddressAttribute AddressAttr = null;
        #region # MEMBERS #
        /// <summary>
        /// 컨트롤이 제어할 I.O 객체
        /// </summary>
        private ISignal mISignal = null;

        #endregion

        #region # PROPERTIES #
        /// <summary>
        /// 컨트롤 사용이가능 한지 여부를 가져옵니다.
        /// 시그널 객체가 설정이 되어 있을경우
        /// </summary>
        public bool IsAvailable
        {
            get { return mISignal != null; }
        }

        private bool mState = false;
        /// <summary>
        /// Bit I.O 상태 속성을 가져오거나 설정 합니다.
        /// 상태 변경시 램프 점등 true = Green, false = Gray
        /// </summary>
        public bool State
        {
            private set
            {
                if (mState != value)
                {
                    mState = value;

                    picStateLamp.BackgroundImage = mState ? Properties.Resources._Green : Properties.Resources._Gray;
                }
            }
            get
            {
                return mState;
            }

        }

        /// <summary>
        /// I.O 객체의 번호를 가져옵니다.
        /// </summary>
        public int SignalNumber
        {
            get
            {
                return mISignal != null ? mISignal.Address : -1;
            }
        }

        public ISignal Signal
        {
            get
            {
                return mISignal;
            }
        }

        #endregion

        #region # CONSTRUCTOR & DISTRUCTOR #
        public cCtrSignalControl()
        {

            InitializeComponent();
        } 
        #endregion

        #region # CONTROL EVENTS #
        private void lbText_Click(object sender, EventArgs e)
        {
           // if (mDrag) return;
            Set();
        }
        #endregion

        #region # PUBLIC METHODS #

        public void UpdateName()
        {
            if(mISignal == null) return;
            //if (mISignal.AddressName == "WORD" || mISignal.AddressName == "BIT")
            //{
            //    picStateLamp.Visible = mISignal.AddressName != "WORD";

            //    if (mISignal.AddressName == "WORD")
            //        lbText.Text = string.Format("{0}: {1}", mISignal.Name, 0);
            //    else lbText.Text = mISignal.Name.ToString();
            //}
            //else
            {
                if (AddressAttr == null) return;
                if (AddressAttr.Type == eWordAddressType.Bit)
                {
                    this.BorderStyle = BorderStyle.None;
                    //lbText.Dock = DockStyle.None;
                    picStateLamp.Visible = true;
                    lbText.Text = string.Format("[{0}] {1}", mISignal.AddressName, mISignal.Name);
                }
                else
                {
                    picStateLamp.Visible = false;
                    //lbText.Dock= DockStyle.Fill;
                    BorderStyle= BorderStyle.FixedSingle;
                }
                  
            }


            if (picStateLamp.ContextMenuStrip == null || picStateLamp.ContextMenuStrip.Items.Count == 0) return;
            picStateLamp.ContextMenuStrip.Items[0].Enabled = true;
            txtEdit.Visible = false;
        }
        /// <summary>
        /// I/O 데이터 설정
        /// </summary>
        /// <param name="pSignal">모니터링/제어 할 시그널 객체</param>
        /// <param name="pStartAddr">시작 번지 (TEXT 표시 할때 - 시작 번지 표시)</param>
        public void SetSignalData(ISignal pSignal)
        {
            mISignal = pSignal;

            if (pSignal == null)
            {
                return;
            }

            if(mISignal is cOutSignalData outSignal)
            {
                Drv.Control.cControlTheme.SetRole(lbText, Drv.Control.eControlThemeRole.Button);

               AddressAttr =  cAddressAttribute.GetAttribute( outSignal.eKey);
            }
            else if (mISignal is cInSignalData inSignal)
            {
                AddressAttr = cAddressAttribute.GetAttribute(inSignal.eKey);
            }


            UpdateName();
            UpdateSignalState();
        }

        /// <summary>
        /// 현재 상태를 업데이트 한다.
        /// </summary>
        public void UpdateSignalState(bool pState)
        {
            if (mISignal == null) return;
            State = pState;
        }

        /// <summary>
        /// 현재 상태를 업데이트 한다.
        /// </summary>
        public void UpdateSignalState()
        {
            if (mISignal == null) return;

            if (Convert.ToBoolean(mISignal.XYType & eXYType.BIT))
            {
                if (mISignal is cInSignalData)
                {
                    State = mISignal.GetControlBoard().GetInputOnlyOne(mISignal.Address + BitOffset);
                }
                else
                {
                    State = mISignal.GetControlBoard().GetOutputOnlyOne(mISignal.Address + BitOffset);
                }
            }
            else
            {
                int wordAddr = mISignal.Address + WordOffset;
                if(AddressAttr != null)
                {
                    //if (mISignal.Key == "PRE1_ALIGN_X")
                    //{
                    //}
                    if (AddressAttr.Type == eWordAddressType.Bit)
                {
                    picStateLamp.Visible = true;
                    State = (mISignal is cInSignalData) ? mISignal.GetControlBoard().GetInputOnlyOneWB(wordAddr)
                        : mISignal.GetControlBoard().GetOutputOnlyOneWB(wordAddr);
                       

                }
                else
                {
                    wordAddr = mISignal.Address + WordOffset / 16;

                    picStateLamp.Visible= false;
                    int length = AddressAttr.WordLength;
                    byte[] valuebyte = (mISignal is cInSignalData) ? mISignal.GetControlBoard().GetInWord(wordAddr * 2, length * 2)
                   : mISignal.GetControlBoard().GetOutWord(wordAddr * 2, length * 2);

                   //     int u =   mISignal.GetControlBoard().GetInWordDecDirect32(wordAddr);

                    string value = "";
                    if (AddressAttr.Type == eWordAddressType.SByte)
                    {
                        sbyte v = Convert.ToSByte(valuebyte);
                        value = v.ToString();
                    }
                    else if (AddressAttr.Type == eWordAddressType.Byte)
                    {
                        byte v = Convert.ToByte(valuebyte);
                        value = v.ToString();
                    }
                    else if (AddressAttr.Type == eWordAddressType.Int16)
                    {
                        short v = BitConverter.ToInt16(valuebyte, 0);
                        value = v.ToString();
                    }
                    else if (AddressAttr.Type == eWordAddressType.UInt16)
                    {
                        ushort v = BitConverter.ToUInt16(valuebyte, 0);
                        value = v.ToString();
                    }
                    else if (AddressAttr.Type == eWordAddressType.Int32)
                    {
                        int v = BitConverter.ToInt32(valuebyte, 0);
                        value = v.ToString();
                    }
                    else if (AddressAttr.Type == eWordAddressType.UInt32)
                    {
                        uint v = BitConverter.ToUInt32(valuebyte, 0);
                        value = v.ToString();
                    }
                    else if (AddressAttr.Type == eWordAddressType.Int64)
                    {
                        long v = BitConverter.ToInt64(valuebyte, 0);
                        value = v.ToString();
                    }
                    else if (AddressAttr.Type == eWordAddressType.UInt64)
                    {
                        ulong v = BitConverter.ToUInt64(valuebyte, 0);
                        value = v.ToString();
                    }
                    else if (AddressAttr.Type == eWordAddressType.Single)
                    {
                        float v = BitConverter.ToSingle(valuebyte, 0);
                        value = v.ToString();
                    }
                    else if (AddressAttr.Type == eWordAddressType.Double)
                    {
                        double v = BitConverter.ToDouble(valuebyte, 0);
                        value = v.ToString();
                    }
                    else if (AddressAttr.Type == eWordAddressType.String)
                    {
                           
                        string v = Encoding.Default.GetString(valuebyte);
                            value = v.ToString();
                    }
                     
                    lbText.Text = $"[{mISignal.AddressName}] {mISignal.Key}\r\n: {value}";
                        

                }
                }
                else
                {
                    lbText.Text = "";
                }
            }
           // State = mISignal.Get();
        }


        /// <summary>
        /// 현재 상태의 반대 값으로 제어
        /// </summary>
        public void Set()
        {
            if (mISignal == null) return;

            if (cIO.Instance.Get(eX.AUTO_MODE_KEY)) return;

            if (mISignal is cOutSignalData output)
            {
                
                if (AddressAttr.Type == eWordAddressType.Bit)
                {
                    if (Convert.ToBoolean(output.XYType & eXYType.BIT))
                    {
                        output.GetControlBoard().SetOutputOnlyOne(output.Address + BitOffset, !mState);
                    }
                    else
                    {
                        output.GetControlBoard().SetOutputOnlyOneWB(output.Address + WordOffset, !mState);
                    }

                    UpdateSignalState();
                }
                else
                {
                    string valueTxt =  lbText.Text.Replace($"[{mISignal.AddressName}] {mISignal.Key}\r\n: ","");
                    int length = AddressAttr.WordLength;
                    byte[] writeValue = new byte[length];
                    if (AddressAttr.Type == eWordAddressType.String)
                    { 
                        using(cFrmSetString frm = new cFrmSetString(valueTxt))
                        {
                            frm.ShowDialog();
                            string v = frm.Value;

                            if(v.Length > length) v = v.Substring(0, length);
                            writeValue = Encoding.Default.GetBytes(v);
                        }
                    }
                    else if (AddressAttr.Type == eWordAddressType.SByte)
                    {
                        sbyte.TryParse(valueTxt, out sbyte value);
                        using (cFrmSetNumber frm = new cFrmSetNumber(value))
                        {
                            frm.SetMinMax(sbyte.MinValue, sbyte.MaxValue, "");
                            frm.ShowDialog();
                            value = frm.Value.ToSByte(null);
                            writeValue = BitConverter.GetBytes(value);
                        }
                    }
                    else if (AddressAttr.Type == eWordAddressType.Byte)
                    {
                        byte.TryParse(valueTxt, out byte value);
                        using (cFrmSetNumber frm = new cFrmSetNumber(value))
                        {
                            frm.SetMinMax(byte.MinValue, byte.MaxValue, "");
                            frm.ShowDialog();
                            value = frm.Value.ToByte(null);
                            writeValue = BitConverter.GetBytes(value);
                        }
                    }
                    else if (AddressAttr.Type == eWordAddressType.Int16)
                    {
                        short.TryParse(valueTxt, out short value);
                        using (cFrmSetNumber frm = new cFrmSetNumber(value))
                        {
                            frm.SetMinMax(short.MinValue, short.MaxValue, "");
                            frm.ShowDialog();
                            value = frm.Value.ToInt16(null);
                            writeValue = BitConverter.GetBytes(value);
                        }
                    }
                    else if (AddressAttr.Type == eWordAddressType.UInt16)
                    {
                        ushort .TryParse(valueTxt, out ushort value);
                        using (cFrmSetNumber frm = new cFrmSetNumber(value))
                        {
                            frm.SetMinMax(ushort.MinValue, ushort.MaxValue, "");
                            frm.ShowDialog();
                            value = frm.Value.ToUInt16(null);
                            writeValue = BitConverter.GetBytes(value);
                        }
                    }
                    else if (AddressAttr.Type == eWordAddressType.Int32)
                    {
                        int.TryParse(valueTxt, out int value);
                        using (cFrmSetNumber frm = new cFrmSetNumber(value))
                        {
                            frm.SetMinMax(int.MinValue, int.MaxValue, "");
                            frm.ShowDialog();
                            value = frm.Value.ToInt32(null);
                            writeValue = BitConverter.GetBytes(value);
                        }
                    }
                    else if (AddressAttr.Type == eWordAddressType.UInt32)
                    {
                        uint.TryParse(valueTxt, out uint value);
                        using (cFrmSetNumber frm = new cFrmSetNumber(value))
                        {
                            frm.SetMinMax(uint.MinValue, uint.MaxValue, "");
                            frm.ShowDialog();
                            value = frm.Value.ToUInt32(null);
                            writeValue = BitConverter.GetBytes(value);
                        }
                    }
                    else if (AddressAttr.Type == eWordAddressType.Int64)
                    {
                        long.TryParse(valueTxt, out long value);
                        using (cFrmSetNumber frm = new cFrmSetNumber(value))
                        {
                            frm.SetMinMax(long.MinValue, long.MaxValue, "");
                            frm.ShowDialog();
                            value = frm.Value.ToInt64(null);
                            writeValue = BitConverter.GetBytes(value);
                        }
                    }
                    else if (AddressAttr.Type == eWordAddressType.UInt64)
                    {
                        ulong.TryParse(valueTxt, out ulong value);
                        using (cFrmSetNumber frm = new cFrmSetNumber(value))
                        {
                            frm.SetMinMax(ulong.MinValue, ulong.MaxValue, "");
                            frm.ShowDialog();
                            value = frm.Value.ToUInt64(null);
                            writeValue = BitConverter.GetBytes(value);
                        }
                    }
                    else if (AddressAttr.Type == eWordAddressType.Single)
                    {
                        float.TryParse(valueTxt, out float value);
                        using (cFrmSetNumber frm = new cFrmSetNumber(value))
                        {
                            frm.SetMinMax(float.MinValue, float.MaxValue, "");
                            frm.ShowDialog();
                            value = frm.Value.ToSingle(null);
                            writeValue = BitConverter.GetBytes(value);
                        }
                    }
                    else if (AddressAttr.Type == eWordAddressType.Double)
                    {
                        double.TryParse(valueTxt, out double value);
                        using (cFrmSetNumber frm = new cFrmSetNumber(value))
                        {
                            frm.SetMinMax(double.MinValue, double.MaxValue,"");
                            frm.ShowDialog();
                            value = frm.Value.ToDouble(null);
                            writeValue = BitConverter.GetBytes(value);
                        }
                    }
                    int wordAddr = mISignal.Address + WordOffset;
                    mISignal.GetControlBoard().SetOutWord(wordAddr * 2, writeValue);
                }
            }
        }



        #endregion

        private void picStateLamp_MouseDown(object sender, MouseEventArgs e)
        {
            if(InterlockCheck != null)
            {
                bool ok = InterlockCheck(null);
                if(ok == false) return;
            }

            if (e.Button == MouseButtons.Left)
            {
                if(sender.Equals(picStateLamp)) mDrag = true;
                
                mDragStartPt = e.Location;
                if (mISignal is cOutSignalData)
                {
                   // BorderStyle = BorderStyle.FixedSingle;
                    Drv.Util.cControlUtill.SetTextFontStyle(this, FontStyle.Bold);//
                }
            }
            else
            {
                if(picStateLamp.ContextMenuStrip!=null)
                    picStateLamp.ContextMenuStrip.Tag = this;
            }
            
        }

        public static double PythagoreanTheorem(double pWidth, double pHeight)
        {
            return Math.Sqrt(pWidth * pWidth + pHeight * pHeight);
        }

        private void picStateLamp_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left && mDrag)
            {
                double x =  Math.Abs(mDragStartPt.X - e.Location.X) * 2;
                double y =  Math.Abs(mDragStartPt.Y - e.Location.Y) * 2;

                double distance = Math.Sqrt(x + y);

                if (distance > 10)
                {
                   // BorderStyle = BorderStyle.None;
                    mDrag = false;

                    if (mISignal is cOutSignalData)
                    {
                        cOutSignalDataItem item = new cOutSignalDataItem(mISignal.GetControlBoard().Name, mISignal.GroupName, mISignal.Key, mISignal.Name, true);
                        picStateLamp.DoDragDrop(item, DragDropEffects.Copy);
                    }
                    else if(mISignal != null)
                    {
                        cInSignalDataItem item = new cInSignalDataItem(mISignal.GetControlBoard().Name, mISignal.Key, mISignal.Timeout, mISignal.Name, mISignal.GroupName, true);
                        picStateLamp.DoDragDrop(item, DragDropEffects.Copy);
                    }
                    Drv.Util.cControlUtill.SetTextFontStyle(this, FontStyle.Regular);
                }
            }
        }

        private void picStateLamp_MouseUp(object sender, MouseEventArgs e)
        {
            mDrag = false;
          //  BorderStyle = System.Windows.Forms.BorderStyle.None;
            Drv.Util.cControlUtill.SetTextFontStyle(this, FontStyle.Regular);
        }



        private void ctrSignalControl_ContextMenuStripChanged(object sender, EventArgs e)
        {
            picStateLamp.ContextMenuStrip = ContextMenuStrip;

            if (picStateLamp.ContextMenuStrip == null || picStateLamp.ContextMenuStrip.Items.Count == 0) return;
            picStateLamp.ContextMenuStrip.Items[0].Click += ctrSignalControl_Click;
        }

        private void ctrSignalControl_Click(object sender, EventArgs e)
        {
            //if (ContextMenuStrip.Tag == null) return;
            //if (ContextMenuStrip.Tag.Equals(this))
            //{
            //    picStateLamp.ContextMenuStrip.Tag = null;
            //    txtEdit.Text = mISignal.Name.ToString();
            //    txtEdit.Visible = true;
            //    txtEdit.BringToFront();
            //    txtEdit.SelectAll();
            //    txtEdit.Focus();
            //}
        }


        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                lbText.Text = txtEdit.Text;
              
                txtEdit.Visible = false;

                UpdateName();
            }
        }






    }
}
