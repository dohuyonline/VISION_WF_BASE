using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Net;
using System.Windows.Forms;
using Drv.Control;
using Drv.Control.Input;
using Drv.Util;
using ProjectCommon.Parameters;

namespace VisionBase
{
    public class cParamScreenMaker
    {
      
        public class cParamDesign
        {
            public int      Width      { get; set; }
            public Point    StartPoint { get; set; }
            public Color    BackColor  { get; set; }
            public Color    ForeColor  { get; set; }
            public int      GabY       { get; set; }
            public Font     Font       { get; set; }

            public Font     BtnFont       { get; set; }
            public Color     BtnBackColor       { get; set; }
            public Color     BtnForeColor       { get; set; }


            public cParamDesign()
            {
                Width      = 874;
                StartPoint = new Point(10,10);
                BackColor  = Color.Transparent;
                ForeColor  = cStyle.Text;
                GabY       = 0;
                Font       = new Font("맑은 고딕", 11F, FontStyle.Bold);  
                BtnFont    = new Font("맑은 고딕", 11F, FontStyle.Regular);  
                BtnBackColor = cStyle.Button;
                BtnForeColor = cStyle.Text;
            }
        }

        public static void Create(cParameter pParameterProc, Control pTargetCtr, params string[] pGroupKey )
        {
            Create(pParameterProc, pTargetCtr, new cParamScreenMaker.cParamDesign(), pGroupKey);
        }

        public static int Create(cParameter pParameterProc, Control pTargetCtr, cParamDesign pDesign, params string[] pGroupKey)
        {
           // pTargetCtr.Controls.Clear();
            cParameter paramProc = pParameterProc;

            int itemCnt = 0;
            foreach (string pGKey in pGroupKey)
            {
                cParameterGroup group = paramProc[pGKey];

                if (group == null) continue;

                Point pt = pDesign.StartPoint;

                foreach (cDataStruct data in group)
                {
                    cParamOption option = data as cParamOption;

                    if(option.Visible == false) continue;
                    
                    cCtrUserSetParameter ctr = new cCtrUserSetParameter()
                     {
                         Title           = { Text = option.Name },
                         Location        = pt,
                         Name            = string.Format("{0},{1}",pGKey, option.Key), 
                         Width           = pDesign.Width,
                         LabelBackColor  = pDesign.BackColor,
                         LabelForeColor  = pDesign.ForeColor,
                         DesignForeColor = pDesign.ForeColor,
                         Font            = pDesign.Font,
                         ParameterType   = cEnumConvertor.ToLong(option.ParamType),
                         TBtn            = 
                         { 
                             UseUnitFormat  = true,
                             Unit           = option.Unit, 
                             Name           = string.Format("{0},{1}",pGKey, option.Key), 
                             Font           = pDesign.BtnFont, 
                             BackColor      = pDesign.BtnBackColor, 
                             ForeColor      = pDesign.BtnForeColor 
                         }
                     };

                    ctr.SetUnderLine(option.UseUnderLine);
                    ctr.TBtn.PadType = ePadType.None;

                    switch (option.ParamType)                                                                                               //설정 패널 적용
                    {
                        case eParamType.STRING  : ctr.TBtn.PadType = ePadType.Text;      break;
                        case eParamType.INT     : ctr.TBtn.PadType = ePadType.NumInt;    break;
                        case eParamType.DOUBLE  : ctr.TBtn.PadType = ePadType.NumDouble; break;
                        case eParamType.BOOL    : ctr.TBtn.PadType = ePadType.Bool;      break;
                        case eParamType.COLOR   : 
                            // This background represents the parameter value itself.
                            cControlTheme.Exclude(ctr.TBtn);
                            ctr.TBtn.Click += TBtn_ColorTypeParameterClick;
                            break;

                        case eParamType.PATH_DIRECTORY :  
                            ctr.TBtn.Click += TBtn_PathDirTypeParameterClick;
                            break;

                        case eParamType.PATH_FILE :  
                            ctr.TBtn.Click += TBtn_PathFileTypeParameterClick;
                            break;

                        case eParamType.ENUM :
                            ctr.TBtn.Click +=TBtn_EnumTypeParameterClick;
                            break;

                         case eParamType.IPv4    :
                            ctr.TBtn.Click += TBtn_IPv4ParameterClick; ;
                            break;
                        case eParamType.COM_PORT:
                            ctr.TBtn.Click += TBtn_ComPortParameterClick; ;
                            break;
                    }

                    if(data.Min != null || data.Max != null)
                    {
                        if (double.TryParse(data.Min.ToString(), out double temp) && double.TryParse(data.Max.ToString(), out temp))
                        {
                            ctr.TBtn.SetValueBound(data.Min, data.Max);
                        }
                    }

                    switch (option.ParamType)                                                                                               //텍스트 및 색상 적용
                    {
                        case eParamType.UNKNOWN : ctr.TBtn.IsNoneText = true; break;
                        case eParamType.COLOR   : 
                            int argb = 0;
                            ctr.TBtn.IsNoneText = true;
                            
                            if(int.TryParse(data.StrValue, out argb))
                            {
                                ctr.TBtn.BackColor = Color.FromArgb(argb);
                            }
                            break;

                        default:
                            {

                                ctr.TBtn.Value = data.Value;  break;
                            }
                    }
                    ctr.TBtn.DescriptionText = option.Discription;
                    ctr.TBtn.ResetValueText();
                    ctr.TBtn.ChangeValue += TBtn_ChangeValue;
                    ctr.Visible = option.Visible;

                    if(ctr.Visible)
                    {
                        pt.Y = pt.Y + pDesign.GabY + ctr.Height;
                        
                        itemCnt++;
                        ctr.DataVaild = CheckDataValid(option.ParamType, ctr);
                    }
                    pTargetCtr.Controls.Add(ctr);
                }
            }
            return itemCnt;
        }



