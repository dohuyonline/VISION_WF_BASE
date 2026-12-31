namespace VisionBase
{
    partial class cFrmSysConfigMotorAxesHome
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgAxes = new System.Windows.Forms.DataGridView();
            this.btnAxesSave = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnAxesReLoad = new Drv.Control.cCtrShadowLabel(this.components);
            this.ColKey = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.HomeSearchSpeed = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgAxes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgAxes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgAxes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColKey,
            this.Column5,
            this.Column7,
            this.HomeSearchSpeed,
            this.Column4,
            this.Column6,
            this.Column9});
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
            // ColKey
            // 
            this.ColKey.HeaderText = "Key";
            this.ColKey.Name = "ColKey";
            this.ColKey.ReadOnly = true;
            this.ColKey.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColKey.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ColKey.Width = 160;
            // 
            // Column5
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Column5.DefaultCellStyle = dataGridViewCellStyle2;
            this.Column5.HeaderText = "Home Method";
            this.Column5.Name = "Column5";
            this.Column5.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // Column7
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Column7.DefaultCellStyle = dataGridViewCellStyle3;
            this.Column7.HeaderText = "Home Direction";
            this.Column7.Name = "Column7";
            this.Column7.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // HomeSearchSpeed
            // 
            this.HomeSearchSpeed.HeaderText = "SearchSpeed(mm/s)";
            this.HomeSearchSpeed.Name = "HomeSearchSpeed";
            this.HomeSearchSpeed.Width = 130;
            // 
            // Column4
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Column4.DefaultCellStyle = dataGridViewCellStyle4;
            this.Column4.HeaderText = "Home Speed (mm/s)";
            this.Column4.Name = "Column4";
            this.Column4.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column4.Width = 130;
            // 
            // Column6
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Column6.DefaultCellStyle = dataGridViewCellStyle5;
            this.Column6.HeaderText = "HomeOffset (mm)";
            this.Column6.Name = "Column6";
            this.Column6.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column6.Width = 130;
            // 
            // Column9
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Column9.DefaultCellStyle = dataGridViewCellStyle6;
            this.Column9.HeaderText = "Home Timeout (ms)";
            this.Column9.Name = "Column9";
            this.Column9.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column9.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column9.Width = 130;
            // 
            // cFrmSysConfigMotorAxesHome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(894, 830);
            this.Controls.Add(this.btnAxesReLoad);
            this.Controls.Add(this.btnAxesSave);
            this.Controls.Add(this.dgAxes);
            this.MaximumSize = new System.Drawing.Size(894, 830);
            this.Name = "cFrmSysConfigMotorAxesHome";
            this.Load += new System.EventHandler(this.frmSysConfigMotorAxes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgAxes)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgAxes;
        private Drv.Control.cCtrShadowLabel btnAxesSave;
        private Drv.Control.cCtrShadowLabel btnAxesReLoad;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColKey;
        private System.Windows.Forms.DataGridViewComboBoxColumn Column5;
        private System.Windows.Forms.DataGridViewComboBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn HomeSearchSpeed;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
    }
}