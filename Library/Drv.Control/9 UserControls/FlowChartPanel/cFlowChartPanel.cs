using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

using static FlowChartPanel.cFlowItem;

namespace FlowChartPanel
{
    public partial class cFlowChartPanel : UserControl
    {
        #region # MEMBERS #
        private readonly List<Rectangle> mGabs           = new List<Rectangle>();
        private readonly StringFormat    mStringFormat   = new StringFormat();
        private readonly int             mStartPosY      = 10;
        private readonly int             mYDistance      = 55;
        private readonly int             mBoxHeight      = 30;
        private int             mBoxWidth       = 400;
        private readonly Pen             mSelectPen      = new Pen(Brushes.Black, 2){ DashStyle = DashStyle.Dash, DashCap = DashCap.Flat };
        private readonly Pen             mDefaultPen     = new Pen(Brushes.White, 2);
        private readonly Brush           mDefaultBrush   = Brushes.White;
        private readonly Brush           mBoxBrush       = new SolidBrush(Color.FromArgb(219, 219, 219));
        private readonly Brush           mSelectBrush    = new SolidBrush(Color.FromArgb(252, 135, 045));

        private cFlowItemCollection      mDrawItems       = new cFlowItemCollection(null,null);
        private Bitmap                   mFlowChartBuffer = new Bitmap(10, 10);
        private cFlowItem                mDragItem;
        private cFunction                mInsertFunction;
        private GraphicsPath             mInsertItemPos;
        private bool                     mIsRun;
        #endregion

        #region # PROPERTIES #
        public cFunction Function {get; private set; }

        public bool IsRun
        {
            get
            {
                return mIsRun;
            }
            set
            {
                mIsRun = value;
                if (!value)
                {
                    if (InvokeRequired)
                    {
                        Invoke(new MethodInvoker(delegate
                        {
                            txtName.Visible = pnEditIO.Visible = numTimeDelay.Visible = false;
                            foreach (cFlowItem item in mDrawItems.ItemArray) item.IsSelected = false;

                        }));
                    }
                    else
                    {
                        txtName.Visible = pnEditIO.Visible = numTimeDelay.Visible = false;
                        foreach (cFlowItem item in mDrawItems.ItemArray) item.IsSelected = false;
                    }

                }
                else
                {
                    if (InvokeRequired)
                    {
                        Invoke(new MethodInvoker(delegate {
                            pnEditButton.Visible = false;

                        }));
                    }
                    else
                    {
                        pnEditButton.Visible = false;
                    }
                }
              
            }
        }

        private bool IsEditMode
        {
            get
            {
                return txtName.Visible || pnEditIO.Visible || numTimeDelay.Visible;
            }
        }
        #endregion

        #region # CONSTRUCTOR #

        public cFlowChartPanel()
        {
            InitializeComponent();

            txtName.LostFocus += Txt_Name_LostFocus;
            txtName.KeyDown   += Txt_Name_KeyDown;

            numTimeDelay.LostFocus += Num_Time_LostFocus;
            numTimeDelay.KeyDown   += num_Time_KeyDown;

            mStringFormat.LineAlignment = StringAlignment.Center;
        }
        #endregion


        private void CalculationItemBounds()
        {
            mBoxWidth = this.Width - 20;
            mGabs.Clear();
            mGabs.Add(new Rectangle(-(mBoxWidth / 2), 0, mBoxWidth, mStartPosY + 3 + 1 * mYDistance));

            for (int index = 0; index < mDrawItems.Count; index++)
            {
                cFlowItem f = mDrawItems[index];

                var drawRec = new Rectangle(new Point(-(mBoxWidth / 2), mStartPosY + (index + 1) * mYDistance),
                    new Size(mBoxWidth, mBoxHeight));

                f.SetPath(CreateRoundedRectanglePath(new Rectangle(drawRec.X + 3, drawRec.Y + 3, drawRec.Width, drawRec.Height), 10));

                if (index < mDrawItems.Count - 1) 

                mGabs.Add(new Rectangle(-(mBoxWidth / 2), (int)f.Bounds.Bottom,mBoxWidth, mYDistance - mBoxHeight));
            }
        }

