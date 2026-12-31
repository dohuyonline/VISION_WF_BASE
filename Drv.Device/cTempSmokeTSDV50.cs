using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Drv.Net;
using ProjectCommon;

namespace Drv.Device
{
    public class cTempSmokeTSDV50 : cComPortBase , IDevice
    {
        public event EventHandler<bool> DeviceConnectionChangedEvent;
        public event LogWriteEventHandler logWrite;

        private cTsdResult[] Tempresults = new cTsdResult[0];

        public bool Enable{get; set; }
        public bool Initialized { get; private set; }
        public int iCountReadDataError { get; set; }
        public bool IsDeviceConnected 
        {
            get
            {
                return (iCountReadDataError < 10);
            }
        }
        #region < Defiend >
        public enum eMode
        {
            GroupRead = 0x8E,
            GroupControl = 0x8d,
            BlockRead = 0x8a,
            BlockControl = 0x89
        }

        public enum eCommand
        {
            Read = 41,
            AlarmReset = 42,
            Setting = 43
        }

        public class cTsdResult
        {
            public string Key;
            public int ID;

            public bool RunStat;
            public bool SmokeAlarm;
            public bool TempAlarm;
            public double CurTemp;
            public double WarnIngTemp;
            public double AlarmTemp;

            public List<double> TempList = new List<double>();

            public cTsdResult()
            {
            }
            public cTsdResult(string pKey, int pID)
            {
                Key = pKey;
                ID = pID;
            }

            public void SetValue( bool pRunStat, bool pSmokeAlarm, bool pTempAlarm, double pCurTemp, double pWarnIngTemp, double pAlarmTemp)
            {
                RunStat = pRunStat;
                SmokeAlarm = pSmokeAlarm;
                TempAlarm = pTempAlarm;
                CurTemp = pCurTemp;
                WarnIngTemp = pWarnIngTemp;
                AlarmTemp = pAlarmTemp;
                AddTempList(CurTemp);
            }

            public void SetValue(cTsdResult pValue)
            {
                RunStat        = pValue.RunStat;
                SmokeAlarm     = pValue.SmokeAlarm;
                TempAlarm      = pValue.TempAlarm;
                CurTemp     = pValue.CurTemp;
                WarnIngTemp = pValue.WarnIngTemp;
                AlarmTemp   = pValue.AlarmTemp;
                AddTempList(CurTemp);

            }

            public void AddTempList(double temp)
            {
                TempList.Add(temp);

                if(TempList.Count > 30) TempList.RemoveAt(0);
            }
        }



        #endregion

        #region < Constructor >
        public cTempSmokeTSDV50(string pPortName,string[] Keys, int[] pId) : base(pPortName)
        {
            if(Keys.Length != pId.Length) throw new Exception("The Length of Key And Id are incorrect");
            else
            {

                Tempresults = new cTsdResult[Keys.Length];

                for(int i=0; i< Keys.Length; i++)
                {
                    Tempresults[i] = new cTsdResult(Keys[i], pId[i]);
                    Tempresults[i].Key = Keys[i];
                    Tempresults[i].ID = pId[i];
                }
            }

            ConnectionChangedEvent += CTempSkmokTSDV50_ConnectionChangedEvent;
        }

        private void CTempSkmokTSDV50_ConnectionChangedEvent(object sender, bool e)
        {
            DeviceConnectionChangedEvent?.Invoke(sender, e);
        }

        #endregion

        #region < Public Methods >

        public void Update()
        {
            if(Enable == false) return;
            //if(Port.IsOpen == false) return;
            for (int i = 0; i < Tempresults.Length; i++)
            {
                cTsdResult result = BlockRead(Tempresults[i].ID);
                if (result != null) Tempresults[i].SetValue(result);
                
            }
          
            Initialized = true;
        }
     
        public cTsdResult GetCurrentState(string pKey)
        {
            return Tempresults.FirstOrDefault(p => p.Key == pKey);
        }
        
