using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prj
{
    /// <summary>
    /// 
    /// </summary>
    public class Mid0015 : Mid
    {
        public const int MID = 0015;
        public const string MID_NAME = "RCP";

        public Mid0015() 
        {

        }

        public override Mid ProcessPackage(int mid, string pack)
        {
            PACK = pack;

            return this;
        }

        public string AckPack(double angle)
        {
            return "<RCP";
        }

        public string ResultPack()
        {
            return "@RCP";
        }
    }
}
