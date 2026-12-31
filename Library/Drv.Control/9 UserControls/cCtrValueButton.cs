using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Net;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Drv.Control.Input;

namespace Drv.Control
{
    [DefaultEvent("ChangeValue"), ClassInterface(ClassInterfaceType.AutoDispatch)]
    public class cCtrValueButton : cCtrShapeButton
    {
        public cCtrValueButton() { }

        #region # DELEGATE & EVENT #

        public delegate void DgVoidObject(object pSender, object pValue);

        public event DgVoidObject ChangeValue;

        #endregion

        #region # PRIVATE MEMBER #

        private string mUnit = "";

        private dynamic mValue;

        private string mDescriptionText = "";

        private ePadType mPadType = ePadType.None;

        private int mDecimalPlaces = 4;

        #endregion

        #region # PUBLIC PROPERTIES #

        public int DecimalPlaces { get { return mDecimalPlaces; } set { mDecimalPlaces = value; } }


        /// <summary>
        ///     값 다음에 쓰여질 단위
        /// </summary>
        [RefreshProperties(RefreshProperties.Repaint), Description("값 다음에 쓰여질 단위"), Category("동작 설정"), Browsable(true)]
        public string Unit
        {
            get { return mUnit; }
            set
            {
                mUnit = value;
                ResetValueText();
            }
        }


        /// <summary>
        ///     값 다음에 단위를 표시 할것인지 결정
        /// </summary>
        [RefreshProperties(RefreshProperties.Repaint), Description("값 다음에 단위를 표시 할것인지 결정"), Category("동작 설정"),
        Browsable(true)]
        public bool UseUnitFormat { get; set; }


        public dynamic Min { get; set; }

        public dynamic Max { get; set; }


        public dynamic Value
        {
            get 
            { 
                return mValue;

            }
            set
            {
                if(mValue != null && mValue.Equals(value)) return;
                else
                {
                    mValue = value;

                    if(mValue == null) return;
                    Type t = mValue.GetType();

                     if (t == typeof(byte) 
                        || t == typeof(UInt16)
                        || t == typeof(UInt32)
                        || t == typeof(UInt64)
                        || t == typeof(Int16 )
                        || t == typeof(Int32 )
                        || t == typeof(Int64 )
                        || t == typeof(float )
                        || t == typeof(double))
                     {
                            
                            if(mValue == null && value == null) mValue = 0;
                            if (Min != 0 && Max != 0)
                            {
                                if (mValue > Max)mValue = Max;
                                else if (mValue < Min) mValue = Min;
                            }
                     }

                    ChangeValue?.Invoke(this, value);
                }
                ResetValueText();
            }
        }

        public bool IsNoneText {get; set;}


        /// <summary>
        ///     설명 텍스트.
        /// </summary>
        [RefreshProperties(RefreshProperties.Repaint), Description("설명 텍스트."), Category("모양"), Browsable(true),
         Editor(
             "System.ComponentModel.Design.MultilineStringEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a",
             typeof(UITypeEditor))]
        public string DescriptionText { get { return mDescriptionText; } set { mDescriptionText = value; } }


        /// <summary>
        ///     설명 이미지.
        /// </summary>
        [RefreshProperties(RefreshProperties.Repaint), Description("설명 이미지."), Category("모양"), Browsable(true)]
        public Image DescriptionImage { get; set; }

        /// <summary>
        ///     Pad Type
        /// </summary>
        [RefreshProperties(RefreshProperties.Repaint), Description("Pad Type."), Category("속성"), Browsable(true)]
        public ePadType PadType { get { return mPadType; } set { mPadType = value; } }

        #endregion

        #region # OVERRIDE #

        

        public void ResetValueText()
        {
            if(IsNoneText){ base.Text = ""; return;}
            if(mValue == null) return;
            base.Text = UseUnitFormat ? string.Format("{0} {1}", mValue , mUnit) : mValue.ToString();
        }

        private void ShowPad()
        {
            
            if (mPadType == ePadType.None) return;
            switch (mPadType)
            {
                case ePadType.NumDouble:
                case ePadType.NumInt:
                    using (cFrmSetNumber frm = new cFrmSetNumber(new CustomType.sNumber(mValue), DescriptionText, DescriptionImage))
                    {
                        CustomType.sNumber min = new CustomType.sNumber(Min);
                        CustomType.sNumber max = new CustomType.sNumber(Max);
  
                        frm.SetMinMax(min, max, mUnit);
                        frm.ShowDialog();
                        Value = frm.Value.Number;
                    }
                    break;

                case ePadType.Bool:
                    using(cFrmSetBool frm = new cFrmSetBool(Convert.ToBoolean(mValue), DescriptionText, DescriptionImage))
                    {
                        frm.ShowDialog();
                        Value = frm.Value;
                    }
                    break;
                case ePadType.Text:
                    using (cFrmSetString frm = new cFrmSetString(mValue, DescriptionText, DescriptionImage))
                    {
                        frm.ShowDialog();
                        Value = frm.Value;
                    }
                    break;

                case ePadType.Folder:
                    using (cFrmSetStringPath frm = new cFrmSetStringPath(mValue.ToString(), DescriptionText, DescriptionImage))
                    {
                        frm.ShowDialog();
                        Value = frm.Value;
                    }
                    break;
                case ePadType.IP:
                    IPAddress.TryParse(mValue.ToString(), out IPAddress ip);
                    using (cFrmSetIPAddress frm = new cFrmSetIPAddress(ip, DescriptionText, DescriptionImage))
                    {
                        frm.ShowDialog();
                        Value = frm.Value;
                    }
                    break;
                default:
                    //using(frmSetBool frm = new frmSetBool(mValue.ToString(), DescriptionText, DescriptionImage))
                    //{
                    //    frm.ShowDialog();
                    //    Value = frm.Value;
                    //}
                    break;
            }
        }

        protected override void OnClick(EventArgs p)
        {
            base.OnClick(p);

            if (InvokeRequired) Invoke(new MethodInvoker(ShowPad));
            else ShowPad();
        }



        public void SetValueBound(double pMin, double pMax)
        {
            Max = pMax;
            Min = pMin;
        }

        public bool CheckBound()
        {
            if (mValue == null) return false;

            if(mValue.GetType() == typeof(string)) 
            {
                double.TryParse(mValue, out double dValue);
                mValue = dValue;
            }
            
            if (Min != 0 && Max != 0)
            {
                if (mValue > Max) return false;
                else if (mValue < Min) return false;
            }

            return true;

        }
        #endregion
    }
}