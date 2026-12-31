using System.Windows.Forms;

namespace VisionBase
{
    public class cDataGridView : DataGridView
    {
        public bool StopPaint {get; set;}

        protected override void OnPaint(PaintEventArgs e)
        {
            if(StopPaint) return;
            base.OnPaint(e);
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            if(StopPaint) return;
            base.OnPaintBackground(pevent);
        }

        protected override void OnCellPainting(DataGridViewCellPaintingEventArgs e)
        {
            if(StopPaint) return;
            base.OnCellPainting(e);
        }
    }
}
