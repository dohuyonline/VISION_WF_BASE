using System;

namespace Utillity
{
    public class cCrc
    {
        public static byte[] Calculation(int[] Code)
        {
            int num1 = 0xffff;
            int num2 = 0xa001;
            int num3 = 1;
            int num5 = 0;
            byte[] buffer = new byte[2];
            Code[0] ^= num1;
            for (int i = 0; i < Code.Length; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    int num4 = Code[i] & num3;
                    if (num4 == 1)
                    {
                        Code[i] = Code[i] >> 1;
                        Code[i] ^= num2;
                    }
                    else
                    {
                        Code[i] = Code[i] >> 1;
                    }
                }
                if ((i + 1) < Code.Length)
                {
                    IntPtr ptr4;
                    Code[(int)(ptr4 = (IntPtr)(i + 1))] = Code[(int)ptr4] ^ Code[i];
                }
                else
                {
                    num5 = Code[i];
                }
            }
            buffer[0] = (byte)(num5 & 0xff);
            num5 >>= 8;
            buffer[1] = (byte)(num5 & 0xff);
            return buffer;
        }

        public static int ToASCIIConverter(char data)
        {
            if ((data >= '0') & (data <= '9'))
            {
                return (data - '0');
            }
            if ((data >= 'A') & (data <= 'F'))
            {
                return (data - '7');
            }
            if ((data >= 'a') & (data <= 'f'))
            {
                return (data - 'W');
            }
            return 0;
        }

        public static int[] ToASCIIConverterArr(char[] data)
        {
            int[] numArray = new int[data.Length];
            for (int i = 0; i < data.Length; i++)
            {
                if ((data[i] >= '0') & (data[i] <= '9'))
                {
                    numArray[i] = data[i] - '0';
                }
                else if ((data[i] >= 'A') & (data[i] <= 'F'))
                {
                    numArray[i] = data[i] - '7';
                }
                else if ((data[i] >= 'a') & (data[i] <= 'f'))
                {
                    numArray[i] = data[i] - 'W';
                }
            }
            return numArray;
        }
    }
}
