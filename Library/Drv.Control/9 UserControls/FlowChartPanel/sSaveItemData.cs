using System.Collections.Generic;


namespace FlowChartPanel
{
    public struct sSaveItemData
    {
        public eItemType Type;

        public string[] DataString;

        public sSaveItemData[] Items;

        public void Init()
        {
            DataString = null;
           
        }

        public sSaveItemData(cOutSignalDataItem pOut)
        {

            Type = eItemType.SetOutput;

            DataString = new[] {pOut.BoardKey, pOut.Key,pOut.Name, pOut.Group, pOut.Value.ToString() };
            Items = null;
           
        }


        public sSaveItemData(cInSignalDataItem pIn)
        {
            Type = eItemType.GetInput;

            DataString = new[] {pIn.BoardKey, pIn.Key, pIn.CheckTimeout.ToString(), pIn.Name,pIn.Group, pIn.CheckValue.ToString() };

            Items = null;
        }

        public sSaveItemData(cWait pDelay)
        {
            Type = eItemType.Wait;

            DataString = new[] { pDelay.Time.ToString() };
            Items = null;
        }

        public sSaveItemData(cFunction pF)
        {
            Type = eItemType.Function;

            DataString = new[] { pF.Name };

            List<sSaveItemData> list = new List<sSaveItemData>();

            foreach (cFlowItem item in pF.Items.ItemArray)
            {
                     if (item is cOutSignalDataItem) list.Add(new sSaveItemData(item as cOutSignalDataItem));
                else if (item is cInSignalDataItem ) list.Add(new sSaveItemData(item as cInSignalDataItem));
                else if (item is cWait             ) list.Add(new sSaveItemData(item as cWait));
                else if (item is cFunction         ) list.Add(new sSaveItemData(item as cFunction));
            }

            Items = list.ToArray();
        }

    }
}