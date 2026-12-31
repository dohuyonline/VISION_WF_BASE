namespace VisionBase
{
    partial class cFrmSysConfigEquipmentPosition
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
            this.dgList = new System.Windows.Forms.DataGridView();
            this.btnAxesSave = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnAxesReLoad = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnAxisRemove = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnAxisAdd = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnSortDown = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnSortUp = new Drv.Control.cCtrShadowLabel(this.components);
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Discription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIndex = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgList)).BeginInit();
            this.SuspendLayout();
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
            this.Column2,
            this.Column1,
            this.Discription,
            this.Column3,
            this.Column7,
            this.Column8,
            this.Column9,
            this.colIndex,
            this.Column5,
            this.Column6});
            this.dgList.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgList.GridColor = System.Drawing.Color.Gainsboro;
            this.dgList.Location = new System.Drawing.Point(10, 10);
            this.dgList.Name = "dgList";
            this.dgList.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgList.RowHeadersVisible = false;
            this.dgList.RowTemplate.Height = 23;
            this.dgList.Size = new System.Drawing.Size(874, 784);
            this.dgList.TabIndex = 1;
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
            this.btnAxesReLoad.Click += new System.EventHandler(this.btnReLoad_Click);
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
            this.btnAxisRemove.Click += new System.EventHandler(this.btnPositionRemove_Click);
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
            this.btnAxisAdd.Click += new System.EventHandler(this.btnPositionAdd_Click);
            // 
            // btnSortDown
            // 
            this.btnSortDown.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSortDown.Angle = 0F;
            this.btnSortDown.BackColor = System.Drawing.Color.Transparent;
            this.btnSortDown.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnSortDown.DrawGradient = false;
            this.btnSortDown.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnSortDown.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSortDown.ForeColor = System.Drawing.Color.White;
            this.btnSortDown.Location = new System.Drawing.Point(76, 797);
            this.btnSortDown.Name = "btnSortDown";
            this.btnSortDown.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnSortDown.ShadowColor = System.Drawing.Color.DimGray;
            this.btnSortDown.Size = new System.Drawing.Size(70, 23);
            this.btnSortDown.StartColor = System.Drawing.Color.White;
            this.btnSortDown.TabIndex = 493;
            this.btnSortDown.Text = "Down";
            this.btnSortDown.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSortDown.XOffset = 1F;
            this.btnSortDown.YOffset = 1F;
            this.btnSortDown.Click += new System.EventHandler(this.btnSortUpDown);
            // 
            // btnSortUp
            // 
            this.btnSortUp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSortUp.Angle = 0F;
            this.btnSortUp.BackColor = System.Drawing.Color.Transparent;
            this.btnSortUp.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnSortUp.DrawGradient = false;
            this.btnSortUp.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnSortUp.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSortUp.ForeColor = System.Drawing.Color.White;
            this.btnSortUp.Location = new System.Drawing.Point(6, 797);
            this.btnSortUp.Name = "btnSortUp";
            this.btnSortUp.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnSortUp.ShadowColor = System.Drawing.Color.DimGray;
            this.btnSortUp.Size = new System.Drawing.Size(70, 23);
            this.btnSortUp.StartColor = System.Drawing.Color.White;
            this.btnSortUp.TabIndex = 492;
            this.btnSortUp.Text = "Up";
            this.btnSortUp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSortUp.XOffset = 1F;
            this.btnSortUp.YOffset = 1F;
            this.btnSortUp.Click += new System.EventHandler(this.btnSortUpDown);
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Key";
            this.Column2.Name = "Column2";
            this.Column2.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column2.Width = 200;
            // 
            // Column1
            // 
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.Column1.DefaultCellStyle = dataGridViewCellStyle2;
            this.Column1.HeaderText = "Position Name";
            this.Column1.Name = "Column1";
            this.Column1.Width = 200;
            // 
            // Discription
            // 
            this.Discription.HeaderText = "Discription";
            this.Discription.Name = "Discription";
            this.Discription.Width = 300;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Axis";
            this.Column3.Name = "Column3";
            this.Column3.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column3.Width = 200;
            // 
            // Column7
            // 
            this.Column7.HeaderText = "Velocity (%)";
            this.Column7.Name = "Column7";
            this.Column7.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column7.Width = 70;
            // 
            // Column8
            // 
            this.Column8.HeaderText = "Acceleration (%)";
            this.Column8.Name = "Column8";
            this.Column8.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column8.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column8.Width = 80;
            // 
            // Column9
            // 
            this.Column9.HeaderText = "Deceleration (%)";
            this.Column9.Name = "Column9";
            this.Column9.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column9.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column9.Width = 80;
            // 
            // colIndex
            // 
            this.colIndex.HeaderText = "UseOffset";
            this.colIndex.Name = "colIndex";
            this.colIndex.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colIndex.Width = 70;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "- Min";
            this.Column5.Name = "Column5";
            this.Column5.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column5.Width = 50;
            // 
            // Column6
            // 
            this.Column6.HeaderText = "+ Max";
            this.Column6.Name = "Column6";
            this.Column6.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column6.Width = 50;
            // 
            // cFrmSysConfigEquipmentPosition
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(894, 830);
            this.Controls.Add(this.btnSortDown);
            this.Controls.Add(this.btnSortUp);
            this.Controls.Add(this.btnAxesReLoad);
            this.Controls.Add(this.btnAxisRemove);
            this.Controls.Add(this.btnAxisAdd);
            this.Controls.Add(this.btnAxesSave);
            this.Controls.Add(this.dgList);
            this.MaximumSize = new System.Drawing.Size(894, 830);
            this.Name = "cFrmSysConfigEquipmentPosition";
            this.Load += new System.EventHandler(this.frmSysConfigMotorAxes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgList;
        private Drv.Control.cCtrShadowLabel btnAxesSave;
        private Drv.Control.cCtrShadowLabel btnAxesReLoad;
        private Drv.Control.cCtrShadowLabel btnAxisRemove;
        private Drv.Control.cCtrShadowLabel btnAxisAdd;
        private Drv.Control.cCtrShadowLabel btnSortDown;
        private Drv.Control.cCtrShadowLabel btnSortUp;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Discription;
        private System.Windows.Forms.DataGridViewComboBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colIndex;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
    }
}