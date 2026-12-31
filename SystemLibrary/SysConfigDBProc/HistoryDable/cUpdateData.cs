namespace DBProc.SysConfig
{
    public class cUpdateData
    {
        public string PrmaryKey;
        public readonly string[] DataKey;
        public readonly string[] Value;

        public cUpdateData(string pPrmaryKey, string[] pDataKey, string[] pValue)
        {
            PrmaryKey = pPrmaryKey;
            DataKey = pDataKey;
            Value = pValue;
        }
    }
}
