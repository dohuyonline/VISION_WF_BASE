namespace VisionBase
{
    partial class cCtrSignalControl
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
            this.picStateLamp = new System.Windows.Forms.PictureBox();
            this.DropDownTimer = new System.Windows.Forms.Timer(this.components);
            this.txtEdit = new System.Windows.Forms.TextBox();
            this.lbText = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picStateLamp)).BeginInit();
            this.SuspendLayout();
            // 
            // picStateLamp
            // 
            this.picStateLamp.BackgroundImage = global::VisionBase.Properties.Resources._Gray;
            this.picStateLamp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.picStateLamp.Dock = System.Windows.Forms.DockStyle.Left;
            this.picStateLamp.Location = new System.Drawing.Point(0, 0);
            this.picStateLamp.Name = "picStateLamp";
            this.picStateLamp.Size = new System.Drawing.Size(45, 40);
            this.picStateLamp.TabIndex = 0;
            this.picStateLamp.TabStop = false;
            this.picStateLamp.Click += new System.EventHandler(this.lbText_Click);
            this.picStateLamp.MouseDown += new System.Windows.Forms.MouseEventHandler(this.picStateLamp_MouseDown);
            this.picStateLamp.MouseMove += new System.Windows.Forms.MouseEventHandler(this.picStateLamp_MouseMove);
            this.picStateLamp.MouseUp += new System.Windows.Forms.MouseEventHandler(this.picStateLamp_MouseUp);
            // 
            // txtEdit
            // 
            this.txtEdit.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEdit.Location = new System.Drawing.Point(45, 0);
            this.txtEdit.Multiline = true;
            this.txtEdit.Name = "txtEdit";
            this.txtEdit.Size = new System.Drawing.Size(129, 40);
            this.txtEdit.TabIndex = 4;
            this.txtEdit.Visible = false;
            this.txtEdit.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox1_KeyDown);
            // 
            // lbText
            // 
            this.lbText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbText.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbText.Location = new System.Drawing.Point(45, 0);
            this.lbText.Name = "lbText";
            this.lbText.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbText.Size = new System.Drawing.Size(129, 40);
            this.lbText.TabIndex = 6;
            this.lbText.Text = "Spare";
            this.lbText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbText.Click += new System.EventHandler(this.lbText_Click);
            this.lbText.MouseDown += new System.Windows.Forms.MouseEventHandler(this.picStateLamp_MouseDown);
            this.lbText.MouseMove += new System.Windows.Forms.MouseEventHandler(this.picStateLamp_MouseMove);
            this.lbText.MouseUp += new System.Windows.Forms.MouseEventHandler(this.picStateLamp_MouseUp);
            // 
            // cCtrSignalControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.lbText);
            this.Controls.Add(this.picStateLamp);
            this.Controls.Add(this.txtEdit);
            this.DoubleBuffered = true;
            this.Name = "cCtrSignalControl";
            this.Size = new System.Drawing.Size(174, 40);
            this.ContextMenuStripChanged += new System.EventHandler(this.ctrSignalControl_ContextMenuStripChanged);
            ((System.ComponentModel.ISupportInitialize)(this.picStateLamp)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picStateLamp;
        private System.Windows.Forms.Timer DropDownTimer;
        private System.Windows.Forms.TextBox txtEdit;
        private System.Windows.Forms.Label lbText;
    }
}
