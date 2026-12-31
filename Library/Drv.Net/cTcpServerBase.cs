using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace Drv.Net
{
    public class cTcpServerBase
    {
        #region # Events #
        public event ChangeConnedtedHandler ServerClientConnectionChangedEvent;
        public virtual event CommunicationEventHandler SendedEvent;
        public virtual event CommunicationEventHandler ReceivedEvent;
        public virtual event ExceptionEventHandler ExceptionEvent;
        #endregion

        #region # Fields #
        protected readonly List<cTcpClientBase> mConnectionList = new List<cTcpClientBase>();

        private readonly Thread mServerThread;
        private readonly int mMaxConnection = 1;

        private Socket mServerSocket = null;
        private bool mEnable = false;
        private int mPort = 5500;
        #endregion

        #region # Properties #
        public bool IsDisposed { get; protected set; }

        public int ServerPort
        {
            get
            {
                return mPort;
            }
            private set
            {
                if (mPort != value)
                {
                    mPort = value;
                    if (mServerSocket != null)
                        mServerSocket.Dispose();
                    mServerSocket = null;

                }
            }
        }


        public bool IsEnable
        {
            get { return mEnable; }
            set
            {
                mEnable = value;
                if (mEnable == false)
                {
                    if (mServerSocket != null)
                        mServerSocket.Dispose();
                    mServerSocket = null;
                    foreach (cTcpClientBase client in mConnectionList)
                        client.Dispose();
                    mConnectionList.Clear();
                }
            }
        }
        public bool IsConnected
        {
            get
            {
                return ConnectionCount > 0;
            }
        }
        public int ConnectionCount { get { return mConnectionList.Count; } }

        #endregion

        #region # Constructor #
        public cTcpServerBase()
        {
            mServerThread = new Thread(ServerThreadMethod)
            {
                IsBackground = true,
                Name = string.Format("ServerThread")
            };
            //  mServerThread.Start();
        }

        public cTcpServerBase(int pServerPort, bool pEnable, int pMaxConnectionCount = 1) : this()
        {
            ServerPort = pServerPort;
            IsEnable = pEnable;
            mMaxConnection = pMaxConnectionCount;
        }

        public virtual void Dispose()
        {
            mServerSocket?.Dispose();
            IsDisposed = true;
        }
        #endregion


        public cTcpClientBase GetConnectClient()
        {
            return mConnectionList.FirstOrDefault(p => p.IsConnected);
        }
        #region # Methods #

        protected virtual void OnReceivePacket(object pSender, byte[] pPacket)
        {
            if (ReceivedEvent != null)
                ReceivedEvent.Invoke(pSender, pPacket);
        }

        protected virtual void OnSendPacket(object pSender, byte[] pPacket)
        {
            if (SendedEvent != null)
                SendedEvent.Invoke(pSender, pPacket);
        }

        protected virtual void OnConnected(object pSender, cTcpClientBase Client)
        {

        }

        protected Socket ServerOpen()
        {
            try
            {

                var ip = new IPEndPoint(IPAddress.Any, ServerPort);

                mServerSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                System.Diagnostics.Debug.WriteLine($"SERVEROPEN\t{mServerSocket.AddressFamily.ToString()}");
                try
                {
                    mServerSocket.Bind(ip);

                    mServerSocket.Listen(20);
                }
                catch (Exception) { throw; }

                Socket client = mServerSocket.Accept();

                Thread.Sleep(1);
                mServerSocket.Close();
                mServerSocket = null;
                return client;

            }
            catch (Exception)
            {
                if (mServerSocket != null)
                    mServerSocket.Close();
                mServerSocket = null;
                throw;
            }
        }
        public void SetAddress(string pServerIp, int pPort)
        {
            ServerPort = pPort;
        }
        public void StartService()
        {

            mServerThread.Start();
        }
        private void ServerThreadMethod()
        {
            while (!IsDisposed)
            {
                try
                {
                    Thread.Sleep(100);
                    if (IsEnable == false)
                        continue;

                    cTcpClientBase disconnectedClient = mConnectionList.FirstOrDefault(p => p.IsConnected == false);
                    if (disconnectedClient != null)
                    {
                        disconnectedClient.Dispose();
                        mConnectionList.Remove(disconnectedClient);
                    }

                    if (mConnectionList.Count < mMaxConnection)
                    {

                        Socket client = ServerOpen();
                        cTcpClientBase tcpClient = new cTcpClientBase(client);
                        tcpClient.ReceivedEvent += OnReceivePacket;
                        tcpClient.SendedEvent += OnSendPacket;
                        mConnectionList.Add(tcpClient);
                        ServerClientConnectionChangedEvent?.Invoke(tcpClient, true);
                    }
                }
                catch (Exception ex)
                {
                    if (ExceptionEvent != null)
                        ExceptionEvent.Invoke(this, ex);
                }
                finally
                {
                    Thread.Sleep(1);
                }
            }
        }
        public bool Send(byte[] pPacket)
        {
            if (IsConnected == false) return false;
            if (IsEnable == false) return false;
            if (ConnectionCount == 0) return false;
            try
            {
                int nLen = pPacket.Length;
                if (nLen > 0)
                {
                    foreach (cTcpClientBase tcpClient in mConnectionList)
                    {
                        tcpClient.Send(pPacket);
                    }
                    return true;//mConnectionList[0].Send(pPacket);
                }

                return false;
            }
            catch (Exception ex)
            {
                ExceptionEvent?.Invoke(this, ex);
                return false;
            }

        }
        public virtual void Disconnect()
        {
            try
            {
                if (mConnectionList != null)
                {
                    foreach (cTcpClientBase client in mConnectionList)
                    {
                        client.Disconnect();
                        ServerClientConnectionChangedEvent?.Invoke(this, false);
                    }
                }
                mConnectionList.Clear();

                // SocketBufferSize = 0;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}
