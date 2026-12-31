using System;

namespace Drv.Util
{
    public class cConvert
    {
        /// <summary>
        /// String 값을 해당 타입으로 변경
        /// </summary>
        /// <param name="pValue">String Value</param>
        /// <param name="pType">변환할 타입</param>
        /// <returns>변환 실패시 Null</returns>
        public static object StringConvert(string pValue, Type pType)
        {
            try
            {
                object typeValue = null;

                if (pType == typeof(Int16))
                {
                    if (Int16.TryParse(pValue, out short bufferInt16))
                        typeValue = bufferInt16;
                }
                else if (pType == typeof(UInt16))
                {
                    if (UInt16.TryParse(pValue, out ushort bufferUInt16))
                        typeValue = bufferUInt16;
                }
                else if (pType == typeof(int))
                {
                    if (Int32.TryParse(pValue, out int bufferInt32))
                        typeValue = bufferInt32;
                }
                else if (pType == typeof(uint))
                {
                    if (UInt32.TryParse(pValue, out uint bufferUInt32))
                        typeValue = bufferUInt32;
                }
                else if (pType == typeof(long))
                {
                    if (Int64.TryParse(pValue, out long bufferInt64))
                        typeValue = bufferInt64;
                }
                else if (pType == typeof(ulong))
                {
                    if (ulong.TryParse(pValue, out ulong bufferUInt64))
                        typeValue = bufferUInt64;
                }
                else if (pType == typeof(float))
                {
                    if (Single.TryParse(pValue, out float bufferSingle))
                        typeValue = bufferSingle;
                }
                else if (pType == typeof(byte))
                {
                    if (Byte.TryParse(pValue, out byte bufferByte))
                        typeValue = bufferByte;
                }
                else if (pType == typeof(DateTime))
                {
                    if (DateTime.TryParse(pValue, out DateTime dt))
                        typeValue = dt;
                }
                else if (pType == typeof(bool))
                {
                    if (bool.TryParse(pValue, out bool bufferBool))
                        typeValue = bufferBool;
                }
                else if (pType == typeof(string))
                {
                    typeValue = pValue;
                }
                else
                {
                }
                return typeValue;
            }
            catch (Exception) { throw; }
        }
    }
}