        private void DrawString(Graphics pG, string pText, RectangleF pRec , StringAlignment pAlignment = StringAlignment.Center)
        {
            int textLength     = pText.Length;
            float size         = Font.Size + 1.3f;
            float width        = size * textLength;
            float xStartOffset = 0;

            if(pAlignment == StringAlignment.Center)
            {
                float textWidth = textLength * size;
                xStartOffset = pRec.Width /2 - textWidth /2;
            }
            mStringFormat.Alignment = StringAlignment.Center;

            for(int i=0; i< pText.Length; i++)
            {
                RectangleF rect = new RectangleF(pRec.X + (size * i) + xStartOffset, pRec.Y, size, pRec.Height);
                pG.DrawString(pText[i].ToString(), Font, Brushes.Black, rect, mStringFormat);
            }

        }

        private void DrawArrow(Graphics pG,IList<Point> pPoints)
        {
            pG.DrawLine(mDefaultPen, pPoints[0], pPoints[1]);
            pG.FillPolygon(mDefaultBrush, GetArrowPos(pPoints[1], eArrowDir.Bottom));
        }
        
        private cFlowItem ScanSelectedItemPoint(Point p)
        {
            p = new Point(p.X - Width / 2, p.Y);
            for (int index = 0; index < mDrawItems.Count; index++)
            {
                cFlowItem f = mDrawItems[index];
                if (f.GetPath().IsVisible(p)) return f;
            }
            return null;
        }

        private cFlowItemCollection ScanItemOwnsFunction(cFlowItemCollection pCollection, cFlowItem pItem)
        {
            foreach (cFunction fun in from cFlowItem item in pCollection select item as cFunction) {
                if (pItem.Equals(fun)) return pCollection;

                if (fun == null) continue;
                cFlowItemCollection temp = ScanItemOwnsFunction(pCollection, pItem);

                if (temp != null) return temp;
            }

            return null;
        }

        private GraphicsPath CreateRoundedRectanglePath(Rectangle pRect, int pCornerRadius)
        {

            GraphicsPath roundedRect = new GraphicsPath();
            roundedRect.AddArc(pRect.X, pRect.Y, pCornerRadius * 2, pCornerRadius * 2, 180, 90);
            roundedRect.AddLine(pRect.X + pCornerRadius, pRect.Y, pRect.Right - pCornerRadius * 2, pRect.Y);
            roundedRect.AddArc(pRect.X + pRect.Width - pCornerRadius * 2, pRect.Y, pCornerRadius * 2, pCornerRadius * 2, 270, 90);
            roundedRect.AddLine(pRect.Right, pRect.Y + pCornerRadius * 2, pRect.Right, pRect.Y + pRect.Height - pCornerRadius * 2);

            roundedRect.AddArc(pRect.X + pRect.Width - pCornerRadius * 2, pRect.Y + pRect.Height - pCornerRadius * 2, pCornerRadius * 2, pCornerRadius * 2, 0, 90);

            roundedRect.AddLine(pRect.Right - pCornerRadius * 2, pRect.Bottom, pRect.X + pCornerRadius * 2, pRect.Bottom);
            roundedRect.AddArc(pRect.X, pRect.Bottom - pCornerRadius * 2, pCornerRadius * 2, pCornerRadius * 2, 90, 90);
            roundedRect.AddLine(pRect.X, pRect.Bottom - pCornerRadius * 2, pRect.X, pRect.Y + pCornerRadius * 2);
            roundedRect.CloseFigure();
            return roundedRect;

        }

