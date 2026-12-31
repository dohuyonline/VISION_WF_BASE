using System;
using System.Collections.Generic;
using System.IO.Ports;
using ProjectCommon;
using static Drv.Device.cEFU;

namespace Drv.Device
{
    public class cEFUMaster
    {
        public event EventHandler<bool> DeviceConnectionChangedEvent;
        public event LogWriteEventHandler logWrite;

        private List<cEFU> mEfuList = new List<cEFU>();

        public enum eKeys { MAIN_LEFT, MAIN_RIGHT }

        internal readonly bool Initialized;

        //public void Add(bool pEnable, string pPortName, int pBaudRate, int pDataBits, Parity pParity, StopBits pStopBits, string[] Keys, int[] pId)
        //{
        //    cEFU efu = new cEFU(pPortName, Keys, pId);
        //    if (pEnable) efu.Open(pPortName, pBaudRate, pDataBits, pParity, pStopBits);
        //    efu.Enable = pEnable;

        //    efu.DeviceConnectionChangedEvent += Efu_DeviceConnectionChangedEvent;
        //    efu.logWrite += Efu_logWrite;

        //    mEfuList.Add(efu);
        //}

        public void Add(bool pEnable, SerialPort pPort, string[] Keys, int[] pId)
        {
            if(pPort == null) return;
            cEFU efu = new cEFU(pPort.PortName, Keys, pId);

            if (pEnable) efu.Open(pPort);
            efu.Enable = pEnable;
            efu.DeviceConnectionChangedEvent += Efu_DeviceConnectionChangedEvent;
            efu.logWrite += Efu_logWrite;

            mEfuList.Add(efu);
        }

        private void Efu_logWrite(object pData, string pLog)
        {
            logWrite?.Invoke(pData, pLog);
        }

        private void Efu_DeviceConnectionChangedEvent(object sender, bool e)
        {
            DeviceConnectionChangedEvent?.Invoke(sender, e);
        }

        internal bool GetState(string pKey)
        {
            foreach (cEFU efu in mEfuList)
            {
                if (efu.ContainsKey(pKey))
                {
                    cEfuResult result = efu.GetCurrentState(pKey);
                    return result.DataPV < 100;//== result.SettingValue;
                }
            }
            return false;
        }

        internal byte GetSpeed(string pKey)
        {
            foreach (cEFU efu in mEfuList)
            {
                if (efu.ContainsKey(pKey))
                {
                    cEfuResult result = efu.GetCurrentState(pKey);
                    return result.DataPV;
                }
            }
            return 0;
        }


        internal void SetSpeed(string pKey, byte pValue)
        {
            foreach (cEFU efu in mEfuList)
            {
                if (efu.ContainsKey(pKey))
                {
                    efu.SetSpeed(pKey, pValue);
                }
            }
        }

        public void Update()
        {
            foreach (cEFU efu in mEfuList) efu.Update();
        }

        internal void Dispose()
        {
            foreach (cEFU efu in mEfuList) efu.Dispose();
        }
    }
}
