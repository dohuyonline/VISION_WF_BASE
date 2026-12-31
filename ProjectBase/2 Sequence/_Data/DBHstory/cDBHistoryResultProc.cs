using DBProc;
using DBProc.SysConfig;

namespace VisionBase.Database
{

    public class cDBHistoryResultProc : cTaskBase<cDBHistoryResultProc.cData>
    {
        [cDBTable("TB_RESULTS")]
        public class cData : cDBDataBase
        {
            //  [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string INNERID { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, true, true, "")]   public string InnerID { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string ReelID { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string ReelStartTime { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string InspectionType { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Number { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Result { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string NgCode { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string NgText { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string ImageName { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string CropImageName { get; set; }

        }


        #region < Singleton >
        private static readonly cDBHistoryResultProc mInstance = new cDBHistoryResultProc();
        public static cDBHistoryResultProc Instance { get { return mInstance; } }
        #endregion

        int mInsertCount = 0;
        #region < Constructors >
        public cDBHistoryResultProc() : base("InnerID") { }
        #endregion


        #region < Public Methods >
        public void Initialize(string pFilePath, bool pIsKeepCon)
        {
            Query = new cSQLiteQueryProc(pFilePath,pIsKeepCon);
            base.Initialize(Query);
        }

        #endregion


        public override bool AddData(string pID)
        {
            cData data = new cData()
            {
                 InnerID= pID,
            };

            return Instance.InsertRow(data);

        }
    }
}
