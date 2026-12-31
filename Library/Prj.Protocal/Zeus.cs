using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Prj
{
    #region << ENUM>>
    public enum eCommand_Zeus
    {
        VER         = 1  ,    // 현재 FIRMWARE 버젼확인   
        AGN         = 2  ,    //웨이퍼 얼라인 실행
        RST         = 3  ,    //에러 리셋
        ERR         = 4  ,    //에러 정보 호출
        HOM         = 5  ,    //MOTOR홈위치 이동
        VON         = 6  ,    // VACUUM ON
        VOF         = 7  ,    //VACUUM OFF
        TRR         = 8  ,    //척을 CW방향으로 입력된 Argument 만큼 돌린다
        TLL         = 9  ,    //척을 CCW방향으로 입력된 Argument 만큼 돌린다
        AUT         = 10 ,    //얼라이너를 자동운전 모드로 바꾼다.
        MAN         = 11 ,    //얼라이너를 수동운전 모드로 바꾼다.
        STA         = 12 ,    //현재 얼라이너의 상태를 요청한다.
        WCK         = 13 ,    //웨이퍼에 유무를 감지 한다.
        AYR         = 14 ,    //Wafer 받을 준비인지 확인한다.
        RCP         = 15 ,    //Wafer 투입 후 알맞은 Recipe를 적용한다.
        INT         = 16 ,    //Motor들을 Home Init.합니다.
    }

    public enum eError_Zeus
    {
        No_Error                                = 0 , //                                        
        Home_Initial_Error                      = 1 , //                             
        Vacuum_Error                            = 2 , //         
        Wafer_Not_Exist                         = 3 , //      
        Aligner_Busy                            = 4 , //    
        Aligner_In_the_Error_State              = 5 , //    
        Wafer_is_already_exist                  = 6 , //   
        Recipe_Not_Exist                        = 7 , //
        Notch_Not_Found                         = 14, //            
        Barcode_Not_Found                       = 20, //           
        Barcode_Module_is_not_connected         = 21, //           
        Wafer_is_wrong_position                 = 61, //           
        Wafer_XY_Position_is_over               = 62, //           
        Wafer_Center_vs_Ring_Center_Over        = 63, //           
        Motion_is_not_connected                 = 80, //           
        Light_is_not_connected                  = 81, //           
        DIO_is_not_connected                    = 82, //           
        Camera_is_not_connected                 = 83, //           
        Light_contion_Error                     = 84, //           
        Robot_Arm_Extanded                      = 90, //           
        Not_a_Command                           = 99, //           
    }
    public enum eStatus_Zeus
    {
        READY = 0,
        BUSY     ,
        ERROR    ,
    }

    public enum eVacuum_Zeus
    {
        OFF = 0,
        ON,
    }
    public enum eMode_Zeus
    {
        AUTO = 0,
        MANUAL,
    }
    public enum eWafer_Zeus
    {
        NOTEXIST = 0,
        EXIST,
    }

    #endregion


    public delegate void ReceivedCommandActionDelegate(MIDIncome e);
    public class MIDIncome : EventArgs
    {
        public Mid Mid { get; set; }
    }

    public class Zeus
    {
        private Dictionary<Type, ReceivedCommandActionDelegate> OnReceivedMID { get; set; }
        private readonly MidInterpreter _midInterpreter = new MidInterpreter();
        private readonly object _messageSendLock = new object();
        private event EventHandler<Message> ReplyEvent;


        public Stopwatch KeepAlive { get; set; }
        public Socket pSoket { get; set; }


        /// <summary>
        /// HeartBear 체크용
        /// </summary>
        private void KeepConnectionAlive()
        {
            KeepAlive = Stopwatch.StartNew();
        }

        /// <summary>
        /// 프로토콜 커맨드에 따른 이벤트 등록
        /// </summary>
        /// <param name="midType"></param>
        /// <param name="deleg"></param>
        public void AddUpdateOnReceivedCommand(Type midType, ReceivedCommandActionDelegate deleg)
        {
            if(OnReceivedMID is null) OnReceivedMID = new Dictionary<Type, ReceivedCommandActionDelegate>();

            if (OnReceivedMID.ContainsKey(midType))
                OnReceivedMID[midType] = deleg;
            else
                OnReceivedMID.Add(midType, deleg);
        }

        /// <summary>
        /// 패킷 데이터 파씽
        /// </summary>
        /// <param name="pSender"></param>
        /// <param name="pData"></param>
        public void OnPaketReceived(object pSender, byte[] pData)
        {
            try
            {
                Message message = new Message(pData, null, System.Text.Encoding.ASCII, 0x00, true);

                Console.WriteLine($"Message arrived: {message.MessageString}");

                var mid = this._midInterpreter.Parse(message.MessageString.Trim('\0'));

                if (mid is null) return;

                var action = this.OnReceivedMID.FirstOrDefault(x => x.Key == mid.GetType());

                if (action.Equals(default(KeyValuePair<Type, ReceivedCommandActionDelegate>)))
                {
                    Console.WriteLine($"NO ACTION WAS REGISTERED TO MID: {mid.GetType()}");
                    return;
                }

                action.Value(new MIDIncome() { Mid = mid });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }
        }

        /// <summary>
        /// 이벤트 연결
        /// </summary>
        /// <param name="socket"></param>
        /// <param name="msg"></param>
        public void NotifyEndTransmissionRx(object pSender, byte[] msg)
        {
            Message m = new Message(msg, pSender as Socket);

            if (this.ReplyEvent != null)
            {
                this.ReplyEvent(this, m);
                return;
            }
        }

        public Mid SendAndWaitForResponse(string message, TimeSpan timeout)
        {
            try
            {
                Mid midResponse = null;

                Console.WriteLine($"Sending message: {message}");

                var byteData = System.Text.Encoding.ASCII.GetBytes(message).ToList();

                Message response = SendAndGetReply(byteData.ToArray(), timeout);

                Console.WriteLine((response != null) ? $"Response: {response.MessageString}" : "TIMEOUT!");

                if (response != null)
                {
                    KeepConnectionAlive();

                    midResponse = _midInterpreter.Parse(response.MessageString.Trim('\0'));
                }

                return midResponse;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                return null;
            }
        }

        public Message SendAndGetReply(byte[] pPacket, TimeSpan pTimeout)
        {
            lock (_messageSendLock)
            {
                if (pTimeout == null)
                    pTimeout = TimeSpan.FromSeconds(10);

                Message mReply = null;

                EventHandler<Message> ev = (s, e) => { mReply = e; };
                this.ReplyEvent += ev;

                if (Send(pPacket) == false) return mReply;

                Stopwatch sw = new Stopwatch();
                sw.Start();

                while (mReply == null && sw.Elapsed < pTimeout)
                    Thread.Sleep(10);

                this.ReplyEvent -= ev;
                this.ReplyEvent = null;
                return mReply;
            }
        }

        public bool SendMessage(string message)
        {
            try
            {
                Console.WriteLine($"Sending message: {message}");

                var byteData = System.Text.Encoding.ASCII.GetBytes(message).ToList();
                this.Send(byteData.ToArray());
                this.KeepConnectionAlive();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");

                return false;
            }

            return true;
        }

        #region << Privare Methods >>
        private bool Send(byte[] pPacket)
        {
            if (pSoket.Connected == false) return false;

            try
            {
                int nLen = pSoket.Send(pPacket);
                if (nLen > 0) return true;

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");

                return false;
            }
        }

        #endregion

    }
}
