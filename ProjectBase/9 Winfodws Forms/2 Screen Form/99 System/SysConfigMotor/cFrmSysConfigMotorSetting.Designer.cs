namespace VisionBase
{
    partial class cFrmSysConfigMotorSetting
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
            this.dgMotionBoard = new System.Windows.Forms.DataGridView();
            this.ColKey = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColParameterName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColParameterValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnSignalBoardReLoad = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnSignalBoardSave = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnSignalBoardRemove = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnSignalBoardAdd = new Drv.Control.cCtrShadowLabel(this.components);
            this.lbEqName = new Drv.Control.cCtrShadowLabel(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgMotionBoard)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.dgMotionBoard);
            this.panel1.Controls.Add(this.btnSignalBoardReLoad);
            this.panel1.Controls.Add(this.btnSignalBoardSave);
            this.panel1.Controls.Add(this.btnSignalBoardRemove);
            this.panel1.Controls.Add(this.btnSignalBoardAdd);
            this.panel1.Location = new System.Drawing.Point(18, 38);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(10);
            this.panel1.Size = new System.Drawing.Size(863, 779);
            this.panel1.TabIndex = 10;
            // 
            // dgMotionBoard
            // 
            this.dgMotionBoard.AllowUserToAddRows = false;
            this.dgMotionBoard.AllowUserToDeleteRows = false;
            this.dgMotionBoard.AllowUserToResizeColumns = false;
            this.dgMotionBoard.AllowUserToResizeRows = false;
            this.dgMotionBoard.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.dgMotionBoard.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgMotionBoard.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgMotionBoard.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgMotionBoard.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColKey,
            this.ColParameterName,
            this.ColParameterValue});
            this.dgMotionBoard.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgMotionBoard.GridColor = System.Drawing.Color.Gainsboro;
            this.dgMotionBoard.Location = new System.Drawing.Point(10, 10);
            this.dgMotionBoard.MultiSelect = false;
            this.dgMotionBoard.Name = "dgMotionBoard";
            this.dgMotionBoard.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgMotionBoard.RowHeadersVisible = false;
            this.dgMotionBoard.RowTemplate.Height = 23;
            this.dgMotionBoard.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgMotionBoard.Size = new System.Drawing.Size(841, 731);
            this.dgMotionBoard.TabIndex = 466;
            this.dgMotionBoard.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgSignalBoard_CellPainting);
            this.dgMotionBoard.SelectionChanged += new System.EventHandler(this.dgSignalBoard_SelectionChanged);
            // 
            // ColKey
            // 
            this.ColKey.HeaderText = "Key";
            this.ColKey.Name = "ColKey";
            this.ColKey.Width = 200;
            // 
            // ColParameterName
            // 
            this.ColParameterName.HeaderText = "Parameter Name";
            this.ColParameterName.Name = "ColParameterName";
            this.ColParameterName.ReadOnly = true;
            this.ColParameterName.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColParameterName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ColParameterName.Width = 200;
            // 
            // ColParameterValue
            // 
            this.ColParameterValue.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ColParameterValue.HeaderText = "Parameter Value";
            this.ColParameterValue.Name = "ColParameterValue";
            this.ColParameterValue.Resizable = System.Windows.Forms.DataGridViewTriState.False;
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
            this.btnSignalBoardReLoad.Location = new System.Drawing.Point(602, 744);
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
            this.btnSignalBoardSave.Location = new System.Drawing.Point(799, 744);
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
            this.btnSignalBoardRemove.Location = new System.Drawing.Point(720, 744);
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
            this.btnSignalBoardAdd.Location = new System.Drawing.Point(672, 744);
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
            // frmSysConfigMotorSetting2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(894, 830);
            this.Controls.Add(this.lbEqName);
            this.Controls.Add(this.panel1);
            this.Name = "frmSysConfigMotorSetting2";
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgMotionBoard)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private Drv.Control.cCtrShadowLabel lbEqName;
        private Drv.Control.cCtrShadowLabel btnSignalBoardSave;
        private Drv.Control.cCtrShadowLabel btnSignalBoardRemove;
        private Drv.Control.cCtrShadowLabel btnSignalBoardAdd;
        private Drv.Control.cCtrShadowLabel btnSignalBoardReLoad;
        private System.Windows.Forms.DataGridView dgMotionBoard;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColKey;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColParameterName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColParameterValue;

    }
}