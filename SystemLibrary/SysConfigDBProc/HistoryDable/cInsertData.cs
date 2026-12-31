namespace DBProc.SysConfig
{
    public class cInsertData
    {
        public readonly string[] DataKey;
        public readonly string[] Value;

        public cInsertData(string[] pDataKey, string[] pValue)
        {
            DataKey = pDataKey;
            Value = pValue;
        }
    }
}
