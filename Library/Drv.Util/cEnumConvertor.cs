using System;
using System.Collections.Generic;
using System.Linq;

namespace Drv.Util
{
    /// <summary>
    /// Enum <> int 변환시 Boxing Unboxing을 최소화 하기 위해
    /// Enum Int값을 저장하고 꺼내쓰도록 구현된 클레스 
    /// </summary>
    public class cEnumConvertor
    {
        private static readonly Dictionary<Type,Dictionary<Enum,long>> mDataBuffer = new Dictionary<Type,Dictionary<Enum,long>>();

        private static readonly object mLockObject = new object();
        public static int ToInt(Enum pEnum) 
        {
            long l= ToLong(pEnum);
            return Convert.ToInt32(l);
        }

        public static long ToLong(Enum pEnum) 
        {

            Type enumType = pEnum.GetType();

            lock (mLockObject)
            {
                if (mDataBuffer.ContainsKey(enumType) == false)
                {
                    mDataBuffer.Add(enumType, new Dictionary<Enum, long>());
                }
            }

            if (mDataBuffer[enumType].ContainsKey(pEnum) == false)
            {
                try
                {
                    long enumValueLong = Convert.ToInt64(pEnum);
                    mDataBuffer[enumType]?.Add(pEnum, enumValueLong);
                }
                catch {return Convert.ToInt64(pEnum);  }
            }


            return mDataBuffer[enumType][pEnum];
        }

        public static T ToEnum<T>(long pValue) where T : struct,  IConvertible
        {
            Type enumType = typeof(T);

            if(enumType.BaseType != typeof(Enum)) return default;

            if (mDataBuffer.ContainsKey(enumType) == false)
            {
                mDataBuffer.Add(enumType, new Dictionary<Enum, long>());
            }

            if(mDataBuffer[enumType].ContainsValue(pValue) == false)
            {
                string enumName = Enum.GetName(typeof (T), pValue);

                if(enumName == null) return default;

                T TValue = (T) Convert.ChangeType(Enum.Parse(typeof (T), enumName), typeof (T));

                Enum enumValue = (Enum)Convert.ChangeType(TValue, typeof(T));
                
                mDataBuffer[enumType].Add(enumValue, pValue);
            }

            var key = mDataBuffer[enumType].FirstOrDefault( p => p.Value == pValue);

             T result = (T) Convert.ChangeType(key.Key, typeof (T));

            return result;
        }
    }
}
