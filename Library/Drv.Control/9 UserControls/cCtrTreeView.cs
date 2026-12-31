using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Windows.Forms;


namespace Drv.Control
{
    public class cCtrTreeView : TreeView
    {
        [DllImport("User32.dll", EntryPoint = "SendMessage", CharSet = CharSet.Auto)]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        private readonly TextBox mEditTextBox = new TextBox();

        public enum eTreeViewMsgs
        {
            TV_FIRST               = 0x1100,
            TVM_INSERTITEMA        = TV_FIRST,
            TVM_INSERTITEMW        = (TV_FIRST + 50),
            TVM_DELETEITEM         = (TV_FIRST + 1),
            TVM_EXPAND             = (TV_FIRST + 2),
            TVM_GETITEMRECT        = (TV_FIRST + 4),
            TVM_GETCOUNT           = (TV_FIRST + 5),
            TVM_GETINDENT          = (TV_FIRST + 6),
            TVM_SETINDENT          = (TV_FIRST + 7),
            TVM_GETIMAGELIST       = (TV_FIRST + 8),
            TVM_SETIMAGELIST       = (TV_FIRST + 9),
            TVM_GETNEXTITEM        = (TV_FIRST + 10),
            TVM_SELECTITEM         = (TV_FIRST + 11),
            TVM_GETITEMA           = (TV_FIRST + 12),
            TVM_GETITEMW           = (TV_FIRST + 62),
            TVM_SETITEMA           = (TV_FIRST + 13),
            TVM_SETITEMW           = (TV_FIRST + 63),
            TVM_EDITLABELA         = (TV_FIRST + 14),
            TVM_EDITLABELW         = (TV_FIRST + 65),
            TVM_GETEDITCONTROL     = (TV_FIRST + 15),
            TVM_GETVISIBLECOUNT    = (TV_FIRST + 16),
            TVM_HITTEST            = (TV_FIRST + 17),
            TVM_CREATEDRAGIMAGE    = (TV_FIRST + 18),
            TVM_SORTCHILDREN       = (TV_FIRST + 19),
            TVM_ENSUREVISIBLE      = (TV_FIRST + 20),
            TVM_SORTCHILDRENCB     = (TV_FIRST + 21),
            TVM_ENDEDITLABELNOW    = (TV_FIRST + 22),
            TVM_GETISEARCHSTRINGA  = (TV_FIRST + 23),
            TVM_GETISEARCHSTRINGW  = (TV_FIRST + 64),

            TVM_GETTOOLTIPS        = (TV_FIRST + 25),
            TVM_SETTOOLTIPS        = (TV_FIRST + 24),

            TVM_GETBKCOLOR         = (TV_FIRST + 31),
            TVM_GETINSERTMARKCOLOR = (TV_FIRST + 38),
            TVM_GETITEMHEIGHT      = (TV_FIRST + 28),
            TVM_GETSCROLLTIME      = (TV_FIRST + 34),
            TVM_GETTEXTCOLOR       = (TV_FIRST + 32),
            TVM_SETBKCOLOR         = (TV_FIRST + 29),
            TVM_SETINSERTMARK      = (TV_FIRST + 26),
            TVM_SETINSERTMARKCOLOR = (TV_FIRST + 37),
            TVM_SETITEMHEIGHT      = (TV_FIRST + 27),
            TVM_SETSCROLLTIME      = (TV_FIRST + 33),
            TVM_SETTEXTCOLOR       = (TV_FIRST + 30),
            TVM_GETITEMSTATE       = (TV_FIRST + 39),
            TVM_SETLINECOLOR       = (TV_FIRST + 40),
            TVM_GETLINECOLOR       = (TV_FIRST + 41)
        }

        public event PaintEventHandler OnPaintEvnet;

        private TreeNode mFocusedArrowNode = null;

        private Color mSelectColor = Color.Green;

        private Color mEndselectColor = Color.DimGray;

        private Color mDefaultColor = Color.DimGray;

        private int mMargin = 5;
        public bool mShowPlusMinus = false;

