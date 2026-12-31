using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using ProjectCommon;

namespace Drv.Device
{
    public class cAccuraMaster
    {
        public event EventHandler<bool> DeviceConnectionChangedEvent;
        public event LogWriteEventHandler logWrite;

        private List<cAccura> mAccuraList = new List<cAccura>();

        internal readonly bool Initialized;

        public void Add(bool pEnable, string pIp, int pPort, string pKey)
        {
            cAccura accura = new cAccura();
            accura.Name = pKey;
            if (pEnable) _ = accura.Connect(pIp, pPort);
            accura.Enable = pEnable;

            accura.DeviceConnectionChangedEvent += Accura_DeviceConnectionChangedEvent;
            accura.logWrite += Accura_logWrite;
            mAccuraList.Add(accura);
        }
        public void Add(bool pEnable, IPEndPoint pEndpoint, string pKey)
        {
            if (pEndpoint == null) return;
            Add(pEnable, pEndpoint.Address.ToString(), pEndpoint.Port, pKey);
        }
        private void Accura_logWrite(object pData, string pLog)
        {
            logWrite?.Invoke(pData, pLog);
        }

        private void Accura_DeviceConnectionChangedEvent(object sender, bool e)
        {
            DeviceConnectionChangedEvent?.Invoke(sender, e);
        }

        internal double GetValue(string pKey, cAccura.eItem pItem  )
        {
            cAccura accura = mAccuraList.FirstOrDefault(p => p.Name == pKey);
            if (accura != null) return accura.GetValue(pItem);
            else return 0;
        }
        internal bool IsConnected(string pKey)
        {
            cAccura accura = mAccuraList.FirstOrDefault(p => p.Name == pKey);
            if (accura != null) return accura.IsConnected;
            else return false;
        }

        public void Update()
        {
            foreach(cAccura a in mAccuraList) a.Update();
        }

        internal void Dispose()
        {
            foreach (cAccura a in mAccuraList) a.Dispose();
        }
    }
}
