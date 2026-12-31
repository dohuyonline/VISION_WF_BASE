namespace FlowChartPanel
{
    public class cWait : cFlowItem
    {
        
        private int mTime;

        public int Time
        {
            get { return mTime <= 0 ? 1 : mTime; }
            set { mTime = value; }
        }

        public cWait(int p) { ItemType = eItemType.Wait;mTime = p; }

    }
}