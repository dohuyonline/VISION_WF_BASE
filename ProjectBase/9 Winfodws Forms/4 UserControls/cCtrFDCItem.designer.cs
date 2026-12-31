namespace VisionBase
{
    partial class cCtrFDCItem
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new Drv.Control.cCtrTableLayoutPanel();
            this.lblOutputVelue = new System.Windows.Forms.Label();
            this.lblMiddleVelue = new System.Windows.Forms.Label();
            this.lblInputValue = new System.Windows.Forms.Label();
            this.lblItemName = new System.Windows.Forms.Label();
            this.lblFDCNumber = new System.Windows.Forms.Label();
            this.lblItemIndex = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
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
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(330, 25);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // lblOutputVelue
            // 
            this.lblOutputVelue.BackColor = System.Drawing.Color.White;
            this.lblOutputVelue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblOutputVelue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOutputVelue.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOutputVelue.Location = new System.Drawing.Point(273, 0);
            this.lblOutputVelue.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblOutputVelue.Name = "lblOutputVelue";
            this.lblOutputVelue.Size = new System.Drawing.Size(56, 25);
            this.lblOutputVelue.TabIndex = 617;
            this.lblOutputVelue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblOutputVelue.VisibleChanged += new System.EventHandler(this.lblOutputVelue_VisibleChanged);
            // 
            // lblMiddleVelue
            // 
            this.lblMiddleVelue.BackColor = System.Drawing.Color.White;
            this.lblMiddleVelue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMiddleVelue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMiddleVelue.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMiddleVelue.Location = new System.Drawing.Point(217, 0);
            this.lblMiddleVelue.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblMiddleVelue.Name = "lblMiddleVelue";
            this.lblMiddleVelue.Size = new System.Drawing.Size(54, 25);
            this.lblMiddleVelue.TabIndex = 616;
            this.lblMiddleVelue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMiddleVelue.VisibleChanged += new System.EventHandler(this.lblMiddleVelue_VisibleChanged);
            // 
            // lblInputValue
            // 
            this.lblInputValue.BackColor = System.Drawing.Color.White;
            this.lblInputValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblInputValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInputValue.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInputValue.Location = new System.Drawing.Point(161, 0);
            this.lblInputValue.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblInputValue.Name = "lblInputValue";
            this.lblInputValue.Size = new System.Drawing.Size(54, 25);
            this.lblInputValue.TabIndex = 615;
            this.lblInputValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblInputValue.VisibleChanged += new System.EventHandler(this.lblInputValue_VisibleChanged);
            // 
            // lblItemName
            // 
            this.lblItemName.BackColor = System.Drawing.Color.LightGray;
            this.lblItemName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblItemName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblItemName.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemName.Location = new System.Drawing.Point(65, 0);
            this.lblItemName.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Size = new System.Drawing.Size(94, 25);
            this.lblItemName.TabIndex = 614;
            this.lblItemName.Text = "TEMP_CH06";
            this.lblItemName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFDCNumber
            // 
            this.lblFDCNumber.BackColor = System.Drawing.Color.LightGray;
            this.lblFDCNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblFDCNumber.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFDCNumber.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFDCNumber.Location = new System.Drawing.Point(23, 0);
            this.lblFDCNumber.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblFDCNumber.Name = "lblFDCNumber";
            this.lblFDCNumber.Size = new System.Drawing.Size(40, 25);
            this.lblFDCNumber.TabIndex = 613;
            this.lblFDCNumber.Text = "20000";
            this.lblFDCNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblItemIndex
            // 
            this.lblItemIndex.BackColor = System.Drawing.Color.LightGray;
            this.lblItemIndex.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblItemIndex.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblItemIndex.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemIndex.Location = new System.Drawing.Point(1, 0);
            this.lblItemIndex.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblItemIndex.Name = "lblItemIndex";
            this.lblItemIndex.Size = new System.Drawing.Size(20, 25);
            this.lblItemIndex.TabIndex = 612;
            this.lblItemIndex.Text = "6";
            this.lblItemIndex.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cCtrFDCItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "cCtrFDCItem";
            this.Size = new System.Drawing.Size(330, 25);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Drv.Control.cCtrTableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lblItemIndex;
        private System.Windows.Forms.Label lblFDCNumber;
        private System.Windows.Forms.Label lblItemName;
        private System.Windows.Forms.Label lblOutputVelue;
        private System.Windows.Forms.Label lblMiddleVelue;
        private System.Windows.Forms.Label lblInputValue;
    }
}
