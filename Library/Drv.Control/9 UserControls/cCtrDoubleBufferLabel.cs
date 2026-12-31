using System.Windows.Forms;


namespace Drv.Control
{
    /// <summary>
    ///     더블버퍼링을 지원하는 패널
    /// </summary>
    public class cCtrDoubleBufferLabel : Label
    {
        public cCtrDoubleBufferLabel()
        {
            SetStyle(ControlStyles.DoubleBuffer | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint,
                true);

            UpdateStyles();
        }
    }
}