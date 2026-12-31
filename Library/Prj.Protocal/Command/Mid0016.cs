using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prj
{
    /// <summary>
    ///  Pre-Aligner의 축들을 home초기화를 진행한다. 전원 on시, +/- limit sensor error시 등에 진행한다.
    /// </summary>
    public class Mid0016 : Mid
    {
        public const int MID = 0014;
        public const string MID_NAME = "INT";

        public Mid0016() 
        {

        }

        public override Mid ProcessPackage(int mid, string pack)
        {
            PACK = pack;

            return this;
        }

        public string AckPack(double angle)
        {
            return "<INT";
        }

        public string ResultPack()
        {
            return "@INT";
        }
    }
}
