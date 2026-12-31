
namespace DBProc.SysConfig
{
    public class cDBUserProc : cDBProcBase<cDBUserProc.cData>
    {
        [cDBTable("TB_USER")]
        public class cData : cDBDataBase
        {
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string User        { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Level       { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Password    { get; set; }
        }

        #region < Singleton >
        private static readonly cDBUserProc mInstance = new cDBUserProc();
        public static cDBUserProc Instance { get { return mInstance; } }
        #endregion

        #region < Constructors >
        public cDBUserProc(){ }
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
