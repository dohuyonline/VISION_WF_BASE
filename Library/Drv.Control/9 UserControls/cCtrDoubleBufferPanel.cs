using System.Windows.Forms;


namespace Drv.Control
{
    /// <summary>
    ///     더블버퍼링을 지원하는 패널
    /// </summary>
    public class cCtrDoubleBufferPanel : Panel
    {
        public cCtrDoubleBufferPanel()
        {
            SetStyle(ControlStyles.DoubleBuffer | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.CacheText,
                true);

            //SetStyle(ControlStyles.AllPaintingInWmPaint
            //    | ControlStyles.OptimizedDoubleBuffer | ControlStyles.CacheText,
            //    true);

            UpdateStyles();
        }

        public void SetDoubleBuffer(bool pIsOn)
        {
            if (pIsOn)
            {
                SetStyle(ControlStyles.DoubleBuffer | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.CacheText,
                true);
            }
            else
            {
                SetStyle(ControlStyles.DoubleBuffer | ControlStyles.UserPaint, true);
            }

        }
        //protected override void OnCreateControl()
        //{
        //    base.OnCreateControl();
        //    this.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.CacheText | ControlStyles., true);
        //}

        //protected override CreateParams CreateParams
        //{
        //    get
        //    {
        //        CreateParams cp = base.CreateParams;
        //        cp.ExStyle |= 0x02000000;
        //        return cp;
        //    }
        //}

    }
}