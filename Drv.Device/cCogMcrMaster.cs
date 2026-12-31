using System;
using System.Collections.Generic;
using System.Net;
using ProjectCommon;
using static Drv.Device.cCogMcr;

namespace Drv.Device
{
    public class cCogMcrMaster
    {
        public event EventHandler<bool> DeviceConnectionChangedEvent;
        public event LogWriteEventHandler logWrite;
        private List<cCogMcr> mMcrList = new List<cCogMcr>();

        internal readonly bool Initialized;

        public void Add(bool pEnable, string pIp, int pPort, string pKey)
        {
            cCogMcr mcr = new cCogMcr();
            mcr.SetAddress(pIp, pPort);

            if (pEnable) mcr.Connect();
            mcr.Enable = pEnable;
            mcr.Name = pKey;

            mcr.DeviceConnectionChangedEvent += Mcr_DeviceConnectionChangedEvent;
            mcr.logWrite += Mcr_logWrite;
            mMcrList.Add(mcr);
        }

        private void Mcr_logWrite(object pData, string pLog)
        {
            logWrite?.Invoke(pData, pLog);
        }
        public void Add(bool pEnable, IPEndPoint pEndpoint, string pKey)
        {
            if (pEndpoint == null) return;
            Add(pEnable, pEndpoint.Address.ToString(), pEndpoint.Port, pKey);
        }
        private void Mcr_DeviceConnectionChangedEvent(object sender, bool e)
        {
            DeviceConnectionChangedEvent?.Invoke(sender, e);
        }

        public void SetTrigger(string pKey, ReceiveMethod pReceiveMethod)
        {
            foreach (cCogMcr mcr in mMcrList)
            {
                if(mcr.Name == pKey)
                {
                    mcr.SetTrigger(pReceiveMethod);
                }
            }
        }


        public void Update()
        {
            
        }
        public void Dispose()
        {
            foreach(var mcr in mMcrList)
            {
                mcr?.Dispose();
            }
        }
        public bool IsConnected(string pKey)
        {
            foreach (cCogMcr mcr in mMcrList) if (mcr.Name == pKey) return mcr.IsConnected;

            return false;
        }
    }
}
