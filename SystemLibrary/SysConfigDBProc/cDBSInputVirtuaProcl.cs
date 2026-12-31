
namespace DBProc.SysConfig
{

    public class cDBSInputVirtualProc : cDBSVirtualBase
    {

        #region < Singleton >
        private static readonly cDBSInputVirtualProc mInstance = new cDBSInputVirtualProc();
        public static cDBSInputVirtualProc Instance { get { return mInstance; } }
        #endregion

        #region < Constructors >
        public cDBSInputVirtualProc():base("TB_SIG_INPUT_VIRTUAL") { }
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
