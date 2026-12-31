namespace VisionBase
{
    partial class cFrmRecipeParameters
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(cFrmRecipeParameters));
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbCurrentName = new System.Windows.Forms.Label();
            this.lbCurrentID = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pnExp = new Drv.Control.cCtrExpanderPanel();
            this.cCtrExpanderItem1 = new Drv.Control.cCtrExpanderItem();
            this.panel1.SuspendLayout();
            this.pnExp.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.lbCurrentName);
            this.panel1.Controls.Add(this.lbCurrentID);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(10, 10);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(880, 47);
            this.panel1.TabIndex = 486;
            // 
            // lbCurrentName
            // 
            this.lbCurrentName.BackColor = System.Drawing.Color.Transparent;
            this.lbCurrentName.Dock = System.Windows.Forms.DockStyle.Left;
            this.lbCurrentName.Font = new System.Drawing.Font("Malgun Gothic", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbCurrentName.ForeColor = System.Drawing.Color.Gold;
            this.lbCurrentName.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbCurrentName.Location = new System.Drawing.Point(131, 0);
            this.lbCurrentName.Name = "lbCurrentName";
            this.lbCurrentName.Size = new System.Drawing.Size(967, 47);
            this.lbCurrentName.TabIndex = 552;
            this.lbCurrentName.Text = "PP";
            this.lbCurrentName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbCurrentName.Click += new System.EventHandler(this.lbCurrentName_Click);
            // 
            // lbCurrentID
            // 
            this.lbCurrentID.BackColor = System.Drawing.Color.Transparent;
            this.lbCurrentID.Dock = System.Windows.Forms.DockStyle.Left;
            this.lbCurrentID.Font = new System.Drawing.Font("Malgun Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbCurrentID.ForeColor = System.Drawing.Color.Gold;
            this.lbCurrentID.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbCurrentID.Location = new System.Drawing.Point(92, 0);
            this.lbCurrentID.Name = "lbCurrentID";
            this.lbCurrentID.Size = new System.Drawing.Size(39, 47);
            this.lbCurrentID.TabIndex = 551;
            this.lbCurrentID.Text = "1";
            this.lbCurrentID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Dock = System.Windows.Forms.DockStyle.Left;
            this.label1.Font = new System.Drawing.Font("Malgun Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 47);
            this.label1.TabIndex = 549;
            this.label1.Text = "CURRENT";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnExp
            // 
            this.pnExp.AutoScroll = true;
            this.pnExp.BackColor = System.Drawing.Color.Transparent;
            this.pnExp.ClickColor = System.Drawing.Color.White;
            this.pnExp.Controls.Add(this.cCtrExpanderItem1);
            this.pnExp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnExp.ExtendOnlyOne = true;
            this.pnExp.Location = new System.Drawing.Point(10, 57);
            this.pnExp.Name = "pnExp";
            this.pnExp.Size = new System.Drawing.Size(880, 819);
            this.pnExp.TabIndex = 487;
            this.pnExp.TitleHeight = 30;
            // 
            // cCtrExpanderItem1
            // 
            this.cCtrExpanderItem1.Dock = System.Windows.Forms.DockStyle.Top;
            this.cCtrExpanderItem1.DownBtnImage = ((System.Drawing.Image)(resources.GetObject("cCtrExpanderItem1.DownBtnImage")));
            this.cCtrExpanderItem1.EndGradientColor = System.Drawing.Color.White;
            this.cCtrExpanderItem1.ExpanderSize = new System.Drawing.Size(880, 219);
            this.cCtrExpanderItem1.Extend = true;
            this.cCtrExpanderItem1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.cCtrExpanderItem1.Location = new System.Drawing.Point(0, 0);
            this.cCtrExpanderItem1.Name = "cCtrExpanderItem1";
            this.cCtrExpanderItem1.Size = new System.Drawing.Size(880, 219);
            this.cCtrExpanderItem1.StartGradientColor = System.Drawing.Color.Silver;
            this.cCtrExpanderItem1.TabIndex = 1;
            this.cCtrExpanderItem1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cCtrExpanderItem1.TextFont = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cCtrExpanderItem1.TitleHeight = 30;
            this.cCtrExpanderItem1.TitleName = "";
            this.cCtrExpanderItem1.TitleText = "   Title";
            this.cCtrExpanderItem1.UpBtnImage = ((System.Drawing.Image)(resources.GetObject("cCtrExpanderItem1.UpBtnImage")));
            // 
            // cFrmRecipeParameters
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(900, 886);
            this.Controls.Add(this.pnExp);
            this.Controls.Add(this.panel1);
            this.MaximumSize = new System.Drawing.Size(900, 886);
            this.Name = "cFrmRecipeParameters";
            this.WindowState = System.Windows.Forms.FormWindowState.Normal;
            this.VisibleChanged += new System.EventHandler(this.frmRecipeParameters_VisibleChanged);
            this.panel1.ResumeLayout(false);
            this.pnExp.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private Drv.Control.cCtrExpanderPanel pnExp;
        private Drv.Control.cCtrExpanderItem cCtrExpanderItem1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbCurrentName;
        private System.Windows.Forms.Label lbCurrentID;
    }
}