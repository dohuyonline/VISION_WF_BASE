using System.Collections.Generic;


namespace FlowChartPanel
{
    public class cSaveFunctionData
    {
        public string Name;

        public sSaveItemData[] Items;

        public cSaveFunctionData()
        {
        }
        public cSaveFunctionData(cFunction pFun)
        {
            Name = pFun.Name;

            List<sSaveItemData> list = new List<sSaveItemData>();
            foreach (cFlowItem item in pFun.Items.ItemArray)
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