namespace VisionBase
{
    partial class cFrmSysConfigSignalVirtualOutAciton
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
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("노드0");
            this.pnInfo = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgOn = new System.Windows.Forms.DataGridView();
            this.dataGridViewComboBoxColumn1 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dgOff = new System.Windows.Forms.DataGridView();
            this.colLogical = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colSignal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnUnLink = new Drv.Control.cCtrShadowLabel(this.components);
            this.ctrShadowLabel4 = new Drv.Control.cCtrShadowLabel(this.components);
            this.cmbBoard = new System.Windows.Forms.ComboBox();
            this.btnLink = new Drv.Control.cCtrShadowLabel(this.components);
            this.dgSignalList = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgParameter = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnVirtualDataSave = new Drv.Control.cCtrShadowLabel(this.components);
            this.trVirtual = new Drv.Control.cCtrTreeView();
            this.ctrShadowLabel2 = new Drv.Control.cCtrShadowLabel(this.components);
            this.ctrShadowLabel1 = new Drv.Control.cCtrShadowLabel(this.components);
            this.ctrShadowLabel5 = new Drv.Control.cCtrShadowLabel(this.components);
            this.pnInfo.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgOn)).BeginInit();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgOff)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgSignalList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgParameter)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnInfo
            // 
            this.pnInfo.BackColor = System.Drawing.Color.Transparent;
            this.pnInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnInfo.Controls.Add(this.ctrShadowLabel5);
            this.pnInfo.Controls.Add(this.tabControl1);
            this.pnInfo.Controls.Add(this.btnUnLink);
            this.pnInfo.Controls.Add(this.ctrShadowLabel4);
            this.pnInfo.Controls.Add(this.cmbBoard);
            this.pnInfo.Controls.Add(this.btnLink);
            this.pnInfo.Controls.Add(this.dgSignalList);
            this.pnInfo.Controls.Add(this.dgParameter);
            this.pnInfo.Location = new System.Drawing.Point(270, 41);
            this.pnInfo.Name = "pnInfo";
            this.pnInfo.Padding = new System.Windows.Forms.Padding(10);
            this.pnInfo.Size = new System.Drawing.Size(611, 776);
            this.pnInfo.TabIndex = 14;
            // 
            // tabControl1
            // 
            this.tabControl1.Alignment = System.Windows.Forms.TabAlignment.Bottom;
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Location = new System.Drawing.Point(336, 160);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(261, 604);
            this.tabControl1.TabIndex = 501;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.tabPage2.Controls.Add(this.dgOn);
            this.tabPage2.Location = new System.Drawing.Point(4, 4);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(253, 578);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "IF ON";
            // 
            // dgOn
            // 
            this.dgOn.AllowUserToAddRows = false;
            this.dgOn.AllowUserToDeleteRows = false;
            this.dgOn.AllowUserToOrderColumns = true;
            this.dgOn.AllowUserToResizeColumns = false;
            this.dgOn.AllowUserToResizeRows = false;
            this.dgOn.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.dgOn.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgOn.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgOn.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgOn.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewComboBoxColumn1,
            this.dataGridViewTextBoxColumn5});
            this.dgOn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgOn.GridColor = System.Drawing.Color.Gainsboro;
            this.dgOn.Location = new System.Drawing.Point(3, 3);
            this.dgOn.MultiSelect = false;
            this.dgOn.Name = "dgOn";
            this.dgOn.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgOn.RowHeadersVisible = false;
            this.dgOn.RowTemplate.Height = 23;
            this.dgOn.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgOn.Size = new System.Drawing.Size(247, 572);
            this.dgOn.TabIndex = 479;
            // 
            // dataGridViewComboBoxColumn1
            // 
            this.dataGridViewComboBoxColumn1.HeaderText = "On Check";
            this.dataGridViewComboBoxColumn1.Name = "dataGridViewComboBoxColumn1";
            this.dataGridViewComboBoxColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewComboBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dataGridViewComboBoxColumn1.Width = 60;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn5.HeaderText = "Signal";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.tabPage1.Controls.Add(this.dgOff);
            this.tabPage1.Location = new System.Drawing.Point(4, 4);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(253, 578);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "IF OFF";
            // 
            // dgOff
            // 
            this.dgOff.AllowUserToAddRows = false;
            this.dgOff.AllowUserToDeleteRows = false;
            this.dgOff.AllowUserToOrderColumns = true;
            this.dgOff.AllowUserToResizeColumns = false;
            this.dgOff.AllowUserToResizeRows = false;
            this.dgOff.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.dgOff.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgOff.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgOff.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgOff.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLogical,
            this.colSignal});
            this.dgOff.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgOff.GridColor = System.Drawing.Color.Gainsboro;
            this.dgOff.Location = new System.Drawing.Point(3, 3);
            this.dgOff.MultiSelect = false;
            this.dgOff.Name = "dgOff";
            this.dgOff.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgOff.RowHeadersVisible = false;
            this.dgOff.RowTemplate.Height = 23;
            this.dgOff.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgOff.Size = new System.Drawing.Size(247, 572);
            this.dgOff.TabIndex = 478;
            // 
            // colLogical
            // 
            this.colLogical.HeaderText = "Off Check";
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
            this.btnUnLink.Text = "◀ Delete";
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
            this.btnLink.Text = "Add ▶";
            this.btnLink.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLink.XOffset = 1F;
            this.btnLink.YOffset = 1F;
            this.btnLink.Click += new System.EventHandler(this.btnLink_Click);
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
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgSignalList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgSignalList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgSignalList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4});
            this.dgSignalList.GridColor = System.Drawing.Color.Gainsboro;
            this.dgSignalList.Location = new System.Drawing.Point(10, 167);
            this.dgSignalList.MultiSelect = false;
            this.dgSignalList.Name = "dgSignalList";
            this.dgSignalList.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgSignalList.RowHeadersVisible = false;
            this.dgSignalList.RowTemplate.Height = 23;
            this.dgSignalList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgSignalList.Size = new System.Drawing.Size(236, 571);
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
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgParameter.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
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
            this.dgParameter.Size = new System.Drawing.Size(589, 119);
            this.dgParameter.TabIndex = 475;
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
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnVirtualDataSave);
            this.panel1.Controls.Add(this.trVirtual);
            this.panel1.Location = new System.Drawing.Point(13, 41);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(10);
            this.panel1.Size = new System.Drawing.Size(247, 776);
            this.panel1.TabIndex = 16;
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
            this.btnVirtualDataSave.Location = new System.Drawing.Point(183, 747);
            this.btnVirtualDataSave.Name = "btnVirtualDataSave";
            this.btnVirtualDataSave.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnVirtualDataSave.ShadowColor = System.Drawing.Color.DimGray;
            this.btnVirtualDataSave.Size = new System.Drawing.Size(52, 23);
            this.btnVirtualDataSave.StartColor = System.Drawing.Color.White;
            this.btnVirtualDataSave.TabIndex = 481;
            this.btnVirtualDataSave.Text = "Save";
            this.btnVirtualDataSave.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnVirtualDataSave.XOffset = 1F;
            this.btnVirtualDataSave.YOffset = 1F;
            this.btnVirtualDataSave.Click += new System.EventHandler(this.btnVirtualDataSave_Click);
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
            this.trVirtual.LabelEdit = true;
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
            // ctrShadowLabel5
            // 
            this.ctrShadowLabel5.Angle = 0F;
            this.ctrShadowLabel5.BackColor = System.Drawing.Color.Transparent;
            this.ctrShadowLabel5.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.ctrShadowLabel5.DrawGradient = false;
            this.ctrShadowLabel5.EndColor = System.Drawing.Color.LightSkyBlue;
            this.ctrShadowLabel5.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ctrShadowLabel5.ForeColor = System.Drawing.Color.White;
            this.ctrShadowLabel5.Location = new System.Drawing.Point(5, 136);
            this.ctrShadowLabel5.Name = "ctrShadowLabel5";
            this.ctrShadowLabel5.ShadowColor = System.Drawing.Color.DimGray;
            this.ctrShadowLabel5.Size = new System.Drawing.Size(594, 25);
            this.ctrShadowLabel5.StartColor = System.Drawing.Color.White;
            this.ctrShadowLabel5.TabIndex = 502;
            this.ctrShadowLabel5.Text = "IF OUTPUT IS [ON] INPUT TO CHECK";
            this.ctrShadowLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ctrShadowLabel5.XOffset = 1F;
            this.ctrShadowLabel5.YOffset = 1F;
            // 
            // frmSysConfigSignalVirtualOutAciton
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(894, 830);
            this.Controls.Add(this.ctrShadowLabel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.ctrShadowLabel1);
            this.Controls.Add(this.pnInfo);
            this.Name = "frmSysConfigSignalVirtualOutAciton";
            this.VisibleChanged += new System.EventHandler(this.frmSysConfigSignalInVirtual_VisibleChanged);
            this.pnInfo.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgOn)).EndInit();
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgOff)).EndInit();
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
        private Drv.Control.cCtrShadowLabel btnLink;
        private System.Windows.Forms.DataGridView dgSignalList;
        private System.Windows.Forms.DataGridView dgParameter;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private Drv.Control.cCtrShadowLabel ctrShadowLabel1;
        private Drv.Control.cCtrShadowLabel ctrShadowLabel4;
        private System.Windows.Forms.ComboBox cmbBoard;
        private Drv.Control.cCtrTreeView trVirtual;
        private Drv.Control.cCtrShadowLabel btnUnLink;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dgOn;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.DataGridView dgOff;
        private Drv.Control.cCtrShadowLabel btnVirtualDataSave;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewComboBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewComboBoxColumn colLogical;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSignal;
        private Drv.Control.cCtrShadowLabel ctrShadowLabel5;

    }
}