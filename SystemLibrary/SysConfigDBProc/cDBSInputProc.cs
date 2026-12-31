
namespace DBProc.SysConfig
{
    public class cDBSInputProc : cDBSignalBase
    {
        #region < Singleton >
        private static readonly cDBSInputProc mInstance = new cDBSInputProc();
        public static cDBSInputProc Instance { get { return mInstance; } }
        #endregion

        #region < Constructors >
        public cDBSInputProc():base("TB_SIG_INPUT") { }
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
