using System;
using System.Drawing;
using System.Windows.Forms;
using Drv.Util;

namespace Drv.Control
{
    public partial class cCtrInputNumber : Drv.Control.cThemedUserControl
    {
        public event EventHandler<double> ChangedValue = null;

        private double mMin = 1;
        private double mMax = 255;
        private double mIncrement = 1;
        private double mValue = 0;
        private int mDecimalPlaces = 0;

        public string Title
        {
            get
            {
                if (lbText != null)
                    return lbText.Text;
                else
                    return "";

            }
            set
            {
                if (lbText != null)
                    lbText.Text = value;
            }
        }

        public double Increment { get { return mIncrement; } set { mIncrement = value; } }
        public double Min { get { return mMin; } set { mMin = value; UpdateValue(mValue); } }
        public double Max { get { return mMax; } set { mMax = value; UpdateValue(mValue); } }
        public double Value { get { return mValue; } set { UpdateValue(value); } }
        public int DecimalPlaces { get { return mDecimalPlaces; } set { mDecimalPlaces = value; UpdateValue(mValue); } }



        public cCtrInputNumber()
        {
            InitializeComponent();

            cControlTheme.SetRole(lbUp, eControlThemeRole.Button);
            cControlTheme.SetRole(lbDn, eControlThemeRole.Button);

            cCtr.SetBorderStyleClickEvent(lbUp, BorderStyle.FixedSingle, BorderStyle.Fixed3D);
            cCtr.SetBorderStyleClickEvent(lbDn, BorderStyle.FixedSingle, BorderStyle.Fixed3D);

            // Enter로 커밋 지원
            if (txtValue != null)
                txtValue.KeyDown += txtValue_KeyDown;
        }
        public void Commit()
        {
            double v;
            if (txtValue != null && double.TryParse(txtValue.Text, out v))
            {
                Value = v; // UpdateValue -> ChangedValue 발생
            }
        }

        private void txtValue_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Commit();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        protected override void OnResize(EventArgs e)
        {
            UpdateSize();
            base.OnResize(e);
        }

        private void UpdateSize()
        {
            txtValue.Size = new Size(lbUp.Left - (lbText.Right + 4), lbText.Height);
            txtValue.Location = new Point(lbText.Right + 2, Height / 2 - txtValue.Height / 2);

            lbUp.Size = new Size(lbUp.Width, Height / 2 - 1);
            lbDn.Size = new Size(lbDn.Width, Height / 2 - 1);
            lbDn.Location = new Point(lbDn.Left, lbUp.Bottom + 2);
        }

        private void cCtrInputNumber_Load(object sender, EventArgs e)
        {
            UpdateSize();
            UpdateValue(mValue);
        }

        private void cCtrInputNumber_Click(object sender, EventArgs e)
        {
            txtValue.Focus();
            txtValue.SelectAll();
        }

        private void UpdateValue(double pValue)
        {
            if (pValue > Max) pValue = Max;
            if (pValue < Min) pValue = Min;

            string format = string.Format("{{0:N{0}}}", DecimalPlaces);

            //  if (pValue != mValue)
            {
                mValue = pValue;

                txtValue.Text = string.Format(format, mValue);
                if (ChangedValue != null) ChangedValue(this, mValue);
            }
        }

        public void UpdateValueNoChangeEvent(double pValue)
        {
            if (Value > Max) pValue = Max;
            if (Value < Min) pValue = Min;

            if (pValue != mValue) mValue = pValue;
        }

        private void txtValue_TextChanged(object sender, EventArgs e)
        {

        }

        private void UpAndDown(object sender, EventArgs e)
        {
            if (sender.Equals(lbUp))
            {
                Value = Value + Increment;
            }
            else
            {
                Value = Value - Increment;
            }
        }

        private void lbText_Click(object sender, EventArgs e)
        {

            txtValue.SelectionStart = txtValue.TextLength - 1;
            txtValue.SelectAll();
            txtValue.Focus();
        }

        private void txtValue_Leave(object sender, EventArgs e)
        {
            double v = 0;
            TextBox txt = sender as TextBox;
            if (double.TryParse(txt.Text, out v))
            {


                Value = v;
            }
        }
    }
}
