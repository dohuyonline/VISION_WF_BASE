
namespace DBProc.SysConfig
{
    public class cDBActionProc : cDBProcBase<cDBActionProc.cData>
    {
        [cDBTable("TB_SIG_ACTION")]
        public class cData : cDBDataBase
        {
            [cDBField(cDBFieldAttribute.eDataType.STRING, 0 , true , true , "")] public string Name { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.STRING, 20, false, true , "")] public string Part  { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.STRING, 0 , false, false, "")] public string XmlDataON    { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.STRING, 0 , false, false, "")] public string XmlDataOFF    { get; set; }
        }

        #region < Singleton >
        private static readonly cDBActionProc mInstance = new cDBActionProc();
        public static cDBActionProc Instance { get { return mInstance; } }
        #endregion

        #region < Constructors >
        public cDBActionProc() { }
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
