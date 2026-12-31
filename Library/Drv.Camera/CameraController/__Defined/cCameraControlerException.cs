using System;


namespace CameraController
{
    public class cCameraControlerException : Exception
    {
        public cCameraControlerException(string pMessage)
            : base(pMessage)
        {
        }
    }
}