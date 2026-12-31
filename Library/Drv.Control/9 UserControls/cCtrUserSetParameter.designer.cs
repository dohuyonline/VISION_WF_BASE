namespace Drv.Control
{
    partial class cCtrUserSetParameter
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
            this.components = new System.ComponentModel.Container();
            this.Title = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.TBtn = new Drv.Control.cCtrValueButton();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.SuspendLayout();
            // 
            // Title
            // 
            this.Title.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Title.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(219)))), ((int)(((byte)(235)))));
            this.Title.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Title.Location = new System.Drawing.Point(3, 2);
            this.Title.MinimumSize = new System.Drawing.Size(491, 40);
            this.Title.Name = "Title";
            this.Title.Size = new System.Drawing.Size(491, 40);
            this.Title.TabIndex = 1;
            this.Title.Text = "label1";
            this.Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.label1.Font = new System.Drawing.Font("HY헤드라인M", 14.25F);
            this.label1.Location = new System.Drawing.Point(0, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(700, 1);
            this.label1.TabIndex = 2;
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TBtn
            // 
            this.TBtn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TBtn.BackColor = System.Drawing.Color.Transparent;
            this.TBtn.BaseColor = System.Drawing.Color.White;
            this.TBtn.DecimalPlaces = 4;
            this.TBtn.DescriptionImage = null;
            this.TBtn.DescriptionText = "";
            this.TBtn.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.TBtn.Image = null;
            this.TBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.TBtn.ImageButtonState = Drv.Control.eImageButtonState.None;
            this.TBtn.ImageButtonStyle = Drv.Control.eImageButtonStyle.Default;
            this.TBtn.ImageSize = new System.Drawing.Size(32, 32);
            this.TBtn.InnerColor = System.Drawing.Color.White;
            this.TBtn.IsNoneText = false;
            this.TBtn.Location = new System.Drawing.Point(500, 2);
            this.TBtn.Max = 0D;
            this.TBtn.Min = 0D;
            this.TBtn.MinimumSize = new System.Drawing.Size(200, 40);
            this.TBtn.Name = "TBtn";
            this.TBtn.OuterColor = System.Drawing.Color.DimGray;
            this.TBtn.PadType = Drv.Control.ePadType.None;
            this.TBtn.Radius = 5;
            this.TBtn.Size = new System.Drawing.Size(200, 40);
            this.TBtn.TabIndex = 0;
            this.TBtn.Text = "0";
            this.TBtn.Unit = "";
            this.TBtn.UseUnitFormat = false;
            this.TBtn.UseVisualStyleBackColor = false;
            this.TBtn.Value = 0D;
            // 
            // cCtrUserSetParameter
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Title);
            this.Controls.Add(this.TBtn);
            this.DoubleBuffered = true;
            this.MaximumSize = new System.Drawing.Size(900, 50);
            this.Name = "cCtrUserSetParameter";
            this.Size = new System.Drawing.Size(700, 50);
            this.Load += new System.EventHandler(this.UserSetParameter_Load);
            this.ResumeLayout(false);

        }

        #endregion

        public cCtrValueButton TBtn;
        public System.Windows.Forms.Label Title;
        public System.Windows.Forms.Label label1;
        private System.Windows.Forms.ToolTip toolTip1;

    }
}
