namespace VisionBase
{
    partial class cPopupAlarmSetting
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnExit = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnSave = new Drv.Control.cCtrShadowLabel(this.components);
            this.ctrControlTreeView1 = new ControlTreeView.cCtrControlTreeView();
            this.btnEditScript = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnChangeImage = new Drv.Control.cCtrShadowLabel(this.components);
            this.picAlarmImage = new System.Windows.Forms.PictureBox();
            this.txtSolution = new System.Windows.Forms.TextBox();
            this.effectLabel12 = new Drv.Control.cCtrEffectLabel();
            this.lbtext = new Drv.Control.cCtrEffectLabel();
            this.effectLabel10 = new Drv.Control.cCtrEffectLabel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lbClose = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAlarmImage)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnPopupMain
            // 
            this.pnPopupMain.Location = new System.Drawing.Point(0, 0);
            this.pnPopupMain.Size = new System.Drawing.Size(845, 584);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.panel1.Controls.Add(this.btnExit);
            this.panel1.Controls.Add(this.btnSave);
            this.panel1.Controls.Add(this.ctrControlTreeView1);
            this.panel1.Controls.Add(this.btnEditScript);
            this.panel1.Controls.Add(this.btnChangeImage);
            this.panel1.Controls.Add(this.picAlarmImage);
            this.panel1.Controls.Add(this.txtSolution);
            this.panel1.Controls.Add(this.effectLabel12);
            this.panel1.Controls.Add(this.lbtext);
            this.panel1.Controls.Add(this.effectLabel10);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(845, 584);
            this.panel1.TabIndex = 23;
            // 
            // btnExit
            // 
            this.btnExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExit.Angle = 0F;
            this.btnExit.BackColor = System.Drawing.Color.Transparent;
            this.btnExit.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnExit.DrawGradient = false;
            this.btnExit.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnExit.Font = new System.Drawing.Font("맑은 고딕", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnExit.ForeColor = System.Drawing.Color.Brown;
            this.btnExit.Location = new System.Drawing.Point(771, 545);
            this.btnExit.Name = "btnExit";
            this.btnExit.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnExit.ShadowColor = System.Drawing.Color.Crimson;
            this.btnExit.Size = new System.Drawing.Size(66, 27);
            this.btnExit.StartColor = System.Drawing.Color.White;
            this.btnExit.TabIndex = 152;
            this.btnExit.Text = "Exit";
            this.btnExit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnExit.XOffset = 0.5F;
            this.btnExit.YOffset = 0.5F;
            this.btnExit.Click += new System.EventHandler(this.lbClose_Click);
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
            this.btnSave.Location = new System.Drawing.Point(705, 545);
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnSave.ShadowColor = System.Drawing.Color.Olive;
            this.btnSave.Size = new System.Drawing.Size(66, 27);
            this.btnSave.StartColor = System.Drawing.Color.White;
            this.btnSave.TabIndex = 151;
            this.btnSave.Text = "Save";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSave.XOffset = 0.5F;
            this.btnSave.YOffset = 0.5F;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // ctrControlTreeView1
            // 
            this.ctrControlTreeView1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ctrControlTreeView1.DrawStyle = ControlTreeView.eTreeViewDrawStyle.VerticalDiagram;
            this.ctrControlTreeView1.Location = new System.Drawing.Point(427, 159);
            this.ctrControlTreeView1.Name = "ctrControlTreeView1";
            this.ctrControlTreeView1.SelectionMode = ControlTreeView.eTreeViewSelectionMode.None;
            this.ctrControlTreeView1.ShowPlusMinus = false;
            this.ctrControlTreeView1.ShowRootLines = false;
            this.ctrControlTreeView1.Size = new System.Drawing.Size(410, 377);
            this.ctrControlTreeView1.TabIndex = 44;
            // 
            // btnEditScript
            // 
            this.btnEditScript.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditScript.Angle = 0F;
            this.btnEditScript.BackColor = System.Drawing.Color.Transparent;
            this.btnEditScript.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Rectangle;
            this.btnEditScript.DrawGradient = false;
            this.btnEditScript.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnEditScript.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnEditScript.ForeColor = System.Drawing.Color.Snow;
            this.btnEditScript.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEditScript.Location = new System.Drawing.Point(692, 130);
            this.btnEditScript.Name = "btnEditScript";
            this.btnEditScript.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnEditScript.ShadowColor = System.Drawing.Color.DimGray;
            this.btnEditScript.Size = new System.Drawing.Size(145, 26);
            this.btnEditScript.StartColor = System.Drawing.Color.White;
            this.btnEditScript.TabIndex = 43;
            this.btnEditScript.Text = "Edit Script";
            this.btnEditScript.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnEditScript.XOffset = 1F;
            this.btnEditScript.YOffset = 1F;
            this.btnEditScript.Click += new System.EventHandler(this.btnEditScript_Click);
            // 
            // btnChangeImage
            // 
            this.btnChangeImage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnChangeImage.Angle = 0F;
            this.btnChangeImage.BackColor = System.Drawing.Color.Transparent;
            this.btnChangeImage.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Rectangle;
            this.btnChangeImage.DrawGradient = false;
            this.btnChangeImage.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnChangeImage.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnChangeImage.ForeColor = System.Drawing.Color.White;
            this.btnChangeImage.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnChangeImage.Location = new System.Drawing.Point(230, 130);
            this.btnChangeImage.Name = "btnChangeImage";
            this.btnChangeImage.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnChangeImage.ShadowColor = System.Drawing.Color.DimGray;
            this.btnChangeImage.Size = new System.Drawing.Size(191, 26);
            this.btnChangeImage.StartColor = System.Drawing.Color.White;
            this.btnChangeImage.TabIndex = 42;
            this.btnChangeImage.Text = "Change Image";
            this.btnChangeImage.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnChangeImage.XOffset = 1F;
            this.btnChangeImage.YOffset = 1F;
            this.btnChangeImage.Click += new System.EventHandler(this.btnChangeImage_Click);
            // 
            // picAlarmImage
            // 
            this.picAlarmImage.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.picAlarmImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.picAlarmImage.Location = new System.Drawing.Point(11, 159);
            this.picAlarmImage.Name = "picAlarmImage";
            this.picAlarmImage.Size = new System.Drawing.Size(410, 377);
            this.picAlarmImage.TabIndex = 36;
            this.picAlarmImage.TabStop = false;
            // 
            // txtSolution
            // 
            this.txtSolution.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtSolution.Location = new System.Drawing.Point(137, 61);
            this.txtSolution.Multiline = true;
            this.txtSolution.Name = "txtSolution";
            this.txtSolution.ReadOnly = true;
            this.txtSolution.Size = new System.Drawing.Size(700, 61);
            this.txtSolution.TabIndex = 35;
            this.txtSolution.Text = " ";
            // 
            // effectLabel12
            // 
            this.effectLabel12.BorderStyle = System.Windows.Forms.Border3DStyle.Flat;
            this.effectLabel12.DirectionVertical = false;
            this.effectLabel12.EndGradientColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.effectLabel12.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.effectLabel12.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.effectLabel12.Location = new System.Drawing.Point(8, 61);
            this.effectLabel12.Name = "effectLabel12";
            this.effectLabel12.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.effectLabel12.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.effectLabel12.Size = new System.Drawing.Size(126, 61);
            this.effectLabel12.StartGradientColor = System.Drawing.Color.LightGray;
            this.effectLabel12.TabIndex = 34;
            this.effectLabel12.Text = "Solution";
            this.effectLabel12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbtext
            // 
            this.lbtext.BorderStyle = System.Windows.Forms.Border3DStyle.Flat;
            this.lbtext.DirectionVertical = false;
            this.lbtext.EndGradientColor = System.Drawing.Color.White;
            this.lbtext.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbtext.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.lbtext.Location = new System.Drawing.Point(137, 31);
            this.lbtext.Name = "lbtext";
            this.lbtext.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lbtext.Size = new System.Drawing.Size(700, 28);
            this.lbtext.StartGradientColor = System.Drawing.Color.White;
            this.lbtext.TabIndex = 33;
            this.lbtext.Text = " ";
            this.lbtext.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // effectLabel10
            // 
            this.effectLabel10.BorderStyle = System.Windows.Forms.Border3DStyle.Flat;
            this.effectLabel10.DirectionVertical = false;
            this.effectLabel10.EndGradientColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.effectLabel10.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.effectLabel10.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.effectLabel10.Location = new System.Drawing.Point(8, 31);
            this.effectLabel10.Name = "effectLabel10";
            this.effectLabel10.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.effectLabel10.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.effectLabel10.Size = new System.Drawing.Size(126, 28);
            this.effectLabel10.StartGradientColor = System.Drawing.Color.LightGray;
            this.effectLabel10.TabIndex = 32;
            this.effectLabel10.Text = "Alarm";
            this.effectLabel10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Black;
            this.panel2.Controls.Add(this.lbClose);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(845, 25);
            this.panel2.TabIndex = 45;
            this.panel2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel2_MouseDown);
            // 
            // lbClose
            // 
            this.lbClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbClose.AutoSize = true;
            this.lbClose.Font = new System.Drawing.Font("맑은 고딕", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbClose.ForeColor = System.Drawing.Color.Brown;
            this.lbClose.Location = new System.Drawing.Point(803, 3);
            this.lbClose.Name = "lbClose";
            this.lbClose.Size = new System.Drawing.Size(41, 17);
            this.lbClose.TabIndex = 1;
            this.lbClose.Text = "Close";
            this.lbClose.Click += new System.EventHandler(this.lbClose_Click);
            // 
            // cPopupAlarmSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkRed;
            this.ClientSize = new System.Drawing.Size(847, 584);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "cPopupAlarmSetting";
            this.Padding = new System.Windows.Forms.Padding(0);
            this.TopMost = true;
            this.Load += new System.EventHandler(this.PopupAlarm_Load);
            this.Shown += new System.EventHandler(this.PopupAlarm_Shown);
            this.Controls.SetChildIndex(this.pnPopupMain, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.panel2, 0);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAlarmImage)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox picAlarmImage;
        private System.Windows.Forms.TextBox txtSolution;
        private Drv.Control.cCtrEffectLabel effectLabel12;
        private Drv.Control.cCtrEffectLabel lbtext;
        private Drv.Control.cCtrEffectLabel effectLabel10;
        private Drv.Control.cCtrShadowLabel btnEditScript;
        private Drv.Control.cCtrShadowLabel btnChangeImage;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lbClose;
        private ControlTreeView.cCtrControlTreeView ctrControlTreeView1;
        private Drv.Control.cCtrShadowLabel btnExit;
        private Drv.Control.cCtrShadowLabel btnSave;
    }
}