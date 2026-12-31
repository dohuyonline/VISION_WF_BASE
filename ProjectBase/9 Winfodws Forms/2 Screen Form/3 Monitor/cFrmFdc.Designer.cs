namespace VisionBase
{
    partial class cFrmFdc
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
            this.pnTitle = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lblOutputVelue = new System.Windows.Forms.Label();
            this.lblMiddleVelue = new System.Windows.Forms.Label();
            this.lblInputValue = new System.Windows.Forms.Label();
            this.lblItemName = new System.Windows.Forms.Label();
            this.lblFDCNumber = new System.Windows.Forms.Label();
            this.lblItemIndex = new System.Windows.Forms.Label();
            this.pnSemStatus = new Drv.Control.cCtrDoubleBufferPanel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.pnTitle.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.pnSemStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnTitle
            // 
            this.pnTitle.Controls.Add(this.tableLayoutPanel1);
            this.pnTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnTitle.Location = new System.Drawing.Point(0, 0);
            this.pnTitle.Name = "pnTitle";
            this.pnTitle.Size = new System.Drawing.Size(1894, 34);
            this.pnTitle.TabIndex = 573;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 6;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 6.831988F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.97726F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 29.27995F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.97027F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.97027F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.97027F));
            this.tableLayoutPanel1.Controls.Add(this.lblOutputVelue, 5, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblMiddleVelue, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblInputValue, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblItemName, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblFDCNumber, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblItemIndex, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1894, 34);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // lblOutputVelue
            // 
            this.lblOutputVelue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.lblOutputVelue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblOutputVelue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOutputVelue.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOutputVelue.Location = new System.Drawing.Point(1571, 0);
            this.lblOutputVelue.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblOutputVelue.Name = "lblOutputVelue";
            this.lblOutputVelue.Size = new System.Drawing.Size(322, 34);
            this.lblOutputVelue.TabIndex = 617;
            this.lblOutputVelue.Text = "OUTPUT";
            this.lblOutputVelue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMiddleVelue
            // 
            this.lblMiddleVelue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.lblMiddleVelue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMiddleVelue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMiddleVelue.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMiddleVelue.Location = new System.Drawing.Point(1250, 0);
            this.lblMiddleVelue.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblMiddleVelue.Name = "lblMiddleVelue";
            this.lblMiddleVelue.Size = new System.Drawing.Size(319, 34);
            this.lblMiddleVelue.TabIndex = 616;
            this.lblMiddleVelue.Text = "MIDDLE";
            this.lblMiddleVelue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblInputValue
            // 
            this.lblInputValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.lblInputValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblInputValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInputValue.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInputValue.Location = new System.Drawing.Point(929, 0);
            this.lblInputValue.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblInputValue.Name = "lblInputValue";
            this.lblInputValue.Size = new System.Drawing.Size(319, 34);
            this.lblInputValue.TabIndex = 615;
            this.lblInputValue.Text = "INPUT";
            this.lblInputValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblItemName
            // 
            this.lblItemName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.lblItemName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblItemName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblItemName.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemName.Location = new System.Drawing.Point(375, 0);
            this.lblItemName.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Size = new System.Drawing.Size(552, 34);
            this.lblItemName.TabIndex = 614;
            this.lblItemName.Text = "SVNAME";
            this.lblItemName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFDCNumber
            // 
            this.lblFDCNumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.lblFDCNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblFDCNumber.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFDCNumber.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFDCNumber.Location = new System.Drawing.Point(130, 0);
            this.lblFDCNumber.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblFDCNumber.Name = "lblFDCNumber";
            this.lblFDCNumber.Size = new System.Drawing.Size(243, 34);
            this.lblFDCNumber.TabIndex = 613;
            this.lblFDCNumber.Text = "SVID";
            this.lblFDCNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblItemIndex
            // 
            this.lblItemIndex.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.lblItemIndex.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblItemIndex.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblItemIndex.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemIndex.Location = new System.Drawing.Point(1, 0);
            this.lblItemIndex.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblItemIndex.Name = "lblItemIndex";
            this.lblItemIndex.Size = new System.Drawing.Size(127, 34);
            this.lblItemIndex.TabIndex = 612;
            this.lblItemIndex.Text = "ID";
            this.lblItemIndex.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnSemStatus
            // 
            this.pnSemStatus.AutoScroll = true;
            this.pnSemStatus.AutoSize = true;
            this.pnSemStatus.BackColor = System.Drawing.Color.Transparent;
            this.pnSemStatus.Controls.Add(this.pnTitle);
            this.pnSemStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnSemStatus.Location = new System.Drawing.Point(10, 10);
            this.pnSemStatus.Name = "pnSemStatus";
            this.pnSemStatus.Size = new System.Drawing.Size(1894, 886);
            this.pnSemStatus.TabIndex = 574;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // cFrmFdc
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;

            this.ClientSize = new System.Drawing.Size(1914, 906);
            this.Controls.Add(this.pnSemStatus);
            this.MaximumSize = new System.Drawing.Size(1914, 906);
            this.Name = "cFrmFdc";
            this.pnTitle.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.pnSemStatus.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnTitle;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lblOutputVelue;
        private System.Windows.Forms.Label lblMiddleVelue;
        private System.Windows.Forms.Label lblInputValue;
        private System.Windows.Forms.Label lblItemName;
        private System.Windows.Forms.Label lblFDCNumber;
        private System.Windows.Forms.Label lblItemIndex;
        private Drv.Control.cCtrDoubleBufferPanel pnSemStatus;
        private System.Windows.Forms.Timer timer1;
    }
}