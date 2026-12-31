using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.Sockets;

namespace ScaraController
{
    public class Mitsubishi : MotionController.IController, IScaraRobot
    {
        /// 소켓의 연결 상태 변경 이벤트 핸들러
        /// </summary>
        /// <param name="sender">변경된 클레스 대상</param>
        /// <param name="IsConnected">변경상태</param>
        public delegate void ChangeConnedtedHandler(object sender, bool IsConnected);
        /// <summary>
        /// 연결 상태 변경 이벤트
        /// </summary>
        public event ChangeConnedtedHandler ChangeConnedtedEvent = null;
        //------------------------------------------------------------------------------------------------------------------------------------------//
        /// <summary>
        /// 알람 이벤트
        /// </summary>
        public event MotionController.AlarmEventHandler EventAlarm = null;
        //------------------------------------------------------------------------------------------------------------------------------------------//

        //------------------------------------------------------------------------------------------------------------------------------------------//
        /// <summary>                                                                                                                               
        /// 프로그램 예외 발생시 발생                                                                                                               
        /// </summary>                                                                                                                              
        public event MotionController.ExceptionEventHandler EventException = null;
        //------------------------------------------------------------------------------------------------------------------------------------------//

        //------------------------------------------------------------------------------------------------------------------------------------------//
        /// <summary>                                                                                                                                
        /// 비상정지 상태 변경 발생시 발생                                                                                                          
        /// </summary>                                                                                                                              
        public event MotionController.EmergencyEventHandler EventChangedEmergency = null;
        //------------------------------------------------------------------------------------------------------------------------------------------//
        private readonly string ProgramName = "PRS";
        private double OldSpeed = -1;

        /// <summary>
        /// 조그를 위한 스레드
        /// </summary>
        public System.Threading.Thread thJOG = null;

        private System.Threading.Thread mMonitoringThread = null;
        /// <summary>
        /// 로봇 ID
        /// </summary>
        private ushort RobotNo = 1;
        /// <summary>
        /// Main Slot 
        /// </summary>
        private ushort SlotNo = 1;

        /// <summary>
        /// Socket 클레스
        /// </summary>
        public Socket MainSocket { get; set; }

        //------------------------------------------------------------------------------------------------------------------------------------------//
        private bool mIsConnected = false;
        /// <summary>
        /// 통신 연결 상태
        /// </summary>
        public bool IsConnected
        {
            get { return mIsConnected; }
            set
            {
                if (mIsConnected != value)
                {
                    mIsConnected = value;
                    if (ChangeConnedtedEvent != null) ChangeConnedtedEvent(this, mIsConnected);
                }
            }
        }
        //------------------------------------------------------------------------------------------------------------------------------------------//

        //------------------------------------------------------------------------------------------------------------------------------------------//
        /// <summary>                                                                                                                               
        /// Emergency (Member)                                                                                                                      
        /// true = 비상정지, false = 정상                                                                                                           
        /// </summary>                                                                                                                              
        private bool mIsEmergency = true;
        /// <summary>
        /// 현재 E-Stop상태 인지 여부를 나타낸다
        /// true = 비상정지, false = 정상  
        /// </summary>
        public bool IsEmergency
        {
            get { return mIsEmergency; }
            set
            {
                if (mIsEmergency != value)
                {
                    mIsEmergency = value;
                    if (EventChangedEmergency != null) EventChangedEmergency(value);
                }
            }
        }
        //------------------------------------------------------------------------------------------------------------------------------------------//

        //------------------------------------------------------------------------------------------------------------------------------------------//
        /// <summary>
        /// 제어기 함수 실행 상태 지정
        /// </summary>
        public MotionController.MethodState MethodStatus { get; set; }
        //------------------------------------------------------------------------------------------------------------------------------------------//

        //------------------------------------------------------------------------------------------------------------------------------------------//
        /// <summary>
        /// 제어기 별칭
        /// </summary>
        public string Name { get; set; }
        //------------------------------------------------------------------------------------------------------------------------------------------//

        //------------------------------------------------------------------------------------------------------------------------------------------//
        /// <summary>
        /// 각각의 축을 묶고 있는 축관리 클레스
        /// </summary>
        public MotionController.Axes Axes { get { return null; } }
        //------------------------------------------------------------------------------------------------------------------------------------------//

        public bool GetStatusEnableALL() 
        {
            return GetRunState().SRV_ON;
        }
        public string[] GetStatusErrMsg()
        {
            string ErrorCode = Send("ERROR");

            if (ErrorCode.Length > 3)
            {
                //Qok2000;2
                ErrorCode = ErrorCode.Split(';')[0].Substring(3);

                string Msg = GetErrorMSG(int.Parse(ErrorCode));
                return new string[] {Msg };
            }

            return null;
        }

        #region # INITIALIZE AND DISPOSE #
        //------------------------------------------------------------------------------------------------------------------------------------------//
        /// <summary>
        /// 제어기 초기화 및 연결
        /// </summary>
        /// <param name="InitializeData">각 제어기에 맞는 초기화 데이터 /// </param>
        /// <returns>초기화 성공 여부</returns>
        public bool Initialize(object InitializeData)
        {
            MitsubishiInitializeData Data = InitializeData as MitsubishiInitializeData;

            try
            {
                Connecting(Data.IP, Data.Port);
                ResetAlarm();
                Send(string.Format("OPEN={0}", this.Name));

                Send("CNTLON");//컨트롤 온
                Send("STOP");
                Send("NEW");

                Send(string.Format("LOAD={0}", ProgramName));
                WriteProgram(ProgramName, "1 DEF POS Create");
                WriteProgram(ProgramName, "2 END");
                Send("SAVE");
                Send("SLOTINIT");


                Send(string.Format("PRGLOAD={0}", ProgramName));

                Send("EXECOADL ON");
                Send("EXECMVTUNE 2");
                Send("EXECSPD 10000");
                Send("EXECJOVRD 100");
                Send("EXECOVRD 100");
                SetAccDec(20, 20);

                return true;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }
        }
        //------------------------------------------------------------------------------------------------------------------------------------------//

