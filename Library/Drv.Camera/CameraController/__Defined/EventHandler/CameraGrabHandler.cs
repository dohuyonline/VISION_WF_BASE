using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace CameraController
{
    public class GrabEventArg
    {
        /// <summary>
        /// Camera Width
        /// </summary>
        public int Width { get; set; }

        /// <summary>
        /// Camera Height
        /// </summary>
        public int Height { get; set; }

        /// <summary>
        /// Camera PixelFormat
        /// </summary>
        public string PixelFormat { get; set; }

        /// <summary>
        /// Camera Image Pointer
        /// </summary>
        public byte[] Image { get; set; }

        ~GrabEventArg()
        {
            Dispose();
        }
        public void Dispose()
        {
            Image = null;
            Task.Run(() => GC.Collect()); //MemoryFree
        }
    }

    public delegate void CameraGrabHandler(ICamera pSender, GrabEventArg e);
}