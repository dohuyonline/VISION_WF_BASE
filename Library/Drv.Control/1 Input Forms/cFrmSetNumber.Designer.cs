
namespace Drv.Control.Input
{
    partial class cFrmSetNumber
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
            this.btn_minus = new System.Windows.Forms.Button();
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.lb_Alarm = new System.Windows.Forms.Label();
            this.txtNum = new System.Windows.Forms.TextBox();
            this.btn_del = new System.Windows.Forms.Button();
            this.btn_num_1 = new System.Windows.Forms.Button();
            this.btn_num_6 = new System.Windows.Forms.Button();
            this.btn_all_del = new System.Windows.Forms.Button();
            this.btn_num_5 = new System.Windows.Forms.Button();
            this.btn_num_8 = new System.Windows.Forms.Button();
            this.btn_num_4 = new System.Windows.Forms.Button();
            this.btn_num_7 = new System.Windows.Forms.Button();
            this.btn_num_0 = new System.Windows.Forms.Button();
            this.btn_num_2 = new System.Windows.Forms.Button();
            this.btn_num_3 = new System.Windows.Forms.Button();
            this.btn_num_9 = new System.Windows.Forms.Button();
            this.btn_Dot = new System.Windows.Forms.Button();
            this.pnUserArea.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel6.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnUserArea
            // 
            this.pnUserArea.Controls.Add(this.btn_minus);
            this.pnUserArea.Controls.Add(this.panel5);
            this.pnUserArea.Controls.Add(this.btn_del);
            this.pnUserArea.Controls.Add(this.btn_num_1);
            this.pnUserArea.Controls.Add(this.btn_num_6);
            this.pnUserArea.Controls.Add(this.btn_all_del);
            this.pnUserArea.Controls.Add(this.btn_num_5);
            this.pnUserArea.Controls.Add(this.btn_num_8);
            this.pnUserArea.Controls.Add(this.btn_num_4);
            this.pnUserArea.Controls.Add(this.btn_num_7);
            this.pnUserArea.Controls.Add(this.btn_num_0);
            this.pnUserArea.Controls.Add(this.btn_num_2);
            this.pnUserArea.Controls.Add(this.btn_num_3);
            this.pnUserArea.Controls.Add(this.btn_num_9);
            this.pnUserArea.Controls.Add(this.btn_Dot);
            this.pnUserArea.Padding = new System.Windows.Forms.Padding(5);
            this.pnUserArea.Size = new System.Drawing.Size(734, 459);
            // 
            // btn_minus
            // 
            this.btn_minus.BackColor = System.Drawing.Color.White;
            this.btn_minus.Font = new System.Drawing.Font("Arial", 26.25F, System.Drawing.FontStyle.Bold);
            this.btn_minus.ForeColor = System.Drawing.Color.Black;
            this.btn_minus.Location = new System.Drawing.Point(538, 123);
            this.btn_minus.Name = "btn_minus";
            this.btn_minus.Size = new System.Drawing.Size(166, 75);
            this.btn_minus.TabIndex = 33;
            this.btn_minus.Text = "-";
            this.btn_minus.UseVisualStyleBackColor = false;
            this.btn_minus.Click += new System.EventHandler(this.NumClickEvents);
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.DimGray;
            this.panel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel5.Controls.Add(this.panel6);
            this.panel5.ForeColor = System.Drawing.Color.White;
            this.panel5.Location = new System.Drawing.Point(8, 8);
            this.panel5.Name = "panel5";
            this.panel5.Padding = new System.Windows.Forms.Padding(2);
            this.panel5.Size = new System.Drawing.Size(716, 100);
            this.panel5.TabIndex = 34;
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.Black;
            this.panel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel6.Controls.Add(this.lb_Alarm);
            this.panel6.Controls.Add(this.txtNum);
            this.panel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel6.ForeColor = System.Drawing.Color.White;
            this.panel6.Location = new System.Drawing.Point(2, 2);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(710, 94);
            this.panel6.TabIndex = 20;
            // 
            // lb_Alarm
            // 
            this.lb_Alarm.AutoSize = true;
            this.lb_Alarm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(40)))), ((int)(((byte)(70)))));
            this.lb_Alarm.ForeColor = System.Drawing.Color.White;
            this.lb_Alarm.Location = new System.Drawing.Point(3, 3);
            this.lb_Alarm.Name = "lb_Alarm";
            this.lb_Alarm.Size = new System.Drawing.Size(21, 19);
            this.lb_Alarm.TabIndex = 15;
            this.lb_Alarm.Text = "  ";
            this.lb_Alarm.Visible = false;
            // 
            // txtNum
            // 
            this.txtNum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(40)))), ((int)(((byte)(70)))));
            this.txtNum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNum.Font = new System.Drawing.Font("Arial", 48F, System.Drawing.FontStyle.Bold);
            this.txtNum.ForeColor = System.Drawing.Color.White;
            this.txtNum.Location = new System.Drawing.Point(0, 0);
            this.txtNum.Multiline = true;
            this.txtNum.Name = "txtNum";
            this.txtNum.Size = new System.Drawing.Size(708, 92);
            this.txtNum.TabIndex = 58;
            this.txtNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtNum.TextChanged += new System.EventHandler(this.lbNum_TextChanged);
            this.txtNum.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.lbNum_KeyPress);
            // 
            // btn_del
            // 
            this.btn_del.BackColor = System.Drawing.Color.White;
            this.btn_del.Font = new System.Drawing.Font("Arial", 21.75F, System.Drawing.FontStyle.Bold);
            this.btn_del.ForeColor = System.Drawing.Color.Black;
            this.btn_del.Location = new System.Drawing.Point(538, 204);
            this.btn_del.Name = "btn_del";
            this.btn_del.Size = new System.Drawing.Size(166, 75);
            this.btn_del.TabIndex = 32;
            this.btn_del.Text = "BACK";
            this.btn_del.UseVisualStyleBackColor = false;
            this.btn_del.Click += new System.EventHandler(this.NumClickEvents);
            // 
            // btn_num_1
            // 
            this.btn_num_1.BackColor = System.Drawing.Color.White;
            this.btn_num_1.Font = new System.Drawing.Font("Arial", 26.25F, System.Drawing.FontStyle.Bold);
            this.btn_num_1.ForeColor = System.Drawing.Color.Black;
            this.btn_num_1.Location = new System.Drawing.Point(28, 285);
            this.btn_num_1.Name = "btn_num_1";
            this.btn_num_1.Size = new System.Drawing.Size(166, 75);
            this.btn_num_1.TabIndex = 20;
            this.btn_num_1.Text = "1";
            this.btn_num_1.UseVisualStyleBackColor = false;
            this.btn_num_1.Click += new System.EventHandler(this.NumClickEvents);
            // 
            // btn_num_6
            // 
            this.btn_num_6.BackColor = System.Drawing.Color.White;
            this.btn_num_6.Font = new System.Drawing.Font("Arial", 26.25F, System.Drawing.FontStyle.Bold);
            this.btn_num_6.ForeColor = System.Drawing.Color.Black;
            this.btn_num_6.Location = new System.Drawing.Point(368, 204);
            this.btn_num_6.Name = "btn_num_6";
            this.btn_num_6.Size = new System.Drawing.Size(166, 75);
            this.btn_num_6.TabIndex = 25;
            this.btn_num_6.Text = "6";
            this.btn_num_6.UseVisualStyleBackColor = false;
            this.btn_num_6.Click += new System.EventHandler(this.NumClickEvents);
            // 
            // btn_all_del
            // 
            this.btn_all_del.BackColor = System.Drawing.Color.White;
            this.btn_all_del.Font = new System.Drawing.Font("Arial", 21.75F, System.Drawing.FontStyle.Bold);
            this.btn_all_del.ForeColor = System.Drawing.Color.Black;
            this.btn_all_del.Location = new System.Drawing.Point(538, 285);
            this.btn_all_del.Name = "btn_all_del";
            this.btn_all_del.Size = new System.Drawing.Size(166, 156);
            this.btn_all_del.TabIndex = 31;
            this.btn_all_del.Text = "CLEAR";
            this.btn_all_del.UseVisualStyleBackColor = false;
            this.btn_all_del.Click += new System.EventHandler(this.NumClickEvents);
            // 
            // btn_num_5
            // 
            this.btn_num_5.BackColor = System.Drawing.Color.White;
            this.btn_num_5.Font = new System.Drawing.Font("Arial", 26.25F, System.Drawing.FontStyle.Bold);
            this.btn_num_5.ForeColor = System.Drawing.Color.Black;
            this.btn_num_5.Location = new System.Drawing.Point(198, 204);
            this.btn_num_5.Name = "btn_num_5";
            this.btn_num_5.Size = new System.Drawing.Size(166, 75);
            this.btn_num_5.TabIndex = 24;
            this.btn_num_5.Text = "5";
            this.btn_num_5.UseVisualStyleBackColor = false;
            this.btn_num_5.Click += new System.EventHandler(this.NumClickEvents);
            // 
            // btn_num_8
            // 
            this.btn_num_8.BackColor = System.Drawing.Color.White;
            this.btn_num_8.Font = new System.Drawing.Font("Arial", 26.25F, System.Drawing.FontStyle.Bold);
            this.btn_num_8.ForeColor = System.Drawing.Color.Black;
            this.btn_num_8.Location = new System.Drawing.Point(198, 123);
            this.btn_num_8.Name = "btn_num_8";
            this.btn_num_8.Size = new System.Drawing.Size(166, 75);
            this.btn_num_8.TabIndex = 27;
            this.btn_num_8.Text = "8";
            this.btn_num_8.UseVisualStyleBackColor = false;
            this.btn_num_8.Click += new System.EventHandler(this.NumClickEvents);
            // 
            // btn_num_4
            // 
            this.btn_num_4.BackColor = System.Drawing.Color.White;
            this.btn_num_4.Font = new System.Drawing.Font("Arial", 26.25F, System.Drawing.FontStyle.Bold);
            this.btn_num_4.ForeColor = System.Drawing.Color.Black;
            this.btn_num_4.Location = new System.Drawing.Point(28, 204);
            this.btn_num_4.Name = "btn_num_4";
            this.btn_num_4.Size = new System.Drawing.Size(166, 75);
            this.btn_num_4.TabIndex = 23;
            this.btn_num_4.Text = "4";
            this.btn_num_4.UseVisualStyleBackColor = false;
            this.btn_num_4.Click += new System.EventHandler(this.NumClickEvents);
            // 
            // btn_num_7
            // 
            this.btn_num_7.BackColor = System.Drawing.Color.White;
            this.btn_num_7.Font = new System.Drawing.Font("Arial", 26.25F, System.Drawing.FontStyle.Bold);
            this.btn_num_7.ForeColor = System.Drawing.Color.Black;
            this.btn_num_7.Location = new System.Drawing.Point(28, 123);
            this.btn_num_7.Name = "btn_num_7";
            this.btn_num_7.Size = new System.Drawing.Size(166, 75);
            this.btn_num_7.TabIndex = 26;
            this.btn_num_7.Text = "7";
            this.btn_num_7.UseVisualStyleBackColor = false;
            this.btn_num_7.Click += new System.EventHandler(this.NumClickEvents);
            // 
            // btn_num_0
            // 
            this.btn_num_0.BackColor = System.Drawing.Color.White;
            this.btn_num_0.Font = new System.Drawing.Font("Arial", 26.25F, System.Drawing.FontStyle.Bold);
            this.btn_num_0.ForeColor = System.Drawing.Color.Black;
            this.btn_num_0.Location = new System.Drawing.Point(28, 366);
            this.btn_num_0.Name = "btn_num_0";
            this.btn_num_0.Size = new System.Drawing.Size(336, 75);
            this.btn_num_0.TabIndex = 29;
            this.btn_num_0.Text = "0";
            this.btn_num_0.UseVisualStyleBackColor = false;
            this.btn_num_0.Click += new System.EventHandler(this.NumClickEvents);
            // 
            // btn_num_2
            // 
            this.btn_num_2.BackColor = System.Drawing.Color.White;
            this.btn_num_2.Font = new System.Drawing.Font("Arial", 26.25F, System.Drawing.FontStyle.Bold);
            this.btn_num_2.ForeColor = System.Drawing.Color.Black;
            this.btn_num_2.Location = new System.Drawing.Point(198, 285);
            this.btn_num_2.Name = "btn_num_2";
            this.btn_num_2.Size = new System.Drawing.Size(166, 75);
            this.btn_num_2.TabIndex = 21;
            this.btn_num_2.Text = "2";
            this.btn_num_2.UseVisualStyleBackColor = false;
            this.btn_num_2.Click += new System.EventHandler(this.NumClickEvents);
            // 
            // btn_num_3
            // 
            this.btn_num_3.BackColor = System.Drawing.Color.White;
            this.btn_num_3.Font = new System.Drawing.Font("Arial", 26.25F, System.Drawing.FontStyle.Bold);
            this.btn_num_3.ForeColor = System.Drawing.Color.Black;
            this.btn_num_3.Location = new System.Drawing.Point(368, 285);
            this.btn_num_3.Name = "btn_num_3";
            this.btn_num_3.Size = new System.Drawing.Size(166, 75);
            this.btn_num_3.TabIndex = 22;
            this.btn_num_3.Text = "3";
            this.btn_num_3.UseVisualStyleBackColor = false;
            this.btn_num_3.Click += new System.EventHandler(this.NumClickEvents);
            // 
            // btn_num_9
            // 
            this.btn_num_9.BackColor = System.Drawing.Color.White;
            this.btn_num_9.Font = new System.Drawing.Font("Arial", 26.25F, System.Drawing.FontStyle.Bold);
            this.btn_num_9.ForeColor = System.Drawing.Color.Black;
            this.btn_num_9.Location = new System.Drawing.Point(368, 123);
            this.btn_num_9.Name = "btn_num_9";
            this.btn_num_9.Size = new System.Drawing.Size(166, 75);
            this.btn_num_9.TabIndex = 28;
            this.btn_num_9.Text = "9";
            this.btn_num_9.UseVisualStyleBackColor = false;
            this.btn_num_9.Click += new System.EventHandler(this.NumClickEvents);
            // 
            // btn_Dot
            // 
            this.btn_Dot.BackColor = System.Drawing.Color.White;
            this.btn_Dot.Font = new System.Drawing.Font("Arial", 26.25F, System.Drawing.FontStyle.Bold);
            this.btn_Dot.ForeColor = System.Drawing.Color.Black;
            this.btn_Dot.Location = new System.Drawing.Point(368, 366);
            this.btn_Dot.Name = "btn_Dot";
            this.btn_Dot.Size = new System.Drawing.Size(166, 75);
            this.btn_Dot.TabIndex = 30;
            this.btn_Dot.Text = ".";
            this.btn_Dot.UseVisualStyleBackColor = false;
            this.btn_Dot.Click += new System.EventHandler(this.NumClickEvents);
            // 
            // frmSetNumber
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(769, 783);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmSetNumber";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmSetBool_FormClosing);
            this.pnUserArea.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_minus;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Label lb_Alarm;
        private System.Windows.Forms.Button btn_del;
        private System.Windows.Forms.Button btn_num_1;
        private System.Windows.Forms.Button btn_num_6;
        private System.Windows.Forms.Button btn_all_del;
        private System.Windows.Forms.Button btn_num_5;
        private System.Windows.Forms.Button btn_num_8;
        private System.Windows.Forms.Button btn_num_4;
        private System.Windows.Forms.Button btn_num_7;
        private System.Windows.Forms.Button btn_num_0;
        private System.Windows.Forms.Button btn_num_2;
        private System.Windows.Forms.Button btn_num_3;
        private System.Windows.Forms.Button btn_num_9;
        private System.Windows.Forms.Button btn_Dot;
        protected System.Windows.Forms.TextBox txtNum;
    }
}