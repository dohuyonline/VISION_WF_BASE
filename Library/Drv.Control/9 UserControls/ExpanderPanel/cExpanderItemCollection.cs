using System.Collections;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;


namespace Drv.Control
{
    public class cExpanderItemCollection : CollectionBase
    {
        public cExpanderItemCollection(cCtrExpanderPanel pParent) { Parent = pParent; }

        public event ChangedEventHandler ChangedEvent;

        public void Item_Changed(object pSource, cChangedEventArgs p)
        {
            ChangedEvent?.Invoke(pSource, p);
        }

        public void Reverse()
        {
            var temp = Parent.Controls.Cast<System.Windows.Forms.Control>().ToList();
            Parent.Controls.Clear();
            temp.Reverse();
            Parent.Controls.AddRange(temp.ToArray());
        }

        public void Add(cCtrExpanderItem pNewItem)
        {
            //foreach (System.Windows.Forms.Control ctr in Parent.Controls) ctr.Dock = System.Windows.Forms.DockStyle.None;

            Parent.Controls.Add(pNewItem);
            // foreach (System.Windows.Forms.Control ctr in Parent.Controls) ctr.Dock = System.Windows.Forms.DockStyle.Top;


            //NewItem.Parent = Parent;

            pNewItem.ChangedEvent += Item_Changed;

            //if (GetItemIndex(NewItem.Name) != -1) throw (new Exception("같은 이름의 ITEM이 존재 합니다"));
            var nIndex = List.Add(pNewItem);

            //Parent.Refresh();
            ChangedEvent?.Invoke(this, new cChangedEventArgs(eChangeType.CountChange, nIndex));
            if (Parent != null) pNewItem.Dock = DockStyle.Top;
        }


        //public GLColumn Add(string strColumnName, int nColumnWidth)
        //{
        //    GLColumn newColumn = new GLColumn();
        //    newColumn.Text = strColumnName;
        //    newColumn.Name = strColumnName;
        //    newColumn.Width = nColumnWidth;
        //    newColumn.State = ColumnStates.csNone;
        //    newColumn.TextAlignment = ContentAlignment.MiddleLeft;
        //    newColumn.Parent = Parent;

        //    Add(newColumn);

        //    return newColumn;
        //}

        //public GLColumn Add(string strColumnName, int nColumnWidth, HorizontalAlignment align)
        //{
        //    GLColumn newColumn = new GLColumn();
        //    newColumn.Text = strColumnName;
        //    newColumn.Name = strColumnName;
        //    newColumn.Width = nColumnWidth;
        //    newColumn.State = ColumnStates.csNone;
        //    newColumn.TextAlignment = ContentAlignment.MiddleLeft;

        //    Add(newColumn);

        //    return newColumn;
        //}


        public void AddRange(cCtrExpanderItem[] pItems)
        {
            lock (List.SyncRoot) { foreach (var t in pItems) Add(t); }
            Parent.Update();
            //Parent.Refresh();
        }


        public void Remove(int pIndex)
        {
            if (pIndex >= Count || pIndex < 0) return; // error

            List.RemoveAt(pIndex);

            ChangedEvent?.Invoke(this, new cChangedEventArgs(eChangeType.CountChange, pIndex));
            //  Parent.Refresh();
        }


        public new void Clear()
        {
            List.Clear();
            Parent.Controls.Clear();
            ChangedEvent?.Invoke(this,
                                 new cChangedEventArgs(eChangeType.Clear, -1));
        }

        #region VarsPropertiesAndEnums

        /// <summary>
        ///     pointer to parent
        /// </summary>
        [Description("Parent"), Browsable(false)]
        public cCtrExpanderPanel Parent { get; set; }


        /// <summary>
        ///     Indexer
        /// </summary>
        public cCtrExpanderItem this[int pIndex] { get { return List[pIndex] as cCtrExpanderItem; } }


        public cCtrExpanderItem this[string pName] { get { return (cCtrExpanderItem) List[GetItemIndex(pName)]; } }

        public int GetItemIndex(string pName)
        {
            for (var index = 0; index < List.Count; index++)
            {
                var item = (cCtrExpanderItem) List[index];
                if (item.Name == pName) return index;
            }

            return -1;
        }

        public int GetItemIndex(cCtrExpanderItem pItem)
        {
            for (var index = 0; index < List.Count; index++)
            {
                var item = (cCtrExpanderItem) List[index];
                if (item.Equals(pItem)) return index;
            }

            return -1;
        }

        #endregion
    }
}