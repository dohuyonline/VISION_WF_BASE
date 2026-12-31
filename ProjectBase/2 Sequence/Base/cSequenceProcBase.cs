using System;
using System.Collections.Generic;
using System.Threading;
using Drv.Log;
using VisionBase;

namespace Sequence
{
    public class cSequenceProcBase
    {
       public delegate void ChangedRunStateHandler(eRunState pOld, eRunState pNew);
        public event ChangedRunStateHandler ChangedRunStateEvent;
        protected List<ISequence> mSeqList = new List<ISequence>();

        protected Thread mMainThread = null;
        protected Thread mMonitorThread = null;

        public bool IsDisposed { get; protected set; }

        private eRunState mRunState = eRunState.Stop;
        public eRunState RunState
        {
            get
            {
                return mRunState;
            }
            protected set
            {
                if(mRunState != value)
                {
                    eRunState oldState = mRunState;
                     mRunState = value;

                    ChangedRunStateEvent?.Invoke(oldState, mRunState);
                   
                }
            }


        }


        public virtual bool Initialize()
        {
             mMainThread = new Thread(RunMehtod)
             {
                 IsBackground = true, 
                 Name = "cSequenceProcBase.RunMehtod"
             };
             mMainThread.Start();

             mMonitorThread = new Thread(RunMonitor)
             {
                 IsBackground = true,
                 Name = "cSequenceProcBase.RunMonitor"
             };

             mMonitorThread.Start();
            return true;
        }


        public void RunMehtod()
        {
            while (IsDisposed == false)
            {

                try
                {
                    AutoRun();
                }
                catch (Exception ex)
                {
                    cLog.Instance.Write(eLogKind.EXCEPTION, ex);
                }

                Thread.Sleep(1);
            }
        }

        public void RunMonitor()
        {
            while (IsDisposed == false)
            {
                try
                {
                    Monitoring();
                }
                catch (Exception ex)
                {
                    cLog.Instance.Write(eLogKind.EXCEPTION, ex);
                }

                Thread.Sleep(100);
            }
        }

        public virtual void AutoRun()
        {

        }

        public virtual void Monitoring()
        {

        }
    }
}
