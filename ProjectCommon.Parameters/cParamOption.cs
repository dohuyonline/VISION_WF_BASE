
using System;
using System.Net;
using VisionBase;

namespace ProjectCommon.Parameters
{
    public class cParamOption : cDataStruct
    {
        public string       Name          { get; set; }
        public string       Discription   { get; set; }
        public string       Unit          { get; set; }
        public eAccessLevel AccessLevel   { get; set; }
        public bool         UseUnderLine  { get; set; }
        public bool         Visible       { get; set; }
        public eParamType   ParamType     { get; set; }
        public string       DetailType    { get; set; }
        //public dynamic Max { get; set; }
        //public dynamic Min { get; set; }
        //public dynamic Default { get; set; }

        public cParamOption(string  pKey)
            : base(pKey)
        {

        }

        public override Type GetDataType()
        {
            switch (ParamType)
            {
                case eParamType.PATH_DIRECTORY:
                case eParamType.PATH_FILE     :
                case eParamType.STRING        : 
                case eParamType.COM_PORT        :
                    return typeof(string);
                case eParamType.COLOR         :
                case eParamType.INT           : return typeof(int);
                case eParamType.DOUBLE        : return typeof(double);
                case eParamType.BOOL          : return typeof(bool);
                case eParamType.IPv4          : return typeof(IPAddress);

                case eParamType.ENUM:
                    //_ = Type.GetType(DetailType);
                    Type t = typeof(eUnknownType);
                    return  t;
            }
            return null;
        }

       
    }
}
