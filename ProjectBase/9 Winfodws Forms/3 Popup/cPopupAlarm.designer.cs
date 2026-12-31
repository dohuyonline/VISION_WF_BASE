namespace VisionBase
{
    partial class cPopupAlarm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgAlarmList = new System.Windows.Forms.DataGridView();
            this.colRaiseTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAlarmID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAlarmCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAlarmType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAlarmText = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.timerAlarmCheck = new System.Windows.Forms.Timer(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnClose = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnReset = new Drv.Control.cCtrShadowLabel(this.components);
            this.picAlarmImage = new System.Windows.Forms.PictureBox();
            this.txtSolution = new System.Windows.Forms.TextBox();
            this.effectLabel12 = new Drv.Control.cCtrEffectLabel();
            this.lbtext = new Drv.Control.cCtrEffectLabel();
            this.effectLabel10 = new Drv.Control.cCtrEffectLabel();
            this.effectLabel7 = new Drv.Control.cCtrEffectLabel();
            this.lblAlarmType = new Drv.Control.cCtrEffectLabel();
            this.effectLabel3 = new Drv.Control.cCtrEffectLabel();
            this.lblAlarmCode = new Drv.Control.cCtrEffectLabel();
            this.lblAlarmID = new Drv.Control.cCtrEffectLabel();
            this.effectLabel6 = new Drv.Control.cCtrEffectLabel();
            this.lblRaiseTime = new Drv.Control.cCtrEffectLabel();
            this.effectLabel21 = new Drv.Control.cCtrEffectLabel();
            ((System.ComponentModel.ISupportInitialize)(this.dgAlarmList)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAlarmImage)).BeginInit();
            this.SuspendLayout();
            // 
            // pnPopupMain
            // 
            this.pnPopupMain.Location = new System.Drawing.Point(5, 5);
            this.pnPopupMain.Size = new System.Drawing.Size(862, 881);
            // 
            // dgAlarmList
            // 
            this.dgAlarmList.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.dgAlarmList.AllowUserToAddRows = false;
            this.dgAlarmList.AllowUserToDeleteRows = false;
            this.dgAlarmList.AllowUserToResizeColumns = false;
            this.dgAlarmList.AllowUserToResizeRows = false;
            this.dgAlarmList.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgAlarmList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgAlarmList.ColumnHeadersHeight = 25;
            this.dgAlarmList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgAlarmList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRaiseTime,
            this.colAlarmID,
            this.colAlarmCode,
            this.colAlarmType,
            this.colAlarmText});
            this.dgAlarmList.Location = new System.Drawing.Point(13, 22);
            this.dgAlarmList.MultiSelect = false;
            this.dgAlarmList.Name = "dgAlarmList";
            this.dgAlarmList.ReadOnly = true;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgAlarmList.RowHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgAlarmList.RowHeadersVisible = false;
            this.dgAlarmList.RowHeadersWidth = 15;
            this.dgAlarmList.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgAlarmList.RowTemplate.Height = 23;
            this.dgAlarmList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgAlarmList.Size = new System.Drawing.Size(843, 291);
            this.dgAlarmList.TabIndex = 3;
            this.dgAlarmList.SelectionChanged += new System.EventHandler(this.dgAlarmList_SelectionChanged);
            // 
            // colRaiseTime
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.colRaiseTime.DefaultCellStyle = dataGridViewCellStyle2;
            this.colRaiseTime.HeaderText = "Rising Time";
            this.colRaiseTime.MinimumWidth = 150;
            this.colRaiseTime.Name = "colRaiseTime";
            this.colRaiseTime.ReadOnly = true;
            this.colRaiseTime.Width = 150;
            // 
            // colAlarmID
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colAlarmID.DefaultCellStyle = dataGridViewCellStyle3;
            this.colAlarmID.HeaderText = "ID";
            this.colAlarmID.Name = "colAlarmID";
            this.colAlarmID.ReadOnly = true;
            this.colAlarmID.Width = 80;
            // 
            // colAlarmCode
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colAlarmCode.DefaultCellStyle = dataGridViewCellStyle4;
            this.colAlarmCode.HeaderText = "Level";
            this.colAlarmCode.Name = "colAlarmCode";
            this.colAlarmCode.ReadOnly = true;
            this.colAlarmCode.Width = 80;
            // 
            // colAlarmType
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colAlarmType.DefaultCellStyle = dataGridViewCellStyle5;
            this.colAlarmType.HeaderText = "Type";
            this.colAlarmType.Name = "colAlarmType";
            this.colAlarmType.ReadOnly = true;
            this.colAlarmType.Width = 80;
            // 
            // colAlarmText
            // 
            this.colAlarmText.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colAlarmText.DefaultCellStyle = dataGridViewCellStyle6;
            this.colAlarmText.HeaderText = "Text";
            this.colAlarmText.MinimumWidth = 370;
            this.colAlarmText.Name = "colAlarmText";
            this.colAlarmText.ReadOnly = true;
            // 
            // timerAlarmCheck
            // 
            this.timerAlarmCheck.Interval = 500;
            this.timerAlarmCheck.Tick += new System.EventHandler(this.timerAlarmCheck_Tick);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.panel1.Controls.Add(this.btnClose);
            this.panel1.Controls.Add(this.btnReset);
            this.panel1.Controls.Add(this.picAlarmImage);
            this.panel1.Controls.Add(this.txtSolution);
            this.panel1.Controls.Add(this.effectLabel12);
            this.panel1.Controls.Add(this.lbtext);
            this.panel1.Controls.Add(this.effectLabel10);
            this.panel1.Controls.Add(this.effectLabel7);
            this.panel1.Controls.Add(this.lblAlarmType);
            this.panel1.Controls.Add(this.effectLabel3);
            this.panel1.Controls.Add(this.lblAlarmCode);
            this.panel1.Controls.Add(this.lblAlarmID);
            this.panel1.Controls.Add(this.effectLabel6);
            this.panel1.Controls.Add(this.lblRaiseTime);
            this.panel1.Controls.Add(this.effectLabel21);
            this.panel1.Controls.Add(this.dgAlarmList);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(5, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(862, 881);
            this.panel1.TabIndex = 23;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Angle = 0F;
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Rectangle;
            this.btnClose.DrawGradient = false;
            this.btnClose.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnClose.Font = new System.Drawing.Font("맑은 고딕", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnClose.ForeColor = System.Drawing.Color.Snow;
            this.btnClose.Location = new System.Drawing.Point(770, 836);
            this.btnClose.Name = "btnClose";
            this.btnClose.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnClose.ShadowColor = System.Drawing.Color.DimGray;
            this.btnClose.Size = new System.Drawing.Size(76, 38);
            this.btnClose.StartColor = System.Drawing.Color.White;
            this.btnClose.TabIndex = 43;
            this.btnClose.Text = "Close";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClose.XOffset = 1F;
            this.btnClose.YOffset = 1F;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnReset
            // 
            this.btnReset.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReset.Angle = 0F;
            this.btnReset.BackColor = System.Drawing.Color.Transparent;
            this.btnReset.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Rectangle;
            this.btnReset.DrawGradient = false;
            this.btnReset.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnReset.Font = new System.Drawing.Font("맑은 고딕", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(692, 836);
            this.btnReset.Name = "btnReset";
            this.btnReset.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnReset.ShadowColor = System.Drawing.Color.DimGray;
            this.btnReset.Size = new System.Drawing.Size(78, 38);
            this.btnReset.StartColor = System.Drawing.Color.White;
            this.btnReset.TabIndex = 42;
            this.btnReset.Text = "Reset";
            this.btnReset.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnReset.XOffset = 1F;
            this.btnReset.YOffset = 1F;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // picAlarmImage
            // 
            this.picAlarmImage.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.picAlarmImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.picAlarmImage.Location = new System.Drawing.Point(20, 454);
            this.picAlarmImage.Name = "picAlarmImage";
            this.picAlarmImage.Size = new System.Drawing.Size(826, 377);
            this.picAlarmImage.TabIndex = 36;
            this.picAlarmImage.TabStop = false;
            // 
            // txtSolution
            // 
            this.txtSolution.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtSolution.Location = new System.Drawing.Point(146, 387);
            this.txtSolution.Multiline = true;
            this.txtSolution.Name = "txtSolution";
            this.txtSolution.ReadOnly = true;
            this.txtSolution.Size = new System.Drawing.Size(700, 61);
            this.txtSolution.TabIndex = 35;
            this.txtSolution.Text = " ";
            // 
            // effectLabel12
            // 
            this.effectLabel12.BorderStyle = System.Windows.Forms.Border3DStyle.Flat;
            this.effectLabel12.DirectionVertical = false;
            this.effectLabel12.EndGradientColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.effectLabel12.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.effectLabel12.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.effectLabel12.Location = new System.Drawing.Point(17, 387);
            this.effectLabel12.Name = "effectLabel12";
            this.effectLabel12.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.effectLabel12.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.effectLabel12.Size = new System.Drawing.Size(126, 61);
            this.effectLabel12.StartGradientColor = System.Drawing.Color.LightGray;
            this.effectLabel12.TabIndex = 34;
            this.effectLabel12.Text = "Solution";
            this.effectLabel12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbtext
            // 
            this.lbtext.BorderStyle = System.Windows.Forms.Border3DStyle.Flat;
            this.lbtext.DirectionVertical = false;
            this.lbtext.EndGradientColor = System.Drawing.Color.White;
            this.lbtext.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbtext.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.lbtext.Location = new System.Drawing.Point(146, 357);
            this.lbtext.Name = "lbtext";
            this.lbtext.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lbtext.Size = new System.Drawing.Size(700, 28);
            this.lbtext.StartGradientColor = System.Drawing.Color.White;
            this.lbtext.TabIndex = 33;
            this.lbtext.Text = " ";
            this.lbtext.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // effectLabel10
            // 
            this.effectLabel10.BorderStyle = System.Windows.Forms.Border3DStyle.Flat;
            this.effectLabel10.DirectionVertical = false;
            this.effectLabel10.EndGradientColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.effectLabel10.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.effectLabel10.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.effectLabel10.Location = new System.Drawing.Point(17, 357);
            this.effectLabel10.Name = "effectLabel10";
            this.effectLabel10.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.effectLabel10.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.effectLabel10.Size = new System.Drawing.Size(126, 28);
            this.effectLabel10.StartGradientColor = System.Drawing.Color.LightGray;
            this.effectLabel10.TabIndex = 32;
            this.effectLabel10.Text = "Alarm";
            this.effectLabel10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // effectLabel7
            // 
            this.effectLabel7.BorderStyle = System.Windows.Forms.Border3DStyle.Flat;
            this.effectLabel7.DirectionVertical = false;
            this.effectLabel7.EndGradientColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.effectLabel7.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.effectLabel7.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.effectLabel7.Location = new System.Drawing.Point(680, 326);
            this.effectLabel7.Name = "effectLabel7";
            this.effectLabel7.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.effectLabel7.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.effectLabel7.Size = new System.Drawing.Size(86, 28);
            this.effectLabel7.StartGradientColor = System.Drawing.Color.LightGray;
            this.effectLabel7.TabIndex = 31;
            this.effectLabel7.Text = "TYPE";
            this.effectLabel7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAlarmType
            // 
            this.lblAlarmType.BorderStyle = System.Windows.Forms.Border3DStyle.Flat;
            this.lblAlarmType.DirectionVertical = false;
            this.lblAlarmType.EndGradientColor = System.Drawing.Color.White;
            this.lblAlarmType.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblAlarmType.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.lblAlarmType.Location = new System.Drawing.Point(768, 326);
            this.lblAlarmType.Name = "lblAlarmType";
            this.lblAlarmType.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lblAlarmType.Size = new System.Drawing.Size(78, 28);
            this.lblAlarmType.StartGradientColor = System.Drawing.Color.White;
            this.lblAlarmType.TabIndex = 30;
            this.lblAlarmType.Text = "Machine  ";
            this.lblAlarmType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // effectLabel3
            // 
            this.effectLabel3.BorderStyle = System.Windows.Forms.Border3DStyle.Flat;
            this.effectLabel3.DirectionVertical = false;
            this.effectLabel3.EndGradientColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.effectLabel3.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.effectLabel3.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.effectLabel3.Location = new System.Drawing.Point(508, 326);
            this.effectLabel3.Name = "effectLabel3";
            this.effectLabel3.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.effectLabel3.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.effectLabel3.Size = new System.Drawing.Size(86, 28);
            this.effectLabel3.StartGradientColor = System.Drawing.Color.LightGray;
            this.effectLabel3.TabIndex = 29;
            this.effectLabel3.Text = "LEVEL";
            this.effectLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAlarmCode
            // 
            this.lblAlarmCode.BorderStyle = System.Windows.Forms.Border3DStyle.Flat;
            this.lblAlarmCode.DirectionVertical = false;
            this.lblAlarmCode.EndGradientColor = System.Drawing.Color.White;
            this.lblAlarmCode.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblAlarmCode.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.lblAlarmCode.Location = new System.Drawing.Point(596, 326);
            this.lblAlarmCode.Name = "lblAlarmCode";
            this.lblAlarmCode.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lblAlarmCode.Size = new System.Drawing.Size(78, 28);
            this.lblAlarmCode.StartGradientColor = System.Drawing.Color.White;
            this.lblAlarmCode.TabIndex = 28;
            this.lblAlarmCode.Text = "Middle";
            this.lblAlarmCode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAlarmID
            // 
            this.lblAlarmID.BorderStyle = System.Windows.Forms.Border3DStyle.Flat;
            this.lblAlarmID.DirectionVertical = false;
            this.lblAlarmID.EndGradientColor = System.Drawing.Color.White;
            this.lblAlarmID.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblAlarmID.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.lblAlarmID.Location = new System.Drawing.Point(424, 326);
            this.lblAlarmID.Name = "lblAlarmID";
            this.lblAlarmID.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lblAlarmID.Size = new System.Drawing.Size(78, 28);
            this.lblAlarmID.StartGradientColor = System.Drawing.Color.White;
            this.lblAlarmID.TabIndex = 27;
            this.lblAlarmID.Text = " 00000";
            this.lblAlarmID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // effectLabel6
            // 
            this.effectLabel6.BorderStyle = System.Windows.Forms.Border3DStyle.Flat;
            this.effectLabel6.DirectionVertical = false;
            this.effectLabel6.EndGradientColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.effectLabel6.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.effectLabel6.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.effectLabel6.Location = new System.Drawing.Point(336, 326);
            this.effectLabel6.Name = "effectLabel6";
            this.effectLabel6.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.effectLabel6.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.effectLabel6.Size = new System.Drawing.Size(86, 28);
            this.effectLabel6.StartGradientColor = System.Drawing.Color.LightGray;
            this.effectLabel6.TabIndex = 26;
            this.effectLabel6.Text = "ID";
            this.effectLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRaiseTime
            // 
            this.lblRaiseTime.BorderStyle = System.Windows.Forms.Border3DStyle.Flat;
            this.lblRaiseTime.DirectionVertical = false;
            this.lblRaiseTime.EndGradientColor = System.Drawing.Color.White;
            this.lblRaiseTime.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblRaiseTime.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.lblRaiseTime.Location = new System.Drawing.Point(146, 326);
            this.lblRaiseTime.Name = "lblRaiseTime";
            this.lblRaiseTime.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lblRaiseTime.Size = new System.Drawing.Size(183, 28);
            this.lblRaiseTime.StartGradientColor = System.Drawing.Color.White;
            this.lblRaiseTime.TabIndex = 25;
            this.lblRaiseTime.Text = "yyyy-mm-dd HH:mm:ss:ff";
            this.lblRaiseTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // effectLabel21
            // 
            this.effectLabel21.BorderStyle = System.Windows.Forms.Border3DStyle.Flat;
            this.effectLabel21.DirectionVertical = false;
            this.effectLabel21.EndGradientColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.effectLabel21.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.effectLabel21.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.effectLabel21.Location = new System.Drawing.Point(17, 326);
            this.effectLabel21.Name = "effectLabel21";
            this.effectLabel21.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.effectLabel21.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.effectLabel21.Size = new System.Drawing.Size(126, 28);
            this.effectLabel21.StartGradientColor = System.Drawing.Color.LightGray;
            this.effectLabel21.TabIndex = 24;
            this.effectLabel21.Text = "Time";
            this.effectLabel21.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cPopupAlarm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkRed;
            this.ClientSize = new System.Drawing.Size(874, 891);
            this.Controls.Add(this.panel1);
            this.Name = "cPopupAlarm";
            this.Padding = new System.Windows.Forms.Padding(5);
            this.TopMost = true;
            this.Load += new System.EventHandler(this.PopupAlarm_Load);
            this.Shown += new System.EventHandler(this.PopupAlarm_Shown);
            this.Controls.SetChildIndex(this.pnPopupMain, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.dgAlarmList)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAlarmImage)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        protected internal System.Windows.Forms.DataGridView dgAlarmList;
        private System.Windows.Forms.Timer timerAlarmCheck;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRaiseTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAlarmID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAlarmCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAlarmType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAlarmText;
        private System.Windows.Forms.PictureBox picAlarmImage;
        private System.Windows.Forms.TextBox txtSolution;
        private Drv.Control.cCtrEffectLabel effectLabel12;
        private Drv.Control.cCtrEffectLabel lbtext;
        private Drv.Control.cCtrEffectLabel effectLabel10;
        private Drv.Control.cCtrEffectLabel effectLabel7;
        private Drv.Control.cCtrEffectLabel lblAlarmType;
        private Drv.Control.cCtrEffectLabel effectLabel3;
        private Drv.Control.cCtrEffectLabel lblAlarmCode;
        private Drv.Control.cCtrEffectLabel lblAlarmID;
        private Drv.Control.cCtrEffectLabel effectLabel6;
        private Drv.Control.cCtrEffectLabel lblRaiseTime;
        private Drv.Control.cCtrEffectLabel effectLabel21;
        private Drv.Control.cCtrShadowLabel btnClose;
        private Drv.Control.cCtrShadowLabel btnReset;
    }
}