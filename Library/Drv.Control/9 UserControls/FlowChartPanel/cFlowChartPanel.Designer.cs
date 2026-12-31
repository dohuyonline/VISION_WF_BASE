namespace FlowChartPanel
{
    partial class cFlowChartPanel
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(cFlowChartPanel));
            this.txtName = new System.Windows.Forms.TextBox();
            this.pnEditIO = new System.Windows.Forms.Panel();
            this.chbOnOff = new System.Windows.Forms.CheckBox();
            this.btnSaveExit = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.numTimeout = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pnEditButton = new System.Windows.Forms.Panel();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.numTimeDelay = new System.Windows.Forms.NumericUpDown();
            this.picBack = new System.Windows.Forms.PictureBox();
            this.pnEditIO.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).BeginInit();
            this.pnEditButton.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTimeDelay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBack)).BeginInit();
            this.SuspendLayout();
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(45, 617);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(146, 21);
            this.txtName.TabIndex = 159;
            this.txtName.Visible = false;
            // 
            // pnEditIO
            // 
            this.pnEditIO.BackColor = System.Drawing.Color.White;
            this.pnEditIO.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnEditIO.Controls.Add(this.chbOnOff);
            this.pnEditIO.Controls.Add(this.btnSaveExit);
            this.pnEditIO.Controls.Add(this.btnSave);
            this.pnEditIO.Controls.Add(this.numTimeout);
            this.pnEditIO.Controls.Add(this.label3);
            this.pnEditIO.Controls.Add(this.label2);
            this.pnEditIO.Location = new System.Drawing.Point(313, 164);
            this.pnEditIO.Name = "pnEditIO";
            this.pnEditIO.Size = new System.Drawing.Size(204, 96);
            this.pnEditIO.TabIndex = 160;
            this.pnEditIO.Visible = false;
            // 
            // chbOnOff
            // 
            this.chbOnOff.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.chbOnOff.Appearance = System.Windows.Forms.Appearance.Button;
            this.chbOnOff.BackColor = System.Drawing.Color.GreenYellow;
            this.chbOnOff.Location = new System.Drawing.Point(74, 30);
            this.chbOnOff.Name = "chbOnOff";
            this.chbOnOff.Size = new System.Drawing.Size(120, 24);
            this.chbOnOff.TabIndex = 174;
            this.chbOnOff.Text = "ON";
            this.chbOnOff.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chbOnOff.UseVisualStyleBackColor = false;
            this.chbOnOff.CheckedChanged += new System.EventHandler(this.chbOnOffCheckedChanged);
            // 
            // btnSaveExit
            // 
            this.btnSaveExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveExit.BackColor = System.Drawing.Color.Transparent;
            this.btnSaveExit.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSaveExit.BackgroundImage")));
            this.btnSaveExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSaveExit.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSaveExit.Location = new System.Drawing.Point(143, 58);
            this.btnSaveExit.Name = "btnSaveExit";
            this.btnSaveExit.Size = new System.Drawing.Size(51, 32);
            this.btnSaveExit.TabIndex = 173;
            this.btnSaveExit.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnSaveExit.UseVisualStyleBackColor = false;
            this.btnSaveExit.Click += new System.EventHandler(this.btnSaveExit_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSave.BackgroundImage")));
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSave.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSave.Location = new System.Drawing.Point(86, 58);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(51, 32);
            this.btnSave.TabIndex = 169;
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // numTimeout
            // 
            this.numTimeout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.numTimeout.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numTimeout.Location = new System.Drawing.Point(74, 6);
            this.numTimeout.Maximum = new decimal(new int[] {
            500000,
            0,
            0,
            0});
            this.numTimeout.Name = "numTimeout";
            this.numTimeout.Size = new System.Drawing.Size(120, 21);
            this.numTimeout.TabIndex = 166;
            this.numTimeout.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 35);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 12);
            this.label3.TabIndex = 164;
            this.label3.Text = "Value :";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 12);
            this.label2.TabIndex = 163;
            this.label2.Text = "TimeOut :";
            // 
            // pnEditButton
            // 
            this.pnEditButton.BackColor = System.Drawing.Color.Transparent;
            this.pnEditButton.Controls.Add(this.btnEdit);
            this.pnEditButton.Controls.Add(this.btnRemove);
            this.pnEditButton.Location = new System.Drawing.Point(142, 252);
            this.pnEditButton.Name = "pnEditButton";
            this.pnEditButton.Size = new System.Drawing.Size(69, 35);
            this.pnEditButton.TabIndex = 161;
            this.pnEditButton.Visible = false;
            // 
            // btnEdit
            // 
            this.btnEdit.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnEdit.BackgroundImage")));
            this.btnEdit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnEdit.Location = new System.Drawing.Point(3, 2);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(30, 30);
            this.btnEdit.TabIndex = 158;
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnRemove.BackgroundImage")));
            this.btnRemove.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnRemove.Location = new System.Drawing.Point(35, 2);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(30, 30);
            this.btnRemove.TabIndex = 4;
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.button2_Click);
            // 
            // numTimeDelay
            // 
            this.numTimeDelay.Location = new System.Drawing.Point(377, 586);
            this.numTimeDelay.Maximum = new decimal(new int[] {
            99999999,
            0,
            0,
            0});
            this.numTimeDelay.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numTimeDelay.Name = "numTimeDelay";
            this.numTimeDelay.Size = new System.Drawing.Size(140, 21);
            this.numTimeDelay.TabIndex = 162;
            this.numTimeDelay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numTimeDelay.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numTimeDelay.Visible = false;
            // 
            // picBack
            // 
            this.picBack.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("picBack.BackgroundImage")));
            this.picBack.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picBack.Location = new System.Drawing.Point(281, 617);
            this.picBack.Name = "picBack";
            this.picBack.Size = new System.Drawing.Size(30, 30);
            this.picBack.TabIndex = 0;
            this.picBack.TabStop = false;
            this.picBack.Visible = false;
            this.picBack.Click += new System.EventHandler(this.pic_Back_Click);
            // 
            // cFlowChartPanel
            // 
            this.AllowDrop = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.Controls.Add(this.numTimeDelay);
            this.Controls.Add(this.pnEditButton);
            this.Controls.Add(this.pnEditIO);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.picBack);
            this.DoubleBuffered = true;
            this.Name = "cFlowChartPanel";
            this.Size = new System.Drawing.Size(582, 655);
            this.DragDrop += new System.Windows.Forms.DragEventHandler(this.FlowChartPanel_DragDrop);
            this.DragEnter += new System.Windows.Forms.DragEventHandler(this.FlowChartPanel_DragEnter);
            this.DragOver += new System.Windows.Forms.DragEventHandler(this.FlowChartPanel_DragOver);
            this.DragLeave += new System.EventHandler(this.FlowChartPanel_DragLeave);
            this.pnEditIO.ResumeLayout(false);
            this.pnEditIO.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).EndInit();
            this.pnEditButton.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numTimeDelay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBack)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picBack;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Panel pnEditIO;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.NumericUpDown numTimeout;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnSaveExit;
        private System.Windows.Forms.Panel pnEditButton;
        private System.Windows.Forms.NumericUpDown numTimeDelay;
        private System.Windows.Forms.CheckBox chbOnOff;

    }
}
