using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Xml.Serialization;
using static VisionBase._Comunication_CTR.cCTRComMessages.FromControl;

namespace VisionBase._Comunication_CTR
{
    public partial class cCTRComMessages
    {
        public static class CommunicationConfig
        {
            // true = PC Vision
            // false = PC Control
            public static bool IsVision { get; set; } = true;

            public static string LocalName
            {
                get { return IsVision ? "VISION" : "CONTROL"; }
            }

            public static string RemoteName
            {
                get { return IsVision ? "CONTROL" : "VISION"; }
            }
        }
        public enum eCommandVision
        {
            None,
            Trigger,
            Run,
            Live,
            Stop,
            Status,
            GetProcessInfo

        }
        public class FromControl
        {
            [cFunc("Ping")]
            public class RequestPing : cCTRComBase
            {
                public RequestPing()
                {
                    Command = "Ping";
                }
            }
            [cFunc("Trigger")]
            public class RequestTrigger : cCTRComBase
            {
                public RequestTrigger()
                {
                    Command = "Trigger";
                    Source = CommunicationConfig.LocalName;
                    Target = CommunicationConfig.RemoteName;
                }

                public string Camera { get; set; } = "CAM1";

                public RequestFuncParam FuncParam { get; set; }
                    = new RequestFuncParam();

                public RequestSaveParam SaveParam { get; set; }
                    = new RequestSaveParam();
            }
            [cFunc("Run")]
            public class RequestRun : cCTRComBase
            {
                public RequestRun()
                {
                    Command = "Run";
                    Source = CommunicationConfig.LocalName;
                    Target = CommunicationConfig.RemoteName;
                }

                public string Camera { get; set; } = "CAM1";

                public string CurrentDate { get; set; } = "";

                public RequestFuncParam FuncParam { get; set; }
                    = new RequestFuncParam();

                public RequestSaveParam SaveParam { get; set; }
                    = new RequestSaveParam();
            }

            [cFunc("Live")]
            public class RequestLive : cCTRComBase
            {
                public RequestLive()
                {
                    Command = "Live";
                    Source = CommunicationConfig.LocalName;
                    Target = CommunicationConfig.RemoteName;
                }

                public string Camera { get; set; } = "CAM1";

                public bool Enable { get; set; }

                public RequestLEDParam LEDParam { get; set; }
                    = new RequestLEDParam();
            }

            [cFunc("Stop")]
            public class RequestStop : cCTRComBase
            {
                public RequestStop()
                {
                    Command = "Stop";
                    Source = CommunicationConfig.LocalName;
                    Target = CommunicationConfig.RemoteName;
                }

                public string Camera { get; set; } = "ALL";

                public string Reason { get; set; } = "";
            }

            [cFunc("Status")]
            public class RequestStatus : cCTRComBase
            {
               
                public RequestStatus()
                {
                    Command = "Status";
                    Source = CommunicationConfig.LocalName;
                    Target = CommunicationConfig.RemoteName;
                }
            }

            [cFunc("GetProcessInfo")]
            public class RequestProcessInfo : cCTRComBase
            {
                public RequestProcessInfo()
                {
                    Command = "GetProcessInfo";
                    Source = CommunicationConfig.LocalName;
                    Target = CommunicationConfig.RemoteName;
                }
            }
            [cFunc("RecipeChange")]
            public class RequestRecipeControl : cCTRComBase
            {
                public RequestRecipeControl()
                {
                    Command = "RecipeChange";
                    Source = CommunicationConfig.LocalName;
                    Target = CommunicationConfig.RemoteName;
                }
                public RequestRecipeParam RecipeParam { get; set; }
                    = new RequestRecipeParam();
            }
            [cFunc("RobotStatus")]
            public class ResponseRobotStatus : cCTRComBase
            {
                public ResponseRobotStatus()
                {
                    Command = "RobotStatus";
                    Source = CommunicationConfig.LocalName;
                    Target = CommunicationConfig.RemoteName;
                }
                public ResponseRobotStatusParam RobotStatusParam { get; set; }
                    = new ResponseRobotStatusParam();
            }
            public class RequestFuncParam
            {
                public string InnerID { get; set; } = "";
                public string CellID { get; set; } = "";
                public string Process { get; set; } = "";
                // Unit: microseconds
                public double? ExposureTime { get; set; }
            }

