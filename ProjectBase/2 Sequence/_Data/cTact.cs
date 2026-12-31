using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace VisionBase
{
    public class cTact
    {
        public enum eTactIndex
        {
            InWait,
            In,
            Inspection,
            OutWait,
            Out
        }

        private Stopwatch[] mWatch = new Stopwatch[5];

        public List<long> TimeList { get; private set; } = new List<long>();


        public cTact()
        {
            for (int i = 0; i < mWatch.Length; i++) mWatch[i] = new Stopwatch();
        }

        public void ResetStopWatch()
        {
            for (int i = 0; i < mWatch.Length; i++) ResetStopWatch(mWatch[i]);
        }

        private void ResetStopWatch(Stopwatch pWatch)
        {
            pWatch.Stop();
            pWatch.Reset();
        }

        private void StartStopWatch(Stopwatch pWatch)
        {
            ResetStopWatch(pWatch);
            pWatch.Start();
        }
        private void StopWatch(Stopwatch pWatch)
        {
            pWatch.Stop();
        }

        public void Start(eTactIndex pIdx) { StartStopWatch(mWatch[(int)pIdx]); }

        public void Stop()
        {
            for (int i = 0; i < mWatch.Length; i++) StopWatch(mWatch[i]);
        }
        public void Stop(eTactIndex pIdx) { StopWatch(mWatch[(int)pIdx]); }

        public long GetWatchTime_ms(eTactIndex pIdx) { return mWatch[(int)pIdx].ElapsedMilliseconds; }

        public double GetWatchTime_s(eTactIndex pIdx) { return mWatch[(int)pIdx].ElapsedMilliseconds / 1000D; }


        public double GetAverageTime_ms() { return TimeList.Count == 0? 0 :TimeList.Average(); }

        public double GetAverageTime_s() { return TimeList.Count == 0 ? 0 : TimeList.Average() / 1000D; }


        public bool IsRun(eTactIndex pIdx) { return mWatch[(int)pIdx].IsRunning; }

        public bool IsRecoded(eTactIndex pIdx) { return mWatch[(int)pIdx].IsRunning == false && mWatch[(int)pIdx].ElapsedMilliseconds > 0; }


        public bool IsStop(eTactIndex pIdx) { return mWatch[(int)pIdx].IsRunning == false; }
        public void UpdateTime()
        {
            try
            {
                if (mWatch.Any(p => p.ElapsedMilliseconds == 0)) return;
                TimeList.Add(mWatch.Sum(p => p.ElapsedMilliseconds));
                if (TimeList.Count > 30) TimeList.RemoveAt(0);
            }
            finally
            {
                ResetStopWatch();
            }
        }

        public void UpdateTimeExcept(eTactIndex pExcept)
        {
            try
            {
                long sumTime = 0;

                foreach (eTactIndex idx in Enum.GetValues(typeof(eTactIndex)))
                {
                    int i = (int)idx;

                    if (idx != pExcept)
                    {
                        if (mWatch[i].ElapsedMilliseconds == 0) return;
                        sumTime += mWatch[i].ElapsedMilliseconds;
                    }
                }

                TimeList.Add(sumTime);
                if (TimeList.Count > 30) TimeList.RemoveAt(0);
            }
            finally
            {
                ResetStopWatch();
            }
        }
    }
}
