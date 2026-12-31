
namespace DBProc.SysConfig
{
    public class cDBSignalBase : cDBProcBase<cDBSignalBase.cData>
    {
        public class cData : cDBDataBase
        {
            
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, true , true , "")] public string BoardID     { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, true , "")] public string Part        { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, true, "")]  public string Type { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string WordAddress { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string WordLength  { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, true , "")] public string BitAddress  { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string AddressName { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, true , true , "")] public string Key         { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, true , "")] public string Name        { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Visible     { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Enable      { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Revers      { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Timeout     { get; set; }

            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string AutoOff     { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string DryRunTime { get; set; }

            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string UseAlarm    { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string AlarmType   { get; set; } //IFON,IFOFF,CUSTOM
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string AlarmNumber { get; set; }


            //public bool Compare(cData data)
            //{

            //    if(BoardID     != data.BoardID) return false;
            //    if(GroupIndex  != data.GroupIndex ) return false;
            //    if(WordAddress != data.WordAddress) return false;
            //    if(WordLength  != data.WordLength ) return false;
            //    if(BitAddress  != data.BitAddress ) return false;
            //    if(AddressName != data.AddressName) return false;
            //    if(Key         != data.Key        ) return false;
            //    if(Name        != data.Name       ) return false;
            //    if(Visible     != data.Visible    ) return false;
            //    if(Enable      != data.Enable     ) return false;
            //    if(Revers      != data.Revers     ) return false;
            //    if(Timeout     != data.Timeout    ) return false;
            //    return true;
            //}
        }

        public cDBSignalBase(string pTableName) : base(pTableName) { } 
    }
}
