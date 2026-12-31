
namespace Drv.Control.Input
{
    partial class cFrmSetStringPath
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
            this.btnFolder = new System.Windows.Forms.Button();
            this.pnUserArea.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbTextValue
            // 
            this.lbTextValue.TextChanged += new System.EventHandler(this.lbTextValue_TextChanged);
            // 
            // pnUserArea
            // 
            this.pnUserArea.Controls.Add(this.btnFolder);
            this.pnUserArea.Controls.SetChildIndex(this.lbTextValue, 0);
            this.pnUserArea.Controls.SetChildIndex(this.btnFolder, 0);
            // 
            // btnFolder
            // 
            this.btnFolder.BackColor = System.Drawing.Color.White;
            this.btnFolder.Font = new System.Drawing.Font("Arial", 21.75F, System.Drawing.FontStyle.Bold);
            this.btnFolder.ForeColor = System.Drawing.Color.Black;
            this.btnFolder.Location = new System.Drawing.Point(742, 407);
            this.btnFolder.Name = "btnFolder";
            this.btnFolder.Size = new System.Drawing.Size(181, 70);
            this.btnFolder.TabIndex = 106;
            this.btnFolder.Text = "Folder";
            this.btnFolder.UseVisualStyleBackColor = false;
            this.btnFolder.Visible = false;
            this.btnFolder.Click += new System.EventHandler(this.btnFolder_Click);
            // 
            // frmSetStringPath
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(969, 815);
            this.Name = "frmSetStringPath";
            this.pnUserArea.ResumeLayout(false);
            this.pnUserArea.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnFolder;
    }
}