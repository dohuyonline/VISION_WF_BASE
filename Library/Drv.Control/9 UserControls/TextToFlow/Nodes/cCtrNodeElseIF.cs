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
    public partial class cCtrNodeElseIF: cCtrNodeIF
    {

        public cCtrNodeElseIF(string pText):base(pText)
        {
            InitializeComponent();
            
            IfNode = eIfNode.One;

        }
      
    }
}
