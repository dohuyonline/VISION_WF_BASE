using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prj
{
    /// <summary>
    /// 현재 Aligner의 Firmware 버전을 확인합니다. 유저측에 제공된 Aligner의 유지 보수를 위한 확인차 사용 되며, 최신 버전은 유저에게 통보없이 발표 될 수 있음을 알려드립니다.
    //※  Barcode Reding Type일 경우 Version에 _B을 추가된다.
    /// </summary>
    public class Mid0001 : Mid
    {
        public const int MID = 0001;
        public const string MID_NAME = "VER";

        public Mid0001() 
        {

        }

        public override Mid ProcessPackage(int mid, string pack)
        {
            PACK = pack;

            return this;
        }

        public string AckPack()
        {
            return "<VER";
        }

        public string VersionPack(string sVersion)
        {
            return $"@Ver {sVersion}";
        }
    }
}
