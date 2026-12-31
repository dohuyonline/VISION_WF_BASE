using System;
using System.Linq;
using Drv.Net;
using Drv.Util;
using ProjectCommon;
using ProjectCommon.Points;

namespace Drv.Device
{
    public class cRobotTCP : cTcpServerBase
    {
        public event EventHandler<bool> DeviceConnectionChangedEvent;
        public event LogWriteEventHandler logWrite;
        public string Name { get; set; }

        public readonly string FilePath ; 

        public bool Enable { get { return IsEnable; } set { IsEnable = value; } }

        public bool Initialized { get; private set; }

        public sPoint4D[] RobotPosition
        {
            get; private set;
        }

        public cRobotTCP(string pIp, int pServerPort, bool pEnable, string pName, string pFilePath) : base(pIp, pServerPort, pEnable)
        {
            ClientConnectedEvent += CRobotTCP_ClientConnectedEvent;
            Name = pName;
            FilePath= pFilePath;
            RobotPosition = cXml.Load<sPoint4D[]>(FilePath);
            //    RobotPosition =  cXml.Load< sPoint4D[]>($"{cFilePaths.Datas}{pName}_Position.xml"); //???

            if (RobotPosition == null ) RobotPosition = new sPoint4D[30];
        }

        private void CRobotTCP_ClientConnectedEvent(object sender, cTcpClientBase e)
        {
            DeviceConnectionChangedEvent?.Invoke(this,e.IsConnected);
        }

        protected override void OnReceivePacket(object pSender, byte[] pPacket)
        {
           
                sPoint4D[] tmpeRobotPosition = new sPoint4D[pPacket.Length / (4 * 4)];
                for (int i = 0; i < tmpeRobotPosition.Length; i++)
                {
                    try
                    {
                        int pPacketIdx = i * (4 * 4);

                        byte[] xByte = new byte[] { pPacket[pPacketIdx + 00], pPacket[pPacketIdx + 01], pPacket[pPacketIdx + 02], pPacket[pPacketIdx + 03] }.Reverse().ToArray();
                        byte[] yByte = new byte[] { pPacket[pPacketIdx + 04], pPacket[pPacketIdx + 05], pPacket[pPacketIdx + 06], pPacket[pPacketIdx + 07] }.Reverse().ToArray();
                        byte[] zByte = new byte[] { pPacket[pPacketIdx + 08], pPacket[pPacketIdx + 09], pPacket[pPacketIdx + 10], pPacket[pPacketIdx + 11] }.Reverse().ToArray();
                        byte[] tByte = new byte[] { pPacket[pPacketIdx + 12], pPacket[pPacketIdx + 13], pPacket[pPacketIdx + 14], pPacket[pPacketIdx + 15] }.Reverse().ToArray();


                        double x = BitConverter.ToInt32(xByte, 0) / 1000D;
                        double y = BitConverter.ToInt32(yByte, 0) / 1000D;
                        double z = BitConverter.ToInt32(zByte, 0) / 1000D;
                        double t = BitConverter.ToInt32(tByte, 0) / 1000D;

                        tmpeRobotPosition[i] = new sPoint4D(x, y, z, t);
                    }
                    catch (Exception ex) { }
                }
                RobotPosition = tmpeRobotPosition;
                cXml.Save(FilePath, tmpeRobotPosition);
            
              //  cXml.Save($"{cFilePaths.Datas}{Name}_Position.xml", tmpeRobotPosition);

        }
    }
}
