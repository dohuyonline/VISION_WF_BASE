namespace VisionBase
{
    partial class cPopupLogin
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

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다.
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(cPopupLogin));
            this.txt_Password = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pn_ChangePassWord = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_NewPasswordCheck = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_NewPassword = new System.Windows.Forms.TextBox();
            this.btnAdmin = new System.Windows.Forms.Label();
            this.btnEngineer = new System.Windows.Forms.Label();
            this.btnOperater = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Label();
            this.btnLogin = new System.Windows.Forms.Label();
            this.btnChangePassword = new System.Windows.Forms.Label();
            this.pn_ChangePassWord.SuspendLayout();
            this.SuspendLayout();
            // 
            // txt_Password
            // 
            this.txt_Password.BackColor = System.Drawing.Color.White;
            this.txt_Password.Enabled = false;
            this.txt_Password.Font = new System.Drawing.Font("Malgun Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txt_Password.ForeColor = System.Drawing.Color.Black;
            this.txt_Password.Location = new System.Drawing.Point(168, 79);
            this.txt_Password.Name = "txt_Password";
            this.txt_Password.PasswordChar = '*';
            this.txt_Password.Size = new System.Drawing.Size(263, 35);
            this.txt_Password.TabIndex = 0;
            this.txt_Password.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_Password.UseSystemPasswordChar = true;
            this.txt_Password.Click += new System.EventHandler(this.txt_Password_Click);
            this.txt_Password.TextChanged += new System.EventHandler(this.Txt_Password_TextChanged);
            this.txt_Password.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TextBoxKeyDown_Event);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Malgun Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(8, 77);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(156, 41);
            this.label1.TabIndex = 1;
            this.label1.Text = "Password";
            // 
            // pn_ChangePassWord
            // 
            this.pn_ChangePassWord.BackColor = System.Drawing.Color.Transparent;
            this.pn_ChangePassWord.Controls.Add(this.label4);
            this.pn_ChangePassWord.Controls.Add(this.txt_NewPasswordCheck);
            this.pn_ChangePassWord.Controls.Add(this.label3);
            this.pn_ChangePassWord.Controls.Add(this.txt_NewPassword);
            this.pn_ChangePassWord.Location = new System.Drawing.Point(0, 119);
            this.pn_ChangePassWord.Name = "pn_ChangePassWord";
            this.pn_ChangePassWord.Size = new System.Drawing.Size(431, 99);
            this.pn_ChangePassWord.TabIndex = 141;
            this.pn_ChangePassWord.Visible = false;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Malgun Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(8, 53);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(156, 41);
            this.label4.TabIndex = 7;
            this.label4.Text = "Check";
            // 
            // txt_NewPasswordCheck
            // 
            this.txt_NewPasswordCheck.BackColor = System.Drawing.Color.White;
            this.txt_NewPasswordCheck.Font = new System.Drawing.Font("Malgun Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txt_NewPasswordCheck.ForeColor = System.Drawing.Color.Black;
            this.txt_NewPasswordCheck.Location = new System.Drawing.Point(168, 55);
            this.txt_NewPasswordCheck.Name = "txt_NewPasswordCheck";
            this.txt_NewPasswordCheck.PasswordChar = '*';
            this.txt_NewPasswordCheck.Size = new System.Drawing.Size(263, 35);
            this.txt_NewPasswordCheck.TabIndex = 2;
            this.txt_NewPasswordCheck.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_NewPasswordCheck.UseSystemPasswordChar = true;
            this.txt_NewPasswordCheck.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TextBoxKeyDown_Event);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Malgun Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(8, 5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(156, 41);
            this.label3.TabIndex = 5;
            this.label3.Text = "New";
            // 
            // txt_NewPassword
            // 
            this.txt_NewPassword.BackColor = System.Drawing.Color.White;
            this.txt_NewPassword.Font = new System.Drawing.Font("Malgun Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txt_NewPassword.ForeColor = System.Drawing.Color.Black;
            this.txt_NewPassword.Location = new System.Drawing.Point(168, 7);
            this.txt_NewPassword.Name = "txt_NewPassword";
            this.txt_NewPassword.PasswordChar = '*';
            this.txt_NewPassword.Size = new System.Drawing.Size(263, 35);
            this.txt_NewPassword.TabIndex = 1;
            this.txt_NewPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_NewPassword.UseSystemPasswordChar = true;
            this.txt_NewPassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TextBoxKeyDown_Event);
            // 
            // btnAdmin
            // 
            this.btnAdmin.BackColor = System.Drawing.Color.Transparent;
            this.btnAdmin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.btnAdmin.Font = new System.Drawing.Font("Malgun Gothic", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnAdmin.ForeColor = System.Drawing.Color.Silver;
            this.btnAdmin.Location = new System.Drawing.Point(294, 9);
            this.btnAdmin.Name = "btnAdmin";
            this.btnAdmin.Size = new System.Drawing.Size(137, 50);
            this.btnAdmin.TabIndex = 142;
            this.btnAdmin.Text = "Admin";
            this.btnAdmin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAdmin.Click += new System.EventHandler(this.btnSelectingLevel_Click);
            // 
            // btnEngineer
            // 
            this.btnEngineer.BackColor = System.Drawing.Color.Transparent;
            this.btnEngineer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.btnEngineer.Font = new System.Drawing.Font("Malgun Gothic", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnEngineer.ForeColor = System.Drawing.Color.Silver;
            this.btnEngineer.Location = new System.Drawing.Point(153, 9);
            this.btnEngineer.Name = "btnEngineer";
            this.btnEngineer.Size = new System.Drawing.Size(137, 50);
            this.btnEngineer.TabIndex = 143;
            this.btnEngineer.Text = "Engineer";
            this.btnEngineer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnEngineer.Click += new System.EventHandler(this.btnSelectingLevel_Click);
            // 
            // btnOperater
            // 
            this.btnOperater.BackColor = System.Drawing.Color.Transparent;
            this.btnOperater.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.btnOperater.Font = new System.Drawing.Font("Malgun Gothic", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnOperater.ForeColor = System.Drawing.Color.White;
            this.btnOperater.Location = new System.Drawing.Point(10, 9);
            this.btnOperater.Name = "btnOperater";
            this.btnOperater.Size = new System.Drawing.Size(137, 50);
            this.btnOperater.TabIndex = 144;
            this.btnOperater.Text = "Operater";
            this.btnOperater.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnOperater.Click += new System.EventHandler(this.btnSelectingLevel_Click);
            // 
            // btnExit
            // 
            this.btnExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnExit.BackColor = System.Drawing.Color.Transparent;
            this.btnExit.Font = new System.Drawing.Font("Malgun Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnExit.ForeColor = System.Drawing.Color.Brown;
            this.btnExit.Location = new System.Drawing.Point(353, 229);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(76, 50);
            this.btnExit.TabIndex = 146;
            this.btnExit.Text = "Exit";
            this.btnExit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnLogin
            // 
            this.btnLogin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLogin.BackColor = System.Drawing.Color.Transparent;
            this.btnLogin.Font = new System.Drawing.Font("Malgun Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnLogin.ForeColor = System.Drawing.Color.Green;
            this.btnLogin.Location = new System.Drawing.Point(277, 229);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(76, 50);
            this.btnLogin.TabIndex = 145;
            this.btnLogin.Text = "Login";
            this.btnLogin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnChangePassword.BackColor = System.Drawing.Color.Transparent;
            this.btnChangePassword.Font = new System.Drawing.Font("Malgun Gothic", 16F);
            this.btnChangePassword.ForeColor = System.Drawing.Color.White;
            this.btnChangePassword.Location = new System.Drawing.Point(5, 229);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(201, 50);
            this.btnChangePassword.TabIndex = 147;
            this.btnChangePassword.Text = "Change Password";
            this.btnChangePassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnChangePassword.Visible = false;
            this.btnChangePassword.Click += new System.EventHandler(this.btn_ChangePassword_Click);
            // 
            // cPopupLogin
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;

            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(443, 290);
            this.ControlBox = false;
            this.Controls.Add(this.btnChangePassword);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnOperater);
            this.Controls.Add(this.btnEngineer);
            this.Controls.Add(this.btnAdmin);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_Password);
            this.Controls.Add(this.pn_ChangePassWord);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "cPopupLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "비밀번호 입력";
            this.TopMost = true;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmLogin_FormClosing);
            this.Load += new System.EventHandler(this.frm_Login_Load);
            this.pn_ChangePassWord.ResumeLayout(false);
            this.pn_ChangePassWord.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pn_ChangePassWord;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_NewPasswordCheck;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_NewPassword;
        public System.Windows.Forms.TextBox txt_Password;
        private System.Windows.Forms.Label btnAdmin;
        private System.Windows.Forms.Label btnEngineer;
        private System.Windows.Forms.Label btnOperater;
        private System.Windows.Forms.Label btnExit;
        private System.Windows.Forms.Label btnLogin;
        private System.Windows.Forms.Label btnChangePassword;

    }
}