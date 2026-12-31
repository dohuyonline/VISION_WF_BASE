
using System;

namespace SignalController.Attributes
{
    [AttributeUsage(AttributeTargets.Enum)]
    public class cXYDefineAttribute: Attribute
    {
        public string  BoardKey    { get; private set; }
        public eXYType Type        { get; private set; }

         public cXYDefineAttribute(string pBoardKey, eXYType pType)
        {
            BoardKey = pBoardKey;
            Type = pType;
        }

        public cXYDefineAttribute(Enum pBoardKey, eXYType pType): this(pBoardKey.ToString(), pType)
        {

        }

        public static cXYDefineAttribute GetAttribute(Type p)
        {
            
             return GetCustomAttribute(p,typeof(cXYDefineAttribute)) as cXYDefineAttribute;
        }
    }
}
