
namespace Drv.Control.Input
{
    partial class cFrmSetBool :cFrmSettingFormBase<bool>
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.ctrSwitch1 = new DownloadControls.ToggleSwitch.cCtrSwitch();
            this.pnUserArea.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnUserArea
            // 
            this.pnUserArea.Controls.Add(this.ctrSwitch1);
            this.pnUserArea.Padding = new System.Windows.Forms.Padding(5);
            this.pnUserArea.Size = new System.Drawing.Size(765, 199);
            // 
            // ctrSwitch1
            // 
            this.ctrSwitch1.AnimationStep = 50;
            this.ctrSwitch1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ctrSwitch1.Location = new System.Drawing.Point(5, 5);
            this.ctrSwitch1.Name = "ctrSwitch1";
            this.ctrSwitch1.OffFont = new System.Drawing.Font("맑은 고딕", 69.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ctrSwitch1.OffForeColor = System.Drawing.Color.Silver;
            this.ctrSwitch1.OffText = "OFF";
            this.ctrSwitch1.OnFont = new System.Drawing.Font("맑은 고딕", 69.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ctrSwitch1.OnForeColor = System.Drawing.Color.White;
            this.ctrSwitch1.OnText = "ON";
            this.ctrSwitch1.Size = new System.Drawing.Size(753, 187);
            this.ctrSwitch1.Style = DownloadControls.ToggleSwitch.cCtrSwitch.eToggleSwitchStyle.Modern;
            this.ctrSwitch1.TabIndex = 0;
            // 
            // cFrmSetBool
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 523);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "cFrmSetBool";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmSetBool_FormClosing);
            this.Load += new System.EventHandler(this.cFrmSetBool_Load);
            this.pnUserArea.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DownloadControls.ToggleSwitch.cCtrSwitch ctrSwitch1;
    }
}