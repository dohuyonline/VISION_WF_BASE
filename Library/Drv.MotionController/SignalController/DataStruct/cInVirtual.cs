namespace SignalController
{
    public class cInVirtual : cInSignalData
    {
        private readonly sLink[] mLink;

        public cInVirtual(sLink[] pLink)
        {
            mLink = pLink;
        }

        public override bool Get()
        {
            if(mLink == null) return false;
            else
            {
                bool resut = false;

                
                foreach(sLink link in mLink)
                {
                    ISignal sig = cSignal.Instance[link.BoardKey].GetSignalInput(link.Key);
                    if(sig == null) continue;

                    if(link.Option == -1) resut = sig.Get();
                    else if(link.Option == 0) resut = resut && sig.Get();
                    else resut = resut || sig.Get();
                }
                return resut;
            }
        }

        //public override int Get(int pHoldingTime)
        //{
        //    if(mLink == null) return -1;
        //    //return base.Get(pHoldingTime);
        //}


        
    }
}
