using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prj
{
    public abstract class Mid
    {
        public string PACK;

        public virtual Mid ProcessPackage(int mid, string pack)
        {
            return this;
        }


        public virtual string Pack()
        {
            return "";
        }
        public virtual byte[] PackBytes() => Encoding.ASCII.GetBytes(Pack());
    }
}
