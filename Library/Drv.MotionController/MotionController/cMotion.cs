using System;
using System.Collections.Generic;
using System.Linq;

using RobotController;

namespace MotionController
{
    /// <summary>
    /// 최상위 컨트롤러 클레스 다음과 같은 구로를 같는다
    /// MasterControl -> Controller -> Axes -> Axis1
    ///                             -> Axes -> Axis2
    ///                             -> ...
    ///               -> Controller -> Axes -> Axis1
    ///                             -> Axes -> Axis2
    ///                             -> ...          
    ///               -> ...
    /// </summary>
    public class cMotion : System.Collections.IEnumerable
    {
        #region < Singleton >
        private static readonly cMotion mInstance = new cMotion();
        public static cMotion Instance { get { return mInstance; } }
        #endregion

        #region # PUBLIC EVENTS #

        public event AxisMoveHandler BeforeMoveEvent;
        public event TEventHandler<string> RequestLogWriteEvent;

        /// <summary>
        /// 비상정지 상태 변경 발생시 발생
        /// </summary>
        public event EmergencyEventHandler EventChangedEmergency;

        /// <summary>
        /// 알람 이벤트
        /// </summary>
        public event MessageEventHandler EventAlarm;

        #endregion # PUBLIC EVENTS #

        #region # PRIVATE MEMBERS #
        /// <summary>
        /// 제어기 모니터링 쓰레드
        /// </summary>
        private System.Threading.Thread mMonitoringThread;

        /// <summary>
        /// 컨트롤러 리스트
        /// </summary>
        private readonly List<IController> mControllerList = new List<IController>();

        #endregion # PRIVATE MEMBERS #

        #region # PUBLIC PROPERTIES #

        private double mVelocityRate = 1;
        public double VelocityRate
        {
            get
            {
                if (mVelocityRate > 1) return 1;
                else return mVelocityRate;
            }
            set
            {
                mVelocityRate = value;
                if (mVelocityRate > 1) mVelocityRate = 1;
                foreach (IAxis axis in this)
                {
                    axis.VelocityRate = value;
                }
            }
        }
        public bool WasInitiated
        {
            get
            {
                foreach (IAxis axis in this)
                {
                    if (axis.WasInitiated == false) return false;
                }
                return true;
            }
        }
        /// <summary>
        /// 모든축 Enable 상태
        /// </summary>
        public bool EnableAll
        {
            get
            {
                if(mControllerList.Count == 0) return false;
                return mControllerList[0].GetStatusEnableAll();

                //return false;
            }
        }

        /// <summary>
        /// 컨트롤러에 연결된 축
        /// </summary>
        /// <param name="pAxisName">축의 이름</param>
        /// <returns>제어 축 반환</returns>
        public IAxis this[string pAxisName]
        {
            get
            {
                IAxis axis = mControllerList.Select(pCtr => pCtr.Axes[pAxisName]).FirstOrDefault(pAxis => pAxis != null);
                return axis;
            }
        }

        public IAxis this[Enum pAxis]
        {
            get
            {
                return this[pAxis.ToString()];
            }
        }


        /// <summary>
        /// 제어기의 비상정지 상태
        /// </summary>
        public bool IsEmergency
        {
            get
            { return mControllerList.Any(pCtr => pCtr.IsEmergency); }
        }

        public bool UseAlarmMonitoring {get;set;}
        public bool IsDisposed {get; private set;}
        #endregion # PUBLIC PROPERTIES #

        #region # CONSTRUCTOR & DESTRUCTOR #

        public cMotion()
        {

        }
        #endregion

        #region # PUBLIC METHODS #

        public bool Initialize(params cControllerData[] pDatas)
        {
            try
            {
                bool initComplete = false;
                for (int i = 0; i < pDatas.Length; i++)
                {
                    IController ctrTemp;

                    if (pDatas[i].ControllerType == eControllerType.AJIN)
                    {
                        ctrTemp = new Ajin.cAjinController();
                    }
                    else if (pDatas[i].ControllerType == eControllerType.EzMotionE)
                    {
                        ctrTemp = new EziMotionE.cEzControllerE();
                    }
                    else
                    {
                        ctrTemp = new cTestController();
                    }

                    initComplete = ctrTemp.Initialize(pDatas[i]);
                    mControllerList.Add(ctrTemp);

                    ctrTemp.BeforeMoveEvent += ctrTemp_BeforeMoveEvent;

                    ctrTemp.RequestLogWriteEvent +=CtrTemp_RequestLogWriteEvent;
                }

                mMonitoringThread = new System.Threading.Thread(Monitoring)
                {
                    IsBackground = true,
                    Name         = "Axis Alarm Monitoring"
                };
                mMonitoringThread.Start();

                return initComplete;
            }
            catch(Exception){ throw; }

        }

