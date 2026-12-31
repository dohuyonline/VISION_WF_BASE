namespace VisionBase
{
    partial class cFrmManualSequence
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(cFrmManualSequence));
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem("asdfsdf");
            this.pnSequence = new System.Windows.Forms.Panel();
            this.label13 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.UnSelectAll = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnSelectAll = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnSpeed = new Drv.Control.cCtrShadowLabel(this.components);
            this.lb1 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.btnReset = new Drv.Control.cCtrShadowLabel(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.btnOneCycle = new System.Windows.Forms.Button();
            this.timerMonitoring = new System.Windows.Forms.Timer(this.components);
            this.label4 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.listViewLog = new System.Windows.Forms.ListView();
            this.Time = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SequenceName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.RunState = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.StayedTime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.OldStepName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.StepName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnAutoCycle = new Drv.Control.cCtrShadowLabel(this.components);
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnSequence
            // 
            this.pnSequence.AutoScroll = true;
            this.pnSequence.BackColor = System.Drawing.Color.Transparent;
            this.pnSequence.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnSequence.Location = new System.Drawing.Point(13, 43);
            this.pnSequence.Name = "pnSequence";
            this.pnSequence.Size = new System.Drawing.Size(1689, 578);
            this.pnSequence.TabIndex = 499;
            // 
            // label13
            // 
            this.label13.BackColor = System.Drawing.Color.White;
            this.label13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label13.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label13.Location = new System.Drawing.Point(630, 10);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(500, 33);
            this.label13.TabIndex = 497;
            this.label13.Text = "Old Step Name";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.White;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label5.Location = new System.Drawing.Point(521, 10);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(110, 33);
            this.label5.TabIndex = 490;
            this.label5.Text = "Stayed Time";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.White;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label6.Location = new System.Drawing.Point(412, 10);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(110, 33);
            this.label6.TabIndex = 489;
            this.label6.Text = "Run State";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.White;
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label7.Location = new System.Drawing.Point(13, 10);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(400, 33);
            this.label7.TabIndex = 488;
            this.label7.Text = "Sequence Name";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // UnSelectAll
            // 
            this.UnSelectAll.Angle = 0F;
            this.UnSelectAll.BackColor = System.Drawing.Color.Transparent;
            this.UnSelectAll.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.UnSelectAll.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.UnSelectAll.DrawGradient = false;
            this.UnSelectAll.EndColor = System.Drawing.Color.LightSkyBlue;
            this.UnSelectAll.Font = new System.Drawing.Font("맑은 고딕", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.UnSelectAll.ForeColor = System.Drawing.Color.White;
            this.UnSelectAll.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.UnSelectAll.Location = new System.Drawing.Point(154, 104);
            this.UnSelectAll.Name = "UnSelectAll";
            this.UnSelectAll.Padding = new System.Windows.Forms.Padding(10, 0, 25, 0);
            this.UnSelectAll.ShadowColor = System.Drawing.Color.DimGray;
            this.UnSelectAll.Size = new System.Drawing.Size(250, 30);
            this.UnSelectAll.StartColor = System.Drawing.Color.White;
            this.UnSelectAll.TabIndex = 527;
            this.UnSelectAll.Text = "Unselect All ";
            this.UnSelectAll.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.UnSelectAll.XOffset = 1F;
            this.UnSelectAll.YOffset = 1F;
            this.UnSelectAll.Click += new System.EventHandler(this.UnSelectAll_Click);
            // 
            // btnSelectAll
            // 
            this.btnSelectAll.Angle = 0F;
            this.btnSelectAll.BackColor = System.Drawing.Color.Transparent;
            this.btnSelectAll.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.btnSelectAll.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnSelectAll.DrawGradient = false;
            this.btnSelectAll.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnSelectAll.Font = new System.Drawing.Font("맑은 고딕", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSelectAll.ForeColor = System.Drawing.Color.White;
            this.btnSelectAll.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSelectAll.Location = new System.Drawing.Point(154, 66);
            this.btnSelectAll.Name = "btnSelectAll";
            this.btnSelectAll.Padding = new System.Windows.Forms.Padding(10, 0, 25, 0);
            this.btnSelectAll.ShadowColor = System.Drawing.Color.DimGray;
            this.btnSelectAll.Size = new System.Drawing.Size(250, 30);
            this.btnSelectAll.StartColor = System.Drawing.Color.White;
            this.btnSelectAll.TabIndex = 526;
            this.btnSelectAll.Text = "Select All";
            this.btnSelectAll.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSelectAll.XOffset = 1F;
            this.btnSelectAll.YOffset = 1F;
            this.btnSelectAll.Click += new System.EventHandler(this.btnSelectAll_Click);
            // 
            // btnSpeed
            // 
            this.btnSpeed.Angle = 0F;
            this.btnSpeed.BackColor = System.Drawing.Color.Transparent;
            this.btnSpeed.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnSpeed.DrawGradient = false;
            this.btnSpeed.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnSpeed.Font = new System.Drawing.Font("맑은 고딕", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSpeed.ForeColor = System.Drawing.Color.White;
            this.btnSpeed.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSpeed.Location = new System.Drawing.Point(245, 181);
            this.btnSpeed.Name = "btnSpeed";
            this.btnSpeed.Padding = new System.Windows.Forms.Padding(10, 0, 25, 0);
            this.btnSpeed.ShadowColor = System.Drawing.Color.DimGray;
            this.btnSpeed.Size = new System.Drawing.Size(158, 28);
            this.btnSpeed.StartColor = System.Drawing.Color.White;
            this.btnSpeed.TabIndex = 523;
            this.btnSpeed.Tag = "5";
            this.btnSpeed.Text = "5%";
            this.btnSpeed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSpeed.XOffset = 1F;
            this.btnSpeed.YOffset = 1F;
            this.btnSpeed.Click += new System.EventHandler(this.btnSpeed_Click);
            // 
            // lb1
            // 
            this.lb1.BackColor = System.Drawing.Color.Transparent;
            this.lb1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb1.ForeColor = System.Drawing.Color.White;
            this.lb1.Location = new System.Drawing.Point(154, 180);
            this.lb1.Name = "lb1";
            this.lb1.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.lb1.Size = new System.Drawing.Size(250, 30);
            this.lb1.TabIndex = 522;
            this.lb1.Text = "Speed";
            this.lb1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(154, 35);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(250, 30);
            this.label12.TabIndex = 521;
            this.label12.Text = "Option";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnReset
            // 
            this.btnReset.Angle = 0F;
            this.btnReset.BackColor = System.Drawing.Color.Transparent;
            this.btnReset.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.btnReset.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnReset.DrawGradient = false;
            this.btnReset.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnReset.Font = new System.Drawing.Font("맑은 고딕", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnReset.Location = new System.Drawing.Point(154, 142);
            this.btnReset.Name = "btnReset";
            this.btnReset.Padding = new System.Windows.Forms.Padding(10, 0, 25, 0);
            this.btnReset.ShadowColor = System.Drawing.Color.DimGray;
            this.btnReset.Size = new System.Drawing.Size(250, 30);
            this.btnReset.StartColor = System.Drawing.Color.White;
            this.btnReset.TabIndex = 520;
            this.btnReset.Text = "Reset";
            this.btnReset.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReset.XOffset = 1F;
            this.btnReset.YOffset = 1F;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(20, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(114, 30);
            this.label1.TabIndex = 512;
            this.label1.Text = "One Cycle";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnOneCycle
            // 
            this.btnOneCycle.BackColor = System.Drawing.Color.White;
            this.btnOneCycle.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnOneCycle.BackgroundImage")));
            this.btnOneCycle.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnOneCycle.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnOneCycle.ForeColor = System.Drawing.Color.Black;
            this.btnOneCycle.Location = new System.Drawing.Point(20, 65);
            this.btnOneCycle.Name = "btnOneCycle";
            this.btnOneCycle.Size = new System.Drawing.Size(120, 145);
            this.btnOneCycle.TabIndex = 509;
            this.btnOneCycle.UseVisualStyleBackColor = false;
            this.btnOneCycle.Click += new System.EventHandler(this.btnOneCycle_Click);
            this.btnOneCycle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnOneShot_MouseDown);
            this.btnOneCycle.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnOneShot_MouseUp);
            // 
            // timerMonitoring
            // 
            this.timerMonitoring.Tick += new System.EventHandler(this.timerMonitoring_Tick);
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.White;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.Location = new System.Drawing.Point(1129, 10);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(550, 33);
            this.label4.TabIndex = 498;
            this.label4.Text = "Step Name";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.listViewLog);
            this.panel1.Location = new System.Drawing.Point(13, 627);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1257, 246);
            this.panel1.TabIndex = 502;
            // 
            // listViewLog
            // 
            this.listViewLog.AllowColumnReorder = true;
            this.listViewLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.listViewLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listViewLog.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Time,
            this.SequenceName,
            this.RunState,
            this.StayedTime,
            this.OldStepName,
            this.StepName});
            this.listViewLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewLog.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.listViewLog.ForeColor = System.Drawing.Color.Black;
            this.listViewLog.FullRowSelect = true;
            this.listViewLog.HideSelection = false;
            this.listViewLog.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1});
            this.listViewLog.Location = new System.Drawing.Point(0, 0);
            this.listViewLog.MultiSelect = false;
            this.listViewLog.Name = "listViewLog";
            this.listViewLog.Size = new System.Drawing.Size(1255, 244);
            this.listViewLog.TabIndex = 469;
            this.listViewLog.UseCompatibleStateImageBehavior = false;
            this.listViewLog.View = System.Windows.Forms.View.Details;
            // 
            // Time
            // 
            this.Time.Text = "Time";
            this.Time.Width = 160;
            // 
            // SequenceName
            // 
            this.SequenceName.Text = "SequenceName";
            this.SequenceName.Width = 120;
            // 
            // RunState
            // 
            this.RunState.Text = "RunState";
            this.RunState.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.RunState.Width = 100;
            // 
            // StayedTime
            // 
            this.StayedTime.Text = "StayedTime";
            this.StayedTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.StayedTime.Width = 100;
            // 
            // OldStepName
            // 
            this.OldStepName.Text = "Old Step";
            this.OldStepName.Width = 270;
            // 
            // StepName
            // 
            this.StepName.Text = "Step";
            this.StepName.Width = 270;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Transparent;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.btnAutoCycle);
            this.panel3.Controls.Add(this.UnSelectAll);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.btnSelectAll);
            this.panel3.Controls.Add(this.btnOneCycle);
            this.panel3.Controls.Add(this.btnSpeed);
            this.panel3.Controls.Add(this.btnReset);
            this.panel3.Controls.Add(this.lb1);
            this.panel3.Controls.Add(this.label12);
            this.panel3.Location = new System.Drawing.Point(1276, 627);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(426, 246);
            this.panel3.TabIndex = 503;
            // 
            // btnAutoCycle
            // 
            this.btnAutoCycle.Angle = 0F;
            this.btnAutoCycle.BackColor = System.Drawing.Color.Transparent;
            this.btnAutoCycle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.btnAutoCycle.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnAutoCycle.DrawGradient = false;
            this.btnAutoCycle.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnAutoCycle.Font = new System.Drawing.Font("맑은 고딕", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnAutoCycle.ForeColor = System.Drawing.Color.White;
            this.btnAutoCycle.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAutoCycle.Location = new System.Drawing.Point(20, 5);
            this.btnAutoCycle.Name = "btnAutoCycle";
            this.btnAutoCycle.Padding = new System.Windows.Forms.Padding(10, 0, 25, 0);
            this.btnAutoCycle.ShadowColor = System.Drawing.Color.DimGray;
            this.btnAutoCycle.Size = new System.Drawing.Size(120, 30);
            this.btnAutoCycle.StartColor = System.Drawing.Color.White;
            this.btnAutoCycle.TabIndex = 528;
            this.btnAutoCycle.Text = "Auto Cycle";
            this.btnAutoCycle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAutoCycle.XOffset = 1F;
            this.btnAutoCycle.YOffset = 1F;
            this.btnAutoCycle.Click += new System.EventHandler(this.btnAutoCycle_Click);
            // 
            // cFrmManualSequence
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1714, 886);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.pnSequence);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label7);
            this.MaximumSize = new System.Drawing.Size(1714, 886);
            this.Name = "cFrmManualSequence";
            this.Load += new System.EventHandler(this.frmManualSequence_Load);
            this.VisibleChanged += new System.EventHandler(this.cFrmManualSequence_VisibleChanged);
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Panel pnSequence;
        private System.Windows.Forms.Timer timerMonitoring;
        private System.Windows.Forms.Button btnOneCycle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label12;
        private Drv.Control.cCtrShadowLabel btnReset;
        private Drv.Control.cCtrShadowLabel btnSpeed;
        private System.Windows.Forms.Label lb1;
        private Drv.Control.cCtrShadowLabel UnSelectAll;
        private Drv.Control.cCtrShadowLabel btnSelectAll;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ListView listViewLog;
        private System.Windows.Forms.ColumnHeader Time;
        private System.Windows.Forms.ColumnHeader SequenceName;
        private System.Windows.Forms.ColumnHeader RunState;
        private System.Windows.Forms.ColumnHeader StayedTime;
        private System.Windows.Forms.ColumnHeader OldStepName;
        private System.Windows.Forms.ColumnHeader StepName;
        private System.Windows.Forms.Panel panel3;
        private Drv.Control.cCtrShadowLabel btnAutoCycle;
    }
}