        public event NodeLabelEditEventHandler NodeLabelEditEvent;

        public Color SelectColor 
        { 
            get { return mSelectColor; } 
            set { mSelectColor = value; Refresh(); } }

        public Color EndSelectColor
        {
            get { return mEndselectColor; }
            set { mEndselectColor = value; Refresh(); }
        }

        public Color DefaultColor
        {
            get { return mDefaultColor; }
            set { mDefaultColor = value; Refresh(); }
        }

        public int XMargin
        {
            get { return mMargin; }
            set { mMargin = value; Refresh(); }
        }


        /// <summary>
        ///     true: 더블클릭시(자동으로) 펴고 접음 false: 안함.
        /// </summary>
        public bool AutoExpandOrCollase { get; set; }

        private float ArrowSize { get { return ItemHeight * 0.4f; } }

        public new bool ShowPlusMinus
        {
            get
            {
                if (base.ShowPlusMinus == true)
                {
                    mShowPlusMinus = true;
                    base.ShowPlusMinus = false;

                }

                return mShowPlusMinus;
            }
            set
            {
                mShowPlusMinus = value;
                base.ShowPlusMinus = false;
            }
        }
        public cCtrTreeView()
        {
            BeforeCollapse += IBTreeView_BeforeCollapse;

            SetStyle(ControlStyles.DoubleBuffer | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);

            AutoExpandOrCollase = false;

            Controls.Add(mEditTextBox);
            mEditTextBox.Visible = false;
            mEditTextBox.KeyDown += EditTextBox_KeyDown;
            mEditTextBox.Leave += EditTextBox_Leave;
        }

        private void EditTextBox_Leave(object sender, EventArgs e)
        {
            mEditTextBox.Hide();
        }

        private void EditTextBox_KeyDown(object sender, KeyEventArgs e)
        {
             if (e.KeyData == Keys.Enter)                                                                                //엔터키를 누를 경우 구조체 이름 변경
            {
                if (mEditTextBox.Tag != null)
                {
                    TreeNode node = mEditTextBox.Tag as TreeNode;
                    TreeNode nextNode = node.NextNode;

                    string oldText = node.Text;
                    node.Text = mEditTextBox.Text;

                    
                    if (NodeLabelEditEvent != null && node.Text != oldText)
                    {
                        NodeLabelEditEventArgs arg = new NodeLabelEditEventArgs(node);

                        NodeLabelEditEvent(this, arg);

                        if (arg.CancelEdit)
                        {
                            node.Text = oldText;
                        }
                    }


                    if(nextNode != null)
                    {
                        ShowEditBox(nextNode);
                    }
                    else
                    {
                        mEditTextBox.Hide();

                    }

                    
                }
                else
                {
                    mEditTextBox.Hide();
                }
            }
            else if (e.KeyData == Keys.Escape)
            {
                mEditTextBox.Hide();
            }
        }


        protected override void WndProc(ref Message pM)
        {
            //스크롤을 움직일경우 다시 그리기
            if (pM.Msg == 0x0115) Invalidate(); // Refresh();

            base.WndProc(ref pM);
        }

        protected override void OnNodeMouseClick(TreeNodeMouseClickEventArgs p)
        {
            if (p.Button.Equals(MouseButtons.Right)) SelectedNode = p.Node;

            OnMouseClick(p);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            try
            {
            TreeNode n = GetNodeAt(e.Location);

            if (n != null)
            {
                if (n.Nodes.Count > 0 && CheckArrowPoint(n, e.Location))
                {
                    if (n.IsExpanded) n.Collapse(false);
                    else
                    {
                        n.ExpandAll();
                    }

                }
                else
                {
                    if (CheckTextPoint(n, e.Location)) SelectedNode = n;
                }

                if(e.Clicks > 1)
                {
                    if(n is cTreeEditNode && (n as cTreeEditNode).CanEdit)
                    {
                        string oldText = n.Text;

                        ShowEditBox(n);


                    }
                }

            }
            else
            {
                SelectedNode = null;
            }
            Invalidate();
            base.OnMouseDown(e);
            }
            catch{}
        }


