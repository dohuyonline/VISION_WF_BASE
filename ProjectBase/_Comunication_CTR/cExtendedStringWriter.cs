using System.IO;
using System.Text;


namespace VisionBase._Comunication_CTR
{
    public sealed class cExtendedStringWriter : StringWriter
    {
        public override Encoding Encoding
        {
            get { return new UTF8Encoding(false); }
        }
    }
}
