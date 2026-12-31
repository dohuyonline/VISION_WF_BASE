using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prj
{
    /// <summary>
    /// Pre-Aligner의 상태를 체크한다. 상태는 동작가능/Z축업다운/Vacuum센싱 3가지로 나뉜다. 
    /// 이 명령을 통해 현재 Aligner의 상황을 판단할 수 있다. 상태 체크시 응답 후 재 전송을 기본으로 하며, 전송 속도는 500ms를 권장한다.
    /// </summary>
    public class Mid0013 : Mid
    {
        public const int MID = 0013;
        public const string MID_NAME = "STA";

        public Mid0013() 
        {

        }

        public override Mid ProcessPackage(int mid, string pack)
        {
            PACK = pack;

            return this;
        }

        public string AckPack(double angle)
        {
            return "<STA";
        }

        public string ResultPack(eStatus_Zeus status, eVacuum_Zeus vacuum, eMode_Zeus mode, eWafer_Zeus wafer)
        {
            return $"@{Convert.ToInt32(status)}{Convert.ToInt32(vacuum)}{Convert.ToInt32(mode)}{Convert.ToInt32(wafer)}";
        }
    }
}
