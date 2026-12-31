namespace Drv.Control
{
    partial class cCtrDateTime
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
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbYear = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lbMonth = new System.Windows.Forms.Label();
            this.lbDay = new System.Windows.Forms.Label();
            this.lbHour = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lbMinute = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbYear
            // 
            this.lbYear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbYear.AutoSize = true;
            this.lbYear.BackColor = System.Drawing.Color.Transparent;
            this.lbYear.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbYear.ForeColor = System.Drawing.Color.White;
            this.lbYear.Location = new System.Drawing.Point(3, 3);
            this.lbYear.Name = "lbYear";
            this.lbYear.Size = new System.Drawing.Size(46, 21);
            this.lbYear.TabIndex = 194;
            this.lbYear.Text = "2018";
            this.lbYear.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbYear.Click += new System.EventHandler(this.TimeClickEvent);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(49, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(11, 21);
            this.label1.TabIndex = 195;
            this.label1.Text = "-";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(88, 3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(11, 21);
            this.label2.TabIndex = 196;
            this.label2.Text = "-";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbMonth
            // 
            this.lbMonth.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbMonth.AutoSize = true;
            this.lbMonth.BackColor = System.Drawing.Color.Transparent;
            this.lbMonth.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbMonth.ForeColor = System.Drawing.Color.White;
            this.lbMonth.Location = new System.Drawing.Point(60, 3);
            this.lbMonth.Name = "lbMonth";
            this.lbMonth.Size = new System.Drawing.Size(28, 21);
            this.lbMonth.TabIndex = 197;
            this.lbMonth.Text = "01";
            this.lbMonth.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbMonth.Click += new System.EventHandler(this.TimeClickEvent);
            // 
            // lbDay
            // 
            this.lbDay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbDay.AutoSize = true;
            this.lbDay.BackColor = System.Drawing.Color.Transparent;
            this.lbDay.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbDay.ForeColor = System.Drawing.Color.White;
            this.lbDay.Location = new System.Drawing.Point(99, 3);
            this.lbDay.Name = "lbDay";
            this.lbDay.Size = new System.Drawing.Size(28, 21);
            this.lbDay.TabIndex = 198;
            this.lbDay.Text = "01";
            this.lbDay.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbDay.Click += new System.EventHandler(this.TimeClickEvent);
            // 
            // lbHour
            // 
            this.lbHour.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbHour.AutoSize = true;
            this.lbHour.BackColor = System.Drawing.Color.Transparent;
            this.lbHour.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbHour.ForeColor = System.Drawing.Color.White;
            this.lbHour.Location = new System.Drawing.Point(141, 3);
            this.lbHour.Name = "lbHour";
            this.lbHour.Size = new System.Drawing.Size(28, 21);
            this.lbHour.TabIndex = 199;
            this.lbHour.Text = "00";
            this.lbHour.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbHour.Click += new System.EventHandler(this.TimeClickEvent);
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(169, 3);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(11, 21);
            this.label6.TabIndex = 200;
            this.label6.Text = ":";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbMin
            // 
            this.lbMinute.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbMinute.AutoSize = true;
            this.lbMinute.BackColor = System.Drawing.Color.Transparent;
            this.lbMinute.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbMinute.ForeColor = System.Drawing.Color.White;
            this.lbMinute.Location = new System.Drawing.Point(180, 3);
            this.lbMinute.Name = "lbMin";
            this.lbMinute.Size = new System.Drawing.Size(28, 21);
            this.lbMinute.TabIndex = 201;
            this.lbMinute.Text = "00";
            this.lbMinute.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbMinute.Click += new System.EventHandler(this.TimeClickEvent);
            // 
            // uctrDateTime
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(36)))), ((int)(((byte)(62)))));
            this.Controls.Add(this.lbMinute);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lbHour);
            this.Controls.Add(this.lbDay);
            this.Controls.Add(this.lbMonth);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbYear);
            this.Name = "uctrDateTime";
            this.Size = new System.Drawing.Size(210, 29);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbYear;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbMonth;
        private System.Windows.Forms.Label lbDay;
        private System.Windows.Forms.Label lbHour;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lbMinute;
    }
}