        private void CtrTemp_RequestLogWriteEvent(object sender, string e)
        {
            RequestLogWriteEvent?.Invoke(sender, e);
        }

        private void ctrTemp_BeforeMoveEvent(IAxis pSender, cMoveEventArg e)
        {
            BeforeMoveEvent?.Invoke(pSender, e);
        }

        /// <summary>
        /// Foreach 문을 사용하기 위한 함수
        /// </summary>
        /// <returns>축 1개씩 반환</returns>
        public System.Collections.IEnumerator GetEnumerator()
        {
            try
            {
                return mControllerList.SelectMany(pCtr => pCtr.Axes.Cast<IAxis>()).GetEnumerator();
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 지정된 축의 키값이 있는지 검사 하는 함수
        /// </summary>
        /// <param name="pKey">검사할 키 값</param>
        /// <returns>true = 이미 존재함, false = 존재하지 않음</returns>
        public bool ContainsAxisKey(string pKey)
        {
            try
            {
                return mControllerList.Select(pCtr => pCtr.Axes[pKey]).Any(pAxis => pAxis != null);
            }
            catch
            {
                return false;
            }

        }

        /// <summary>
        /// 컨트롤러 제어 인터페이스를 가져온다
        /// </summary>
        /// <param name="pName">컨트롤러 이름</param>
        /// <returns>제어할 컨트롤러</returns>
        public IController GetController(string pName)
        {
            try
            {
                return mControllerList.FirstOrDefault(pCtr => pCtr.Name == pName);
            }
            catch (Exception) { throw; }
        }

        /// <summary>
        /// 컨트롤러 제어 인터페이스를 가져온다
        /// </summary>
        /// <param name="pAxisName">축 이름</param>
        /// <returns>제어할 컨트롤러</returns>
        public IController GetControllerByAxis(string pAxisName)
        {
            try
            {
                return mControllerList.FirstOrDefault(pCtr => pCtr.Axes[pAxisName] != null);
            }
            catch (Exception) { throw; }
        }

        public IAxis GetAxis(string pAxisName)
        {
            try
            {
                IController ctr = GetControllerByAxis(pAxisName);
                return ctr.Axes[pAxisName];
            }
            catch (Exception) { throw; }
        }

        public IAxis GetAxis(Enum pAxisName)
        {
            return GetAxis(pAxisName.ToString());
        }

        /// <summary>
        /// 컨트롤러 제어 인터페이스를 가져온다
        /// </summary>
        /// <returns>제어할 컨트롤러</returns>
        public IController[] GetControllerAll()
        {
            try
            {
                return mControllerList.ToArray();
            }
            catch (Exception) { throw; }
        }

        /// <summary>
        /// 컨트롤러 제거 함수
        /// </summary>
        public void Dispose()
        {
            foreach (IController ctr in mControllerList) ctr.Dispose();
            IsDisposed = true;
        }

        #endregion # PUBLIC METHODS #

        private void Monitoring()
        {
            //1__1	Axis ('AxisNumber')'AxisName' Inposition Timeout 	Confirm
            //1__2	Axis ('AxisNumber')'AxisName' Servo Alarm	Error Release
            //1__3	Axis ('AxisNumber')'AxisName' Left Hw Limit -	Error Release
            //1__4	Axis ('AxisNumber')'AxisName' Right Hw Limit +	Error Release
            //1__5	Axis ('AxisNumber')'AxisName' Left Sw Limit -	Error Release
            //1__6	Axis ('AxisNumber')'AxisName' Right Sw Limit +	Error Release
            UseAlarmMonitoring = true;

            while (IsDisposed == false)
            {
                System.Threading.Thread.Sleep(500);
                if (EventAlarm == null) continue;
                if(UseAlarmMonitoring == false) continue;
                foreach (IAxis axis in this)
                {
                    sAxisSignalStatus state = axis.SignalStatus;
                    if (state.IsAlarm            ) EventAlarm(axis, 2, "");
                    if (state.NegativeLimitSwitch) EventAlarm(axis, 3, "");
                    if (state.PositiveLimitSwitch) EventAlarm(axis, 4, "");
                    if (state.NegativeSoftLimit  ) EventAlarm(axis, 5, "");
                    if (state.PositiveSoftLimit  ) EventAlarm(axis, 6, "");
                }
               
            }
        }

    }
}