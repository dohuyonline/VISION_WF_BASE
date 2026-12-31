namespace VisionBase
{
    partial class cFrmEcm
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
            this.tbPnEc = new System.Windows.Forms.TableLayoutPanel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.pnTitle = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lblInputValue = new System.Windows.Forms.Label();
            this.lblItemName = new System.Windows.Forms.Label();
            this.lblFDCNumber = new System.Windows.Forms.Label();
            this.panel5.SuspendLayout();
            this.pnTitle.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbPnEc
            // 
            this.tbPnEc.ColumnCount = 3;
            this.tbPnEc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.22222F));
            this.tbPnEc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38.88889F));
            this.tbPnEc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38.88889F));
            this.tbPnEc.Location = new System.Drawing.Point(0, 0);
            this.tbPnEc.Name = "tbPnEc";
            this.tbPnEc.RowCount = 1;
            this.tbPnEc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tbPnEc.Size = new System.Drawing.Size(1650, 34);
            this.tbPnEc.TabIndex = 1;
            // 
            // panel5
            // 
            this.panel5.AutoScroll = true;
            this.panel5.BackColor = System.Drawing.Color.Transparent;
            this.panel5.Controls.Add(this.tbPnEc);
            this.panel5.Location = new System.Drawing.Point(10, 44);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(1694, 829);
            this.panel5.TabIndex = 582;
            // 
            // pnTitle
            // 
            this.pnTitle.BackColor = System.Drawing.Color.Transparent;
            this.pnTitle.Controls.Add(this.tableLayoutPanel1);
            this.pnTitle.Location = new System.Drawing.Point(10, 9);
            this.pnTitle.Name = "pnTitle";
            this.pnTitle.Size = new System.Drawing.Size(1650, 34);
            this.pnTitle.TabIndex = 579;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.22222F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38.88889F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38.88889F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Controls.Add(this.lblInputValue, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblItemName, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblFDCNumber, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1650, 34);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // lblInputValue
            // 
            this.lblInputValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.lblInputValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblInputValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInputValue.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInputValue.Location = new System.Drawing.Point(1008, 0);
            this.lblInputValue.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblInputValue.Name = "lblInputValue";
            this.lblInputValue.Size = new System.Drawing.Size(641, 34);
            this.lblInputValue.TabIndex = 615;
            this.lblInputValue.Text = "VALUE";
            this.lblInputValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblItemName
            // 
            this.lblItemName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.lblItemName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblItemName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblItemName.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemName.Location = new System.Drawing.Point(367, 0);
            this.lblItemName.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Size = new System.Drawing.Size(639, 34);
            this.lblItemName.TabIndex = 614;
            this.lblItemName.Text = "ECNAME";
            this.lblItemName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFDCNumber
            // 
            this.lblFDCNumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.lblFDCNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblFDCNumber.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFDCNumber.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFDCNumber.Location = new System.Drawing.Point(1, 0);
            this.lblFDCNumber.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblFDCNumber.Name = "lblFDCNumber";
            this.lblFDCNumber.Size = new System.Drawing.Size(364, 34);
            this.lblFDCNumber.TabIndex = 613;
            this.lblFDCNumber.Text = "ECID";
            this.lblFDCNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cFrmEcm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;

            this.ClientSize = new System.Drawing.Size(1714, 886);
            this.Controls.Add(this.pnTitle);
            this.Controls.Add(this.panel5);
            this.MaximumSize = new System.Drawing.Size(1714, 886);
            this.Name = "cFrmEcm";
            this.Load += new System.EventHandler(this.cFrmEcm_Load);
            this.panel5.ResumeLayout(false);
            this.pnTitle.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TableLayoutPanel tbPnEc;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel pnTitle;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lblInputValue;
        private System.Windows.Forms.Label lblItemName;
        private System.Windows.Forms.Label lblFDCNumber;
    }
}