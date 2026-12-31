namespace Drv.Control
{
    partial class cPopupListSet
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(cPopupListSet));
            this.btnClose = new System.Windows.Forms.Label();
            this.btnUp = new System.Windows.Forms.Label();
            this.btnDown = new System.Windows.Forms.Label();
            this.btnSelect = new System.Windows.Forms.Label();
            this.lbSelectedItem = new System.Windows.Forms.Label();
            this.lbItemDn1 = new System.Windows.Forms.Label();
            this.lbItemDn0 = new System.Windows.Forms.Label();
            this.lbItemDn3 = new System.Windows.Forms.Label();
            this.lbItemDn2 = new System.Windows.Forms.Label();
            this.lbItemUp0 = new System.Windows.Forms.Label();
            this.lbItemUp1 = new System.Windows.Forms.Label();
            this.lbItemUp2 = new System.Windows.Forms.Label();
            this.lbItemUp3 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.Location = new System.Drawing.Point(161, 27);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(47, 40);
            this.btnClose.TabIndex = 215;
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnUp
            // 
            this.btnUp.BackColor = System.Drawing.Color.Transparent;
            this.btnUp.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold);
            this.btnUp.ForeColor = System.Drawing.Color.White;
            this.btnUp.Image = ((System.Drawing.Image)(resources.GetObject("btnUp.Image")));
            this.btnUp.Location = new System.Drawing.Point(161, 86);
            this.btnUp.Name = "btnUp";
            this.btnUp.Size = new System.Drawing.Size(47, 40);
            this.btnUp.TabIndex = 214;
            this.btnUp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnUp.MouseDown += new System.Windows.Forms.MouseEventHandler(this.UpDnStartEvent);
            this.btnUp.MouseUp += new System.Windows.Forms.MouseEventHandler(this.UpDnEndEvent);
            // 
            // btnDown
            // 
            this.btnDown.BackColor = System.Drawing.Color.Transparent;
            this.btnDown.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold);
            this.btnDown.ForeColor = System.Drawing.Color.White;
            this.btnDown.Image = ((System.Drawing.Image)(resources.GetObject("btnDown.Image")));
            this.btnDown.Location = new System.Drawing.Point(161, 194);
            this.btnDown.Name = "btnDown";
            this.btnDown.Size = new System.Drawing.Size(47, 40);
            this.btnDown.TabIndex = 213;
            this.btnDown.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDown.MouseDown += new System.Windows.Forms.MouseEventHandler(this.UpDnStartEvent);
            this.btnDown.MouseUp += new System.Windows.Forms.MouseEventHandler(this.UpDnEndEvent);
            // 
            // btnSelect
            // 
            this.btnSelect.BackColor = System.Drawing.Color.Transparent;
            this.btnSelect.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold);
            this.btnSelect.ForeColor = System.Drawing.Color.White;
            this.btnSelect.Image = ((System.Drawing.Image)(resources.GetObject("btnSelect.Image")));
            this.btnSelect.Location = new System.Drawing.Point(161, 140);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(47, 40);
            this.btnSelect.TabIndex = 211;
            this.btnSelect.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // lbSelectedItem
            // 
            this.lbSelectedItem.BackColor = System.Drawing.Color.Transparent;
            this.lbSelectedItem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbSelectedItem.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbSelectedItem.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lbSelectedItem.Location = new System.Drawing.Point(3, 140);
            this.lbSelectedItem.Name = "lbSelectedItem";
            this.lbSelectedItem.Size = new System.Drawing.Size(153, 40);
            this.lbSelectedItem.TabIndex = 207;
            this.lbSelectedItem.Text = "2018";
            this.lbSelectedItem.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbSelectedItem.Click += new System.EventHandler(this.ItemClickEvent);
            // 
            // lbItemDn1
            // 
            this.lbItemDn1.BackColor = System.Drawing.Color.Transparent;
            this.lbItemDn1.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbItemDn1.ForeColor = System.Drawing.Color.DimGray;
            this.lbItemDn1.Location = new System.Drawing.Point(3, 215);
            this.lbItemDn1.Name = "lbItemDn1";
            this.lbItemDn1.Size = new System.Drawing.Size(153, 35);
            this.lbItemDn1.TabIndex = 212;
            this.lbItemDn1.Text = "Today";
            this.lbItemDn1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbItemDn1.Click += new System.EventHandler(this.ItemClickEvent);
            // 
            // lbItemDn0
            // 
            this.lbItemDn0.BackColor = System.Drawing.Color.Transparent;
            this.lbItemDn0.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbItemDn0.ForeColor = System.Drawing.Color.DimGray;
            this.lbItemDn0.Location = new System.Drawing.Point(3, 180);
            this.lbItemDn0.Name = "lbItemDn0";
            this.lbItemDn0.Size = new System.Drawing.Size(153, 35);
            this.lbItemDn0.TabIndex = 210;
            this.lbItemDn0.Text = "Today";
            this.lbItemDn0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbItemDn0.Click += new System.EventHandler(this.ItemClickEvent);
            // 
            // lbItemDn3
            // 
            this.lbItemDn3.BackColor = System.Drawing.Color.Transparent;
            this.lbItemDn3.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbItemDn3.ForeColor = System.Drawing.Color.DimGray;
            this.lbItemDn3.Location = new System.Drawing.Point(3, 285);
            this.lbItemDn3.Name = "lbItemDn3";
            this.lbItemDn3.Size = new System.Drawing.Size(153, 35);
            this.lbItemDn3.TabIndex = 209;
            this.lbItemDn3.Text = "Today";
            this.lbItemDn3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbItemDn3.Click += new System.EventHandler(this.ItemClickEvent);
            // 
            // lbItemDn2
            // 
            this.lbItemDn2.BackColor = System.Drawing.Color.Transparent;
            this.lbItemDn2.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbItemDn2.ForeColor = System.Drawing.Color.DimGray;
            this.lbItemDn2.Location = new System.Drawing.Point(3, 250);
            this.lbItemDn2.Name = "lbItemDn2";
            this.lbItemDn2.Size = new System.Drawing.Size(153, 35);
            this.lbItemDn2.TabIndex = 208;
            this.lbItemDn2.Text = "Today";
            this.lbItemDn2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbItemDn2.Click += new System.EventHandler(this.ItemClickEvent);
            // 
            // lbItemUp0
            // 
            this.lbItemUp0.BackColor = System.Drawing.Color.Transparent;
            this.lbItemUp0.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbItemUp0.ForeColor = System.Drawing.Color.DimGray;
            this.lbItemUp0.Location = new System.Drawing.Point(3, 105);
            this.lbItemUp0.Name = "lbItemUp0";
            this.lbItemUp0.Size = new System.Drawing.Size(153, 35);
            this.lbItemUp0.TabIndex = 206;
            this.lbItemUp0.Text = "Today";
            this.lbItemUp0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbItemUp0.Click += new System.EventHandler(this.ItemClickEvent);
            // 
            // lbItemUp1
            // 
            this.lbItemUp1.BackColor = System.Drawing.Color.Transparent;
            this.lbItemUp1.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbItemUp1.ForeColor = System.Drawing.Color.DimGray;
            this.lbItemUp1.Location = new System.Drawing.Point(3, 70);
            this.lbItemUp1.Name = "lbItemUp1";
            this.lbItemUp1.Size = new System.Drawing.Size(153, 35);
            this.lbItemUp1.TabIndex = 205;
            this.lbItemUp1.Text = "Today";
            this.lbItemUp1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbItemUp1.Click += new System.EventHandler(this.ItemClickEvent);
            // 
            // lbItemUp2
            // 
            this.lbItemUp2.BackColor = System.Drawing.Color.Transparent;
            this.lbItemUp2.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbItemUp2.ForeColor = System.Drawing.Color.DimGray;
            this.lbItemUp2.Location = new System.Drawing.Point(3, 35);
            this.lbItemUp2.Name = "lbItemUp2";
            this.lbItemUp2.Size = new System.Drawing.Size(153, 35);
            this.lbItemUp2.TabIndex = 204;
            this.lbItemUp2.Text = "Today";
            this.lbItemUp2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbItemUp2.Click += new System.EventHandler(this.ItemClickEvent);
            // 
            // lbItemUp3
            // 
            this.lbItemUp3.BackColor = System.Drawing.Color.Transparent;
            this.lbItemUp3.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbItemUp3.ForeColor = System.Drawing.Color.DimGray;
            this.lbItemUp3.Location = new System.Drawing.Point(3, 0);
            this.lbItemUp3.Name = "lbItemUp3";
            this.lbItemUp3.Size = new System.Drawing.Size(153, 35);
            this.lbItemUp3.TabIndex = 203;
            this.lbItemUp3.Text = "Today";
            this.lbItemUp3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbItemUp3.Click += new System.EventHandler(this.ItemClickEvent);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // cPopupListSet
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(36)))), ((int)(((byte)(62)))));
            this.ClientSize = new System.Drawing.Size(212, 315);
            this.ControlBox = false;
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnUp);
            this.Controls.Add(this.btnDown);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.lbSelectedItem);
            this.Controls.Add(this.lbItemDn1);
            this.Controls.Add(this.lbItemDn0);
            this.Controls.Add(this.lbItemDn3);
            this.Controls.Add(this.lbItemDn2);
            this.Controls.Add(this.lbItemUp0);
            this.Controls.Add(this.lbItemUp1);
            this.Controls.Add(this.lbItemUp2);
            this.Controls.Add(this.lbItemUp3);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "cPopupListSet";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.TopMost = true;
            this.Load += new System.EventHandler(this.frmListSet_Load);
            this.LocationChanged += new System.EventHandler(this.frmListSet_LocationChanged);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmListSet_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.frmListSet_KeyUp);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label btnClose;
        private System.Windows.Forms.Label btnUp;
        private System.Windows.Forms.Label btnDown;
        private System.Windows.Forms.Label btnSelect;
        private System.Windows.Forms.Label lbSelectedItem;
        private System.Windows.Forms.Label lbItemDn1;
        private System.Windows.Forms.Label lbItemDn0;
        private System.Windows.Forms.Label lbItemDn3;
        private System.Windows.Forms.Label lbItemDn2;
        private System.Windows.Forms.Label lbItemUp0;
        private System.Windows.Forms.Label lbItemUp1;
        private System.Windows.Forms.Label lbItemUp2;
        private System.Windows.Forms.Label lbItemUp3;
        private System.Windows.Forms.Timer timer1;

    }
}
