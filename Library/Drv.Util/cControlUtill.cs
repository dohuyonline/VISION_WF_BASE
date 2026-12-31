using System;
using System.Drawing;
using System.Windows.Forms;


namespace Drv.Util
{
    public class cControlUtill
    {
        public delegate bool IsIgnore(Control pSender);

        #region # Radio Button #
        public static void SetStyleRadioButtonSelectBackColor(RadioButton pBtn, Color pSelectColor, Color pNoSelectColor)
        {
            pBtn.BackColor = pBtn.Checked ? pSelectColor : pNoSelectColor;
            pBtn.CheckedChanged += delegate(object sender, EventArgs e)
            {
                pBtn.BackColor = pBtn.Checked ? pSelectColor : pNoSelectColor;
            };
        }

        public static void SetStyleRadioButtonSelectBackColor(Control pParentControl, Color pSelectColor, Color pNoSelectColor)
        {
            foreach (Control ctr in pParentControl.Controls)
            {
                if (ctr.Controls.Count > 0) SetStyleRadioButtonSelectBackColor(ctr, pSelectColor, pNoSelectColor);
                else
                {
                    if (ctr is RadioButton)
                    {
                        RadioButton btn = ctr as RadioButton;
                        SetStyleRadioButtonSelectBackColor(btn, pSelectColor, pNoSelectColor);
                    }
                }
            }
        }

        public static void SetStyleRadioButtonSelectForeColor(RadioButton pBtn, Color pSelectColor, Color pNoSelectColor)
        {
            pBtn.ForeColor = pBtn.Checked ? pSelectColor : pNoSelectColor;
            pBtn.CheckedChanged += delegate(object sender, EventArgs e)
            {
                pBtn.ForeColor = pBtn.Checked ? pSelectColor : pNoSelectColor;
            };
        }

        public static void SetStyleRadioButtonSelectForeColor(Control pParentControl, Color pSelectColor, Color pNoSelectColor)
        {
            foreach (Control ctr in pParentControl.Controls)
            {
                if (ctr.Controls.Count > 0) SetStyleRadioButtonSelectForeColor(ctr, pSelectColor, pNoSelectColor);
                else
                {
                    if (ctr is RadioButton)
                    {
                        RadioButton btn = ctr as RadioButton;
                        SetStyleRadioButtonSelectForeColor(btn, pSelectColor, pNoSelectColor);
                    }
                }
            }
        } 
        #endregion

        #region # Check Box #
        public static void SetStyleCheckBoxSelectBackColor(CheckBox pBtn, Color pSelectColor, Color pNoSelectColor)
        {
            pBtn.BackColor = pBtn.Checked ? pSelectColor : pNoSelectColor;
            pBtn.CheckedChanged += delegate(object sender, EventArgs e)
            {
                pBtn.BackColor = pBtn.Checked ? pSelectColor : pNoSelectColor;
            };
        }

        public static void SetStyleCheckBoxSelectBackColor(Control pParentControl, Color pSelectColor, Color pNoSelectColor)
        {
            foreach (Control ctr in pParentControl.Controls)
            {
                if (ctr.Controls.Count > 0) SetStyleCheckBoxSelectBackColor(ctr, pSelectColor, pNoSelectColor);
                else
                {
                    if (ctr is CheckBox)
                    {
                        CheckBox btn = ctr as CheckBox;
                        SetStyleCheckBoxSelectBackColor(btn, pSelectColor, pNoSelectColor);
                    }
                }
            }
        }

        public static void SetStyleCheckBoxSelectForeColor(CheckBox pBtn, Color pSelectColor, Color pNoSelectColor)
        {
            pBtn.ForeColor = pBtn.Checked ? pSelectColor : pNoSelectColor;
            pBtn.CheckedChanged += delegate(object sender, EventArgs e)
            {
                pBtn.ForeColor = pBtn.Checked ? pSelectColor : pNoSelectColor;
            };
        }

        public static void SetStyleCheckBoxSelectForeColor(Control pParentControl, Color pSelectColor, Color pNoSelectColor)
        {
            foreach (Control ctr in pParentControl.Controls)
            {
                if (ctr.Controls.Count > 0) SetStyleCheckBoxSelectForeColor(ctr, pSelectColor, pNoSelectColor);
                else
                {
                    if (ctr is CheckBox)
                    {
                        CheckBox btn = ctr as CheckBox;
                        SetStyleCheckBoxSelectForeColor(btn, pSelectColor, pNoSelectColor);
                    }
                }
            }
        }
        #endregion

