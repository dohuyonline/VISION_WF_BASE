using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TextToFlow
{
    [DesignTimeVisible(false)] 
    public partial class cCtrNodeIF: cCtrNodeBase
    {
        public enum eIfNode{None, One, Two }
        
        public eIfNode IfNode{get; set; }

        public cCtrNodeIF(string pText):base(pText)
        {
            InitializeComponent();
            IfNode = eIfNode.None;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
             base.OnPaint(e);

            if(IfNode == eIfNode.Two)
            {
                e.Graphics.DrawString("T", Font, Brushes.Green, new Point(0, Height - 10));
                e.Graphics.DrawString("F", Font, Brushes.Red, new Point(Width - 10, Height - 10));
            }
            else if(IfNode == eIfNode.One)
            {
               // e.Graphics.DrawString("T", Font, Brushes.Green, new Point(Width / 2, Height - 10));
            }
            else
            {
            }
           
        }

        protected override GraphicsPath CreatePath(Rectangle pRect)
        {
            GraphicsPath roundedRect = new GraphicsPath();
            Point[] pt = new Point[5];

            pt[0] = new Point(pRect.Location.X, pRect.Location.Y + pRect.Height / 2);
            pt[1] = new Point(pRect.Location.X + pRect.Width / 2, pRect.Location.Y);
            pt[2] = new Point(pRect.Right, pRect.Location.Y + pRect.Height / 2);
            pt[3] = new Point(pRect.Location.X + pRect.Width / 2, pRect.Bottom);
            pt[4] = new Point(pRect.Location.X, pRect.Location.Y + pRect.Height / 2);
            roundedRect.AddPolygon(pt);

            return roundedRect;
        }

    }
}
