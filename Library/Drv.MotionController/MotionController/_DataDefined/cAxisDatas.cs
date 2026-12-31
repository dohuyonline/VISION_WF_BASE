namespace MotionController
{
    public class cAxisHomeDatas
    {
        public double   Speed;
        public double   SearchSpeed;
        public int      Method;
        public int      Direction;
        public double   Offset;
        public double   Timeout;
    }
    public class cAxisDatas
    {

        public int ID;

        public string AxisName;

        public cSpeedData MaxSpeed;

        public sSoftwareLimit Limit;

        public double PulsePerRevolution;

        public cAxisHomeDatas AxisHomeDatas;

        public object[] Parameters;
    }
}
