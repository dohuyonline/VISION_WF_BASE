namespace VisionBase
{
    partial class cFrmHistoryStepTimeline
    {
        private System.ComponentModel.IContainer components = null;

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.mRootTable = new System.Windows.Forms.TableLayoutPanel();
            this.mFilesBar = new System.Windows.Forms.FlowLayoutPanel();
            this.mOpen = new System.Windows.Forms.Button();
            this.mSelectAllSequences = new System.Windows.Forms.Button();
            this.mClearSequences = new System.Windows.Forms.Button();
            this.mContentLayout = new System.Windows.Forms.TableLayoutPanel();
            this.mTimelinePanel = new System.Windows.Forms.TableLayoutPanel();
            this.mTimeline = new Drv.StepTimeline.cCtrStepTimeline();
            this.mTimeScroll = new System.Windows.Forms.HScrollBar();
            this.mMeasurement = new System.Windows.Forms.Label();
            this.mSequences = new System.Windows.Forms.CheckedListBox();
            this.mRootTable.SuspendLayout();
            this.mFilesBar.SuspendLayout();
            this.mContentLayout.SuspendLayout();
            this.mTimelinePanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // mRootTable
            // 
            this.mRootTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(43)))), ((int)(((byte)(48)))));
            this.mRootTable.ColumnCount = 1;
            this.mRootTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mRootTable.Controls.Add(this.mFilesBar, 0, 0);
            this.mRootTable.Controls.Add(this.mContentLayout, 0, 1);
            this.mRootTable.Controls.Add(this.mMeasurement, 0, 2);
            this.mRootTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mRootTable.Location = new System.Drawing.Point(8, 8);
            this.mRootTable.Margin = new System.Windows.Forms.Padding(0);
            this.mRootTable.Name = "mRootTable";
            this.mRootTable.RowCount = 3;
            this.mRootTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.mRootTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mRootTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.mRootTable.Size = new System.Drawing.Size(1084, 784);
            this.mRootTable.TabIndex = 0;
            // 
            // mFilesBar
            // 
            this.mFilesBar.AutoSize = true;
            this.mFilesBar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.mFilesBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(27)))), ((int)(((byte)(30)))));
            this.mFilesBar.Controls.Add(this.mOpen);
            this.mFilesBar.Controls.Add(this.mSelectAllSequences);
            this.mFilesBar.Controls.Add(this.mClearSequences);
            this.mFilesBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mFilesBar.Location = new System.Drawing.Point(0, 0);
            this.mFilesBar.Margin = new System.Windows.Forms.Padding(0);
            this.mFilesBar.Name = "mFilesBar";
            this.mFilesBar.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.mFilesBar.Size = new System.Drawing.Size(1084, 40);
            this.mFilesBar.TabIndex = 0;
            // 
            // mOpen
            // 
            this.mOpen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(27)))), ((int)(((byte)(30)))));
            this.mOpen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.mOpen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(246)))));
            this.mOpen.Location = new System.Drawing.Point(4, 4);
            this.mOpen.Margin = new System.Windows.Forms.Padding(0, 2, 6, 2);
            this.mOpen.Name = "mOpen";
            this.mOpen.Size = new System.Drawing.Size(100, 32);
            this.mOpen.TabIndex = 0;
            this.mOpen.Text = "로그 열기";
            this.mOpen.UseVisualStyleBackColor = false;
            // 
            // mSelectAllSequences
            // 
            this.mSelectAllSequences.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(27)))), ((int)(((byte)(30)))));
            this.mSelectAllSequences.Enabled = false;
            this.mSelectAllSequences.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.mSelectAllSequences.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(246)))));
            this.mSelectAllSequences.Location = new System.Drawing.Point(110, 2);
            this.mSelectAllSequences.Margin = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.mSelectAllSequences.Name = "mSelectAllSequences";
            this.mSelectAllSequences.Size = new System.Drawing.Size(89, 32);
            this.mSelectAllSequences.TabIndex = 0;
            this.mSelectAllSequences.Text = "전체 선택";
            this.mSelectAllSequences.UseVisualStyleBackColor = false;
            // 
            // mClearSequences
            // 
            this.mClearSequences.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(27)))), ((int)(((byte)(30)))));
            this.mClearSequences.Enabled = false;
            this.mClearSequences.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.mClearSequences.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(246)))));
            this.mClearSequences.Location = new System.Drawing.Point(205, 2);
            this.mClearSequences.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.mClearSequences.Name = "mClearSequences";
            this.mClearSequences.Size = new System.Drawing.Size(89, 32);
            this.mClearSequences.TabIndex = 1;
            this.mClearSequences.Text = "전체 해제";
            this.mClearSequences.UseVisualStyleBackColor = false;
            // 
            // mContentLayout
            // 
            this.mContentLayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(43)))), ((int)(((byte)(48)))));
            this.mContentLayout.ColumnCount = 2;
            this.mContentLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            this.mContentLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mContentLayout.Controls.Add(this.mTimelinePanel, 1, 0);
            this.mContentLayout.Controls.Add(this.mSequences, 0, 0);
            this.mContentLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mContentLayout.Location = new System.Drawing.Point(0, 40);
            this.mContentLayout.Margin = new System.Windows.Forms.Padding(0);
            this.mContentLayout.Name = "mContentLayout";
            this.mContentLayout.RowCount = 1;
            this.mContentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mContentLayout.Size = new System.Drawing.Size(1084, 718);
            this.mContentLayout.TabIndex = 1;
            // 
            // mTimelinePanel
            // 
            this.mTimelinePanel.ColumnCount = 1;
            this.mTimelinePanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mTimelinePanel.Controls.Add(this.mTimeline, 0, 0);
            this.mTimelinePanel.Controls.Add(this.mTimeScroll, 0, 1);
            this.mTimelinePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mTimelinePanel.Location = new System.Drawing.Point(190, 0);
            this.mTimelinePanel.Margin = new System.Windows.Forms.Padding(0);
            this.mTimelinePanel.Name = "mTimelinePanel";
            this.mTimelinePanel.RowCount = 2;
            this.mTimelinePanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mTimelinePanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 18F));
            this.mTimelinePanel.Size = new System.Drawing.Size(894, 718);
            this.mTimelinePanel.TabIndex = 1;
            // 
            // mTimeline
            // 
            this.mTimeline.BackColor = System.Drawing.Color.White;
            this.mTimeline.Cursor = System.Windows.Forms.Cursors.Default;
            this.mTimeline.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mTimeline.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(45)))), ((int)(((byte)(62)))));
            this.mTimeline.HighlightLongSteps = false;
            this.mTimeline.Location = new System.Drawing.Point(0, 0);
            this.mTimeline.Margin = new System.Windows.Forms.Padding(0);
            this.mTimeline.Name = "mTimeline";
            this.mTimeline.Size = new System.Drawing.Size(894, 700);
            this.mTimeline.TabIndex = 0;
            // 
            // mTimeScroll
            // 
            this.mTimeScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mTimeScroll.Enabled = false;
            this.mTimeScroll.Location = new System.Drawing.Point(0, 700);
            this.mTimeScroll.Maximum = 100000;
            this.mTimeScroll.Name = "mTimeScroll";
            this.mTimeScroll.Size = new System.Drawing.Size(894, 18);
            this.mTimeScroll.TabIndex = 1;
            // 
            // mMeasurement
            // 
            this.mMeasurement.AutoEllipsis = true;
            this.mMeasurement.Dock = System.Windows.Forms.DockStyle.Right;
            this.mMeasurement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(246)))));
            this.mMeasurement.Location = new System.Drawing.Point(181, 758);
            this.mMeasurement.Margin = new System.Windows.Forms.Padding(0);
            this.mMeasurement.Name = "mMeasurement";
            this.mMeasurement.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.mMeasurement.Size = new System.Drawing.Size(903, 26);
            this.mMeasurement.TabIndex = 2;
            this.mMeasurement.Text = "Shift+드래그로 A/B 측정선을 지정하세요.";
            this.mMeasurement.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // mSequences
            // 
            this.mSequences.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(27)))), ((int)(((byte)(30)))));
            this.mSequences.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mSequences.CheckOnClick = true;
            this.mSequences.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mSequences.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(246)))));
            this.mSequences.FormattingEnabled = true;
            this.mSequences.HorizontalScrollbar = true;
            this.mSequences.IntegralHeight = false;
            this.mSequences.Location = new System.Drawing.Point(0, 0);
            this.mSequences.Margin = new System.Windows.Forms.Padding(0);
            this.mSequences.Name = "mSequences";
            this.mSequences.Size = new System.Drawing.Size(190, 718);
            this.mSequences.TabIndex = 1;
            // 
            // cFrmHistoryStepTimeline
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(43)))), ((int)(((byte)(48)))));
            this.ClientSize = new System.Drawing.Size(1100, 800);
            this.Controls.Add(this.mRootTable);
            this.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(246)))));
            this.Name = "cFrmHistoryStepTimeline";
            this.Padding = new System.Windows.Forms.Padding(8);
            this.Text = "STEP 로그 타임라인";
            this.mRootTable.ResumeLayout(false);
            this.mRootTable.PerformLayout();
            this.mFilesBar.ResumeLayout(false);
            this.mContentLayout.ResumeLayout(false);
            this.mTimelinePanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel mRootTable;
        private System.Windows.Forms.FlowLayoutPanel mFilesBar;
        private System.Windows.Forms.Button mOpen;
        private System.Windows.Forms.Label mMeasurement;
        private System.Windows.Forms.TableLayoutPanel mContentLayout;
        private System.Windows.Forms.Button mSelectAllSequences;
        private System.Windows.Forms.Button mClearSequences;
        private System.Windows.Forms.TableLayoutPanel mTimelinePanel;
        private Drv.StepTimeline.cCtrStepTimeline mTimeline;
        private System.Windows.Forms.HScrollBar mTimeScroll;
        private System.Windows.Forms.CheckedListBox mSequences;
    }
}
