using System;
using System.ComponentModel;
using System.ComponentModel.Design;


namespace Drv.Control
{
    internal class cCustomCollectionEditor : CollectionEditor
    {
        private int mNUnique = 1;

        /// <summary>
        ///     Default Constructor for custom column collection editor
        /// </summary>
        /// <param name="pType"></param>
        public cCustomCollectionEditor(Type pType) : base(pType) { }

        /// <summary>
        ///     Called to edit a value in collection editor
        /// </summary>
        /// <param name="pContext"></param>
        /// <param name="pIsp"></param>
        /// <param name="pValue"></param>
        /// <returns></returns>
        public override object EditValue(ITypeDescriptorContext pContext, IServiceProvider pIsp, object pValue)
        {
            if (pContext == null) throw new NullReferenceException("pContext는 null일수 없습니다.");

            var originalControl = (cCtrExpanderPanel) pContext.Instance;

            var returnObject = base.EditValue(pContext, pIsp, pValue);

            originalControl.Invalidate(true);
            originalControl.Refresh(); //

            return returnObject;
        }

        /// <summary>
        ///     Creates a new instance of a column for custom collection
        /// </summary>
        /// <param name="pItemType"></param>
        /// <returns></returns>
        protected override object CreateInstance(Type pItemType)
        {
            // here we are making sure that we generate a unique column name every time
            object[] cols;
            string strTmpColName;
            do
            {
                strTmpColName = "ExpanderItem" + mNUnique;
                cols = GetItems(strTmpColName);

                mNUnique++;
            } while (cols.Length != 0);

            // instance the column and set its ident name
            var col = base.CreateInstance(pItemType);
            var expanderItem = (cCtrExpanderItem) col;
            if (expanderItem != null) expanderItem.Name = strTmpColName;

            return col;
        }
    }
}