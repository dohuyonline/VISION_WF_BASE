using System;
using ProjectCommon;

namespace Drv.Device
{
    internal interface IDevice
    {
        bool Enable { get; set; }

        bool Initialized { get; }

        event EventHandler<bool> DeviceConnectionChangedEvent;
        event LogWriteEventHandler logWrite;
    }


}
