namespace DBProc.SysConfig
{
    public class cDBCameraProc : cDBProcBase<cDBCameraProc.cData>
    {
        [cDBTable("TB_CAMERA")]
        public class cData : cDBDataBase
        {
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, true , true, "")] public string ID                   { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, true, "")] public string CameraKey            { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string ControlGrabberKey   { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string CameraIndex         { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string CameraType          { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Heartbeat           { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string BufferCount         { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string ExposureMode        { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string ExposureTime        { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string TriggerMode         { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string TriggerSource       { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string TriggerSelector     { get; set; }

        }

        #region < Singleton >
        private static readonly cDBCameraProc mInstance = new cDBCameraProc();
        public static cDBCameraProc Instance { get { return mInstance; } }
        #endregion

        #region < Constructors >
        public cDBCameraProc(){ }
        #endregion

        #region < Public Methods >
        public void Initialize(string pFilePath, bool pIsKeepCon)
        {
            Query = new cSQLiteQueryProc(pFilePath,pIsKeepCon);
            if(IsTableExist() == false)
            {
                string createQuery = new cDBCameraProc  .cData().GetCreateQuery();
                Query.ExecuteNonQuery(createQuery);
            }

            base.Initialize(Query);


                
        }
        #endregion
    }
}
