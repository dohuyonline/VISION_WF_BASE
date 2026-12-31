
namespace DBProc.SysConfig
{
    public class cDBSVirtualBase : cDBProcBase<cDBSVirtualBase.cData>
    {
        public class cData : cDBDataBase
        {

            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, true , "")] public string Part             { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, true , "")] public string ID               { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, true , true , "")] public string Key              { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, true , "")] public string Name             { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Visible          { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Enable           { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Revers           { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Timeout          { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string LinkText         { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string OnDelay          { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string OffDelay         { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string OnCheckInput     { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string OffCheckInput    { get; set; }

            public bool Compare(cData data)
            {
                if(Part         != data.Part    ) return false;
                if(ID           != data.ID      ) return false;
                if(Key          != data.Key     ) return false;
                if(Name         != data.Name    ) return false;
                if(Visible      != data.Visible ) return false;
                if(Enable       != data.Enable  ) return false;
                if(Revers       != data.Revers  ) return false;
                if(Timeout      != data.Timeout ) return false;
                if(LinkText     != data.LinkText) return false;

                if (string.IsNullOrWhiteSpace(data.OnDelay      ) == false && OnDelay       != data.OnDelay      ) return false;
                if (string.IsNullOrWhiteSpace(data.OffDelay     ) == false && OffDelay      != data.OffDelay     ) return false;
                if (string.IsNullOrWhiteSpace(data.OnCheckInput ) == false && OnCheckInput  != data.OnCheckInput ) return false;
                if (string.IsNullOrWhiteSpace(data.OffCheckInput) == false && OffCheckInput != data.OffCheckInput) return false;

                return true;
            }

        }
        public cDBSVirtualBase(string pTableName) : base(pTableName) { } 
    }
}
