namespace MotionController
{
    public enum eDefaultAixsAlarm
    {
        None = 0,
        Servo_Alarm = 0x01,
        NegativeLimit = 0x02,
        PositiveLimit = 0x04,
        NegativeSoftware_Limit = 0x08,
        PositiveSoftware_Limit = 0x10,
    }
    
}
