using System;


namespace MotionController
{
    public class cMotionControlerException : Exception
    {
        public cMotionControlerException(string pMessage)
            : base(pMessage)
        {
        }
    }
}