        //------------------------------------------------------------------------------------------------------------------------------------------//
        /// <summary>
        /// 통신 종료 및 객체 재거
        /// </summary>
        public void Dispose()
        {

            mMonitoringThread.Abort();
            Send("CLOSE");

            Disconnecting();

        }
        //------------------------------------------------------------------------------------------------------------------------------------------// 
        #endregion

        #region # COMMUNICATION METHODS #
        /// <summary>
        /// 제어기 연결
        /// </summary>
        /// <returns></returns>
        private void Connecting(string IP, int Port)
        {
            try
            {
                if (MainSocket != null) Disconnecting();

                MainSocket = new TcpClient().Client;

                MainSocket.Connect(IP, Port);

                System.Diagnostics.Debug.WriteLine("제어기  접속 완료");

                IsConnected = true;
                System.Threading.Thread.Sleep(500);

            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }
        }

        /// <summary>
        /// 제어기 연결 해지
        /// </summary>
        /// <returns></returns>
        private void Disconnecting()
        {
            try
            {
                if (MainSocket != null)
                {
                    MainSocket.Disconnect(false);
                }
                System.Diagnostics.Debug.WriteLine("제어기  접속 해지");
                MainSocket = null;
                IsConnected = false;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }
        }

        /// <summary>
        /// 전송후 응답을 받음
        /// </summary>
        /// <returns>응답 메시지</returns>
        private string ReceiveAck()
        {
            try
            {

                System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
                MainSocket.ReceiveTimeout = 1000;
                byte[] buff = new byte[1024];
                Byte[] ReceiveData;

                sw.Reset();
                sw.Start();
                int ReceiveCnt = 0;

                //lock (MainSocket)
                {
                    ReceiveCnt = MainSocket.Receive(buff);
                }

                if (ReceiveCnt == 0) { return null; }
                else
                {
                    ReceiveData = new Byte[ReceiveCnt];
                    System.Buffer.BlockCopy(buff, 0, ReceiveData, 0, ReceiveCnt);
                    return Encoding.Default.GetString(ReceiveData);
                }
            }
            catch (Exception) { return null; }
        }

        /// <summary>
        /// 명령 전송
        /// </summary>
        /// <param name="pCommand">전송 메시지 (로봇 ID와 슬롯 No 제외)</param>
        /// <returns>전송후 응답 메시지</returns>
        public string Send(string pCommand)
        {
            try
            {
                System.Threading.Monitor.Enter(this);
                StringBuilder Packet = new StringBuilder();
                //Robot No.
                Packet.Append(RobotNo.ToString());
                Packet.Append(";");


                //Slot No.
                Packet.Append(SlotNo.ToString());
                Packet.Append(";");

                //Command
                Packet.Append(pCommand);
               // lock (MainSocket)
                {
                    // System.Diagnostics.Debug.WriteLine(string.Format("Send: {0}", Packet));
                    MainSocket.Send(Encoding.Default.GetBytes(Packet.ToString()));
                }

                string ReceiveData = ReceiveAck();

                //  System.Diagnostics.Debug.WriteLine(string.Format("Receive: {0}", ReceiveData));
                //통신 연결이 끈겼을경우
                if (ReceiveData == null && ReceiveData.Length < 3) throw (new Exception("Time out request."));
                else
                {
                    if (ReceiveData.Substring(0, 3).ToUpper() == "QOK") return ReceiveData;
                    else
                    {
                        if (pCommand.IndexOf("ERRORMES") != -1) throw (new Exception("Robot is Disconnected!"));
                        System.Diagnostics.Debug.WriteLine(string.Format("Send: {0}", Packet));
                        System.Diagnostics.Debug.WriteLine(string.Format("Receive: {0}", ReceiveData));
                        int ErrorNumber = Convert.ToInt32(ReceiveData.Substring(3, 4));

                        string ErrorMessage = GetErrorMSG(ErrorNumber);

                        throw (new Exception(string.Format("No.{0} {1}", ErrorNumber.ToString(), ErrorMessage.ToString())));
                    }
                }
            }
            catch (Exception ex) { throw (ex); }
            finally
            {
                System.Threading.Monitor.Exit(this);
            }
        }
        #endregion

        #region # MOTION MANAGEMENT METHODS #

