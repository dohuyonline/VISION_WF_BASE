namespace Drv.Control.Input
{
    partial class cFrmSettingFormBase<T>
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
            if (disposing && ( components != null ))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다.
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbDecText = new System.Windows.Forms.Label();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pnUserArea = new System.Windows.Forms.Panel();
            this.spnDiscription = new System.Windows.Forms.SplitContainer();
            this.lbDecImage = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spnDiscription)).BeginInit();
            this.spnDiscription.Panel1.SuspendLayout();
            this.spnDiscription.Panel2.SuspendLayout();
            this.spnDiscription.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lbDecImage)).BeginInit();
            this.SuspendLayout();
            // 
            // lbDecText
            // 
            this.lbDecText.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(40)))), ((int)(((byte)(70)))));
            this.lbDecText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbDecText.ForeColor = System.Drawing.Color.White;
            this.lbDecText.Location = new System.Drawing.Point(5, 5);
            this.lbDecText.Margin = new System.Windows.Forms.Padding(0);
            this.lbDecText.Name = "lbDecText";
            this.lbDecText.Size = new System.Drawing.Size(400, 210);
            this.lbDecText.TabIndex = 13;
            this.lbDecText.Text = "Disciption Text";
            this.lbDecText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnOk
            // 
            this.btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOk.BackColor = System.Drawing.Color.White;
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOk.Font = new System.Drawing.Font("HY헤드라인M", 18F);
            this.btnOk.Location = new System.Drawing.Point(485, 493);
            this.btnOk.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(173, 52);
            this.btnOk.TabIndex = 15;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = false;
            this.btnOk.Click += new System.EventHandler(this.btnOkCancelClick);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Font = new System.Drawing.Font("HY헤드라인M", 18F);
            this.btnCancel.Location = new System.Drawing.Point(666, 493);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(173, 52);
            this.btnCancel.TabIndex = 16;
            this.btnCancel.Text = "CANCEL";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnOkCancelClick);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.spnDiscription);
            this.panel1.Controls.Add(this.btnCancel);
            this.panel1.Controls.Add(this.btnOk);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(5, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(848, 553);
            this.panel1.TabIndex = 17;
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.pnUserArea);
            this.panel2.Location = new System.Drawing.Point(12, 12);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(825, 241);
            this.panel2.TabIndex = 18;
            // 
            // panel3
            // 
            this.pnUserArea.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnUserArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnUserArea.Location = new System.Drawing.Point(0, 0);
            this.pnUserArea.Name = "panel3";
            this.pnUserArea.Size = new System.Drawing.Size(823, 239);
            this.pnUserArea.TabIndex = 19;
            // 
            // spnDiscription
            // 
            this.spnDiscription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.spnDiscription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.spnDiscription.IsSplitterFixed = true;
            this.spnDiscription.Location = new System.Drawing.Point(12, 263);
            this.spnDiscription.Name = "spnDiscription";
            // 
            // spnDiscription.Panel1
            // 
            this.spnDiscription.Panel1.Controls.Add(this.lbDecImage);
            this.spnDiscription.Panel1.Padding = new System.Windows.Forms.Padding(5);
            // 
            // spnDiscription.Panel2
            // 
            this.spnDiscription.Panel2.Controls.Add(this.lbDecText);
            this.spnDiscription.Panel2.Padding = new System.Windows.Forms.Padding(5);
            this.spnDiscription.Size = new System.Drawing.Size(825, 222);
            this.spnDiscription.SplitterDistance = 412;
            this.spnDiscription.SplitterWidth = 1;
            this.spnDiscription.TabIndex = 17;
            // 
            // lbDecImage
            // 
            this.lbDecImage.BackColor = System.Drawing.Color.White;
            this.lbDecImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.lbDecImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbDecImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbDecImage.Location = new System.Drawing.Point(5, 5);
            this.lbDecImage.Margin = new System.Windows.Forms.Padding(0);
            this.lbDecImage.Name = "lbDecImage";
            this.lbDecImage.Size = new System.Drawing.Size(400, 210);
            this.lbDecImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.lbDecImage.TabIndex = 14;
            this.lbDecImage.TabStop = false;
            // 
            // frmSettingFormBase
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.DimGray;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(858, 563);
            this.ControlBox = false;
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("HY헤드라인M", 14.25F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.HelpButton = true;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmSettingFormBase";
            this.Padding = new System.Windows.Forms.Padding(5);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.TopMost = true;
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.spnDiscription.Panel1.ResumeLayout(false);
            this.spnDiscription.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spnDiscription)).EndInit();
            this.spnDiscription.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.lbDecImage)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.PictureBox lbDecImage;
        private System.Windows.Forms.Label lbDecText;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.SplitContainer spnDiscription;
        public System.Windows.Forms.Panel pnUserArea;
        private System.Windows.Forms.Panel panel2;
    }
}