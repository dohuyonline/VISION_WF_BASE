
using Drv.Net;

namespace Comunication
{
    public struct sCmdData
    {
        private bool mIsError;
        public  bool Vailid {get; private set;}

        public eCommand         Command    {get; private set;}
        public cTcpClientBase   Socket     {get; private set;}
        public string           Result     {get;         set;}
        public string           Arguments  {get;         set;}

        public bool             IsError
        {
            get
            {
                return mIsError;
            }
            set
            {
                mIsError = value;
                if(mIsError)
                {
                    Result  = $"@ERR";
                }
            }
        }
        
        public sCmdData(eCommand pCommand, cTcpClientBase pSocket)
        {
            Vailid     = true;
            mIsError = false;
            Command = pCommand;
            Socket  = pSocket;
            Result  = $"@{pCommand}";
            Arguments = "";
        }
        public void Dispose()
        {
            Vailid = false;
        }
    }
}
