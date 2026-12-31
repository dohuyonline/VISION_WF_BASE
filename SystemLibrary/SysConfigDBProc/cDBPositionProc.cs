
namespace DBProc.SysConfig
{
    public class cDBPositionProc : cDBProcBase<cDBPositionProc.cData>
    {
        [cDBTable("TB_POSITION")]
        public class cData : cDBDataBase
        {
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, true , true , "")] public string ID               { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, true , "")] public string GroupKey          { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, true , "")] public string Name              { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, true , "")] public string Key               { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Discription       { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string AxisKey           { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string UseOffset         { get; set; } 
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string NegativeMaxOffset { get; set; } = "-1";
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string PositiveMaxOffset { get; set; } = "1";
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Velocity          { get; set; } = "1";
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Acceletation      { get; set; } = "1";
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Deceletation      { get; set; } = "1";

            public cData(){}
            public cData(string pKey)
            {
                ID                = "";
                GroupKey          = "";
                Name              = pKey;
                Key               = pKey;
                Discription       = "";
                AxisKey           = "";
                UseOffset         = "False";
                NegativeMaxOffset = "-10";
                PositiveMaxOffset = "10";
                Velocity          = "100";
                Acceletation      = "100";
                Deceletation      = "100";
            }
        }

        #region < Singleton >
        private static readonly cDBPositionProc mInstance = new cDBPositionProc();
        public static cDBPositionProc Instance { get { return mInstance; } }
        #endregion

        #region < Constructors >
        public cDBPositionProc(){ }
        #endregion

        #region < Public Methods >
        public void Initialize(string pFilePath, bool pIsKeepCon)
        {
            Query = new cSQLiteQueryProc(pFilePath,pIsKeepCon);
            base.Initialize(Query);
        }

        public cDBPositionProc.cData GetDataByKey(string pKey)
        {
            cDBPositionProc.cData[] result = GetRows(string.Format("Key = '{0}'",pKey));

            if(result == null || result.Length == 0) return null;
            else return result[0];
        }
        #endregion
    }
}