        private Point[] GetArrowPos(Point pP, eArrowDir pDir)
        {
            int arrowSize = 8;
            if (pDir == eArrowDir.Top   ) return new[] { pP, new Point(pP.X - arrowSize, pP.Y + arrowSize), new Point(pP.X + arrowSize, pP.Y + arrowSize) };
            if (pDir == eArrowDir.Bottom) return new[] { pP, new Point(pP.X - arrowSize, pP.Y - arrowSize), new Point(pP.X + arrowSize, pP.Y - arrowSize) };
            if (pDir == eArrowDir.Left  ) return new[] { pP, new Point(pP.X + arrowSize, pP.Y - arrowSize), new Point(pP.X + arrowSize, pP.Y + arrowSize) };

            return new[] { pP, new Point(pP.X - arrowSize, pP.Y - arrowSize), new Point(pP.X - arrowSize, pP.Y + arrowSize) };
        }

        #region # OVERRIDE EVENTS #

        #region # Protected Mouse Event #

        protected override void OnMouseClick(MouseEventArgs p)
        {
            if (!IsEditMode)
            {
                if (p.Button == MouseButtons.Right)
                {
                    pic_Back_Click(picBack, new EventArgs());

                }
                else if (p.Button == MouseButtons.Left)
                {
                    cFlowItem f = ScanSelectedItemPoint(p.Location);
                    if (f != null) f.IsSelected = true;
                }
            }

            base.OnMouseClick(p);
        }

        protected override void OnMouseDoubleClick(MouseEventArgs p)
        {
            

            base.OnMouseDoubleClick(p);
        }

        protected override void OnMouseDown(MouseEventArgs p)
        {
            if (p.Button == MouseButtons.Left)
            {
                cFlowItem f = ScanSelectedItemPoint(p.Location);
                numTimeDelay.Visible = false;
                
                if (p.Clicks > 1 && !IsEditMode)
                {
                    if (f is cFunction fun)
                    {
                        mDrawItems = fun.Items;
                        foreach (cFlowItem item in mDrawItems.ItemArray) item.IsSelected = false;

                        picBack     .Visible = true;
                        btnEdit     .Tag = null;
                        pnEditButton.Hide();

                        DrawFlowChartBuffer();
                        Invalidate();
                    }
                    else
                    {
                        btnEdit.PerformClick();
                    }
                    return;
                }
                else
                {
                    if(!IsEditMode)
                    foreach (cFlowItem item in mDrawItems.ItemArray) item.IsSelected = false;

                    if (f != null)
                    {
                        f.IsSelected = true;
                        btnEdit.Tag = f;
                        DoDragDrop(f, DragDropEffects.Copy);
                    }
                    else
                    {
                        Txt_Name_LostFocus(txtName, new EventArgs());
                        btnEdit.Tag = null;
                        pnEditButton.Hide();
                    }

                    DrawFlowChartBuffer();
                    Invalidate();
                }
            }
            base.OnMouseDown(p);
        }

        protected override void OnMouseUp(MouseEventArgs p)
        {
            base.OnMouseUp(p);
        } 
        #endregion

        protected override void OnResize(EventArgs p)
        {
            DrawFlowChartBuffer();
            base.OnResize(p);
        }

        protected override void OnPaint(PaintEventArgs p)
        {
            if (Function != null)
            {
                Graphics g = p.Graphics;

                g.SmoothingMode = SmoothingMode.AntiAlias;

                g.DrawImage(mFlowChartBuffer, new Point());

                picBack.Location = mFlowChartBuffer.Size.Height > Height ? new Point(Width - picBack.Width - 5, mFlowChartBuffer.Size.Height - picBack.Height - 5) : new Point(Width - picBack.Width - 5, Height - picBack.Height - 5);

                if (mInsertItemPos != null) g.FillPath(Brushes.Lime, mInsertItemPos);

            }
            base.OnPaint(p);
        }


        protected override void OnLostFocus(EventArgs p)
        {

            base.OnLostFocus(p);
        }


        private void pic_Back_Click(object pSender, EventArgs p)
        {
            if (mDrawItems.ParentFlowItemCollection == null) return;
            mDrawItems = mDrawItems.ParentFlowItemCollection;
            DrawFlowChartBuffer();
            Invalidate();

            picBack.Visible = mDrawItems.ParentFlowItemCollection != null;
        }
        #endregion

