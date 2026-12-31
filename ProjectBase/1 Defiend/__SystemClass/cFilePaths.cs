using System.IO;

namespace VisionBase
{
    internal abstract class cFilePaths
    {
        public static string AssemblyLocation     { get; private set; }
        public static string SequenceDatas { get; private set; }
        public static string Datas                { get; private set; }
        public static string ConfigFilePathSystem { get; private set; }
        public static string ConfigFilePathEQ     { get; private set; }
        public static string ReasonCodeFilePath { get; private set; }
        public static string PositionFilePath     { get; private set; }
        
        public static string Recipe               { get; private set; }
        public static string Language             { get; private set; }

        public static string SystemPassword       { get; private set; }
        
        public static string SysConfigFilePath    { get; private set; }

        public static string ChannelTmdInfo          { get; private set; }
        
        public static void SetAssemblyLocation(string pAssemblyLocation)
        {
            if(Directory.Exists(pAssemblyLocation) == false)
            {
                Directory.CreateDirectory(pAssemblyLocation);
            }

            AssemblyLocation     = pAssemblyLocation;
            SysConfigFilePath    = $@"{AssemblyLocation}\SysConfig.db"; 

            Recipe               = $@"{AssemblyLocation}\Recipe"; 
            Datas                = $@"{AssemblyLocation}\Datas";
            SequenceDatas = $@"{AssemblyLocation}\SequenceDatas";
            
            SystemPassword       = $@"{Datas}\Password.ini"; 
            ConfigFilePathSystem = $@"{Datas}\SystemConfig.xml";  
            PositionFilePath     = $@"{Datas}\Position.xml";
            ConfigFilePathEQ     = $@"{Datas}\EQConfig.xml"; 
            Language             = $@"{Datas}\Language\";
            ReasonCodeFilePath   = $@"{Datas}\ReasonCodeMapping.ini";
            ChannelTmdInfo = $@"{Datas}\Channel\";
        }
    }
}