        #region # User Define Dialog #
        private static void TBtn_ColorTypeParameterClick(object sender, System.EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    cCtrValueButton btn = sender as cCtrValueButton;

                    btn.BackColor = colorDialog.Color;
                }
            }
        }

        private static void TBtn_PathDirTypeParameterClick(object sender, System.EventArgs e)
        {
            using (FolderBrowserDialog dlg = new FolderBrowserDialog())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    cCtrValueButton btn = sender as cCtrValueButton;

                    btn.Value = dlg.SelectedPath;
                }
            }
        }

        private static void TBtn_PathFileTypeParameterClick(object sender, System.EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    cCtrValueButton btn = sender as cCtrValueButton;

                    btn.Value = dlg.FileName;
                }
            }
        }

        private static void TBtn_IPv4ParameterClick(object sender, System.EventArgs e)
        {
            cCtrValueButton btn = sender as cCtrValueButton;
            if(btn.Value.GetType() == typeof(IPAddress))
            {
                using(cFrmSetIPAddress ipDlg = new cFrmSetIPAddress(btn.Value))
                {
                    ipDlg.ShowDialog();
                    btn.Value = ipDlg.Value;
                }
            }
        }

        private static void TBtn_ComPortParameterClick(object sender, System.EventArgs e)
        {
            cCtrValueButton btn = sender as cCtrValueButton;
            using (cPopupSelectEnum selectPopup = new cPopupSelectEnum(btn.Value, SerialPort.GetPortNames()))
            {
                if (selectPopup.ShowDialog() == DialogResult.Cancel)
                    return;
                btn.Value = selectPopup.Selected;
            }
        }
        private static void TBtn_EnumTypeParameterClick(object sender, System.EventArgs e)
        {
            cCtrValueButton btn = sender as cCtrValueButton;
            if(btn.Value.GetType().IsEnum)
            {
                using(cPopupSelectEnum dlg = new cPopupSelectEnum(btn.Value.GetType(), btn.Value))
                {
                    dlg.ShowDialog();
                    btn.Value = dlg.Selected;
                }
            }
        } 
        #endregion

        public static void ResetButtonStyle(Control pTargetCtr)
        {
            foreach (Control ctr in pTargetCtr.Controls)
            {
                if(ctr is cCtrUserSetParameter)
                {
                  cCtrUserSetParameter paramCtr = ctr as cCtrUserSetParameter;

                  cControlTheme.SetRole(paramCtr.TBtn, eControlThemeRole.Button);
                  paramCtr.TBtn.ForeColor = cStyle.Text;
                  paramCtr.TBtn.OuterColor = cStyle.Border;

                }
                else if (pTargetCtr.Controls.Count > 0) ResetButtonStyle(ctr);
            }
            
        }

        public static bool GetDataValid(Control pTargetCtr)
        {
            foreach (Control ctr in pTargetCtr.Controls)
            {
                if(ctr is cCtrUserSetParameter)
                {
                  cCtrUserSetParameter paramCtr = ctr as cCtrUserSetParameter;

                  if (paramCtr.DataVaild == false) return false;
                }

            }
            return true;
        }

        public static dynamic GetValue(Control pTargetCtr,string pGroupKey, string pKey)
        {
            try
            {
                string name = string.Format("{0},{1}",pGroupKey, pKey);
                Control ctr = pTargetCtr.Controls[name];
                if(ctr == null) return null;
            
                if(ctr is cCtrUserSetParameter)
                {
                    cCtrUserSetParameter paramCtr = ctr as cCtrUserSetParameter;

                   eParamType ParamType = cEnumConvertor.ToEnum<eParamType>(paramCtr.ParameterType);

                   switch (ParamType)
                   {
                       case eParamType.COLOR: 
                           return paramCtr.TBtn.BackColor.ToArgb(); 
                       default : return paramCtr.TBtn.Value;
                   }
                }

                return null;
            }
            catch
            {
                return null;

            }
        }
        public static bool SetEnable(Control pTargetCtr, string pGroupKey, string pKey, bool pValue)
        {
            string name = string.Format("{0},{1}", pGroupKey, pKey);
            Control ctr = pTargetCtr.Controls[name];
            if (ctr == null) return false;
            ctr.Enabled = pValue;
            return true;
        }
        public static bool SetValue(Control pTargetCtr, string pGroupKey, string pKey, object pValue)
        {
            string name = string.Format("{0},{1}",pGroupKey, pKey);
            Control ctr = pTargetCtr.Controls[name];
            if(ctr == null) return false;

            if (ctr is cCtrUserSetParameter)
            {
                cCtrUserSetParameter parameterCtr = ctr as cCtrUserSetParameter;

                eParamType paramType = cEnumConvertor.ToEnum<eParamType>((ctr as cCtrUserSetParameter).ParameterType);

                switch (paramType)
                {
                    case eParamType.COLOR:

                        int argb = 0;
                        parameterCtr.TBtn.IsNoneText = true;

                        if (int.TryParse(pValue.ToString(), out argb))
                        {
                            parameterCtr.TBtn.BackColor = Color.FromArgb(argb);
                        }
                        break;

                    default:
                        parameterCtr.TBtn.Value = pValue;
                        break;
                }


                return true;
            }

            return false;
        }

        private static void TBtn_ChangeValue(object pSender, object pValue)
        {
            if (!(pSender is cCtrValueButton btn))
                return;

            string[] keyData = btn.Name.Split(',');

            if(keyData.Length != 2) return;

            string gKey = keyData[0];
            string pKey = keyData[1];

            if (cParameter.Instance[gKey][pKey].StrValue != pValue.ToString())
            {
                cControlTheme.SetRole(btn, eControlThemeRole.Accent);
                btn.ForeColor = cStyle.Accent;
                btn.OuterColor = cStyle.Accent;
                btn.Text = pValue.ToString();//240821
            }
            else
            {
                cControlTheme.SetRole(btn, eControlThemeRole.Button);
                btn.ForeColor = cStyle.Text;
                btn.OuterColor = cStyle.Border;
            }


            if (btn.Parent is cCtrUserSetParameter paramCtr)
            {
                eParamType paramType = cEnumConvertor.ToEnum<eParamType>(paramCtr.ParameterType);

                paramCtr.DataVaild = CheckDataValid(paramType, paramCtr);
            }
        }

        private static bool CheckDataValid(eParamType pParamType,cCtrUserSetParameter pCtr)
        {

            bool valid;
            switch (pParamType)
            {
                case eParamType.UNKNOWN       : return false;
                case eParamType.PATH_DIRECTORY: valid = Directory.Exists(pCtr.TBtn.Value); break;
                case eParamType.PATH_FILE     : valid =File.Exists(pCtr.TBtn.Value);break;
                case eParamType.STRING        : valid = string.IsNullOrWhiteSpace(pCtr.TBtn.Value) == false ;break;
                case eParamType.INT           :
                case eParamType.DOUBLE        : valid = pCtr.TBtn.CheckBound();break;

                default :  return true;
            }


            if(valid == false)
            {
                switch (pParamType)
                {
                    case eParamType.UNKNOWN       : pCtr.SetToolTip("지정된 데이터 타입이 없습니다."); break;
                    case eParamType.PATH_DIRECTORY: pCtr.SetToolTip("지정된 경로에 디렉토리가 존재 하지 않습니다."); break;
                    case eParamType.PATH_FILE     : pCtr.SetToolTip("지정된 경로에 파일이 존재 하지 않습니다."); break;
                    case eParamType.STRING        : pCtr.SetToolTip("설정된 값이 없습니다."); break;
                    case eParamType.INT           :  
                    case eParamType.DOUBLE        : pCtr.SetToolTip("설정 값이 최대, 최소 범위를 벗어 났습니다."); break;
                           
                    default :  return true;
                }
            }
            else
            {
                pCtr.SetToolTip(null);
            }

            return valid;
        }
    }
}
