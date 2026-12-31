namespace VisionBase
{
    partial class cFrmSysConfigEquipmentAlarm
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
            this.btnAxesReLoad = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnImport = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnExport = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnSave = new Drv.Control.cCtrShadowLabel(this.components);
            this.prgBar = new System.Windows.Forms.ProgressBar();
            this.dgList = new VisionBase.cDataGridView();
            this.colNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Test = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsMenuOccur = new System.Windows.Forms.ToolStripMenuItem();
            this.solutionSettingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dgList)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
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
            this.btnAxesReLoad.Location = new System.Drawing.Point(622, 797);
            this.btnAxesReLoad.Name = "btnAxesReLoad";
            this.btnAxesReLoad.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnAxesReLoad.ShadowColor = System.Drawing.Color.DimGray;
            this.btnAxesReLoad.Size = new System.Drawing.Size(70, 23);
            this.btnAxesReLoad.StartColor = System.Drawing.Color.White;
            this.btnAxesReLoad.TabIndex = 506;
            this.btnAxesReLoad.Text = "Reload";
            this.btnAxesReLoad.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAxesReLoad.XOffset = 1F;
            this.btnAxesReLoad.YOffset = 1F;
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
            this.btnImport.Location = new System.Drawing.Point(762, 797);
            this.btnImport.Name = "btnImport";
            this.btnImport.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnImport.ShadowColor = System.Drawing.Color.DimGray;
            this.btnImport.Size = new System.Drawing.Size(70, 23);
            this.btnImport.StartColor = System.Drawing.Color.White;
            this.btnImport.TabIndex = 499;
            this.btnImport.Text = "Import";
            this.btnImport.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnImport.XOffset = 1F;
            this.btnImport.YOffset = 1F;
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
            this.btnExport.Location = new System.Drawing.Point(692, 797);
            this.btnExport.Name = "btnExport";
            this.btnExport.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnExport.ShadowColor = System.Drawing.Color.DimGray;
            this.btnExport.Size = new System.Drawing.Size(70, 23);
            this.btnExport.StartColor = System.Drawing.Color.White;
            this.btnExport.TabIndex = 498;
            this.btnExport.Text = "Export";
            this.btnExport.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnExport.XOffset = 1F;
            this.btnExport.YOffset = 1F;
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
            this.btnSave.TabIndex = 477;
            this.btnSave.Text = "Save";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSave.XOffset = 1F;
            this.btnSave.YOffset = 1F;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // prgBar
            // 
            this.prgBar.Location = new System.Drawing.Point(10, 797);
            this.prgBar.Name = "prgBar";
            this.prgBar.Size = new System.Drawing.Size(606, 23);
            this.prgBar.TabIndex = 507;
            this.prgBar.Visible = false;
            // 
            // dgList
            // 
            this.dgList.AllowUserToAddRows = false;
            this.dgList.AllowUserToDeleteRows = false;
            this.dgList.AllowUserToResizeColumns = false;
            this.dgList.AllowUserToResizeRows = false;
            this.dgList.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.dgList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNum,
            this.Column2,
            this.Column3,
            this.Column5,
            this.Column4,
            this.Column7,
            this.Test});
            this.dgList.ContextMenuStrip = this.contextMenuStrip1;
            this.dgList.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgList.GridColor = System.Drawing.Color.Gainsboro;
            this.dgList.Location = new System.Drawing.Point(10, 10);
            this.dgList.Name = "dgList";
            this.dgList.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgList.RowHeadersVisible = false;
            this.dgList.RowTemplate.Height = 23;
            this.dgList.Size = new System.Drawing.Size(874, 781);
            this.dgList.StopPaint = false;
            this.dgList.TabIndex = 1;
            this.dgList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgList_CellClick);
            // 
            // colNum
            // 
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.colNum.DefaultCellStyle = dataGridViewCellStyle2;
            this.colNum.HeaderText = "Number";
            this.colNum.Name = "colNum";
            this.colNum.ReadOnly = true;
            this.colNum.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colNum.Width = 80;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Level";
            this.Column2.Name = "Column2";
            this.Column2.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column2.Width = 80;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Enable";
            this.Column3.Name = "Column3";
            this.Column3.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Column3.Width = 50;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "Type";
            this.Column5.Name = "Column5";
            this.Column5.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Column5.Width = 80;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "Text";
            this.Column4.Name = "Column4";
            this.Column4.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column4.Width = 300;
            // 
            // Column7
            // 
            this.Column7.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column7.HeaderText = "Solution";
            this.Column7.Name = "Column7";
            this.Column7.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Test
            // 
            this.Test.HeaderText = "Test";
            this.Test.Name = "Test";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsMenuOccur,
            this.solutionSettingToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(162, 48);
            // 
            // tsMenuOccur
            // 
            this.tsMenuOccur.Name = "tsMenuOccur";
            this.tsMenuOccur.Size = new System.Drawing.Size(161, 22);
            this.tsMenuOccur.Text = "Occur";
            this.tsMenuOccur.Click += new System.EventHandler(this.tsMenuOccur_Click);
            // 
            // solutionSettingToolStripMenuItem
            // 
            this.solutionSettingToolStripMenuItem.Name = "solutionSettingToolStripMenuItem";
            this.solutionSettingToolStripMenuItem.Size = new System.Drawing.Size(161, 22);
            this.solutionSettingToolStripMenuItem.Text = "Solution Setting";
            this.solutionSettingToolStripMenuItem.Click += new System.EventHandler(this.solutionSettingToolStripMenuItem_Click);
            // 
            // cFrmSysConfigEquipmentAlarm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(894, 830);
            this.Controls.Add(this.prgBar);
            this.Controls.Add(this.btnAxesReLoad);
            this.Controls.Add(this.btnImport);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.dgList);
            this.MaximumSize = new System.Drawing.Size(894, 830);
            this.Name = "cFrmSysConfigEquipmentAlarm";
            this.Load += new System.EventHandler(this.frmSysConfigMotorAxes_Load);
            this.Shown += new System.EventHandler(this.frmSysConfigEquipmentAlarm_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.dgList)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private cDataGridView dgList;
        private Drv.Control.cCtrShadowLabel btnSave;
        private Drv.Control.cCtrShadowLabel btnImport;
        private Drv.Control.cCtrShadowLabel btnExport;
        private Drv.Control.cCtrShadowLabel btnAxesReLoad;
        private System.Windows.Forms.ProgressBar prgBar;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem tsMenuOccur;
        private System.Windows.Forms.ToolStripMenuItem solutionSettingToolStripMenuItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Column3;
        private System.Windows.Forms.DataGridViewComboBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Test;
    }
}