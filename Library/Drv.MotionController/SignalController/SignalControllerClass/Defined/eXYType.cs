namespace SignalController
{

    public enum eXYType
    {
        X     = 0x10,
        Y     = 0x20,

        BIT   = 0x01,
        WORD  = 0x02,

        XBIT  = X | BIT,
        XWORD = X | WORD,
        XWORD_BIT = X | WORD | 0x04,

        YBIT  = Y | BIT,
        YWORD = Y | WORD,
        YWORD_BIT = Y | WORD | 0x08,
    }

}
