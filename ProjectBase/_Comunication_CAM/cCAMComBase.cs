using System;
using System.Reflection;
using System.Text.Json.Serialization;

namespace VisionBase._Comunication_CAM
{
    public class cCAMComBase
    {
        [JsonPropertyOrder(1)]
        [JsonPropertyName("Func")]
        public string Func { get; set; }

        [JsonPropertyOrder(2)]
        public string SensorIndex { get; set; }

        public cCAMComBase()
        {
            Func = cFuncAttribute.GetID(GetType());
        }
    }


    [AttributeUsage(AttributeTargets.Class)]
    public class cFuncAttribute : Attribute
    {
        public string Func { get; }

        public cFuncAttribute(string pFunc)
        {
            Func = pFunc;
        }

        public static string GetID(Type pType)
        {
            var attr = pType.GetCustomAttribute<cFuncAttribute>();
            return attr.Func;
        }
    }

}
