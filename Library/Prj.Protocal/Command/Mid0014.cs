using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prj
{
    /// <summary>
    ///  Pre-Aligner의 상태가 wafer 투입이 가능한 상태인지 체크한다. Stage(X/Y/Theta)의 위치, 기존 wafer 유무 등을 확인한다.
    /// </summary>
    public class Mid0014 : Mid
    {
        public const int MID = 0014;
        public const string MID_NAME = "AYR";

        public Mid0014() 
        {

        }

        public override Mid ProcessPackage(int mid, string pack)
        {
            PACK = pack;

            return this;
        }

        public string AckPack(double angle)
        {
            return "<AYR";
        }

        public string ResultPack()
        {
            return "@AYR";
        }
    }
}
