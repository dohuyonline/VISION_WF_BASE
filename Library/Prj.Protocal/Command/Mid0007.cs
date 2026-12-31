using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prj
{
    /// <summary>
    /// Chuck의 진공을 Off 시키는 명령입니다. Turn on 시켰던 Chuck의 진공을 대기 상태로 풀어줍니다. 
    /// </summary>
    public class Mid0007 : Mid
    {
        public const int MID = 0007;
        public const string MID_NAME = "VOF";

        public Mid0007() 
        {

        }

        public override Mid ProcessPackage(int mid, string pack)
        {
            PACK = pack;

            return this;
        }

        public string AckPack()
        {
            return "<VOF";
        }

        public string ResultPack()
        {
            return "@VOF";
        }
    }
}
