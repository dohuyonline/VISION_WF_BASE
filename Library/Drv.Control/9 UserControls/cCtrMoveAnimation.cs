using System.ComponentModel;
using System.Text;
using System.Windows.Forms;

namespace Drv.Control
{
    public class cCtrMoveAnimation : Label
    {
        public enum eDir {None, Left, Right, Up, Down }

        public int TextCount{get; set; }

        public eDir Direction { get; set; }

        private int ArrowIndex = 0;


        public cCtrMoveAnimation(IContainer pContainer)
        {
            pContainer.Add(this);

        }


        public void UpdateAnimation()
        {
            if(Visible == false || Direction == eDir.None) 
            {
                ArrowIndex = -1;
                Text = "";
                return;
            }

            StringBuilder sb = new StringBuilder();

            if(ArrowIndex >= TextCount) ArrowIndex = -1;

            for (int i=0; i < TextCount; i++)
            {
                     if (Direction == eDir.Right) sb.Append((i == ArrowIndex) ? "▶" : "▷");
                else if (Direction == eDir.Down) sb.Append((i == ArrowIndex) ? "▼" : "▽");

                else if (Direction == eDir.Left) sb.Insert(0,(i == ArrowIndex) ? "◀" : "◁");
                else if (Direction == eDir.Up) sb.Insert(0,(i == ArrowIndex) ? "▲" : "△");

                if(i + 1 < TextCount)
                {
                    if (Direction == eDir.Right) sb.Append("  ");
                    else if (Direction == eDir.Down) sb.Append("\r\n");
                    else if (Direction == eDir.Left) sb.Insert(0, "  ");
                    else if (Direction == eDir.Up) sb.Insert(0, "\r\n");

                    //if (Direction == eDir.Right || Direction == eDir.Left) sb.Append("  ");
                    //else sb.Append("\r\n");
                }
            }

            //if (Direction == eDir.Right) sb.Append((i == ArrowIndex) ? "▶  " : "▷  ");
            //else if (Direction == eDir.Down) sb.Append((i == ArrowIndex) ? "▼\r\n" : "▽\r\n");

            //else if (Direction == eDir.Left) sb.Insert(0, (i == ArrowIndex) ? "◀  " : "◁  ");
           // if (Direction == eDir.Up) TextAlign = System.Drawing.ContentAlignment.TopCenter;
           // else if (Direction == eDir.Down) TextAlign = System.Drawing.ContentAlignment.TopCenter;
            ArrowIndex++;
           // TextCount = 7;
            Text = sb.ToString();

        }
    }
}
