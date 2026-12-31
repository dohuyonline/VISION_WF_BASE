using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Prj
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class lfinePacket
    {
        #region < Properties >
        public byte Stx           { get; set; } = 0x02;
        public byte Channel       { get; set; } = 0x31;
        public byte Command       { get; set; }         //'o'출력ON, 'f'출력OFF, 'd'data전송
        public int Data           { get; set; }         //'0' ~'9' 4자리 십진수
        public byte Etx           { get; set; } = 0x03;

        #endregion

        #region < Constructors >
        public lfinePacket() { }
        public string Pack(int iChannel, int iVal)
        {
            Channel = Convert.ToByte(iChannel + 0x30);
            Command = Convert.ToByte('d');
            Data    = Convert.ToByte(iVal.ToString("0000")[0])          |
                      Convert.ToByte(iVal.ToString("0000")[1]) << 8     |
                      Convert.ToByte(iVal.ToString("0000")[2]) << 16    |
                      Convert.ToByte(iVal.ToString("0000")[3]) << 24    ;

            int size = Marshal.SizeOf(this);
            byte[] result = new byte[size];
            IntPtr buffer = Marshal.AllocHGlobal(size);
            Marshal.StructureToPtr(this, buffer, false);
            Marshal.Copy(buffer, result, 0, size);
            Marshal.FreeHGlobal(buffer);

            return Encoding.ASCII.GetString(result);
        }

        public string ON(int iChannel)
        {
            Channel = Convert.ToByte(iChannel + 0x30);
            Command = Convert.ToByte('o');
 

            int size = Marshal.SizeOf(this);
            byte[] result = new byte[size];
            IntPtr buffer = Marshal.AllocHGlobal(size);
            Marshal.StructureToPtr(this, buffer, false);
            Marshal.Copy(buffer, result, 0, size);
            Marshal.FreeHGlobal(buffer);

            return Encoding.ASCII.GetString(result);
        }

        public string OFF(int iChannel)
        {
            Channel = Convert.ToByte(iChannel + 0x30);
            Command = Convert.ToByte('f');
            int size = Marshal.SizeOf(this);
            byte[] result = new byte[size];
            IntPtr buffer = Marshal.AllocHGlobal(size);
            Marshal.StructureToPtr(this, buffer, false);
            Marshal.Copy(buffer, result, 0, size);
            Marshal.FreeHGlobal(buffer);

            return Encoding.ASCII.GetString(result);
        }
        public int PacketSize()
        {
            return Marshal.SizeOf(typeof(lfinePacket));;
        }
        #endregion
    }
}