        /// <summary>
        /// 조그 동작 함수
        /// </summary>
        /// <param name="Axis">X:0, Y:1, Z:2, C:3 </param>
        /// <param name="pDirection">움직일 방향(키의 아스키값을 2로 나눠서 0이면 -방향)</param>
        public void MoveJog(string Axis, System.Windows.Forms.Keys pDirection, int pSpeed)
        {
            try
            {
                SetSpeed(pSpeed);
                thJOG = new System.Threading.Thread(delegate()
                {
                    while (thJOG.IsAlive)
                    {
                        ///JOG(XYZ);00;(Direction);(Direction);00;
                        StringBuilder JogPacket = new StringBuilder("JOG01;00;");

                        int JogDirection = Convert.ToInt16(pDirection);

                        if (JogDirection % 2 == 0)
                        {
                            JogPacket.Append("00;");
                            if (Axis == "X") JogPacket.Append("01;");//X
                            else if (Axis == "Y") JogPacket.Append("02;");//Y
                            else if (Axis == "Z") JogPacket.Append("04;");//Z
                            else if (Axis == "C") JogPacket.Append("20;");//C
                            JogPacket.Append("00;00");
                        }
                        else
                        {
                            if (Axis == "X") JogPacket.Append("01;");//X
                            else if (Axis == "Y") JogPacket.Append("02;");//Y
                            else if (Axis == "Z") JogPacket.Append("04;");//Z
                            else if (Axis == "C") JogPacket.Append("20;");//C
                            JogPacket.Append("00;00;00");
                        }
                        Send(JogPacket.ToString());
                    }
                });
                thJOG.IsBackground = true;
                thJOG.Start();
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }
        }

        private void HaltJog()
        {
            if (thJOG != null) { thJOG.Abort(); thJOG = null; }
        }

        [Obsolete("", false)]
        public void MultiMove(MotionController.IAxis pAxis1, MotionController.IAxis pAxis2, double pPos1, double pPos2, double pSpeed) { return; }
        //------------------------------------------------------------------------------------------------------------------------------------------//

        //------------------------------------------------------------------------------------------------------------------------------------------//
        [Obsolete("", false)]
        public void CircleMove(MotionController.IAxis pAxisX, MotionController.IAxis pAxisY, double[] StartPos, double[] CenterPos, double pSpeed)
        {

            return;
        }

        public void EnableMove()
        {
            Send("LOAD=Moving");
        }

        public void DisableMoving()
        {
            Send("SAVE");
            Send("SLOTINIT");
        }

        public void SetCnt(int Count)
        {
            try
            {
                // Send(string.Format("CNTLON", Count.ToString()));

                Send(string.Format("EXECCNT {0}", Count.ToString()));
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }
        }

        public void MoveCnt(bool MVS, params Point[] pt)
        {
            try
            {
                Send(string.Format("EXECCNT 1MVS {0}MVS {1}", pt[0].ToString(), pt[1].ToString()));
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }
        }

        public void ClearProgram(string pName)
        {
            string str = Send("LISTCNT1;40");
            Send(string.Format("ECLR1;{0}",100));
        }

        public void FineMove(Point[] pt, bool[] MVS, int Speed)
        {
            Send(string.Format("LOAD={0}",ProgramName));
            Send("DELETE1;40");
            Send("SAVE");
            Send("SLOTINIT");

            if (Send("PRGRD").Length == 3) Send("PRGLOAD=PRS");
            SetSpeed(Speed);

            StringBuilder Prg = new StringBuilder();
            if (pt.Length != MVS.Length) throw (new Exception("pt와 MVS 파라메터의 길이가 틀림!"));
            else
            {
                int StartLine = 3;
                Prg.Append("1 FINE 10,J,3");
                Prg.Append((char)0x0B);
                Prg.Append("2 MVTUNE 2");
                Prg.Append((char)0x0B);
                for (int i = StartLine; i < pt.Length + StartLine; i++)
                {
                    Prg.Append(string.Format("{0} {1} {2}", i.ToString(), MVS[i - StartLine] ? "MVS" : "MOV", pt[i - StartLine].ToString()));
                    Prg.Append((char)0x0B);
                }
                Prg.Append(string.Format("{0} END", pt.Length + StartLine + 1));
                
                WriteProgram(ProgramName, Prg.ToString());

                RunProgram(ProgramName);

                WaitProgramEnd();
            }
        }

        public void ContinueousMoveNotWait(Point[] pt, bool[] MVS, int Speed)
        {
            if (Send("PRGRD").Length == 3) Send("PRGLOAD=PRS");

            SetSpeed(Speed);

            StringBuilder Prg = new StringBuilder();
            if (pt.Length != MVS.Length) throw (new Exception("pt와 MVS 파라메터의 길이가 틀림!"));
            else
            {


                int StartLine = 2;
                Prg.Append("1 CNT 1");
                Prg.Append((char)0x0B);
                for (int i = StartLine; i < pt.Length + StartLine; i++)
                {
                    Prg.Append(string.Format("{0} {1} {2}", i.ToString(), MVS[i - StartLine] ? "MVS" : "MOV", pt[i - StartLine].ToString()));
                    Prg.Append((char)0x0B);
                }
                Prg.Append(string.Format("{0} CNT 0", pt.Length + StartLine));
                Prg.Append((char)0x0B);
                Prg.Append(string.Format("{0} FINE 3000,3", pt.Length + StartLine + 1));
                Prg.Append((char)0x0B);
                Prg.Append(string.Format("{0} END", pt.Length + StartLine + 2));


                // RemoveProgram(ProgramName);

                WriteProgram(ProgramName, Prg.ToString());

                RunProgram(ProgramName);
            }
        }

        public void ContinueousMove(Point[] pt, bool[] MVS, int Speed)
        {
            ContinueousMoveNotWait(pt, MVS, Speed);
            WaitProgramEnd();

            WaitMotionEnd(pt[pt.Length - 1]);
           

        }
        //------------------------------------------------------------------------------------------------------------------------------------------//
        /// <summary>
        /// 2개의 축이 동시에 이동하는 함수
        /// </summary>
        /// <param name="pAxis1">X축 좌표 축</param>
        /// <param name="pAxis2">Y축 좌표 축</param>
        /// <param name="pPos1">X축이 이동할 위치</param>
        /// <param name="pPos2">Y축이 이동할 위치</param>
        /// <param name="pSpeed">
        /// 동작할 속도
        /// 속도는 두축중 느린 속도를 기준으로 설정
        /// </param>
        public void MultiMove(double pPos1, double pPos2, int pSpeed)
        {
            Point pt = new Point();
            pt.X = pPos1;
            pt.Y = pPos2;
            Move(pt, true, pSpeed);
            return;
        }
        //------------------------------------------------------------------------------------------------------------------------------------------//

