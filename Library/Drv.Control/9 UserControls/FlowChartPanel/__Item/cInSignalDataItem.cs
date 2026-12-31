using System;

namespace FlowChartPanel
{

    public class cInSignalDataItem : cFlowItem
    {
        public string   BoardKey  { get; set; }
        public string   Key          { get; set; }
        public string   Name         { get; set; }
        public string   Group        { get; set; }
        public bool     ExtSignal    { get; set; }
        public int      CheckTimeout { get; set; }
        public bool     CheckValue   { get; set; }

        public cInSignalDataItem(string pBoardKey, string pKey, int pCheckTimeOut, string pName, string pGroup, bool pCheckValue)
        {
            BoardKey     = pBoardKey;
            Key          = pKey;
            Name         = pName;
            Group        = pGroup;
            CheckTimeout = pCheckTimeOut;
            CheckValue   = pCheckValue;
        }

        public cInSignalDataItem(Enum pBoardKey, Enum pGroup, Enum pName, bool pCheckValue, int pCheckTimeOut = 5000)
        {
            {
                BoardKey = pBoardKey.ToString();
                Key = pName.ToString();
                Name = pName.ToString();
                Group = pGroup.ToString();
                CheckTimeout = pCheckTimeOut;
                CheckValue = pCheckValue;
        }


    }
} }