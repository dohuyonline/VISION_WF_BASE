using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace VisionBase._Comunication_CAM
{
    public partial class cCAMComMessages
    {
        public class ToETS
        {

            [cFunc("Run")]
            public class ResponseRun : ResponseBase
            {
                [JsonPropertyOrder(6)]
                public ResponseResultData ResultData { get; set; }
            }

            [cFunc("Live")]
            public class ResponseLiveStart : ResponseBase
            {

                [JsonPropertyOrder(6)]
                public ResponseLiveResultData ResultData { get; set; }
            }

            [cFunc("Stop")]
            public class ResponseLiveStop : ResponseBase
            {
                [JsonPropertyOrder(6)]
                public ResponseLiveResultData ResultData { get; set; }
            }

            [cFunc("Status")]
            public class ResponseStatus : ResponseBase
            {
                [JsonPropertyOrder(6)]
                public ResponseStatusResultData ResultData { get; set; }
            }

            [cFunc("GetProcessInfo")]
            public class ResponseProcessInfo : ResponseBase
            {
                [JsonPropertyOrder(6)]
                public ResponseProcessInfoResultData ResultData { get; set; }
            }


            [cFunc("SharedMemoryStatus")]
            public class ResponseSharedMemoryStatus : ResponseBase
            {
                [JsonPropertyOrder(6)]
                public ResponseSharedMemoryStatusResultData ResultData { get; set; }
            }

            public class ResponseBase : cCAMComBase
            {

                [JsonPropertyOrder(3)]
                public string Result { get; set; } //OK, NG
                [JsonPropertyOrder(4)]
                public int ResultCode { get; set; } //OK: 0, NG : else
                [JsonPropertyOrder(5)]
                public string ProcDate { get; set; }

            }

            public class ResponseResultData
            {
                public string SampleID { get; set; }
                public string Process { get; set; }
                public int ROI { get; set; }
                public string ExposureTime { get; set; }
                public string[] FileName { get; set; }
            }

            public class ResponseLiveResultData
            {
                public string SHM_Address { get; set; }
                public int Width { get; set; }
                public int Height { get; set; }
                public int Channel { get; set; }
            }

            public class ResponseStatusResultData
            {
                public string Camera { get; set; }//OK, NG
                public string Device { get; set; }//OK, NG
                public string Automode { get; set; }//OK, NG
            }

            public class ResponseProcessInfoResultData
            {
                public string ProcessCount { get; set; }
                public string Device { get; set; }
                public string Automode { get; set; }
            }
            public class ResponseSharedMemoryStatusResultData
            {
                public string SHM_Address { get; set; } //Address
                public string SHM_Open { get; set; } //OK, NG
                public int Width { get; set; }
                public int Height { get; set; }
                public int Channel { get; set; } //Mono:1, Color: 3
            }

        }
    }
}
