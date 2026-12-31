using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Drv.Util
{
#pragma warning disable IDE1006 // 명명 스타일
    public class cUser32
    {

        private const int WM_SETREDRAW = 11;

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
        public static extern bool IsDebuggerPresent();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, Int32 wMsg, bool wParam, Int32 lParam);

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, Int32 wMsg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, Int32 wMsg, Int32 wParam, Int32 lParam);


        [DllImport("user32.dll")]
        public static extern int ReleaseCapture();
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern short GetKeyState(int keyCode);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int GetAsyncKeyState(int vKey);

        public static void SuspendDrawing(Control parent)
        {
            SendMessage(parent.Handle, WM_SETREDRAW, false, 0);
        }

        public static void ResumeDrawing(Control parent)
        {
            SendMessage(parent.Handle, WM_SETREDRAW, true, 0);
        }
        [StructLayoutAttribute(LayoutKind.Sequential)]
        public struct SYSTEMTIME
        {
            public ushort wYear;
            public ushort wMonth;
            public ushort wDayOfWeek;
            public ushort wDay;
            public ushort wHour;
            public ushort wMinute;
            public ushort wSecond;
            public ushort wMilisecond;
        }

        [DllImport("kernel32.dll")]
        public static extern bool SetLocalTime(ref SYSTEMTIME pTime);
        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern uint SetSystemTime(ref SYSTEMTIME pTime);

        public static bool SetLoaclTime(DateTime pTime)
        {
            bool ret = false;
            SYSTEMTIME sysTime = new SYSTEMTIME()
            {
                wYear = Convert.ToUInt16(pTime.Year),
                wMonth = Convert.ToUInt16(pTime.Month),
                //wDayOfWeek = Convert.ToUInt16(pTime.DayOfWeek),
                wDay = Convert.ToUInt16(pTime.Day),
                wHour = Convert.ToUInt16(pTime.Hour),
                wMinute = Convert.ToUInt16(pTime.Minute),
                wSecond = Convert.ToUInt16(pTime.Second),
                // wMilisecond = Convert.ToUInt16(pTime.Millisecond),
            };
            ret = SetLocalTime(ref sysTime);
            return ret;
        }

        public static bool SetSystemTime(DateTime pTime)
        {
           uint ret = 0;
            SYSTEMTIME sysTime = new SYSTEMTIME()
            {
                wYear = Convert.ToUInt16(pTime.Year),
                wMonth = Convert.ToUInt16(pTime.Month),
                //wDayOfWeek = Convert.ToUInt16(pTime.DayOfWeek),
                wDay = Convert.ToUInt16(pTime.Day),
                wHour = Convert.ToUInt16(pTime.Hour),
                wMinute = Convert.ToUInt16(pTime.Minute),
                wSecond = Convert.ToUInt16(pTime.Second),
               // wMilisecond = Convert.ToUInt16(pTime.Millisecond),
            };
            ret = SetSystemTime(ref sysTime); 
            return ret == 0;
        }
    }
    #pragma warning restore IDE1006 // 명명 스타일
}
