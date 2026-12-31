namespace VisionBase
{
    partial class cFrmAlarm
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
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.btnReset = new System.Windows.Forms.Label();
            this.btnViewLight = new System.Windows.Forms.Label();
            this.btnViewSerious = new System.Windows.Forms.Label();
            this.btnViewAll = new System.Windows.Forms.Label();
            this.columnHeader13 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader12 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader11 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader10 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader9 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label1 = new System.Windows.Forms.Label();
            this.listOccuredAlarm = new System.Windows.Forms.ListView();
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.listViewLog = new System.Windows.Forms.ListView();
            this.timerUpdate = new System.Windows.Forms.Timer(this.components);
            this.label10 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // richTextBox1
            // 
            this.richTextBox1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.richTextBox1.Location = new System.Drawing.Point(13, 50);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.ReadOnly = true;
            this.richTextBox1.Size = new System.Drawing.Size(1888, 41);
            this.richTextBox1.TabIndex = 234;
            this.richTextBox1.Text = "";
            // 
            // btnReset
            // 
            this.btnReset.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReset.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnReset.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.Font = new System.Drawing.Font("Calibri", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnReset.ForeColor = System.Drawing.Color.Black;
            this.btnReset.Location = new System.Drawing.Point(1791, 10);
            this.btnReset.Margin = new System.Windows.Forms.Padding(0);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(110, 35);
            this.btnReset.TabIndex = 233;
            this.btnReset.Text = "RESET";
            this.btnReset.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnViewLight
            // 
            this.btnViewLight.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewLight.BackColor = System.Drawing.Color.DimGray;
            this.btnViewLight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.btnViewLight.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewLight.Font = new System.Drawing.Font("Calibri", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnViewLight.ForeColor = System.Drawing.Color.Black;
            this.btnViewLight.Location = new System.Drawing.Point(1650, 10);
            this.btnViewLight.Margin = new System.Windows.Forms.Padding(0);
            this.btnViewLight.Name = "btnViewLight";
            this.btnViewLight.Size = new System.Drawing.Size(110, 35);
            this.btnViewLight.TabIndex = 232;
            this.btnViewLight.Text = "LIGHT";
            this.btnViewLight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnViewLight.Click += new System.EventHandler(this.ViewAlarmType);
            // 
            // btnViewSerious
            // 
            this.btnViewSerious.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewSerious.BackColor = System.Drawing.Color.DimGray;
            this.btnViewSerious.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.btnViewSerious.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewSerious.Font = new System.Drawing.Font("Calibri", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnViewSerious.ForeColor = System.Drawing.Color.Black;
            this.btnViewSerious.Location = new System.Drawing.Point(1539, 10);
            this.btnViewSerious.Margin = new System.Windows.Forms.Padding(0);
            this.btnViewSerious.Name = "btnViewSerious";
            this.btnViewSerious.Size = new System.Drawing.Size(110, 35);
            this.btnViewSerious.TabIndex = 230;
            this.btnViewSerious.Text = "SERIOUS";
            this.btnViewSerious.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnViewSerious.Click += new System.EventHandler(this.ViewAlarmType);
            // 
            // btnViewAll
            // 
            this.btnViewAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewAll.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnViewAll.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.btnViewAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewAll.Font = new System.Drawing.Font("Calibri", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnViewAll.ForeColor = System.Drawing.Color.Black;
            this.btnViewAll.Location = new System.Drawing.Point(1428, 10);
            this.btnViewAll.Margin = new System.Windows.Forms.Padding(0);
            this.btnViewAll.Name = "btnViewAll";
            this.btnViewAll.Size = new System.Drawing.Size(110, 35);
            this.btnViewAll.TabIndex = 231;
            this.btnViewAll.Text = "ALL";
            this.btnViewAll.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnViewAll.Click += new System.EventHandler(this.ViewAlarmType);
            // 
            // columnHeader13
            // 
            this.columnHeader13.Text = "Text";
            this.columnHeader13.Width = 690;
            // 
            // columnHeader12
            // 
            this.columnHeader12.Text = "Number";
            this.columnHeader12.Width = 70;
            // 
            // columnHeader11
            // 
            this.columnHeader11.Text = "Level";
            this.columnHeader11.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader11.Width = 100;
            // 
            // columnHeader10
            // 
            this.columnHeader10.Text = "State";
            this.columnHeader10.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader10.Width = 70;
            // 
            // columnHeader9
            // 
            this.columnHeader9.Text = "Time";
            this.columnHeader9.Width = 150;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(13, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(157, 23);
            this.label1.TabIndex = 229;
            this.label1.Text = "Occured Alarm";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // listOccuredAlarm
            // 
            this.listOccuredAlarm.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listOccuredAlarm.BackColor = System.Drawing.Color.Silver;
            this.listOccuredAlarm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listOccuredAlarm.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader9,
            this.columnHeader10,
            this.columnHeader11,
            this.columnHeader12,
            this.columnHeader13});
            this.listOccuredAlarm.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.listOccuredAlarm.ForeColor = System.Drawing.Color.Brown;
            this.listOccuredAlarm.FullRowSelect = true;
            this.listOccuredAlarm.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listOccuredAlarm.HideSelection = false;
            this.listOccuredAlarm.Location = new System.Drawing.Point(12, 97);
            this.listOccuredAlarm.MultiSelect = false;
            this.listOccuredAlarm.Name = "listOccuredAlarm";
            this.listOccuredAlarm.Size = new System.Drawing.Size(1889, 340);
            this.listOccuredAlarm.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.listOccuredAlarm.TabIndex = 228;
            this.listOccuredAlarm.UseCompatibleStateImageBehavior = false;
            this.listOccuredAlarm.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Text";
            this.columnHeader5.Width = 690;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Number";
            this.columnHeader4.Width = 70;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Level";
            this.columnHeader3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader3.Width = 100;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "State";
            this.columnHeader2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader2.Width = 70;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Time";
            this.columnHeader1.Width = 150;
            // 
            // listViewLog
            // 
            this.listViewLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listViewLog.BackColor = System.Drawing.Color.Silver;
            this.listViewLog.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listViewLog.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5});
            this.listViewLog.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.listViewLog.ForeColor = System.Drawing.Color.Black;
            this.listViewLog.FullRowSelect = true;
            this.listViewLog.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listViewLog.HideSelection = false;
            this.listViewLog.Location = new System.Drawing.Point(12, 487);
            this.listViewLog.MultiSelect = false;
            this.listViewLog.Name = "listViewLog";
            this.listViewLog.Size = new System.Drawing.Size(1889, 404);
            this.listViewLog.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.listViewLog.TabIndex = 226;
            this.listViewLog.UseCompatibleStateImageBehavior = false;
            this.listViewLog.View = System.Windows.Forms.View.Details;
            // 
            // timerUpdate
            // 
            this.timerUpdate.Enabled = true;
            this.timerUpdate.Interval = 500;
            this.timerUpdate.Tick += new System.EventHandler(this.timerUpdate_Tick);
            // 
            // label10
            // 
            this.label10.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(13, 461);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(123, 23);
            this.label10.TabIndex = 227;
            this.label10.Text = "Alarm History";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cFrmAlarm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;

            this.ClientSize = new System.Drawing.Size(1914, 906);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnViewLight);
            this.Controls.Add(this.btnViewSerious);
            this.Controls.Add(this.btnViewAll);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.listOccuredAlarm);
            this.Controls.Add(this.listViewLog);
            this.Controls.Add(this.label10);
            this.MaximumSize = new System.Drawing.Size(1914, 906);
            this.Name = "cFrmAlarm";
            this.Load += new System.EventHandler(this.cFrmAlarm_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Label btnReset;
        private System.Windows.Forms.Label btnViewLight;
        private System.Windows.Forms.Label btnViewSerious;
        private System.Windows.Forms.Label btnViewAll;
        private System.Windows.Forms.ColumnHeader columnHeader13;
        private System.Windows.Forms.ColumnHeader columnHeader12;
        private System.Windows.Forms.ColumnHeader columnHeader11;
        private System.Windows.Forms.ColumnHeader columnHeader10;
        private System.Windows.Forms.ColumnHeader columnHeader9;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListView listOccuredAlarm;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ListView listViewLog;
        private System.Windows.Forms.Timer timerUpdate;
        private System.Windows.Forms.Label label10;
    }
}