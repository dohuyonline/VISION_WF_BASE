
namespace DBProc.SysConfig
{
    public class cDBAlarmProc : cDBProcBase<cDBAlarmProc.cData>
    {
        [cDBTable("TB_ALARM")]
        public class cData : cDBDataBase
        {
            [cDBField(cDBFieldAttribute.eDataType.INTEGER, 0, true , true , "")] public string AlarmNumber      { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT   , 0, false, false, "")] public string AlarmLevel       { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT   , 0, false, false, "")] public string Enable           { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT   , 0, false, false, "")] public string Kind             { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT   , 0, false, false, "")] public string Text             { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT   , 0, false, false, "")] public string Discription      { get; set; }

            [cDBField(cDBFieldAttribute.eDataType.TEXT   , 0, false, false, "")] public string ImageData { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT   , 0, false, false, "")] public string SolutionTreeText { get; set; }


            public cData()
            {
                //Level = 
                Enable = "True";
                Kind   = "Machine";
            }
            public override string ToString()
            {
                return string.Format("{0}, {1}, {2}, {3}, {4}, {5}",
                    AlarmNumber ,
                    AlarmLevel       ,
                    Enable      ,
                    Kind        ,
                    Text        ,
                    Discription);
                //return base.ToString();
            }
        }

        #region < Singleton >
        private static readonly cDBAlarmProc mInstance = new cDBAlarmProc();
        public static cDBAlarmProc Instance { get { return mInstance; } }
        #endregion

        #region < Constructors >
        public cDBAlarmProc(){ }
        #endregion

        #region < Public Methods >
        public void Initialize(string pFilePath, bool pIsKeepCon)
        {
            Query = new cSQLiteQueryProc(pFilePath,pIsKeepCon);
            base.Initialize(Query);
        }
        #endregion

    }
}
