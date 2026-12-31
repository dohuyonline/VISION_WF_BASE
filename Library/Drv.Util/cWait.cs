using System;
using System.Threading;

namespace Drv.Util
{
    public class cWait
    {
        public static bool Application(Func<bool> pWhileCondition,int pTimeout,Func<bool> pInterupt = null)
        {
            DateTime startTime = DateTime.Now;
            while (pWhileCondition())
            {
                //System.Windows.Forms.Application.DoEvents();
                Thread.Sleep(1);

                if (pInterupt!= null)
                {
                    if (pInterupt() == true)
                        return false;
                }
                if ((DateTime.Now - startTime).TotalMilliseconds > pTimeout) return false;
            }
            return true;
        }
    }
}
