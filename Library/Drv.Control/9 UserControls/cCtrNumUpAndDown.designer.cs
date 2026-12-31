namespace Drv.Control
{
    partial class cCtrNumUpAndDown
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(cCtrNumUpAndDown));
            this.pn_6 = new Drv.Control.cCtrDoubleBufferPanel();
            this.lb_Title = new System.Windows.Forms.Label();
            this.lb_value = new Drv.Control.cCtrDoubleBufferLabel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.pn_6.SuspendLayout();
            this.SuspendLayout();
            // 
            // pn_6
            // 
            this.pn_6.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pn_6.BackColor = System.Drawing.Color.White;
            this.pn_6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pn_6.Controls.Add(this.lb_Title);
            this.pn_6.Controls.Add(this.lb_value);
            this.pn_6.Location = new System.Drawing.Point(6, 2);
            this.pn_6.Name = "pn_6";
            this.pn_6.Padding = new System.Windows.Forms.Padding(2);
            this.pn_6.Size = new System.Drawing.Size(345, 74);
            this.pn_6.TabIndex = 147;
            // 
            // lb_Title
            // 
            this.lb_Title.AutoSize = true;
            this.lb_Title.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(40)))), ((int)(((byte)(70)))));
            this.lb_Title.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Title.ForeColor = System.Drawing.Color.White;
            this.lb_Title.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lb_Title.Location = new System.Drawing.Point(5, 5);
            this.lb_Title.Name = "lb_Title";
            this.lb_Title.Size = new System.Drawing.Size(58, 21);
            this.lb_Title.TabIndex = 144;
            this.lb_Title.Text = "타이틀";
            // 
            // lb_value
            // 
            this.lb_value.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(40)))), ((int)(((byte)(70)))));
            this.lb_value.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_value.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lb_value.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_value.ForeColor = System.Drawing.Color.White;
            this.lb_value.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lb_value.Location = new System.Drawing.Point(2, 2);
            this.lb_value.Name = "lb_value";
            this.lb_value.Padding = new System.Windows.Forms.Padding(0, 0, 0, 7);
            this.lb_value.Size = new System.Drawing.Size(339, 68);
            this.lb_value.TabIndex = 145;
            this.lb_value.Text = "0";
            this.lb_value.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.lb_value.Click += new System.EventHandler(this.lb_value_Click);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // button3
            // 
            this.button3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button3.BackgroundImage")));
            this.button3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button3.Location = new System.Drawing.Point(493, 2);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(62, 74);
            this.button3.TabIndex = 151;
            this.button3.UseVisualStyleBackColor = true;
            this.button3.MouseDown += new System.Windows.Forms.MouseEventHandler(this.button1_MouseDown);
            this.button3.MouseUp += new System.Windows.Forms.MouseEventHandler(this.button1_MouseUp);
            // 
            // button4
            // 
            this.button4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button4.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button4.BackgroundImage")));
            this.button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button4.Location = new System.Drawing.Point(425, 2);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(62, 74);
            this.button4.TabIndex = 150;
            this.button4.UseVisualStyleBackColor = true;
            this.button4.MouseDown += new System.Windows.Forms.MouseEventHandler(this.button1_MouseDown);
            this.button4.MouseUp += new System.Windows.Forms.MouseEventHandler(this.button1_MouseUp);
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button2.BackgroundImage")));
            this.button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button2.Location = new System.Drawing.Point(561, 2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(62, 74);
            this.button2.TabIndex = 149;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.button1_MouseDown);
            this.button2.MouseUp += new System.Windows.Forms.MouseEventHandler(this.button1_MouseUp);
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button1.BackgroundImage")));
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button1.Location = new System.Drawing.Point(357, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(62, 74);
            this.button1.TabIndex = 148;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.button1_MouseDown);
            this.button1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.button1_MouseUp);
            // 
            // uctrNumUpAndDown
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.pn_6);
            this.DoubleBuffered = true;
            this.Name = "uctrNumUpAndDown";
            this.Size = new System.Drawing.Size(629, 79);
            this.pn_6.ResumeLayout(false);
            this.pn_6.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Drv.Control.cCtrDoubleBufferPanel pn_6;
        private System.Windows.Forms.Label lb_Title;
        private Drv.Control.cCtrDoubleBufferLabel lb_value;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Timer timer1;
    }
}
