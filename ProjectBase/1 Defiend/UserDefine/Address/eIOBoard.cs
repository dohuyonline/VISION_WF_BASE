
using IO.UserDefine.Address;
using ProjectCommon.IO.Attributes;
using SignalController;

namespace IO
{

    public enum eIOBoard
    {

        [cSignalBoard(eBoardType.CC_LINK, typeof(eX), typeof(eY))] CCLINK,


    }

}