        //------------------------------------------------------------------------------------------------------------------------------------------//
        /// <summary>
        /// 원형 이동 제어 함수
        /// </summary>
        /// <param name="pAxisX">X축 좌표 축</param>
        /// <param name="pAxisY">Y축 좌표 축</param>
        /// <param name="StartPos">동작을 시작할 위치점</param>
        /// <param name="CenterPos">원형의 중심점</param>
        /// <param name="pSpeed">
        /// 동작할 속도
        /// 속도는 두축중 느린 속도를 기준으로 설정
        /// </param>
        public void CircleMove(Point[] Points, int pSpeed)
        {
      
               
            SetSpeed(pSpeed);
            Send(string.Format("EXECMVC {0},{1},{2}", Points[0], Points[1], Points[2]));

            WaitMotionEnd(Points[0]);
            return;
        }


        public void RoundMove(Point[] Points, int pSpeed)
        {
       
            SetSpeed(pSpeed);
            Send(string.Format("EXECMVR {0},{1},{2}", Points[0], Points[1], Points[2]));

            WaitMotionEnd(Points[0]);
            return;
        }
        public void MoveOneAxis(string Axis, double pt, int Speed)
        {
            ScaraController.Point MovePoint = GetCurrentPoints();

            if (Axis == "X") MovePoint.X = pt;
            else if (Axis == "Y") MovePoint.Y = pt;
            else if (Axis == "Z") MovePoint.Z = pt;
            else if (Axis == "C") MovePoint.C = pt;

            Move(MovePoint, true, Speed);
        }

        /// <summary>
        /// 모터 즉시 정지
        /// </summary>
        public void Halt()
        {
            try
            {
                HaltJog();
                Send("STOP");
                WaitMotionEnd();
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }
        }
        //------------------------------------------------------------------------------------------------------------------------------------------//


        /// <summary>
        /// Point 변수를 이용해서 관절보간이동(최적거리) 혹은 직선보간이동(궤적 지킴) 이동을 한다.
        /// </summary>
        /// <param name="pt">이동할 위치</param>
        /// <param name="MVS">직선 보간이동 여부</param>
        public void MoveNotWait(Point pt, bool MVS)
        {
            try
            {
                if (!CheckMethodStatus()) return;
 
                if (MVS) Send(string.Concat("EXECMVS ", pt.ToString()));

                else Send(string.Concat("EXECMOV ", pt.ToString()));
                
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }

        }

        /// <summary>
        /// Point 변수를 이용해서 관절보간이동(최적거리) 혹은 직선보간이동(궤적 지킴) 이동을 한다.
        /// </summary>
        /// <param name="pt">이동할 위치</param>
        /// <param name="MVS">직선 보간이동 여부</param>
        /// <param name="Speed">이동할 속도</param>
        public void MoveNotWait(Point pt, bool MVS, int Speed)
        {
            try
            {
                if (!CheckMethodStatus()) return;

                if (Send("PRGRD").Length == 3) Send("PRGLOAD=PRS");
                SetSpeed(Speed);
                if (MVS) Send(string.Concat("EXECMVS ", pt.ToString()));

                else Send(string.Concat("EXECMOV ", pt.ToString()));
                
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }

        }

        /// <summary>
        /// Joint 변수를 이용해서 관절보간이동(최적거리)을 한다.
        /// </summary>
        /// <param name="jt"></param>
        public void MoveNotWait(Joint jt, int Speed)
        {
            try
            {
                if (!CheckMethodStatus()) return;
                SetSpeed(Speed);
                Send("EXECMOV " + jt.ToString());
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }
        }

        /// <summary>
        /// Point 변수를 이용해서 관절보간이동(최적거리) 혹은 직선보간이동(궤적 지킴) 이동을 한다.
        /// </summary>
        /// <param name="pt"></param>
        /// <param name="MVS"></param>
        public void Move(Point pt, bool MVS, int Speed)
        {
            try
            {
                MoveNotWait(pt, MVS, Speed);
                WaitMotionEnd(pt);
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }

        }

        /// <summary>
        ///  Joint 변수를 이용해서 관절보간이동(최적거리)을 한다.
        /// </summary>
        /// <param name="jt"></param>
        public void Move(Joint jt, int Speed)
        {

            try
            {
                MoveNotWait(jt, Speed);

                WaitMotionEnd(jt);
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }

        }

        /// <summary>
        /// 값을 비교한다.
        /// </summary>
        /// <param name="Target">비교할 대상 값</param>
        /// <param name="Source">비교할 대상 기준 값</param>
        /// <param name="Offset">+- 허용 오차</param>
        /// <returns></returns>
        private bool CheckBounds(double Target, double Source, double Offset = 0.01)
        {
            return (Target > Source - Offset && Target < Source + Offset);
        }

