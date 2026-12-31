
namespace TextToFlow
{
    partial class cCtrCodeToFlow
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
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.txtCode = new ICSharpCode.TextEditor.TextEditorControl();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.ctrTree = new ControlTreeView.cCtrControlTreeView();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.txtCode);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.ctrTree);
            this.splitContainer1.Size = new System.Drawing.Size(932, 434);
            this.splitContainer1.SplitterDistance = 309;
            this.splitContainer1.TabIndex = 2;
            // 
            // txtCode
            // 
            this.txtCode.ConvertTabsToSpaces = true;
            this.txtCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCode.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.txtCode.IsReadOnly = false;
            this.txtCode.Location = new System.Drawing.Point(0, 0);
            this.txtCode.Name = "txtCode";
            this.txtCode.ShowInvalidLines = true;
            this.txtCode.ShowMatchingBracket = false;
            this.txtCode.ShowSpaces = true;
            this.txtCode.Size = new System.Drawing.Size(309, 434);
            this.txtCode.TabIndex = 0;
            this.txtCode.VRulerRow = 0;
            this.txtCode.TextChanged += new System.EventHandler(this.txtCode_TextChanged);
            this.txtCode.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.txtCode_PreviewKeyDown);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // ctrTree
            // 
            this.ctrTree.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ctrTree.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ctrTree.DragAndDropMode = ControlTreeView.eTreeViewDragAndDropMode.Nothing;
            this.ctrTree.DrawStyle = ControlTreeView.eTreeViewDrawStyle.VerticalDiagram;
            this.ctrTree.Location = new System.Drawing.Point(0, 0);
            this.ctrTree.Name = "ctrTree";
            this.ctrTree.SelectionMode = ControlTreeView.eTreeViewSelectionMode.Single;
            this.ctrTree.ShowPlusMinus = false;
            this.ctrTree.ShowRootLines = false;
            this.ctrTree.Size = new System.Drawing.Size(619, 434);
            this.ctrTree.TabIndex = 0;
            // 
            // ctrCodeToFlow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Name = "ctrCodeToFlow";
            this.Size = new System.Drawing.Size(932, 434);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private ControlTreeView.cCtrControlTreeView ctrTree;
        private ICSharpCode.TextEditor.TextEditorControl txtCode;
        private System.Windows.Forms.Timer timer1;
    }
}
