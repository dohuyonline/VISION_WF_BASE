namespace Drv.Control
{
    partial class cCtrInputNumber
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
            this.lbText = new System.Windows.Forms.Label();
            this.txtValue = new System.Windows.Forms.TextBox();
            this.lbDn = new System.Windows.Forms.Label();
            this.lbUp = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbText
            // 
            this.lbText.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbText.BackColor = System.Drawing.Color.DarkGray;
            this.lbText.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbText.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lbText.ForeColor = System.Drawing.Color.Black;
            this.lbText.Location = new System.Drawing.Point(-1, -1);
            this.lbText.MinimumSize = new System.Drawing.Size(70, 10);
            this.lbText.Name = "lbText";
            this.lbText.Size = new System.Drawing.Size(98, 51);
            this.lbText.TabIndex = 247;
            this.lbText.Text = "TEXT";
            this.lbText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbText.Click += new System.EventHandler(this.lbText_Click);
            // 
            // txtValue
            // 
            this.txtValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtValue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtValue.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtValue.Location = new System.Drawing.Point(98, 19);
            this.txtValue.Name = "txtValue";
            this.txtValue.Size = new System.Drawing.Size(35, 15);
            this.txtValue.TabIndex = 248;
            this.txtValue.Text = "100";
            this.txtValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtValue.TextChanged += new System.EventHandler(this.txtValue_TextChanged);
            this.txtValue.Leave += new System.EventHandler(this.txtValue_Leave);
            // 
            // lbDn
            // 
            this.lbDn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbDn.BackColor = System.Drawing.Color.DimGray;
            this.lbDn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbDn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lbDn.ForeColor = System.Drawing.Color.Black;
            this.lbDn.Location = new System.Drawing.Point(135, 25);
            this.lbDn.Name = "lbDn";
            this.lbDn.Size = new System.Drawing.Size(30, 25);
            this.lbDn.TabIndex = 251;
            this.lbDn.Text = "▼";
            this.lbDn.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lbDn.Click += new System.EventHandler(this.UpAndDown);
            // 
            // lbUp
            // 
            this.lbUp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbUp.BackColor = System.Drawing.Color.DimGray;
            this.lbUp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbUp.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lbUp.ForeColor = System.Drawing.Color.Black;
            this.lbUp.Location = new System.Drawing.Point(135, -1);
            this.lbUp.Name = "lbUp";
            this.lbUp.Size = new System.Drawing.Size(30, 25);
            this.lbUp.TabIndex = 250;
            this.lbUp.Text = "▲";
            this.lbUp.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lbUp.Click += new System.EventHandler(this.UpAndDown);
            // 
            // cCtrInputNumber
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.lbDn);
            this.Controls.Add(this.lbUp);
            this.Controls.Add(this.lbText);
            this.Controls.Add(this.txtValue);
            this.Name = "cCtrInputNumber";
            this.Size = new System.Drawing.Size(163, 49);
            this.Load += new System.EventHandler(this.cCtrInputNumber_Load);
            this.Click += new System.EventHandler(this.cCtrInputNumber_Click);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbDn;
        private System.Windows.Forms.Label lbUp;
        private System.Windows.Forms.Label lbText;
        private System.Windows.Forms.TextBox txtValue;
    }
}
