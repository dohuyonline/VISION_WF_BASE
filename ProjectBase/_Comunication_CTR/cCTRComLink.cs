using Drv.Log;
using Drv.Net;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Interop;
using System.Xml;
using System.Xml.Serialization;


namespace VisionBase._Comunication_CTR
{
    public class cCTRComLink : cTcpClientBase
    {
        public event cLogWriter.LogWrittenEventHandler LogWriteEvent;
        public event ChangeConnedtedHandler ChangeConnedtedEvent;
        public event EventHandler<cCTRComBase> MessageReceiveEvent;
        private readonly ConcurrentQueue<string> mSendMessageQueue = new ConcurrentQueue<string>();
        private readonly ConcurrentQueue<cCTRComBase> mRecvMessageQueue = new ConcurrentQueue<cCTRComBase>();
        private readonly List<Type> mMessageTypeList = new List<Type>();
        private readonly Thread mSendWorker;
        private readonly Thread mRecvWorker;
        protected SemaphoreSlim mSetTransactionNoSemaphoreSlim = new SemaphoreSlim(1, 1);

        public bool LinkTestOK { get; private set; }
        public Action<object, cTcpClientBase> ClientConnectedEvent { get; }

        private DateTime mLinkTestCheckTime = DateTime.Now;

        private JsonSerializerOptions mJsonOption;
        private uint mMeasageID = 1;

        public cCTRComLink(bool pIsVision)
        {
            mJsonOption = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                WriteIndented = true,
            };

            ClientConnectedEvent += Link_ChangeConnedtedEvent;
            IsEnable = true;

            Type messageGroup =  pIsVision
             ? typeof(cCTRComMessages.FromVision)
             : typeof(cCTRComMessages.FromControl);

            mMessageTypeList.AddRange(
                messageGroup
                    .GetNestedTypes(BindingFlags.Public)
                    .Where(t =>
                        !t.IsAbstract &&
                        typeof(cCTRComBase).IsAssignableFrom(t)));

            mSendWorker = new Thread(SendWork)
            {
                IsBackground = true
            };
            mSendWorker.Start();
            mRecvWorker = new Thread(RecvWork)
            {
                IsBackground = true
            };
            mRecvWorker.Start();

        }

        private void Link_ChangeConnedtedEvent(object sender, cTcpClientBase e)
        {
            ChangeConnedtedEvent?.Invoke(this, e.IsConnected);
        }