        public bool ContainsKey(string pKey)
        {
            return Tempresults.Any(p => p.Key == pKey);
        }
        
        private byte GetCheckSum(byte[] pAckPacket)
        {
            byte[] temp = new byte[pAckPacket.Length];

            Array.Copy(pAckPacket, temp, temp.Length);

            temp[0] = 0x00;                 //STX
            temp[1] = 0x00;                 //AddressNo
            temp[2] = 0x00;                 //Length (CMD ~ Data N)
            //temp[temp.Length - 2] = 0x00;   //CHECK SUM
            temp[temp.Length - 1] = 0x00;   //ETX

            //byte checkSum = Convert.ToByte(temp.Sum(p => p));
            //return (byte)checkSum;
            return temp[13];
        }

        private byte MakeXORCheckSum(byte[] pPacket)
        {
            byte sum = 0;
            byte[] temp = new byte[pPacket.Length];
            Array.Copy(pPacket, temp, temp.Length);

            temp[0] = 0x00;
            temp[1] = 0x00;
            temp[2] = 0x00;
            temp[temp.Length - 2] = 0x00;
            temp[temp.Length - 1] = 0x00;

            for (int i = 0; i < pPacket.Length; i++)
            {
                sum ^= temp[i];
            }

            return sum;
        }

        #region < Block Control >
        public bool BlockControl(int pTsdID, int pCommand)
        {
            return BlockControl(pTsdID, pTsdID, pCommand);
        }

        public bool BlockControl(int pStarTsdID, int pEndTsdID, int pCommand)
        {
            if (pEndTsdID < pStarTsdID) return false;
            if (IsConnected == false) return false;

            Port.DiscardInBuffer();
            Port.DiscardOutBuffer();

            byte[] packet;
            if (!Enum.TryParse(pCommand.ToString(), out eCommand ctrType))
            {
                return false;
            }
            else if (pCommand == (int)eCommand.AlarmReset)
            {
                packet = new byte[7];

                packet[0] = 0x02;
                packet[1] = Convert.ToByte(pStarTsdID + 0x40);
                packet[2] = 0x02;
                packet[3] = 0x42;
                packet[4] = 0x10;
                packet[5] = MakeXORCheckSum(packet);
                packet[packet.Length - 1] = 0x03;
            }
            else
            {
                packet = new byte[10];

                packet[0] = 0x02;
                packet[1] = Convert.ToByte(pStarTsdID + 0x40);
                packet[2] = 0x05;
                packet[3] = 0x43;
                packet[4] = 0x01;
                packet[5] = 0x68;
                packet[6] = 0x01;
                packet[7] = 0x09a;
                packet[8] = MakeXORCheckSum(packet);
                packet[packet.Length - 1] = 0x03;
            }

            Port.Write(packet, 0, packet.Length);

            byte[] ackPacket = new byte[packet.Length];

            if (WaitReceivePacketCount(ackPacket.Length, 1000))
            {
                int readCnt = Port.Read(ackPacket, 0, ackPacket.Length);

                if (readCnt == ackPacket.Length)
                {
                    if (ackPacket[0] == 0x02 && ackPacket[ackPacket.Length - 1] == 0x03)
                    {
                        int ackCheckSum = ackPacket[ackPacket.Length - 2];
                        int checkSum = MakeXORCheckSum(ackPacket);

                        if (ackCheckSum == checkSum)
                        {
                            //bool result = ackPacket[ackPacket.Length - 3] == 0xB9;
                            //return result;
                        }
                    }
                }
            
                iCountReadDataError = 0;
            }
            if (iCountReadDataError++ > 15)
                iCountReadDataError = 15;
            //if (mErrorCount++ >= 10) Close();

            return false;
        }
        #endregion

