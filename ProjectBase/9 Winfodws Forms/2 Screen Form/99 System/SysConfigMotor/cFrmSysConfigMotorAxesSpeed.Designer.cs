namespace VisionBase
{
    partial class cFrmSysConfigMotorAxesSpeed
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgAxes = new System.Windows.Forms.DataGridView();
            this.ColKey = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColPulsePer1Rev = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColmmPer1Rev = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnAxesSave = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnAxesReLoad = new Drv.Control.cCtrShadowLabel(this.components);
            this.ctrShadowLabel1 = new Drv.Control.cCtrShadowLabel(this.components);
            this.cmbBoard = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgAxes)).BeginInit();
            this.SuspendLayout();
            // 
            // dgAxes
            // 
            this.dgAxes.AllowUserToAddRows = false;
            this.dgAxes.AllowUserToDeleteRows = false;
            this.dgAxes.AllowUserToResizeColumns = false;
            this.dgAxes.AllowUserToResizeRows = false;
            this.dgAxes.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.dgAxes.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgAxes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgAxes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgAxes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColKey,
            this.ColPulsePer1Rev,
            this.ColmmPer1Rev,
            this.Column1,
            this.Column2,
            this.Column3});
            this.dgAxes.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgAxes.GridColor = System.Drawing.Color.Gainsboro;
            this.dgAxes.Location = new System.Drawing.Point(10, 10);
            this.dgAxes.Name = "dgAxes";
            this.dgAxes.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgAxes.RowHeadersVisible = false;
            this.dgAxes.RowTemplate.Height = 23;
            this.dgAxes.Size = new System.Drawing.Size(874, 784);
            this.dgAxes.TabIndex = 1;
            // 
            // ColKey
            // 
            this.ColKey.HeaderText = "Key";
            this.ColKey.Name = "ColKey";
            this.ColKey.ReadOnly = true;
            this.ColKey.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColKey.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ColKey.Width = 160;
            // 
            // ColPulsePer1Rev
            // 
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.ColPulsePer1Rev.DefaultCellStyle = dataGridViewCellStyle8;
            this.ColPulsePer1Rev.HeaderText = "Max Velocity (mm/s)";
            this.ColPulsePer1Rev.Name = "ColPulsePer1Rev";
            this.ColPulsePer1Rev.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColPulsePer1Rev.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColmmPer1Rev
            // 
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.ColmmPer1Rev.DefaultCellStyle = dataGridViewCellStyle9;
            this.ColmmPer1Rev.HeaderText = "Max Acceleration (mm/s^2)";
            this.ColmmPer1Rev.Name = "ColmmPer1Rev";
            this.ColmmPer1Rev.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColmmPer1Rev.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ColmmPer1Rev.Width = 130;
            // 
            // Column1
            // 
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Column1.DefaultCellStyle = dataGridViewCellStyle10;
            this.Column1.HeaderText = "Max Deceleration (mm/s^2)";
            this.Column1.Name = "Column1";
            this.Column1.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column1.Width = 140;
            // 
            // Column2
            // 
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Column2.DefaultCellStyle = dataGridViewCellStyle11;
            this.Column2.HeaderText = "Max Jerk (mm/s^2)";
            this.Column2.Name = "Column2";
            this.Column2.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column2.Width = 150;
            // 
            // Column3
            // 
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Column3.DefaultCellStyle = dataGridViewCellStyle12;
            this.Column3.HeaderText = "Max Kill Deceleration (mm/s^2)";
            this.Column3.Name = "Column3";
            this.Column3.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column3.Width = 150;
            // 
            // btnAxesSave
            // 
            this.btnAxesSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAxesSave.Angle = 0F;
            this.btnAxesSave.BackColor = System.Drawing.Color.Transparent;
            this.btnAxesSave.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnAxesSave.DrawGradient = false;
            this.btnAxesSave.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnAxesSave.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnAxesSave.ForeColor = System.Drawing.Color.White;
            this.btnAxesSave.Location = new System.Drawing.Point(829, 797);
            this.btnAxesSave.Name = "btnAxesSave";
            this.btnAxesSave.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnAxesSave.ShadowColor = System.Drawing.Color.DimGray;
            this.btnAxesSave.Size = new System.Drawing.Size(52, 23);
            this.btnAxesSave.StartColor = System.Drawing.Color.White;
            this.btnAxesSave.TabIndex = 477;
            this.btnAxesSave.Text = "Save";
            this.btnAxesSave.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAxesSave.XOffset = 1F;
            this.btnAxesSave.YOffset = 1F;
            this.btnAxesSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnAxesReLoad
            // 
            this.btnAxesReLoad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAxesReLoad.Angle = 0F;
            this.btnAxesReLoad.BackColor = System.Drawing.Color.Transparent;
            this.btnAxesReLoad.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnAxesReLoad.DrawGradient = false;
            this.btnAxesReLoad.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnAxesReLoad.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnAxesReLoad.ForeColor = System.Drawing.Color.White;
            this.btnAxesReLoad.Location = new System.Drawing.Point(753, 797);
            this.btnAxesReLoad.Name = "btnAxesReLoad";
            this.btnAxesReLoad.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnAxesReLoad.ShadowColor = System.Drawing.Color.DimGray;
            this.btnAxesReLoad.Size = new System.Drawing.Size(70, 23);
            this.btnAxesReLoad.StartColor = System.Drawing.Color.White;
            this.btnAxesReLoad.TabIndex = 483;
            this.btnAxesReLoad.Text = "Reload";
            this.btnAxesReLoad.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAxesReLoad.XOffset = 1F;
            this.btnAxesReLoad.YOffset = 1F;
            this.btnAxesReLoad.Click += new System.EventHandler(this.btnAxesReLoad_Click);
            // 
            // ctrShadowLabel1
            // 
            this.ctrShadowLabel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ctrShadowLabel1.Angle = 0F;
            this.ctrShadowLabel1.BackColor = System.Drawing.Color.Transparent;
            this.ctrShadowLabel1.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.ctrShadowLabel1.DrawGradient = false;
            this.ctrShadowLabel1.EndColor = System.Drawing.Color.LightSkyBlue;
            this.ctrShadowLabel1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ctrShadowLabel1.ForeColor = System.Drawing.Color.White;
            this.ctrShadowLabel1.Location = new System.Drawing.Point(13, 801);
            this.ctrShadowLabel1.Name = "ctrShadowLabel1";
            this.ctrShadowLabel1.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.ctrShadowLabel1.ShadowColor = System.Drawing.Color.DimGray;
            this.ctrShadowLabel1.Size = new System.Drawing.Size(64, 23);
            this.ctrShadowLabel1.StartColor = System.Drawing.Color.White;
            this.ctrShadowLabel1.TabIndex = 485;
            this.ctrShadowLabel1.Text = "Board";
            this.ctrShadowLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ctrShadowLabel1.XOffset = 1F;
            this.ctrShadowLabel1.YOffset = 1F;
            // 
            // cmbBoard
            // 
            this.cmbBoard.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cmbBoard.FormattingEnabled = true;
            this.cmbBoard.Location = new System.Drawing.Point(79, 798);
            this.cmbBoard.Name = "cmbBoard";
            this.cmbBoard.Size = new System.Drawing.Size(164, 28);
            this.cmbBoard.TabIndex = 484;
            this.cmbBoard.SelectedIndexChanged += new System.EventHandler(this.cmbBoard_SelectedIndexChanged);
            // 
            // cFrmSysConfigMotorAxesSpeed
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(894, 830);
            this.Controls.Add(this.ctrShadowLabel1);
            this.Controls.Add(this.cmbBoard);
            this.Controls.Add(this.btnAxesReLoad);
            this.Controls.Add(this.btnAxesSave);
            this.Controls.Add(this.dgAxes);
            this.MaximumSize = new System.Drawing.Size(894, 830);
            this.Name = "cFrmSysConfigMotorAxesSpeed";
            this.Load += new System.EventHandler(this.frmSysConfigMotorAxes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgAxes)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgAxes;
        private Drv.Control.cCtrShadowLabel btnAxesSave;
        private Drv.Control.cCtrShadowLabel btnAxesReLoad;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColKey;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColPulsePer1Rev;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColmmPer1Rev;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private Drv.Control.cCtrShadowLabel ctrShadowLabel1;
        private System.Windows.Forms.ComboBox cmbBoard;
    }
}