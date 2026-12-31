using System.Drawing;
using System.Windows.Forms;


namespace Drv.Util
{
    public class cCtr
    {
        // public delegate bool IsIgnore(System.Windows.Forms.Control pSender);

        public static void SetBorderStyleClickEvent(System.Windows.Forms.Label pLb, BorderStyle pNomarl, BorderStyle pClick)
        {
            pLb.MouseDown += delegate
            {
                SetLabelBorderStyle(pLb, pClick);
            };

            pLb.MouseUp += delegate
            {
                SetLabelBorderStyle(pLb, pNomarl);
            };
        }

        public static void SetLabelBorderStyle(Label label, BorderStyle style)
        {
            var rounded = label as Drv.Control.cCtrShadowLabel;
            if (rounded != null) rounded.BorderStyle = style;
            else label.BorderStyle = style;
        }

        public static void SetMouseOverEvent(System.Windows.Forms.Control pCtr, Color pOriginColor, Color pMouseOverColor)
        {
            pCtr.MouseEnter += delegate
            {
                pCtr.BackColor = pMouseOverColor;
            };
            pCtr.MouseHover += delegate
            {
                pCtr.BackColor = pMouseOverColor;
            };
            pCtr.MouseLeave += delegate
            {
                pCtr.BackColor = pOriginColor;
            };
        }

    }
}
