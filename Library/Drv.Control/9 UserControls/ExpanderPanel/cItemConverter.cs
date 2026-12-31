using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;


namespace Drv.Control
{
    public class cItemConverter : TypeConverter
    {
        /// <summary>
        ///     Required for correct collection editor use
        /// </summary>
        /// <param name="pContext"></param>
        /// <param name="pDestinationType"></param>
        /// <returns></returns>
        public override bool CanConvertTo(ITypeDescriptorContext pContext, Type pDestinationType)
        {
            if (pDestinationType == typeof (InstanceDescriptor)) return true;
            return base.CanConvertTo(pContext, pDestinationType);
        }

        /// <summary>
        ///     Required for correct collection editor use
        /// </summary>
        /// <param name="pContext"></param>
        /// <param name="pCulture"></param>
        /// <param name="pValue"></param>
        /// <param name="pDestinationType"></param>
        /// <returns></returns>
        public override object ConvertTo(ITypeDescriptorContext pContext, CultureInfo pCulture, object pValue,
                                         Type pDestinationType)
        {
            if (pDestinationType != typeof (InstanceDescriptor) || !(pValue is cCtrExpanderItem)) return base.ConvertTo(pContext, pCulture, pValue, pDestinationType);
            //ExpanderItem Item = (ExpanderItem)value;

            var ci = typeof (cCtrExpanderItem).GetConstructor(new Type[] {});
            if (ci != null) return new InstanceDescriptor(ci, null, false);
            return base.ConvertTo(pContext, pCulture, pValue, pDestinationType);
        }
    }
}