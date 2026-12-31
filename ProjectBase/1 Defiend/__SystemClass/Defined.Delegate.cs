
namespace VisionBase
{


    public delegate void AlarmEventHandler(eAlarm pAlarm, string pTag, string pLogText);

    public delegate bool BeforAlarmEventHandler(int pAlarm);

    public delegate bool InterLockCheck(string pMsgBuffer);

    public delegate bool CheckCollision(string pAxisKey);


   public delegate TReturn TEventHandler<TEventArgs,TReturn>(object sender, TEventArgs pE);
   public delegate TReturn TEventHandler<TEventArg1,TEventArg2,TReturn>(object sender, TEventArg1 pE1, TEventArg1 pE2);

}