        #region # DRAG DROP #

        private void FlowChartPanel_DragLeave(object pSender, EventArgs p)
        {
           if(IsRun) return;
            if (mInsertItemPos != null)
            {
                mInsertItemPos.Dispose();
                mInsertItemPos = null;

            }

            if (mInsertFunction != null)
            {
                mDrawItems.Remove(mDragItem);
                mInsertFunction.Items.Add(mDragItem);
            }

            mDragItem = null;
            mInsertFunction = null;
            DrawFlowChartBuffer();





            Invalidate();
        }

        private void FlowChartPanel_DragDrop(object pSender, DragEventArgs p)
        {
            if(IsRun) return;
            if (mInsertItemPos != null)
            {
                mInsertItemPos.Dispose();
                mInsertItemPos = null;
            }
            if (mInsertFunction != null && !mInsertFunction.Equals(mDragItem))
            {
                mDrawItems.Remove(mDragItem);
                mInsertFunction.Items.Add(mDragItem);
            }

            mDragItem = null;
            mInsertFunction = null;
            DrawFlowChartBuffer();

            Invalidate();
        }


        //드래그 드롭이 시작될때
        private void FlowChartPanel_DragEnter(object pSender, DragEventArgs e)
        {
            if(IsRun) return;
            cFunction fun = (cFunction)e.Data.GetData(typeof(cFunction));
            if (fun != null)
            {
                if (fun.Items.ParentFlowItemCollection == null)
                {
                    fun.Items = new cFlowItemCollection(mDrawItems, fun);
                }
                mDragItem = fun;
                return;
            }

            if (e.Data.GetDataPresent(typeof(cOutSignalDataItem)))
            {
                mDragItem = e.Data.GetData(typeof(cOutSignalDataItem)) as cOutSignalDataItem;

            }
            else if (e.Data.GetDataPresent(typeof(cInSignalDataItem)))
            {
                mDragItem = e.Data.GetData(typeof(cInSignalDataItem)) as cInSignalDataItem;
            }

            cWait delay = (cWait)e.Data.GetData(typeof(cWait));
            if (delay != null) { mDragItem = delay; }

        }

        private void FlowChartPanel_DragOver(object pSender, DragEventArgs e)
        {
            if(IsRun) return;
            try
            {
                cFlowItem item = (e.Data.GetData(typeof(cFunction)) as cFlowItem
                                    ?? e.Data.GetData(typeof(cWait))) as cFlowItem;

                if (e.Data.GetDataPresent(typeof(cOutSignalDataItem)))
                {
                    item = e.Data.GetData(typeof(cOutSignalDataItem)) as cOutSignalDataItem;
                }
                else if (e.Data.GetDataPresent(typeof(cInSignalDataItem)))
                {
                    item = e.Data.GetData(typeof(cInSignalDataItem)) as cInSignalDataItem;
                }
               

                if (item == null) return;
                e.Effect = DragDropEffects.Copy;

                Rectangle offset = RectangleToScreen(Bounds);

                int i = 0;
                foreach (Rectangle rect in mGabs)
                {
                    Rectangle rec = rect;

                    using (GraphicsPath checkPath = new GraphicsPath())
                    {
                        rec.Location = new Point(rec.Location.X + Width / 2, rec.Location.Y);

                        checkPath.AddRectangle(rec);

                        if (checkPath.IsVisible(new Point(e.X - offset.X, e.Y - offset.Y)))
                        {
                            if (mInsertItemPos != null)
                            {
                                mInsertItemPos.Dispose();

                                mInsertItemPos = null;
                            }


                            mInsertItemPos = new GraphicsPath();


                            mInsertItemPos.AddPolygon(
                                GetArrowPos(
                                    new Point(Width / 2 - mBoxWidth / 2, rec.Bottom + (mYDistance - mBoxHeight) / 2),
                                    eArrowDir.Right));

                            mDrawItems.Remove(mDragItem);

                            mDrawItems.Insert(i, mDragItem);

                            foreach (cFlowItem fi in mDrawItems.ItemArray) fi.IsSelected = false;
                            pnEditButton.Hide();



                            break;
                        }
                    }
                    i++;
                }

                bool functioninsert = false;

                foreach (cFlowItem fun in mDrawItems.ItemArray)
                {
                    if (!(fun is cFunction f))
                        continue;
                    Rectangle rec = Rectangle.Round(f.Bounds);

                    using (GraphicsPath checkPath = new GraphicsPath())
                    {
                        rec.Location = new Point(rec.Location.X + Width / 2, rec.Location.Y);

                        checkPath.AddRectangle(rec);

                        if (!checkPath.IsVisible(new Point(e.X - offset.X, e.Y - offset.Y))) continue;
                        mInsertFunction = f;

                        if (mInsertItemPos != null)
                        {
                            mInsertItemPos.Dispose();

                            mInsertItemPos = null;
                        }

                        mInsertItemPos = new GraphicsPath();

                        mInsertItemPos.AddPolygon(
                            GetArrowPos(
                                new Point(Width / 2 - mBoxWidth / 2, rec.Bottom - (mYDistance - mBoxHeight) / 2),
                                eArrowDir.Right));

                        if (mInsertFunction != null && !mInsertFunction.Equals(mDragItem)) mDrawItems.Remove(mDragItem);
                                    

                        functioninsert = true;

                        break;
                    }
                }

                if (!functioninsert) mInsertFunction = null;

                DrawFlowChartBuffer();

                Invalidate();
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); }

        } 
        #endregion

