using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows.Forms;
using Drv.Log;
using FormsControl = System.Windows.Forms.Control;

namespace Drv.Control
{
    public partial class cPopupMsgBox : cThemedPopupForm
    {
        private Button mDefaultButton;
        private DialogResult mCancelResult;
        private string mMessage;

        public cPopupMsgBox()
        {
            InitializeComponent();
        }

        public static DialogResult Show(string pMsg, bool pSetTopMost = true)
        {
            return ShowCore(null, pMsg, "MESSAGE", MessageBoxButtons.OK,
                MessageBoxIcon.None, MessageBoxDefaultButton.Button1, pSetTopMost);
        }

        public static DialogResult Show(string pMsg, MessageBoxButtons pMsgBtn)
        {
            return Show(null, pMsg, "MESSAGE", pMsgBtn);
        }

        public static DialogResult Show(string text, string caption,
            MessageBoxButtons buttons = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.None,
            MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1)
        {
            return Show(null, text, caption, buttons, icon, defaultButton);
        }

        public static DialogResult Show(IWin32Window owner, string text, string caption,
            MessageBoxButtons buttons = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.None,
            MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1)
        {
            return ShowCore(owner, text, caption, buttons, icon, defaultButton, true);
        }

        private static Form FindOwnerForm()
        {
            Form active = Form.ActiveForm;
            if (active != null && active.IsHandleCreated && !active.IsDisposed && !active.Disposing) return active;
            foreach (Form form in Application.OpenForms)
                if (form.IsHandleCreated && !form.IsDisposed && !form.Disposing) return form;
            return null;
        }

        private static DialogResult ShowCore(IWin32Window owner, string text, string caption,
            MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, bool topMost)
        {
            FormsControl ownerControl = owner as FormsControl;
            if (ownerControl != null && (ownerControl.IsDisposed || ownerControl.Disposing || !ownerControl.IsHandleCreated))
            {
                owner = null;
                ownerControl = null;
            }
            FormsControl dispatcher = ownerControl ?? FindOwnerForm();
            if (dispatcher != null && dispatcher.InvokeRequired)
            {
                // 생성부터 표시·해제까지 소유 창의 UI 스레드에서 수행합니다.
                return (DialogResult)dispatcher.Invoke(new Func<DialogResult>(() =>
                    ShowCore(owner ?? dispatcher, text, caption, buttons, icon, defaultButton, topMost)));
            }

            if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
            {
                DialogResult result = DialogResult.None;
                ExceptionDispatchInfo failure = null;
                var thread = new Thread(() =>
                {
                    try { result = ShowCore(owner, text, caption, buttons, icon, defaultButton, topMost); }
                    catch (Exception error) { failure = ExceptionDispatchInfo.Capture(error); }
                });
                thread.SetApartmentState(ApartmentState.STA);
                thread.Start();
                thread.Join();
                if (failure != null) failure.Throw();
                return result;
            }

            IWin32Window dialogOwner = owner ?? dispatcher;
            using (var dialog = new cPopupMsgBox())
            {
                dialog.TopMost = topMost;
                dialog.StartPosition = dialogOwner == null ? FormStartPosition.CenterScreen : FormStartPosition.CenterParent;
                Rectangle workingArea = dialogOwner == null ? Screen.FromPoint(Cursor.Position).WorkingArea
                    : Screen.FromHandle(dialogOwner.Handle).WorkingArea;
                dialog.Configure(text, caption, buttons, icon, defaultButton, workingArea);
                return dialogOwner == null ? dialog.ShowDialog() : dialog.ShowDialog(dialogOwner);
            }
        }

        // 기존 인스턴스 호출도 공통 팝업의 버튼·레이아웃 설정을 사용합니다.
        public DialogResult ShowDlg(string pMsg, MessageBoxButtons pBoxButton)
        {
            if (InvokeRequired)
                return (DialogResult)Invoke(new Func<DialogResult>(() => ShowDlg(pMsg, pBoxButton)));
            Configure(pMsg, "MESSAGE", pBoxButton, MessageBoxIcon.None,
                MessageBoxDefaultButton.Button1, Screen.FromPoint(Cursor.Position).WorkingArea);
            return ShowDialog();
        }

