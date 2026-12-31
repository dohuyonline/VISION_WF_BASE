
using System;
using System.Reflection;

namespace SignalController.Attributes
{
    public enum eWordAddressType
    {
        Bit,
        SByte ,
        Byte  ,
        Int16 ,
        UInt16,
        Int32 ,
        UInt32,
        Int64 ,
        UInt64,
        Single,
        Double,
        String,
    }

    [AttributeUsage(AttributeTargets.Field)]
    public class cAddressAttribute: Attribute
    {

        public string GroupName   { get; private set; }
        public int    BitAddress  { get; private set; }

        public int    WordAddress { get; private set; } = -1;
        public int    WordLength  { get; private set; } = 1;

        public string AddressName { get; private set; }

        public eWordAddressType Type { get; private set; }

        public string Format { get; private set; }
        public cAddressAttribute(int pBitAddress, object pGroupName, eWordAddressType pType , int pWordLength = 0, string pFormat = null)
        {
            GroupName = pGroupName.ToString();
            BitAddress = pBitAddress;
            Type = pType;


            WordLength = pWordLength;
            Format = pFormat;

            if (pType == eWordAddressType.SByte ) WordLength = 1;
            else if (pType == eWordAddressType.Byte  ) WordLength = 1;
            else if (pType == eWordAddressType.Int16 ) WordLength = 1;
            else if (pType == eWordAddressType.UInt16) WordLength = 1;
            else if (pType == eWordAddressType.Int32 ) WordLength = 2;
            else if (pType == eWordAddressType.UInt32) WordLength = 2;
            else if (pType == eWordAddressType.Int64 ) WordLength = 4;
            else if (pType == eWordAddressType.UInt64) WordLength = 4;
            else if (pType == eWordAddressType.Single) WordLength = 4;
            else if (pType == eWordAddressType.Double) WordLength = 8;

        }


        public cAddressAttribute(int pBitAddress, object pGroupName)
        {
            GroupName = pGroupName.ToString();
            BitAddress = pBitAddress;
            Type = eWordAddressType.Bit;
        }
        public cAddressAttribute(int pBitAddress, string pAddressName , object pGroupName)
        {
            GroupName = pGroupName.ToString();
            AddressName = pAddressName;
            BitAddress = pBitAddress;
        }


        public cAddressAttribute(int pBitAddress, string pGroupName)
        {
            GroupName = pGroupName.ToString();
            BitAddress = pBitAddress;
        }

        public cAddressAttribute(int pWordAddress, int pBitAddress, int pLenght, string pGroupName)
        {
            GroupName = pGroupName.ToString();
            WordAddress = pWordAddress;
            BitAddress = pBitAddress;
            WordLength = pLenght;
        }
        public cAddressAttribute(int pWordAddress, int pBitAddress, int pLenght, object pGroupName)
        {
            GroupName = pGroupName.ToString();
            WordAddress = pWordAddress;
            BitAddress = pBitAddress;
            WordLength = pLenght;
        }

        public static cAddressAttribute GetAttribute(Enum p)
        {
            if(p == null) return null;
            Type type = p.GetType();
            MemberInfo info = type.GetField(Enum.GetName(type, p));
            var attr = GetCustomAttribute(info, typeof(cAddressAttribute));///
           

            return attr as cAddressAttribute;
        }
    }

}
