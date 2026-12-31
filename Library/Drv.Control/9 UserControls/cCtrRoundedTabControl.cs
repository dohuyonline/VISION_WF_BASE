using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Drv.Control
{
    /// <summary>A content page owned by cCtrRoundedTabControl.</summary>
    public class cCtrRoundedTabPage : Panel
    {
        public cCtrRoundedTabPage() { }
        public cCtrRoundedTabPage(string text) { Text = text; }
        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override string Text { get { return base.Text; } set { base.Text = value; } }
    }

    /// <summary>Rounded tab buttons and content host. Pages are reused on selection.</summary>
    [ToolboxItem(true), DefaultProperty("TabPages"), DefaultEvent("SelectedIndexChanged")]
    public class cCtrRoundedTabControl : Drv.Control.cThemedUserControl
    {
        private readonly FlowLayoutPanel mHeader;
        private readonly cCtrRoundedPanel mContent;
        private readonly PageCollection mPages;
        private int mSelectedIndex = -1;
        private int? mPendingSelectedIndex;
        private int mCornerRadius = 12;
        private int mTabWidth = 130;
        private int mTabBorderWidth = 1;
        private Color mTabBorderColor = Color.SteelBlue;

        [Category("Appearance"), DefaultValue(1)]
        public int TabBorderWidth
        {
            get { return mTabBorderWidth; }
            set { if (value < 0) throw new ArgumentOutOfRangeException(nameof(value)); mTabBorderWidth = value; UpdateButtons(); }
        }

        [Category("Appearance"), DefaultValue(typeof(Color), "SteelBlue")]
        public Color TabBorderColor
        {
            get { return mTabBorderColor; }
            set { mTabBorderColor = value; UpdateButtons(); }
        }
        private TabAlignment mAlignment = TabAlignment.Top;
        private Color mAccentColor = Color.RoyalBlue;
        private Color mSelectedTextColor = Color.White;
        private Color mTabColor = Color.FromArgb(32, 44, 60);

        public cCtrRoundedTabControl()
        {
            DoubleBuffered = true;
            BackColor = Color.FromArgb(14, 22, 34);
            ForeColor = Color.Gainsboro;
            mHeader = new FlowLayoutPanel {
                Dock = DockStyle.Top, Height = 38, WrapContents = false,
                AutoScroll = true, Padding = new Padding(0, 0, 0, 2)
            };
            mContent = new cCtrRoundedPanel {
                Dock = DockStyle.Fill, Padding = new Padding(8), CornerRadius = mCornerRadius
            };
            Controls.Add(mContent);
            Controls.Add(mHeader);
            mPages = new PageCollection(this);
            Size = new Size(500, 300);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Category("Behavior")]
        public PageCollection TabPages { get { return mPages; } }

        [Category("Layout"), DefaultValue(TabAlignment.Top)]
        public TabAlignment Alignment
        {
            get { return mAlignment; }
            set
            {
                if (value != TabAlignment.Top && value != TabAlignment.Bottom)
                    throw new ArgumentOutOfRangeException(nameof(value), "Only Top and Bottom are supported.");
                mAlignment = value;
                mHeader.Dock = value == TabAlignment.Top ? DockStyle.Top : DockStyle.Bottom;
                mHeader.Padding = value == TabAlignment.Top ? new Padding(0, 0, 0, 2) : new Padding(0, 2, 0, 0);
                PerformLayout();
            }
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            UpdateHeaderHeight();
        }

        private void UpdateHeaderHeight()
        {
            if (mHeader == null) return;
            // Reserve scrollbar space only when tabs overflow; otherwise the gap is 2px.
            int needed = mHeader.Controls.Count * (mTabWidth + 6);
            mHeader.Height = 38 + (needed > mHeader.ClientSize.Width ? SystemInformation.HorizontalScrollBarHeight : 0);
        }

        [DefaultValue(-1), Category("Behavior")]
        public int SelectedIndex
        {
            get { return mPendingSelectedIndex ?? mSelectedIndex; }
            set
            {
                if (value < -1) throw new ArgumentOutOfRangeException(nameof(value));
                // WinForms serializes SelectedIndex before TabPages.Add calls.
                // Keep the requested selection until that page exists.
                if (value >= mPages.Count)
                {
                    mPendingSelectedIndex = value;
                    return;
                }
                mPendingSelectedIndex = null;
                if (mSelectedIndex == value) return;
                mSelectedIndex = value;
                ApplySelection();
                SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public cCtrRoundedTabPage SelectedTab
        {
            get { return mSelectedIndex < 0 ? null : mPages[mSelectedIndex]; }
            set
            {
                int index = value == null ? -1 : mPages.IndexOf(value);
                if (value != null && index < 0) throw new ArgumentException("Page does not belong to this control.", nameof(value));
                SelectedIndex = index;
            }
        }

        [Category("Appearance"), DefaultValue(12)]
        public int CornerRadius
        {
            get { return mCornerRadius; }
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(value));
                mCornerRadius = value;
                mContent.CornerRadius = value;
                UpdateButtons();
            }
        }
        [Category("Layout"), DefaultValue(130)]
        public int TabWidth
        {
            get { return mTabWidth; }
            set { if (value < 40) throw new ArgumentOutOfRangeException(nameof(value)); mTabWidth = value; UpdateButtons(); }
        }
        [Category("Appearance"), DefaultValue(typeof(Color), "RoyalBlue")]
        public Color AccentColor { get { return mAccentColor; } set { mAccentColor = value; UpdateButtons(); } }
        [Category("Appearance"), DefaultValue(typeof(Color), "White")]
        public Color SelectedTextColor { get { return mSelectedTextColor; } set { mSelectedTextColor = value; UpdateButtons(); } }
        [Category("Appearance"), DefaultValue(typeof(Color), "32, 44, 60")]
        public Color TabColor { get { return mTabColor; } set { mTabColor = value; UpdateButtons(); } }
        [Category("Appearance")]
        public Color ContentColor { get { return mContent.BackColor; } set { mContent.BackColor = value; } }
        [Category("Appearance")]
        public Color BorderColor { get { return mContent.BorderColor; } set { mContent.BorderColor = value; } }
        public event EventHandler SelectedIndexChanged;

        protected override void OnForeColorChanged(EventArgs e)
        {
            base.OnForeColorChanged(e);
            UpdateButtons();
        }

        private void ApplySelection()
        {
            mContent.SuspendLayout();
            try
            {
                var next = SelectedTab;
                if (next != null) { next.Visible = true; next.BringToFront(); }
                foreach (var page in mPages)
                    if (page != next) page.Visible = false;
            }
            finally { mContent.ResumeLayout(true); }
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            if (mHeader == null) return;
            UpdateHeaderHeight();
            for (int i = 0; i < mHeader.Controls.Count; i++)
            {
                var button = (RoundedTabButton)mHeader.Controls[i];
                button.Radius = mCornerRadius;
                button.StrokeWidth = mTabBorderWidth;
                button.StrokeColor = mTabBorderColor;
                button.Invalidate();
                button.Width = mTabWidth;
                button.BackColor = i == mSelectedIndex ? mAccentColor : mTabColor;
                button.ForeColor = i == mSelectedIndex ? mSelectedTextColor : ForeColor;
                Region old = button.Region;
                using (var path = cCtrShadowLabel.CreateRoundedRectanglePath(button.ClientRectangle, mCornerRadius))
                    button.Region = new Region(path);
                if (old != null) old.Dispose();
            }
        }

        private void RebuildButtons()
        {
            mHeader.SuspendLayout();
            try
            {
                while (mHeader.Controls.Count > 0)
                {
                    var old = mHeader.Controls[0];
                    Region region = old.Region;
                    old.Region = null;
                    if (region != null) region.Dispose();
                    old.Dispose();
                }
                foreach (var page in mPages)
                {
                    var button = new RoundedTabButton {
                        Text = page.Text, Width = mTabWidth, Height = 36,
                        Margin = new Padding(0, 0, 6, 0), FlatStyle = FlatStyle.Flat,
                        UseVisualStyleBackColor = false, Cursor = Cursors.Hand
                    };
                    button.FlatAppearance.BorderSize = 0;
                    button.Click += (s, e) => SelectedTab = page;
                    mHeader.Controls.Add(button);
                }
                UpdateButtons();
            }
            finally { mHeader.ResumeLayout(true); }
            if (cControlTheme.IsManaged(this)) cControlTheme.Apply(this);
        }

        // A clipped native rectangular border cannot follow rounded corners.
        private sealed class RoundedTabButton : Button
        {
            internal int Radius;
            internal int StrokeWidth;
            internal Color StrokeColor;

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                if (StrokeWidth <= 0 || Width < 2 || Height < 2) return;
                float stroke = Math.Min(StrokeWidth, Math.Min(ClientSize.Width, ClientSize.Height) / 2f);
                float inset = stroke / 2f;
                var rect = new RectangleF(inset, inset, ClientSize.Width - stroke, ClientSize.Height - stroke);
                float radius = Math.Max(0, Math.Min(Radius, Math.Min(ClientSize.Width, ClientSize.Height) / 2f) - inset);
                GraphicsState saved = e.Graphics.Save();
                try
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    using (var path = new GraphicsPath())
                    using (var pen = new Pen(StrokeColor, stroke))
                    {
                        if (radius == 0) path.AddRectangle(rect);
                        else
                        {
                            float d = radius * 2;
                            path.AddArc(rect.Left, rect.Top, d, d, 180, 90);
                            path.AddArc(rect.Right - d, rect.Top, d, d, 270, 90);
                            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                            path.AddArc(rect.Left, rect.Bottom - d, d, d, 90, 90);
                            path.CloseFigure();
                        }
                        e.Graphics.DrawPath(pen, path);
                    }
                }
                finally { e.Graphics.Restore(saved); }
            }
        }

        private void PageTextChanged(object sender, EventArgs e) { RebuildButtons(); }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if ((keyData == (Keys.Control | Keys.Tab) || keyData == (Keys.Control | Keys.Shift | Keys.Tab)) && mPages.Count > 0)
            {
                int delta = (keyData & Keys.Shift) != 0 ? -1 : 1;
                SelectedIndex = (mSelectedIndex + delta + mPages.Count) % mPages.Count;
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && mPages != null)
            {
                foreach (var page in mPages) page.TextChanged -= PageTextChanged;
                foreach (System.Windows.Forms.Control button in mHeader.Controls)
                {
                    Region region = button.Region;
                    button.Region = null;
                    if (region != null) region.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        public sealed class PageCollection : Collection<cCtrRoundedTabPage>
        {
            private readonly cCtrRoundedTabControl mOwner;
            internal PageCollection(cCtrRoundedTabControl owner) { mOwner = owner; }
            protected override void InsertItem(int index, cCtrRoundedTabPage item)
            {
                if (item == null) throw new ArgumentNullException(nameof(item));
                if (item.IsDisposed || item.Parent != null || Contains(item))
                    throw new ArgumentException("Use a live, unparented page.", nameof(item));
                var selected = mOwner.SelectedTab;
                base.InsertItem(index, item);
                item.Visible = false;
                item.Dock = DockStyle.Fill;
                item.BackColor = Color.Transparent;
                mOwner.mContent.Controls.Add(item);
                item.TextChanged += mOwner.PageTextChanged;
                mOwner.mSelectedIndex = selected == null ? 0 : IndexOf(selected);
                int? pendingIndex = mOwner.mPendingSelectedIndex;
                if (pendingIndex.HasValue && pendingIndex.Value < Count)
                {
                    mOwner.mSelectedIndex = pendingIndex.Value;
                    mOwner.mPendingSelectedIndex = null;
                }
                mOwner.RebuildButtons();
                mOwner.ApplySelection();
                mOwner.SelectedIndexChanged?.Invoke(mOwner, EventArgs.Empty);
            }
            protected override void RemoveItem(int index)
            {
                var selected = mOwner.SelectedTab;
                var item = this[index];
                item.TextChanged -= mOwner.PageTextChanged;
                mOwner.mContent.Controls.Remove(item);
                base.RemoveItem(index);
                mOwner.mSelectedIndex = Count == 0 ? -1 : selected == item ? Math.Min(index, Count - 1) : IndexOf(selected);
                mOwner.RebuildButtons();
                mOwner.ApplySelection();
                mOwner.SelectedIndexChanged?.Invoke(mOwner, EventArgs.Empty);
                // Removed pages are returned to the caller; they are not disposed.
            }
            protected override void ClearItems()
            {
                mOwner.mPendingSelectedIndex = null;
                while (Count > 0) RemoveAt(Count - 1);
            }
            protected override void SetItem(int index, cCtrRoundedTabPage item)
            { throw new NotSupportedException("Remove and insert pages instead."); }
        }
    }
}
