using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.Net.NetworkInformation;

namespace Drv.Control
{
    public partial class cPopupPingTest :Drv.Control.cThemedPopupForm
    {
        public static bool CheckPing(string IP)
        {
            try
            {
                if (IP == null) return true;
                using (Ping pingSender = new Ping())
                {
                    PingReply Pr = pingSender.Send(IP,500);

                    if (Pr.Status == IPStatus.Success) return true;
                }
            }
            catch { return false; }
            return false;
        }
        public static void ShowPingTest(string IP, string Title, bool IfSuccessfulClose)
        {
            using (cPopupPingTest t = new cPopupPingTest(IP, Title,IfSuccessfulClose))
            {
                t.ShowDialog();
            }
        }

        private bool mIfSuccessfulClose;
        private string mIP;
        
        AutoResetEvent mResetEvent = new AutoResetEvent(false);

        public cPopupPingTest(string IP,string Title ,bool IfSuccessfulClose)
        {
            InitializeComponent();

            this.mIP = IP;
            this.Text = Title;
            this.mIfSuccessfulClose = IfSuccessfulClose;
        }

        private void PingTest_Load(object sender, EventArgs e)
        {
           txtResponse.Clear();
           txtResponse.AppendText("Ping " + mIP + " with 32 bytes of data:\r\n\r\n");

            SendPing();
        }
        private void SendPing()
        {
            Ping pingSender = new Ping();

            pingSender.PingCompleted += new PingCompletedEventHandler(pingSender_Complete);

            byte[] packetData = Encoding.ASCII.GetBytes("................................");

            PingOptions packetOptions = new PingOptions(50, true);

            pingSender.SendAsync(mIP,1000, packetData, packetOptions, mResetEvent);
        }

        private void pingSender_Complete(object sender, PingCompletedEventArgs e)
        {
            if (e.Cancelled)
            {
               txtResponse.AppendText("Ping was canceled...\r\n");
                ((AutoResetEvent)e.UserState).Set();
            }
            else if (e.Error != null)
            {
                txtResponse.AppendText("An error occured: " + e.Error + "\r\n");

                // The main thread can resume
                ((AutoResetEvent)e.UserState).Set();
            }
            else
            {
                PingReply pingResponse = e.Reply;
                ShowPingResults(pingResponse);
            }
        }

        public void ShowPingResults(PingReply pingResponse)
        {
            if (txtResponse.IsDisposed) return;

            if (pingResponse == null)
            {

              txtResponse.AppendText("There was no response.\r\n\r\n");
                return;
            }
            else if (pingResponse.Status == IPStatus.Success)
            {
                if (mIfSuccessfulClose)
                {
                    this.Close();
                    return;
                }
                txtResponse.AppendText("Reply from " + pingResponse.Address.ToString() + ": bytes=" + pingResponse.Buffer.Length + " time=" + pingResponse.RoundtripTime + " TTL=" + pingResponse.Options.Ttl + "\r\n");
            }
            else
            {

                txtResponse.AppendText("Ping was unsuccessful: " + pingResponse.Status + "\r\n\r\n");
            }
            
            SendPing();
        }

    }
}
