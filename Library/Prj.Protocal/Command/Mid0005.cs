using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prj
{
    /// <summary>
    /// Y축과 Z축 모터를 원점으로 돌려놓는 명령입니다. 명령이 실행되면 각 모터는 원점 리밋센서를 감지하고 각자의 ORIGIN 위치로 이동하게 됩니다. 원점 복귀 완료시에는 완료 신호가 발송 됩니다.
    /// </summary>
    public class Mid0005 : Mid
    {
        public const int MID = 0005;
        public const string MID_NAME = "HOM";

        public Mid0005() 
        {

        }

        public override Mid ProcessPackage(int mid, string pack)
        {
            PACK = pack;

            return this;
        }

        public string AckPack()
        {
            return "<HOM";
        }

        public string ResultPack()
        {
            return "@HOM";
        }
    }
}
