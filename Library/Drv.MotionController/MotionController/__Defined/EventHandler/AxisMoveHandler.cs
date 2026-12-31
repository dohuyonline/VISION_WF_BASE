namespace MotionController
{
    public class cMoveEventArg
    {
        public double TargetPosition;
        public bool   StopMotion;

    }

    public delegate void AxisMoveHandler(IAxis pSender,cMoveEventArg e);
}