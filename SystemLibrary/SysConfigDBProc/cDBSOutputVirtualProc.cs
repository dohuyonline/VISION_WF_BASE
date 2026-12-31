
namespace DBProc.SysConfig
{
    public class cDBSOutputVirtualProc : cDBSVirtualBase
    {
        #region < Singleton >
        private static readonly cDBSOutputVirtualProc mInstance = new cDBSOutputVirtualProc();
        public static cDBSOutputVirtualProc Instance { get { return mInstance; } }
        #endregion

        #region < Constructors >
        public cDBSOutputVirtualProc():base("TB_SIG_OUTPUT_VIRTUAL") { }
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
