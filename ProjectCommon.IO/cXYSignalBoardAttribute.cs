using System;
using System.Reflection;
using SignalController;

namespace ProjectCommon.IO.Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
    public class cSignalBoardAttribute : Attribute
    {
        public eBoardType BoardType { get; private set; }
        public Type XBitDefined { get; private set; }
        public Type YBitDefined { get; private set; }

        public Type XWordDefined { get; private set; }
        public Type YWordDefined { get; private set; }

        public cSignalBoardAttribute(eBoardType pType, Type pXDefined, Type pYDefined)
        {
            BoardType = pType;
            XBitDefined = pXDefined;
            YBitDefined = pYDefined;
        }

        public cSignalBoardAttribute(eBoardType pType, Type pXDefined, Type pYDefined, Type pXWordDefined, Type pYWordDefined) :this(pType,pXDefined,pYDefined)
        {
            XWordDefined = pXWordDefined;
            YWordDefined = pYWordDefined;
        }

        public static cSignalBoardAttribute GetAttribute(Enum p)
        {
            Type type = p.GetType();
            MemberInfo info = type.GetField(Enum.GetName(type, p));
            var attr = GetCustomAttribute(info, typeof(cSignalBoardAttribute));
            return attr as cSignalBoardAttribute;
        }

    }

}