        protected override void OnMouseMove(MouseEventArgs e)
        {
            TreeNode n = GetNodeAt(e.Location);

            if (n != null)
            {
                if (n.Nodes.Count > 0 && CheckArrowPoint(n, e.Location))
                {
                    mFocusedArrowNode = n;
                    Invalidate();
                }
                else
                {
                    if (mFocusedArrowNode != null)
                    {
                        mFocusedArrowNode = null;
                        Invalidate();
                    }
                }
            }
            base.OnMouseMove(e);
        }

        private bool CheckArrowPoint(TreeNode n, Point pt)
        {
            if (ShowPlusMinus == false) return false;

            if (new Region(new Rectangle(0, n.Bounds.Y, Width, n.Bounds.Height)).IsVisible(pt))
            {
                //if (new Region(new RectangleF(ItemHeight - ArrowSize * 2, n.Bounds.Y, ArrowSize * 2, ArrowSize * 2)).IsVisible(pt))
                //{
                //    return true;
                //}
                int Gap = ShowPlusMinus ? ItemHeight : 0;
                int x = (n.Level * XMargin) + Gap;

                if (new Region(new RectangleF(x - ArrowSize * 2, n.Bounds.Y, ArrowSize * 2, ArrowSize * 2)).IsVisible(pt))
                {
                    return true;
                }
            }
            return false;
        }
        private bool CheckTextPoint(TreeNode n, Point pt)
        {
            using (Graphics g = CreateGraphics())
            {
                int Gap = ShowPlusMinus ? ItemHeight : 0;
                RectangleF stringBound = new RectangleF((n.Level * Font.Size) + Gap, n.Bounds.Y + 1, (int)g.MeasureString(n.Text, n.NodeFont).Width, n.Bounds.Height);

                if (FullRowSelect) stringBound = new RectangleF(0, n.Bounds.Y + 1, Width, n.Bounds.Height);
                if (new Region(stringBound).IsVisible(pt))
                {
                    return true;
                }
                return false;
            }
        }

        private TVITEM GetItemState(TreeNode n)
        {
            try
            {
                TVITEM rct = new TVITEM
                {
                    mask = n.Handle
                };
                IntPtr pRct = Marshal.AllocHGlobal(Marshal.SizeOf(rct));
                int r = (int)SendMessage(Handle, (int)eTreeViewMsgs.TVM_GETITEMSTATE, (IntPtr)0, pRct);
                return rct;
            }
            catch { throw; }
        }

        private void ShowEditBox(TreeNode pNode)
        {
            Rectangle rect = pNode.Bounds;                                                           
            mEditTextBox.Location = new Point(0, rect.Y);
            mEditTextBox.Width = Width;

            mEditTextBox.Text = pNode.Text;
            mEditTextBox.Visible = true;
            mEditTextBox.Focus();
            mEditTextBox.SelectAll();

            mEditTextBox.Tag = pNode;
            SelectedNode = pNode;
        }

