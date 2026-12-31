namespace VisionBase
{
    partial class cFrmParameterEdit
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
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnRemove = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnAdd = new Drv.Control.cCtrShadowLabel(this.components);
            this.prgBar = new System.Windows.Forms.ProgressBar();
            this.btnExport = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnReload = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnSave = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnImport = new Drv.Control.cCtrShadowLabel(this.components);
            this.dgParam = new System.Windows.Forms.DataGridView();
            this.colGroup = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColAddressName = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.TypeDetail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColKey = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColText = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColTimeOut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColShow = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColEnable = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColRevers = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.UnderLine = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.btnSortUp = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnSortDown = new Drv.Control.cCtrShadowLabel(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgParam)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.Location = new System.Drawing.Point(760, 799);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(2, 20);
            this.label2.TabIndex = 489;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.Location = new System.Drawing.Point(631, 799);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(2, 20);
            this.label1.TabIndex = 488;
            // 
            // btnRemove
            // 
            this.btnRemove.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRemove.Angle = 0F;
            this.btnRemove.BackColor = System.Drawing.Color.Transparent;
            this.btnRemove.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnRemove.DrawGradient = false;
            this.btnRemove.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnRemove.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnRemove.ForeColor = System.Drawing.Color.White;
            this.btnRemove.Location = new System.Drawing.Point(681, 796);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnRemove.ShadowColor = System.Drawing.Color.DimGray;
            this.btnRemove.Size = new System.Drawing.Size(79, 23);
            this.btnRemove.StartColor = System.Drawing.Color.White;
            this.btnRemove.TabIndex = 487;
            this.btnRemove.Text = "Remove";
            this.btnRemove.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnRemove.XOffset = 1F;
            this.btnRemove.YOffset = 1F;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.Angle = 0F;
            this.btnAdd.BackColor = System.Drawing.Color.Transparent;
            this.btnAdd.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnAdd.DrawGradient = false;
            this.btnAdd.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnAdd.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(633, 796);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnAdd.ShadowColor = System.Drawing.Color.DimGray;
            this.btnAdd.Size = new System.Drawing.Size(48, 23);
            this.btnAdd.StartColor = System.Drawing.Color.White;
            this.btnAdd.TabIndex = 486;
            this.btnAdd.Text = "Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAdd.XOffset = 1F;
            this.btnAdd.YOffset = 1F;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // prgBar
            // 
            this.prgBar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.prgBar.Location = new System.Drawing.Point(10, 796);
            this.prgBar.Name = "prgBar";
            this.prgBar.Size = new System.Drawing.Size(352, 23);
            this.prgBar.TabIndex = 485;
            this.prgBar.Visible = false;
            // 
            // btnExport
            // 
            this.btnExport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExport.Angle = 0F;
            this.btnExport.BackColor = System.Drawing.Color.Transparent;
            this.btnExport.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnExport.DrawGradient = false;
            this.btnExport.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnExport.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(491, 796);
            this.btnExport.Name = "btnExport";
            this.btnExport.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnExport.ShadowColor = System.Drawing.Color.DimGray;
            this.btnExport.Size = new System.Drawing.Size(70, 23);
            this.btnExport.StartColor = System.Drawing.Color.White;
            this.btnExport.TabIndex = 483;
            this.btnExport.Text = "Export";
            this.btnExport.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnExport.XOffset = 1F;
            this.btnExport.YOffset = 1F;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnReload
            // 
            this.btnReload.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReload.Angle = 0F;
            this.btnReload.BackColor = System.Drawing.Color.Transparent;
            this.btnReload.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnReload.DrawGradient = false;
            this.btnReload.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnReload.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnReload.ForeColor = System.Drawing.Color.White;
            this.btnReload.Location = new System.Drawing.Point(762, 796);
            this.btnReload.Name = "btnReload";
            this.btnReload.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnReload.ShadowColor = System.Drawing.Color.DimGray;
            this.btnReload.Size = new System.Drawing.Size(70, 23);
            this.btnReload.StartColor = System.Drawing.Color.White;
            this.btnReload.TabIndex = 480;
            this.btnReload.Text = "Reload";
            this.btnReload.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnReload.XOffset = 1F;
            this.btnReload.YOffset = 1F;
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Angle = 0F;
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnSave.DrawGradient = false;
            this.btnSave.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnSave.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(832, 796);
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnSave.ShadowColor = System.Drawing.Color.DimGray;
            this.btnSave.Size = new System.Drawing.Size(52, 23);
            this.btnSave.StartColor = System.Drawing.Color.White;
            this.btnSave.TabIndex = 479;
            this.btnSave.Text = "Save";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSave.XOffset = 1F;
            this.btnSave.YOffset = 1F;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnImport
            // 
            this.btnImport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnImport.Angle = 0F;
            this.btnImport.BackColor = System.Drawing.Color.Transparent;
            this.btnImport.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnImport.DrawGradient = false;
            this.btnImport.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnImport.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnImport.ForeColor = System.Drawing.Color.White;
            this.btnImport.Location = new System.Drawing.Point(561, 796);
            this.btnImport.Name = "btnImport";
            this.btnImport.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnImport.ShadowColor = System.Drawing.Color.DimGray;
            this.btnImport.Size = new System.Drawing.Size(70, 23);
            this.btnImport.StartColor = System.Drawing.Color.White;
            this.btnImport.TabIndex = 484;
            this.btnImport.Text = "Import";
            this.btnImport.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnImport.XOffset = 1F;
            this.btnImport.YOffset = 1F;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // dgParam
            // 
            this.dgParam.AllowUserToAddRows = false;
            this.dgParam.AllowUserToDeleteRows = false;
            this.dgParam.AllowUserToOrderColumns = true;
            this.dgParam.AllowUserToResizeColumns = false;
            this.dgParam.AllowUserToResizeRows = false;
            this.dgParam.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgParam.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.dgParam.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgParam.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgParam.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgParam.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colGroup,
            this.ColAddressName,
            this.TypeDetail,
            this.ColKey,
            this.ColText,
            this.ColTimeOut,
            this.ColShow,
            this.ColEnable,
            this.ColRevers,
            this.Column1,
            this.Column2,
            this.UnderLine,
            this.Column4,
            this.Column3});
            this.dgParam.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke;
            this.dgParam.GridColor = System.Drawing.Color.Gainsboro;
            this.dgParam.Location = new System.Drawing.Point(10, 10);
            this.dgParam.MultiSelect = false;
            this.dgParam.Name = "dgParam";
            this.dgParam.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgParam.RowHeadersVisible = false;
            this.dgParam.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgParam.RowTemplate.Height = 23;
            this.dgParam.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgParam.Size = new System.Drawing.Size(874, 780);
            this.dgParam.TabIndex = 478;
            this.dgParam.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgParam_CellClick);
            this.dgParam.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgParam_RowsAdded);
            this.dgParam.SelectionChanged += new System.EventHandler(this.dgParam_SelectionChanged);
            // 
            // colGroup
            // 
            this.colGroup.HeaderText = "Group";
            this.colGroup.Name = "colGroup";
            this.colGroup.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colGroup.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColAddressName
            // 
            this.ColAddressName.HeaderText = "Type";
            this.ColAddressName.Name = "ColAddressName";
            this.ColAddressName.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ColAddressName.Width = 90;
            // 
            // TypeDetail
            // 
            this.TypeDetail.HeaderText = "TypeDetail";
            this.TypeDetail.Name = "TypeDetail";
            // 
            // ColKey
            // 
            this.ColKey.HeaderText = "Key";
            this.ColKey.Name = "ColKey";
            this.ColKey.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ColKey.Width = 134;
            // 
            // ColText
            // 
            this.ColText.HeaderText = "Text";
            this.ColText.Name = "ColText";
            this.ColText.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ColText.Width = 250;
            // 
            // ColTimeOut
            // 
            this.ColTimeOut.HeaderText = "Discription";
            this.ColTimeOut.Name = "ColTimeOut";
            this.ColTimeOut.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ColTimeOut.Width = 250;
            // 
            // ColShow
            // 
            this.ColShow.HeaderText = "Min";
            this.ColShow.Name = "ColShow";
            this.ColShow.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ColShow.Width = 50;
            // 
            // ColEnable
            // 
            this.ColEnable.HeaderText = "Max";
            this.ColEnable.Name = "ColEnable";
            this.ColEnable.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ColEnable.Width = 50;
            // 
            // ColRevers
            // 
            this.ColRevers.HeaderText = "Default";
            this.ColRevers.Name = "ColRevers";
            this.ColRevers.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ColRevers.Width = 50;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Unit";
            this.Column1.Name = "Column1";
            this.Column1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column1.Width = 50;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Access";
            this.Column2.Name = "Column2";
            this.Column2.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // UnderLine
            // 
            this.UnderLine.HeaderText = "UnderLine";
            this.UnderLine.Name = "UnderLine";
            this.UnderLine.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.UnderLine.Width = 50;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "UserDefine";
            this.Column4.Name = "Column4";
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Visible";
            this.Column3.Name = "Column3";
            this.Column3.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column3.Width = 50;
            // 
            // btnSortUp
            // 
            this.btnSortUp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSortUp.Angle = 0F;
            this.btnSortUp.BackColor = System.Drawing.Color.Transparent;
            this.btnSortUp.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnSortUp.DrawGradient = false;
            this.btnSortUp.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnSortUp.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSortUp.ForeColor = System.Drawing.Color.White;
            this.btnSortUp.Location = new System.Drawing.Point(6, 796);
            this.btnSortUp.Name = "btnSortUp";
            this.btnSortUp.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnSortUp.ShadowColor = System.Drawing.Color.DimGray;
            this.btnSortUp.Size = new System.Drawing.Size(70, 23);
            this.btnSortUp.StartColor = System.Drawing.Color.White;
            this.btnSortUp.TabIndex = 490;
            this.btnSortUp.Text = "Up";
            this.btnSortUp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSortUp.XOffset = 1F;
            this.btnSortUp.YOffset = 1F;
            this.btnSortUp.Click += new System.EventHandler(this.btnSortUpDown);
            // 
            // btnSortDown
            // 
            this.btnSortDown.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSortDown.Angle = 0F;
            this.btnSortDown.BackColor = System.Drawing.Color.Transparent;
            this.btnSortDown.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnSortDown.DrawGradient = false;
            this.btnSortDown.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnSortDown.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSortDown.ForeColor = System.Drawing.Color.White;
            this.btnSortDown.Location = new System.Drawing.Point(76, 796);
            this.btnSortDown.Name = "btnSortDown";
            this.btnSortDown.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnSortDown.ShadowColor = System.Drawing.Color.DimGray;
            this.btnSortDown.Size = new System.Drawing.Size(70, 23);
            this.btnSortDown.StartColor = System.Drawing.Color.White;
            this.btnSortDown.TabIndex = 491;
            this.btnSortDown.Text = "Down";
            this.btnSortDown.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSortDown.XOffset = 1F;
            this.btnSortDown.YOffset = 1F;
            this.btnSortDown.Click += new System.EventHandler(this.btnSortUpDown);
            // 
            // frmParameterEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(894, 830);
            this.Controls.Add(this.btnSortDown);
            this.Controls.Add(this.btnSortUp);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.prgBar);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.btnReload);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnImport);
            this.Controls.Add(this.dgParam);
            this.Name = "frmParameterEdit";
            ((System.ComponentModel.ISupportInitialize)(this.dgParam)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ProgressBar prgBar;
        private Drv.Control.cCtrShadowLabel btnExport;
        private Drv.Control.cCtrShadowLabel btnReload;
        private Drv.Control.cCtrShadowLabel btnSave;
        private Drv.Control.cCtrShadowLabel btnImport;
        private System.Windows.Forms.DataGridView dgParam;
        private Drv.Control.cCtrShadowLabel btnAdd;
        private Drv.Control.cCtrShadowLabel btnRemove;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private Drv.Control.cCtrShadowLabel btnSortUp;
        private Drv.Control.cCtrShadowLabel btnSortDown;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGroup;
        private System.Windows.Forms.DataGridViewComboBoxColumn ColAddressName;
        private System.Windows.Forms.DataGridViewTextBoxColumn TypeDetail;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColKey;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColText;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColTimeOut;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColShow;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColEnable;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColRevers;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewComboBoxColumn Column2;
        private System.Windows.Forms.DataGridViewCheckBoxColumn UnderLine;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Column3;


    }
}