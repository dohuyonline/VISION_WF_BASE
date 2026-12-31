using System;

namespace Utillity
{
    public class cBitCalculate
    {
        public static int ToInt32(params bool[] pBool)
        {
            int result = 0;

            for (int i = 0; i < pBool.Length; i++)
            {
                int temp = pBool[i] ? 1 : 0;

                result |= temp << i;
            }
            return result;
        }

        public static uint ToUInt32(params bool[] pBool)
        {
            uint result = 0;

            for (int i = 0; i < pBool.Length; i++)
            {
                uint temp = pBool[i] ? 1U : 0U;

                result |= temp << i;
            }
            return result;
        }

        public static bool[] ToBoolArray(int pValue,int pLength)
        {
            bool[] result = new bool[pLength];

            for (int i = 0; i < result.Length; i++)
            {
                int mask = 1 << i;

                result[i] = Convert.ToBoolean(pValue & mask);
            }
            return result;
        }


        #region < Short Type >
        public static bool GetBit(short[] self, int index)
        {
            if (index < 0) return false;

            int byteIndex = index / 16;
            int bitIndex = index % 16;
            if (self.Length > byteIndex) return GetBit(self[byteIndex], bitIndex);

            else return false;
        }

        public static bool GetBit(short self, int pBitIndex)
        {
            if (pBitIndex < 0) return false;
            short mask = (short)(1 << pBitIndex);
            return (self & mask) != 0;
        }
        /// <summary>
        /// 바이트 값에서 1개의 비트 값을 변경
        /// </summary>
        /// <param name="self">변경할 바이트 값</param>
        /// <param name="pBitIndex">비트 인덱스</param>
        /// <param name="pValue">변경할 값 true = 1, false = 0</param>
        /// <returns></returns>
        public static short SetBit(short self, int pBitIndex, bool pValue)
        {
            short mask = (short)(1 << pBitIndex);

            self = (short)(pValue ? (self | mask) : (self & ~mask));
            return self;
        }


        /// <summary>
        /// 바이트 배열에서 1개의 비트 값을 변경
        /// </summary>
        /// <param name="self">변경할 비트 배열</param>
        /// <param name="index">비트 인덱스</param>
        /// <param name="value">변경할 값 true = 1, false = 0</param>
        /// <returns></returns>
        public static short[] SetBit(short[] self, int index, bool value)
        {
            int byteIndex = index / 16;
            int bitIndex = index % 16;
            //short mask = (short)(1 << bitIndex);

            //self[byteIndex] = (byte)(value ? (self[byteIndex] | mask) : (self[byteIndex] & ~mask));

            self[byteIndex] = SetBit(self[byteIndex], bitIndex, value);
            return self;
        }
        #endregion

        #region < Byte Type >
        /// <summary>
        /// 바이트 배열에서 비트 1개 값을 가져옴
        /// </summary>
        /// <param name="self">바이트 배열</param>
        /// <param name="index">비트 인덱스</param>
        /// <returns>1 = TRUE, 0 =  FALSE</returns>
        public static bool GetBit(byte[] self, int index)
        {
            //if (index < 0) return false;
            int byteIndex = index / 8;
            int bitIndex = index % 8;
            if (self.Length > byteIndex) return GetBit(self[byteIndex], bitIndex);

            else return false;
        }
        /// <summary>
        /// 바이트 에서 비트 1개 값을 가져옴
        /// </summary>
        /// <param name="self">바이트 배열</param>
        /// <param name="index">비트 인덱스</param>
        /// <returns>1 = TRUE, 0 =  FALSE</returns>
        public static bool GetBit(byte self, int pBitIndex)
        {
            //if (pBitIndex < 0) return false;
            byte mask = (byte)(1 << pBitIndex);
            return (self & mask) != 0;
        }

        /// <summary>
        /// 바이트 값에서 1개의 비트 값을 변경
        /// </summary>
        /// <param name="self">변경할 바이트 값</param>
        /// <param name="pBitIndex">비트 인덱스</param>
        /// <param name="pValue">변경할 값 true = 1, false = 0</param>
        /// <returns></returns>
        public static byte SetBit(byte self, int pBitIndex, bool pValue)
        {
            byte mask = (byte)(1 << pBitIndex);

            self = (byte)(pValue ? (self | mask) : (self & ~mask));
            return self;
        }


        /// <summary>
        /// 바이트 배열에서 1개의 비트 값을 변경
        /// </summary>
        /// <param name="self">변경할 비트 배열</param>
        /// <param name="index">비트 인덱스</param>
        /// <param name="value">변경할 값 true = 1, false = 0</param>
        /// <returns></returns>
        public static byte[] SetBit(byte[] self, int index, bool value)
        {
            int byteIndex = index / 8;
            int bitIndex = index % 8;
            //byte mask = (byte)(1 << bitIndex);

            //self[byteIndex] = (byte)(value ? (self[byteIndex] | mask) : (self[byteIndex] & ~mask));

            self[byteIndex] = SetBit(self[byteIndex], bitIndex, value);
            return self;
        }
        #endregion

        #region < Uint Type >
        public static bool GetBit(uint self, int pBitIndex)
        {
            if (pBitIndex < 0) return false;
            uint mask = (uint)(1 << pBitIndex);
            return (self & mask) != 0;
        }
        
        public static uint SetBit(uint self, int pBitIndex, bool pValue)
        {
            uint mask = (uint)(1 << pBitIndex);
            self = pValue ? (self | mask) : (self & ~mask);
            return self;
        }


        public static bool GetBit(uint[] self, int pBitIndex)
        {
            int byteIndex = pBitIndex / 32;
            int bitIndex = pBitIndex % 32;

            return GetBit(self[byteIndex], bitIndex);
        }


        public static uint[] SetBit(uint[] self, int pBitIndex, bool pValue)
        {
            int byteIndex = pBitIndex / 32;
            int bitIndex = pBitIndex % 32;

            self[byteIndex] = SetBit(self[byteIndex], bitIndex, pValue);
            return self;
        } 
        #endregion

        #region < ushort Type >
        public static bool GetBit(ushort self, int pBitIndex)
        {
            if (pBitIndex < 0) return false;
            ushort mask = Convert.ToUInt16(1 << pBitIndex);
            return (self & mask) != 0;
        }


        public static ushort SetBit(ushort self, int pBitIndex, bool pValue)
        {
            var mask = (1 << pBitIndex);
            self = Convert.ToUInt16(pValue ? (self | mask) : (self & ~mask));
            return self;
        }


        public static bool GetBit(ushort[] self, int pBitIndex)
        {
            int byteIndex = pBitIndex / 16;
            int bitIndex = pBitIndex % 16;

            return GetBit(self[byteIndex], bitIndex);
        }


        public static ushort[] SetBit(ushort[] self, int pBitIndex, bool pValue)
        {
            int byteIndex = pBitIndex / 16;
            int bitIndex = pBitIndex % 16;

            self[byteIndex] = SetBit(self[byteIndex], bitIndex, pValue);
            return self;
        }
        #endregion
    }
}
