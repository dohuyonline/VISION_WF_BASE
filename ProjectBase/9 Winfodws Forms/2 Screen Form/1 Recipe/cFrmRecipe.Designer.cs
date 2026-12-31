namespace VisionBase
{
    partial class cFrmRecipe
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
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem(new string[] {
            "1",
            "ABCD"}, -1);
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(cFrmRecipe));
            this.pnRcpList = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lstPPLIST = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnSelectRecipe = new System.Windows.Forms.Label();
            this.btnRemoveRecipe = new System.Windows.Forms.Label();
            this.btnNewRecipe = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnSaveRecipe = new System.Windows.Forms.Label();
            this.btnSaveAsRecipe = new System.Windows.Forms.Label();
            this.pnRightMenu.SuspendLayout();
            this.pnRcpList.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnScreen
            // 
            this.pnScreen.Size = new System.Drawing.Size(1594, 886);
            // 
            // pnRightMenu
            // 
            this.pnRightMenu.Controls.Add(this.btnSaveAsRecipe);
            this.pnRightMenu.Controls.Add(this.btnSaveRecipe);
            this.pnRightMenu.Location = new System.Drawing.Point(1424, 10);
            this.pnRightMenu.Controls.SetChildIndex(this.btnSaveRecipe, 0);
            this.pnRightMenu.Controls.SetChildIndex(this.btnSaveAsRecipe, 0);
            // 
            // pnRcpList
            // 
            this.pnRcpList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(127)))), ((int)(((byte)(127)))));
            this.pnRcpList.Controls.Add(this.label3);
            this.pnRcpList.Controls.Add(this.label2);
            this.pnRcpList.Controls.Add(this.label1);
            this.pnRcpList.Controls.Add(this.lstPPLIST);
            this.pnRcpList.Controls.Add(this.btnSelectRecipe);
            this.pnRcpList.Controls.Add(this.btnRemoveRecipe);
            this.pnRcpList.Controls.Add(this.btnNewRecipe);
            this.pnRcpList.Controls.Add(this.label4);
            this.pnRcpList.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnRcpList.Location = new System.Drawing.Point(1604, 10);
            this.pnRcpList.Name = "pnRcpList";
            this.pnRcpList.Size = new System.Drawing.Size(300, 886);
            this.pnRcpList.TabIndex = 460;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label3.Location = new System.Drawing.Point(41, 735);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(258, 27);
            this.label3.TabIndex = 550;
            this.label3.Text = "PP";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label2.Location = new System.Drawing.Point(3, 735);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 27);
            this.label2.TabIndex = 549;
            this.label2.Text = "1";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label1.Location = new System.Drawing.Point(3, 706);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(140, 27);
            this.label1.TabIndex = 548;
            this.label1.Text = "SELECTED";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lstPPLIST
            // 
            this.lstPPLIST.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(127)))), ((int)(((byte)(127)))));
            this.lstPPLIST.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2});
            this.lstPPLIST.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lstPPLIST.ForeColor = System.Drawing.Color.White;
            this.lstPPLIST.FullRowSelect = true;
            this.lstPPLIST.HideSelection = false;
            this.lstPPLIST.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1});
            this.lstPPLIST.Location = new System.Drawing.Point(5, 15);
            this.lstPPLIST.MultiSelect = false;
            this.lstPPLIST.Name = "lstPPLIST";
            this.lstPPLIST.Size = new System.Drawing.Size(293, 687);
            this.lstPPLIST.TabIndex = 547;
            this.lstPPLIST.UseCompatibleStateImageBehavior = false;
            this.lstPPLIST.View = System.Windows.Forms.View.Details;
            this.lstPPLIST.SelectedIndexChanged += new System.EventHandler(this.lstPPLIST_SelectedIndexChanged);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "NUM";
            this.columnHeader1.Width = 50;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "PPID";
            this.columnHeader2.Width = 200;
            // 
            // btnSelectRecipe
            // 
            this.btnSelectRecipe.BackColor = System.Drawing.Color.Transparent;
            this.btnSelectRecipe.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSelectRecipe.ForeColor = System.Drawing.Color.White;
            this.btnSelectRecipe.Image = ((System.Drawing.Image)(resources.GetObject("btnSelectRecipe.Image")));
            this.btnSelectRecipe.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSelectRecipe.Location = new System.Drawing.Point(9, 775);
            this.btnSelectRecipe.Name = "btnSelectRecipe";
            this.btnSelectRecipe.Size = new System.Drawing.Size(286, 49);
            this.btnSelectRecipe.TabIndex = 463;
            this.btnSelectRecipe.Text = "        Select Work Recipe";
            this.btnSelectRecipe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSelectRecipe.Click += new System.EventHandler(this.btnSelectRecipe_Click);
            // 
            // btnRemoveRecipe
            // 
            this.btnRemoveRecipe.BackColor = System.Drawing.Color.Transparent;
            this.btnRemoveRecipe.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnRemoveRecipe.ForeColor = System.Drawing.Color.White;
            this.btnRemoveRecipe.Image = ((System.Drawing.Image)(resources.GetObject("btnRemoveRecipe.Image")));
            this.btnRemoveRecipe.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRemoveRecipe.Location = new System.Drawing.Point(154, 832);
            this.btnRemoveRecipe.Name = "btnRemoveRecipe";
            this.btnRemoveRecipe.Size = new System.Drawing.Size(141, 49);
            this.btnRemoveRecipe.TabIndex = 462;
            this.btnRemoveRecipe.Text = "       Remove";
            this.btnRemoveRecipe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRemoveRecipe.Click += new System.EventHandler(this.btnRemoveRecipe_Click);
            // 
            // btnNewRecipe
            // 
            this.btnNewRecipe.BackColor = System.Drawing.Color.Transparent;
            this.btnNewRecipe.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnNewRecipe.ForeColor = System.Drawing.Color.White;
            this.btnNewRecipe.Image = ((System.Drawing.Image)(resources.GetObject("btnNewRecipe.Image")));
            this.btnNewRecipe.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNewRecipe.Location = new System.Drawing.Point(9, 832);
            this.btnNewRecipe.Name = "btnNewRecipe";
            this.btnNewRecipe.Size = new System.Drawing.Size(141, 49);
            this.btnNewRecipe.TabIndex = 461;
            this.btnNewRecipe.Text = "        New";
            this.btnNewRecipe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNewRecipe.Click += new System.EventHandler(this.btnNewRecipe_Click);
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.ForeColor = System.Drawing.Color.DimGray;
            this.label4.Location = new System.Drawing.Point(0, 15);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(3, 798);
            this.label4.TabIndex = 460;
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSaveRecipe
            // 
            this.btnSaveRecipe.BackColor = System.Drawing.Color.Transparent;
            this.btnSaveRecipe.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSaveRecipe.ForeColor = System.Drawing.Color.White;
            this.btnSaveRecipe.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSaveRecipe.Location = new System.Drawing.Point(34, 775);
            this.btnSaveRecipe.Name = "btnSaveRecipe";
            this.btnSaveRecipe.Size = new System.Drawing.Size(140, 50);
            this.btnSaveRecipe.TabIndex = 456;
            this.btnSaveRecipe.Text = "        Save";
            this.btnSaveRecipe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSaveRecipe.Click += new System.EventHandler(this.btnSaveRecipe_Click);
            // 
            // btnSaveAsRecipe
            // 
            this.btnSaveAsRecipe.BackColor = System.Drawing.Color.Transparent;
            this.btnSaveAsRecipe.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSaveAsRecipe.ForeColor = System.Drawing.Color.White;
            this.btnSaveAsRecipe.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSaveAsRecipe.Location = new System.Drawing.Point(34, 827);
            this.btnSaveAsRecipe.Name = "btnSaveAsRecipe";
            this.btnSaveAsRecipe.Size = new System.Drawing.Size(140, 50);
            this.btnSaveAsRecipe.TabIndex = 457;
            this.btnSaveAsRecipe.Text = "        Save As";
            this.btnSaveAsRecipe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cFrmRecipe
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1914, 906);
            this.Controls.Add(this.pnRcpList);
            this.Name = "cFrmRecipe";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.frmRecipe_Load);
            this.Shown += new System.EventHandler(this.frmRecipe_Shown);
            this.VisibleChanged += new System.EventHandler(this.frmRecipe_VisibleChanged);
            this.Controls.SetChildIndex(this.pnRcpList, 0);
            this.Controls.SetChildIndex(this.pnScreen, 0);
            this.Controls.SetChildIndex(this.pnRightMenu, 0);
            this.pnRightMenu.ResumeLayout(false);
            this.pnRcpList.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnRcpList;
        private System.Windows.Forms.Label btnSaveRecipe;
        private System.Windows.Forms.Label btnSelectRecipe;
        private System.Windows.Forms.Label btnRemoveRecipe;
        private System.Windows.Forms.Label btnNewRecipe;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label btnSaveAsRecipe;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListView lstPPLIST;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
    }
}