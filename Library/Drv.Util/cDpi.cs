using System.Runtime.InteropServices;

namespace Drv.Util
{
    public static class cDpi
    {
        [DllImport("Shcore.Dll")]
        public static extern int SetProcessDpiAwareness(int pProcessDpiAwareness);
    }
}
