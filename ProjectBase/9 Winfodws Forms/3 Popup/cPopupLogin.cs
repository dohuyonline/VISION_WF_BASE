using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using Drv.Control.Input;
using Drv.Util;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace VisionBase
{
    public partial class cPopupLogin :Drv.Control.cThemedPopupForm
    {
        public struct sPasswordKey
        {
            #region < Static Fields >
            private static readonly string mKEY = "J-Innotech HBM6";
            private static readonly string mIV = "J-Innotech Co.,Ltd";
            #endregion

            #region < Fields >
            public string MasterPw;
            public string EngineerPw;
            #endregion

            #region < Constructors >
            public sPasswordKey(string pEn, string pMs)
            {
                EngineerPw = pEn;
                MasterPw = pMs;
            }
            #endregion

            #region < Methods >
            public void SaveConfigFile()
            {
                string en = cSecurity.AES(EngineerPw, mKEY, mIV, cSecurity.eCryptoAction.Encrypt);
                string ms = cSecurity.AES(MasterPw, mKEY, mIV, cSecurity.eCryptoAction.Encrypt);

                using (cUserINI ini = new cUserINI(cFilePaths.SystemPassword))
                {
                    ini.Save("PASSWORD", "ENGINEER", en);
                    ini.Save("PASSWORD", "MASTER", ms);
                }
            }

            public void LoadConfigFile()
            {
                string en;
                string ms;

                using (cUserINI ini = new cUserINI(cFilePaths.SystemPassword))
                {
                    en = ini.LoadToString("PASSWORD", "ENGINEER");
                    ms = ini.LoadToString("PASSWORD", "MASTER");
                }


                EngineerPw = cSecurity.AES(en, mKEY, mIV, cSecurity.eCryptoAction.Decrypt);
                MasterPw = cSecurity.AES(ms, mKEY, mIV, cSecurity.eCryptoAction.Decrypt);
            }
            #endregion
        } 

        /// <summary>
        /// 로그인 레벨
        /// </summary>
        public eAccessLevel LoginLevel { get; set; }

        /// <summary>
        /// 현재 선택한 로그인 레벨
        /// </summary>
        private eAccessLevel SelectedLevel { get; set; }

        /// <summary>
        /// 패스워드에 상관 없이 최고 레벨로 로그인 하는 암호
        /// </summary>
        private readonly string mMasterKey = "admin!@#$";

        //private static readonly string KEY = "J-Innotech HBM6";
        //private static readonly string IV = "J-Innotech Co.,Ltd";

        private sPasswordKey mPassword = new sPasswordKey();

        //public static bool CheckLoginLevel(eAccessLevel pLevel)
        //{
        //    if (cUser32.IsDebuggerPresent()) return true;
        //    else
        //    {
        //        if (frmLogin.LoginLevel > pLevel)
        //        {
        //            frmMsgBox.Show("You do not have permission.");
        //            cGlobal.ScreenEffect.ShowEffect(cControlScreenPoint.LoginButton, dotnetSL.Utility.cScreenEffects.eEffectType.BitmapLocusEffect, Color.Lime, false);
        //            return false;
        //        }
        //        return true;
        //    }
        //}

        public cPopupLogin()
        {
            InitializeComponent();

            LoginLevel = eAccessLevel.Operator;
            SelectedLevel = eAccessLevel.Operator;

            Location = Screen.PrimaryScreen.Bounds.Location;

            ///파일이 없을 경우 생성
            if (File.Exists(cFilePaths.SystemPassword) == false)
            {
                sPasswordKey k = new sPasswordKey("0000", "0000");
                k.SaveConfigFile();
            }
            Height -= pn_ChangePassWord.Height;
            mPassword.LoadConfigFile();
            LoginLevel = CheckPassword();
            cControlUtill.SetTextBoldClickEvent(btnChangePassword);
            cControlUtill.SetTextBoldClickEvent(btnLogin);
            cControlUtill.SetTextBoldClickEvent(btnExit);
            Drv.Control.cControlTheme.SetSelected(btnOperater, true);
            Drv.Control.cControlTheme.SetSelected(btnEngineer, false);
            Drv.Control.cControlTheme.SetSelected(btnAdmin, false);
        }

        public void SetLevel(eAccessLevel pLevel)
        {
            if(pLevel == eAccessLevel.Engineer) btnSelectingLevel_Click(btnEngineer, null);
             if(pLevel == eAccessLevel.Master)btnSelectingLevel_Click(btnAdmin, null);
            if (pLevel == eAccessLevel.Operator) btnSelectingLevel_Click(btnOperater, null);
        }
        private void btnLogin_Click(object pSender, EventArgs p)
        {
            if (btnLogin.Visible == false) return;
            //암호 변경 중일 경우
            if (pn_ChangePassWord.Visible)
            {
                ////입력된 암호가 틀릴 경우 //"암호가 틀림니다."
                //if (txt_Password.Text != this.m_Password.Admin && txt_Password.Text != this.m_Password.User) { frmMsgBox.Show(77); return; }

                
                //변경할 암호와 변경암호 확인이 틀릴경우 //"변경 암호가 서로 틀림니다."
                if (txt_NewPassword.Text != txt_NewPasswordCheck.Text) { cPopupMsgBox.Show("변경할 암호를 확인해 주세요."); return; }

                //암호를 입력하지 않았을경우 //"변경할 암호를 입력하세요." = 79
                if (string.IsNullOrEmpty(txt_NewPassword.Text) || txt_NewPassword.Text.Trim(' ') == "") { cPopupMsgBox.Show("변경할 암호를 입력하세요."); return; }

                //확인 암호를 입력하지 않았을경우 //"확인 암호를 입력하세요." = 80
                if (string.IsNullOrEmpty(txt_NewPasswordCheck.Text) || txt_NewPasswordCheck.Text.Trim(' ') == "") { cPopupMsgBox.Show("확인 암호를 입력하세요"); return; }
                else if (SelectedLevel == eAccessLevel.Master) mPassword.MasterPw = txt_NewPassword.Text;
                else if (SelectedLevel == eAccessLevel.Engineer) mPassword.EngineerPw = txt_NewPassword.Text;

                btnAdmin         .Enabled = true;
                btnEngineer      .Enabled = true;
                btnOperater      .Enabled = true;
                txt_Password     .Enabled = true;
                btnChangePassword.Visible = true;
                pn_ChangePassWord.Visible = false;

                txt_NewPassword     .Text = "";
                txt_NewPasswordCheck.Text = "";
                txt_Password        .Text = "";
                btnLogin            .Text = "Login";

                mPassword.SaveConfigFile();
                Height -= pn_ChangePassWord.Height;
            }
            else Close();
        }

        private void btnExit_Click(object pSender, EventArgs p)
        {
            if (pn_ChangePassWord.Visible)
            {
                btnChangePassword.Visible = true;
                pn_ChangePassWord.Visible = false;
                txt_Password     .Enabled = true;

                txt_NewPassword     .Text = "";
                txt_NewPasswordCheck.Text = "";
                txt_Password        .Text = "";
                btnLogin            .Text = "Login";

                Height -= pn_ChangePassWord.Height;
            }
            else
            {
                Close();
            }
        }

        private eAccessLevel CheckPassword()
        {
            if (SelectedLevel == eAccessLevel.Master && txt_Password.Text == mPassword.MasterPw) return eAccessLevel.Master;
            else if (SelectedLevel == eAccessLevel.Engineer && txt_Password.Text == mPassword.EngineerPw) return eAccessLevel.Engineer;
            else if (SelectedLevel == eAccessLevel.Operator) return eAccessLevel.Operator;
            else
            {
                if (txt_Password.Text == mMasterKey) return eAccessLevel.Maker;
            }

            return eAccessLevel.None;
        }

        private void Txt_Password_TextChanged(object pSender, EventArgs p)
        {
            if (CheckPassword() != eAccessLevel.None)
            {
                btnChangePassword.Visible = btnLogin.Visible = true;
                LoginLevel = CheckPassword();
            }
            else
            {
                btnChangePassword.Visible = btnLogin.Visible = false;
                LoginLevel = eAccessLevel.None;
            }
        }

        //암호 변경 버튼
        private void btn_ChangePassword_Click(object pSender, EventArgs p)
        {
            Height += pn_ChangePassWord.Height;

            btnAdmin         .Enabled = false;
            btnEngineer      .Enabled = false;
            btnOperater      .Enabled = false;
            txt_Password     .Enabled = false;
            pn_ChangePassWord.Visible = true;
            btnChangePassword.Visible = false;
            btnLogin.Text = "Save";
        }

        private void frm_Login_Load(object pSender, EventArgs p)
        {
            txt_NewPassword.Focus();
        }

        private void btnSelectingLevel_Click(object sender, EventArgs e)
        {
           cControlUtill.SetTextFontStyle(btnAdmin, FontStyle.Regular);
           cControlUtill.SetTextFontStyle(btnEngineer, FontStyle.Regular);
           cControlUtill.SetTextFontStyle(btnOperater, FontStyle.Regular);

           Drv.Control.cControlTheme.SetSelected(btnAdmin, false);
           Drv.Control.cControlTheme.SetSelected(btnEngineer, false);
           Drv.Control.cControlTheme.SetSelected(btnOperater, false);

            txt_Password.Enabled = true;
            txt_Password.Text = "";
            
            if (sender.Equals(btnAdmin))
            {
                SelectedLevel = eAccessLevel.Master;
                cControlUtill.SetTextFontStyle(btnAdmin, FontStyle.Bold);
                Drv.Control.cControlTheme.SetSelected(btnAdmin, true);
                Txt_Password_TextChanged(txt_NewPassword, null);
            }
            else if (sender.Equals(btnEngineer))
            {
                SelectedLevel = eAccessLevel.Engineer;
                cControlUtill.SetTextFontStyle(btnEngineer, FontStyle.Bold);
                Drv.Control.cControlTheme.SetSelected(btnEngineer, true);
                Txt_Password_TextChanged(txt_NewPassword, null);
            }
            else if (sender.Equals(btnOperater))
            {
                LoginLevel = eAccessLevel.Operator;
                SelectedLevel = eAccessLevel.Operator;
                cControlUtill.SetTextFontStyle(btnOperater, FontStyle.Bold);
                Drv.Control.cControlTheme.SetSelected(btnOperater, true);
                txt_Password     .Enabled = false;
                btnLogin         .Visible = true;
                btnChangePassword.Visible = false;
            }
        }

        private void TextBoxKeyDown_Event(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) btnLogin_Click(btnLogin, null);
        }

        private void frmLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
        }

        private void txt_Password_Click(object sender, EventArgs e)
        {
            string Value = txt_Password.Text;
            using (cFrmSetString num = new cFrmSetString(Value))
            {
                //num.SetMinMax(Min, Max, "mm");
                num.IsPasswordValue(true);
                num.ShowDialog();
                Value = num.Value;
                txt_Password.Text = Value;
            }

        }
    }
}
