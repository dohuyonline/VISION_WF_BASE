using System;
using System.Diagnostics;
using FlowChartPanel;
using VisionBase;
using SignalController;
using static IO.cActionProc;

namespace IO
{
    public class cActionItem
    {
        private readonly cFunction mFunOn;
        private readonly cFunction mFunOff;
        private readonly Stopwatch mWatch = new Stopwatch();

        public int      StepNumber    { get; private set; } = 0;
        public eState   State         { get; private set; }
        public string   Name          { get; private set; }

        public cActionItem(string pName, cFunction pFunOn, cFunction pFunOFF)
        {
            mFunOn  = pFunOn;
            mFunOff = pFunOFF;
            Name    = pName;
        }

        public cFlowItem GetCurrentItem(bool pOn)
        {
            return pOn ? mFunOn.Items[StepNumber] : mFunOff.Items[StepNumber];
        }
        public eState Run(bool pOn)
        {
            try
            {
                if (State == eState.INPUT_TIME_OUT_ERROR) return eState.INPUT_TIME_OUT_ERROR;
                if (mWatch.IsRunning == false) mWatch.Start();
                     

                eState runState = pOn? eState.RUN_ON : eState.RUN_OFF;

                bool isRunStateOnToOff = State == eState.RUN_ON   && runState == eState.RUN_OFF;
                bool isRunStateOffToOn = State == eState.RUN_OFF  && runState == eState.RUN_ON;
                bool isComplete        = State == eState.COMPLETE;

                if (isRunStateOnToOff || isRunStateOffToOn || isComplete)
                {

                    Reset();
                    return eState.IDLE;
                }

                cFlowItem item = pOn? mFunOn.Items[StepNumber] : mFunOff.Items[StepNumber];
                eState stepRunResult = Run(item);

                if (stepRunResult == eState.COMPLETE)
                {
                    mWatch.Stop();
                    mWatch.Reset();
                    mWatch.Start();
                    StepNumber++;
                    int  itemCount        = runState == eState.RUN_ON? mFunOn.Items.Count : mFunOff.Items.Count;
                    bool isActionComplete = StepNumber >= itemCount;

                    if (isActionComplete)
                    {
                        mWatch.Stop();
                        mWatch.Reset();
                        State = eState.COMPLETE;
                    }
                    else
                    {
                        State = pOn? eState.RUN_ON : eState.RUN_OFF;
                    }

                }
                else if(stepRunResult == eState.INPUT_TIME_OUT_ERROR)
                {
                    State = eState.INPUT_TIME_OUT_ERROR;
                }
                return State;

                
            }
            catch (Exception ex)
            {
                Debug.Assert(true, ex.Message, ex.StackTrace);
                return State;
            }
        }


        private eState Run(cFlowItem pItem)
        {
            if (pItem is cWait)
            {
                var delay = pItem as cWait;

                if (mWatch.ElapsedMilliseconds > delay.Time)
                {
                    pItem.ProcessingPercentage = 100;
                    pItem.SetLamp(cFlowItem.eLamp.Green);
                    return eState.COMPLETE;
                }
                else
                {
                    double elapsedMilliseconds = mWatch.ElapsedMilliseconds;
                    pItem.ProcessingPercentage = Convert.ToInt32((elapsedMilliseconds / delay.Time) * 100D);
                    pItem.SetLamp(cFlowItem.eLamp.Gray);
                    return eState.RUNNING;
                }
            }
            else if (pItem is cOutSignalDataItem)
            {
                var Out = pItem as cOutSignalDataItem;
                pItem.ProcessingPercentage = 100;
                pItem.SetLamp(cFlowItem.eLamp.Green);
                if(cIO.Instance[Out.BoardKey].OutGroup[Out.Group][Out.Key].Enable == false) return eState.COMPLETE; 
                if(cIO.Instance[Out.BoardKey].OutGroup[Out.Group][Out.Key].Set(Out.Value))
                {
                    pItem.SetLamp(cFlowItem.eLamp.Completed);
                    return eState.COMPLETE;
                }
                else
                {
                    return eState.RUNNING;
                }
            }
            else if (pItem is cInSignalDataItem)
            {
                var In = pItem as cInSignalDataItem;

                

                if (mWatch.ElapsedMilliseconds > In.CheckTimeout)
                {
                    mWatch.Stop();
                    pItem.ProcessingPercentage = 100;

                    if (cGlobal.IsSimulator)
                    {
                        pItem.SetLamp(cFlowItem.eLamp.Completed);
                        return eState.COMPLETE;
                    }
                    else
                    {
                        pItem.SetLamp(cFlowItem.eLamp.Red);
                      
                        return eState.INPUT_TIME_OUT_ERROR;
                    }

                }
                else
                {
                    double elapsedMilliseconds = mWatch.ElapsedMilliseconds;
                    pItem.ProcessingPercentage = Convert.ToInt32((elapsedMilliseconds / In.CheckTimeout) * 100D);
                   // Debug.WriteLine(pItem.ProcessingPercentage.ToString());

                    ISignal signal = cIO.Instance[In.BoardKey].InGroup[In.Group][In.Key];

                    In.CheckTimeout = 15000;// signal.Timeout;

                    bool inputValue = signal.Get();
                    bool result     = inputValue == In.CheckValue;

                    if (result)  pItem.SetLamp(cFlowItem.eLamp.Completed);

                    return  result? eState.COMPLETE: eState.RUNNING;
                }
            }
            else
            {
                throw new Exception("알수 없는 형식입니다.");
            }
        }

        public void Reset()
        {
            foreach(cFlowItem item in mFunOn .Items.ItemArray){item.ProcessingPercentage = 0; item.SetLamp(cFlowItem.eLamp.Gray); }
            foreach(cFlowItem item in mFunOff.Items.ItemArray){item.ProcessingPercentage = 0; item.SetLamp(cFlowItem.eLamp.Gray); }
            StepNumber = 0;
            State = eState.IDLE;
        }

        public cFunction GetFunctionOn()
        {
            return mFunOn;
        }
        public cFunction GetFunctionOff()
        {
            return mFunOff;
        }
    }
}