        private bool CheckMethodStatus()
        {
            if (MethodStatus == MotionController.MethodState.STOP) return false;
            while (MethodStatus == MotionController.MethodState.PAUSE)
            {
                if (MethodStatus == MotionController.MethodState.STOP) return false;
                System.Threading.Thread.Sleep(1);
            }
            return true;
        }
        /// <summary>
        /// 움직임이 종료 될때까지 대기 후 Joint 값을 비교
        /// </summary>
        /// <param name="jt"></param>
        public void WaitMotionEnd(Joint jt)
        {
            try
            {
                WaitMotionEnd();
                if (!CheckMethodStatus()) return;
                Joint Nowjt = GetCurrentJoints();

                if (CheckBounds(Nowjt.J1, jt.J1) && CheckBounds(Nowjt.J2, jt.J2) && CheckBounds(Nowjt.J3, jt.J4)) return;
                else throw new Exception(string.Format("Move failed: {0} ", jt.ToString()));
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }
        }

        /// <summary>
        /// 움직임이 종료 될때까지 대기 후 Point 값을 비교
        /// </summary>
        /// <param name="pt"></param>
        public void WaitMotionEnd(Point pt)
        {
            try
            {
                WaitMotionEnd();
                if (!CheckMethodStatus()) return;

                Point NowPt = GetCurrentPoints();
                //string S = GetCurrentJoints().ToString();
                //for (int i = 0; i < 10; i++)
                //{
                //    string S2 = GetCurrentJoints().ToString();
                //    if (S != S2)
                //    {
                //        System.Diagnostics.Debug.WriteLine(S2);
                //    }

                //    System.Threading.Thread.Sleep(10);
                //}
                if (CheckBounds(NowPt.X, pt.X) && CheckBounds(NowPt.Y, pt.Y) && CheckBounds(NowPt.Z, pt.Z)) return;
                else throw new Exception(string.Format("Move failed: {0} ", pt.ToString()));
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }
        }

        /// <summary>
        /// 움직임이 종료 될때까지 대기
        /// </summary>
        public void WaitMotionEnd()
        {
            try
            {
                if (!CheckMethodStatus()) return;
                while (IsMoving()) System.Threading.Thread.Sleep(1);
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }
        }

        #endregion

        #region # MANAGEMENT METHDOS #


        #region # SET STATE #
        /// <summary>
        /// 속도 변경 0~100 %단위
        /// </summary>
        /// <param name="Speed"></param>
        public void SetSpeed(int Speed)
        {
            try
            {
                if (OldSpeed != Speed)
                {
                    if (Speed > 80) Speed = 80;
                    Send(string.Concat("OVRD=", Speed.ToString()));
                    OldSpeed = Speed;
                }
            }
            catch (Exception ex) { throw ex; }
        }
        public void DisableServo()
        {
            try
            {
                Send("SRVOFF");
                while (GetRunState().SRV_ON)
                    System.Threading.Thread.Sleep(1);
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }
        }

        public void EnableServo()
        {
            try
            {
                Send("SRVON");
                while (!GetRunState().SRV_ON)
                    System.Threading.Thread.Sleep(1);
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }
        }
        /// <summary>
        /// 툴 오프셋 적용  
        /// </summary>
        public void SetTool(int TLpt)
        {
            try
            {
                Send(string.Format("EXECTool {0}", TLpt.ToString()));
            }
            catch (Exception ex) { throw ex; }
        }


        ////수정해야됨
        //public bool ServoState()
        //{
        //    string[] ACKs = Send("DSTATE").Substring(3).Split(';');

        //    string Ack1 = ACKs[0].Substring(0, 2);

        //    if ((byte.Parse(Ack1, System.Globalization.NumberStyles.HexNumber) & runState.SRV_ON) == 0) 
        //        return true;
        //    else
        //        return false;
        //}

        //public bool MotorState()
        //{
        //    string[] ACKs = Send("DSTATE").Substring(3).Split(';');

        //    string Ack1 = ACKs[0].Substring(0, 2);

        //    if ((byte.Parse(Ack1, System.Globalization.NumberStyles.HexNumber) & runState.STOP) == 0)
        //        return false;
        //    else
        //        return true;
        //}


        public runState GetRunState()
        {
            int bst;
            try
            {
                string Data = Send("DSTATE");
                // System.Diagnostics.Debug.WriteLine(Data);
                string[] ACKs = Data.Substring(3).Split(';');

                int ErrorNumber = Convert.ToInt32(ACKs[0].Substring(4));


                string Ack1 = ACKs[0].Substring(0, 4);

                runState State = new runState();

                bst = Convert.ToInt32(Ack1, 16);

                //  System.Diagnostics.Debug.WriteLine(Convert.ToString(bst, 2)); 

                State.EMG_STOP = Convert.ToBoolean(bst & runStateBit.EMG_STOP);
                State.OPER_ENA = Convert.ToBoolean(bst & runStateBit.OPER_ENA);
                State.SRV_ON = Convert.ToBoolean(bst & runStateBit.SRV_ON);
                State.STOP = Convert.ToBoolean(bst & runStateBit.STOP);


                State.CYCLE_STOP = Convert.ToBoolean(bst & runStateBit.CYCLE_STOP);
                State.WAIT = Convert.ToBoolean(bst & runStateBit.WAIT);
                State.CYCLE = Convert.ToBoolean(bst & runStateBit.CYCLE);
                // System.Diagnostics.Debug.WriteLine(State.ToString());
                return State;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }

        }

        /// <summary>
        ///가속도 읽기.  
        /// </summary>
        public int GetAcceleration()
        {
            try
            {
                string[] ACKs = Send(string.Format("VALM_Acl;")).Split('=');

                return Convert.ToInt16(ACKs[1].Substring(1));//+ 제거 및 int 변환
            }
            catch (Exception ex) { throw ex; }
        }

