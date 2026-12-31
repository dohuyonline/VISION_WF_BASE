
namespace Drv.Control
{
    partial class cCtrOffset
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(cCtrOffset));
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.pn_6 = new Drv.Control.cCtrDoubleBufferPanel();
            this.lbPosition = new Drv.Control.cCtrDoubleBufferLabel();
            this.lbE = new Drv.Control.cCtrDoubleBufferLabel();
            this.lbP = new Drv.Control.cCtrDoubleBufferLabel();
            this.lbDefault = new Drv.Control.cCtrDoubleBufferLabel();
            this.lb_Title = new System.Windows.Forms.Label();
            this.lb_value = new Drv.Control.cCtrDoubleBufferLabel();
            this.pn_6.SuspendLayout();
            this.SuspendLayout();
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
            this.button3.Location = new System.Drawing.Point(618, 2);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(62, 37);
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
            this.button4.Location = new System.Drawing.Point(550, 2);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(62, 37);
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
            this.button2.Location = new System.Drawing.Point(686, 2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(62, 37);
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
            this.button1.Location = new System.Drawing.Point(482, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(62, 37);
            this.button1.TabIndex = 148;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.button1_MouseDown);
            this.button1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.button1_MouseUp);
            // 
            // pn_6
            // 
            this.pn_6.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pn_6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(40)))), ((int)(((byte)(70)))));
            this.pn_6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pn_6.Controls.Add(this.lbPosition);
            this.pn_6.Controls.Add(this.lbE);
            this.pn_6.Controls.Add(this.lbP);
            this.pn_6.Controls.Add(this.lbDefault);
            this.pn_6.Controls.Add(this.lb_Title);
            this.pn_6.Controls.Add(this.lb_value);
            this.pn_6.Location = new System.Drawing.Point(6, 2);
            this.pn_6.Name = "pn_6";
            this.pn_6.Padding = new System.Windows.Forms.Padding(2);
            this.pn_6.Size = new System.Drawing.Size(470, 37);
            this.pn_6.TabIndex = 147;
            // 
            // lbPosition
            // 
            this.lbPosition.AutoSize = true;
            this.lbPosition.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(40)))), ((int)(((byte)(70)))));
            this.lbPosition.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbPosition.ForeColor = System.Drawing.Color.White;
            this.lbPosition.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbPosition.Location = new System.Drawing.Point(446, 3);
            this.lbPosition.Name = "lbPosition";
            this.lbPosition.Padding = new System.Windows.Forms.Padding(0, 0, 0, 7);
            this.lbPosition.Size = new System.Drawing.Size(19, 28);
            this.lbPosition.TabIndex = 149;
            this.lbPosition.Text = "0";
            this.lbPosition.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbE
            // 
            this.lbE.AutoSize = true;
            this.lbE.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(40)))), ((int)(((byte)(70)))));
            this.lbE.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbE.ForeColor = System.Drawing.Color.White;
            this.lbE.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbE.Location = new System.Drawing.Point(425, 3);
            this.lbE.Name = "lbE";
            this.lbE.Padding = new System.Windows.Forms.Padding(0, 0, 0, 7);
            this.lbE.Size = new System.Drawing.Size(21, 28);
            this.lbE.TabIndex = 148;
            this.lbE.Text = "=";
            this.lbE.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbP
            // 
            this.lbP.AutoSize = true;
            this.lbP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(40)))), ((int)(((byte)(70)))));
            this.lbP.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbP.ForeColor = System.Drawing.Color.White;
            this.lbP.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbP.Location = new System.Drawing.Point(375, 3);
            this.lbP.Name = "lbP";
            this.lbP.Padding = new System.Windows.Forms.Padding(0, 0, 0, 7);
            this.lbP.Size = new System.Drawing.Size(21, 28);
            this.lbP.TabIndex = 147;
            this.lbP.Text = "+";
            this.lbP.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbDefault
            // 
            this.lbDefault.AutoSize = true;
            this.lbDefault.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(40)))), ((int)(((byte)(70)))));
            this.lbDefault.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbDefault.ForeColor = System.Drawing.Color.White;
            this.lbDefault.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbDefault.Location = new System.Drawing.Point(356, 3);
            this.lbDefault.Name = "lbDefault";
            this.lbDefault.Padding = new System.Windows.Forms.Padding(0, 0, 0, 7);
            this.lbDefault.Size = new System.Drawing.Size(19, 28);
            this.lbDefault.TabIndex = 146;
            this.lbDefault.Text = "0";
            this.lbDefault.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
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
            this.lb_value.AutoSize = true;
            this.lb_value.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(40)))), ((int)(((byte)(70)))));
            this.lb_value.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_value.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_value.ForeColor = System.Drawing.Color.White;
            this.lb_value.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lb_value.Location = new System.Drawing.Point(396, 3);
            this.lb_value.Name = "lb_value";
            this.lb_value.Padding = new System.Windows.Forms.Padding(0, 0, 0, 7);
            this.lb_value.Size = new System.Drawing.Size(31, 30);
            this.lb_value.TabIndex = 145;
            this.lb_value.Text = "(0)";
            this.lb_value.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lb_value.Click += new System.EventHandler(this.lb_value_Click);
            // 
            // uctrOffset
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.pn_6);
            this.DoubleBuffered = true;
            this.Name = "uctrOffset";
            this.Size = new System.Drawing.Size(754, 42);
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
        private Drv.Control.cCtrDoubleBufferLabel lbPosition;
        private Drv.Control.cCtrDoubleBufferLabel lbE;
        private Drv.Control.cCtrDoubleBufferLabel lbP;
        private Drv.Control.cCtrDoubleBufferLabel lbDefault;
    }
}