        #region # EDIT #
        private void btnEdit_Click(object pSender, EventArgs p)
        {
            cFlowItem editItem = GetSelectedItem();

            pnEditButton.Visible = false;

            if (editItem is cFunction fun)
            {
                txtName.Tag = fun;
                txtName.Location = Point.Round(new PointF(editItem.Bounds.Location.X + Width / 2, editItem.Bounds.Location.Y + 5));
                txtName.Width = mBoxWidth;
                txtName.Show();
                txtName.Text = fun.Name;
                txtName.Focus();
                txtName.SelectAll();
            }
            else if (editItem is cInSignalDataItem In)
            {
                pnEditIO.Location = Point.Round(new PointF(editItem.Bounds.Location.X + Width / 2, editItem.Bounds.Location.Y + 5));
                pnEditIO.Show();

                numTimeout.Enabled = true;
                numTimeout.Value   = In.CheckTimeout;
                chbOnOff  .Checked = In.CheckValue;
            }
            else if (editItem is cOutSignalDataItem Out)
            {
                pnEditIO.Location = Point.Round(new PointF(editItem.Bounds.Location.X + Width / 2, editItem.Bounds.Location.Y + 5));
                pnEditIO.Show();

                numTimeout.Enabled = false;
                chbOnOff.Checked = Out.Value;
            }
            else if (editItem is cWait delay)
            {
                numTimeDelay.Tag = delay;
                numTimeDelay.Location = Point.Round(new PointF(editItem.Bounds.Location.X + Width / 2, editItem.Bounds.Location.Y + 5));
                numTimeDelay.Width = mBoxWidth;
                numTimeDelay.Value = delay.Time;
                numTimeDelay.Show();
                numTimeDelay.Focus();
                numTimeDelay.Select(0, numTimeDelay.Value.ToString().Length);
            }
        }

        private void button2_Click(object pSender, EventArgs p)
        {
            if (!(btnEdit.Tag is cFlowItem removeItem))
                return;
            mDrawItems.Remove(removeItem);
            pnEditButton.Hide();
            DrawFlowChartBuffer();
            Invalidate();
        }

        private void num_Time_KeyDown(object pSender, KeyEventArgs p)
        {
            if (p.KeyData != Keys.Enter) return;
            Num_Time_LostFocus(numTimeDelay, new EventArgs());
            pnEditButton.Show();
        }

