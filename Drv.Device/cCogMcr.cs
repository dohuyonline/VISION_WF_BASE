
using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.Text;
using Drv.Net;
using ProjectCommon;

namespace Drv.Device
{
    public class cCogMcr : cTcpClientBase , IDevice
    {
        public event EventHandler<bool> DeviceConnectionChangedEvent;
        public event LogWriteEventHandler logWrite;

        public delegate void ReceiveMethod(string pReadData);

        public string Name { get;  set; }

        public bool Enable { get{return IsEnable; } set{ IsEnable = value;} }

        public bool Initialized { get; private set; }

        private ReceiveMethod mReceiveMethod = null;
        public cCogMcr()
        {
            ConnectionChangedEvent += CCogMcr_ConnectionChangedEvent;
            ReceivedEvent += CCogMcr_ReceivedEvent;
        }

        private void CCogMcr_ReceivedEvent(object pSender, byte[] pData)
        {
            try
            {
                string receiveData = Encoding.ASCII.GetString(pData);


                logWrite?.Invoke("MCR", $"[RECV]\t{Name}\t{receiveData}");

                if (receiveData.ToUpper().Contains("NO READ"))
                {
                    //??? 나중에 다시 처리 하자
                }
                else if (receiveData.Contains("\r\n"))
                {
                    string[] strArray = receiveData.Split(new char[] { '\r' });
                    int length = strArray.Length;

                    for (int i = 0; i < 2; i++)
                    {
                        //??? 나중에 다시 처리 하자
                        strArray[i] = strArray[i].Replace("\n", "");

                        if (string.IsNullOrEmpty(Name) == false)
                        {
                            if (strArray[i].Trim() != "" && strArray[i] != Name)
                            {
                                mReceiveMethod?.Invoke(strArray[i]);
                                break;
                            }
                        }
                        else
                        {
                            Name = strArray[i];
                        }

                    }
                }
            }
            catch(Exception ex)
            {
                cPopupMsgBox.Show(ex.Message + ex.StackTrace);
            }
        }

        private void CCogMcr_ConnectionChangedEvent(object sender, cTcpClientBase e)
        {
            if(RemoteEndPoint != null)
            //Name = RemoteEndPoint.ToString();

            DeviceConnectionChangedEvent?.Invoke(this, e.IsConnected);
            //SendMsg("||>GET DEVICE.NAME\r\n");
        }

        private void SendMsg(string pMsg)
        {
            byte[] msgBytes = Encoding.Default.GetBytes(pMsg);
            Send(msgBytes);
        }

        public void SetTrigger(ReceiveMethod pReceiveMethod)
        {
            mReceiveMethod = pReceiveMethod;
            SendMsg("||>TRIGGER ON\r\n");
            logWrite?.Invoke("MCR", $"[SEND]\t{Name}\t||>TRIGGER ON");
           // if (mReceiveMethod != null) mReceiveMethod(DateTime.Now.ToString("HHmmssffff"));
        }


    }
}