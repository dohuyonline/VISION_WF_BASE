using System;
using System.Reflection;

namespace ProjectCommon.IO.Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
    public class cActionTypeAttribute : Attribute
    {
        public eActionType OFF { get; private set; }
        public eActionType ON  { get; private set; }

        public cActionTypeAttribute(eActionType pOn, eActionType pOFF)
        {
            ON  = pOn;
            OFF = pOFF;
        }

        public static cActionTypeAttribute GetAttribute(Enum p)
        {
            Type type = p.GetType();
            MemberInfo info = type.GetField(Enum.GetName(type, p));
            var attr = GetCustomAttribute(info, typeof(cActionTypeAttribute));
            return (attr as cActionTypeAttribute);
        }
    }
}