        public static void SetTextBoldClickEvent(System.Windows.Forms.Label pLb)
        {
            pLb.MouseDown += delegate 
            {
                SetTextFontStyle(pLb, FontStyle.Bold);
            };

            pLb.MouseUp += delegate 
            {
                SetTextFontStyle(pLb, FontStyle.Regular);
            };
        }

        public static void SetBorderStyleClickEvent(System.Windows.Forms.Label pLb)
        {
            pLb.MouseDown += delegate 
            {
                pLb.BorderStyle = BorderStyle.Fixed3D;
            };

            pLb.MouseUp += delegate 
            {
                pLb.BorderStyle = BorderStyle.None;
            };
        }

        public static void SetBorderStyleClickEvent(System.Windows.Forms.Label pLb, BorderStyle pDown, BorderStyle pUp )
        {
            pLb.MouseDown += delegate
            {
                pLb.BorderStyle = pDown;
            };

            pLb.MouseUp += delegate
            {
                pLb.BorderStyle = pUp;
            };
        }

        public static void SetTextFontStyle(System.Windows.Forms.Control pCtr, System.Drawing.FontStyle pStyle)
        {
            if (pCtr.Font.Style == pStyle) return;
            using (Font f = pCtr.Font)
            {
                byte self     = (byte)f.Style;
                int pBitIndex = 0;
                bool pValue   = pStyle == FontStyle.Bold;
                byte mask     = (byte)(1 << pBitIndex);
                self = (byte)(pValue ? (self | mask) : (self & ~mask));


                pStyle    = (FontStyle)self;
                pCtr.Font = new System.Drawing.Font(f.Name, f.Size, pStyle);
            }

        }

        public static void SetVScrollBar(Panel pCtrPanel)
        {

           VScrollBar vScrollBar = new VScrollBar()
            {
                ImeMode  = ImeMode.NoControl,
                Size     = new System.Drawing.Size(60, pCtrPanel.Height),
                Location = new Point(pCtrPanel.Left + pCtrPanel.Width - 60, pCtrPanel.Top),
                Visible  = false

            };

            pCtrPanel.Parent.Controls.Add(vScrollBar);

            vScrollBar.Scroll += delegate
            {
                pCtrPanel.VerticalScroll.Value = vScrollBar.Value;
                pCtrPanel.VerticalScroll.Value = vScrollBar.Value;
            };

            pCtrPanel.Paint += delegate
            {
                if (pCtrPanel.VerticalScroll.Visible)
                {
                    vScrollBar.Minimum     = pCtrPanel.VerticalScroll.Minimum;
                    vScrollBar.Maximum     = pCtrPanel.VerticalScroll.Maximum;

                    vScrollBar.LargeChange = pCtrPanel.VerticalScroll.LargeChange;
                    vScrollBar.SmallChange = pCtrPanel.VerticalScroll.SmallChange;

                    if (!vScrollBar.Visible)
                    {
                        vScrollBar.Value   = pCtrPanel.VerticalScroll.Value;
                    }
                    vScrollBar.BringToFront();
                    vScrollBar.Visible     = true;
                }
                else
                {
                    vScrollBar.Visible     = false;
                }
            };
        }

        public static double ControlToDouble(Control pText)
        {
            double.TryParse(pText.Text, out double result);
            return result;
        }

        public static int ControlToInt(Control pText)
        {
            int.TryParse(pText.Text, out int result);
            return result;
        }

        public static void SetMouseOverEvent(Control pCtr,Color pOriginFontColor, Color pMouseOverFontColor,IsIgnore  pIgnore)
        {
            pCtr.MouseEnter += delegate 
            {
                if(pIgnore(pCtr)) return;
                pCtr.ForeColor = pMouseOverFontColor;
            };
            pCtr.MouseHover += delegate 
            {
                if(pIgnore(pCtr)) return;
                pCtr.ForeColor = pMouseOverFontColor;
            };
            pCtr.MouseLeave += delegate 
            {
                if(pIgnore(pCtr)) return;
                pCtr.ForeColor = pOriginFontColor;
};
}

        public static void SetMouseOverEvent(Control pParentControl, Type pCtrType, Color pOriginFontColor, Color pMouseOverFontColor, IsIgnore  pIgnore)
        {
            foreach(Control c in pParentControl.Controls) 
            {
                if (c.GetType() == pCtrType)
                    SetMouseOverEvent(c, pOriginFontColor, pMouseOverFontColor,pIgnore);
            }
        }
    }
}
