
namespace DBProc.SysConfig
{
    public class cDBAccessProc : cDBProcBase<cDBAccessProc.cData>
    {
        [cDBTable("TB_ACCESS")]
        public class cData : cDBDataBase
        {
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string MainMenu { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string SubMenu  { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Level    { get; set; }
        }

        #region < Singleton >
        private static readonly cDBAccessProc mInstance = new cDBAccessProc();
        public static cDBAccessProc Instance { get { return mInstance; } }
        #endregion

        #region < Constructors >
        public cDBAccessProc() { }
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
