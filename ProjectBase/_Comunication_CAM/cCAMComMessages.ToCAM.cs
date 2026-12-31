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

        public class ToCAM
        {

            [cFunc("Run")]
            public class RequestRun : cCAMComBase
            {

                [JsonPropertyOrder(3)]
                public string CurrentDate { get; set; }

                [JsonPropertyOrder(4)]
                public RequestFuncParam FuncParam { get; set; }

                public RequestSaveParam SaveParam { get; set; }
            }

            [cFunc("Live")]
            public class RequestLive : cCAMComBase
            {
                [JsonPropertyOrder(3)]
                public RequestLEDParam LEDParam { get; set; }
            }

            [cFunc("Stop")]
            public class RequestStop : cCAMComBase
            {
            }

            [cFunc("Status")]
            public class RequestStatus : cCAMComBase
            {
            }

            [cFunc("GetProcessInfo")]
            public class RequestProcessInfo : cCAMComBase
            {
            }

            [cFunc("SharedMemoryStatus")]
            public class RequestSharedMemoryStatus : cCAMComBase
            {
            }

            public class RequestFuncParam
            {
                public string SampleID { get; set; }
                public string Process { get; set; }
                public string ROI { get; set; }
                public string ExposureTime { get; set; }
            }

            public class RequestSaveParam
            {
                public string ImageFormat { get; set; }
                public string SavePath { get; set; }
                public string FileName { get; set; }
                public string ResultName { get; set; }
            }


            public class RequestLEDParam
            {
                public string R { get; set; }
                public string G { get; set; }
                public string B { get; set; }
            }
        }
    }
}
