using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Drv.Net
{
    public delegate void ChangeConnedtedHandler(object pSender, bool pIsConnected);
    public delegate void CommunicationEventHandler(object pSender, byte[] pData);
    public delegate void ExceptionEventHandler(object pSender, Exception ex);
}
