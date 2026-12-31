using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prj
{
    /// <summary>
    /// Aligner에서 발생된 에러 상태 및 알람을 리셋하는 명령입니다. 에러 상태 중에 있는 Aligner는 AGN명령 등의 얼라인명령을 실행 할 수 없으며, 에러 리셋 후 동작시켜 주시기 바랍니다
    /// </summary>
    public class Mid0003 : Mid
    {
        public const int MID = 0003;
        public const string MID_NAME = "RST";

        public Mid0003() 
        {

        }

        public override Mid ProcessPackage(int mid, string pack)
        {
            PACK = pack;

            return this;
        }

        public string AckPack()
        {
            return "<RST";
        }

        public string ResultPack()
        {
            return "@RST";
        }
    }
}
