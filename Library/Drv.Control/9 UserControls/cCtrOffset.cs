using System;
using System.Drawing;
using System.Windows.Forms;
using Drv.Control.Input;

namespace Drv.Control
{
    public partial class cCtrOffset : Drv.Control.cThemedUserControl
    {
        private double mAddValue;

        private double mDefaultValue = 0;
        private double mValue = 0;

        private double mIncrementBig = 1;

        private double mIncrementSmall = 0.1;

        private double mMax = 999999;

        private double mMin = -999999;

        public override Font Font { get { return lb_Title.Font; } set { lb_Title.Font = value; } }

        public string Title { get { return lb_Title.Text; } set { lb_Title.Text = value; } }

        public double Min { get { return mMin; } set { mMin = value; } }

        public double Max { get { return mMax; } set { mMax = value; } }

        public double IncrementBig { get { return mIncrementBig; } set { mIncrementBig = value; } }

        public double IncrementSmall { get { return mIncrementSmall; } set { mIncrementSmall = value; } }

        public string Description { get; set; }

        public Image DescriptionImage { get; set; }

        public double DefaultValue
        {
            get
            {
                return mDefaultValue;
            }
            set
            {
                mDefaultValue = value;
            }
        }
        public double Value
        {
            get { return mValue; }
            set
            {
                var setValue = value;

                if (setValue > Max) setValue = Max;
                if (setValue < Min) setValue = Min;

                try
                {
                    if (Value != setValue)
                        ValueChanged?.Invoke(this, new EventArgs());
                }
                catch
                {
                    // ignored
                }
                mValue = Math.Round(setValue, 4);
                SetLable();
            }
        }

        public bool UpDownButtonEnable
        {
            get
            {
                return (button4.Enabled && button3.Enabled && button1.Enabled && button2.Enabled);
            }
            set
            {
                button4.Enabled = button3.Enabled = button1.Enabled = button2.Enabled = value;
            }

        }

        public cCtrOffset()
        {
            InitializeComponent();
            //cLanguage.LoadFormText(this, string.Concat(cEtc.ASSEMBLY_LOCATION, "\\Datas\\Language\\Forms\\SetOffset.xml"));
             
        }

        public event EventHandler ValueChanged;


        private void SetLable()
        {
            lb_value.Text = Value < 0? string.Format("({0})",Value) : Value.ToString();

            lbDefault.Text =  DefaultValue.ToString();

            lbPosition.Text = (DefaultValue + Value).ToString();
            

            lbPosition.Location = new Point(pn_6.Width       - lbPosition.Width, lbPosition.Top);
            lbE       .Location = new Point(lbPosition.Left - lbE.Width       , lbE.Top);
            lb_value  .Location = new Point(lbE.Left        - lb_value.Width  , lb_value.Top);
            lbP       .Location = new Point(lb_value.Left   - lbP.Width       , lbP.Top);
            lbDefault .Location = new Point(lbP.Left        - lbDefault.Width , lbDefault.Top);
        }
        public void SetMinMax(double pMin, double pMax)
        {
            Min = pMin;
            Max = pMax;
        }


        private void button1_MouseDown(object pSender, MouseEventArgs p)
        {
            if (pSender.Equals(button4)) mAddValue = IncrementSmall;
            else if (pSender.Equals(button3)) mAddValue = -IncrementSmall;

            else if (pSender.Equals(button1)) mAddValue = mIncrementBig;
            else if (pSender.Equals(button2)) mAddValue = -mIncrementBig;

            Value += mAddValue;

            timer1.Interval = 200;


            timer1.Start();
        }

        private void button1_MouseUp(object pSender, MouseEventArgs p) { timer1.Stop(); }

        private void timer1_Tick(object pSender, EventArgs p)
        {
            var interval = timer1.Interval - 2;

            if (interval < 50) interval = timer1.Interval * 2;

            if (interval < 1) interval = 1;

            timer1.Interval = interval;

            Value += mAddValue;
        }

        private void lb_value_Click(object pSender, EventArgs p)
        {
             using (cFrmSetNumber num = new cFrmSetNumber(Value,Description))
            {
                num.SetMinMax(Min, Max, "mm");
                num.ShowDialog();
                Value = (double)num.Value.Number;
            }

        }
    }
}