        /// <summary>
        ///감속도 읽기.  
        /// </summary>
        public int GetDeceleration()
        {
            try
            {
                string[] ACKs = Send(string.Format("VALM_DAcl;")).Split('=');
                return Convert.ToInt16(ACKs[1].Substring(1));//+ 제거 및 int 변환
            }
            catch (Exception ex) { throw ex; }
        }

        /// <summary>
        ///감속도 및 가속도 설정.  
        /// </summary>
        /// <param name="pAcceleration">가속도 설정</param>
        /// <param name="pDeceleration">감속도 설정</param>
        public void SetAccDec(int pAcceleration, int pDeceleration)
        {
            try
            {
                Send(string.Format("EXECACCEL {0},{1}", pAcceleration.ToString(), pDeceleration.ToString()));
            }
            catch (Exception ex) { throw ex; }
        }
        #endregion

        #region # GET STATE #

        /// <summary>
        /// 현재 로봇의 PositionLimit을 읽어온다.
        /// </summary>
        public SafetyPnt GetPosLimit()
        {
            try
            {
                SafetyPnt safePnt = new SafetyPnt();

                string[] ACKs = Send("PNRMEPAR").Split(';');
                int Length = Convert.ToInt16(ACKs[6]);
                double[] Pnts = new double[Length - 1];

                for (int i = 0; i < Length - 1; i++)
                {
                    Pnts[i] = Convert.ToDouble(ACKs[i + 1]);
                }

                //각 Safety값 -, + 값 저장
                safePnt.mX = Pnts[0];
                safePnt.pX = Pnts[1];
                safePnt.mY = Pnts[2];
                safePnt.pY = Pnts[3];
                safePnt.mZ = Pnts[4];
                safePnt.pZ = Pnts[5];

                return safePnt;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }
        }

        /// <summary>
        /// 현재 로봇의 JointLimit을 읽어온다.
        /// </summary>
        public SafetyJnt GetJntLimit()
        {
            try
            {
                /// 안전범위 Joint
                /// </summary>
                SafetyJnt safeJnt = new SafetyJnt();

                string[] ACKs = Send("PNRMEJAR").Split(';');
                int Length = Convert.ToInt16(ACKs[6]);
                double[] Jnts = new double[Length - 1];

                for (int i = 0; i < Length - 1; i++)
                {
                    Jnts[i] = Convert.ToDouble(ACKs[i + 1]);
                }

                //Safety -값 저장
                safeJnt.mJ1 = Jnts[0];
                safeJnt.mJ2 = Jnts[2];
                safeJnt.mJ3 = Jnts[4];
                safeJnt.mJ4 = Jnts[6];
                safeJnt.mJ5 = Jnts[8];
                safeJnt.mJ6 = Jnts[10];
                //safeJnt.mJ7 = Jnts[12];
                //safeJnt.mJ8 = Jnts[14];

                //Safety +값 저장
                safeJnt.pJ1 = Jnts[1];
                safeJnt.pJ2 = Jnts[3];
                safeJnt.pJ3 = Jnts[5];
                safeJnt.pJ4 = Jnts[7];
                safeJnt.pJ5 = Jnts[9];
                safeJnt.pJ6 = Jnts[11];
                //safeJnt.pJ7 = Jnts[13];
                //safeJnt.pJ8 = Jnts[15];

                return safeJnt;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }
        }


        /// <summary>
        /// 현재 X,Y,Z,A,B,C 포인트값을 컨트롤러로부터 읽어온다.
        /// </summary>
        public Point GetCurrentPoints()
        {
            //각 string 배열의 값을 체크해서 각 포인트의 값 및 자세값 얻어냄
            //X,Y,Z 는 실좌표값, A,B,C는 자세값

            Point tempPoints = new Point();
            string[] points;
            try
            {
                points = Send("PPOSF").Split(';');
                points[0] = points[0][3].ToString();//QoK 제거
                for (int i = 0; i < points.Length; i++)
                {
                    if (points[i] == "X") tempPoints.X = Convert.ToDouble(points[i + 1]);
                    else if (points[i] == "Y") tempPoints.Y = Convert.ToDouble(points[i + 1]);
                    else if (points[i] == "Z") tempPoints.Z = Convert.ToDouble(points[i + 1]);
                    else if (points[i] == "A") tempPoints.A = Convert.ToDouble(points[i + 1]);
                    else if (points[i] == "B") tempPoints.B = Convert.ToDouble(points[i + 1]);
                    else if (points[i] == "C") tempPoints.C = Convert.ToDouble(points[i + 1]);

                    else if (points[i] == "")
                    {
                        string[] FLG = points[i + 1].Split(',');
                        tempPoints.FLG1 = Convert.ToUInt64(FLG[0]);
                        tempPoints.FLG2 = Convert.ToUInt64(FLG[1]);
                    }
                    else if (points[i] == "OVRD") tempPoints.OVRD = Convert.ToUInt64(points[i + 1]);
                }
                return tempPoints;
            }
            catch (Exception ex) {
                System.Diagnostics.Debug.WriteLine(ex); throw ex; }
        }