        protected override void OnReceivePacket(byte[] pPacket)
        {

            //string jsonString = Encoding.UTF8.GetString(pPacket);

            //using (JsonDocument doc = JsonDocument.Parse(jsonString))
            //{
            //    LogWrittenEvent?.Invoke(this, new sLogMsg($"[RECV]\r\n{doc}"));

            //    JsonElement root = doc.RootElement;
            //    string fun = root.GetProperty("Func").GetString();

            //    Type findType = mMessageTypeList.FirstOrDefault(x => cFuncAttribute.GetID(x) == fun);

            //    if (findType != null)
            //    {
            //        cCTRComBase rcvMsg = JsonSerializer.Deserialize(doc, findType, mJsonOption) as cCTRComBase;

            //        _ = Task.Run(() =>
            //        {
            //            MessageReceiveEvent?.Invoke(this, rcvMsg);
            //        });

            //    }

            //    mLinkTestCheckTime = DateTime.Now;
            //}

            //base.OnReceivePacket(pPacket);
            try
            {
                if (pPacket == null || pPacket.Length == 0)
                    return;

                string jsonString = Encoding.UTF8.GetString(pPacket);

                using (JsonDocument doc = JsonDocument.Parse(jsonString))
                {
                    LogWriteEvent?.Invoke(this, new sLogMsg($"[RECV]\r\n{doc}"));
                    JsonElement root = doc.RootElement;

                    if (root.ValueKind != JsonValueKind.Object)
                        throw new JsonException("JSON root must be an object.");

                    JsonElement funcElement;

                    if (!root.TryGetProperty("Command", out funcElement) ||
                        funcElement.ValueKind != JsonValueKind.String)
                    {
                        throw new JsonException(
                            "Missing or invalid Func property.");
                    }

                    string func = funcElement.GetString();

                    Type findType = mMessageTypeList.FirstOrDefault(
                        t => string.Equals(
                            cFuncAttribute.GetID(t),
                            func,
                            StringComparison.OrdinalIgnoreCase));

                    if (findType == null)
                    {
                        //WriteCommunicationLog(
                        //    "RECV",
                        //    "Unknown Func: " + func);
                        return;
                    }

                    cCTRComBase message =
                        JsonSerializer.Deserialize(
                            root.GetRawText(),
                            findType,
                            mJsonOption) as cCTRComBase;

                    if (message == null)
                        throw new JsonException("Deserialize returned null.");

                    mLinkTestCheckTime = DateTime.UtcNow;

                    //WriteCommunicationLog("RECV", jsonString);

                    // Gọi trực tiếp để giữ thứ tự nhận.
                    // Handler không được thực hiện tác vụ blocking lâu.
                    mRecvMessageQueue.Enqueue(message);
                    //MessageReceiveEvent?.Invoke(this, message);
                }
            }
            catch (Exception ex)
            {
            //    WriteCommunicationLog(
            //"ERROR",
            //"Receive failed: " + ex);
            }
            finally
            {
                base.OnReceivePacket(pPacket);
            }
        }
        private void SendWork()
        {
            bool IsHasSend = false;
            while (IsDisposed == false)
            {
                try
                {
                    if (IsConnected)
                    {
                        double rTimeCheck = (DateTime.Now - mLinkTestCheckTime).TotalSeconds % 2;
                        if (rTimeCheck < 1 && IsHasSend) IsHasSend = false;
                        //else if(rTimeCheck > 1 && !IsHasSend) 

                        if (rTimeCheck > 1 && !IsHasSend)
                        {
                            IsHasSend = true;
                            cCTRComMessages.FromControl.RequestPing ping = new cCTRComMessages.FromControl.RequestPing()
                            {
                                //MessageId = "PING_",
                                MessageType = "PING",

                            };
                            SendMessage(ping);

                        }
                        else if((DateTime.Now - mLinkTestCheckTime).TotalSeconds >= 10) LinkTestOK = false;
                    }

                    //if (LinkTestOK && IsConnected && mSendMessageQueue.Count > 0)
                    if (IsConnected && mSendMessageQueue.Count > 0)
                    {
                        if (mSendMessageQueue.TryDequeue(out string message))
                        {
                            byte[] msgBytes = Encoding.UTF8.GetBytes(message);

                            if (Send(msgBytes))
                            {
                                LogWriteEvent?.Invoke(this, new sLogMsg($"[SEND]\r\n{message}"));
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
        private void RecvWork()
        {
            while (IsDisposed == false)
            {
                try
                {
                    if ( mRecvMessageQueue.Count > 0)
                    {
                        if (mRecvMessageQueue.TryDequeue(out cCTRComBase message))
                        {
                            if (message is cCTRComMessages.FromVision.ResponsePong)
                            {
                                mLinkTestCheckTime = DateTime.Now;
                                LinkTestOK = true;
                                //cCTRComMessages.FromVision.ResponsePong pong = new cCTRComMessages.FromVision.ResponsePong()
                                //{
                                //    MessageId = "PONG",
                                //    MessageType = "PONG",

                                //};
                                //SendMessage(pong);
                            }
                            else
                            {
                                try
                                {
                                    MessageReceiveEvent?.Invoke(this, message);
                                }
                                catch (Exception ex)
                                {
                                    //WriteCommunicationLog(
                                    //    "ERROR",
                                    //    "Message handler failed: " + ex);
                                }
                            }
                        }
                    }
                    Thread.Sleep(1);
                }
                catch (Exception exception)
                {
                }
            }
        }


        public void SendMessage(cCTRComBase pMsg)
        {
            try
            {
                string _s = (mMeasageID++).ToString();
                pMsg.MessageId = _s;
                string msg = JsonSerializer.Serialize(pMsg, pMsg.GetType(), mJsonOption);
                mSendMessageQueue.Enqueue(msg);
            }
            catch (Exception exception)
            {

            }
        }
    }
}
