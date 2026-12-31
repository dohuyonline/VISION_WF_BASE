using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prj
{
    /// <summary>
    /// Aligner를 매뉴얼 모드로 전환 합니다. 
    /// RPS 시리즈에서는 Pre-Aligner의 자동 운전 중 실수로 조그 운전 등의 명령을 인식할 경우를 예방하기 위해 수동/자동 운전 모드를 분류하고 있습니다. 
    /// 수동 운전시 얼라인 명령인 AGN 명령은 실행 할 수 없으니 확인 바랍니다.
    /// </summary>
    public class Mid0011 : Mid
    {
        public const int MID = 0011;
        public const string MID_NAME = "MAN";

        public Mid0011() 
        {

        }

        public override Mid ProcessPackage(int mid, string pack)
        {
            PACK = pack;

            return this;
        }

        public string AckPack(double angle)
        {
            return "<MAN";
        }

        public string ResultPack()
        {
            return "@MAN";
        }
    }
}
