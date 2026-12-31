using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Prj
{
    public class Message
    {
        private Socket mSoket;
        private System.Text.Encoding mEncoder = null;
        private byte mWriteLineDelimiter;
        private bool mAutoTrim = false;

        public Socket Soket { get { return mSoket; } }
        public byte[] Data { get; private set; }
        public string MessageString
        {
            get
            {
                if (mAutoTrim)
                {
                    return mEncoder.GetString(Data).Trim();
                }

                return mEncoder.GetString(Data);
            }
        }
        internal Message(byte[] pData, Socket pSoket)
        {
            Data = pData;
            mSoket = pSoket;
            mEncoder = System.Text.Encoding.ASCII;
            mWriteLineDelimiter = 0x00;
        }

        internal Message(byte[] pData, Socket pSoket, System.Text.Encoding pStringEncoder, byte pLineDelimiter)
        {
            Data = pData;
            mSoket = pSoket;
            mEncoder = System.Text.Encoding.ASCII;
            mWriteLineDelimiter = pLineDelimiter;
        }

        internal Message(byte[] pData, Socket pSoket, System.Text.Encoding pStringEncoder, byte pLineDelimiter, bool pAutoTrim)
        {
            Data = pData;
            mSoket = pSoket;
            mEncoder = System.Text.Encoding.ASCII;
            mWriteLineDelimiter = pLineDelimiter;
            mAutoTrim = pAutoTrim;
        }

        public void Reply(byte[] pData)
        {
            Soket.Send(pData, pData.Length, SocketFlags.None);
        }

        public void Reply(string pData)
        {
            if (string.IsNullOrEmpty(pData)) { return; }
             Reply(mEncoder.GetBytes(pData));
        }

        public void ReplyLine(string pData)
        {
             if (string.IsNullOrEmpty(pData)) { return; }
             if (pData.LastOrDefault() != mWriteLineDelimiter)
             {
                 Reply(pData + mEncoder.GetString(new byte[] { mWriteLineDelimiter }));
             }
             else
             {
                 Reply(pData);
             }
        }
    }

}
