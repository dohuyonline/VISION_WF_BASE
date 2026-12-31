using System;
using System.Drawing;
using System.Windows.Forms;
using VisionBase.Properties;
using Sequence;

namespace VisionBase
{
    public partial class cCtrSequenceState : Drv.Control.cThemedUserControl
    {
        public event EventHandler SelectEvent = null;

        private bool mIsSelected = false;

        public bool IsSelected
        {
            get
            {
                return mIsSelected;
            }
            set
            {
                
                if(mIsSelected != value)
                {
                    
                    mIsSelected = value;
                    //if(Sequence.Level > 0) mIsSelected = false;
                    Drv.Control.cControlTheme.SetSelected(this, mIsSelected, true);
                    
                    if(Sequence.Level == 0) lbSeqName.Image = mIsSelected? Resources.Favourite_20:null;
                    SelectEvent?.Invoke(this, new EventArgs());
                }
            }
        }

        public ISequence Sequence {get; private set;}
        
        public ISequence ParentSequence {get; private set;}

        public cCtrSequenceState()
        {
            InitializeComponent();
        }

        public cCtrSequenceState(ISequence pSeq, ISequence pParentSeq = null )
        {
            InitializeComponent();
            Sequence = pSeq;
            ParentSequence = pParentSeq;
            int offset =  pSeq.Level * 15;
            lbSeqName.Width -= offset;
            lbSeqName.Left = offset;
        }

        public void UpdateState()
        {
            if(Sequence == null) return;
            string seqState = Sequence.GetNowStepLog();

            string[] str = seqState.Split('\t');

            lbSeqName       .Text = string.Format("      {0}", str[0]);
            lbSeqRunState   .Text = str[1];
            lbSeqStayTime   .Text = str[2].Insert(str[2].Length - 3,".");
            lbSeqOldStepName.Text = str[3];
            lbSeqStepName   .Text = str[4];
        }

        private void lbAxisKey_Click(object sender, System.EventArgs e)
        {
            IsSelected = !IsSelected;
        }

    }
}
