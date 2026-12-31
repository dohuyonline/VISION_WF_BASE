using System;
using System.Reflection;
using ProjectCommon.Parameters;

namespace VisionBase
{
    [AttributeUsage(AttributeTargets.Field)]
    public class cParameterAttribute: Attribute
    {
        public cParameterAttribute(eParamType pType,string pDefaultValue, string pMin, string pMax)
        {
            Type         = pType        ;
            DefaultValue = pDefaultValue;
            Min          = pMin         ;
            Max          = pMax         ;
        }
        public eParamType Type        { get; private set; }
        public string     DefaultValue{ get; private set; }
        public string     Min         { get; private set; }
        public string     Max         { get; private set; }

        public static cParameterAttribute GetAttribute(Enum p)
        {
            Type type = p.GetType();
            MemberInfo info = type.GetField(Enum.GetName(type, p));
            var attr = GetCustomAttribute(info, typeof(cParameterAttribute));
            return attr as cParameterAttribute;
        }

    }


}
