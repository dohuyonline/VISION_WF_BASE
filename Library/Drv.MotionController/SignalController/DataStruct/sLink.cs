namespace SignalController
{
    public struct sLink
    {
        public string BoardKey;
        public string Key;

        public int Option;

        public sLink(string pBoardKey, string pKey, int pOption)
        {
            BoardKey = pBoardKey;
            Key = pKey;
            Option = pOption;
        }
    }
}