        private new void DrawNode(Graphics g, TreeNode n)
        {
            try
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                if (n.IsVisible == false) return;
                if (n.Bounds.Width == 0 || n.Bounds.Height == 0) return;

                if (n.NodeFont == null) n.NodeFont = Font;


                int Gap = ShowPlusMinus ? ItemHeight : 0;

                RectangleF stringBound = new RectangleF((n.Level * Font.Size) + Gap + XMargin, n.Bounds.Y + 1, (int)g.MeasureString(n.Text, n.NodeFont).Width, n.Bounds.Height);
                RectangleF BorderBound = new RectangleF((n.Level * Font.Size) + Gap + XMargin, n.Bounds.Y, (int)g.MeasureString(n.Text, n.NodeFont).Width + 3, n.Bounds.Height - 2);

                if (FullRowSelect)
                {
                    if (ShowPlusMinus)
                    {
                        int x = (n.Level * XMargin) + Gap;
                        BorderBound = new RectangleF(x, n.Bounds.Y, Width - x, n.Bounds.Height - 2);

                    }
                    else
                    {
                        BorderBound = new RectangleF(XMargin, n.Bounds.Y, Width - XMargin - 5, n.Bounds.Height - 2);
                    }
                }

                if (n.Nodes.Count != 0 && ShowPlusMinus)
                {

                    PointF[] pts = n.IsExpanded ? GetArrowPos(new PointF(BorderBound.X - ArrowSize, BorderBound.Bottom - ArrowSize), 45, ArrowSize)
                                                : GetArrowPos(new PointF(BorderBound.X - ArrowSize, BorderBound.Y + BorderBound.Height / 2 - ArrowSize / 2), 0, ArrowSize);

                    using (GraphicsPath ArrowPath = new GraphicsPath())
                    {
                        ArrowPath.AddPolygon(pts);
                        g.FillPath(n.IsExpanded ? Brushes.DimGray : Brushes.White, ArrowPath);
                        g.DrawPath(n.IsExpanded ? Pens.Gray : Pens.DarkGray, ArrowPath);

                        if (mFocusedArrowNode != null && mFocusedArrowNode.Equals(n))
                        {
                            using (Brush br = new SolidBrush(Color.FromArgb(100, Color.Aqua)))
                            {
                                g.FillEllipse(br, ArrowPath.GetBounds());
                            }
                        }
                    }

                }

                TVITEM State = GetItemState(n);

                if ((SelectedNode != null && SelectedNode.Equals(n))
                    || (State.state == (int)(TreeNodeStates.Selected | TreeNodeStates.Focused))
                    || State.state == (int)TreeNodeStates.Selected)
                {
                    Color c = Focused ? Color.FromArgb(100, mSelectColor) : Color.FromArgb(100, Color.Silver);

                    using (var back = new LinearGradientBrush(stringBound, c, EndSelectColor, LinearGradientMode.Vertical))
                    {
                        using (GraphicsPath path = CreateRoundedRectanglePath(BorderBound, 1))
                        {
                            g.FillPath(back, path);
                            using (Pen drawpen = new Pen(c))
                            {
                                g.DrawPath(drawpen, path);
                            }
                        }
                    }
                }


                if (ImageList != null && n.ImageIndex >= 0)
                {
                    BorderBound.X += 15;
                    RectangleF imageRect = new RectangleF(BorderBound.X - 15, BorderBound.Y, 15, 15);
                    g.DrawImage(ImageList.Images[n.ImageIndex], imageRect);
                }

                using (StringFormat sf = new StringFormat())
                {
                    sf.Alignment = StringAlignment.Near;
                    sf.LineAlignment = StringAlignment.Center;

                    string txt = n.Text;

                    //for (int i = 0; i < n.Level; i++)
                    //{
                    //    txt = string.Format("  {0}", txt);
                    //}
                    //if(n.Nodes.Count > 0 && n.Level == 0)
                    //{
                    //    n.NodeFont = new Font(n.NodeFont, FontStyle.Bold);
                    //}

                    using (Brush b = new SolidBrush(n.ForeColor == Color.Empty ? ForeColor : n.ForeColor))
                    {
                        g.DrawString(txt, n.NodeFont, b, BorderBound, sf);
                    }
                }
            }
            catch (ArgumentException ex)
            {
                Debug.WriteLine("OnDrawNode->" + ex.Message + ex.StackTrace);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("OnDrawNode->" + ex.Message + ex.StackTrace);
            }

            //   Debug.WriteLine("OnDrawNode->");
        }
        private void DrawNodes(Graphics g, TreeNodeCollection n)
        {
            for (int i = 0; i < n.Count; i++)
            {
                DrawNode(g, n[i]);
                if (n[i].Nodes.Count > 0) DrawNodes(g, n[i].Nodes);
            }
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            DrawMode = TreeViewDrawMode.OwnerDrawAll;
            try
            {
                if (Nodes.Count > 0)
                {
                    DrawNodes(e.Graphics, Nodes);
                }
            }
            catch { }

            base.OnPaint(e);

            OnPaintEvnet?.Invoke(this, e);
        }

