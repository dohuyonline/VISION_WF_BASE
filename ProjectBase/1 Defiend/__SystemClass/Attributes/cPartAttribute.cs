using System;
using System.Reflection;

using VisionBase;

namespace IO
{
    [AttributeUsage(AttributeTargets.Field)]
    public class cPartAttribute : Attribute
    {
        public eParts Part { get; private set; }

        public cPartAttribute(eParts pParts)
        {
            Part = pParts; 
        }

        public static cPartAttribute GetAttribute(Enum p)
        {
            Type type = p.GetType();
            MemberInfo info = type.GetField(Enum.GetName(type, p));
            var attr = GetCustomAttribute(info, typeof(cPartAttribute));
            return (attr as cPartAttribute);
        }
    }
}
