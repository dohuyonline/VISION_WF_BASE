using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace ProjectCommon.Parameters
{
    public class cParameterGroup : IEnumerable
    {
        private readonly List<cDataStruct> mDataList = new List<cDataStruct>();

        public cDataStruct this[string pKey]
        {
            get
            {
                return mDataList.FirstOrDefault(p => p.Key == pKey);
            }
        }
        public cDataStruct this[Enum pKey]
        {
            get
            {
                return this[pKey.ToString()];
            }
        }

        public cDataStruct this[int pIdx]
        {
            get
            {
                return mDataList[pIdx];
            }
        }

        
        public string GroupKey { get; private set; }

        public int VisibleCount()
        {
            int cnt = mDataList.Count(p => (p as cParamOption).Visible);
            return cnt;
        }
        public cParameterGroup(string pKey)
        {
            GroupKey = pKey;
        }
        public IEnumerator GetEnumerator()
        {
            return mDataList.GetEnumerator();
        }

        public cParamOption GetOption(string pKey)
        {
            cDataStruct data = mDataList.FirstOrDefault(p => p.Key == pKey);
            cParamOption option = data as cParamOption;
            return option;
        }

        public void AddParameter(cDataStruct pData)
        {
            cDataStruct data = mDataList.FirstOrDefault(p => p.Key == pData.Key);
            if (data == null)
            {
                mDataList.Add(pData);
            }
            else
            {
                if (data is cParamOption option1 && pData is cParamOption option2)
                {
                    option1.Name         = option2.Name;
                    option1.Discription  = option2.Discription;
                    option1.Unit         = option2.Unit;
                    option1.AccessLevel  = option2.AccessLevel;
                    option1.UseUnderLine = option2.UseUnderLine;
                    option1.Visible      = option2.Visible;
                    option1.ParamType    = option2.ParamType;
                    option1.DetailType   = option2.DetailType;
                }
            }
        }

        public int Count()
        {
            return mDataList.Count;
        }

        public void Clear()
        {
            mDataList.Clear();
        }
    }
}