            public class RequestSaveParam
            {
                public bool SaveImage { get; set; }
                public bool SaveResult { get; set; }

                public string ImageFormat { get; set; } = "TIFF";
                public string SavePath { get; set; } = "";
                public string FileName { get; set; } = "";
                public string ResultName { get; set; } = "";
            }

            public class RequestLEDParam
            {
                public int R { get; set; }
                public int G { get; set; }
                public int B { get; set; }
            }
            public class RequestRecipeParam
            {
                public string FromRcpID { get; set; } = "";
                public string FromRcpName { get; set; } = "";
                public string ToRcpID { get; set; } = "";
                public string ToRcpName { get; set; } = "";
                public string ErrorMessage { get; set; } = "";

            }
            public class ResponseRobotStatusParam
            {
                public string RobotPosition { get; set; } = "";
                public string StatusMove { get; set; } = "";
                public string ErrorMessage { get; set; } = "";

            }
        }
        public class FromVision
        {
            [cFunc("Pong")]
            public class ResponsePong : cCTRComBase
            {
                public ResponsePong()
                {
                    Command = "Pong";
                }
            }
            [cFunc("Trigger")]
            public class ResponseTrigger : cCTRComBase
            {
                public ResponseTrigger()
                {
                    Command = "Trigger";
                    MessageType = "Response";
                    Source = CommunicationConfig.LocalName;
                    Target = CommunicationConfig.RemoteName;
                }

                public string Camera { get; set; } = "";
                public bool Accepted { get; set; }
                public string Status { get; set; } = "";
                public string ErrorCode { get; set; } = "";
                public string ErrorMessage { get; set; } = "";
            }

            [cFunc("InspectionResult")]
            public class EventInspectionResult : cCTRComBase
            {
                public EventInspectionResult()
                {
                    Command = "InspectionResult";
                    MessageType = "Event";
                    Source = CommunicationConfig.LocalName;
                    Target = CommunicationConfig.RemoteName;
                }
                public string Camera { get; set; } = "";
                public FuncParamResult FuncParam { get; set; }
                    = new FuncParamResult();
            }

            [cFunc("Status")]
            public class ResponseStatus : cCTRComBase
            {
                public ResponseStatus()
                {
                    Command = "Status";
                    MessageType = "Response";
                    Source = CommunicationConfig.LocalName;
                    Target = CommunicationConfig.RemoteName;
                }

                public bool IsReady { get; set; }
                public bool IsBusy { get; set; }
                public bool IsAuto { get; set; }
                public string Meassage { get; set; }
                public CameraStatus[] Cameras { get; set; }
                    = new CameraStatus[0];
            }
            [cFunc("RecipeChange")]
            public class ResponseRecipeControl : cCTRComBase
            {
                public ResponseRecipeControl()
                {
                    Command = "RecipeChange";
                    Source = CommunicationConfig.LocalName;
                    Target = CommunicationConfig.RemoteName;
                }
                public RequestRecipeParam RecipeParam { get; set; }
                    = new RequestRecipeParam();
            }
            [cFunc("RobotStatus")]
            public class RequestRobotStatus : cCTRComBase
            {
                public RequestRobotStatus()
                {
                    Command = "RobotStatus";
                    Source = CommunicationConfig.LocalName;
                    Target = CommunicationConfig.RemoteName;
                }
                public ResponseRobotStatusParam RobotStatusParam { get; set; }
                    = new ResponseRobotStatusParam();
            }
            public class CameraStatus
            {
                public string Camera { get; set; } = "";
                public bool IsConnected { get; set; }
                public bool IsJobLoaded { get; set; }
                public string Recipe { get; set; } = "";
                public string State { get; set; } = "OFFLINE";
            }
            public class FuncParamResult
            {
                public string InnerID { get; set; } = "";
                public string CellID { get; set; } = "";
                public string Process { get; set; } = "";
                public string Result { get; set; } = "ERROR";
                public double Score { get; set; }
                public double CycleTimeMs { get; set; }
                public string ErrorCode { get; set; } = "";
                public string ErrorMessage { get; set; } = "";
                public string ImagePath { get; set; } = "";
            }
        }
    }
}
