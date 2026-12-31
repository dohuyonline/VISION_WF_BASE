using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.Linq;
using System.Windows.Forms;

namespace MotionController
{
    namespace Ajin
    {
        /// <summary>
        /// 아진 로봇 컨트롤 제어기
        /// </summary>
        public class cAjinController : cControllerBase, IController
        {

            #region # OBSOLETE METHODS #

            //------------------------------------------------------------------------------------------------------------------------------------------//
            [Obsolete("사용하지 않음", false)]
            public void MultiMove(IAxis pAxis1, IAxis pAxis2, double pPos1, double pPos2, double pSpeed)
            {
            }

            [Obsolete("사용하지 않음", false)]
            public void CircleMove(IAxis pAxisX, IAxis pAxisY, double[] pStartPos, double[] pCenterPos, double pSpeed)
            {
            }

            //------------------------------------------------------------------------------------------------------------------------------------------//

            #endregion # OBSOLETE METHODS #

            #region # CONSTRUCTOR & DESTRUCTOR #

            /// <summary>
            /// 컨트롤러 생성자
            /// </summary>
            public cAjinController()
            {
                IsEmergency = false;
            }

            /// <summary>
            /// 통신 연결 종료 및 객체 제거
            /// </summary>
            public void Dispose()
            {
                CAXL.AxlClose();
            }

            #endregion # CONSTRUCTOR & DESTRUCTOR #

            #region # PUBLIC METHODS #

            /// <summary>
            /// Ezi 제어기 초기화 함수
            /// </summary>
            /// <param name="pInitializeData">EziInitializeData 형식의 초기화 데이터</param>
            /// <returns>초기화 성공 여부</returns>
            public bool Initialize(cControllerData pData)
            {
                //컨트롤러 연결
                Name = pData.ControllerName;

                try
                {
                 
                    bool initComplete = true;
                    //++ AXL(AjineXtek Library)을 사용가능하게 하고 장착된 보드들을 초기화합니다.
                    if (CAXL.AxlOpen(7) != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS) 
                    {
                        cPopupMsgBox.Show("Intialize Fail..!!");
                        initComplete = false;
                    }
                    //++ 지정한 Mot파일의 설정값들로 모션보드의 설정값들을 일괄변경 적용합니다.

                    Axes = new cAxes(this);
                    for (int i = 0; i < pData.AxisDatas.Length; i++)
                    {
                        IAxis Axis = new cAjinAxis(this, pData.AxisDatas[i]);
                        //CAXM.AxmMotSetAccelUnit(Axis.ID, (uint)AXT_MOTION_ACC_UNIT.UNIT_SEC2);
                        Axes.AddAxis(Axis);

                        Axis.BeforeMoveEvent += Axis_BeforeMoveEvent;
                    }

                   
                    return initComplete && LoadParameterAll(pData.InitData);
                }
                catch
                {
                    return false;
                }
            }


            public bool LoadParameterAll(string pfilePath)
            {
                //string AssemblyLocation = System.Reflection.Assembly.GetExecutingAssembly().Location.Substring(0,
                //               System.Reflection.Assembly.GetExecutingAssembly().Location.LastIndexOf("\\"));

                //// ※ [CAUTION] 아래와 다른 Mot파일(모션 설정파일)을 사용할 경우 경로를 변경하십시요.
                //String szFilePath = string.Format("{0}\\Motion.mot", AssemblyLocation);

                if (CAXM.AxmMotLoadParaAll(pfilePath) != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                {
                    cPopupMsgBox.Show("Mot File Not Found.");
                    return false;
                }
                else
                {
                   // SetSoftLimt();
                    return true;
                }
            }

            private void SetSoftLimt()
            {
                foreach (cBaseAxis axis in Axes)
                {
                    uint use = axis.SoftwareLimit.Use ? 1U : 0U;
                    uint stopMode = 0;
                    uint selection = 0;
                    CAXM.AxmSignalSetSoftLimit(axis.ID, use, stopMode, selection, axis.SoftwareLimit.Positive, axis.SoftwareLimit.Negative);
                }
            }

           /// <summary>
            /// 축의 Enable 상태를 모두 반환
            /// </summary>
            /// <returns></returns>
            public bool GetStatusEnableAll()
            {
                return Axes.Cast<Ajin.cAjinAxis>().Where(pAxis => pAxis.UsingAxisSafetyStatus.EnableCheck).All(pAxis => pAxis.AxisStatus.Enable);
            }

            /// <summary>
            /// 축의 에러 메시지를 가져온다
            /// </summary>
            /// <returns>현재 발생한 에러 메시지 배열</returns>
            public string[] GetStatusErrMsg()
            {
                System.Collections.Generic.List<string> msgList = new System.Collections.Generic.List<string>();

                foreach (string[] msg in Axes.Cast<Ajin.cAjinAxis>().Select(pAxis => pAxis.GetAxisAlarmString()).Where(pMsg => pMsg != null))
                {
                    msgList.AddRange(msg);
                }
                return msgList.ToArray();
            }
            #endregion # PUBLIC METHODS #
        }
    }
}
