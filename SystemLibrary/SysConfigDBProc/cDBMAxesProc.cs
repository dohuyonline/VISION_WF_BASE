
namespace DBProc.SysConfig
{
    public class cDBMAxesProc : cDBProcBase<cDBMAxesProc.cData>
    {
        [cDBTable("TB_M_AXES")]
        public class cData : cDBDataBase
        {
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, true , true , "")] public string ID                       { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, true , "")] public string AxisKey                  { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string ControlBoardKey          { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string AxisIndex                { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string MotorType                { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string EncoderType              { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string PulsePerRev              { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string UseNegativeLimitHW       { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string UsePositiveLimtHW        { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string UseNegativeLimitSW       { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string UsePositiveLimtSW        { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string NegativeSoftwareLimit    { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string PositiveSoftwareLimit    { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string HomeMethod               { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string HomeDirection            { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string HomeSpeed                { get; set; }

            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string HomeSearchSpeed          { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string HomeOffset               { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string HomingTimeout            { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string MaxVelocity              { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string MaxAcceleration          { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string MaxDeceleration          { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string MaxJerk                  { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string MaxKillDeceleration      { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string UseEventBeforMove        { get; set; }
            
        }

        #region < Singleton >
        private static readonly cDBMAxesProc mInstance = new cDBMAxesProc();
        public static cDBMAxesProc Instance { get { return mInstance; } }
        #endregion

        #region < Constructors >
        public cDBMAxesProc(){ }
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
