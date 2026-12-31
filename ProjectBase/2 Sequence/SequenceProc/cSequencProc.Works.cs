using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using Cognex.VisionPro;
using Drv.OpenCv;
using Drv.Util;
using ImageDisplayPlus;
using IO;
using IO.UserDefine.Address;
using MotionController;
using SignalController;
using VisionBase._Comunication_CTR;
//using static VisionBase._Comunication_CTR.cCTRComMessages.ToControl;

namespace VisionBase
{
    public partial class cSequenceProc
    {
        public void SendToControl(cCTRComBase pMsg)
        {
            CtrCom.SendMessage(pMsg);
        }
        private void CtrCom_MessageReceiveEvent(object sender, cCTRComBase pMsg)
        {
            VisionReceiveEvent?.Invoke(this, pMsg);
        }
    }
}
