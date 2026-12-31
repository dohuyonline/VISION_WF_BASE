using System;
using System.Windows.Forms;

namespace VisionBase
{
    public partial class cFrmEcm : cFrmScreenBase
    {
        public cFrmEcm()
        {
            InitializeComponent();

        }

        private void cFrmEcm_Load(object sender, System.EventArgs e)
        {
            Func<Label> CreatLabel = () =>
            {
                Label lb = new Label
                {
                    BackColor = System.Drawing.Color.White,
                    BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle,
                    Dock = System.Windows.Forms.DockStyle.Fill,
                    Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0),
                    Margin = new System.Windows.Forms.Padding(1, 0, 1, 0),
                    TabIndex = 615,
                    Text = "0",
                    TextAlign = System.Drawing.ContentAlignment.MiddleCenter
                };

                return lb;
            };

        }
    }
}
