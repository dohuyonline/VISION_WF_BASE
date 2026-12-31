namespace VisionBase
{
    partial class cCtrSequenceState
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
            this.lbSeqStayTime = new System.Windows.Forms.Label();
            this.lbSeqRunState = new System.Windows.Forms.Label();
            this.lbSeqName = new System.Windows.Forms.Label();
            this.lbSeqOldStepName = new System.Windows.Forms.Label();
            this.lbSeqStepName = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbSeqStayTime
            // 
            this.lbSeqStayTime.BackColor = System.Drawing.Color.Gainsboro;
            this.lbSeqStayTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbSeqStayTime.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbSeqStayTime.Location = new System.Drawing.Point(435, 0);
            this.lbSeqStayTime.Name = "lbSeqStayTime";
            this.lbSeqStayTime.Size = new System.Drawing.Size(95, 32);
            this.lbSeqStayTime.TabIndex = 501;
            this.lbSeqStayTime.Text = "0";
            this.lbSeqStayTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbSeqRunState
            // 
            this.lbSeqRunState.BackColor = System.Drawing.Color.Gainsboro;
            this.lbSeqRunState.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbSeqRunState.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbSeqRunState.Location = new System.Drawing.Point(341, 0);
            this.lbSeqRunState.Name = "lbSeqRunState";
            this.lbSeqRunState.Size = new System.Drawing.Size(95, 32);
            this.lbSeqRunState.TabIndex = 500;
            this.lbSeqRunState.Text = "0";
            this.lbSeqRunState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbSeqName
            // 
            this.lbSeqName.BackColor = System.Drawing.Color.Gainsboro;
            this.lbSeqName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbSeqName.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbSeqName.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbSeqName.Location = new System.Drawing.Point(-1, 0);
            this.lbSeqName.Name = "lbSeqName";
            this.lbSeqName.Size = new System.Drawing.Size(343, 32);
            this.lbSeqName.TabIndex = 499;
            this.lbSeqName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbSeqName.Click += new System.EventHandler(this.lbAxisKey_Click);
            // 
            // lbSeqOldStepName
            // 
            this.lbSeqOldStepName.BackColor = System.Drawing.Color.Gainsboro;
            this.lbSeqOldStepName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbSeqOldStepName.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbSeqOldStepName.Location = new System.Drawing.Point(528, 0);
            this.lbSeqOldStepName.Name = "lbSeqOldStepName";
            this.lbSeqOldStepName.Size = new System.Drawing.Size(429, 32);
            this.lbSeqOldStepName.TabIndex = 503;
            this.lbSeqOldStepName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbSeqStepName
            // 
            this.lbSeqStepName.BackColor = System.Drawing.Color.Gainsboro;
            this.lbSeqStepName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbSeqStepName.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbSeqStepName.Location = new System.Drawing.Point(956, 0);
            this.lbSeqStepName.Name = "lbSeqStepName";
            this.lbSeqStepName.Size = new System.Drawing.Size(472, 32);
            this.lbSeqStepName.TabIndex = 504;
            this.lbSeqStepName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cCtrSequenceState
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.lbSeqStepName);
            this.Controls.Add(this.lbSeqOldStepName);
            this.Controls.Add(this.lbSeqStayTime);
            this.Controls.Add(this.lbSeqRunState);
            this.Controls.Add(this.lbSeqName);
            this.MinimumSize = new System.Drawing.Size(904, 34);
            this.Name = "cCtrSequenceState";
            this.Size = new System.Drawing.Size(1428, 34);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbSeqOldStepName;
        private System.Windows.Forms.Label lbSeqStayTime;
        private System.Windows.Forms.Label lbSeqRunState;
        private System.Windows.Forms.Label lbSeqName;
        private System.Windows.Forms.Label lbSeqStepName;
    }
}
