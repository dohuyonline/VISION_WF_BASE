using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;

using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using Drv.Log;
using Drv.Net;
using VisionBase._Comunication_SDC;
using static VisionBase._Comunication_SDC.cSDCComMessages.ToSDC;


namespace VisionBase
{
    public class cSDCComLink : cTcpServerBase
    {
        public event cLogWriter.LogWrittenEventHandler LogWrittenEvent;
        public event ChangeConnedtedHandler ChangeConnedtedEvent;
        public event EventHandler<cSDCComBase> MessageReceiveEvent;
        private readonly ConcurrentQueue<string> mSendMessageQueue = new ConcurrentQueue<string>();
        private readonly List<Type> mMessageTypeList = new List<Type>();
        private readonly Thread mSendWorker;
        protected SemaphoreSlim mSetTransactionNoSemaphoreSlim = new SemaphoreSlim(1, 1);

        public bool LinkTestOK { get; private set; }
        public Action<object, cTcpClientBase> ClientConnectedEvent { get; }

        private DateTime mLinkTestCheckTime = DateTime.Now;

        private JsonSerializerOptions mJsonOption;


        public cSDCComLink(string pEQPID)
        {
            mJsonOption = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true,
                IncludeFields = true,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
            };


            ClientConnectedEvent += Link_ChangeConnedtedEvent;
            IsEnable = true;

            Type[] messageTypes = typeof(cSDCComMessages.ToETS).GetNestedTypes(BindingFlags.Public).Where(p => p.IsSubclassOf(typeof(cSDCComBase))).ToArray();

            foreach (Type t in messageTypes)
            {
                mMessageTypeList.Add(t);
            }

            mSendWorker = new Thread(SendWork)
            {
                IsBackground = true
            };
            mSendWorker.Start();


        }

        private void Link_ChangeConnedtedEvent(object sender, cTcpClientBase e)
        {
            mLinkTestCheckTime = DateTime.Now;
            ChangeConnedtedEvent?.Invoke(this, e.IsConnected);
        }

        protected override void OnReceivePacket(object sender, byte[] pPacket)
        //protected override void OnReceivePacket( byte[] pPacket)
        {
            //base.OnReceivePacket(pPacket);
            //byte[] lengthBytes = new byte[8];
            //Array.Copy(pPacket, lengthBytes, 8);
            //lengthBytes = lengthBytes.Reverse().ToArray();
            //ulong len = BitConverter.ToUInt64(lengthBytes, 0);
            //byte[] msgBytes = new byte[Convert.ToUInt64(pPacket.Length) - len];
            //Array.Copy(pPacket,8, msgBytes, 0, msgBytes.Length);

            //if(pPacket.Length == 8) return;
            string jsonString = Encoding.UTF8.GetString(pPacket);
            //BitConverter.ToInt64
            //byte[] msgBytes = Encoding.UTF8.GetBytes(message);
            //byte[] lengthBytes = BitConverter.GetBytes(Convert.ToInt64(msgBytes.Length)).Reverse().ToArray();
            //byte[] sendMessage = new byte[msgBytes.Length + 8];
            // 3. RootElement를 옵션과 함께 다시 직렬화합니다.

            try
            {
            using (JsonDocument doc = JsonDocument.Parse(jsonString))
            {
                //jsonString = JsonSerializer.Serialize(doc.RootElement, mJsonOption);

                mLinkTestCheckTime = DateTime.Now;

                LogWrittenEvent?.Invoke(this, new sLogMsg($"[RECV]\r\n{jsonString}"));

                JsonElement root = doc.RootElement;
                string cmd = root.GetProperty("command").GetString();


                   // var options = new JsonSerializerOptions { WriteIndented = true };

                
                Type findType = mMessageTypeList.FirstOrDefault(x => cCmdIDAttribute.GetID(x) == cmd);

                if (findType != null)
                {

                    object temp = JsonSerializer.Deserialize(doc, findType, mJsonOption);
                    cSDCComBase rcvMsg = JsonSerializer.Deserialize(doc, findType, mJsonOption) as cSDCComBase;
                    _ = Task.Run(() =>
                    {
                        MessageReceiveEvent?.Invoke(this, rcvMsg);
                    });

                }
                    //if (cmd == cCmdIDAttribute.GetID(typeof(cSDCComMessages.ToSDC.ComHeartbeatRequest)))
                    //{
                    //    cSDCComMessages.ToSDC.ComHeartbeatRequest heartbeat = new cSDCComMessages.ToSDC.ComHeartbeatRequest();
                    //    SendMessage(heartbeat);

                    //    LinkTestOK = true;
                    //    Send(pPacket);
                    //}
                    //else
                    //{
                    //    Type findType = mMessageTypeList.FirstOrDefault(x => cCmdIDAttribute.GetID(x.GetType()) == cmd);

                    //    if (findType != null)
                    //    {
                    //        cSDCComBase rcvMsg = JsonSerializer.Deserialize(doc, findType, mJsonOption) as cSDCComBase;

                    //        _ = Task.Run(() =>
                    //        {
                    //            MessageReceiveEvent?.Invoke(this, rcvMsg);
                    //        });
                    //    }
                    //}
                }
            }
            catch{ }

           // base.OnReceivePacket(pPacket);
        }


        private void SendWork()
        {
            while (IsDisposed == false)
            {
                try
                {
                    if (IsConnected)
                    {
                        if ((DateTime.Now - mLinkTestCheckTime).TotalSeconds > 2)
                        {
                            if ((DateTime.Now - mLinkTestCheckTime).TotalSeconds > 20)
                            {
                                LinkTestOK = false;
                                mLinkTestCheckTime = DateTime.Now;
                                //Disconnect();
                            }
                        }
                        else
                        {
                            LinkTestOK = true;
                        }
                    }

                    //if (LinkTestOK && IsConnected && mSendMessageQueue.Count > 0)
                    if (IsConnected && mSendMessageQueue.Count > 0)
                    {
                        if (mSendMessageQueue.TryDequeue(out string message))
                        {
                            {

                                byte[] msgBytes = Encoding.UTF8.GetBytes(message);
                                //byte[] length = BitConverter.GetBytes(Convert.ToUInt64( msgBytes.Length)).Reverse().ToArray();
                                ////byte[] sendMessage = new byte[msgBytes.Length + 8];
                                ////Array.Copy(length, sendMessage, length.Length);
                                ////Array.Copy(msgBytes, 0, sendMessage,8, msgBytes.Length);

                                //Send(length);

                                if (Send(msgBytes))
                                {
                                    LogWrittenEvent?.Invoke(this, new sLogMsg($"[SEND]\r\n{message}"));
                                }
                            }

                        }
                    }
                    else
                    {
                        Thread.Sleep(1);
                    }                                      
                    Thread.Sleep(1);
                }       
                catch (Exception exception)
                {
                }
            } 
        }


        public void SendMessage(cSDCComBase pMsg)                                                                                                               
        {
            try
            {
                string msg = JsonSerializer.Serialize(pMsg, pMsg.GetType(), mJsonOption);
                mSendMessageQueue.Enqueue(msg);
            }
            catch (Exception exception)
            {

            }
        }
    }
}
