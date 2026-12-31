using System;

namespace ProjectCommon.Parameters
{
    [Serializable]
    public class cSaveDataStruct
    {
        public string GroupKey { get; set; }
        public cDataStruct[] Datas { get; set; }
    }
}
