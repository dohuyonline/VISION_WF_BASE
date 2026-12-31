using System;

namespace FlowChartPanel
{
    public class cOutSignalDataItem : cFlowItem
    {
        public string   BoardKey  { get; set; }
        public string   Key       { get; set; }
        public string   Name      { get; set; }
        public string   Group     { get; set; }
        public bool     ExtSignal { get; set; }
        public bool     Value     { get; set; }

        public cOutSignalDataItem(string pBoardKey, string pGroup, string pKey, string pName, bool pValue)
        {
            BoardKey = pBoardKey;
            Key      = pKey;
            Name     = pName;
            Group    = pGroup;
            Value    = pValue;
        }

        public cOutSignalDataItem(Enum pBoardKey,  Enum pGroup, Enum pName, bool pValue)
        {
            BoardKey = pBoardKey.ToString();
            Key = pName.ToString();
            Name = pName.ToString();
            Group = pGroup.ToString();
            Value = pValue;
        }


    }
}