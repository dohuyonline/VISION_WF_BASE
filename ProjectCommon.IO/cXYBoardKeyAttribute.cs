
using System;
using System.Reflection;

namespace ProjectCommon.IO.Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
    public class cXYBoardKeyAttribute: Attribute
    {
        public Enum     BoardKey       { get; private set; }

        public cXYBoardKeyAttribute(Enum pBoardKey)
        {
            BoardKey = pBoardKey;
        }

        public Enum GetBoardKey(Enum p)
        {
            Type type = p.GetType();
            MemberInfo info = type.GetField(Enum.GetName(type, p));
            var attr = GetCustomAttribute(info, typeof(cXYBoardKeyAttribute));

            return (attr as cXYBoardKeyAttribute).BoardKey;
        }
    }

}
