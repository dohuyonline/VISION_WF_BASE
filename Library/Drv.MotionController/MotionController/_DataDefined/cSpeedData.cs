namespace MotionController
{
    public class cSpeedData
    {
        private double mRate = 1;
        private double mVelocity = 10;
        private double mAcceleration = 100;
        private double mDeceleration = 100;
        private double mJerk = 100;
        private double mKillDeceleration = 100;

        public double Rate
        {
            get => mRate > 1 ? 1 : mRate < 0.1 ? 0.1 : mRate;
            set => mRate = value > 1 ? 1 : value < 0.1 ? 0.1 : value;
        }

        public double Velocity         { get => mVelocity * Rate        ;  set => mVelocity = value;         }
        public double Acceleration     { get => mAcceleration * Rate    ;  set => mAcceleration = value;     }
        public double Deceleration     { get => mDeceleration * Rate    ;  set => mDeceleration = value;     }
        public double Jerk             { get => mJerk * Rate            ;  set => mJerk = value;             }
        public double KillDeceleration { get => mKillDeceleration * Rate;  set => mKillDeceleration = value; }

        public cSpeedData GetSpeed(double pVelPercentage, double pAccPercentage, double pDecPercentage)
        {
            if (pVelPercentage > 100) pAccPercentage = 100;
            else if (pVelPercentage <= 0) pAccPercentage = 1;

            if (pAccPercentage > 100) pAccPercentage = 100;
            else if (pAccPercentage <= 0) pAccPercentage = 1;

            if (pDecPercentage > 100) pDecPercentage = 100;
            else if (pDecPercentage <= 0) pDecPercentage = 1;

            cSpeedData speed = new cSpeedData
            {
                Velocity         = Velocity / 100 * pVelPercentage,
                Acceleration     = Acceleration / 100 * pAccPercentage,
                Deceleration     = Deceleration / 100 * pDecPercentage,
                Jerk             = Jerk / 100 * pAccPercentage,
                KillDeceleration = KillDeceleration / 100 * pDecPercentage
            };

            return speed;
        }

        public cSpeedData GetSpeed(double pPercentage)
        {
            if (pPercentage > 100) pPercentage = 100;
            else if (pPercentage <= 0) pPercentage = 0.01;

            cSpeedData speed = new cSpeedData
            {
                Velocity         = Velocity / 100 * pPercentage,
                Acceleration     = Acceleration / 100 * pPercentage,
                Deceleration     = Deceleration / 100 * pPercentage,
                Jerk             = Jerk / 100 * pPercentage,
                KillDeceleration = KillDeceleration / 100 * pPercentage
            };

            return speed;
        }
    }
}