        private void Num_Time_LostFocus(object pSender, EventArgs p)
        {
            if (!(GetSelectedItem() is cWait f))
                return;
            f.Time = (int)numTimeDelay.Value;
            numTimeDelay.Hide();

            DrawFlowChartBuffer();
            Invalidate();
        }

        private void Txt_Name_KeyDown(object pSender, KeyEventArgs p)
        {
            if (p.KeyData != Keys.Enter) return;
            Txt_Name_LostFocus(txtName, new EventArgs());
            pnEditButton.Show();
        }

        private void Txt_Name_LostFocus(object pSender, EventArgs p)
        {
            if (!(GetSelectedItem() is cFunction f))
                return;
            f.Name = txtName.Text;
            txtName.Hide();
            txtName.Tag = null;

            DrawFlowChartBuffer();
            Invalidate();
        }

        private void btnSave_Click(object pSender, EventArgs p)
        {
            cFlowItem editItem = GetSelectedItem();

            if (editItem is cOutSignalDataItem Out)
            {
                Out.Value = chbOnOff.Checked;
            }
            else if (editItem is cInSignalDataItem In)
            {
                In.CheckValue = chbOnOff.Checked;
                In.CheckTimeout = (int)numTimeout.Value;
            }
            pnEditIO.Hide();
            DrawFlowChartBuffer();
            Invalidate();
        }

        private void btnSaveExit_Click(object pSender, EventArgs p)
        {
            pnEditIO.Hide();
            pnEditButton.Show();
        } 

        private void chbOnOffCheckedChanged(object pSender, EventArgs p)
        {
            chbOnOff.BackColor = chbOnOff.Checked ? Color.YellowGreen : Color.DimGray;
            chbOnOff.ForeColor = chbOnOff.Checked ? Color.Black : Color.Silver;
            chbOnOff.Text      = chbOnOff.Checked ? "ON" : "OFF";
        }
        #endregion

        public void SetFunction(cFunction pF)
        {
            Function = pF;
            if(Function != null)
            mDrawItems   = Function.Items;

            pnEditButton.Hide();
            pnEditIO    .Hide();
            txtName     .Hide();
            numTimeDelay.Hide();

            DrawFlowChartBuffer();
            Invalidate();
        }

