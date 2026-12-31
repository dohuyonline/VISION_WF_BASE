using System.Windows.Forms;

namespace ImageDisplayPlus
{
    partial class cCtrImageDisplayDx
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
            if (disposing) DisposeDxResources();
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
            this.components = new System.ComponentModel.Container();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.imageLayoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ts_RealSize = new System.Windows.Forms.ToolStripMenuItem();
            this.ts_ZoomSize = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pnMiniMap = new System.Windows.Forms.Panel();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.imageLayoutToolStripMenuItem,
            this.saveToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(180, 68);
            // 
            // imageLayoutToolStripMenuItem
            // 
            this.imageLayoutToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ts_RealSize,
            this.ts_ZoomSize});
            this.imageLayoutToolStripMenuItem.Name = "imageLayoutToolStripMenuItem";
            this.imageLayoutToolStripMenuItem.Size = new System.Drawing.Size(179, 32);
            this.imageLayoutToolStripMenuItem.Text = "Image Size";
            // 
            // ts_RealSize
            // 
            this.ts_RealSize.Name = "ts_RealSize";
            this.ts_RealSize.Size = new System.Drawing.Size(200, 34);
            this.ts_RealSize.Text = "Real Size";
            this.ts_RealSize.Click += new System.EventHandler(this.ToolStripMenuItem_Click);
            // 
            // ts_ZoomSize
            // 
            this.ts_ZoomSize.Name = "ts_ZoomSize";
            this.ts_ZoomSize.Size = new System.Drawing.Size(200, 34);
            this.ts_ZoomSize.Text = "Zoom Size";
            this.ts_ZoomSize.Click += new System.EventHandler(this.ToolStripMenuItem_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(179, 32);
            this.saveToolStripMenuItem.Text = "Image Save";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
            // 
            // pnMiniMap
            // 
            this.pnMiniMap.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnMiniMap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnMiniMap.Location = new System.Drawing.Point(776, 0);
            this.pnMiniMap.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnMiniMap.Name = "pnMiniMap";
            this.pnMiniMap.Size = new System.Drawing.Size(185, 149);
            this.pnMiniMap.TabIndex = 1;
            this.pnMiniMap.VisibleChanged += new System.EventHandler(this.pnMiniMap_VisibleChanged);
            this.pnMiniMap.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnMiniMap_MouseDown);
            this.pnMiniMap.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnMiniMap_MouseMove);
            this.pnMiniMap.Resize += new System.EventHandler(this.pnMiniMap_Resize);
            // 
            // cCtrImageDisplayDx
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.Navy;
            this.Controls.Add(this.pnMiniMap);
            this.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "cCtrImageDisplayDx";
            this.Size = new System.Drawing.Size(962, 558);
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem imageLayoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ts_RealSize;
        private System.Windows.Forms.ToolStripMenuItem ts_ZoomSize;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        protected Panel pnMiniMap;
    }
}
