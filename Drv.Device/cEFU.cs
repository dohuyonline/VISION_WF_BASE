using System;
using System.Linq;
using System.Text;
using Drv.Net;
using ProjectCommon;

namespace Drv.Device
{
    public class cEFU : cComPortBase, IDevice
    {
        public event EventHandler<bool> DeviceConnectionChangedEvent;
        public event LogWriteEventHandler logWrite;

        #region < Defiend >
        public class cEfuResult
        {
            public string Key;
            public int ID;

            public byte DataPV;
            public byte DataSV;
            public byte SettingValue;

            internal void SetValue(cEfuResult result)
            {
                DataPV = result.DataPV;
                DataSV = result.DataSV;
            }
        }

        public enum eMode
        {
            GroupRead = 0x8E,
            GroupControl = 0x8D,
            BlockRead = 0x8A,
            BlockControl = 0x89
        }
        #endregion

        private cEfuResult[] EfuResult = new cEfuResult[0];

        public bool Enable { get; set; }

        public bool Initialized { get; private set; }
     
        
        #region < Constructor >
        public cEFU(string pPortName, string[] Keys, int[] pId) : base(pPortName)
        {
            if (Keys.Length != pId.Length) throw new Exception("The Length of Key And Id are incorrect");
            else
            {
                EfuResult = new cEfuResult[Keys.Length];

                for (int i = 0; i < Keys.Length; i++)
                {
                    EfuResult[i] = new cEfuResult();
                    EfuResult[i].Key = Keys[i];
                    EfuResult[i].ID = pId[i];
                  //  EfuResult[i].SettingValue = Convert.ToByte(cParameter.Instance.Get(i==0?cParams.eEquipment.EFU_SPEED_1: cParams.eEquipment.EFU_SPEED_2)/10); //???
                }
            }
            ConnectionChangedEvent += CEFU_ConnectionChangedEvent;
        }

        private void CEFU_ConnectionChangedEvent(object sender, bool e)
        {
            DeviceConnectionChangedEvent?.Invoke(this, e);
        }

        public void Update()
        {
            if (Enable == false) return;
            for (int i = 0; i < EfuResult.Length; i++)
            {
                cEfuResult result = BlockRead(EfuResult[i].ID);
                
                if (result != null)
                {
                    result.SettingValue = EfuResult[i].SettingValue;
                    EfuResult[i].SetValue(result);

                    if(EfuResult[i].SettingValue != EfuResult[i].DataPV)
                    {
                        BlockControlSpeed(EfuResult[i].ID, EfuResult[i].SettingValue, ref EfuResult[i].DataSV);
                    }
                }
            }
            Initialized = true;
        }
        
        public bool SetSpeed(string pKey,byte pValue)
        {
            cEfuResult r = EfuResult.FirstOrDefault(p => p.Key == pKey);

            if(r != null)
            {
                r.SettingValue = pValue;
               //BlockControl(r.ID, pValue);
            }
            return false;
        }

        public cEfuResult GetCurrentState(string pKey)
        {
            return EfuResult.FirstOrDefault(p => p.Key == pKey);
        }

        public bool ContainsKey(string pKey)
        {
            return EfuResult.Any(p => p.Key == pKey);
        }

        #endregion


        #region < Public Methods >

        //public bool Open(string ComPort)
        //{
        //   return Open(ComPort, 9600, 8, Parity.None, StopBits.One);

        //}

        private byte GetCheckSum(byte[] pAckPacket)
        {
            byte[] temp = new byte[pAckPacket.Length];

            Array.Copy(pAckPacket, temp, temp.Length);

            temp[0]               = 0x00;                                                                                                   //STX
            temp[temp.Length - 2] = 0x00;                                                                                                   //CHECK SUM
            temp[temp.Length - 1] = 0x00;                                                                                                   //ETX

            byte checkSum         = Convert.ToByte(temp.Sum(p => p) & 0xFF);

            return checkSum;
        }

        #region < Block Control >

        public bool BlockControl(int pStartLcuID , ref byte pValue)
        {
          
            if (IsConnected == false) return false;

            Port.DiscardInBuffer();
            Port.DiscardOutBuffer();

            byte[] packet = new byte[9];

            packet[1] = 0x8A;
            packet[2] = 0x87;//default
            packet[3] = 0x81;
            packet[4] = 0x9F;//default
            packet[5] = Convert.ToByte(pStartLcuID + 0x81);
            packet[6] = Convert.ToByte(pStartLcuID + 0x81);
            //packet[7] = pValue;
            //packet[8] = 0x64;
            //packet[9] = 0x00;
            packet[7] = Convert.ToByte(packet.Sum(p => p) & 0xFF);

            packet[0] = 0x02;
            packet[packet.Length - 1] = 0x03;

            Port.Write(packet, 0, packet.Length);

            byte[] ackPacket = new byte[11];
            if (WaitReceivePacketCount(ackPacket.Length, 1000))
            {
                int readCnt = Port.Read(ackPacket, 0, ackPacket.Length);

                if (readCnt == ackPacket.Length)
                {
                    if (ackPacket[0] == 0x02 && ackPacket[ackPacket.Length - 1] == 0x03)
                    {
                        byte ackCheckSum = ackPacket[ackPacket.Length - 2];
                        byte checkSum    = GetCheckSum(ackPacket);

                        if (ackCheckSum == checkSum)
                        {
                            bool result = (byte)(ackPacket[ackPacket.Length - 4] & 0xE2) == 0x80;
                            pValue = ackPacket[ackPacket.Length - 5];
                            return result;
                        }
                    }
                }

            }

            //if (mErrorCount++ >= 10) Close();
            
            return false;
        }

