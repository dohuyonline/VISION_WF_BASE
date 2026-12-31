namespace VisionBase

{
    partial class cPopupLight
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
            this.components = new System.ComponentModel.Container();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnClose = new Drv.Control.cCtrShadowLabel(this.components);
            this.panel15 = new System.Windows.Forms.Panel();
            this.lbLightValue = new Drv.Control.cCtrInputNumber();
            this.lbOff = new Drv.Control.cCtrEffectLabel();
            this.lbOn = new Drv.Control.cCtrEffectLabel();
            this.lbTitle = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panel3.SuspendLayout();
            this.panel15.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.panel3.Controls.Add(this.btnClose);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.panel3.Location = new System.Drawing.Point(0, 165);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(467, 67);
            this.panel3.TabIndex = 512;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Angle = 0F;
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnClose.DrawGradient = false;
            this.btnClose.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnClose.Font = new System.Drawing.Font("Malgun Gothic", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(363, 8);
            this.btnClose.Name = "btnClose";
            this.btnClose.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnClose.ShadowColor = System.Drawing.Color.DimGray;
            this.btnClose.Size = new System.Drawing.Size(97, 47);
            this.btnClose.StartColor = System.Drawing.Color.White;
            this.btnClose.TabIndex = 614;
            this.btnClose.Text = "Close";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClose.XOffset = 1F;
            this.btnClose.YOffset = 1F;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // panel15
            // 
            this.panel15.BackColor = System.Drawing.Color.Silver;
            this.panel15.Controls.Add(this.lbLightValue);
            this.panel15.Controls.Add(this.lbOff);
            this.panel15.Controls.Add(this.lbOn);
            this.panel15.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel15.Location = new System.Drawing.Point(0, 45);
            this.panel15.Name = "panel15";
            this.panel15.Size = new System.Drawing.Size(467, 187);
            this.panel15.TabIndex = 514;
            // 
            // lbLightValue
            // 
            this.lbLightValue.BackColor = System.Drawing.Color.White;
            this.lbLightValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbLightValue.DecimalPlaces = 0;
            this.lbLightValue.Increment = 1D;
            this.lbLightValue.Location = new System.Drawing.Point(166, 12);
            this.lbLightValue.Max = 255D;
            this.lbLightValue.Min = 0D;
            this.lbLightValue.Name = "lbLightValue";
            this.lbLightValue.Size = new System.Drawing.Size(137, 49);
            this.lbLightValue.TabIndex = 82;
            this.lbLightValue.Title = "Value";
            this.lbLightValue.Value = 0D;
            this.lbLightValue.Load += new System.EventHandler(this.cCtrInputNumber2_Load);
            // 
            // lbOff
            // 
            this.lbOff.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.lbOff.DirectionVertical = false;
            this.lbOff.EndGradientColor = System.Drawing.Color.LightGray;
            this.lbOff.Font = new System.Drawing.Font("Malgun Gothic", 8.25F);
            this.lbOff.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.lbOff.IsButtonStyle = false;
            this.lbOff.IsNormalClose = false;
            this.lbOff.Location = new System.Drawing.Point(237, 73);
            this.lbOff.Name = "lbOff";
            this.lbOff.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lbOff.Size = new System.Drawing.Size(140, 37);
            this.lbOff.StartGradientColor = System.Drawing.Color.White;
            this.lbOff.TabIndex = 81;
            this.lbOff.Text = "ALL OFF";
            this.lbOff.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbOff.Click += new System.EventHandler(this.lbOff_Click);
            // 
            // lbOn
            // 
            this.lbOn.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.lbOn.DirectionVertical = false;
            this.lbOn.EndGradientColor = System.Drawing.Color.LightGray;
            this.lbOn.Font = new System.Drawing.Font("Malgun Gothic", 8.25F);
            this.lbOn.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.lbOn.IsButtonStyle = false;
            this.lbOn.IsNormalClose = false;
            this.lbOn.Location = new System.Drawing.Point(91, 73);
            this.lbOn.Name = "lbOn";
            this.lbOn.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lbOn.Size = new System.Drawing.Size(140, 37);
            this.lbOn.StartGradientColor = System.Drawing.Color.White;
            this.lbOn.TabIndex = 80;
            this.lbOn.Text = "ALL ON";
            this.lbOn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbOn.Click += new System.EventHandler(this.lbOn_Click);
            // 
            // lbTitle
            // 
            this.lbTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.lbTitle.Cursor = System.Windows.Forms.Cursors.Default;
            this.lbTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbTitle.Font = new System.Drawing.Font("Calibri", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel, ((byte)(0)));
            this.lbTitle.ForeColor = System.Drawing.Color.Yellow;
            this.lbTitle.Location = new System.Drawing.Point(0, 0);
            this.lbTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lbTitle.Name = "lbTitle";
            this.lbTitle.Size = new System.Drawing.Size(467, 45);
            this.lbTitle.TabIndex = 513;
            this.lbTitle.Text = "BACK LIGHT";
            this.lbTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbTitle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.lbTitle_MouseDown);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 500;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // cPopupLight
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel15);
            this.Controls.Add(this.lbTitle);
            this.Name = "cPopupLight";
            this.Size = new System.Drawing.Size(467, 232);
            this.panel3.ResumeLayout(false);
            this.panel15.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel3;
        private Drv.Control.cCtrShadowLabel btnClose;
        private System.Windows.Forms.Panel panel15;
        private System.Windows.Forms.Label lbTitle;
        private System.Windows.Forms.Timer timer1;
        private Drv.Control.cCtrEffectLabel lbOff;
        private Drv.Control.cCtrEffectLabel lbOn;
        private Drv.Control.cCtrInputNumber lbLightValue;
    }
}
