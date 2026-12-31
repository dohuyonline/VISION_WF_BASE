namespace VisionBase
{
    public partial class cFrmScreenBase : cFrmBase
    {
        public cFrmScreenBase()
        {
            InitializeComponent();

            VisibleChanged += CFrmScreenBase_VisibleChanged;
        }

        private void CFrmScreenBase_VisibleChanged(object sender, System.EventArgs e)
        {

        }


    }
}
