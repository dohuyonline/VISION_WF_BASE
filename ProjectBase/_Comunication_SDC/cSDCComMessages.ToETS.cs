using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace VisionBase._Comunication_SDC
{
    public partial class cSDCComMessages
    {



        public class ToETS
        {

            [cCmdID("COM00")]
            public class ComInitResponse : cResponseBase
            {
            }

            [cCmdID("COM01")]
            public class ComGetStatus : cResponseBase
            {
            }

            [cCmdID("COM02")]
            public class ComSetParamResponse : cResponseBase
            {
                [JsonPropertyName("key")]
                public string Key { get; set; } = string.Empty;

                [JsonPropertyName("value")]
                public string Value { get; set; } = string.Empty;

            }

            [cCmdID("COM03")]
            public class ComGetParamResponse : cResponseBase
            {
                [JsonPropertyName("key")]
                public string Key { get; set; } = string.Empty;

                [JsonPropertyName("value")]
                public string Value { get; set; } = string.Empty;
            }

            [cCmdID("COM04")]
            public class ComHeartbeatResponse : cResponseBase
            {
                [JsonPropertyName("timestamp")]
                public string TimeStamp { get; set; } = string.Empty;  //yy-mm-dd HH:mm:ss.fff


            }

            [cCmdID("COM05")]
            public class ComErrorListResponse : cResponseBase
            {
                [JsonPropertyName("error_count")]
                public int ErrorCount { get; set; } = 0;
                [JsonPropertyName("error_count")]
                public string[] error_names { get; set; } 

            }

            [cCmdID("COM99")]
            public class ComEmergencyResponse : cResponseBase
            {
            }


            [cCmdID("COM52")]
            public class ComStatusChangeReport : cResponseBase
            {
            }


            [cCmdID("INS00")]
            public class InspRecipeAddResponse : cRecipeResponseBase
            {
                [JsonPropertyName("recipe")]
                public cRecipeValue Recipe;

                [JsonPropertyName("recipe_action")]
                public string RecipeAction;

                [JsonPropertyName("vaildation_skipped")]
                public string VaildationSkipped;

            }

            [cCmdID("INS01")]
            public class InspRecipeUpdateResponse : cRecipeResponseBase
            {
            }

            [cCmdID("INS02")]
            public class InspRecipeDeleteResponse : cResponseBase
            {
            }

            [cCmdID("INS03")]
            public class InspRecipeLoadResponse : cRecipeResponseBase
            {
                [JsonPropertyName("recipe")]
                public cRecipeValue Recipe;
                [JsonPropertyName("recipe_action")]
                public string Recipe_action;
            }


            [cCmdID("INS04")]
            public class InspGetCurrentRecipeInfoResponse : cRecipeResponseBase
            {
            }

            [cCmdID("INS05")]
            public class InspGetRecipeListResponse : cInspResponseBase
            {

                [JsonPropertyName("recipe_count")]
                public int RecipeCount { get; set; }
                [JsonPropertyName("recipe_name_list")]
                public string[] RecipeNameList { get; set; }

                [JsonPropertyName("recipe_id_list")]
                public int[] RecipeIDList { get; set; }
            }

            [cCmdID("INS06")]
            public class InspGetRecipeInfoResponse : cRecipeResponseBase
            {
            }

            [cCmdID("INS10")]
            public class InspResultSharedMemoryOpenResponse : cInspResponseBase
            {
            }

            [cCmdID("INS11")]
            public class InspResultSharedMemoryOpenRequest : cInspResponseBase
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

            [cCmdID("INS20")]
            public class InspStartResponse : cInspResponseBase
            {
            }

            [cCmdID("INS21")]
            public class InspAbortResponse : cInspResponseBase
            {
            }

            [cCmdID("INS22")]
            public class InspGetCurrentInspectionProgressResponse : cSDCComBase
            {
                [JsonPropertyName("progress_rate")]
                public int ProgressRate { get; set; }
            }


            [cCmdID("INS51")]
            public class InspEndInspectRequest : cRecipeResponseBase
            {
                [JsonPropertyName("judge")]
                public string Judge { get; set; }

                [JsonPropertyName("ng_code")]
                public string NgCode { get; set; }

                [JsonPropertyName("ng_desciption")]
                public string NgDesciption { get; set; }
            }

        }
    }
}
