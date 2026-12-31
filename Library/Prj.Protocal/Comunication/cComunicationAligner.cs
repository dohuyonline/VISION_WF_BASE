
using System;
using System.Collections.Concurrent;
using System.Text;
using System.Threading;
using Drv.Net;

namespace Comunication
{
    public class cComunicationAligner : cTcpServerBase
	{
        public event EventHandler<sCmdData> CommandEvent  = null;


        private readonly ConcurrentQueue<sCmdData> mReceivedDataQueue  = new ConcurrentQueue<sCmdData>();
        private readonly Thread                    mProcessThread      = null;

        public cComunicationAligner(int pServerPort, bool pEnable): base(pServerPort, pEnable)
        {
             mProcessThread = new Thread(Process)
            {
                IsBackground = true,
                Name = string.Format("cZeus.mProcessThread")
            };
            mProcessThread.Start();
        }

		protected override void OnReceivePacket(object pSender, byte[] pPacket)
        {
            if (pPacket.Length >= 4)
            {
                string commandString = Encoding.ASCII.GetString(pPacket,1,3);

                if (Enum.TryParse(commandString, out eCommand cmd))
                {
                    mReceivedDataQueue.Enqueue(new sCmdData(cmd, pSender as cTcpClientBase));
                }
            }
            base.OnReceivePacket(pSender, pPacket);
        }

        public void SetResultVER(sCmdData pResult, string pVer)
        {
            pResult.Socket.Send(Encoding.ASCII.GetBytes($"@{pVer}"));
            pResult.Dispose();
        }
        public void SetResultAGN(sCmdData pResult, double pX1, double pY1, double pT1, double pX2, double pY2, double pT2)
        {
            if(pResult.IsError)
            {
                pResult.Socket.Send(Encoding.ASCII.GetBytes(pResult.Result));
            }
            else pResult.Socket.Send(Encoding.ASCII.GetBytes($"@AGN [{pX1},{pY1},{pT1}/{pX2},{pY2},{pT2}]"));
            pResult.Dispose();
        }
        public void SetResultERR(sCmdData pResult, int pErrorNumber)
        {
            pResult.Socket.Send(Encoding.ASCII.GetBytes($"@E{pErrorNumber:00}"));
            pResult.Dispose();
        }
        public void SetResultSTA(sCmdData pResult, int pState, bool pIsVacOn, bool pIsManual, bool pIsWaferExist)
        {
            pResult.Socket.Send(Encoding.ASCII.GetBytes(string.Format("@{0}{1}{2}{3}", pState, pIsVacOn ? 1 : 0, pIsManual ? 1 : 0, pIsWaferExist ? 1 : 0)));
            pResult.Dispose();
        }
        public void SetResultWCK(sCmdData pResult, bool pIsWaferExist)
        {
            pResult.Socket.Send(Encoding.ASCII.GetBytes(string.Format("@{0}", pIsWaferExist ? "EXT" : "NOT")));
            pResult.Dispose();
        }
        public void SetResult(sCmdData pResult)
        {
            pResult.Socket.Send(Encoding.ASCII.GetBytes(pResult.Result));
            pResult.Dispose();
        }

        //public void SetResultRST(sCmdData pResult)
        //{
        //    pResult.Socket.Send(Encoding.ASCII.GetBytes(pResult.Result));
        //}
        //public void SetResultHOM(sCmdData pResult)
        //{
        //    pResult.Socket.Send(Encoding.ASCII.GetBytes(pResult.Result));
        //}
        //public void SetResultVON(sCmdData pResult)
        //{
        //    pResult.Socket.Send(Encoding.ASCII.GetBytes(pResult.Result));
        //}
        //public void SetResultVOF(sCmdData pResult)
        //{
        //    pResult.Socket.Send(Encoding.ASCII.GetBytes(pResult.Result));
        //}
        //public void SetResultTRR(sCmdData pResult)
        //{
        //    pResult.Socket.Send(Encoding.ASCII.GetBytes(pResult.Result));
        //}
        //public void SetResultTLL(sCmdData pResult)
        //{
        //    pResult.Socket.Send(Encoding.ASCII.GetBytes(pResult.Result));
        //}
        //public void SetResultAUT(sCmdData pResult)
        //{
        //    pResult.Socket.Send(Encoding.ASCII.GetBytes(pResult.Result));
        //}
        //public void SetResultMAN(sCmdData pResult)
        //{
        //    pResult.Socket.Send(Encoding.ASCII.GetBytes(pResult.Result));
        //}
        //public void SetResultAYR(sCmdData pResult)
        //{
        //    pResult.Socket.Send(Encoding.ASCII.GetBytes(pResult.Result));
        //}
        //public void SetResultRCP(sCmdData pResult)
        //{
        //    pResult.Socket.Send(Encoding.ASCII.GetBytes(pResult.Result));
        //}
        //public void SetResultINT(sCmdData pResult)
        //{
        //    pResult.Socket.Send(Encoding.ASCII.GetBytes(pResult.Result));
        //}
        
        private void Process()
        {
            while(IsDisposed == false)
            {
                if(mReceivedDataQueue.Count > 0)
                {
                    if(mReceivedDataQueue.TryDequeue( out sCmdData receivedData))
                    {
                        string ackStr = $"<{receivedData.Command}";
                        receivedData.Socket.Send(Encoding.ASCII.GetBytes(ackStr));
                        CommandEvent?.Invoke(this, receivedData);
                    }
                }
                Thread.Sleep(1);
            }
        }

	}
}
