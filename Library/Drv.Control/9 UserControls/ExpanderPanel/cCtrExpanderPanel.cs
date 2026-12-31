using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Linq;


namespace Drv.Control
{
    public sealed class cCtrExpanderPanel : cCtrDoubleBufferPanel
    {
        private Color mClickColor = Color.Lime;

        private int mTitleHeight = 30;

        public bool ExtendOnlyOne { get; set; }

        public int TitleHeight
        {
            get { return mTitleHeight; }
            set
            {
                mTitleHeight = value;

                if (Items.Count == 0) return;
                foreach (cCtrExpanderItem item in Items) item.TitleHeight = mTitleHeight;
            }
        }

        [Category("Header"), Description(""), DesignerSerializationVisibility(DesignerSerializationVisibility.Content),
        Editor(typeof (cCustomCollectionEditor), typeof (UITypeEditor)), Browsable(true)]
        public cExpanderItemCollection Items { get; set; }

        public Color ClickColor { get { return mClickColor; } set { mClickColor = value; } }

        public cCtrExpanderPanel()
        {
            Items = new cExpanderItemCollection(this);
            AutoScroll = true;

            Items.ChangedEvent += ItemChangedEvent;
        }

        public event ChangedEventHandler ChangedEvent;

        public void ExpandAll()
        {
            SuspendLayout();
            if (Items.Count != 0) foreach (cCtrExpanderItem item in Items) item.Extend = true;
            ResumeLayout();
        }

        public void CollapseAll()
        {
            SuspendLayout();
            if (Items.Count != 0) foreach (cCtrExpanderItem item in Items) item.Extend = false;
            ResumeLayout();
        }

        public void CollapseAll(cCtrExpanderItem pExItem)
        {
            SuspendLayout();
            if (Items.Count != 0) foreach (cCtrExpanderItem item in Items) item.Extend = pExItem == item;
            ResumeLayout();
        }


        private void ItemChangedEvent(object pSource, cChangedEventArgs p)
        {
            if (p.ChangeType == eChangeType.Extend)
            {
                var item = pSource as cCtrExpanderItem;
                if (ExtendOnlyOne) if (item != null && item.Extend) foreach (var i in from cCtrExpanderItem i in Items where !pSource.Equals(i) select i) i.Extend = false;

                p.Index = Items.GetItemIndex(item);
            }
            else if(p.ChangeType == eChangeType.Clear)
            {

                
            }

            ChangedEvent?.Invoke(pSource, p);
        }
    }
}