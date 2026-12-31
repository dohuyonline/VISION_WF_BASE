namespace Drv.Control
{
    public partial class cPopupMsgBox
    {
        private System.ComponentModel.IContainer components;
        private System.Windows.Forms.Panel pnPopupMain;
        private System.Windows.Forms.Panel pnHeader;
        private System.Windows.Forms.Panel pnMessage;
        private System.Windows.Forms.FlowLayoutPanel pnButtons;
        private System.Windows.Forms.Label lbCaption;
        private System.Windows.Forms.Label lbTime;
        private System.Windows.Forms.Label lbMessage;
        private System.Windows.Forms.PictureBox picIcon;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (picIcon != null)
                {
                    var image = picIcon.Image;
                    picIcon.Image = null;
                    image?.Dispose();
                }
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnPopupMain = new System.Windows.Forms.Panel();
            this.pnHeader = new System.Windows.Forms.Panel();
            this.pnMessage = new System.Windows.Forms.Panel();
            this.pnButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.lbCaption = new System.Windows.Forms.Label();
            this.lbTime = new System.Windows.Forms.Label();
            this.lbMessage = new System.Windows.Forms.Label();
            this.picIcon = new System.Windows.Forms.PictureBox();
            this.SuspendLayout();
            this.pnPopupMain.SuspendLayout();
            this.pnHeader.SuspendLayout();
            this.pnMessage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.picIcon).BeginInit();
            // pnPopupMain
            this.pnPopupMain.Name = "pnPopupMain";
            this.pnPopupMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnPopupMain.BackColor = System.Drawing.Color.LightGray;
            this.pnPopupMain.Controls.Add(this.pnMessage);
            this.pnPopupMain.Controls.Add(this.pnButtons);
            this.pnPopupMain.Controls.Add(this.pnHeader);
            // pnHeader
            this.pnHeader.Name = "pnHeader";
            this.pnHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnHeader.Height = 32;
            this.pnHeader.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.pnHeader.Controls.Add(this.lbCaption);
            this.pnHeader.Controls.Add(this.lbTime);
            // lbCaption
            this.lbCaption.Name = "lbCaption";
            this.lbCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbCaption.AutoEllipsis = true;
            this.lbCaption.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lbCaption.Text = "MESSAGE";
            this.lbCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbCaption.UseMnemonic = false;
            // lbTime
            this.lbTime.Name = "lbTime";
            this.lbTime.Dock = System.Windows.Forms.DockStyle.Right;
            this.lbTime.Width = 150;
            this.lbTime.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lbTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // pnMessage
            this.pnMessage.Name = "pnMessage";
            this.pnMessage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnMessage.AutoScroll = true;
            this.pnMessage.Controls.Add(this.lbMessage);
            this.pnMessage.Controls.Add(this.picIcon);
            // lbMessage
            this.lbMessage.Name = "lbMessage";
            this.lbMessage.Font = new System.Drawing.Font("맑은 고딕", 15.75F);
            this.lbMessage.BackColor = System.Drawing.Color.Transparent;
            this.lbMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbMessage.UseMnemonic = false;
            // picIcon
            this.picIcon.Name = "picIcon";
            this.picIcon.Size = new System.Drawing.Size(32, 32);
            this.picIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picIcon.TabStop = false;
            // pnButtons
            this.pnButtons.Name = "pnButtons";
            this.pnButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnButtons.Height = 72;
            this.pnButtons.WrapContents = false;
            this.pnButtons.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            // cPopupMsgBox
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.DimGray;
            this.ClientSize = new System.Drawing.Size(500, 220);
            this.Controls.Add(this.pnPopupMain);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("맑은 고딕", 14F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.ControlBox = false;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PopupMsgBox";
            this.Padding = new System.Windows.Forms.Padding(8);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MESSAGE";
            this.TopMost = true;
            ((System.ComponentModel.ISupportInitialize)this.picIcon).EndInit();
            this.pnMessage.ResumeLayout(false);
            this.pnHeader.ResumeLayout(false);
            this.pnPopupMain.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
