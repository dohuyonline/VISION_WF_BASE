using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prj
{
    public enum InterpreterMode
    {
        Both = 0,
        Controller = 1,
        Integrator = 2
    }

    public class MidInterpreter
    {
        public MidInterpreter()
        {

        }

        public string Pack(Mid mid) => mid.Pack();

        public byte[] PackBytes(Mid mid) => mid.PackBytes();

        public Mid Parse(string package)
        {
            int iMid = -1;
            string sMid = string.Empty;

            Array processList = Enum.GetValues(typeof(eCommand_Zeus));

            foreach (var cmd in processList)
            {
                sMid = Enum.GetName(typeof(eCommand_Zeus), cmd);

                if (package.Contains(sMid))
                {
                    iMid = Convert.ToInt32(cmd);
                    break;
                }
            }

            if (iMid == -1) return null;

            var template = GetMessageTemplate(iMid);
            return template.ProcessPackage(iMid, package);
        }


        private Mid GetMessageTemplate(int mid)
        {
            Mid template;

            switch (mid)
            {
                default: template = new Mid0001(); break;
                case 1 : template = new Mid0001(); break;
                case 2 : template = new Mid0002(); break;
                case 3 : template = new Mid0003(); break;
                case 4 : template = new Mid0004(); break;
                case 5 : template = new Mid0005(); break;
                case 6 : template = new Mid0006(); break;
                case 7 : template = new Mid0007(); break;
                case 8 : template = new Mid0008(); break;
                case 9 : template = new Mid0009(); break;
                case 10: template = new Mid0010(); break;
                case 11: template = new Mid0011(); break;
                case 12: template = new Mid0012(); break;
                case 13: template = new Mid0013(); break;
                case 14: template = new Mid0014(); break;
                case 15: template = new Mid0015(); break;
                case 16: template = new Mid0016(); break;
            }

            return template;
        }
    }

}
