namespace VisionBase
{
    partial class cFrmHistoryAlarm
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
            this.listViewLog = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label6 = new System.Windows.Forms.Label();
            this.lbSerach = new System.Windows.Forms.Label();
            this.lstRanking = new System.Windows.Forms.ListView();
            this.columnHeader9 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader10 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader11 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader12 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader13 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label10 = new System.Windows.Forms.Label();
            this.lbTimeSetToday = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.lbTimeSetThisWeek = new System.Windows.Forms.Label();
            this.lbTimeSetThisMonth = new System.Windows.Forms.Label();
            this.lbTimeSetThisYear = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.dtStartTime = new Drv.Control.cCtrDateTime();
            this.dtEndTime = new Drv.Control.cCtrDateTime();
            this.label1 = new System.Windows.Forms.Label();
            this.lbTimeSet30Days = new System.Windows.Forms.Label();
            this.lbTimeSet7Days = new System.Windows.Forms.Label();
            this.btnViewSerious = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnViewAll = new System.Windows.Forms.Label();
            this.btnViewLight = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // listViewLog
            // 
            this.listViewLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listViewLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.listViewLog.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listViewLog.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5});
            this.listViewLog.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.listViewLog.ForeColor = System.Drawing.Color.Black;
            this.listViewLog.FullRowSelect = true;
            this.listViewLog.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listViewLog.HideSelection = false;
            this.listViewLog.Location = new System.Drawing.Point(12, 380);
            this.listViewLog.MultiSelect = false;
            this.listViewLog.Name = "listViewLog";
            this.listViewLog.Size = new System.Drawing.Size(1689, 458);
            this.listViewLog.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.listViewLog.TabIndex = 154;
            this.listViewLog.UseCompatibleStateImageBehavior = false;
            this.listViewLog.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Time";
            this.columnHeader1.Width = 150;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "State";
            this.columnHeader2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader2.Width = 70;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Level";
            this.columnHeader3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader3.Width = 55;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Number";
            this.columnHeader4.Width = 70;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Text";
            this.columnHeader5.Width = 690;
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(868, 17);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(22, 23);
            this.label6.TabIndex = 177;
            this.label6.Text = "~";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbSerach
            // 
            this.lbSerach.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbSerach.BackColor = System.Drawing.Color.Transparent;
            this.lbSerach.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbSerach.ForeColor = System.Drawing.Color.White;
            this.lbSerach.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lbSerach.Location = new System.Drawing.Point(1614, 17);
            this.lbSerach.Name = "lbSerach";
            this.lbSerach.Size = new System.Drawing.Size(82, 23);
            this.lbSerach.TabIndex = 178;
            this.lbSerach.Text = "Search";
            this.lbSerach.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbSerach.Click += new System.EventHandler(this.lbSerach_Click);
            // 
            // lstRanking
            // 
            this.lstRanking.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstRanking.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.lstRanking.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstRanking.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader9,
            this.columnHeader10,
            this.columnHeader11,
            this.columnHeader12,
            this.columnHeader13});
            this.lstRanking.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lstRanking.ForeColor = System.Drawing.Color.Black;
            this.lstRanking.FullRowSelect = true;
            this.lstRanking.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lstRanking.HideSelection = false;
            this.lstRanking.Location = new System.Drawing.Point(12, 78);
            this.lstRanking.Name = "lstRanking";
            this.lstRanking.Size = new System.Drawing.Size(1689, 248);
            this.lstRanking.TabIndex = 179;
            this.lstRanking.UseCompatibleStateImageBehavior = false;
            this.lstRanking.View = System.Windows.Forms.View.Details;
            this.lstRanking.SelectedIndexChanged += new System.EventHandler(this.lstRanking_SelectedIndexChanged);
            this.lstRanking.MouseDown += new System.Windows.Forms.MouseEventHandler(this.lstRanking_MouseDown);
            this.lstRanking.MouseUp += new System.Windows.Forms.MouseEventHandler(this.lstRanking_MouseUp);
            // 
            // columnHeader9
            // 
            this.columnHeader9.Text = "Ranking";
            this.columnHeader9.Width = 65;
            // 
            // columnHeader10
            // 
            this.columnHeader10.Text = "Counting";
            this.columnHeader10.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader10.Width = 70;
            // 
            // columnHeader11
            // 
            this.columnHeader11.Text = "Level";
            this.columnHeader11.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader11.Width = 55;
            // 
            // columnHeader12
            // 
            this.columnHeader12.Text = "Number";
            this.columnHeader12.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader12.Width = 70;
            // 
            // columnHeader13
            // 
            this.columnHeader13.Text = "Text";
            this.columnHeader13.Width = 776;
            // 
            // label10
            // 
            this.label10.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(22, 354);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(123, 23);
            this.label10.TabIndex = 181;
            this.label10.Text = "Alarm History";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbTimeSetToday
            // 
            this.lbTimeSetToday.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbTimeSetToday.BackColor = System.Drawing.Color.Transparent;
            this.lbTimeSetToday.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbTimeSetToday.ForeColor = System.Drawing.Color.White;
            this.lbTimeSetToday.Location = new System.Drawing.Point(1170, 17);
            this.lbTimeSetToday.Name = "lbTimeSetToday";
            this.lbTimeSetToday.Size = new System.Drawing.Size(57, 23);
            this.lbTimeSetToday.TabIndex = 182;
            this.lbTimeSetToday.Text = "Today";
            this.lbTimeSetToday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbTimeSetToday.Click += new System.EventHandler(this.TimeSetClickEvents);
            // 
            // label16
            // 
            this.label16.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label16.ForeColor = System.Drawing.Color.Goldenrod;
            this.label16.Location = new System.Drawing.Point(601, 17);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(51, 23);
            this.label16.TabIndex = 187;
            this.label16.Text = "Time: ";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbTimeSetThisWeek
            // 
            this.lbTimeSetThisWeek.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbTimeSetThisWeek.BackColor = System.Drawing.Color.Transparent;
            this.lbTimeSetThisWeek.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbTimeSetThisWeek.ForeColor = System.Drawing.Color.Silver;
            this.lbTimeSetThisWeek.Location = new System.Drawing.Point(1360, 17);
            this.lbTimeSetThisWeek.Name = "lbTimeSetThisWeek";
            this.lbTimeSetThisWeek.Size = new System.Drawing.Size(89, 23);
            this.lbTimeSetThisWeek.TabIndex = 188;
            this.lbTimeSetThisWeek.Text = "This Week";
            this.lbTimeSetThisWeek.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbTimeSetThisWeek.Click += new System.EventHandler(this.TimeSetClickEvents);
            // 
            // lbTimeSetThisMonth
            // 
            this.lbTimeSetThisMonth.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbTimeSetThisMonth.BackColor = System.Drawing.Color.Transparent;
            this.lbTimeSetThisMonth.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbTimeSetThisMonth.ForeColor = System.Drawing.Color.Silver;
            this.lbTimeSetThisMonth.Location = new System.Drawing.Point(1449, 17);
            this.lbTimeSetThisMonth.Name = "lbTimeSetThisMonth";
            this.lbTimeSetThisMonth.Size = new System.Drawing.Size(97, 23);
            this.lbTimeSetThisMonth.TabIndex = 189;
            this.lbTimeSetThisMonth.Text = "This Month";
            this.lbTimeSetThisMonth.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbTimeSetThisMonth.Click += new System.EventHandler(this.TimeSetClickEvents);
            // 
            // lbTimeSetThisYear
            // 
            this.lbTimeSetThisYear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbTimeSetThisYear.BackColor = System.Drawing.Color.Transparent;
            this.lbTimeSetThisYear.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbTimeSetThisYear.ForeColor = System.Drawing.Color.Silver;
            this.lbTimeSetThisYear.Location = new System.Drawing.Point(1546, 17);
            this.lbTimeSetThisYear.Name = "lbTimeSetThisYear";
            this.lbTimeSetThisYear.Size = new System.Drawing.Size(80, 23);
            this.lbTimeSetThisYear.TabIndex = 190;
            this.lbTimeSetThisYear.Text = "This Year";
            this.lbTimeSetThisYear.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbTimeSetThisYear.Click += new System.EventHandler(this.TimeSetClickEvents);
            // 
            // label20
            // 
            this.label20.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label20.BackColor = System.Drawing.Color.Transparent;
            this.label20.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label20.ForeColor = System.Drawing.Color.Goldenrod;
            this.label20.Location = new System.Drawing.Point(1131, 17);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(39, 23);
            this.label20.TabIndex = 191;
            this.label20.Text = "Set: ";
            this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtStartTime
            // 
            this.dtStartTime.BackColor = System.Drawing.Color.Transparent;
            this.dtStartTime.Font = new System.Drawing.Font("굴림", 9F);
            this.dtStartTime.Location = new System.Drawing.Point(658, 17);
            this.dtStartTime.Name = "dtStartTime";
            this.dtStartTime.Size = new System.Drawing.Size(203, 23);
            this.dtStartTime.TabIndex = 193;
            this.dtStartTime.TimeValue = new System.DateTime(2018, 3, 19, 11, 9, 26, 156);
            // 
            // dtEndTime
            // 
            this.dtEndTime.BackColor = System.Drawing.Color.Transparent;
            this.dtEndTime.Location = new System.Drawing.Point(883, 17);
            this.dtEndTime.Name = "dtEndTime";
            this.dtEndTime.Size = new System.Drawing.Size(203, 23);
            this.dtEndTime.TabIndex = 194;
            this.dtEndTime.TimeValue = new System.DateTime(2018, 3, 19, 11, 9, 26, 156);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(22, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 23);
            this.label1.TabIndex = 195;
            this.label1.Text = "Alarm Ranking";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbTimeSet30Days
            // 
            this.lbTimeSet30Days.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbTimeSet30Days.BackColor = System.Drawing.Color.Transparent;
            this.lbTimeSet30Days.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbTimeSet30Days.ForeColor = System.Drawing.Color.Silver;
            this.lbTimeSet30Days.Location = new System.Drawing.Point(1289, 17);
            this.lbTimeSet30Days.Name = "lbTimeSet30Days";
            this.lbTimeSet30Days.Size = new System.Drawing.Size(71, 23);
            this.lbTimeSet30Days.TabIndex = 198;
            this.lbTimeSet30Days.Text = "30 Days";
            this.lbTimeSet30Days.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbTimeSet30Days.Click += new System.EventHandler(this.TimeSetClickEvents);
            // 
            // lbTimeSet7Days
            // 
            this.lbTimeSet7Days.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbTimeSet7Days.BackColor = System.Drawing.Color.Transparent;
            this.lbTimeSet7Days.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbTimeSet7Days.ForeColor = System.Drawing.Color.Silver;
            this.lbTimeSet7Days.Location = new System.Drawing.Point(1227, 17);
            this.lbTimeSet7Days.Name = "lbTimeSet7Days";
            this.lbTimeSet7Days.Size = new System.Drawing.Size(62, 23);
            this.lbTimeSet7Days.TabIndex = 197;
            this.lbTimeSet7Days.Text = "7 Days";
            this.lbTimeSet7Days.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbTimeSet7Days.Click += new System.EventHandler(this.TimeSetClickEvents);
            // 
            // btnViewSerious
            // 
            this.btnViewSerious.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewSerious.BackColor = System.Drawing.Color.Transparent;
            this.btnViewSerious.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnViewSerious.ForeColor = System.Drawing.Color.Silver;
            this.btnViewSerious.Location = new System.Drawing.Point(458, 17);
            this.btnViewSerious.Name = "btnViewSerious";
            this.btnViewSerious.Size = new System.Drawing.Size(72, 23);
            this.btnViewSerious.TabIndex = 243;
            this.btnViewSerious.Text = "Serious";
            this.btnViewSerious.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnViewSerious.Click += new System.EventHandler(this.btnViewAll_Click);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.ForeColor = System.Drawing.Color.Goldenrod;
            this.label2.Location = new System.Drawing.Point(365, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 23);
            this.label2.TabIndex = 242;
            this.label2.Text = "Type: ";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnViewAll
            // 
            this.btnViewAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewAll.BackColor = System.Drawing.Color.Transparent;
            this.btnViewAll.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnViewAll.ForeColor = System.Drawing.Color.White;
            this.btnViewAll.Location = new System.Drawing.Point(421, 17);
            this.btnViewAll.Name = "btnViewAll";
            this.btnViewAll.Size = new System.Drawing.Size(37, 23);
            this.btnViewAll.TabIndex = 241;
            this.btnViewAll.Text = "All";
            this.btnViewAll.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnViewAll.Click += new System.EventHandler(this.btnViewAll_Click);
            // 
            // btnViewLight
            // 
            this.btnViewLight.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewLight.BackColor = System.Drawing.Color.Transparent;
            this.btnViewLight.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnViewLight.ForeColor = System.Drawing.Color.Silver;
            this.btnViewLight.Location = new System.Drawing.Point(530, 17);
            this.btnViewLight.Name = "btnViewLight";
            this.btnViewLight.Size = new System.Drawing.Size(57, 23);
            this.btnViewLight.TabIndex = 244;
            this.btnViewLight.Text = "Light";
            this.btnViewLight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnViewLight.Click += new System.EventHandler(this.btnViewAll_Click);
            // 
            // cFrmHistoryAlarm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;

            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1714, 886);
            this.ControlBox = false;
            this.Controls.Add(this.btnViewLight);
            this.Controls.Add(this.btnViewSerious);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnViewAll);
            this.Controls.Add(this.lbTimeSet30Days);
            this.Controls.Add(this.lbTimeSet7Days);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtEndTime);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.lbTimeSetThisYear);
            this.Controls.Add(this.lbTimeSetThisMonth);
            this.Controls.Add(this.lbTimeSetThisWeek);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.lbTimeSetToday);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.lstRanking);
            this.Controls.Add(this.lbSerach);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.listViewLog);
            this.Controls.Add(this.dtStartTime);
            this.ForeColor = System.Drawing.Color.Goldenrod;
            this.MinimumSize = new System.Drawing.Size(1705, 886);
            this.Name = "cFrmHistoryAlarm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView listViewLog;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lbSerach;
        private System.Windows.Forms.ListView lstRanking;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lbTimeSetToday;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label lbTimeSetThisWeek;
        private System.Windows.Forms.Label lbTimeSetThisMonth;
        private System.Windows.Forms.Label lbTimeSetThisYear;
        private System.Windows.Forms.Label label20;
        private Drv.Control.cCtrDateTime dtStartTime;
        private Drv.Control.cCtrDateTime dtEndTime;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ColumnHeader columnHeader9;
        private System.Windows.Forms.ColumnHeader columnHeader10;
        private System.Windows.Forms.ColumnHeader columnHeader11;
        private System.Windows.Forms.ColumnHeader columnHeader12;
        private System.Windows.Forms.ColumnHeader columnHeader13;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.Label lbTimeSet30Days;
        private System.Windows.Forms.Label lbTimeSet7Days;
        private System.Windows.Forms.Label btnViewSerious;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label btnViewAll;
        private System.Windows.Forms.Label btnViewLight;
    }
}