using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prj
{
    /// <summary>
    ///  Aligner의 Wafer Align을 시작합니다. Align 결과에 따라 완료 또는 에러코드가 Aligner로부터 반환됩니다.
    /// </summary>
    public class Mid0002 : Mid
    {
        public const int MID = 0002;
        public const string MID_NAME = "AGN";

        public Mid0002() 
        {

        }

        public override Mid ProcessPackage(int mid, string pack)
        {
            PACK = pack;

            return this;
        }

        public string AckPack()
        {
            return "<AGN 0";
        }

        public string ResultPack(double dx, double dy, double dt, string sid = "")
        {
            if(string.IsNullOrWhiteSpace(sid))
                return $"@AGN [{dx},{dy},{dt}]";
            else
                return $"@AGN [{dx},{dy},{dt},{sid}]";
        }
    }
}
