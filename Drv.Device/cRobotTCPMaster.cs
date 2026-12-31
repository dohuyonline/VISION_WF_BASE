using System;
using System.Collections.Generic;
using System.Net;
using ProjectCommon;
using ProjectCommon.Points;

namespace Drv.Device
{
    public class cRobotTCPMaster
    {
        public event EventHandler<bool> DeviceConnectionChangedEvent;
        public event LogWriteEventHandler logWrite;

        private List<cRobotTCP> mRobotList = new List<cRobotTCP>();

        internal readonly bool Initialized;

        public void Add(bool pEnable, string pIp, int pPort, string pKey, string pFileFolderPath)
        {
            cRobotTCP rb = new cRobotTCP(pIp, pPort, pEnable, pKey, $"{pFileFolderPath}{pKey}_Position.xml");

            rb.DeviceConnectionChangedEvent += Rb_DeviceConnectionChangedEvent;
            rb.logWrite += Rb_logWrite;
            

            mRobotList.Add(rb);
        }
        public void Add(bool pEnable, IPEndPoint pEndpoint, string pKey, string pFileFolderPath)
        {
            if (pEndpoint == null) return;
            Add(pEnable, pEndpoint.Address.ToString(), pEndpoint.Port, pKey, pFileFolderPath);
        }

        private void Rb_logWrite(object pData, string pLog)
        {
            logWrite?.Invoke(pData, pLog);
        }

        private void Rb_DeviceConnectionChangedEvent(object sender, bool e)
        {
            DeviceConnectionChangedEvent?.Invoke(sender, e);
        }

        public sPoint4D[] GetRobotPosition(string pKey)
        {
            foreach (cRobotTCP rb in mRobotList)
            {
                if(rb.Name == pKey) return rb.RobotPosition;
            }

            return null;
        }
        public bool IsConnected(string pKey)
        {
            foreach (cRobotTCP rb in mRobotList) if (rb.Name == pKey) return rb.ConnectionCount>0;

            return false;
        }

        public void Update()
        {
            
        }

        public void Dispose()
        {
            foreach (cRobotTCP rb in mRobotList) rb.Dispose();
        }
    }
}
