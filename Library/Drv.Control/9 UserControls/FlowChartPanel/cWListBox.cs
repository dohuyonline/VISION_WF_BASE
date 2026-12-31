using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;


namespace FlowChartPanel
{
    public class cWListBox : ListBox
    {
        private Color mSelectColor = Color.Green;

        private readonly TextBox mNameChange = new TextBox();

        public string SelectedItemText
        {
            get
            {
                if (SelectedItem is cFunction fun)
                    return fun.Name;
                else
                return null;
            }
        }

        //선택 상태 색정의
        public Color SelectColor
        {
            get { return mSelectColor; }

            set { mSelectColor = value; }
        }


        public cWListBox()
        {
            mNameChange.Visible = false;
            mNameChange.Width = Width;

            Controls.Add(mNameChange);

            mNameChange.KeyDown += NameChange_KeyDown;

            mNameChange.LostFocus += NameChange_LostFocus;

        }

        private void NameChange_LostFocus(object pSender, EventArgs p)
        {
            if (mNameChange.Tag == null) return;

            if (mNameChange.Tag is cFunction f)
                f.Name = mNameChange.Text;

            mNameChange.Tag = null;
            mNameChange.Hide();
            Refresh();
        }

        private void NameChange_KeyDown(object pSender, KeyEventArgs p)
        {
            if (p.KeyData == Keys.Enter) NameChange_LostFocus(mNameChange, new EventArgs());
        }

        protected override void OnDoubleClick(EventArgs p)
        {
            if (SelectedIndex >= 0)
            {
                mNameChange.Location = new Point(0, SelectedIndex * ItemHeight);
                mNameChange.Tag = SelectedItem;

                mNameChange.Width = Width;


                if (SelectedItem is cFunction item)
                    mNameChange.Text = item.Name;


                mNameChange.Visible = true;
                mNameChange.Focus();
                mNameChange.SelectAll();
            }
            base.OnDoubleClick(p);
        }

        protected override void OnDrawItem(DrawItemEventArgs p)
        {
            if (p.Bounds.Width == 0 || p.Bounds.Height == 0) return;
            if (Items.Count > 0)
            {
                try
                {
                    if (Convert.ToBoolean(p.State & DrawItemState.Selected))
                    {
                        using (LinearGradientBrush back = new LinearGradientBrush(p.Bounds, mSelectColor, Color.WhiteSmoke, LinearGradientMode.ForwardDiagonal))
                        {
                            p.Graphics.FillRectangle(back, p.Bounds.X, p.Bounds.Y, p.Bounds.Width, p.Bounds.Height - 3);
                        }
                    }
                    else
                    {
                        using (Brush br = new SolidBrush(BackColor))
                        {
                            p.Graphics.FillRectangle(br, p.Bounds.X, p.Bounds.Y, p.Bounds.Width, p.Bounds.Height - 3);

                        }
                    }


                    if (Items[p.Index] is cFunction fun)
                    {
                        p.Graphics.DrawString(fun.Name, p.Font, Brushes.White, new Point(p.Bounds.X, p.Bounds.Y));
                    }

                }
                catch (Exception) {
                    // ignored
                }
            }
            base.OnDrawItem(p);
        }
    }
}