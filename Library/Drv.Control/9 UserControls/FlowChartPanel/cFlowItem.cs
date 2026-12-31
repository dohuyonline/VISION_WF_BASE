using System.Drawing;
using System.Drawing.Drawing2D;


namespace FlowChartPanel
{
    public class cFlowItem
    {
        public enum eLamp { Red, Green, Gray, Completed }

        #region # Members #
        private GraphicsPath mDrawPath; 
        #endregion

        private int mProcessingPercentage;
        #region # Properties #
        public eItemType ItemType { get; set; }
        public eLamp Lamp { get; set; }
        public int ProcessingPercentage
        {
            get { return mProcessingPercentage; }
            set
            {
                int v = value;
                if (v < 000) v = 0;
                if (v > 100) v = 100;
                mProcessingPercentage = v;
            }
        }

        public bool IsSelected { get; set; }

        public string Text
        {
            get
            {
                if (this is cOutSignalDataItem Out) return string.Format("   [O] [{0}][{1}]={2}", SubString(Out.Group, 5), SubString(Out.Name,24), Out.Value ? "ON" : "OFF");
                if (this is cInSignalDataItem In  ) return string.Format("   [I] [{0}][{1}]={2}", SubString(In.Group , 5), SubString(In.Name ,24), In.CheckValue ? "ON" : "OFF");
                if (this is cWait delay           ) return string.Format("   [D] [{0}]",SubString($"{delay.Time} ms" , 8) );
                if (this is cFunction fun         ) return fun.Name;
                return "";
            }
        }

        public string TypeText
        {
            get
            {
                if (this is cOutSignalDataItem Out) return "[OUT  ]";
                if (this is cInSignalDataItem In  ) return "[CHECK]";
                if (this is cWait delay           ) return "[DELAY]";
                if (this is cFunction fun         ) return fun.Name;
                return "";
            }
        }

        public RectangleF Bounds
        {
            get
            {
                if (mDrawPath != null) return mDrawPath.GetBounds();
                return Rectangle.Empty;
            }
        } 
        #endregion

        public cFlowItem()
        {
            Lamp = eLamp.Gray;
            ProcessingPercentage = 100;
        }

        #region # Methods #
        public void SetPath(GraphicsPath p)
        {
            mDrawPath = p;
        }

        public GraphicsPath GetPath()
        {
            return mDrawPath;
        } 

        public void SetLamp(eLamp pLamp)
        {
            Lamp = pLamp;

        }

        public string SubString(string pStr, int pCount)
        {
            if(pStr.Length > pCount)
            {
                return $"{pStr.Substring(0, pCount - 2)}..";
            }
            else
            {
                return $"{pStr.PadRight(pCount,' ')}";
            }
        }
        #endregion

    }

}
