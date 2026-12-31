using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Drv.Control
{
    public partial class cPopupEfectMessage :Drv.Control.cThemedPopupForm
    {
        #region < Static Fields >
        private static readonly object          mMessageLock = new object();
        private static readonly List<string>    mMessages    = new List<string>();
        private static cPopupEfectMessage        mMsgForm     = null;
        private static System.Threading.Thread  mFormThread  = null;
        private static bool isShow = false;
        private static System.Threading. SemaphoreSlim messageLockSermaphore = new System.Threading. SemaphoreSlim(1,1);
        #endregion

        #region < Fields >
        private bool    mFlashingBit   = false;
        private int     mMsgIdx        = 0;
        private int     mTickCount     = 0;
        private Timer   mTimerUpdate   = new Timer(); 
        #endregion

        #region < Constructors >
        public cPopupEfectMessage()
        {
            InitializeComponent();
        } 
        #endregion

        #region < Events >
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (Visible == false) return;
            if (mMsgForm == null) return;

            if (chbActive.Checked)
            {
                Activate();
                BringToFront();
            }
            mFlashingBit = !mFlashingBit;

            BackColor = mFlashingBit ? cControlTheme.Current.BackGround : cControlTheme.Current.Warning;

            string[] msgArray = mMessages.ToArray();
            

            if (msgArray.Length == 0)
            {
            
                return;
            }


            if (++mTickCount == 5)
            {
                mTickCount = 0;
                if (mMsgIdx++ >= msgArray.Length) mMsgIdx = 0;
            }
            if (mMsgIdx >= msgArray.Length) mMsgIdx = 0;
            if (msgArray.Length >= mMsgIdx)
            {
                lock (mMessageLock)
                {
                    try
                    {
                        lbMessage.Text = msgArray[mMsgIdx];
                    }
                    catch { }
                }
            }
            else
            {
                mMsgIdx = 0;
            }

           // BringToFront();
        }

        private void PopupEfectMessage_Load(object sender, EventArgs e)
        {

        }

        private void PopupEfectMessage_VisibleChanged(object sender, EventArgs e)
        {
            if (Visible)
            {
                mTimerUpdate = new Timer
                {
                    Interval = 1000
                };
                mTimerUpdate.Tick += timer1_Tick;
                mTimerUpdate.Start();
            }
            else
            {
                lbMessage.Text = "";
                mTimerUpdate.Dispose();
            }
        } 
        #endregion

        #region < Methods >
        public static void delete()
        {
            
            try
            {
                mMessages.Clear();

                mMsgForm?.Close();
                mMsgForm?.Dispose();
                mMsgForm = null;
            }
            finally { }
        }
        public static void CheckInit()
        {
            
            try
            {
                if (mFormThread == null || mMsgForm == null)
                {
                    mFormThread = new System.Threading.Thread(delegate ()
                    {
                        mMsgForm = new cPopupEfectMessage();
                        mMsgForm.ShowDialog();
                        //isShow = false;
                        //while (mMsgForm != null)
                        //{
                        //    mMsgForm.Visible = isShow;
                        //    System.Threading.Thread.Sleep(500);
                        //}
                        //mFormThread = null;
                    })
                    {
                        IsBackground = true,
                        Name = "PopupEfectMessage"
                    };
                    mFormThread.Start();
                }

                while (mMsgForm == null) System.Threading.Thread.Sleep(100);
            }
            finally { }
        }

        public static void AddMessage(string pMsg)
        {

            messageLockSermaphore.Wait();
            try
            {

                CheckInit();

                   if (mMessages.Any(p => p == pMsg) == false)
                   {
                       // lock (mMessageLock)
                       {
                           mMessages.Add(pMsg);
                           System.Diagnostics.Debug.WriteLine(string.Format("AddMessage: {0}", pMsg));
                       }
                   }

                isShow = true;
            }
            finally { messageLockSermaphore.Release(); }

        }

        public static void ClearMessage()
        {
                messageLockSermaphore.Wait();
            try
            {
                if (mMsgForm == null) return;
                CheckInit();

                if (mMsgForm.InvokeRequired) mMsgForm.Invoke(new MethodInvoker(delegate { delete(); }));
                else delete();

            }
            finally { messageLockSermaphore.Release(); }
        }

        public static void ChangeMessage(string pOldMsg,string pNewMsg)
        {
            if (mMessages.Any(p => p == pNewMsg) == false)
            {
                AddMessage(pNewMsg);
                ClearMessage(pOldMsg);
            }
        }

        public static void ClearMessage(string pMsg)
        {
            try
            {
                 messageLockSermaphore.Wait();
                if (mMsgForm == null) return;
                CheckInit();

                if (mMsgForm.InvokeRequired) mMsgForm.Invoke(new MethodInvoker(delegate
                {
                    if (mMessages.Any(p => p == pMsg) == true) mMessages.Remove(pMsg); if (mMessages.Count == 0) { delete(); }
                }));
                else
                {
                    if (mMessages.Any(p => p == pMsg) == true) mMessages.Remove(pMsg);
                    if (mMessages.Count == 0) { delete(); }
                }
            }
            finally { messageLockSermaphore.Release(); }
        
        }

        public static int GetMessageCount()
        {
            return mMessages.Count;
        } 
        #endregion

    }
}
