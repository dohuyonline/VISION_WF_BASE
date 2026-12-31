namespace SignalController
{
    public class cOutputBitBeforeChangeEventArg
    {
        public ISignal Signal;
        public bool NewState;
        public bool IsCancel;

    }
    public delegate void OutBitStateChangeEventHandler(cOutputBitBeforeChangeEventArg pArg);

    public delegate void StateChangeEventHandler(string pGroupName, string pKey, bool pOldState, bool pNewState);

    public delegate void InputTimeoutEventHandler(int pInputNumber);
}