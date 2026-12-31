
namespace DBProc.SysConfig
{
    public class cDBSBoardProc : cDBProcBase<cDBSBoardProc.cData>
    {
        [cDBTable("TB_SIG_BOARD")]
        public class cData : cDBDataBase
        {
            
            [cDBField(cDBFieldAttribute.eDataType.TEXT   , 0, true , true , "")] public string ID          { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT   , 0, false, false, "")] public string BoardType   { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT   , 0, false, true , "")] public string Key         { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.INTEGER, 0, false, false, "")] public string BitXCount   { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.INTEGER, 0, false, false, "")] public string BitYCount   { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT   , 0, false, false, "")] public string Parameter1  { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT   , 0, false, false, "")] public string Parameter2  { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT   , 0, false, false, "")] public string Parameter3  { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT   , 0, false, false, "")] public string Parameter4  { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT   , 0, false, false, "")] public string Parameter5  { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT   , 0, false, false, "")] public string Parameter6  { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT   , 0, false, false, "")] public string Parameter7  { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT   , 0, false, false, "")] public string Parameter8  { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT   , 0, false, false, "")] public string Parameter9  { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT   , 0, false, false, "")] public string Parameter10 { get; set; }

            public override string ToString()
            {
                return Key;
            }
        }

        #region < Singleton >
        private static readonly cDBSBoardProc mInstance = new cDBSBoardProc();
        public static cDBSBoardProc Instance { get { return mInstance; } }
        #endregion

        #region < Constructors >
        public cDBSBoardProc(){ }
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
