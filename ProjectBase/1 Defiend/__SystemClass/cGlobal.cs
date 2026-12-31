using System.IO;

namespace VisionBase
{
    public class cGlobal
    {
        public static bool IsSimulator = true;

        public static eAccessLevel LoginLevel = eAccessLevel.None;
        public static int mCurrentRcp = 0;

        public static string GetRecipeName(int pNumber)
        {
            string rcpFilePath = $@"{cFilePaths.Recipe}\RCP_{pNumber:00}.xml";

            if (File.Exists(rcpFilePath))
            {
                cParameter parameter = new cParameter();
                parameter.InitRecipeParameter();
                parameter.Load(rcpFilePath);
                string receipeName = parameter.Get(cParams.cRcp.eDefault.PPID);
                return receipeName;
            }

            return "";
        }
    }
}
