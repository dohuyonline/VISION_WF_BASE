using System;

namespace VisionBase
{
    public struct sStepHistory
    {
        public readonly DateTime ChangedTime;
        public readonly string SequenceName;
        public readonly string LogText;

        public sStepHistory(string pSequenceName, string pLogText)
        {
            ChangedTime = DateTime.Now;
            SequenceName = pSequenceName;
            LogText = pLogText;
        }
    }
}
