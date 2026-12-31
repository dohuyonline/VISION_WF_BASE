using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;


namespace Drv.Control
{
    public sealed class cCtrWatchLabel : Label
    {
        private readonly Timer mTimer = new Timer();

        private Container mComponents;

        public bool EnableTick { get { return mTimer.Enabled; } set { mTimer.Enabled = value; } }

        public cCtrWatchLabel(IContainer pContainer)
        {
            pContainer.Add(this);
            InitializeComponent();

            AutoSize         = false;
            mTimer.Interval  = 1000;
            mTimer.Tick     += Timer_Tick;

            if (DesignMode) mTimer.Enabled = false;
            Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        public cCtrWatchLabel()
        {
            InitializeComponent();
            AutoSize         = false;
            mTimer.Interval  = 1000;
            mTimer.Tick     += Timer_Tick;

            if (DesignMode) mTimer.Enabled = false;
            Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            
        }

        public void StartTick() { mTimer.Start(); }

        private void Timer_Tick(object pSender, EventArgs p)
        {
            if(DesignMode) return;
            Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        /// <summary>
        ///     Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool pDisposing)
        {
            if (pDisposing) if (mComponents != null) mComponents.Dispose();
            base.Dispose(pDisposing);
        }

        #region Component Designer generated code

        /// <summary>
        ///     Required method for Designer support - do not modify
        ///     the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            mComponents = new System.ComponentModel.Container();
            ForeColor = Color.LightSkyBlue;
        }

        #endregion
    }
}