
using System;
using System.Globalization;
using System.Reflection;

namespace VisionBase
{
    public class cVersion
    {
        private static string mVer;

        public static string Ver
        {
            get
            {
                SetBuildTimeVersion();
                return mVer;
            }
        }

        public static string VersionNote
        {
            get
            {
                System.Text.StringBuilder sb = new System.Text.StringBuilder("This Version: ");
                sb.AppendLine(Ver);

                //sb.AppendLine("//---------------------------------------------------------------------------------------------------//");
                //sb.AppendLine("Version: ");
                //sb.AppendLine("Date: ");
                //sb.AppendLine("Discription: ");
                //sb.AppendLine("     1. ");
                //sb.AppendLine("     2. ");
                //sb.AppendLine("//---------------------------------------------------------------------------------------------------//");
                return sb.ToString();
            }
        }


        private static void SetBuildTimeVersion()
        {
            string strVersionText = Assembly.GetExecutingAssembly().FullName
                    .Split(',')[1]
                    .Trim()
                    .Split('=')[1];

            int intDays = Convert.ToInt32(strVersionText.Split('.')[2]);
            DateTime refDate = new DateTime(2000, 1, 1);
            DateTime dtBuildDate = refDate.AddDays(intDays);

            int intSeconds = Convert.ToInt32(strVersionText.Split('.')[3]);
            intSeconds *= 2;
            TimeSpan time = new TimeSpan(0,0,intSeconds);
            dtBuildDate = dtBuildDate.AddSeconds(intSeconds);

            DaylightTime daylingTime = TimeZone.CurrentTimeZone.GetDaylightChanges(dtBuildDate.Year);
            if (TimeZone.IsDaylightSavingTime(dtBuildDate, daylingTime))dtBuildDate = dtBuildDate.Add(daylingTime.Delta);

            mVer = string.Format("Ver. {0}_{1}", dtBuildDate.ToString("yyMMdd"), time.Hours.ToString("00"));
        }
     
    }
}
