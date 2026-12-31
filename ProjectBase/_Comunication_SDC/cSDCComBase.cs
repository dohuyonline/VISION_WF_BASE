using System;
using System.Reflection;
using System.Text.Json.Serialization;

namespace VisionBase._Comunication_SDC
{
    public class cSDCComBase
    {
        [JsonPropertyOrder(1)]
        [JsonPropertyName("command")]
        public string Command { get; set; } = string.Empty;


        public cSDCComBase()
        {
            Command = cCmdIDAttribute.GetID(GetType());
        }
    }

    public class cInspRequestBase : cSDCComBase
    {
        [JsonPropertyName("insp_type")]
        public string InspType { get; set; }
    }

    public class cAIOption
    {
        [JsonPropertyName("enable")]
        public string enable { get; set; }

        [JsonPropertyName("model")]
        public string model { get; set; }

    }

    public class cRecipeMeasurement
    {
        [JsonPropertyName("points")]
        public string[] Points { get; set; }
    }

    public class cRecipeValue
    {
        [JsonPropertyName("product_code")]
        public string ProductCode { get; set; }

        [JsonPropertyName("recipe_name")]
        public string RecipeName { get; set; }

        [JsonPropertyName("source_iwp_file")]
        public string SourceIwpFile { get; set; }

        [JsonPropertyName("recipe_id")]
        public int RecipeId { get; set; }

        [JsonPropertyName("insp_type")]
        public string InspType { get; set; }

        [JsonPropertyName("maker")]
        public string Maker { get; set; }

        [JsonPropertyName("size")]
        public string Size { get; set; }

        [JsonPropertyName("pitch")]
        public double Pitch { get; set; }

        [JsonPropertyName("thickness_spot")]
        public string ThicknessSpot{ get; set; }

        [JsonPropertyName("modify_date")]
        public string ModifyDate { get; set; }

        [JsonPropertyName("image")]
        public string Image { get; set; }

        [JsonPropertyName("ai_inspection")]
        public cAIOption AiInspection { get; set; }

        [JsonPropertyName("measurement")]
        public cRecipeMeasurement Points { get; set; }
    }
    public class cRecipeRequestBase : cInspRequestBase
    {

        [JsonPropertyName("recipe_name")]
        public string RecipeName { get; set; }

        [JsonPropertyName("recipe_id")]
        public int RecipeId { get; set; }

        [JsonPropertyName("model")]
        public string Model { get; set; }

        [JsonPropertyName("size")]
        public string Size { get; set; }

        [JsonPropertyName("pitch")]
        public double Pitch { get; set; }

        [JsonPropertyName("thickness_spot")]
        public string ThicknessSpot { get; set; }
    }

    public class cResponseBase : cSDCComBase
    {
        [JsonPropertyOrder(2)]
        [JsonPropertyName("result")]
        public int Result { get; set; } = 0; //// -1(ng), 1(ok)

        [JsonPropertyOrder(3)]
        [JsonPropertyName("msg")]
        public string Msg { get; set; } = string.Empty;

        [JsonPropertyOrder(4)]
        [JsonPropertyName("status")]
        public int Status { get; set; } = 0; ////-1(ng), 1(IDLE), 2(RUN), 3(ERROR)
    }
    public class cInspResponseBase : cResponseBase
    {
        [JsonPropertyName("insp_type")]
        public string InspType { get; set; }
    }
    public class cRecipeResponseBase : cInspResponseBase
    {

        [JsonPropertyName("recipe_name")]
        public string RecipeName { get; set; }

        [JsonPropertyName("recipe_id")]
        public int RecipeId { get; set; }

        [JsonPropertyName("model")]
        public string Model { get; set; }

        [JsonPropertyName("size")]
        public string Size { get; set; }

        [JsonPropertyName("pitch")]
        public double Pitch { get; set; }

        [JsonPropertyName("thickness_spot")]
        public string ThicknessSpot { get; set; }
    }

    [AttributeUsage(AttributeTargets.Class)]
    public class cCmdIDAttribute : Attribute
    {
        public string CmdID { get; }

        public cCmdIDAttribute(string pCmdID)
        {
            CmdID = pCmdID;
        }

        public static string GetID(Type pType)
        {
            var attr = pType.GetCustomAttribute< cCmdIDAttribute>();
            return attr.CmdID;
        }
    }

}
