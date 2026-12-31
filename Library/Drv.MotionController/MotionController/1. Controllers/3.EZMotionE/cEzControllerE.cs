using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.Linq;
using System.Net;
using System.Windows.Forms;
using FASTECH.EziPluseE;

namespace MotionController
{
    namespace EziMotionE
    {
        /// <summary>
        /// 아진 로봇 컨트롤 제어기
        /// </summary>
        public class cEzControllerE : cControllerBase, IController
        {
            public int BdID {get; private set;}
            public bool IsConnected {get; private set;}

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
            public cEzControllerE()
            {
                IsEmergency = false;
            }

            /// <summary>
            /// 통신 연결 종료 및 객체 제거
            /// </summary>
            public void Dispose()
            {
                
                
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
                    string[] datas = pData.InitData.Split(',');
                    string host = datas[0];
                    host = host.Substring(0, host.LastIndexOf('.'));
                    Axes = new cAxes(this);
                    for (int i = 0; i < pData.AxisDatas.Length; i++)
                    {
                        cEzAxisE Axis = new cEzAxisE(this, pData.AxisDatas[i], host);
                        Axes.AddAxis(Axis);
                        Axis.BeforeMoveEvent += Axis_BeforeMoveEvent;
                        Axis.LogMessageEvent += Axis_LogMessageEvent;

                    }
                    return true;

                }
                catch (Exception ex)
                {
                    cPopupMsgBox.Show(ex.Message + "\r\n" + ex.StackTrace);
                    return false;
                }
            }

            private void Axis_LogMessageEvent(IAxis sender, string pMsg)
            {
                RequestLogWrite(sender,pMsg);
            }

           /// <summary>
            /// 축의 Enable 상태를 모두 반환
            /// </summary>
            /// <returns></returns>
            public bool GetStatusEnableAll()
            {
                return Axes.Cast<cEzAxisE>().Where(pAxis => pAxis.UsingAxisSafetyStatus.EnableCheck).All(pAxis => pAxis.AxisStatus.Enable);
            }

            /// <summary>
            /// 축의 에러 메시지를 가져온다
            /// </summary>
            /// <returns>현재 발생한 에러 메시지 배열</returns>
            public string[] GetStatusErrMsg()
            {
                System.Collections.Generic.List<string> msgList = new System.Collections.Generic.List<string>();

                foreach (string[] msg in Axes.Cast<cEzAxisE>().Select(pAxis => pAxis.GetAxisAlarmString()).Where(pMsg => pMsg != null))
                {
                    msgList.AddRange(msg);
                }
                return msgList.ToArray();
            }
            #endregion # PUBLIC METHODS #
        }
    }
}
