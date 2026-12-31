using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Drv.Net
{
    public class cUdpClient
    {
        public class cReceiveResult
        {
            public readonly IPEndPoint  IpEnd;
            public readonly string      Msg;

            public cReceiveResult(IPEndPoint pIpEnd, string pMsg)
            {
                IpEnd = pIpEnd;
                Msg   = pMsg;
            }
        }

        public static IPAddress GetCurrentIPAddress()
        {
            IPAddress[] addrs = Dns.GetHostEntry(Dns.GetHostName()).AddressList;

            foreach (IPAddress ipAddr in addrs)
            {
                if (ipAddr.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ipAddr;
                }
            }

            return null;
        }

        public static void SendMessage(string pIp, int pPort, string pMsg)
        {
            using (UdpClient client = new UdpClient())
            {
                IPEndPoint ip = new IPEndPoint(IPAddress.Parse(pIp), pPort);
                client.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);

                byte[] bytes = Encoding.UTF8.GetBytes(pMsg);

                client.Send(bytes, bytes.Length, ip);
                client.Close();
            }
        }

        public static cReceiveResult ReceiveMessage(int pPort)
        {
            try
            {
                using (UdpClient ReceiveUdp = new UdpClient())
                {
                    ReceiveUdp.ExclusiveAddressUse = false;

                    ReceiveUdp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                    IPEndPoint ip = new IPEndPoint(IPAddress.Any, pPort);
                    ReceiveUdp.Client.Bind(ip);
                    IPEndPoint remoteEP = new IPEndPoint(IPAddress.None, 0);

                    byte[] bytes = ReceiveUdp.Receive(ref remoteEP);
                    string strResult = Encoding.UTF8.GetString(bytes);
                    return new cReceiveResult(remoteEP, strResult);
                }
            }
            catch (Exception)
            {
                return null;
            }

        }

        public static void BroadCastMessage(string pMessage,int pBindPort)
        {
            using (UdpClient client = new UdpClient())
            {
                IPEndPoint ip = new IPEndPoint(IPAddress.Parse("255.255.255.255"), pBindPort);
                client.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);

                byte[] bytes = Encoding.UTF8.GetBytes(pMessage);

                client.Send(bytes, bytes.Length, ip);
                client.Close();
            }
        }
    }
}
