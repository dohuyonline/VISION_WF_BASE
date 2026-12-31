using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace TextToFlow
{
    [DesignTimeVisible(false)] 
    public partial class cCtrNodeStart: cCtrNodeBase
    {

        public cCtrNodeStart(string pText):base(pText)
        {
            InitializeComponent();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
             base.OnPaint(e);
        }

        protected override GraphicsPath CreatePath(Rectangle prect)
        {
            int cornerRadius = prect.Height/2;
            GraphicsPath roundedRect = new GraphicsPath();
            roundedRect.AddArc(prect.X, prect.Y, cornerRadius * 2, cornerRadius * 2, 180, 90);
            roundedRect.AddLine(prect.X + cornerRadius, prect.Y, prect.Right - cornerRadius * 2, prect.Y);
            roundedRect.AddArc(prect.X + prect.Width - cornerRadius * 2, prect.Y, cornerRadius * 2, cornerRadius * 2, 270, 90);
            roundedRect.AddArc(prect.X + prect.Width - cornerRadius * 2, prect.Y + prect.Height - cornerRadius * 2, cornerRadius * 2, cornerRadius * 2, 0, 90);
            roundedRect.AddLine(prect.Right - cornerRadius * 2, prect.Bottom, prect.X + cornerRadius * 2, prect.Bottom);
            roundedRect.AddArc(prect.X, prect.Bottom - cornerRadius * 2, cornerRadius * 2, cornerRadius * 2, 90, 90);
            roundedRect.CloseFigure();
            return roundedRect;
        }

    }
}
