using System;


namespace Drv.Control
{
    /// <summary>
    ///     Changed Event Args
    /// </summary>
    public class cChangedEventArgs : EventArgs
    {
        public eChangeType ChangeType;

        public int Index;

        public cChangedEventArgs(eChangeType pType, int pIndex)
        {
            ChangeType = pType;
            Index = pIndex;
        }
    }
}