namespace VisionBase
{
    partial class cPopupAlarmSolutionFlow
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(cPopupAlarmSolutionFlow));
            this.panel1 = new System.Windows.Forms.Panel();
            this.ctrCodeToFlow1 = new TextToFlow.cCtrCodeToFlow();
            this.btnCancel = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnSave = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnHelp = new Drv.Control.cCtrShadowLabel(this.components);
            this.rtxtHelpText = new System.Windows.Forms.RichTextBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnPopupMain
            // 
            this.pnPopupMain.Location = new System.Drawing.Point(0, 0);
            this.pnPopupMain.Size = new System.Drawing.Size(1082, 629);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.panel1.Controls.Add(this.rtxtHelpText);
            this.panel1.Controls.Add(this.btnHelp);
            this.panel1.Controls.Add(this.btnCancel);
            this.panel1.Controls.Add(this.btnSave);
            this.panel1.Controls.Add(this.ctrCodeToFlow1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1082, 629);
            this.panel1.TabIndex = 23;
            // 
            // ctrCodeToFlow1
            // 
            this.ctrCodeToFlow1.Dock = System.Windows.Forms.DockStyle.Top;
            this.ctrCodeToFlow1.Location = new System.Drawing.Point(0, 0);
            this.ctrCodeToFlow1.Name = "ctrCodeToFlow1";
            this.ctrCodeToFlow1.Size = new System.Drawing.Size(1082, 590);
            this.ctrCodeToFlow1.TabIndex = 149;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.Angle = 0F;
            this.btnCancel.BackColor = System.Drawing.Color.Transparent;
            this.btnCancel.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnCancel.DrawGradient = false;
            this.btnCancel.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnCancel.Font = new System.Drawing.Font("맑은 고딕", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnCancel.ForeColor = System.Drawing.Color.Brown;
            this.btnCancel.Location = new System.Drawing.Point(1003, 593);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnCancel.ShadowColor = System.Drawing.Color.Crimson;
            this.btnCancel.Size = new System.Drawing.Size(69, 27);
            this.btnCancel.StartColor = System.Drawing.Color.White;
            this.btnCancel.TabIndex = 154;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCancel.XOffset = 0.5F;
            this.btnCancel.YOffset = 0.5F;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Angle = 0F;
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnSave.DrawGradient = false;
            this.btnSave.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnSave.Font = new System.Drawing.Font("맑은 고딕", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSave.ForeColor = System.Drawing.Color.Green;
            this.btnSave.Location = new System.Drawing.Point(934, 593);
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnSave.ShadowColor = System.Drawing.Color.Olive;
            this.btnSave.Size = new System.Drawing.Size(69, 27);
            this.btnSave.StartColor = System.Drawing.Color.White;
            this.btnSave.TabIndex = 153;
            this.btnSave.Text = "Save";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSave.XOffset = 0.5F;
            this.btnSave.YOffset = 0.5F;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnHelp
            // 
            this.btnHelp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHelp.Angle = 0F;
            this.btnHelp.BackColor = System.Drawing.Color.Transparent;
            this.btnHelp.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnHelp.DrawGradient = false;
            this.btnHelp.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnHelp.Font = new System.Drawing.Font("맑은 고딕", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnHelp.ForeColor = System.Drawing.Color.DodgerBlue;
            this.btnHelp.Location = new System.Drawing.Point(3, 593);
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnHelp.ShadowColor = System.Drawing.Color.Olive;
            this.btnHelp.Size = new System.Drawing.Size(66, 27);
            this.btnHelp.StartColor = System.Drawing.Color.White;
            this.btnHelp.TabIndex = 155;
            this.btnHelp.Text = "! Help";
            this.btnHelp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnHelp.XOffset = 0.5F;
            this.btnHelp.YOffset = 0.5F;
            this.btnHelp.Click += new System.EventHandler(this.btnHelp_Click);
            // 
            // rtxtHelpText
            // 
            this.rtxtHelpText.Location = new System.Drawing.Point(1, 240);
            this.rtxtHelpText.Name = "rtxtHelpText";
            this.rtxtHelpText.ReadOnly = true;
            this.rtxtHelpText.Size = new System.Drawing.Size(614, 349);
            this.rtxtHelpText.TabIndex = 156;
            this.rtxtHelpText.Text = resources.GetString("rtxtHelpText.Text");
            this.rtxtHelpText.Visible = false;
            // 
            // PopupAlarmSolutionFlow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkRed;
            this.ClientSize = new System.Drawing.Size(1084, 629);
            this.Controls.Add(this.panel1);
            this.Name = "PopupAlarmSolutionFlow";
            this.Padding = new System.Windows.Forms.Padding(0);
            this.TopMost = true;
            this.Load += new System.EventHandler(this.PopupAlarm_Load);
            this.Shown += new System.EventHandler(this.PopupAlarm_Shown);
            this.Controls.SetChildIndex(this.pnPopupMain, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private TextToFlow.cCtrCodeToFlow ctrCodeToFlow1;
        private System.Windows.Forms.RichTextBox rtxtHelpText;
        private Drv.Control.cCtrShadowLabel btnHelp;
        private Drv.Control.cCtrShadowLabel btnCancel;
        private Drv.Control.cCtrShadowLabel btnSave;
    }
}