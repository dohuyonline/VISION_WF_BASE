using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prj
{
    /// <summary>
    /// Chuck의 진공을 On 시키는 명령입니다. 수동으로 Chuck의 진공을 체크하거나 Wafer를 잡아줄 때 사용됩니다. 
    /// </summary>
    public class Mid0006 : Mid
    {
        public const int MID = 0006;
        public const string MID_NAME = "VON";

        public Mid0006() 
        {

        }

        public override Mid ProcessPackage(int mid, string pack)
        {
            PACK = pack;

            return this;
        }

        public string AckPack()
        {
            return "<VON";
        }

        public string ResultPack()
        {
            return "@VON";
        }
    }
}