        public static GraphicsPath CreateRoundedRectanglePath(RectangleF rect, int cornerRadius)
        {
            try
            {
                GraphicsPath roundedRect = new GraphicsPath();
                roundedRect.AddArc(rect.X, rect.Y, cornerRadius * 2, cornerRadius * 2, 180, 90);
                roundedRect.AddLine(rect.X + cornerRadius, rect.Y, rect.Right - cornerRadius * 2, rect.Y);
                roundedRect.AddArc(rect.X + rect.Width - cornerRadius * 2, rect.Y, cornerRadius * 2, cornerRadius * 2, 270, 90);
                roundedRect.AddArc(rect.X + rect.Width - cornerRadius * 2, rect.Y + rect.Height - cornerRadius * 2, cornerRadius * 2, cornerRadius * 2, 0, 90);
                roundedRect.AddLine(rect.Right - cornerRadius * 2, rect.Bottom, rect.X + cornerRadius * 2, rect.Bottom);
                roundedRect.AddArc(rect.X, rect.Bottom - cornerRadius * 2, cornerRadius * 2, cornerRadius * 2, 90, 90);
                roundedRect.CloseFigure();
                return roundedRect;
            }
            catch { throw; }

        }

        /// <summary>
        /// 지정 포인트에 대한 화살표 좌표 리턴
        /// </summary>
        /// <param name="P"></param>
        /// <param name="dir"></param>
        /// <returns></returns>
        public static PointF[] GetArrowPos(PointF P, float Angle, float Arrow_Size)
        {
            try
            {
                PointF[] pts = new PointF[] { P, new PointF(P.X - Arrow_Size, P.Y), new PointF(P.X, P.Y - Arrow_Size) };

                double radian = (Angle - 45) * Math.PI / 180;

                for (int i = 0; i < pts.Length; i++)
                {

                    double x1 = pts[i].X;
                    double y1 = pts[i].Y;
                    double X2 = P.X;
                    double y2 = P.Y;

                    x1 -= X2;
                    y1 -= y2;

                    x1 = x1 * Math.Cos(radian) + -y1 * Math.Sin(radian);
                    y1 = x1 * Math.Sin(radian) + y1 * Math.Cos(radian);

                    x1 += X2;
                    y1 += y2;

                    pts[i] = new PointF((float)x1, (float)y1);
                }
                return pts;
            }
            catch { throw; }
        }


        private void IBTreeView_BeforeCollapse(object pSender, TreeViewCancelEventArgs p)
        {
            //Mouse에 의한 조작이면 자동으로 접지 않는다.
            // if (this._nodeClicked > 1 && !this.AutoExpandOrCollase) p.Cancel = true;
        }

        [SuppressMessage("Style", "IDE1006:명명 스타일", Justification = "<보류 중>")]
        [StructLayout(LayoutKind.Sequential, Pack = 8, CharSet = CharSet.Auto)]
        private struct TVITEM
        {
            public IntPtr mask;
            public IntPtr hItem;
            public int state;
            public int stateMask;
            [MarshalAs(UnmanagedType.LPTStr)]
            public string lpszText;
            public int cchTextMax;
            public int iImage;
            public int iSelectedImage;
            public int cChildren;
            public IntPtr lParam;
        }
    }

    public class cTreeEditNode : TreeNode
    {

        public cTreeEditNode()
        {
        }

        public cTreeEditNode(string text)
            : base(text)
        {
        }

        protected cTreeEditNode(SerializationInfo serializationInfo, StreamingContext context)
            : base(serializationInfo, context)
        {
        }

        public cTreeEditNode(string text, TreeNode[] children)
            : base(text, children)
        {
        }

        public cTreeEditNode(string text, int imageIndex, int selectedImageIndex)
            : base(text, imageIndex, selectedImageIndex)
        {
        }

        public cTreeEditNode(string text, int imageIndex, int selectedImageIndex, TreeNode[] children)
            : base(text, imageIndex, selectedImageIndex, children)
        {
        }

        public bool CanEdit { get; set; }
    }

}