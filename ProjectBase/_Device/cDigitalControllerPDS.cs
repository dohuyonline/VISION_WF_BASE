using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Drv.Net;
using Drv.Util;

using ProjectCommon;

namespace Drv.Device
{
    public class cDigitalControllerPDS : cTcpClientBase
    {
        public event EventHandler<bool> DeviceConnectionChangedEvent;
        public event LogWriteEventHandler logWrite;
        public string Name { get; set; }

        public bool Enable { get { return IsEnable; } set { IsEnable = value; } }

        public bool Initialized { get; private set; }

        public string[] ChannelNames = {"CH01", "CH02", "CH03", "CH04" };

        public byte[] ChannelValues = { 0,0,0,0 };

        public cDigitalControllerPDS(string pIp, int pPort, bool pEnable, string pName) 
        {
            ConnectionChangedEvent += cDigitalControllerPDS_ClientConnectedEvent;
            Name = pName;
            Enable = pEnable;
            SetAddress(pIp, pPort);
            
        }

        private void cDigitalControllerPDS_ClientConnectedEvent(object sender, cTcpClientBase e)
        {
            DeviceConnectionChangedEvent?.Invoke(this,e.IsConnected);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pIP"></param>
        /// <param name="pPort"></param>
        /// <param name="pMode"> 00: indicates the TCP SERVER mode. 01:TCP CLIENT Client mode. 02: indicates UDP(broadcast) mode</param>
        /// <param name="pIPServer"></param>
        /// <param name="pPortServer"></param>

        public void SendChangeIP(string pIP, int pPort, int pModeRun = 0, string pIPServer = "192.168.0.11",int pPortServer = 1200) 
        {
            if (IsConnected)
            {
                byte _length = 0x1c + 3;
                byte[] _data = new byte[_length];
                byte _Identifier = 0x40;
                byte _Length = 0x1C;
                byte _Model = 0x01;
                byte _DeviceID = 0x00;
                byte _Command = 0x90;
                byte _Mode = (byte)pModeRun;
                string[] _IPSplits = pIP.Split('.');
                byte[] _IPAddress = new byte[_IPSplits.Length];
                if (!IPAddress.TryParse(pIP, out IPAddress iPAddress)) return;
                for (int i = 0; i < _IPSplits.Length; i++)
                {
                    _IPAddress[i] = byte.Parse(_IPSplits[i]);
                }
                byte[] _PortNum = BitConverter.GetBytes(pPort);
                _IPSplits = pIPServer.Split('.');
                if (!IPAddress.TryParse(pIPServer, out IPAddress iPServer)) return;
                byte[] _IPServer = new byte[_IPSplits.Length];
                for (int i = 0; i < _IPSplits.Length; i++)
                {
                    _IPServer[i] = byte.Parse(_IPSplits[i]);
                }
                byte[] _PortNumServer = BitConverter.GetBytes(pPortServer);
                int _index = 0;
                _data[_index++] = _Identifier;
                _data[_index++] = _Length;
                _data[_index++] = _Model;
                _data[_index++] = _DeviceID;
                _data[_index++] = _Command;
                _data[_index++] = _Mode;
                _data[_index++] = _IPAddress[0];
                _data[_index++] = _IPAddress[1];
                _data[_index++] = _IPAddress[2];
                _data[_index++] = _IPAddress[3];
                _data[_index++] = 0xff;
                _data[_index++] = 0xff;
                _data[_index++] = 0xff;
                _data[_index++] = 0x00;
                _data[_index++] = _IPAddress[0];
                _data[_index++] = _IPAddress[1];
                _data[_index++] = _IPAddress[2];
                _data[_index++] = 0x01;
                _data[_index++] = 0x00;
                _data[_index++] = 0x00;
                _data[_index++] = _PortNum[0];
                _data[_index++] = _PortNum[1];
                _data[_index++] = _IPServer[0];
                _data[_index++] = _IPServer[1];
                _data[_index++] = _IPServer[2];
                _data[_index++] = _IPServer[3];
                _data[_index++] = 0x00;
                _data[_index++] = 0x00;
                _data[_index++] = _PortNumServer[0];
                _data[_index++] = _PortNumServer[1];
                int _checksum = 0;

                _data[30] = GetCheckSum(_data);
                Send(_data);
            }
        }
        public bool SentSetOnOff(string pChName, bool pIsOn = true)
        {
            if (IsConnected)
            {
                for (int i = 0; i < ChannelNames.Length; i++)
                {
                    if (ChannelNames[i] == pChName || pChName == "CH_ALL")
                    {

                        byte _length = 0x05 + 3;
                        byte[] _data = new byte[_length];
                        byte _Identifier = 0x40;
                        byte _Length = 0x05;
                        byte _Model = 0x01;
                        byte _DeviceID = 0x00;
                        byte _Command = 0x2a;
                        byte _Channel = pChName != "CH_ALL" ? (byte)(int.Parse(pChName.Replace("CH", "")) - 1) : (byte)0xff;
                        byte _OnOff = pIsOn ? (byte)0x01 : (byte)0x00;
                        int _index = 0;
                        _data[_index++] = _Identifier;
                        _data[_index++] = _Length;
                        _data[_index++] = _Model;
                        _data[_index++] = _DeviceID;
                        _data[_index++] = _Command;
                        _data[_index++] = _Channel;
                        _data[_index++] = _OnOff;
                        _data[_index++] = GetCheckSum(_data);
                        Send(_data);
                    }

                }
                return true;
            }
            return false;
        }
        public bool SetBrightness(string pChName, int pBrightnessLevel)
        {
            if (IsConnected)
            {
                for (int i = 0; i < ChannelNames.Length; i++)
                {
                    if (ChannelNames[i] == pChName || pChName == "CH_ALL")
                    {

                        byte _length = 0x05 + 3;
                        byte[] _data = new byte[_length];
                        byte _Identifier = 0x40;
                        byte _Length = 0x05;
                        byte _Model = 0x01;
                        byte _DeviceID = 0x00;
                        byte _Command = 0x1a;
                        byte _Channel = pChName != "CH_ALL" ? (byte)(int.Parse(pChName.Replace("CH", "")) - 1) : (byte)0xff;
                        byte _BrightnessLevel = BitConverter.GetBytes(pBrightnessLevel)[0];
                        int _index = 0;
                        _data[_index++] = _Identifier;
                        _data[_index++] = _Length;
                        _data[_index++] = _Model;
                        _data[_index++] = _DeviceID;
                        _data[_index++] = _Command;
                        _data[_index++] = _Channel;
                        _data[_index++] = _BrightnessLevel;
                        _data[_index++] = GetCheckSum(_data);
                        Send(_data);
                    }

                }
                return true;
            }
            return false;
        }
        public bool SentSave()
        {
            if (IsConnected)
            {
                byte _length = 0x04 + 3;
                byte[] _data = new byte[_length];
                byte _Identifier = 0x40;
                byte _Length = 0x1C;
                byte _Model = 0x01;
                byte _DeviceID = 0x00;
                byte _Command = 0xf5;
                byte _Save = 0x01;
                int _index = 0;
                _data[_index++] = _Identifier;
                _data[_index++] = _Length;
                _data[_index++] = _Model;
                _data[_index++] = _DeviceID;
                _data[_index++] = _Command;
                _data[_index++] = _Save;
                _data[_index++] = GetCheckSum(_data);
                Send(_data);
                return true;
            }
            return false;
        }
        private byte GetCheckSum(byte[] pData)
        {
            int _checksum = 0;
            for (int i = 0; i < pData.Length - 1; i++)
            {
                _checksum = _checksum + (int)pData[i];
            }
            byte[] _bytechecksum = BitConverter.GetBytes(_checksum);
            return _bytechecksum[0];
        }
        protected override void OnReceivePacket(byte[] pPacket)
        {
            string rcvMsg = Encoding.Default.GetString(pPacket);

            string[] msgs = rcvMsg.Split('\n');

            for(int i=0; i< msgs.Length; i++)
            {
                if(msgs[i].Length > 3)
                {
                    string strValue = msgs[i].Substring(0, 3);
                    if (byte.TryParse(strValue, out byte value))
                    {
                        ChannelValues[i] = value;

                    }
                }
            }
        }

        public bool Set(string pChName,byte pValue)
        {
            for(int i=0; i< ChannelNames.Length; i++)
            {
                if(ChannelNames[i] == pChName)
                {
                    string msgS = $"S{i+1}{pValue}\r\n";
                    byte[] sendPacketS = Encoding.Default.GetBytes(msgS);
                    Send(sendPacketS);

                    string msgR = $"R{i + 1}\r\n";
                    byte[] sendPacketR = Encoding.Default.GetBytes(msgR);

                    Send(sendPacketR);
                }
               
           }
           return false;
        }

        
    }
}
