using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace VisionBase._Comunication_SDC
{


    ///// <summary>
    ///// ALL00 응답 결과 구조 (Return Value)
    ///// </summary>
    //public class InitResult
    //{
    //    [JsonPropertyName("status")]
    //    public int Status { get; set; } // OK(1), Fail(-1)

    //    [JsonPropertyName("msg")]
    //    public string Msg { get; set; } = string.Empty; // "OK" 등
    //}

    public partial class cSDCComMessages
    {


        public class ToSDC
        {


            [cCmdID("COM00")]
            public class ComInitRequest : cSDCComBase
            {
            }

            [cCmdID("COM01")]
            public class ComGetStatusRequest : cSDCComBase
            {
            }

            [cCmdID("COM02")]
            public class ComSetParamRequest : cSDCComBase
            {
                [JsonPropertyOrder(2)]
                [JsonPropertyName("key")]
                public string Key { get; set; } = string.Empty;

                [JsonPropertyOrder(3)]
                [JsonPropertyName("value")]
                public string Value { get; set; } = string.Empty;
            }

            [cCmdID("COM03")]
            public class ComGetParamRequest : cSDCComBase
            {
                [JsonPropertyOrder(2)]
                [JsonPropertyName("key")]
                public string Key { get; set; } = string.Empty;
            }

            [cCmdID("COM04")]
            public class ComHeartbeatRequest : cSDCComBase
            {
            }

            [cCmdID("COM05")]
            public class ComErrorListRequest : cSDCComBase
            {
            }

            [cCmdID("COM51")]
            public class ComRequestData : cSDCComBase
            {
            }

            [cCmdID("COM99")]
            public class ComEmergencyRequest : cSDCComBase
            {
            }


            [cCmdID("INS00")]
            public class InspRecipeAddRequest : cRecipeRequestBase
            {

            }

            [cCmdID("INS01")]
            public class InspRecipeUpdateRequest : cRecipeRequestBase
            {
            }

            [cCmdID("INS02")]
            public class InspRecipeDeleteRequest : cRecipeRequestBase
            {
            }

            [cCmdID("INS03")]
            public class InspRecipeLoadRequest : cRecipeRequestBase
            {
            }

            [cCmdID("INS04")]
            public class InspGetCurrentRecipeInfoRequest : cRecipeRequestBase
            {
            }

            [cCmdID("INS05")]
            public class InspGetRecipeListRequest : cRecipeRequestBase
            {
            }

            [cCmdID("INS06")]
            public class InspGetRecipeInfoRequest : cRecipeRequestBase
            {

            }

            [cCmdID("INS10")]
            public class InspResultSharedMemoryOpenRequest : cInspRequestBase
            {
                [JsonPropertyName("image_address")]
                public string ImageAddress { get; set; }
                [JsonPropertyName("imageW")]
                public int ImageWidth { get; set; }
                [JsonPropertyName("imageH")]
                public int ImageHeight { get; set; }
                [JsonPropertyName("image_count")]
                public int ImageCount { get; set; }


            }
            //ImageAddress ImageWidth * ImageHeight * ImageCount

            [cCmdID("INS11")]
            public class InspResultSharedMemoryOpenResponse : cInspRequestBase
            {
            }


            [cCmdID("INS20")]
            public class InspStartRequest : cRecipeRequestBase
            {

                [JsonPropertyName("Image Width")]
                public int ImageWidth{ get; set; }
                [JsonPropertyName("Image Height")]
                public int ImageHeight{ get; set; }

                [JsonPropertyName("Tape Counts")]
                public int TapeCounts { get; set; }

                [JsonPropertyName("Tape Numbers")]
                public int[] Numbers { get; set; }

                [JsonPropertyName("Shared Memory Counts")]
                public int SharedMemoryCounts { get; set; }
                [JsonPropertyName("Data Type Length")]
                public int DataTypeLength { get; set; }

                [JsonPropertyName("image address")]
                public string[] ImageAddress { get; set; }





                //[JsonPropertyName("successful")]
                //public bool[] Successful { get; set; }

                //[JsonPropertyName("image_origins")]
                //public string[] ImageOrigins { get; set; }


                //[JsonPropertyName("ref_filepath")]
                //public string RefFilePath { get; set; }

            }


            [cCmdID("INS21")]
            public class InspAbortRequest : cRecipeRequestBase
            {
            }


            [cCmdID("INS22")]
            public class InspGetCurrentInspectionProgressRequest : cRecipeRequestBase
            {
            }

            [cCmdID("INS51")]
            public class InspEndInspectResponse : cInspResponseBase
            {
            }

        }
    }
}
