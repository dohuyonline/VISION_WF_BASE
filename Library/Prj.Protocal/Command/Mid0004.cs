using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prj
{
    /// <summary>
    ///  Aligner에서 발생된 에러의 상태 및 알람의 리스트를 리턴하는 명령입니다. 에러가 복수일 경우 복수의 리턴이 올 수 있습니다. 
    /// </summary>
    public class Mid0004 : Mid
    {
        public const int MID = 0004;
        public const string MID_NAME = "ERR";

        public Mid0004() 
        {

        }

        public override Mid ProcessPackage(int mid, string pack)
        {
            PACK = pack;

            return this;
        }

        public string AckPack()
        {
            return "<ERR";
        }

        public string ResultPack(eError_Zeus error = eError_Zeus.No_Error)
        {
            int iErr = Convert.ToInt32(error);
            return $"@E{00:iErr}";
        }
    }
}
