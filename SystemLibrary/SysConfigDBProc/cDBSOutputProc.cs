
namespace DBProc.SysConfig
{
    public class cDBSOutputProc : cDBSignalBase
    {

        #region < Singleton >
        private static readonly cDBSOutputProc mInstance = new cDBSOutputProc();
        public static cDBSOutputProc Instance { get { return mInstance; } }
        #endregion

        #region < Constructors >
        public cDBSOutputProc():base("TB_SIG_OUTPUT") { }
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
