namespace VisionBase
{
    partial class cFrmRecipeOffset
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(cFrmRecipeOffset));
            this.pnOffset = new Drv.Control.cCtrDoubleBufferPanel();
            this.SuspendLayout();
            // 
            // pnOffset
            // 
            this.pnOffset.BackColor = System.Drawing.Color.Transparent;
            this.pnOffset.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnOffset.Location = new System.Drawing.Point(26, 10);
            this.pnOffset.Name = "pnOffset";
            this.pnOffset.Size = new System.Drawing.Size(864, 866);
            this.pnOffset.TabIndex = 0;
            // 
            // cFrmRecipeOffset
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(900, 886);
            this.Controls.Add(this.pnOffset);
            this.MaximumSize = new System.Drawing.Size(900, 886);
            this.Name = "cFrmRecipeOffset";
            this.Load += new System.EventHandler(this.frmSysConfigMotorAxes_Load);
            this.VisibleChanged += new System.EventHandler(this.frmRecipeParameters_VisibleChanged);
            this.ResumeLayout(false);

        }

        #endregion

        private Drv.Control.cCtrDoubleBufferPanel pnOffset;


    }
}