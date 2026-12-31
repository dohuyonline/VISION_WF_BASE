namespace VisionBase
{
    partial class cFrmSysConfigSignalVirtual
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
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("노드0");
            this.pnInfo = new System.Windows.Forms.Panel();
            this.btnUnLink = new Drv.Control.cCtrShadowLabel(this.components);
            this.ctrShadowLabel4 = new Drv.Control.cCtrShadowLabel(this.components);
            this.cmbBoard = new System.Windows.Forms.ComboBox();
            this.btnLink = new Drv.Control.cCtrShadowLabel(this.components);
            this.dgLogical = new System.Windows.Forms.DataGridView();
            this.colLogical = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colSignal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgSignalList = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgParameter = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnVirtualDataSave = new Drv.Control.cCtrShadowLabel(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.trVirtual = new Drv.Control.cCtrTreeView();
            this.btnVirtualRemove = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnVirtualAdd = new Drv.Control.cCtrShadowLabel(this.components);
            this.ctrShadowLabel2 = new Drv.Control.cCtrShadowLabel(this.components);
            this.ctrShadowLabel1 = new Drv.Control.cCtrShadowLabel(this.components);
            this.pnInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgLogical)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgSignalList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgParameter)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnInfo
            // 
            this.pnInfo.BackColor = System.Drawing.Color.Transparent;
            this.pnInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnInfo.Controls.Add(this.btnUnLink);
            this.pnInfo.Controls.Add(this.ctrShadowLabel4);
            this.pnInfo.Controls.Add(this.cmbBoard);
            this.pnInfo.Controls.Add(this.btnLink);
            this.pnInfo.Controls.Add(this.dgLogical);
            this.pnInfo.Controls.Add(this.dgSignalList);
            this.pnInfo.Controls.Add(this.dgParameter);
            this.pnInfo.Location = new System.Drawing.Point(270, 41);
            this.pnInfo.Name = "pnInfo";
            this.pnInfo.Padding = new System.Windows.Forms.Padding(10);
            this.pnInfo.Size = new System.Drawing.Size(611, 776);
            this.pnInfo.TabIndex = 14;
            // 
            // btnUnLink
            // 
            this.btnUnLink.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUnLink.Angle = 0F;
            this.btnUnLink.BackColor = System.Drawing.Color.Transparent;
            this.btnUnLink.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnUnLink.DrawGradient = false;
            this.btnUnLink.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnUnLink.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnUnLink.ForeColor = System.Drawing.Color.White;
            this.btnUnLink.Location = new System.Drawing.Point(252, 450);
            this.btnUnLink.Name = "btnUnLink";
            this.btnUnLink.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnUnLink.ShadowColor = System.Drawing.Color.DimGray;
            this.btnUnLink.Size = new System.Drawing.Size(80, 23);
            this.btnUnLink.StartColor = System.Drawing.Color.White;
            this.btnUnLink.TabIndex = 484;
            this.btnUnLink.Text = "◀ Unlink";
            this.btnUnLink.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnUnLink.XOffset = 1F;
            this.btnUnLink.YOffset = 1F;
            this.btnUnLink.Click += new System.EventHandler(this.btnLink_Click);
            // 
            // ctrShadowLabel4
            // 
            this.ctrShadowLabel4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ctrShadowLabel4.Angle = 0F;
            this.ctrShadowLabel4.BackColor = System.Drawing.Color.Transparent;
            this.ctrShadowLabel4.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.ctrShadowLabel4.DrawGradient = false;
            this.ctrShadowLabel4.EndColor = System.Drawing.Color.LightSkyBlue;
            this.ctrShadowLabel4.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ctrShadowLabel4.ForeColor = System.Drawing.Color.White;
            this.ctrShadowLabel4.Location = new System.Drawing.Point(6, 745);
            this.ctrShadowLabel4.Name = "ctrShadowLabel4";
            this.ctrShadowLabel4.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.ctrShadowLabel4.ShadowColor = System.Drawing.Color.DimGray;
            this.ctrShadowLabel4.Size = new System.Drawing.Size(64, 23);
            this.ctrShadowLabel4.StartColor = System.Drawing.Color.White;
            this.ctrShadowLabel4.TabIndex = 483;
            this.ctrShadowLabel4.Text = "Board";
            this.ctrShadowLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ctrShadowLabel4.XOffset = 1F;
            this.ctrShadowLabel4.YOffset = 1F;
            // 
            // cmbBoard
            // 
            this.cmbBoard.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cmbBoard.FormattingEnabled = true;
            this.cmbBoard.Location = new System.Drawing.Point(72, 742);
            this.cmbBoard.Name = "cmbBoard";
            this.cmbBoard.Size = new System.Drawing.Size(174, 28);
            this.cmbBoard.TabIndex = 482;
            this.cmbBoard.SelectedIndexChanged += new System.EventHandler(this.cmbBoard_SelectedIndexChanged);
            // 
            // btnLink
            // 
            this.btnLink.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLink.Angle = 0F;
            this.btnLink.BackColor = System.Drawing.Color.Transparent;
            this.btnLink.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnLink.DrawGradient = false;
            this.btnLink.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnLink.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnLink.ForeColor = System.Drawing.Color.White;
            this.btnLink.Location = new System.Drawing.Point(252, 412);
            this.btnLink.Name = "btnLink";
            this.btnLink.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnLink.ShadowColor = System.Drawing.Color.DimGray;
            this.btnLink.Size = new System.Drawing.Size(80, 23);
            this.btnLink.StartColor = System.Drawing.Color.White;
            this.btnLink.TabIndex = 478;
            this.btnLink.Text = "Link ▶";
            this.btnLink.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLink.XOffset = 1F;
            this.btnLink.YOffset = 1F;
            this.btnLink.Click += new System.EventHandler(this.btnLink_Click);
            // 
            // dgLogical
            // 
            this.dgLogical.AllowUserToAddRows = false;
            this.dgLogical.AllowUserToDeleteRows = false;
            this.dgLogical.AllowUserToOrderColumns = true;
            this.dgLogical.AllowUserToResizeColumns = false;
            this.dgLogical.AllowUserToResizeRows = false;
            this.dgLogical.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.dgLogical.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgLogical.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgLogical.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgLogical.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLogical,
            this.colSignal});
            this.dgLogical.GridColor = System.Drawing.Color.Gainsboro;
            this.dgLogical.Location = new System.Drawing.Point(339, 227);
            this.dgLogical.MultiSelect = false;
            this.dgLogical.Name = "dgLogical";
            this.dgLogical.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgLogical.RowHeadersVisible = false;
            this.dgLogical.RowTemplate.Height = 23;
            this.dgLogical.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgLogical.Size = new System.Drawing.Size(260, 511);
            this.dgLogical.TabIndex = 477;
            this.dgLogical.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgLogical_CellMouseDoubleClick);
            this.dgLogical.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgLogical_DataError);
            this.dgLogical.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgLogical_RowsAdded);
            this.dgLogical.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgLogical_RowsRemoved);
            // 
            // colLogical
            // 
            this.colLogical.HeaderText = "Logical";
            this.colLogical.Name = "colLogical";
            this.colLogical.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colLogical.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.colLogical.Width = 60;
            // 
            // colSignal
            // 
            this.colSignal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colSignal.HeaderText = "Signal";
            this.colSignal.Name = "colSignal";
            this.colSignal.ReadOnly = true;
            // 
            // dgSignalList
            // 
            this.dgSignalList.AllowUserToAddRows = false;
            this.dgSignalList.AllowUserToDeleteRows = false;
            this.dgSignalList.AllowUserToOrderColumns = true;
            this.dgSignalList.AllowUserToResizeColumns = false;
            this.dgSignalList.AllowUserToResizeRows = false;
            this.dgSignalList.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.dgSignalList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgSignalList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgSignalList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgSignalList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4});
            this.dgSignalList.GridColor = System.Drawing.Color.Gainsboro;
            this.dgSignalList.Location = new System.Drawing.Point(10, 227);
            this.dgSignalList.MultiSelect = false;
            this.dgSignalList.Name = "dgSignalList";
            this.dgSignalList.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgSignalList.RowHeadersVisible = false;
            this.dgSignalList.RowTemplate.Height = 23;
            this.dgSignalList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgSignalList.Size = new System.Drawing.Size(236, 511);
            this.dgSignalList.TabIndex = 476;
            this.dgSignalList.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgSignalList_CellDoubleClick);
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.HeaderText = "Address";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.Width = 50;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn4.HeaderText = "Key";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dgParameter
            // 
            this.dgParameter.AllowUserToAddRows = false;
            this.dgParameter.AllowUserToDeleteRows = false;
            this.dgParameter.AllowUserToOrderColumns = true;
            this.dgParameter.AllowUserToResizeColumns = false;
            this.dgParameter.AllowUserToResizeRows = false;
            this.dgParameter.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.dgParameter.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgParameter.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgParameter.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgParameter.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2});
            this.dgParameter.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgParameter.GridColor = System.Drawing.Color.Gainsboro;
            this.dgParameter.Location = new System.Drawing.Point(10, 10);
            this.dgParameter.MultiSelect = false;
            this.dgParameter.Name = "dgParameter";
            this.dgParameter.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgParameter.RowHeadersVisible = false;
            this.dgParameter.RowTemplate.Height = 23;
            this.dgParameter.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.dgParameter.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgParameter.Size = new System.Drawing.Size(589, 207);
            this.dgParameter.TabIndex = 475;
            this.dgParameter.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgParameter_DataError);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "Paramter";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn2.HeaderText = "Value";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // btnVirtualDataSave
            // 
            this.btnVirtualDataSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnVirtualDataSave.Angle = 0F;
            this.btnVirtualDataSave.BackColor = System.Drawing.Color.Transparent;
            this.btnVirtualDataSave.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnVirtualDataSave.DrawGradient = false;
            this.btnVirtualDataSave.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnVirtualDataSave.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnVirtualDataSave.ForeColor = System.Drawing.Color.White;
            this.btnVirtualDataSave.Location = new System.Drawing.Point(183, 745);
            this.btnVirtualDataSave.Name = "btnVirtualDataSave";
            this.btnVirtualDataSave.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnVirtualDataSave.ShadowColor = System.Drawing.Color.DimGray;
            this.btnVirtualDataSave.Size = new System.Drawing.Size(52, 23);
            this.btnVirtualDataSave.StartColor = System.Drawing.Color.White;
            this.btnVirtualDataSave.TabIndex = 480;
            this.btnVirtualDataSave.Text = "Save";
            this.btnVirtualDataSave.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnVirtualDataSave.XOffset = 1F;
            this.btnVirtualDataSave.YOffset = 1F;
            this.btnVirtualDataSave.Click += new System.EventHandler(this.btnVirtualDataSave_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.trVirtual);
            this.panel1.Controls.Add(this.btnVirtualRemove);
            this.panel1.Controls.Add(this.btnVirtualAdd);
            this.panel1.Controls.Add(this.btnVirtualDataSave);
            this.panel1.Location = new System.Drawing.Point(13, 41);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(10);
            this.panel1.Size = new System.Drawing.Size(247, 776);
            this.panel1.TabIndex = 16;
            // 
            // trVirtual
            // 
            this.trVirtual.AutoExpandOrCollase = false;
            this.trVirtual.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.trVirtual.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.trVirtual.DefaultColor = System.Drawing.Color.Silver;
            this.trVirtual.Dock = System.Windows.Forms.DockStyle.Top;
            this.trVirtual.DrawMode = System.Windows.Forms.TreeViewDrawMode.OwnerDrawAll;
            this.trVirtual.EndSelectColor = System.Drawing.Color.WhiteSmoke;
            this.trVirtual.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.trVirtual.ForeColor = System.Drawing.Color.Black;
            this.trVirtual.FullRowSelect = true;
            this.trVirtual.ItemHeight = 25;
            this.trVirtual.Location = new System.Drawing.Point(10, 10);
            this.trVirtual.Name = "trVirtual";
            treeNode1.Name = "노드0";
            treeNode1.NodeFont = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            treeNode1.Text = "노드0";
            this.trVirtual.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode1});
            this.trVirtual.SelectColor = System.Drawing.Color.DimGray;
            this.trVirtual.ShowLines = false;
            this.trVirtual.ShowPlusMinus = false;
            this.trVirtual.Size = new System.Drawing.Size(225, 728);
            this.trVirtual.TabIndex = 476;
            this.trVirtual.XMargin = 0;
            this.trVirtual.BeforeSelect += new System.Windows.Forms.TreeViewCancelEventHandler(this.trVirtual_BeforeSelect);
            this.trVirtual.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.trVirtual_AfterSelect);
            // 
            // btnVirtualRemove
            // 
            this.btnVirtualRemove.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnVirtualRemove.Angle = 0F;
            this.btnVirtualRemove.BackColor = System.Drawing.Color.Transparent;
            this.btnVirtualRemove.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnVirtualRemove.DrawGradient = false;
            this.btnVirtualRemove.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnVirtualRemove.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnVirtualRemove.ForeColor = System.Drawing.Color.White;
            this.btnVirtualRemove.Location = new System.Drawing.Point(104, 744);
            this.btnVirtualRemove.Name = "btnVirtualRemove";
            this.btnVirtualRemove.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnVirtualRemove.ShadowColor = System.Drawing.Color.DimGray;
            this.btnVirtualRemove.Size = new System.Drawing.Size(79, 23);
            this.btnVirtualRemove.StartColor = System.Drawing.Color.White;
            this.btnVirtualRemove.TabIndex = 475;
            this.btnVirtualRemove.Text = "Remove";
            this.btnVirtualRemove.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnVirtualRemove.XOffset = 1F;
            this.btnVirtualRemove.YOffset = 1F;
            this.btnVirtualRemove.Click += new System.EventHandler(this.btnVirtualAddRemove_Click);
            // 
            // btnVirtualAdd
            // 
            this.btnVirtualAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnVirtualAdd.Angle = 0F;
            this.btnVirtualAdd.BackColor = System.Drawing.Color.Transparent;
            this.btnVirtualAdd.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnVirtualAdd.DrawGradient = false;
            this.btnVirtualAdd.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnVirtualAdd.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnVirtualAdd.ForeColor = System.Drawing.Color.White;
            this.btnVirtualAdd.Location = new System.Drawing.Point(56, 745);
            this.btnVirtualAdd.Name = "btnVirtualAdd";
            this.btnVirtualAdd.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnVirtualAdd.ShadowColor = System.Drawing.Color.DimGray;
            this.btnVirtualAdd.Size = new System.Drawing.Size(48, 23);
            this.btnVirtualAdd.StartColor = System.Drawing.Color.White;
            this.btnVirtualAdd.TabIndex = 474;
            this.btnVirtualAdd.Text = "Add";
            this.btnVirtualAdd.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnVirtualAdd.XOffset = 1F;
            this.btnVirtualAdd.YOffset = 1F;
            this.btnVirtualAdd.Click += new System.EventHandler(this.btnVirtualAddRemove_Click);
            // 
            // ctrShadowLabel2
            // 
            this.ctrShadowLabel2.Angle = 0F;
            this.ctrShadowLabel2.AutoSize = true;
            this.ctrShadowLabel2.BackColor = System.Drawing.Color.Transparent;
            this.ctrShadowLabel2.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.ctrShadowLabel2.DrawGradient = false;
            this.ctrShadowLabel2.EndColor = System.Drawing.Color.LightSkyBlue;
            this.ctrShadowLabel2.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ctrShadowLabel2.ForeColor = System.Drawing.Color.White;
            this.ctrShadowLabel2.Location = new System.Drawing.Point(8, 13);
            this.ctrShadowLabel2.Name = "ctrShadowLabel2";
            this.ctrShadowLabel2.ShadowColor = System.Drawing.Color.DimGray;
            this.ctrShadowLabel2.Size = new System.Drawing.Size(171, 25);
            this.ctrShadowLabel2.StartColor = System.Drawing.Color.White;
            this.ctrShadowLabel2.TabIndex = 17;
            this.ctrShadowLabel2.Text = "Virtual Signal List";
            this.ctrShadowLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ctrShadowLabel2.XOffset = 1F;
            this.ctrShadowLabel2.YOffset = 1F;
            // 
            // ctrShadowLabel1
            // 
            this.ctrShadowLabel1.Angle = 0F;
            this.ctrShadowLabel1.AutoSize = true;
            this.ctrShadowLabel1.BackColor = System.Drawing.Color.Transparent;
            this.ctrShadowLabel1.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.ctrShadowLabel1.DrawGradient = false;
            this.ctrShadowLabel1.EndColor = System.Drawing.Color.LightSkyBlue;
            this.ctrShadowLabel1.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ctrShadowLabel1.ForeColor = System.Drawing.Color.White;
            this.ctrShadowLabel1.Location = new System.Drawing.Point(265, 13);
            this.ctrShadowLabel1.Name = "ctrShadowLabel1";
            this.ctrShadowLabel1.ShadowColor = System.Drawing.Color.DimGray;
            this.ctrShadowLabel1.Size = new System.Drawing.Size(113, 25);
            this.ctrShadowLabel1.StartColor = System.Drawing.Color.White;
            this.ctrShadowLabel1.TabIndex = 15;
            this.ctrShadowLabel1.Text = "Infomation";
            this.ctrShadowLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ctrShadowLabel1.XOffset = 1F;
            this.ctrShadowLabel1.YOffset = 1F;
            // 
            // frmSysConfigSignalVirtual
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(894, 830);
            this.Controls.Add(this.ctrShadowLabel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.ctrShadowLabel1);
            this.Controls.Add(this.pnInfo);
            this.Name = "frmSysConfigSignalVirtual";
            this.VisibleChanged += new System.EventHandler(this.frmSysConfigSignalInVirtual_VisibleChanged);
            this.pnInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgLogical)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgSignalList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgParameter)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnInfo;
        private System.Windows.Forms.Panel panel1;
        private Drv.Control.cCtrShadowLabel ctrShadowLabel2;
        private Drv.Control.cCtrShadowLabel btnVirtualDataSave;
        private Drv.Control.cCtrShadowLabel btnLink;
        private System.Windows.Forms.DataGridView dgLogical;
        private System.Windows.Forms.DataGridView dgSignalList;
        private System.Windows.Forms.DataGridView dgParameter;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private Drv.Control.cCtrShadowLabel btnVirtualRemove;
        private Drv.Control.cCtrShadowLabel btnVirtualAdd;
        private Drv.Control.cCtrShadowLabel ctrShadowLabel1;
        private Drv.Control.cCtrShadowLabel ctrShadowLabel4;
        private System.Windows.Forms.ComboBox cmbBoard;
        private Drv.Control.cCtrTreeView trVirtual;
        private System.Windows.Forms.DataGridViewComboBoxColumn colLogical;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSignal;
        private Drv.Control.cCtrShadowLabel btnUnLink;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;

    }
}