using System;


namespace FlowChartPanel
{
    public class cFunction : cFlowItem, ICloneable
    {
        public string Name;

        public cFlowItemCollection Items;
        private static object cAddressAttribute;

        public string FullPath
        {
            get
            {
                return GetParentName(this);
            }
        }

        private string GetParentName(cFunction pF)
        {
            if (pF == null) return "";
            string path = pF.Name;

            if (pF.Items.ParentFlowItemCollection != null)
            {
                return string.Format("{0} > {1}",
                    GetParentName(pF.Items.ParentFlowItemCollection.ParentFunctionClass), path);
            }
            return pF.Items.ParentFunctionClass.Name;
        }


        public cFunction(string pName, cFlowItemCollection pParent= null)
        {
            Name     = pName;
            Items    = new cFlowItemCollection(pParent, this);
            ItemType = eItemType.Function;
        }



        public object Clone()
        {
            cFunction f = new cFunction(Name, null) {Items = Items};
            return f;
        }

        public static cFunction ToFuction(cSaveFunctionData pData)
        {
            cFunction f = new cFunction(pData.Name, null);
            foreach (var item in pData.Items)
                switch (item.Type)
                {
                    case eItemType.Wait:
                        f.Items.Add(new cWait(Convert.ToInt32(item.DataString[0])));
                        break;

                    case eItemType.SetOutput:
                        f.Items.Add(new cOutSignalDataItem(item.DataString[0], item.DataString[3], item.DataString[1], item.DataString[2],
                                Convert.ToBoolean(item.DataString[4])));
                        break;

                    case eItemType.GetInput:
                        f.Items.Add(new cInSignalDataItem(item.DataString[0], item.DataString[1], Convert.ToInt32(item.DataString[2]),
                                item.DataString[3], item.DataString[4], Convert.ToBoolean(item.DataString[5])));
                        break;

                    case eItemType.Function:
                        f.Items.Add(ToFuction(f, item));
                        break;
                }

            return f;
        }

        public static cFunction ToFuction(cFunction pParent, sSaveItemData pData)
        {
            var f = new cFunction(pData.DataString[0], pParent.Items);

            foreach (var item in pData.Items)
                switch (item.Type)
                {
                    case eItemType.Wait:
                        f.Items.Add(new cWait(Convert.ToInt32(item.DataString[0])));
                        break;

                    case eItemType.SetOutput:
                        f.Items.Add(new cOutSignalDataItem(item.DataString[0], item.DataString[3], item.DataString[1], item.DataString[2],
                                Convert.ToBoolean(item.DataString[4])));
                        break;

                    case eItemType.GetInput:
                        f.Items.Add(new cInSignalDataItem(item.DataString[0], item.DataString[1], Convert.ToInt32(item.DataString[2]),
                                item.DataString[3], item.DataString[4], Convert.ToBoolean(item.DataString[5])));
                        break;

                    case eItemType.Function:
                        f.Items.Add(ToFuction(f, item));
                        break;
                }

            return f;
        }
    }
}