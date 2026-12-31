
namespace DBProc.SysConfig
{
    public class cDBMBoardProc : cDBProcBase<cDBMBoardProc.cData>
    {
        [cDBTable("TB_M_BOARD")]
        public class cData : cDBDataBase
        {
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, true , true , "")] public string ID               { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, true , "")] public string ControlBoardType { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, true , "")] public string Key              { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Parameter1       { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Parameter2       { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Parameter3       { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Parameter4       { get; set; }
        }

        #region < Singleton >
        private static readonly cDBMBoardProc mInstance = new cDBMBoardProc();
        public static cDBMBoardProc Instance { get { return mInstance; } }
        #endregion

        #region < Constructors >
        public cDBMBoardProc(){ }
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
