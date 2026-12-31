
using System;
using System.Collections.Generic;
using System.IO.Ports;

using ProjectCommon;

namespace Drv.Device
{
    public class cTempSmokeMaster
    {
        public event EventHandler<bool> DeviceConnectionChangedEvent;
        public event LogWriteEventHandler logWrite;
        private List< cTempSmokeTSDV50> mTsdV50 = new List<cTempSmokeTSDV50>();

        #region < Constructor >
        public cTempSmokeMaster()
        {

        }

        #endregion

        //public void Add(bool pEnable, string pPortName, string[] Keys, int[] pId)
        //{
        //    cTempSkmokTSDV50 tsd = new cTempSkmokTSDV50(pPortName, Keys, pId);
        //    if(pEnable) tsd.Open(pPortName, 115200, 8, Parity.None, StopBits.One);
        //    tsd.Enable = pEnable;

        //    tsd.DeviceConnectionChangedEvent += Tsd_DeviceConnectionChangedEvent;
        //    tsd.logWrite += Tsd_logWrite;

        //    mTsdV50.Add(tsd);
        //}
        public void Add(bool pEnable, SerialPort pPort, string[] Keys, int[] pId)
        {
            if (pPort == null) return;
            cTempSmokeTSDV50 tsd = new cTempSmokeTSDV50(pPort.PortName, Keys, pId);

            if (pEnable) tsd.Open(pPort);
            tsd.Enable = pEnable;
            tsd.DeviceConnectionChangedEvent += Tsd_DeviceConnectionChangedEvent;
            tsd.logWrite += Tsd_logWrite;

            mTsdV50.Add(tsd);
        }
        private void Tsd_logWrite(object pData, string pLog)
        {
            logWrite?.Invoke(pData, pLog);
        }

        private void Tsd_DeviceConnectionChangedEvent(object sender, bool e)
        {
            DeviceConnectionChangedEvent?.Invoke(sender, e);
        }

        public void Update()
        {
            for(int i=0; i< mTsdV50.Count; i++) mTsdV50[i].Update();
        }

        public cTempSmokeTSDV50.cTsdResult GetTSDResult(string pKey)
        {
            for (int i = 0; i < mTsdV50.Count; i++)
            {
                if(mTsdV50[i].ContainsKey(pKey)) return mTsdV50[i].GetCurrentState(pKey);
            }
            return null;
        }
        public bool IsConnected(string pKey)
        {
            for (int i = 0; i < mTsdV50.Count; i++)
            {
                if (mTsdV50[i].ContainsKey(pKey)) return mTsdV50[i].IsDeviceConnected;
            }
            return false;
        }
        public void Dispose()
        {
            foreach (cTempSmokeTSDV50 tsd in mTsdV50) tsd.Dispose();
        }
    }
}
