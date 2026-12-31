namespace MotionController
{
    /// <summary>
    /// 컨트롤러 제어축의 베이스 클레스
    /// </summary>
    public class cBaseAxis
    {

        public event AxisMoveHandler BeforeMoveEvent;
        public event LogMessageEventHandler LogMessageEvent;

        public IController Master { get; protected set; }

        public string AxisName { get; protected set; }

        public int ID { get; protected set; }

        public double TargetPosition { get;  set; }

        public virtual sSoftwareLimit SoftwareLimit { get; set; }

        public virtual sAxisSafetyUsing UsingAxisSafetyStatus { get;  set; }

        public virtual bool WasInitiated { get; set; }

        public cSpeedData MaxSpeed { get; set; }

        public double PulsePerRevolution {get; protected set; }

        public cAxisDatas AxisDatas { get; protected set; }
        
        public double VelocityRate { get => MaxSpeed.Rate; set => MaxSpeed.Rate = value; }

        protected void MoveEvent(IAxis pSender, cMoveEventArg e)
        {
            BeforeMoveEvent?.Invoke(pSender, e);
        }

        protected void LogMessage(IAxis pSender, string e)
        {
            LogMessageEvent?.Invoke(pSender, e);
        }

        protected void CheckLimitBound(double pPos)
        {
            try
            {
                if (pPos >= SoftwareLimit.Positive)
                {
                    throw new cMotionControlerException(string.Format("Software Positiv(+) limit is {0}, so {1} can't move {2} position", SoftwareLimit.Positive, AxisName, pPos));
                }
                if (pPos <= SoftwareLimit.Negative)
                {
                    throw new cMotionControlerException(string.Format("Software Negative(-) limit is {0}, so {1} can't move {2} position", SoftwareLimit.Negative, AxisName, pPos));
                }
            }
            catch { throw; }
        }

        public  virtual double GetLoadRatio()
        {
            return 0;
        }
    }
}