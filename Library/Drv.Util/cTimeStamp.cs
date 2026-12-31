using System.Runtime.InteropServices;

namespace Drv.Util
{
    public class cTimeStamp
    {
        [DllImport("Kernel32.dll")]
        private static         extern short QueryPerformanceCounter(ref long x);
        [DllImport("Kernel32.dll")]
        private static         extern short QueryPerformanceFrequency(ref long x);

        public static double GetTimeSecond()
        {
            long lCount = 0;
            long lFreq = 0;

            QueryPerformanceCounter(ref lCount);
            QueryPerformanceFrequency(ref lFreq);

            return ((lCount / (double)lFreq));
        }

        public static double GetTimeMillisecond()
        {
            return GetTimeSecond() * 1000.0;
        }

        public static double GetTimeNanosecond()
        {
            return GetTimeSecond() * 1000000.0;
        }
    }
}
