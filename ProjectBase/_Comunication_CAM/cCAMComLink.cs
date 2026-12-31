using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using Drv.Log;
using Drv.Net;
using VisionBase._Comunication_CAM;
using static VisionBase._Comunication_CAM.cCAMComMessages.ToCAM;
using static VisionBase._Comunication_CAM.cCAMComMessages.ToETS;


namespace VisionBase._Comunication_CAM
{
    public class cCAMComLink : cTcpClientBase
    {
        public event cLogWriter.LogWrittenEventHandler LogWrittenEvent;
        public event ChangeConnedtedHandler ChangeConnedtedEvent;
        public event EventHandler<cCAMComBase> MessageReceiveEvent;
        private readonly ConcurrentQueue<string> mSendMessageQueue = new ConcurrentQueue<string>();
        private readonly List<Type> mMessageTypeList = new List<Type>();
        private readonly Thread mSendWorker;
        protected SemaphoreSlim mSetTransactionNoSemaphoreSlim = new SemaphoreSlim(1, 1);

        public bool LinkTestOK { get; private set; }
        public Action<object, cTcpClientBase> ClientConnectedEvent { get; }

        private DateTime mLinkTestCheckTime = DateTime.Now;

        private JsonSerializerOptions mJsonOption;


        //private SharedMemory[] SHMemory = new SharedMemory[4];
        //public static readonly string[] MUTEX_NAME = new string[4] { "Global//MutexSensor0", "Global//MutexSensor1", "Global//MutexSensor2", "Global//MutexSensor3" };
        public static readonly string[] SHM_SENSOR_NAME = new string[4] { "SHM_Sensor0", "SHM_Sensor1", "SHM_Sensor2", "SHM_Sensor3" };
        private ResponseSharedMemoryStatus[] mRresultSharedMemory = new ResponseSharedMemoryStatus[2];


        public Bitmap[] ReadImageArray = new Bitmap[7];
        public cCAMComLink(string pEQPID)
        {
            mJsonOption = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                WriteIndented = true,
            };

            ClientConnectedEvent += Link_ChangeConnedtedEvent;
            IsEnable = true;

            Type[] messageTypes = typeof(cCAMComMessages.ToETS).GetNestedTypes(BindingFlags.Public).Where(p => p.IsSubclassOf(typeof(ResponseBase))).ToArray();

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

        protected override void OnReceivePacket( byte[] pPacket)
        {

            string jsonString = Encoding.UTF8.GetString(pPacket);

            using (JsonDocument doc = JsonDocument.Parse(jsonString))
            {
                LogWrittenEvent?.Invoke(this, new sLogMsg($"[RECV]\r\n{doc}"));

                JsonElement root = doc.RootElement;
                string fun = root.GetProperty("Func").GetString();

      

                Type findType = mMessageTypeList.FirstOrDefault(x => cFuncAttribute.GetID(x) == fun);

                if (findType != null)
                {
                    object temp = JsonSerializer.Deserialize(doc, findType, mJsonOption);
                    cCAMComBase rcvMsg = JsonSerializer.Deserialize(doc, findType, mJsonOption) as cCAMComBase;

                    _ = Task.Run(() =>
                    {
                        MessageReceiveEvent?.Invoke(this, rcvMsg);
                    });

                    if (rcvMsg is ResponseRun resultRun)
                    {

                    }
                    else if (rcvMsg is ResponseLiveStart resultLive)
                    {

                    }
                    else if (rcvMsg is ResponseLiveStop resultStop)
                    {

                    }
                    else if (rcvMsg is ResponseStatus resultStatus)
                    {

                    }
                    else if (rcvMsg is ResponseProcessInfo resultProcessInfo)
                    {

                    }
                    else if (rcvMsg is ResponseSharedMemoryStatus resultSharedMem)
                    {
                        if(int.TryParse( resultSharedMem.SensorIndex, out int index))
                        {
                            mRresultSharedMemory[index] = resultSharedMem;
                        }
                    }

                }

                mLinkTestCheckTime = DateTime.Now;

                //if (cmd == cCmdIDAttribute.GetID(typeof(cSDCComMessages.ToSDC.ComHeartbeatRequest)))
                //{
                //    //cSDCComMessages.ToSDC.ComHeartbeatRequest heartbeat = new cSDCComMessages.ToSDC.ComHeartbeatRequest();
                //    //SendMessage(heartbeat);

                //    LinkTestOK = true;
                //    Send(pPacket);
                //}
                //else
                //{
                //    

                //    if (findType != null)
                //    {
                //        cCAMComBase rcvMsg = JsonSerializer.Deserialize(doc, findType, mJsonOption) as cCAMComBase;

                //        _ = Task.Run(() =>
                //        {
                //            MessageReceiveEvent?.Invoke(this, rcvMsg);
                //        });
                //    }
                //}

            }

            base.OnReceivePacket( pPacket);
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


        public void SendMessage(cCAMComBase pMsg)                                                                                                               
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
