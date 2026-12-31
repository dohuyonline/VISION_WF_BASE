using System;
using System.Windows.Forms;

namespace VisionBase
{
    public partial class cCtrRecentLogViewer : Drv.Control.cThemedUserControl
    {
        public cCtrRecentLogViewer()
        {
            InitializeComponent();

            Reset();
        }

        
        private void ctrRecentLogViewer_BackColorChanged(object sender, EventArgs e)
        {
            listViewLog.BackColor = BackColor;
        }

        private void listViewLog_ColumnWidthChanging(object sender, ColumnWidthChangingEventArgs e)
        {
            if(e.ColumnIndex == 0) e.Cancel = true;
            else
            {
               if(e.NewWidth < 100) e.NewWidth = 100;


            }
        }

        public void Reset()
        {
            foreach (ColumnHeader col in listViewLog.Columns)
            {
                if (col.Equals(colDateTime)) col.Width = 180;
                else col.Width = 100;
            }
        }
    }
}