        #region < Block Read >
        public cTsdResult BlockRead(int pTsdID)
        {
            if (Port == null) return null;
            //if (pEndTsdID < pStartTsdID) return null;
            if (Port.IsOpen == false) return null;

            Port.DiscardInBuffer();
            Port.DiscardOutBuffer();

            byte[] packet = new byte[7];
            packet[0] = 0x02;                                       //STX
            packet[1] = Convert.ToByte(pTsdID + 0x40);              //Unit Address (01 ~ 08)
            packet[2] = 0x02;                                       //Length (CMD ~ Data N)
            packet[3] = 0x41;              //CMD (Read = 41, AlarmReSet = 42, Setting = 43)
            packet[4] = 0x00;                                       //Dummy
            packet[5] = 0x41;                    //CheckSum (CMD ~ Data N XOR)
            packet[packet.Length - 1] = 0x03;                       //ETX

            Port.Write(packet, 0, packet.Length);

            string str = Encoding.ASCII.GetString(packet);

            // 1     2           3    4     5        6           7         8           9           10              11           12               13        14        15
            //STX AddressNo   Length CMD RunStat SmokeAlarm  TempAlarm CurTempMSB  CurTempLSB WarIngTempMSB   WarIngTempLSB AlarmTempMSB    AlarmTempLSB CheckSum    ETX
            int packetLength = 15;
            byte[] ackPacket = new byte[packetLength];

            if (WaitReceivePacketCount(ackPacket.Length, 1000))
            {
                int readCnt = Port.Read(ackPacket, 0, ackPacket.Length);

                if (readCnt == ackPacket.Length)
                {
                    if (ackPacket[0] == 0x02 && ackPacket[ackPacket.Length - 1] == 0x03)
                    {
                        byte ackCheckSum = ackPacket[ackPacket.Length - 2];
                        byte checkSum = MakeXORCheckSum(ackPacket);

                        if (ackCheckSum == checkSum)
                        {
                            //BlockReadResult[] result = new BlockReadResult[lcuCount];
                            cTsdResult result = new cTsdResult();

                           // for (int i = 0; i < result.Length; i++)
                            {
                                int startIdx = 3;
                                int runStat = Convert.ToInt32(ackPacket[startIdx + 1]);               //0 : Init  / 1 : Run
                                int smokeAlarm = Convert.ToInt32(ackPacket[startIdx + 2] * 1);        //0 : Nomal / 1 : Alarm
                                int tempAlarm = Convert.ToInt32(ackPacket[startIdx + 3] * 1);         //0 : Nomal / 1 : Alarm

                                int curTempMSB = Convert.ToInt32(ackPacket[startIdx + 4]);
                                int curTempLSB = Convert.ToInt32(ackPacket[startIdx + 5]);
                                int warnIngTempMSB = Convert.ToInt32(ackPacket[startIdx + 6]);
                                int warnIngTempLSB = Convert.ToInt32(ackPacket[startIdx + 7]);
                                int alarmTempMSB = Convert.ToInt32(ackPacket[startIdx + 8]);
                                int alarmTempLSB = Convert.ToInt32(ackPacket[startIdx + 9]);

                                bool bRunStat = Convert.ToBoolean(runStat);
                                bool bSmokeAlarm = Convert.ToBoolean(smokeAlarm);
                                bool bTempAlarm =  Convert.ToBoolean(tempAlarm);

                                double curTemp     = curTempMSB * 16 * 16 + curTempLSB;
                                double warnIngTemp = warnIngTempMSB * 16 * 16 + warnIngTempLSB;
                                double alarmTemp   = alarmTempMSB * 16 * 16 + alarmTempLSB;

                                result.SetValue(bRunStat, bSmokeAlarm, bTempAlarm, curTemp/10, warnIngTemp/10, alarmTemp/10);
                            }
                            iCountReadDataError = 0;
                            return result;
                        }
                    }
                }
                
            }
            if (iCountReadDataError++ > 15)
                iCountReadDataError = 15;
            //if (mErrorCount++ >= 10) Close();
            return null;
        }
        #endregion 
        #endregion
    }
}
