using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TextToFlow
{
    [DesignTimeVisible(false)] 
    public partial class cCtrNodeText: cCtrNodeBase
    {
        public cCtrNodeText(string pText):base(pText)
        {
            InitializeComponent();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
           
            base.OnPaint(e);
        }

    }
}