        /// <summary>
        /// 현재 J1,J2,J3,J4,J5,J6 조인트 값을 컨트롤러로부터 읽어온다.
        /// </summary>
        public Joint GetCurrentJoints()
        {
            //각 string 배열의 값을 체크해서 각 축의 값 얻어냄
            //제일 밑부분부터 기준으로
            //J1~J6는 가장 아래부분부터 1,2,3,4,5,6 순서로
            Joint tempJoints = new Joint();
            string[] points;
            try
            {
                points = Send("JPOSF").Split(';');
                points[0] = points[0][3] + "" + +points[0][4];//QoK 제거
                for (int i = 0; i < points.Length; i++)
                {
                    if (points[i] == "J1") tempJoints.J1 = Convert.ToDouble(points[i + 1]);
                    else if (points[i] == "J2") tempJoints.J2 = Convert.ToDouble(points[i + 1]);
                    else if (points[i] == "J3") tempJoints.J3 = Convert.ToDouble(points[i + 1]);
                    else if (points[i] == "J4") tempJoints.J4 = Convert.ToDouble(points[i + 1]);
                    //else if (points[i] == "J5") tempJoints.J5 = Convert.ToDouble(points[i + 1]);
                    //else if (points[i] == "J6") tempJoints.J6 = Convert.ToDouble(points[i + 1]);
                    else if (points[i] == "OVRD") tempJoints.OVRD = Convert.ToInt16(points[i + 1]);
                }
                return tempJoints;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }
        }

        /// <summary>
        /// 현재 세팅된 속도값을 읽어옴
        /// </summary>
        /// <returns>현재 설정된 속도값을 리턴</returns>
        public int GetSpeed()
        {
            try
            {
                string Result = Send("OVRD");

                Result = Result.Substring(3);

                return Convert.ToInt32(Result);
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }
        }


        public bool IsMoving()
        {
            return GetRunState().STOP ;
        }
        #endregion

        #endregion


        public void RunProgram(string pName)
        {
            try
            {
                Send(string.Format("PRGLOAD={0}", pName));
                Send(string.Format("RUN{0};1", pName));
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }
        }

        public void RemoveProgram(string pName)
        {
            try
            {
                Send("SLOTINIT");
                Send(string.Format("FDEL{0}", pName));
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }
        }

        public void WriteProgram(string pName, string pText)
        {
            try
            {
                Send(string.Format("LOAD={0}", pName));

                Send(string.Format("EMDAT{0}", pText));

                Send("SAVE");
                Send("SLOTINIT");
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }
        }

        public void WaitProgramEnd()
        {
            try
            {
                while (true)
                {
                    runState State = GetRunState();
                    if (State.CYCLE || State.WAIT) break;
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }
            finally
            {
                Send("STOP");
                Send("SLOTINIT");
                Send(string.Format("PRGLOAD={0}", ProgramName));
            }


        }
        /// <summary>
        /// 제어기 모니터링 쓰레드 실행 함수
        /// </summary>
        public void StartMonitoring()
        {

            mIsEmergency = !GetRunState().EMG_STOP;

            mMonitoringThread = new System.Threading.Thread(delegate()
            {
               // bool Enable_ALL = false;

                while (true)
                {

                    System.Threading.Thread.Sleep(1000);

                    // if (MethodStatus == MotionController.MethodState.RUN) continue;

                    try
                    {

                        runState state = GetRunState();
                        IsEmergency = state.EMG_STOP;

                        //bool NEW_Enable_ALL = state.SRV_ON;

                        //string ErrorCode = Send("ERROR");

                        //if (ErrorCode.Length > 3)
                        //{
                        //    //Qok2000;2
                        //    ErrorCode = ErrorCode.Split(';')[0].Substring(3);

                        //    EventAlarm(GetErrorMSG(int.Parse(ErrorCode)));
                        //}

                        //runState state = new runState();
                        //IsEmergency = false;

                        //bool NEW_Enable_ALL = true;

                        //Enable 상태가 달라졌을경우 Enable 이벤트 발생
                        //if (Enable_ALL != NEW_Enable_ALL)
                        //{
                        //    if (EventAlarm != null) EventAlarm(string.Format("CHANGE_ENABLE/{0}", NEW_Enable_ALL.ToString()));
                        //    Enable_ALL = NEW_Enable_ALL;
                        //}
                    }
                    catch { }
                }
            });

            mMonitoringThread.IsBackground = true;
            mMonitoringThread.Name = "Mitsubishi Monitoring";
            mMonitoringThread.Start();
        }
        /// <summary>
        /// 알람을 리셋한다.
        /// </summary>
        public void ResetAlarm()
        {
            try
            {
                Send("CNTLON");//컨트롤 온
                Send("RSTALRM");
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }
        }

        public bool AnyError()
        {
            try
            {
                if (Send("ERROR").Length > 3) return true;
                return false;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); throw ex; }
        }

        /// <summary>
        /// 에러 메시지를 가져온다.
        /// </summary>D:\01. 장비 프로젝트\01. Press\01. 업체별\07. (Korea) YG1\P02. Daewha Scara,Elevator\[02]. C# Program\NcPressMMI_14.0703 cara 2(YG1 전용)\Controller\MotionController\Mitsubishi\Mitsubishi.cs
        /// <param name="Error">에러 번호</param>
        /// <returns>에러 메시지</returns>
        public string GetErrorMSG(int Error)
        {
            try
            {
                return Send(string.Concat("ERRORMES" + Error.ToString())).Substring(3);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return ex.Message;
            }
        }


        /// <summary>
        /// 입력신호를 읽어옴
        /// </summary>
        /// <param name="IO_Number">I/O 번호</param>
        /// <returns>Input status 응답</returns>
        public string GetInput(int IO_Number)
        {
            return Send("IN" + IO_Number.ToString() + ";").Substring(3);
        }

        public string GetOutput(int IO_Number)
        {
            return Send("OUT" + IO_Number.ToString() + ";").Substring(3);
        }

        /// <summary>
        /// 출력신호를 내보냄
        /// </summary>
        /// <param name="IO_Number">I/O 번호</param>
        /// <param name="IO_State">신호 ON/OFF</param>
        public void SetOutput(int IO_Number, int state)
        {

            Send(string.Format("OUT={0};{1}", IO_Number.ToString(), state.ToString("X4")));
        }


    }

