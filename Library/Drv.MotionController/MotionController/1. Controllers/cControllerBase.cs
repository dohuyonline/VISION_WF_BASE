using RobotController;
using System;

namespace MotionController
{
    public class cControllerBase
    {
        public event AxisMoveHandler BeforeMoveEvent;

        public event TEventHandler<string> RequestLogWriteEvent;

        /// <summary>
        /// 제어기의 비상 정지 상태
        /// </summary>
        public bool IsEmergency { get; protected set; }

        public bool IsDisposed { get; protected set; }

        /// <summary>
        /// 제어기 별칭
        /// </summary>
        public string Name { get; protected set; }

        /// <summary>
        /// 각각의 축을 묶고 있는 축관리 클레스
        /// </summary>
        public cAxes Axes { get; protected set; }

        /// <summary>
        /// 알람 이벤트
        /// </summary>
        public void RequestLogWrite(object sender, string pStr)
        {
            RequestLogWriteEvent?.Invoke(sender,pStr);
        }


        protected void Axis_BeforeMoveEvent(IAxis pSender, cMoveEventArg e)
        {
            BeforeMoveEvent?.Invoke(pSender, e);
        }
    }
}
