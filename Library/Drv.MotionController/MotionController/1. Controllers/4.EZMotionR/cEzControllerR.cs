using System;
using System.Linq;
using System.Net;

using FASTECH.EziPluseE;

namespace MotionController
{
    namespace EziMotionE
    {
        /// <summary>
        /// 아진 로봇 컨트롤 제어기
        /// </summary>
        public class cEzControllerR : cControllerBase, IController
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
            public cEzControllerR()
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

            public bool Connect(string pIP)
            {
                Disconnect();
                if (IPAddress.TryParse(pIP, out IPAddress ipAddress))

                {
                    IsConnected = EziPlusE.FAS_Connect(ipAddress, BdID);
                    if(IsConnected)
                    {
                        SetSoftLimt();
                    }
                    return IsConnected;
                }
                else
                    return false;
            }

            public void Disconnect()
            {
                EziPlusE.FAS_Close(BdID);
                IsConnected = false;
            }

            public void ReConnect()
            {
                EziPlusE.FAS_Reconnect(BdID);
            }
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
                    string ip = datas[0];
                    if(int.TryParse(datas[1] , out int ID))
                    {
                        BdID = ID;
                    }
                    else
                    {
                        throw new Exception("BdID 값이 잘못 되었습니다.");
                    }

                    if(Connect(ip))
                    {
                        Axes = new cAxes(this);
                        for (int i = 0; i < pData.AxisDatas.Length; i++)
                        {
                            IAxis Axis = new cEzAxisR(this, pData.AxisDatas[i]);
                            Axes.AddAxis(Axis);
                            Axis.BeforeMoveEvent += Axis_BeforeMoveEvent;
                        }
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                catch
                {
                    return false;
                }
            }


            private void SetSoftLimt()
            {

                foreach (cBaseAxis axis in Axes)
                {
                    uint use = axis.SoftwareLimit.Use ? 0U : 1U;
                    uint stopMode = 0;
                    uint selection = 0;

                    EziPlusE.FAS_SetParameter(BdID, EziPlusE.PARMS.SWLimitPlusValue, (int)axis.SoftwareLimit.Positive);
                    EziPlusE.FAS_SetParameter(BdID, EziPlusE.PARMS.SWLimitPlusValue, (int)axis.SoftwareLimit.Negative);

                    CAXM.AxmSignalSetSoftLimit(axis.ID, use, stopMode, selection, axis.SoftwareLimit.Positive, axis.SoftwareLimit.Negative);
                }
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
