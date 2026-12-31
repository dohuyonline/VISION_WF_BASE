namespace Sequence
{
    public delegate void FlagOnHandshkeDelegate();

    public delegate bool GetHandshkeDelegate();

    public delegate void SetHandshkeDelegate(bool pIsOn);

    public delegate void SendDataDelegate(dynamic pData);

    public delegate bool[] GetCellExistInTrayDelegate();

    public class cHandShake
    {
        public bool Able { get; private set; }
        public bool Start { get; private set; }
        public bool Release { get; private set; }
        public bool Complete { get; private set; }
        public dynamic Data { get; private set; }

        public GetHandshkeDelegate GetMateAble;
        public GetHandshkeDelegate GetMateStart;
        public GetHandshkeDelegate GetMateRelease;
        public GetHandshkeDelegate GetMateComplete;

        public object GetReceiveData() { return Data; }

        public SendDataDelegate SendData;

        public void SetAble(bool pOn) { Able = pOn; }
        public void SetStart(bool pOn) { Start = pOn; }
        public void SetRelease(bool pOn) { Release = pOn; }

        public void SetComplete(bool pOn) { Complete = pOn; }

        public void SetSendData(object pData)
        {
            Data = pData;
            SendData(pData);
        }

        public void Clear()
        {
            SetAble(false);
            SetStart(false);
            SetRelease(false);
            SetComplete(false);
            Data = null;
        }

    }
}