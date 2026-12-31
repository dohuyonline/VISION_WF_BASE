namespace VisionBase
{
    partial class cCtrRecentLogViewer
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem(new string[] {
            "yyyy-MM-dd HH:mm:ss:ffff",
            "L_PORT_1",
            "LOAD_REQ",
            "EQ",
            "HOST",
            "SEND",
            "SEND OK"}, -1);
            this.lbLogDirectory = new System.Windows.Forms.Label();
            this.btnLogMain = new System.Windows.Forms.Label();
            this.btnFullScreen = new System.Windows.Forms.Label();
            this.listViewLog = new System.Windows.Forms.ListView();
            this.colDateTime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colModule = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colEvent = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ColFrom = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colTo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colAction = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colData = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SuspendLayout();
            // 
            // lbLogDirectory
            // 
            this.lbLogDirectory.BackColor = System.Drawing.Color.Transparent;
            this.lbLogDirectory.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbLogDirectory.ForeColor = System.Drawing.Color.Black;
            this.lbLogDirectory.Location = new System.Drawing.Point(71, 0);
            this.lbLogDirectory.Name = "lbLogDirectory";
            this.lbLogDirectory.Size = new System.Drawing.Size(99, 30);
            this.lbLogDirectory.TabIndex = 160;
            this.lbLogDirectory.Text = "Log Directory";
            this.lbLogDirectory.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnLogMain
            // 
            this.btnLogMain.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogMain.BackColor = System.Drawing.Color.Transparent;
            this.btnLogMain.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnLogMain.ForeColor = System.Drawing.Color.Black;
            this.btnLogMain.Location = new System.Drawing.Point(927, 0);
            this.btnLogMain.Name = "btnLogMain";
            this.btnLogMain.Size = new System.Drawing.Size(70, 30);
            this.btnLogMain.TabIndex = 159;
            this.btnLogMain.Text = "Main Log";
            this.btnLogMain.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnFullScreen
            // 
            this.btnFullScreen.BackColor = System.Drawing.Color.Transparent;
            this.btnFullScreen.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnFullScreen.ForeColor = System.Drawing.Color.Black;
            this.btnFullScreen.Location = new System.Drawing.Point(3, 0);
            this.btnFullScreen.Name = "btnFullScreen";
            this.btnFullScreen.Size = new System.Drawing.Size(68, 30);
            this.btnFullScreen.TabIndex = 158;
            this.btnFullScreen.Text = "FullScreen";
            this.btnFullScreen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // listViewLog
            // 
            this.listViewLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listViewLog.BackColor = System.Drawing.SystemColors.Control;
            this.listViewLog.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listViewLog.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colDateTime,
            this.colModule,
            this.colEvent,
            this.ColFrom,
            this.colTo,
            this.colAction,
            this.colData});
            this.listViewLog.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.listViewLog.ForeColor = System.Drawing.Color.Black;
            this.listViewLog.FullRowSelect = true;
            this.listViewLog.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listViewLog.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1});
            this.listViewLog.Location = new System.Drawing.Point(0, 33);
            this.listViewLog.MultiSelect = false;
            this.listViewLog.Name = "listViewLog";
            this.listViewLog.Size = new System.Drawing.Size(1000, 267);
            this.listViewLog.TabIndex = 157;
            this.listViewLog.UseCompatibleStateImageBehavior = false;
            this.listViewLog.View = System.Windows.Forms.View.Details;
            this.listViewLog.ColumnWidthChanging += new System.Windows.Forms.ColumnWidthChangingEventHandler(this.listViewLog_ColumnWidthChanging);
            // 
            // colDateTime
            // 
            this.colDateTime.Text = "Date Time";
            this.colDateTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colDateTime.Width = 180;
            // 
            // colModule
            // 
            this.colModule.Text = "Module";
            this.colModule.Width = 100;
            // 
            // colEvent
            // 
            this.colEvent.Text = "Event";
            this.colEvent.Width = 100;
            // 
            // ColFrom
            // 
            this.ColFrom.Text = "From";
            this.ColFrom.Width = 100;
            // 
            // colTo
            // 
            this.colTo.Text = "To";
            this.colTo.Width = 100;
            // 
            // colAction
            // 
            this.colAction.Text = "Action";
            this.colAction.Width = 100;
            // 
            // colData
            // 
            this.colData.Text = "Data";
            this.colData.Width = 100;
            // 
            // ctrRecentLogViewer
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.lbLogDirectory);
            this.Controls.Add(this.btnLogMain);
            this.Controls.Add(this.btnFullScreen);
            this.Controls.Add(this.listViewLog);
            this.Name = "ctrRecentLogViewer";
            this.Size = new System.Drawing.Size(1000, 300);
            this.BackColorChanged += new System.EventHandler(this.ctrRecentLogViewer_BackColorChanged);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbLogDirectory;
        private System.Windows.Forms.Label btnLogMain;
        private System.Windows.Forms.Label btnFullScreen;
        private System.Windows.Forms.ListView listViewLog;
        private System.Windows.Forms.ColumnHeader colDateTime;
        private System.Windows.Forms.ColumnHeader colModule;
        private System.Windows.Forms.ColumnHeader colEvent;
        private System.Windows.Forms.ColumnHeader colAction;
        private System.Windows.Forms.ColumnHeader ColFrom;
        private System.Windows.Forms.ColumnHeader colTo;
        private System.Windows.Forms.ColumnHeader colData;
    }
}
