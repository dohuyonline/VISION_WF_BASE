using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prj
{
    /// <summary>
    /// Pre-Aligner에 올려진 Wafer를 감지 합니다.
    /// Wafer가 감지 될경우 “EXT” , 감지되지 않을경우 “NOT” 을 Return 합니다. 초기화(HOM) 명령을 먼저 선행하여야 동작 합니다.
    /// </summary>
    public class Mid0012 : Mid
    {
        public const int MID = 0012;
        public const string MID_NAME = "WCK";

        public Mid0012() 
        {

        }

        public override Mid ProcessPackage(int mid, string pack)
        {
            PACK = pack;

            return this;
        }

        public string AckPack(double angle)
        {
            return "<WCK";
        }

        public string ResultPack(bool exist = true)
        {
            if(exist is true)   return "@EXT";
            else                return "@NOT";
        }
    }
}
