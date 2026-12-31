
using ProjectCommon.Parameters;

namespace VisionBase
{
    public class cParams
    {
        public enum eEquipment
        {
            [cParameter(eParamType.INT, "1", "1", "99")] WORK_RECIPE,
            [cParameter(eParamType.STRING, "EQP", "", "")] EQPID,
            [cParameter(eParamType.PATH_DIRECTORY, "D:\\Images", "", "")] IMAGE_DIRECTORY,
            [cParameter(eParamType.BOOL, "FALSE", "", "")] USE_SAVE_ORIGINAL_IMAGE,
        }

        public enum eSystem
        {
            [cParameter(eParamType.PATH_DIRECTORY, "D:\\Project", "", "")] DATA_PATH,
            [cParameter(eParamType.PATH_DIRECTORY, "D:\\Project\\Log", "", "")] LOG_STORAGE_PATH,
            [cParameter(eParamType.INT, "30", "0", "365")] LOG_STORAGE_DAYS,
            [cParameter(eParamType.BOOL, "FALSE", "", "")] USE_AUTO_BACKUP,
            [cParameter(eParamType.PATH_DIRECTORY, "D:\\ProjectBacup\\", "", "")] BACKUP_STORAGE_PATH,
            [cParameter(eParamType.INT, "1", "1", "365")] BACKUP_STORAGE_DAYS
        }

        public class cRcp
        {
            #region # Parameter Define #
            public enum eDefault
            {
                [cParameter(eParamType.STRING, "UNKNOWN", "", "")] PPID,
                [cParameter(eParamType.INT, "10", "10", "999999")] EXPOSURE_VALUE,

                [cParameter(eParamType.INT, "255", "0", "255")] LIGHT_VALUE,

                [cParameter(eParamType.INT, "90", "50", "99")] MATCHING_RATE,
            }
            #endregion

            public enum eRcpParameters
            {
            }
        }
    }


}



