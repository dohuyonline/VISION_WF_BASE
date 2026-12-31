using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prj
{
    /// <summary>
    /// Pre-Aligner 를 Align 할 수 있는 자동 운전 모드로 설정합니다. 이 값은 얼라이너의 기본 값 입니다. 자동 운전 모드 중에는 수동 운전 모드에서 사용하는 명령은 사용할 수 없습니다.
    /// </summary>
    public class Mid0008 : Mid
    {
        public const int MID = 0010;
        public const string MID_NAME = "TLL";
        public double Angle { get; set; }

        public Mid0008() 
        {

        }

        public override Mid ProcessPackage(int mid, string pack)
        {
            PACK = pack;
            //
            Angle = Convert.ToDouble(pack.Substring(pack.IndexOf(MID_NAME), pack.Length - pack.IndexOf(MID_NAME)));

            return this;
        }

        public string AckPack(double angle)
        {
            return $"<TLL {angle}";
        }

        public string ResultPack()
        {
            return "@TLL";
        }
    }
}