        private void Configure(string text, string caption, MessageBoxButtons buttons,
            MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, Rectangle workingArea)
        {
            if (!Enum.IsDefined(typeof(MessageBoxDefaultButton), defaultButton))
                throw new InvalidEnumArgumentException(nameof(defaultButton), (int)defaultButton, typeof(MessageBoxDefaultButton));
            mMessage = text ?? string.Empty;
            Text = string.IsNullOrWhiteSpace(caption) ? "MESSAGE" : caption;
            lbCaption.Text = Text;
            lbTime.Text = DateTime.Now.ToString("yy.MM.dd HH:mm:ss");
            ConfigureButtons(buttons, defaultButton);

            Icon messageIcon;
            switch (icon)
            {
                case MessageBoxIcon.None: messageIcon = null; break;
                case MessageBoxIcon.Error: messageIcon = SystemIcons.Error; break;
                case MessageBoxIcon.Question: messageIcon = SystemIcons.Question; break;
                case MessageBoxIcon.Warning: messageIcon = SystemIcons.Warning; break;
                case MessageBoxIcon.Information: messageIcon = SystemIcons.Information; break;
                default: throw new InvalidEnumArgumentException(nameof(icon), (int)icon, typeof(MessageBoxIcon));
            }
            Image oldIcon = picIcon.Image;
            picIcon.Image = messageIcon == null ? null : messageIcon.ToBitmap();
            oldIcon?.Dispose();
            picIcon.Visible = messageIcon != null;

            // 긴 오류 내용은 화면 안에서 줄바꿈·스크롤하고 버튼은 항상 보이게 합니다.
            const int margin = 12;
            int iconSpace = messageIcon == null ? 0 : 48;
            int maxWidth = Math.Max(240, workingArea.Width - 40);
            int maxHeight = Math.Max(160, workingArea.Height - 40);
            int maxTextWidth = Math.Max(80, Math.Min(760, maxWidth - Padding.Horizontal - margin * 2 - iconSpace));
            var flags = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl;
            Size measured = TextRenderer.MeasureText(mMessage, lbMessage.Font, new Size(maxTextWidth, int.MaxValue), flags);
            int buttonWidth = pnButtons.Controls.Count * 156 + Padding.Horizontal;
            int width = Math.Min(maxWidth, Math.Max(Math.Max(460, buttonWidth),
                measured.Width + Padding.Horizontal + margin * 2 + iconSpace));
            int textWidth = Math.Max(80, width - Padding.Horizontal - margin * 2 - iconSpace - SystemInformation.VerticalScrollBarWidth);
            measured = TextRenderer.MeasureText(mMessage, lbMessage.Font, new Size(textWidth, int.MaxValue), flags);
            int messageHeight = Math.Max(64, measured.Height + 8);
            int height = Math.Min(maxHeight, Math.Max(200,
                Padding.Vertical + pnHeader.Height + pnButtons.Height + messageHeight + margin * 2));
            ClientSize = new Size(width, height);
            lbMessage.Text = mMessage;
            lbMessage.Location = new Point(margin + iconSpace, margin);
            lbMessage.Size = new Size(textWidth, messageHeight);
            picIcon.Location = new Point(margin, margin + 8);
            pnMessage.AutoScrollMinSize = new Size(0, messageHeight + margin * 2);
            pnButtons.Padding = new Padding(Math.Max(0, (pnPopupMain.ClientSize.Width - pnButtons.Controls.Count * 156) / 2), 6, 0, 6);
        }

        private void ConfigureButtons(MessageBoxButtons buttons, MessageBoxDefaultButton defaultButton)
        {
            DialogResult[] results;
            switch (buttons)
            {
                case MessageBoxButtons.OK: results = new[] { DialogResult.OK }; break;
                case MessageBoxButtons.OKCancel: results = new[] { DialogResult.OK, DialogResult.Cancel }; break;
                case MessageBoxButtons.YesNo: results = new[] { DialogResult.Yes, DialogResult.No }; break;
                case MessageBoxButtons.YesNoCancel: results = new[] { DialogResult.Yes, DialogResult.No, DialogResult.Cancel }; break;
                case MessageBoxButtons.RetryCancel: results = new[] { DialogResult.Retry, DialogResult.Cancel }; break;
                case MessageBoxButtons.AbortRetryIgnore: results = new[] { DialogResult.Abort, DialogResult.Retry, DialogResult.Ignore }; break;
                default: throw new InvalidEnumArgumentException(nameof(buttons), (int)buttons, typeof(MessageBoxButtons));
            }
            AcceptButton = null;
            CancelButton = null;
            mCancelResult = DialogResult.None;
            while (pnButtons.Controls.Count > 0) pnButtons.Controls[0].Dispose();
            int defaultIndex = Math.Min((int)defaultButton / 256, results.Length - 1);
            for (int i = 0; i < results.Length; i++)
            {
                var button = new Button
                {
                    Name = results[i] == DialogResult.No ? "btn_No" : "btn" + results[i],
                    Text = results[i].ToString(),
                    DialogResult = results[i],
                    Size = new Size(144, 48),
                    Margin = new Padding(6),
                    TabIndex = i,
                    UseVisualStyleBackColor = true
                };
                button.Click += ButtonClick;
                pnButtons.Controls.Add(button);
                if (i == defaultIndex) mDefaultButton = button;
                if (results[i] == DialogResult.Cancel || buttons == MessageBoxButtons.OK)
                {
                    CancelButton = button;
                    mCancelResult = results[i];
                }
            }
            AcceptButton = mDefaultButton;
        }

        private void ButtonClick(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;
            try
            {
                cLog.Instance.Write("OPERATION", string.Format("CLICK\t PopupMsgBox\t ButtonClick {0} \t Msg\t {1}",
                    button.Name, mMessage));
            }
            catch (Exception error) { System.Diagnostics.Debug.WriteLine(error); }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ActiveControl = mDefaultButton;
            mDefaultButton?.Focus();
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (keyData == Keys.Escape && mCancelResult == DialogResult.None) return true;
            return base.ProcessDialogKey(keyData);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Yes/No 등 취소가 없는 질문은 창 닫기로 잘못된 결과를 반환하지 않습니다.
            if (e.CloseReason == CloseReason.UserClosing &&
                (DialogResult == DialogResult.None || DialogResult == DialogResult.Cancel))
            {
                if (mCancelResult == DialogResult.None) e.Cancel = true;
                else DialogResult = mCancelResult;
            }
            base.OnFormClosing(e);
        }
    }
}
