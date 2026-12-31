namespace VisionBase
{
    partial class cFrmHistoryInsp
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem(new string[] {
            "",
            "",
            "",
            "HH:MM:DD.FFF"}, -1);
            this.dtEndTime = new Drv.Control.cCtrDateTime();
            this.label16 = new System.Windows.Forms.Label();
            this.lbSerach = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.dtStartTime = new Drv.Control.cCtrDateTime();
            this.lstHistory = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lbTimeSet30Days = new System.Windows.Forms.Label();
            this.lbTimeSet7Days = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.lbTimeSetToday = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lstInspResult = new System.Windows.Forms.ListView();
            this.TYPE = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.RESULT = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label2 = new System.Windows.Forms.Label();
            this.displayVision3D = new ImageDisplayPlus.cCtrDisplayTrakerAndMask();
            this.label3 = new System.Windows.Forms.Label();
            this.pnImageSelect = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.cCtrEffectLabel19 = new Drv.Control.cCtrEffectLabel();
            this.cCtrEffectLabel20 = new Drv.Control.cCtrEffectLabel();
            this.label5 = new System.Windows.Forms.Label();
            this.cCtrEffectLabel16 = new Drv.Control.cCtrEffectLabel();
            this.cCtrEffectLabel17 = new Drv.Control.cCtrEffectLabel();
            this.cCtrEffectLabel18 = new Drv.Control.cCtrEffectLabel();
            this.label4 = new System.Windows.Forms.Label();
            this.lbGrap = new Drv.Control.cCtrEffectLabel();
            this.cCtrEffectLabel1 = new Drv.Control.cCtrEffectLabel();
            this.cCtrEffectLabel2 = new Drv.Control.cCtrEffectLabel();
            this.cCtrEffectLabel3 = new Drv.Control.cCtrEffectLabel();
            this.cCtrEffectLabel4 = new Drv.Control.cCtrEffectLabel();
            this.cCtrEffectLabel5 = new Drv.Control.cCtrEffectLabel();
            this.cCtrEffectLabel6 = new Drv.Control.cCtrEffectLabel();
            this.cCtrEffectLabel7 = new Drv.Control.cCtrEffectLabel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.pnImageSelect.SuspendLayout();
            this.SuspendLayout();
            // 
            // dtEndTime
            // 
            this.dtEndTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtEndTime.BackColor = System.Drawing.Color.Transparent;
            this.dtEndTime.Location = new System.Drawing.Point(1154, 21);
            this.dtEndTime.Name = "dtEndTime";
            this.dtEndTime.Size = new System.Drawing.Size(203, 23);
            this.dtEndTime.TabIndex = 217;
            this.dtEndTime.TimeValue = new System.DateTime(2018, 3, 19, 11, 9, 26, 156);
            // 
            // label16
            // 
            this.label16.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.Font = new System.Drawing.Font("Malgun Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label16.ForeColor = System.Drawing.Color.Goldenrod;
            this.label16.Location = new System.Drawing.Point(872, 21);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(51, 23);
            this.label16.TabIndex = 211;
            this.label16.Text = "Time: ";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbSerach
            // 
            this.lbSerach.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbSerach.BackColor = System.Drawing.Color.Transparent;
            this.lbSerach.Font = new System.Drawing.Font("Malgun Gothic", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbSerach.ForeColor = System.Drawing.Color.White;
            this.lbSerach.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lbSerach.Location = new System.Drawing.Point(1635, 21);
            this.lbSerach.Name = "lbSerach";
            this.lbSerach.Size = new System.Drawing.Size(82, 23);
            this.lbSerach.TabIndex = 209;
            this.lbSerach.Text = "Search";
            this.lbSerach.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbSerach.Click += new System.EventHandler(this.lbSerach_Click);
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Malgun Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(1139, 21);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(22, 23);
            this.label6.TabIndex = 208;
            this.label6.Text = "~";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtStartTime
            // 
            this.dtStartTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtStartTime.BackColor = System.Drawing.Color.Transparent;
            this.dtStartTime.Font = new System.Drawing.Font("Gulim", 9F);
            this.dtStartTime.Location = new System.Drawing.Point(929, 21);
            this.dtStartTime.Name = "dtStartTime";
            this.dtStartTime.Size = new System.Drawing.Size(203, 23);
            this.dtStartTime.TabIndex = 216;
            this.dtStartTime.TimeValue = new System.DateTime(2018, 3, 19, 11, 9, 26, 156);
            // 
            // lstHistory
            // 
            this.lstHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.lstHistory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstHistory.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2});
            this.lstHistory.Font = new System.Drawing.Font("Malgun Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lstHistory.ForeColor = System.Drawing.Color.Black;
            this.lstHistory.FullRowSelect = true;
            this.lstHistory.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lstHistory.HideSelection = false;
            this.lstHistory.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1});
            this.lstHistory.Location = new System.Drawing.Point(16, 76);
            this.lstHistory.Name = "lstHistory";
            this.lstHistory.Size = new System.Drawing.Size(580, 178);
            this.lstHistory.TabIndex = 220;
            this.lstHistory.UseCompatibleStateImageBehavior = false;
            this.lstHistory.View = System.Windows.Forms.View.Details;
            this.lstHistory.SelectedIndexChanged += new System.EventHandler(this.LoadHistorySelectedReel);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "REEL ID";
            this.columnHeader1.Width = 400;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "START TIME";
            this.columnHeader2.Width = 180;
            // 
            // lbTimeSet30Days
            // 
            this.lbTimeSet30Days.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbTimeSet30Days.BackColor = System.Drawing.Color.Transparent;
            this.lbTimeSet30Days.Font = new System.Drawing.Font("Malgun Gothic", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbTimeSet30Days.ForeColor = System.Drawing.Color.Silver;
            this.lbTimeSet30Days.Location = new System.Drawing.Point(1568, 21);
            this.lbTimeSet30Days.Name = "lbTimeSet30Days";
            this.lbTimeSet30Days.Size = new System.Drawing.Size(71, 23);
            this.lbTimeSet30Days.TabIndex = 224;
            this.lbTimeSet30Days.Text = "30 Days";
            this.lbTimeSet30Days.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbTimeSet30Days.Click += new System.EventHandler(this.TimeSetClickEvents);
            // 
            // lbTimeSet7Days
            // 
            this.lbTimeSet7Days.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbTimeSet7Days.BackColor = System.Drawing.Color.Transparent;
            this.lbTimeSet7Days.Font = new System.Drawing.Font("Malgun Gothic", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbTimeSet7Days.ForeColor = System.Drawing.Color.Silver;
            this.lbTimeSet7Days.Location = new System.Drawing.Point(1506, 21);
            this.lbTimeSet7Days.Name = "lbTimeSet7Days";
            this.lbTimeSet7Days.Size = new System.Drawing.Size(62, 23);
            this.lbTimeSet7Days.TabIndex = 223;
            this.lbTimeSet7Days.Text = "7 Days";
            this.lbTimeSet7Days.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbTimeSet7Days.Click += new System.EventHandler(this.TimeSetClickEvents);
            // 
            // label20
            // 
            this.label20.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label20.BackColor = System.Drawing.Color.Transparent;
            this.label20.Font = new System.Drawing.Font("Malgun Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label20.ForeColor = System.Drawing.Color.Goldenrod;
            this.label20.Location = new System.Drawing.Point(1410, 21);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(39, 23);
            this.label20.TabIndex = 222;
            this.label20.Text = "Set: ";
            this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbTimeSetToday
            // 
            this.lbTimeSetToday.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbTimeSetToday.BackColor = System.Drawing.Color.Transparent;
            this.lbTimeSetToday.Font = new System.Drawing.Font("Malgun Gothic", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbTimeSetToday.ForeColor = System.Drawing.Color.White;
            this.lbTimeSetToday.Location = new System.Drawing.Point(1449, 21);
            this.lbTimeSetToday.Name = "lbTimeSetToday";
            this.lbTimeSetToday.Size = new System.Drawing.Size(57, 23);
            this.lbTimeSetToday.TabIndex = 221;
            this.lbTimeSetToday.Text = "Today";
            this.lbTimeSetToday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbTimeSetToday.Click += new System.EventHandler(this.TimeSetClickEvents);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Malgun Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(13, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 24);
            this.label1.TabIndex = 225;
            this.label1.Text = "REEL: ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lstInspResult
            // 
            this.lstInspResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.lstInspResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstInspResult.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.TYPE,
            this.columnHeader4,
            this.RESULT,
            this.columnHeader5,
            this.columnHeader3});
            this.lstInspResult.Font = new System.Drawing.Font("Malgun Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lstInspResult.ForeColor = System.Drawing.Color.Black;
            this.lstInspResult.FullRowSelect = true;
            this.lstInspResult.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lstInspResult.HideSelection = false;
            this.lstInspResult.Location = new System.Drawing.Point(17, 287);
            this.lstInspResult.Name = "lstInspResult";
            this.lstInspResult.Size = new System.Drawing.Size(579, 588);
            this.lstInspResult.TabIndex = 226;
            this.lstInspResult.UseCompatibleStateImageBehavior = false;
            this.lstInspResult.View = System.Windows.Forms.View.Details;
            this.lstInspResult.SelectedIndexChanged += new System.EventHandler(this.lstInspResult_SelectedIndexChanged);
            // 
            // TYPE
            // 
            this.TYPE.Text = "TYPE";
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Num";
            this.columnHeader4.Width = 100;
            // 
            // RESULT
            // 
            this.RESULT.Text = "RESULT";
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "CODE";
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "TEXT";
            this.columnHeader3.Width = 370;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Malgun Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(13, 260);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 24);
            this.label2.TabIndex = 227;
            this.label2.Text = "Insp: ";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // displayVision3D
            // 
            this.displayVision3D.BackColor = System.Drawing.Color.Navy;
            this.displayVision3D.BaseImage = null;
            this.displayVision3D.CanImageContol = true;
            this.displayVision3D.Font = new System.Drawing.Font("Gulim", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.displayVision3D.IsPenMode = false;
            this.displayVision3D.Location = new System.Drawing.Point(603, 76);
            this.displayVision3D.Margin = new System.Windows.Forms.Padding(4);
            this.displayVision3D.MaskBrushSize = 10;
            this.displayVision3D.MiniMapScale = 0.2F;
            this.displayVision3D.Name = "displayVision3D";
            this.displayVision3D.OverlayImage = null;
            this.displayVision3D.ShowMenu = false;
            this.displayVision3D.ShowMiniMap = false;
            this.displayVision3D.ShowMousePosition = true;
            this.displayVision3D.Size = new System.Drawing.Size(1110, 648);
            this.displayVision3D.TabIndex = 228;
            this.displayVision3D.UseCrossBar = false;
            this.displayVision3D.UseTrackerControlByKeyBoard = false;
            this.displayVision3D.ZoomFactor = 0.1F;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Malgun Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(599, 49);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 24);
            this.label3.TabIndex = 229;
            this.label3.Text = "Image: ";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnImageSelect
            // 
            this.pnImageSelect.BackColor = System.Drawing.Color.Transparent;
            this.pnImageSelect.Controls.Add(this.label7);
            this.pnImageSelect.Controls.Add(this.cCtrEffectLabel19);
            this.pnImageSelect.Controls.Add(this.cCtrEffectLabel20);
            this.pnImageSelect.Controls.Add(this.label5);
            this.pnImageSelect.Controls.Add(this.cCtrEffectLabel16);
            this.pnImageSelect.Controls.Add(this.cCtrEffectLabel17);
            this.pnImageSelect.Controls.Add(this.cCtrEffectLabel18);
            this.pnImageSelect.Controls.Add(this.label4);
            this.pnImageSelect.Controls.Add(this.lbGrap);
            this.pnImageSelect.Controls.Add(this.cCtrEffectLabel1);
            this.pnImageSelect.Controls.Add(this.cCtrEffectLabel2);
            this.pnImageSelect.Controls.Add(this.cCtrEffectLabel3);
            this.pnImageSelect.Controls.Add(this.cCtrEffectLabel4);
            this.pnImageSelect.Controls.Add(this.cCtrEffectLabel5);
            this.pnImageSelect.Controls.Add(this.cCtrEffectLabel6);
            this.pnImageSelect.Controls.Add(this.cCtrEffectLabel7);
            this.pnImageSelect.Location = new System.Drawing.Point(603, 731);
            this.pnImageSelect.Name = "pnImageSelect";
            this.pnImageSelect.Size = new System.Drawing.Size(1110, 144);
            this.pnImageSelect.TabIndex = 281;
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Malgun Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(554, 3);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(442, 23);
            this.label7.TabIndex = 303;
            this.label7.Text = "Image Size: ";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cCtrEffectLabel19
            // 
            this.cCtrEffectLabel19.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.cCtrEffectLabel19.DirectionVertical = false;
            this.cCtrEffectLabel19.EndGradientColor = System.Drawing.Color.LightGray;
            this.cCtrEffectLabel19.Font = new System.Drawing.Font("Malgun Gothic", 8.25F);
            this.cCtrEffectLabel19.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.cCtrEffectLabel19.IsButtonStyle = true;
            this.cCtrEffectLabel19.IsNormalClose = false;
            this.cCtrEffectLabel19.Location = new System.Drawing.Point(552, 26);
            this.cCtrEffectLabel19.Name = "cCtrEffectLabel19";
            this.cCtrEffectLabel19.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.cCtrEffectLabel19.Size = new System.Drawing.Size(139, 27);
            this.cCtrEffectLabel19.StartGradientColor = System.Drawing.Color.White;
            this.cCtrEffectLabel19.TabIndex = 300;
            this.cCtrEffectLabel19.Text = "FULL";
            this.cCtrEffectLabel19.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cCtrEffectLabel19.Click += new System.EventHandler(this.ImageSelect);
            // 
            // cCtrEffectLabel20
            // 
            this.cCtrEffectLabel20.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.cCtrEffectLabel20.DirectionVertical = false;
            this.cCtrEffectLabel20.EndGradientColor = System.Drawing.Color.LightGray;
            this.cCtrEffectLabel20.Font = new System.Drawing.Font("Malgun Gothic", 8.25F);
            this.cCtrEffectLabel20.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.cCtrEffectLabel20.IsButtonStyle = true;
            this.cCtrEffectLabel20.IsNormalClose = false;
            this.cCtrEffectLabel20.Location = new System.Drawing.Point(691, 26);
            this.cCtrEffectLabel20.Name = "cCtrEffectLabel20";
            this.cCtrEffectLabel20.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.cCtrEffectLabel20.Size = new System.Drawing.Size(139, 27);
            this.cCtrEffectLabel20.StartGradientColor = System.Drawing.Color.White;
            this.cCtrEffectLabel20.TabIndex = 301;
            this.cCtrEffectLabel20.Text = "CROPPED";
            this.cCtrEffectLabel20.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cCtrEffectLabel20.Click += new System.EventHandler(this.ImageSelect);
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Malgun Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(-1, 3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(442, 23);
            this.label5.TabIndex = 299;
            this.label5.Text = "Brightness Exposure Type: ";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cCtrEffectLabel16
            // 
            this.cCtrEffectLabel16.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.cCtrEffectLabel16.DirectionVertical = false;
            this.cCtrEffectLabel16.EndGradientColor = System.Drawing.Color.LightGray;
            this.cCtrEffectLabel16.Font = new System.Drawing.Font("Malgun Gothic", 8.25F);
            this.cCtrEffectLabel16.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.cCtrEffectLabel16.IsButtonStyle = true;
            this.cCtrEffectLabel16.IsNormalClose = false;
            this.cCtrEffectLabel16.Location = new System.Drawing.Point(-3, 26);
            this.cCtrEffectLabel16.Name = "cCtrEffectLabel16";
            this.cCtrEffectLabel16.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.cCtrEffectLabel16.Size = new System.Drawing.Size(139, 27);
            this.cCtrEffectLabel16.StartGradientColor = System.Drawing.Color.White;
            this.cCtrEffectLabel16.TabIndex = 296;
            this.cCtrEffectLabel16.Text = "NORMAL";
            this.cCtrEffectLabel16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cCtrEffectLabel16.Click += new System.EventHandler(this.ImageSelect);
            // 
            // cCtrEffectLabel17
            // 
            this.cCtrEffectLabel17.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.cCtrEffectLabel17.DirectionVertical = false;
            this.cCtrEffectLabel17.EndGradientColor = System.Drawing.Color.LightGray;
            this.cCtrEffectLabel17.Font = new System.Drawing.Font("Malgun Gothic", 8.25F);
            this.cCtrEffectLabel17.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.cCtrEffectLabel17.IsButtonStyle = true;
            this.cCtrEffectLabel17.IsNormalClose = false;
            this.cCtrEffectLabel17.Location = new System.Drawing.Point(136, 26);
            this.cCtrEffectLabel17.Name = "cCtrEffectLabel17";
            this.cCtrEffectLabel17.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.cCtrEffectLabel17.Size = new System.Drawing.Size(139, 27);
            this.cCtrEffectLabel17.StartGradientColor = System.Drawing.Color.White;
            this.cCtrEffectLabel17.TabIndex = 297;
            this.cCtrEffectLabel17.Text = "HIGH";
            this.cCtrEffectLabel17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cCtrEffectLabel17.Click += new System.EventHandler(this.ImageSelect);
            // 
            // cCtrEffectLabel18
            // 
            this.cCtrEffectLabel18.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.cCtrEffectLabel18.DirectionVertical = false;
            this.cCtrEffectLabel18.EndGradientColor = System.Drawing.Color.LightGray;
            this.cCtrEffectLabel18.Font = new System.Drawing.Font("Malgun Gothic", 8.25F);
            this.cCtrEffectLabel18.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.cCtrEffectLabel18.IsButtonStyle = true;
            this.cCtrEffectLabel18.IsNormalClose = false;
            this.cCtrEffectLabel18.Location = new System.Drawing.Point(275, 26);
            this.cCtrEffectLabel18.Name = "cCtrEffectLabel18";
            this.cCtrEffectLabel18.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.cCtrEffectLabel18.Size = new System.Drawing.Size(139, 27);
            this.cCtrEffectLabel18.StartGradientColor = System.Drawing.Color.White;
            this.cCtrEffectLabel18.TabIndex = 298;
            this.cCtrEffectLabel18.Text = "LOW";
            this.cCtrEffectLabel18.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cCtrEffectLabel18.Click += new System.EventHandler(this.ImageSelect);
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Malgun Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(-1, 78);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(442, 23);
            this.label4.TabIndex = 295;
            this.label4.Text = "Image Type: ";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbGrap
            // 
            this.lbGrap.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.lbGrap.DirectionVertical = false;
            this.lbGrap.EndGradientColor = System.Drawing.Color.LightGray;
            this.lbGrap.Font = new System.Drawing.Font("Malgun Gothic", 8.25F);
            this.lbGrap.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.lbGrap.IsButtonStyle = true;
            this.lbGrap.IsNormalClose = false;
            this.lbGrap.Location = new System.Drawing.Point(-1, 101);
            this.lbGrap.Name = "lbGrap";
            this.lbGrap.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lbGrap.Size = new System.Drawing.Size(139, 27);
            this.lbGrap.StartGradientColor = System.Drawing.Color.White;
            this.lbGrap.TabIndex = 279;
            this.lbGrap.Text = "WITH BACK LIGHT";
            this.lbGrap.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbGrap.Click += new System.EventHandler(this.ImageSelect);
            // 
            // cCtrEffectLabel1
            // 
            this.cCtrEffectLabel1.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.cCtrEffectLabel1.DirectionVertical = false;
            this.cCtrEffectLabel1.EndGradientColor = System.Drawing.Color.LightGray;
            this.cCtrEffectLabel1.Font = new System.Drawing.Font("Malgun Gothic", 8.25F);
            this.cCtrEffectLabel1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.cCtrEffectLabel1.IsButtonStyle = true;
            this.cCtrEffectLabel1.IsNormalClose = false;
            this.cCtrEffectLabel1.Location = new System.Drawing.Point(138, 101);
            this.cCtrEffectLabel1.Name = "cCtrEffectLabel1";
            this.cCtrEffectLabel1.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.cCtrEffectLabel1.Size = new System.Drawing.Size(139, 27);
            this.cCtrEffectLabel1.StartGradientColor = System.Drawing.Color.White;
            this.cCtrEffectLabel1.TabIndex = 280;
            this.cCtrEffectLabel1.Text = "REF";
            this.cCtrEffectLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cCtrEffectLabel1.Click += new System.EventHandler(this.ImageSelect);
            // 
            // cCtrEffectLabel2
            // 
            this.cCtrEffectLabel2.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.cCtrEffectLabel2.DirectionVertical = false;
            this.cCtrEffectLabel2.EndGradientColor = System.Drawing.Color.LightGray;
            this.cCtrEffectLabel2.Font = new System.Drawing.Font("Malgun Gothic", 8.25F);
            this.cCtrEffectLabel2.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.cCtrEffectLabel2.IsButtonStyle = true;
            this.cCtrEffectLabel2.IsNormalClose = false;
            this.cCtrEffectLabel2.Location = new System.Drawing.Point(277, 101);
            this.cCtrEffectLabel2.Name = "cCtrEffectLabel2";
            this.cCtrEffectLabel2.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.cCtrEffectLabel2.Size = new System.Drawing.Size(139, 27);
            this.cCtrEffectLabel2.StartGradientColor = System.Drawing.Color.White;
            this.cCtrEffectLabel2.TabIndex = 281;
            this.cCtrEffectLabel2.Text = "RGH";
            this.cCtrEffectLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cCtrEffectLabel2.Click += new System.EventHandler(this.ImageSelect);
            // 
            // cCtrEffectLabel3
            // 
            this.cCtrEffectLabel3.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.cCtrEffectLabel3.DirectionVertical = false;
            this.cCtrEffectLabel3.EndGradientColor = System.Drawing.Color.LightGray;
            this.cCtrEffectLabel3.Font = new System.Drawing.Font("Malgun Gothic", 8.25F);
            this.cCtrEffectLabel3.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.cCtrEffectLabel3.IsButtonStyle = true;
            this.cCtrEffectLabel3.IsNormalClose = false;
            this.cCtrEffectLabel3.Location = new System.Drawing.Point(972, 101);
            this.cCtrEffectLabel3.Name = "cCtrEffectLabel3";
            this.cCtrEffectLabel3.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.cCtrEffectLabel3.Size = new System.Drawing.Size(139, 27);
            this.cCtrEffectLabel3.StartGradientColor = System.Drawing.Color.White;
            this.cCtrEffectLabel3.TabIndex = 282;
            this.cCtrEffectLabel3.Text = "IN2";
            this.cCtrEffectLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cCtrEffectLabel3.Click += new System.EventHandler(this.ImageSelect);
            // 
            // cCtrEffectLabel4
            // 
            this.cCtrEffectLabel4.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.cCtrEffectLabel4.DirectionVertical = false;
            this.cCtrEffectLabel4.EndGradientColor = System.Drawing.Color.LightGray;
            this.cCtrEffectLabel4.Font = new System.Drawing.Font("Malgun Gothic", 8.25F);
            this.cCtrEffectLabel4.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.cCtrEffectLabel4.IsButtonStyle = true;
            this.cCtrEffectLabel4.IsNormalClose = false;
            this.cCtrEffectLabel4.Location = new System.Drawing.Point(833, 101);
            this.cCtrEffectLabel4.Name = "cCtrEffectLabel4";
            this.cCtrEffectLabel4.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.cCtrEffectLabel4.Size = new System.Drawing.Size(139, 27);
            this.cCtrEffectLabel4.StartGradientColor = System.Drawing.Color.White;
            this.cCtrEffectLabel4.TabIndex = 283;
            this.cCtrEffectLabel4.Text = "INV";
            this.cCtrEffectLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cCtrEffectLabel4.Click += new System.EventHandler(this.ImageSelect);
            // 
            // cCtrEffectLabel5
            // 
            this.cCtrEffectLabel5.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.cCtrEffectLabel5.DirectionVertical = false;
            this.cCtrEffectLabel5.EndGradientColor = System.Drawing.Color.LightGray;
            this.cCtrEffectLabel5.Font = new System.Drawing.Font("Malgun Gothic", 8.25F);
            this.cCtrEffectLabel5.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.cCtrEffectLabel5.IsButtonStyle = true;
            this.cCtrEffectLabel5.IsNormalClose = false;
            this.cCtrEffectLabel5.Location = new System.Drawing.Point(694, 101);
            this.cCtrEffectLabel5.Name = "cCtrEffectLabel5";
            this.cCtrEffectLabel5.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.cCtrEffectLabel5.Size = new System.Drawing.Size(139, 27);
            this.cCtrEffectLabel5.StartGradientColor = System.Drawing.Color.White;
            this.cCtrEffectLabel5.TabIndex = 284;
            this.cCtrEffectLabel5.Text = "INH";
            this.cCtrEffectLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cCtrEffectLabel5.Click += new System.EventHandler(this.ImageSelect);
            // 
            // cCtrEffectLabel6
            // 
            this.cCtrEffectLabel6.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.cCtrEffectLabel6.DirectionVertical = false;
            this.cCtrEffectLabel6.EndGradientColor = System.Drawing.Color.LightGray;
            this.cCtrEffectLabel6.Font = new System.Drawing.Font("Malgun Gothic", 8.25F);
            this.cCtrEffectLabel6.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.cCtrEffectLabel6.IsButtonStyle = true;
            this.cCtrEffectLabel6.IsNormalClose = false;
            this.cCtrEffectLabel6.Location = new System.Drawing.Point(555, 101);
            this.cCtrEffectLabel6.Name = "cCtrEffectLabel6";
            this.cCtrEffectLabel6.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.cCtrEffectLabel6.Size = new System.Drawing.Size(139, 27);
            this.cCtrEffectLabel6.StartGradientColor = System.Drawing.Color.White;
            this.cCtrEffectLabel6.TabIndex = 285;
            this.cCtrEffectLabel6.Text = "RG2";
            this.cCtrEffectLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cCtrEffectLabel6.Click += new System.EventHandler(this.ImageSelect);
            // 
            // cCtrEffectLabel7
            // 
            this.cCtrEffectLabel7.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.cCtrEffectLabel7.DirectionVertical = false;
            this.cCtrEffectLabel7.EndGradientColor = System.Drawing.Color.LightGray;
            this.cCtrEffectLabel7.Font = new System.Drawing.Font("Malgun Gothic", 8.25F);
            this.cCtrEffectLabel7.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.cCtrEffectLabel7.IsButtonStyle = true;
            this.cCtrEffectLabel7.IsNormalClose = false;
            this.cCtrEffectLabel7.Location = new System.Drawing.Point(416, 101);
            this.cCtrEffectLabel7.Name = "cCtrEffectLabel7";
            this.cCtrEffectLabel7.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.cCtrEffectLabel7.Size = new System.Drawing.Size(139, 27);
            this.cCtrEffectLabel7.StartGradientColor = System.Drawing.Color.White;
            this.cCtrEffectLabel7.TabIndex = 286;
            this.cCtrEffectLabel7.Text = "RGV";
            this.cCtrEffectLabel7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cCtrEffectLabel7.Click += new System.EventHandler(this.ImageSelect);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 500;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // cFrmHistoryInsp
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;

            this.ClientSize = new System.Drawing.Size(1727, 906);
            this.Controls.Add(this.pnImageSelect);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.displayVision3D);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lstInspResult);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbTimeSet30Days);
            this.Controls.Add(this.lbTimeSet7Days);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.lbTimeSetToday);
            this.Controls.Add(this.lstHistory);
            this.Controls.Add(this.dtEndTime);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.lbSerach);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.dtStartTime);
            this.MaximumSize = new System.Drawing.Size(1914, 906);
            this.Name = "cFrmHistoryInsp";
            this.pnImageSelect.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private Drv.Control.cCtrDateTime dtEndTime;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label lbSerach;
        private System.Windows.Forms.Label label6;
        private Drv.Control.cCtrDateTime dtStartTime;
        private System.Windows.Forms.ListView lstHistory;
        private System.Windows.Forms.Label lbTimeSet30Days;
        private System.Windows.Forms.Label lbTimeSet7Days;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label lbTimeSetToday;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListView lstInspResult;
        private System.Windows.Forms.Label label2;
        private ImageDisplayPlus.cCtrDisplayTrakerAndMask displayVision3D;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader TYPE;
        private System.Windows.Forms.ColumnHeader RESULT;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.Panel pnImageSelect;
        private System.Windows.Forms.Label label5;
        private Drv.Control.cCtrEffectLabel cCtrEffectLabel16;
        private Drv.Control.cCtrEffectLabel cCtrEffectLabel17;
        private Drv.Control.cCtrEffectLabel cCtrEffectLabel18;
        private System.Windows.Forms.Label label4;
        private Drv.Control.cCtrEffectLabel lbGrap;
        private Drv.Control.cCtrEffectLabel cCtrEffectLabel1;
        private Drv.Control.cCtrEffectLabel cCtrEffectLabel2;
        private Drv.Control.cCtrEffectLabel cCtrEffectLabel3;
        private Drv.Control.cCtrEffectLabel cCtrEffectLabel4;
        private Drv.Control.cCtrEffectLabel cCtrEffectLabel5;
        private Drv.Control.cCtrEffectLabel cCtrEffectLabel6;
        private Drv.Control.cCtrEffectLabel cCtrEffectLabel7;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.Label label7;
        private Drv.Control.cCtrEffectLabel cCtrEffectLabel19;
        private Drv.Control.cCtrEffectLabel cCtrEffectLabel20;
        private System.Windows.Forms.Timer timer1;
    }
}