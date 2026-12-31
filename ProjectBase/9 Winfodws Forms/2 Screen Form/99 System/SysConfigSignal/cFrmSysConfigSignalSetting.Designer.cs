namespace VisionBase
{
    partial class cFrmSysConfigSignalSetting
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnSignalBoardReLoad = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnSignalBoardSave = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnSignalBoardRemove = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnSignalBoardAdd = new Drv.Control.cCtrShadowLabel(this.components);
            this.dgSignalBoard = new System.Windows.Forms.DataGridView();
            this.ColKey = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColP1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColInputCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lbEqName = new Drv.Control.cCtrShadowLabel(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgSignalBoard)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnSignalBoardReLoad);
            this.panel1.Controls.Add(this.btnSignalBoardSave);
            this.panel1.Controls.Add(this.btnSignalBoardRemove);
            this.panel1.Controls.Add(this.btnSignalBoardAdd);
            this.panel1.Controls.Add(this.dgSignalBoard);
            this.panel1.Location = new System.Drawing.Point(18, 38);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(10);
            this.panel1.Size = new System.Drawing.Size(476, 779);
            this.panel1.TabIndex = 10;
            // 
            // btnSignalBoardReLoad
            // 
            this.btnSignalBoardReLoad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSignalBoardReLoad.Angle = 0F;
            this.btnSignalBoardReLoad.BackColor = System.Drawing.Color.Transparent;
            this.btnSignalBoardReLoad.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnSignalBoardReLoad.DrawGradient = false;
            this.btnSignalBoardReLoad.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnSignalBoardReLoad.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSignalBoardReLoad.ForeColor = System.Drawing.Color.White;
            this.btnSignalBoardReLoad.Location = new System.Drawing.Point(215, 744);
            this.btnSignalBoardReLoad.Name = "btnSignalBoardReLoad";
            this.btnSignalBoardReLoad.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnSignalBoardReLoad.ShadowColor = System.Drawing.Color.DimGray;
            this.btnSignalBoardReLoad.Size = new System.Drawing.Size(70, 23);
            this.btnSignalBoardReLoad.StartColor = System.Drawing.Color.White;
            this.btnSignalBoardReLoad.TabIndex = 465;
            this.btnSignalBoardReLoad.Text = "Reload";
            this.btnSignalBoardReLoad.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSignalBoardReLoad.XOffset = 1F;
            this.btnSignalBoardReLoad.YOffset = 1F;
            this.btnSignalBoardReLoad.Click += new System.EventHandler(this.btnSignalBoardEvent);
            // 
            // btnSignalBoardSave
            // 
            this.btnSignalBoardSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSignalBoardSave.Angle = 0F;
            this.btnSignalBoardSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSignalBoardSave.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnSignalBoardSave.DrawGradient = false;
            this.btnSignalBoardSave.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnSignalBoardSave.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSignalBoardSave.ForeColor = System.Drawing.Color.White;
            this.btnSignalBoardSave.Location = new System.Drawing.Point(412, 744);
            this.btnSignalBoardSave.Name = "btnSignalBoardSave";
            this.btnSignalBoardSave.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnSignalBoardSave.ShadowColor = System.Drawing.Color.DimGray;
            this.btnSignalBoardSave.Size = new System.Drawing.Size(52, 23);
            this.btnSignalBoardSave.StartColor = System.Drawing.Color.White;
            this.btnSignalBoardSave.TabIndex = 464;
            this.btnSignalBoardSave.Text = "Save";
            this.btnSignalBoardSave.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSignalBoardSave.XOffset = 1F;
            this.btnSignalBoardSave.YOffset = 1F;
            this.btnSignalBoardSave.Click += new System.EventHandler(this.btnSignalBoardEvent);
            // 
            // btnSignalBoardRemove
            // 
            this.btnSignalBoardRemove.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSignalBoardRemove.Angle = 0F;
            this.btnSignalBoardRemove.BackColor = System.Drawing.Color.Transparent;
            this.btnSignalBoardRemove.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnSignalBoardRemove.DrawGradient = false;
            this.btnSignalBoardRemove.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnSignalBoardRemove.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSignalBoardRemove.ForeColor = System.Drawing.Color.White;
            this.btnSignalBoardRemove.Location = new System.Drawing.Point(333, 744);
            this.btnSignalBoardRemove.Name = "btnSignalBoardRemove";
            this.btnSignalBoardRemove.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnSignalBoardRemove.ShadowColor = System.Drawing.Color.DimGray;
            this.btnSignalBoardRemove.Size = new System.Drawing.Size(79, 23);
            this.btnSignalBoardRemove.StartColor = System.Drawing.Color.White;
            this.btnSignalBoardRemove.TabIndex = 463;
            this.btnSignalBoardRemove.Text = "Remove";
            this.btnSignalBoardRemove.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSignalBoardRemove.XOffset = 1F;
            this.btnSignalBoardRemove.YOffset = 1F;
            this.btnSignalBoardRemove.Click += new System.EventHandler(this.btnSignalBoardEvent);
            // 
            // btnSignalBoardAdd
            // 
            this.btnSignalBoardAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSignalBoardAdd.Angle = 0F;
            this.btnSignalBoardAdd.BackColor = System.Drawing.Color.Transparent;
            this.btnSignalBoardAdd.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnSignalBoardAdd.DrawGradient = false;
            this.btnSignalBoardAdd.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnSignalBoardAdd.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSignalBoardAdd.ForeColor = System.Drawing.Color.White;
            this.btnSignalBoardAdd.Location = new System.Drawing.Point(285, 744);
            this.btnSignalBoardAdd.Name = "btnSignalBoardAdd";
            this.btnSignalBoardAdd.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnSignalBoardAdd.ShadowColor = System.Drawing.Color.DimGray;
            this.btnSignalBoardAdd.Size = new System.Drawing.Size(48, 23);
            this.btnSignalBoardAdd.StartColor = System.Drawing.Color.White;
            this.btnSignalBoardAdd.TabIndex = 462;
            this.btnSignalBoardAdd.Text = "Add";
            this.btnSignalBoardAdd.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSignalBoardAdd.XOffset = 1F;
            this.btnSignalBoardAdd.YOffset = 1F;
            this.btnSignalBoardAdd.Click += new System.EventHandler(this.btnSignalBoardEvent);
            // 
            // dgSignalBoard
            // 
            this.dgSignalBoard.AllowUserToAddRows = false;
            this.dgSignalBoard.AllowUserToDeleteRows = false;
            this.dgSignalBoard.AllowUserToResizeColumns = false;
            this.dgSignalBoard.AllowUserToResizeRows = false;
            this.dgSignalBoard.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.dgSignalBoard.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgSignalBoard.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgSignalBoard.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgSignalBoard.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColKey,
            this.ColP1,
            this.ColInputCount});
            this.dgSignalBoard.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgSignalBoard.GridColor = System.Drawing.Color.Gainsboro;
            this.dgSignalBoard.Location = new System.Drawing.Point(10, 10);
            this.dgSignalBoard.MultiSelect = false;
            this.dgSignalBoard.Name = "dgSignalBoard";
            this.dgSignalBoard.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgSignalBoard.RowHeadersVisible = false;
            this.dgSignalBoard.RowTemplate.Height = 23;
            this.dgSignalBoard.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgSignalBoard.Size = new System.Drawing.Size(454, 731);
            this.dgSignalBoard.TabIndex = 1;
            this.dgSignalBoard.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgSignalBoard_CellPainting);
            this.dgSignalBoard.SelectionChanged += new System.EventHandler(this.dgSignalBoard_SelectionChanged);
            // 
            // ColKey
            // 
            this.ColKey.HeaderText = "Key";
            this.ColKey.Name = "ColKey";
            this.ColKey.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColKey.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ColKey.Width = 154;
            // 
            // ColP1
            // 
            this.ColP1.HeaderText = "Parameter";
            this.ColP1.Name = "ColP1";
            this.ColP1.ReadOnly = true;
            this.ColP1.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColP1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColInputCount
            // 
            this.ColInputCount.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ColInputCount.HeaderText = "Value";
            this.ColInputCount.Name = "ColInputCount";
            this.ColInputCount.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColInputCount.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // lbEqName
            // 
            this.lbEqName.Angle = 0F;
            this.lbEqName.AutoSize = true;
            this.lbEqName.BackColor = System.Drawing.Color.Transparent;
            this.lbEqName.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.lbEqName.DrawGradient = false;
            this.lbEqName.EndColor = System.Drawing.Color.LightSkyBlue;
            this.lbEqName.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbEqName.ForeColor = System.Drawing.Color.White;
            this.lbEqName.Location = new System.Drawing.Point(13, 10);
            this.lbEqName.Name = "lbEqName";
            this.lbEqName.ShadowColor = System.Drawing.Color.DimGray;
            this.lbEqName.Size = new System.Drawing.Size(152, 25);
            this.lbEqName.StartColor = System.Drawing.Color.White;
            this.lbEqName.TabIndex = 11;
            this.lbEqName.Text = "Module Setting";
            this.lbEqName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbEqName.XOffset = 1F;
            this.lbEqName.YOffset = 1F;
            // 
            // cFrmSysConfigSignalSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(894, 830);
            this.Controls.Add(this.lbEqName);
            this.Controls.Add(this.panel1);
            this.Name = "cFrmSysConfigSignalSetting";
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgSignalBoard)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private Drv.Control.cCtrShadowLabel lbEqName;
        private System.Windows.Forms.DataGridView dgSignalBoard;
        private Drv.Control.cCtrShadowLabel btnSignalBoardSave;
        private Drv.Control.cCtrShadowLabel btnSignalBoardRemove;
        private Drv.Control.cCtrShadowLabel btnSignalBoardAdd;
        private Drv.Control.cCtrShadowLabel btnSignalBoardReLoad;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColKey;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColP1;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColInputCount;

    }
}