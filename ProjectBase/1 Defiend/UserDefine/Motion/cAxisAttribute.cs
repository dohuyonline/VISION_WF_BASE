using System;
using System.Reflection;

using VisionBase;

namespace Motion.UserDefine
{
    
    public class cAxisAttribute : Attribute
    {
        public eAxes Axis { get; private set; }

        public cAxisAttribute(eAxes pAxis)
        {
            Axis = pAxis; 
        }

        public static cAxisAttribute GetAttribute(Enum p)
        {
            Type        type = p.GetType();
            MemberInfo  info = type.GetField(Enum.GetName(type, p));
            var         attr = GetCustomAttribute(info, typeof(cAxisAttribute));
            return (attr as cAxisAttribute);
        }
    }
}
