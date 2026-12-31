namespace Drv.Control
{
    partial class cPopupSelectEnum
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnSelectLevel = new System.Windows.Forms.Panel();
            this.lb4 = new Drv.Control.cCtrEffectLabel();
            this.lb3 = new Drv.Control.cCtrEffectLabel();
            this.lb2 = new Drv.Control.cCtrEffectLabel();
            this.lb1 = new Drv.Control.cCtrEffectLabel();
            this.panel1.SuspendLayout();
            this.pnSelectLevel.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.DimGray;
            this.panel1.Controls.Add(this.btnCancel);
            this.panel1.Controls.Add(this.pnSelectLevel);
            this.panel1.Location = new System.Drawing.Point(10, 10);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(635, 124);
            this.panel1.TabIndex = 11;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.btnCancel.Location = new System.Drawing.Point(478, 78);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(158, 39);
            this.btnCancel.TabIndex = 27;
            this.btnCancel.Text = "CANCEL";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // pnSelectLevel
            // 
            this.pnSelectLevel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnSelectLevel.BackColor = System.Drawing.Color.LightGray;
            this.pnSelectLevel.Controls.Add(this.lb4);
            this.pnSelectLevel.Controls.Add(this.lb3);
            this.pnSelectLevel.Controls.Add(this.lb2);
            this.pnSelectLevel.Controls.Add(this.lb1);
            this.pnSelectLevel.Location = new System.Drawing.Point(0, 0);
            this.pnSelectLevel.Name = "pnSelectLevel";
            this.pnSelectLevel.Size = new System.Drawing.Size(635, 69);
            this.pnSelectLevel.TabIndex = 15;
            // 
            // lb4
            // 
            this.lb4.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.lb4.DirectionVertical = false;
            this.lb4.EndGradientColor = System.Drawing.Color.LightGray;
            this.lb4.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lb4.ForeColor = System.Drawing.Color.DimGray;
            this.lb4.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.lb4.Location = new System.Drawing.Point(479, 0);
            this.lb4.Name = "lb4";
            this.lb4.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lb4.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lb4.Size = new System.Drawing.Size(156, 69);
            this.lb4.StartGradientColor = System.Drawing.Color.Silver;
            this.lb4.TabIndex = 19;
            this.lb4.Text = "  ";
            this.lb4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb4.Click += new System.EventHandler(this.SelectedEvent);
            // 
            // lb3
            // 
            this.lb3.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.lb3.DirectionVertical = false;
            this.lb3.Dock = System.Windows.Forms.DockStyle.Left;
            this.lb3.EndGradientColor = System.Drawing.Color.LightGray;
            this.lb3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lb3.ForeColor = System.Drawing.Color.DimGray;
            this.lb3.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.lb3.Location = new System.Drawing.Point(323, 0);
            this.lb3.Name = "lb3";
            this.lb3.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lb3.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lb3.Size = new System.Drawing.Size(156, 69);
            this.lb3.StartGradientColor = System.Drawing.Color.Silver;
            this.lb3.TabIndex = 18;
            this.lb3.Text = "  ";
            this.lb3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb3.Click += new System.EventHandler(this.SelectedEvent);
            // 
            // lb2
            // 
            this.lb2.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.lb2.DirectionVertical = false;
            this.lb2.Dock = System.Windows.Forms.DockStyle.Left;
            this.lb2.EndGradientColor = System.Drawing.Color.LightGray;
            this.lb2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lb2.ForeColor = System.Drawing.Color.DimGray;
            this.lb2.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.lb2.Location = new System.Drawing.Point(167, 0);
            this.lb2.Name = "lb2";
            this.lb2.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lb2.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lb2.Size = new System.Drawing.Size(156, 69);
            this.lb2.StartGradientColor = System.Drawing.Color.Silver;
            this.lb2.TabIndex = 14;
            this.lb2.Text = "  ";
            this.lb2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb2.Click += new System.EventHandler(this.SelectedEvent);
            // 
            // lb1
            // 
            this.lb1.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
            this.lb1.DirectionVertical = false;
            this.lb1.Dock = System.Windows.Forms.DockStyle.Left;
            this.lb1.EndGradientColor = System.Drawing.Color.LightGray;
            this.lb1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb1.ForeColor = System.Drawing.Color.Black;
            this.lb1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.lb1.Location = new System.Drawing.Point(0, 0);
            this.lb1.MinimumSize = new System.Drawing.Size(151, 70);
            this.lb1.Name = "lb1";
            this.lb1.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lb1.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lb1.Size = new System.Drawing.Size(167, 70);
            this.lb1.StartGradientColor = System.Drawing.Color.Silver;
            this.lb1.TabIndex = 17;
            this.lb1.Text = "  ";
            this.lb1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb1.Click += new System.EventHandler(this.SelectedEvent);
            // 
            // cPopupSelectEnum
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.DimGray;
            this.ClientSize = new System.Drawing.Size(655, 144);
            this.ControlBox = false;
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MinimumSize = new System.Drawing.Size(168, 146);
            this.Name = "cPopupSelectEnum";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.Load += new System.EventHandler(this.PopupLogin_Load);
            this.panel1.ResumeLayout(false);
            this.pnSelectLevel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnSelectLevel;
        private System.Windows.Forms.Button btnCancel;
        private Drv.Control.cCtrEffectLabel lb4;
        private Drv.Control.cCtrEffectLabel lb3;
        private Drv.Control.cCtrEffectLabel lb2;
        private Drv.Control.cCtrEffectLabel lb1;
    }                       
}