        public void DrawFlowChartBuffer()
        {
            if (mDrawItems == null) return;
            CalculationItemBounds();
            mFlowChartBuffer = new Bitmap(Width, mStartPosY + (mDrawItems.Count + 2) * mYDistance);

            Graphics g = Graphics.FromImage(mFlowChartBuffer);
            g.TranslateTransform(Width / 2, 0);
            g.SmoothingMode = SmoothingMode.AntiAlias;


            string startText = Function == null? "START": Function.Name;

            if (mDrawItems.ParentFlowItemCollection != null) startText = mDrawItems.ParentFunctionClass.FullPath;

            int textWidth = Convert.ToInt32(startText.Length * (Font.Size + 1.3f));

            Rectangle drawRec = new Rectangle(new Point(-(textWidth / 2 + 20), mStartPosY + 0 * mYDistance), new Size(textWidth + 40, mBoxHeight));

            g.DrawEllipse(mDefaultPen, drawRec);
            g.FillEllipse(mBoxBrush  , drawRec);
            DrawString(g, startText, drawRec);

            if (mDrawItems.Count <= 0)
            {
                textWidth = Convert.ToInt32("END".Length * (Font.Size + 1.3f));
                drawRec = new Rectangle(new Point(-(textWidth / 2 + 20), mStartPosY + 1 * mYDistance), new Size(textWidth + 40, mBoxHeight));

                DrawArrow(g, new[] { new Point(0,drawRec.Bottom), new Point(0,mStartPosY + 1 * mYDistance) });
                g.DrawEllipse(mDefaultPen, drawRec);
                g.FillEllipse(mBoxBrush, drawRec);
                DrawString(g, "END", drawRec);
                return;
            }
            
            DrawArrow(g, new[] { new Point(0, mStartPosY + 30 + 0 * mYDistance), 
                                        new Point(0,(int)mDrawItems[0].Bounds.Top) });

            for (int index = 0; index < mDrawItems.Count; index++)
            {
                cFlowItem f = mDrawItems[index];

                if (f.IsSelected)
                {
                    g.DrawPath(mSelectPen, f.GetPath());
                    g.FillPath(mSelectBrush, f.GetPath());

                    if (!IsRun)
                    {
                        pnEditButton.Location = new Point((int)f.Bounds.Right + Width / 2 - pnEditButton.Width, (int)f.Bounds.Top);
                        pnEditButton.Visible = true;
                    }
                }
                else
                {
                    g.DrawPath(f.Equals(mDragItem      ) ? mSelectPen   : mDefaultPen, f.GetPath());
                    g.FillPath(f.Equals(mInsertFunction) ? mSelectBrush : mBoxBrush  , f.GetPath());
                }

                DrawString(g, f.Text , f.Bounds, StringAlignment.Near);

                RectangleF imgRect = new RectangleF(f.Bounds.X + 5, f.Bounds.Y + 7.5f, 16, 16);
                Image img = null;
                switch (f.Lamp)
                {
                    case eLamp.Red:
                        img = Drv.Control.Properties.Resources._Red15;
                        break;
                    case eLamp.Green:
                        img = Drv.Control.Properties.Resources._Green15;
                        break;
                    case eLamp.Gray:
                        img = Drv.Control.Properties.Resources._Gray15;
                        break;
                    case eLamp.Completed:
                        img = Drv.Control.Properties.Resources.Clean_15;
                        break;
                        
                }
                if(img != null)
                {
                    g.DrawImage(img, imgRect, new RectangleF(0f, -0.3f, img.Width, img.Height), GraphicsUnit.Pixel);
                }

                if(f.Lamp == eLamp.Gray)
                {
                    Color cr = Color.FromArgb(150,Color.Silver.R,Color.Silver.G,Color.Silver.B);
                    using(Brush br = new SolidBrush(cr))
                    {
                        float sweepAngle = 360f - (360f / 100f * f.ProcessingPercentage);
                    
                        g.FillPie(br, Rectangle.Ceiling(imgRect), -90, sweepAngle);
                    }
                }
                DrawArrow(g, new[]{ new Point(0, (int)f.Bounds.Bottom), new Point(0, (int)f.Bounds.Bottom + mYDistance - mBoxHeight)});

            }

            {
                textWidth = Convert.ToInt32("END".Length * (Font.Size + 1.3f));
                drawRec   = new Rectangle(new Point(-(textWidth / 2 + 20), (int)mDrawItems[mDrawItems.Count - 1].Bounds.Bottom + mYDistance - mBoxHeight), new Size(textWidth + 40, mBoxHeight));

                g.DrawEllipse(mDefaultPen, drawRec);
                g.FillEllipse(mBoxBrush, drawRec);
                DrawString(g, "END", drawRec);
            }

            g.Dispose();

        }

        public void SelectItem(cFlowItem pItem ,cFlowItemCollection pParentFunction)
        {
            if(pItem == null) return;
            if (mDrawItems.GetIndex(pItem) == -1)
                mDrawItems = pParentFunction;


            foreach (cFlowItem i in mDrawItems.ItemArray)
            {
                if(pItem.Equals(i) == false) i.IsSelected = false;
            }

            if(pItem.IsSelected == false)
            {
                pItem.IsSelected = true;


                if (InvokeRequired)
                {
                    Invoke(new MethodInvoker(delegate
                    {
                        DrawFlowChartBuffer();
                        Invalidate();
                    }));
                }
                else
                {
                    DrawFlowChartBuffer();
                    Invalidate();
                }
            }


        }

        public cFlowItem GetSelectedItem()
        {
            for (int index = 0; index < mDrawItems.Count; index++)
            {
                cFlowItem f = mDrawItems[index];
                if (f.IsSelected) return f;
            }
            return null;
        }

    }








 

}
