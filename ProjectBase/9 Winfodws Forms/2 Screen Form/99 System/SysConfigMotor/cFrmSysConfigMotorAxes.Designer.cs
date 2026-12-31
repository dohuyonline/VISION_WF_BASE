namespace VisionBase
{
    partial class cFrmSysConfigMotorAxes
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
            this.dgAxes = new System.Windows.Forms.DataGridView();
            this.btnAxesSave = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnAxesReLoad = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnAxisRemove = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnAxisAdd = new Drv.Control.cCtrShadowLabel(this.components);
            this.colController = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colIndex = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.ColKey = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColMotorType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.ColEncoderType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.ColPulsePer1Rev = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            this.colController,
            this.colIndex,
            this.ColKey,
            this.ColMotorType,
            this.ColEncoderType,
            this.ColPulsePer1Rev});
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
            this.btnAxesReLoad.Location = new System.Drawing.Point(632, 797);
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
            // btnAxisRemove
            // 
            this.btnAxisRemove.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAxisRemove.Angle = 0F;
            this.btnAxisRemove.BackColor = System.Drawing.Color.Transparent;
            this.btnAxisRemove.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnAxisRemove.DrawGradient = false;
            this.btnAxisRemove.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnAxisRemove.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnAxisRemove.ForeColor = System.Drawing.Color.White;
            this.btnAxisRemove.Location = new System.Drawing.Point(750, 797);
            this.btnAxisRemove.Name = "btnAxisRemove";
            this.btnAxisRemove.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnAxisRemove.ShadowColor = System.Drawing.Color.DimGray;
            this.btnAxisRemove.Size = new System.Drawing.Size(79, 23);
            this.btnAxisRemove.StartColor = System.Drawing.Color.White;
            this.btnAxisRemove.TabIndex = 482;
            this.btnAxisRemove.Text = "Remove";
            this.btnAxisRemove.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAxisRemove.XOffset = 1F;
            this.btnAxisRemove.YOffset = 1F;
            this.btnAxisRemove.Click += new System.EventHandler(this.btnAxisRemove_Click);
            // 
            // btnAxisAdd
            // 
            this.btnAxisAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAxisAdd.Angle = 0F;
            this.btnAxisAdd.BackColor = System.Drawing.Color.Transparent;
            this.btnAxisAdd.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnAxisAdd.DrawGradient = false;
            this.btnAxisAdd.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnAxisAdd.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnAxisAdd.ForeColor = System.Drawing.Color.White;
            this.btnAxisAdd.Location = new System.Drawing.Point(702, 797);
            this.btnAxisAdd.Name = "btnAxisAdd";
            this.btnAxisAdd.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnAxisAdd.ShadowColor = System.Drawing.Color.DimGray;
            this.btnAxisAdd.Size = new System.Drawing.Size(48, 23);
            this.btnAxisAdd.StartColor = System.Drawing.Color.White;
            this.btnAxisAdd.TabIndex = 481;
            this.btnAxisAdd.Text = "Add";
            this.btnAxisAdd.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAxisAdd.XOffset = 1F;
            this.btnAxisAdd.YOffset = 1F;
            this.btnAxisAdd.Click += new System.EventHandler(this.btnAxisAdd_Click);
            // 
            // colController
            // 
            this.colController.HeaderText = "Controller";
            this.colController.Name = "colController";
            this.colController.Width = 120;
            // 
            // colIndex
            // 
            this.colIndex.HeaderText = "Index";
            this.colIndex.Name = "colIndex";
            this.colIndex.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colIndex.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.colIndex.Width = 60;
            // 
            // ColKey
            // 
            this.ColKey.HeaderText = "Key";
            this.ColKey.Name = "ColKey";
            this.ColKey.Width = 160;
            // 
            // ColMotorType
            // 
            this.ColMotorType.HeaderText = "Motor Type";
            this.ColMotorType.Name = "ColMotorType";
            this.ColMotorType.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColMotorType.Width = 180;
            // 
            // ColEncoderType
            // 
            this.ColEncoderType.HeaderText = "EncoderType";
            this.ColEncoderType.Name = "ColEncoderType";
            this.ColEncoderType.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColEncoderType.Width = 180;
            // 
            // ColPulsePer1Rev
            // 
            this.ColPulsePer1Rev.HeaderText = "Pulse / Rev";
            this.ColPulsePer1Rev.Name = "ColPulsePer1Rev";
            this.ColPulsePer1Rev.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColPulsePer1Rev.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // cFrmSysConfigMotorAxes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(894, 830);
            this.Controls.Add(this.btnAxesReLoad);
            this.Controls.Add(this.btnAxisRemove);
            this.Controls.Add(this.btnAxisAdd);
            this.Controls.Add(this.btnAxesSave);
            this.Controls.Add(this.dgAxes);
            this.MaximumSize = new System.Drawing.Size(894, 830);
            this.Name = "cFrmSysConfigMotorAxes";
            this.Load += new System.EventHandler(this.frmSysConfigMotorAxes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgAxes)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgAxes;
        private Drv.Control.cCtrShadowLabel btnAxesSave;
        private Drv.Control.cCtrShadowLabel btnAxesReLoad;
        private Drv.Control.cCtrShadowLabel btnAxisRemove;
        private Drv.Control.cCtrShadowLabel btnAxisAdd;
        private System.Windows.Forms.DataGridViewComboBoxColumn colController;
        private System.Windows.Forms.DataGridViewComboBoxColumn colIndex;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColKey;
        private System.Windows.Forms.DataGridViewComboBoxColumn ColMotorType;
        private System.Windows.Forms.DataGridViewComboBoxColumn ColEncoderType;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColPulsePer1Rev;
    }
}