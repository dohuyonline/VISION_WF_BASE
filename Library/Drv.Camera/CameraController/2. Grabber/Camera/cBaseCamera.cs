using System;
using System.Threading.Tasks;

namespace CameraController
{
    /// <summary>
    /// 컨트롤러 카메라의 베이스 클레스
    /// </summary>
    public class cBaseCamera
    {
        /// <summary>
        /// Occurs Camera Grab Event
        /// </summary>
        public event CameraGrabHandler GrabEvent;

        /// <summary>
        /// Parent Camera Control
        /// </summary>
        public IController Master { get; protected set; }

        /// <summary>
        /// Camera Name String
        /// </summary>
        public string CameraName { get; protected set; }

        /// <summary>
        /// Camera Control Key
        /// </summary>
        public int ID { get; protected set; }


        public bool WasInitiated { get; set; }

        protected void CameraGrabEvent(ICamera pSender, GrabEventArg e)
        {
            //GrabEvent?.Invoke(pSender, e);
            //GrabEvent?.BeginInvoke(pSender, e, null, null);
            Task.Run(() => GrabEvent?.Invoke(pSender, e)); 
        }
    }
}