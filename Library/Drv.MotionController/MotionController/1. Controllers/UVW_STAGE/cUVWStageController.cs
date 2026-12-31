using System.Linq;
using System.Threading;

namespace MotionController
{
    public class cUVWStageController : cControllerBase, IController
    {
        private Thread mMotionThread;
        public cUVWStageController()
        {
            Axes = new cAxes(this);
        }

        /// <summary>
        /// 모든 축의 Enable상태 리턴
        /// </summary>
        /// <returns></returns>
        public bool GetStatusEnableAll()
        {
            if (Axes.Cast<IAxis>().Any(pAxis => pAxis.UsingAxisSafetyStatus.EnableCheck && !pAxis.AxisStatus.Enable)) return false;
            return true;
        }

        /// <summary>
        /// 각 축별 상태 에러 메시지 반환
        /// </summary>
        /// <returns></returns>
        public string[] GetStatusErrMsg()
        {
            return new string[0];
        }

        /// <summary>
        /// 제어기 초기화 및 연결
        /// </summary>
        /// <param name="pInitializeData">각 제어기에 맞는 초기화 데이터</param>
        /// <returns>초기화 성공 여부</returns>
        public bool Initialize(cControllerData pData)
        {
            //컨트롤러 연결
            Name = pData.ControllerName;

            for (int i = 0; i < pData.AxisDatas.Length; i++)
            {
                IAxis Axis = new cTestAxis(this, pData.AxisDatas[i]);
                Axes.AddAxis(Axis);
                Axis.BeforeMoveEvent += Axis_BeforeMoveEvent;
            }

            mMotionThread = new Thread(MotionThread)
            {
                IsBackground = true
            };
            
            mMotionThread.Start();

            return true;
        }

        /// <summary>
        /// 객체 제거
        /// </summary>
        public void Dispose()
        {
            IsDisposed = true;
            //foreach (cTestAxis axis in Axes) axis.();
        }

        public void MotionThread()
        {
            while (IsDisposed == false)
            {
                try
                {
                    foreach (cTestAxis axis in Axes) axis.Update();

                    Thread.Sleep(1);
                }
                catch { }
            }
        }
    }
}
