using System.Collections.Generic;


namespace FlowChartPanel
{
    public class cFlowItemCollection : System.Collections.CollectionBase
    {
        #region # Members #
        private List<cFlowItem> mItems = new List<cFlowItem>(); 
        #endregion

        #region # Properties #

        public cFlowItemCollection ParentFlowItemCollection { get; set; }

        public cFunction ParentFunctionClass { get; set; }

        public cFlowItem[] ItemArray
        {
            get
            {
                return mItems.ToArray();
            }
            set
            {
                mItems.Clear();
                mItems = new List<cFlowItem>();
                mItems.AddRange(value);

            }
        }

        public new int Count
        {
            get { return mItems.Count; }
        } 
        #endregion

        #region # Constructor #
        public cFlowItemCollection(cFlowItemCollection pParent, cFunction pParentFunctionClass)
        {
            ParentFlowItemCollection = pParent;
            ParentFunctionClass = pParentFunctionClass;
        } 
        #endregion

        #region # Methods #
        public void Insert(int pIndex, cFlowItem pItem)
        {
            mItems.Insert(pIndex, pItem);
        }

        #region # Collection base interface Methods #

        /// <summary>
        /// Indexer
        /// </summary>
        public cFlowItem this[int pIndex]
        {
            get
            {
                if(pIndex < mItems.Count) return mItems[pIndex];
                else return null;
                
            }
        }
        public new System.Collections.IEnumerator GetEnumerator()
        {
            return mItems.GetEnumerator();
        }
        public int GetIndex(cFlowItem pItem)
        {
            if(pItem == null) return -1;
            for (int i = 0; i < mItems.Count; i++) if (pItem.Equals(mItems[i])) return i;

            return -1;
        }

        public void Add(cFlowItem pItem)
        {
            mItems.Add(pItem);

        }

        public void AddRange(cFlowItem[] pItems)
        {
            foreach (cFlowItem t in pItems) Add(t);
        }

        public new void RemoveAt(int pIndex)
        {
            mItems.RemoveAt(pIndex);
        }

        public void Remove(cFlowItem pIndex)
        {
            mItems.Remove(pIndex);
        }

        public new void Clear()
        {
            mItems.Clear();
        }

        #endregion 
        #endregion
    }
}