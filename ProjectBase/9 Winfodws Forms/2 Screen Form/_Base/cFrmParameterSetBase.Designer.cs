namespace VisionBase
{
    partial class cFrmParameterSetBase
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
            this.pnParams = new Drv.Control.cCtrDoubleBufferPanel();
            this.btnReload = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnSave = new Drv.Control.cCtrShadowLabel(this.components);
            this.SuspendLayout();
            // 
            // pnParams
            // 
            this.pnParams.AutoScroll = true;
            this.pnParams.BackColor = System.Drawing.Color.Transparent;
            this.pnParams.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnParams.Location = new System.Drawing.Point(0, 0);
            this.pnParams.Name = "pnParams";
            this.pnParams.Size = new System.Drawing.Size(1914, 789);
            this.pnParams.TabIndex = 0;
            // 
            // btnReload
            // 
            this.btnReload.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReload.Angle = 0F;
            this.btnReload.BackColor = System.Drawing.Color.Transparent;
            this.btnReload.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnReload.DrawGradient = false;
            this.btnReload.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnReload.Font = new System.Drawing.Font("Malgun Gothic", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnReload.ForeColor = System.Drawing.Color.White;
            this.btnReload.Location = new System.Drawing.Point(1780, 798);
            this.btnReload.Name = "btnReload";
            this.btnReload.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnReload.ShadowColor = System.Drawing.Color.DimGray;
            this.btnReload.Size = new System.Drawing.Size(70, 23);
            this.btnReload.StartColor = System.Drawing.Color.White;
            this.btnReload.TabIndex = 482;
            this.btnReload.Text = "Reload";
            this.btnReload.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnReload.XOffset = 1F;
            this.btnReload.YOffset = 1F;
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Angle = 0F;
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnSave.DrawGradient = false;
            this.btnSave.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnSave.Font = new System.Drawing.Font("Malgun Gothic", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(1850, 798);
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnSave.ShadowColor = System.Drawing.Color.DimGray;
            this.btnSave.Size = new System.Drawing.Size(52, 23);
            this.btnSave.StartColor = System.Drawing.Color.White;
            this.btnSave.TabIndex = 481;
            this.btnSave.Text = "Save";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSave.XOffset = 1F;
            this.btnSave.YOffset = 1F;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // cFrmParameterSetBase
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1914, 906);
            this.Controls.Add(this.btnReload);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.pnParams);
            this.Name = "cFrmParameterSetBase";
            this.Padding = new System.Windows.Forms.Padding(0);
            this.VisibleChanged += new System.EventHandler(this.frmParameterSetBase_VisibleChanged);
            this.ResumeLayout(false);

        }

        #endregion

        private Drv.Control.cCtrDoubleBufferPanel pnParams;
        private Drv.Control.cCtrShadowLabel btnReload;
        private Drv.Control.cCtrShadowLabel btnSave;

    }
}