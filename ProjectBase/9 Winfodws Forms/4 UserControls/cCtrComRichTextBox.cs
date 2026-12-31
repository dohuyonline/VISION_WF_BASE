using Drv.Net;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VisionBase
{
    internal class cCtrComRichTextBox : RichTextBox
    {
        private cTcpClientBase mTpcCom = null;

        public cCtrComRichTextBox( )
        {
            ReadOnly = true;
        }


        public void SetTcpCom(cTcpClientBase pTpcCom)
        {
            if (pTpcCom == null && mTpcCom != null)
            {
                mTpcCom.ReceivedEvent -= MTpcCom_ReceivedEvent;
                mTpcCom.SendedEvent -= MTpcCom_SendedEvent;
                mTpcCom = null;

            }
            else if (pTpcCom != null)
            {
                mTpcCom = pTpcCom;
                mTpcCom.ReceivedEvent += MTpcCom_ReceivedEvent;
                mTpcCom.SendedEvent += MTpcCom_SendedEvent;
                mTpcCom.ConnectionChangedEvent += MTpcCom_ConnectionChangedEvent;
            }
            else 
            {
                return;
            }
        }

        private void MTpcCom_ConnectionChangedEvent(object sender, cTcpClientBase e)
        {
            if (e.IsConnected == false)
            {
                mTpcCom = null;
            }
        }

        private void MTpcCom_SendedEvent(object pSender, byte[] pData)
        {
            this.Invoke(new MethodInvoker(delegate ()
            {
                string msg = Encoding.Default.GetString(pData);
                int i = msg.Length;
                int start= TextLength;
                AppendText($"{msg}\r\n");
                Select(start, TextLength - start);
                SelectionColor = Color.Blue;
                SelectionAlignment = HorizontalAlignment.Left;
                SelectionLength = 0;

                SelectionStart = TextLength;
            }));
        }

        private void MTpcCom_ReceivedEvent(object pSender, byte[] pData)
        {
            try
            {
            this.Invoke(new MethodInvoker(delegate ()
            {
                string msg = Encoding.Default.GetString(pData);
                int start = TextLength;

                AppendText($"{msg}\r\n");
                Select(start, TextLength - start);
                SelectionColor = Color.Red;
                SelectionAlignment = HorizontalAlignment.Left;
                SelectionLength = 0;

                SelectionStart = TextLength;
            }));
            }
            catch{ }
        }
    }
}
