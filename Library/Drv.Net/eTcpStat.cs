using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Drv.Net
{
    public enum eTcpStat
    {
        Timeout = -5,
        Nak = -4,
        NoSend = -3,
        NoRecv = -2,
        OffLine = -1,
        NoCon = 0,
        Ok = 1,
        Sended = 2

    }
}
