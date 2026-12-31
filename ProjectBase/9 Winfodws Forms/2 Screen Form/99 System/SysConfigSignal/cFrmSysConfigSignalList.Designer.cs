namespace VisionBase
{
    partial class cFrmSysConfigSignalList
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
            this.dgSignal = new System.Windows.Forms.DataGridView();
            this.colGroup = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColAddressName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColKey = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColText = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColShow = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ColEnable = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ColRevers = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ColTimeOut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnReload = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnSave = new Drv.Control.cCtrShadowLabel(this.components);
            this.cmbBoard = new System.Windows.Forms.ComboBox();
            this.ctrShadowLabel1 = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnExport = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnImport = new Drv.Control.cCtrShadowLabel(this.components);
            this.prgBar = new System.Windows.Forms.ProgressBar();
            ((System.ComponentModel.ISupportInitialize)(this.dgSignal)).BeginInit();
            this.SuspendLayout();
            // 
            // dgSignal
            // 
            this.dgSignal.AllowUserToAddRows = false;
            this.dgSignal.AllowUserToDeleteRows = false;
            this.dgSignal.AllowUserToOrderColumns = true;
            this.dgSignal.AllowUserToResizeColumns = false;
            this.dgSignal.AllowUserToResizeRows = false;
            this.dgSignal.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.dgSignal.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgSignal.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgSignal.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgSignal.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colGroup,
            this.colAddress,
            this.ColAddressName,
            this.ColKey,
            this.ColText,
            this.ColShow,
            this.ColEnable,
            this.ColRevers,
            this.ColTimeOut});
            this.dgSignal.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgSignal.GridColor = System.Drawing.Color.Gainsboro;
            this.dgSignal.Location = new System.Drawing.Point(10, 10);
            this.dgSignal.MultiSelect = false;
            this.dgSignal.Name = "dgSignal";
            this.dgSignal.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgSignal.RowHeadersVisible = false;
            this.dgSignal.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgSignal.RowTemplate.Height = 23;
            this.dgSignal.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgSignal.Size = new System.Drawing.Size(874, 780);
            this.dgSignal.TabIndex = 0;
            this.dgSignal.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgSignal_DataError);
            // 
            // colGroup
            // 
            this.colGroup.HeaderText = "Group";
            this.colGroup.Name = "colGroup";
            this.colGroup.ReadOnly = true;
            // 
            // colAddress
            // 
            this.colAddress.HeaderText = "Address";
            this.colAddress.Name = "colAddress";
            this.colAddress.ReadOnly = true;
            this.colAddress.Width = 60;
            // 
            // ColAddressName
            // 
            this.ColAddressName.HeaderText = "AddressName";
            this.ColAddressName.Name = "ColAddressName";
            this.ColAddressName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ColAddressName.Width = 90;
            // 
            // ColKey
            // 
            this.ColKey.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.ColKey.HeaderText = "Key";
            this.ColKey.MinimumWidth = 180;
            this.ColKey.Name = "ColKey";
            this.ColKey.ReadOnly = true;
            this.ColKey.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ColKey.Width = 180;
            // 
            // ColText
            // 
            this.ColText.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.ColText.HeaderText = "Text";
            this.ColText.MinimumWidth = 200;
            this.ColText.Name = "ColText";
            this.ColText.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ColText.Width = 200;
            // 
            // ColShow
            // 
            this.ColShow.HeaderText = "Visible";
            this.ColShow.Name = "ColShow";
            this.ColShow.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColShow.Width = 50;
            // 
            // ColEnable
            // 
            this.ColEnable.HeaderText = "Enable";
            this.ColEnable.Name = "ColEnable";
            this.ColEnable.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColEnable.Width = 50;
            // 
            // ColRevers
            // 
            this.ColRevers.HeaderText = "Revers";
            this.ColRevers.Name = "ColRevers";
            this.ColRevers.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColRevers.Width = 50;
            // 
            // ColTimeOut
            // 
            this.ColTimeOut.HeaderText = "TimeOut";
            this.ColTimeOut.Name = "ColTimeOut";
            this.ColTimeOut.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColTimeOut.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ColTimeOut.Width = 60;
            // 
            // btnReload
            // 
            this.btnReload.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReload.Angle = 0F;
            this.btnReload.BackColor = System.Drawing.Color.Transparent;
            this.btnReload.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnReload.DrawGradient = false;
            this.btnReload.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnReload.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnReload.ForeColor = System.Drawing.Color.White;
            this.btnReload.Location = new System.Drawing.Point(756, 797);
            this.btnReload.Name = "btnReload";
            this.btnReload.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnReload.ShadowColor = System.Drawing.Color.DimGray;
            this.btnReload.Size = new System.Drawing.Size(70, 23);
            this.btnReload.StartColor = System.Drawing.Color.White;
            this.btnReload.TabIndex = 472;
            this.btnReload.Text = "Reload";
            this.btnReload.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnReload.XOffset = 1F;
            this.btnReload.YOffset = 1F;
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Angle = 0F;
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnSave.DrawGradient = false;
            this.btnSave.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnSave.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(832, 797);
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnSave.ShadowColor = System.Drawing.Color.DimGray;
            this.btnSave.Size = new System.Drawing.Size(52, 23);
            this.btnSave.StartColor = System.Drawing.Color.White;
            this.btnSave.TabIndex = 470;
            this.btnSave.Text = "Save";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSave.XOffset = 1F;
            this.btnSave.YOffset = 1F;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // cmbBoard
            // 
            this.cmbBoard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbBoard.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cmbBoard.FormattingEnabled = true;
            this.cmbBoard.Location = new System.Drawing.Point(434, 795);
            this.cmbBoard.Name = "cmbBoard";
            this.cmbBoard.Size = new System.Drawing.Size(164, 28);
            this.cmbBoard.TabIndex = 473;
            this.cmbBoard.SelectedIndexChanged += new System.EventHandler(this.cmbBoard_SelectedIndexChanged);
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
            this.ctrShadowLabel1.Location = new System.Drawing.Point(368, 798);
            this.ctrShadowLabel1.Name = "ctrShadowLabel1";
            this.ctrShadowLabel1.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.ctrShadowLabel1.ShadowColor = System.Drawing.Color.DimGray;
            this.ctrShadowLabel1.Size = new System.Drawing.Size(64, 23);
            this.ctrShadowLabel1.StartColor = System.Drawing.Color.White;
            this.ctrShadowLabel1.TabIndex = 474;
            this.ctrShadowLabel1.Text = "Board";
            this.ctrShadowLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ctrShadowLabel1.XOffset = 1F;
            this.ctrShadowLabel1.YOffset = 1F;
            // 
            // btnExport
            // 
            this.btnExport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExport.Angle = 0F;
            this.btnExport.BackColor = System.Drawing.Color.Transparent;
            this.btnExport.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnExport.DrawGradient = false;
            this.btnExport.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnExport.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(604, 797);
            this.btnExport.Name = "btnExport";
            this.btnExport.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnExport.ShadowColor = System.Drawing.Color.DimGray;
            this.btnExport.Size = new System.Drawing.Size(70, 23);
            this.btnExport.StartColor = System.Drawing.Color.White;
            this.btnExport.TabIndex = 475;
            this.btnExport.Text = "Export";
            this.btnExport.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnExport.XOffset = 1F;
            this.btnExport.YOffset = 1F;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnImport
            // 
            this.btnImport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnImport.Angle = 0F;
            this.btnImport.BackColor = System.Drawing.Color.Transparent;
            this.btnImport.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnImport.DrawGradient = false;
            this.btnImport.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnImport.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnImport.ForeColor = System.Drawing.Color.White;
            this.btnImport.Location = new System.Drawing.Point(680, 797);
            this.btnImport.Name = "btnImport";
            this.btnImport.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnImport.ShadowColor = System.Drawing.Color.DimGray;
            this.btnImport.Size = new System.Drawing.Size(70, 23);
            this.btnImport.StartColor = System.Drawing.Color.White;
            this.btnImport.TabIndex = 476;
            this.btnImport.Text = "Import";
            this.btnImport.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnImport.XOffset = 1F;
            this.btnImport.YOffset = 1F;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // prgBar
            // 
            this.prgBar.Location = new System.Drawing.Point(10, 797);
            this.prgBar.Name = "prgBar";
            this.prgBar.Size = new System.Drawing.Size(352, 23);
            this.prgBar.TabIndex = 477;
            this.prgBar.Visible = false;
            // 
            // cFrmSysConfigSignalList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(894, 830);
            this.Controls.Add(this.prgBar);
            this.Controls.Add(this.btnImport);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.ctrShadowLabel1);
            this.Controls.Add(this.cmbBoard);
            this.Controls.Add(this.btnReload);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.dgSignal);
            this.Name = "cFrmSysConfigSignalList";
            this.VisibleChanged += new System.EventHandler(this.frmSysConfigSignalIn_VisibleChanged);
            ((System.ComponentModel.ISupportInitialize)(this.dgSignal)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgSignal;
        private Drv.Control.cCtrShadowLabel btnReload;
        private Drv.Control.cCtrShadowLabel btnSave;
        private System.Windows.Forms.ComboBox cmbBoard;
        private Drv.Control.cCtrShadowLabel ctrShadowLabel1;
        private Drv.Control.cCtrShadowLabel btnExport;
        private Drv.Control.cCtrShadowLabel btnImport;
        private System.Windows.Forms.ProgressBar prgBar;
        private System.Windows.Forms.DataGridViewComboBoxColumn colGroup;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColAddressName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColKey;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColText;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ColShow;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ColEnable;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ColRevers;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColTimeOut;
    }
}