    public enum SIG
    {
        ON,
        OFF
    }

    public struct runState
    {
        public bool OPER_ENA { get; set; }
        public bool STOP { get; set; }
        public bool SRV_ON { get; set; }
        public bool EMG_STOP { get; set; }
        public bool WAIT { get; set; }
        public bool CYCLE_STOP { get; set; }
        public bool CYCLE { get; set; }
        public override string ToString()
        {
            return string.Format("OPER_ENA:{0}, STOP:{1}, SRV_ON:{2}, EMG_STOP:{3}, WAIT:{0}, CYCLE_STOP:{4}",
               OPER_ENA, STOP, SRV_ON, EMG_STOP, WAIT, CYCLE_STOP);
            //return base.ToString();
        }
    }

    public struct runStateBit
    {
        public const int OPER_ENA = 0x8000;
        public const int STOP = 0x4000;
        public const int SRV_ON = 0x2000;
        public const int EMG_STOP = 0x01;
        public const int WAIT = 0x04;
        public const int CYCLE_STOP = 0x0200;
        public const int CYCLE = 0x0100;


    }

    #region # Point 클래스 #

    /// <summary>
    /// Point 클래스
    /// </summary>
    public class Point : ICloneable
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }
        public ulong FLG1 { get; set; }
        public ulong FLG2 { get; set; }
        public ulong OVRD { get; set; }


        public Point() { }

        public Point(double pX, double pY, double pZ,
            double pA, double pB,
            double pC,ulong pFLG1 = 0,ulong pFLG2= 0)
        {
            X = pX;
            Y = pY;
            Z = pZ;
            A = pA;
            B = pB;
            C = pC;
            FLG1 = pFLG1;
            FLG2 = pFLG2;
        }

        public Point(double pX, double pY, double pZ,
            // double pA, double pB,
        double pC)
        {
            X = pX;
            Y = pY;
            Z = pZ;
            
            C = pC;


        }

        //각 포지션값 및 자세값 스트링화 
        public override string ToString()
        {
            //스카라 형태일때는 A, B 자세값은 필요없으므로 0으로 보낸다.

            string str = string.Format("({0},{1},{2},{3},{4},{5})({6},{7})", X, Y, Z, A, B, C, FLG1, FLG2);
            //string str = "("
            //    + X.ToString() + ", "
            //    + Y.ToString() + ", "
            //    + Z.ToString() + ", "
            //    + A.ToString() + ", "
            //    + B.ToString() + ", "
            //    + C.ToString() + ")(4,0)";
            return str;
        }

        public object Clone()
        {
            return this.MemberwiseClone();
        }
    }
    #endregion

    #region # Joint 클래스 #

    /// <summary>
    /// Joint 클래스
    /// </summary>
    public class Joint
    {
        public double J1 { get; set; }
        public double J2 { get; set; }
        public double J3 { get; set; }
        public double J4 { get; set; }
        //public double J5 { get; set; }
        //public double J6 { get; set; }
        public int OVRD { get; set; }

        //각 축값 스트링화 
        public override string ToString()
        {
            string str = "("
                + J1.ToString() + ", "
                + J2.ToString() + ", "
                + J3.ToString() + ", "
                + J4.ToString() + ", "
                //+ J5.ToString() + ", "
                //+ J6.ToString() + ", "
                + OVRD.ToString() + ")";
            return str;
        }
    }

    #endregion

    #region # Safety Point 구조체 #

    /// <summary>
    /// Safety Point 구조체
    /// </summary>
    public struct SafetyPnt
    {
        public double mX { get; set; }
        public double pX { get; set; }
        public double mY { get; set; }
        public double pY { get; set; }
        public double mZ { get; set; }
        public double pZ { get; set; }

        public override string ToString()
        {
            return mX.ToString() + "," +
                pX.ToString() + "," +
                mY.ToString() + "," +
                pY.ToString() + "," +
                mZ.ToString() + "," +
                pZ.ToString();
        }
    }

    #endregion

    #region # Safety Joint 구조체 #

    /// <summary>
    /// Safety Joint 구조체
    /// </summary>
    public struct SafetyJnt
    {
        public double mJ1 { get; set; }
        public double mJ2 { get; set; }
        public double mJ3 { get; set; }
        public double mJ4 { get; set; }
        public double mJ5 { get; set; }
        public double mJ6 { get; set; }
        //public double mJ7 { get; set; }
        //public double mJ8 { get; set; }

        public double pJ1 { get; set; }
        public double pJ2 { get; set; }
        public double pJ3 { get; set; }
        public double pJ4 { get; set; }
        public double pJ5 { get; set; }
        public double pJ6 { get; set; }
        //public double pJ7 { get; set; }
        //public double pJ8 { get; set; }

        public override string ToString()
        {
            return mJ1.ToString() + "," +
                pJ1.ToString() + "," +
                mJ2.ToString() + "," +
                pJ2.ToString() + "," +
                mJ3.ToString() + "," +
                pJ3.ToString() + "," +
                mJ4.ToString() + "," +
                pJ4.ToString() + "," +
                mJ5.ToString() + "," +
                pJ5.ToString() + "," +
                mJ6.ToString() + "," +
                pJ6.ToString()
                //+ "," +
                //mJ7.ToString() + "," +
                //pJ7.ToString() + "," +
                //mJ8.ToString() + "," +
                //pJ8.ToString()
                ;
        }
    }

    #endregion
}
