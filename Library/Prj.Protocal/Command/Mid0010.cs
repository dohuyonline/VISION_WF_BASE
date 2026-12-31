using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prj
{
    /// <summary>
    /// Chuck을 매뉴얼로 회전 시킵니다. 회전 방향은 CCW 이며 0.01~ 3.00도의 값으로 회전 시킬 수 있습니다.
    // 사용을 하지 않는 다면 0으로 설정 합니다.
    /// </summary>
    public class Mid0010 : Mid
    {
        public const int MID = 0010;
        public const string MID_NAME = "AUT";

        public Mid0010() 
        {

        }

        public override Mid ProcessPackage(int mid, string pack)
        {
            PACK = pack;

            return this;
        }

        public string AckPack()
        {
            return "<AUT";
        }

        public string ResultPack()
        {
            return "@AUT";
        }
    }
}
