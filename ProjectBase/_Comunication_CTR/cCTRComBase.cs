using System;
using System.Reflection;
using System.Text.Json.Serialization;

namespace VisionBase._Comunication_CTR
{
    public class cCTRComBase
    {
        [JsonPropertyOrder(-10)]
        public string Version { get; set; } = "1.0";

        [JsonPropertyOrder(-9)]
        public string MessageId { get; set; } =
            Guid.NewGuid().ToString("N");

        [JsonPropertyOrder(-8)]
        public string MessageType { get; set; } = "Request";

        [JsonPropertyOrder(-7)]
        public string Command { get; set; } = "";

        [JsonPropertyOrder(-6)]
        public DateTimeOffset Timestamp { get; set; } =
            DateTimeOffset.Now;

        [JsonPropertyOrder(-5)]
        public string Source { get; set; } = "CONTROL";

        [JsonPropertyOrder(-4)]
        public string Target { get; set; } = "VISION";

        public string InspectionId { get; set; } = "";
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