        public bool BlockControlSpeed(int pStartLcuID,byte pSetValue, ref byte pValue)
        {

            if (IsConnected == false) return false;

            Port.DiscardInBuffer();
            Port.DiscardOutBuffer();

            byte[] packet = new byte[10];

            packet[1] = 0x89;
            packet[2] = 0x84;//default
            packet[3] = 0x81;
            packet[4] = 0x9F;//default
            packet[5] = Convert.ToByte(pStartLcuID + 0x81);
            packet[6] = Convert.ToByte(pStartLcuID + 0x81);
            packet[7] = Convert.ToByte(pSetValue);
            //packet[7] = pValue;
            //packet[8] = 0x64;
            //packet[9] = 0x00;
            packet[8] = Convert.ToByte(packet.Sum(p => p) & 0xFF);

            packet[0] = 0x02;
            packet[packet.Length - 1] = 0x03;

            Port.Write(packet, 0, packet.Length);

            byte[] ackPacket = new byte[10];
            if (WaitReceivePacketCount(ackPacket.Length, 1000))
            {
                int readCnt = Port.Read(ackPacket, 0, ackPacket.Length);

                if (readCnt == ackPacket.Length)
                {
                    if (ackPacket[0] == 0x02 && ackPacket[ackPacket.Length - 1] == 0x03)
                    {
                        byte ackCheckSum = ackPacket[ackPacket.Length - 2];
                        byte checkSum = GetCheckSum(ackPacket);

                        if (ackCheckSum == checkSum)
                        {
                            bool result = (byte)(ackPacket[ackPacket.Length - 4] & 0xE2) == 0x80;
                            pValue = ackPacket[ackPacket.Length - 5];
                            return result;
                        }
                    }
                }

            }

            //if (mErrorCount++ >= 10) Close();

            return false;
        }
        #endregion

        #region < Block Read >
        public cEfuResult BlockRead(int pStartLcuID)
        {
            if (Port == null) return null;
            if (Port.IsOpen == false) return null;

            Port.DiscardInBuffer();
            Port.DiscardOutBuffer();

            byte[] packet = new byte[9];

            packet[1] = Convert.ToByte(eMode.BlockRead);
            packet[2] = 0x9F;//default
            packet[3] = 0x81;
            packet[4] = 0x9F;//default
            packet[5] = Convert.ToByte(pStartLcuID + 0x81);
            packet[6] = Convert.ToByte(pStartLcuID + 0x81);//(4 + 0x80);
            packet[7] = Convert.ToByte(packet.Sum(p => p) & 0xFF);

            packet[0] = 0x02;
            packet[packet.Length - 1] = 0x03;

            Port.Write(packet, 0, packet.Length);
            string str = Encoding.ASCII.GetString(packet);

           // int lcuCount = 4 - pStartLcuID + 1;

            /*STX   1   MODE1   1   MODE2       1    MCUL_Bldc ID   1       DPU ID          1       CheckSum        1      ETX 1    (7) */
            /*LCUID 1   DATA PV 1   DATA AL&ST  1    DATA SV        1       DATA mmAq LSV   1       DATA mmAq HSV   1               (6) */
            int packetLength = 13;

            byte[] ackPacket = new byte[packetLength];

            if (WaitReceivePacketCount(ackPacket.Length, 1000))
            {
                
                System.Threading.Thread.Sleep(100);
                if (Port == null)
                {
                    return null;
                }
                int readCnt = Port.Read(ackPacket, 0, ackPacket.Length);

                if (readCnt == ackPacket.Length)
                {
                    if (ackPacket[0] == 0x02 && ackPacket[ackPacket.Length - 1] == 0x03)
                    {
                        byte ackCheckSum = ackPacket[ackPacket.Length - 2];
                        byte checkSum    = GetCheckSum(ackPacket);

                        if (ackCheckSum == checkSum)
                        {

                            cEfuResult result = new cEfuResult();
                            {
                                int startIdx = 5;
                                int lcuID    = Convert.ToInt32(ackPacket[startIdx] - 0x80);
                                byte dataPV   = ackPacket[startIdx + 1];
                                byte dataSV   = ackPacket[startIdx + 3];
                                result    = new cEfuResult()
                                {
                                    ID = lcuID,
                                    DataPV = dataPV,
                                    DataSV = dataSV,
                                };
                            }



                            return result;
                        }
                    }
                }
            }
            //if (mErrorCount++ >= 10) Close();
            return null;
        }
        #endregion 
        #endregion
    }
}
