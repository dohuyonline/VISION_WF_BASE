namespace VisionBase
{
    partial class cPopupBase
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

            this.pnPopupMain = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // pnPopupMain
            // 
            this.pnPopupMain.BackColor = System.Drawing.Color.LightGray;
            this.pnPopupMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnPopupMain.Location = new System.Drawing.Point(10, 10);
            this.pnPopupMain.Name = "pnPopupMain";
            this.pnPopupMain.Size = new System.Drawing.Size(396, 287);
            this.pnPopupMain.TabIndex = 1;
            // 
            // PopupBase
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.DimGray;
            this.ClientSize = new System.Drawing.Size(418, 307);
            this.Controls.Add(this.pnPopupMain);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MinimumSize = new System.Drawing.Size(151, 150);
            this.Name = "PopupBase";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Shown += new System.EventHandler(this.PopupBase_Shown);
            this.VisibleChanged += new System.EventHandler(this.PopupBase_VisibleChanged);
            this.ResumeLayout(false);

        }

        #endregion


        protected System.Windows.Forms.Panel pnPopupMain;
    }
}
