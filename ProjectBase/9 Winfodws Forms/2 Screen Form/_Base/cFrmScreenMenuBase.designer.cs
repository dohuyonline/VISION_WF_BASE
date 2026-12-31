namespace VisionBase
{
    partial class cFrmScreenMenuBase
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
            this.pnScreen = new Drv.Control.cCtrDoubleBufferPanel();
            this.pnRightMenu = new Drv.Control.cCtrDoubleBufferPanel();
            this.lbMenu6 = new Drv.Control.cCtrShadowLabel(this.components);
            this.lbMenu5 = new Drv.Control.cCtrShadowLabel(this.components);
            this.lbMenu4 = new Drv.Control.cCtrShadowLabel(this.components);
            this.lbMenu3 = new Drv.Control.cCtrShadowLabel(this.components);
            this.lbMenu2 = new Drv.Control.cCtrShadowLabel(this.components);
            this.lbMenu1 = new Drv.Control.cCtrShadowLabel(this.components);
            this.lbMenu0 = new Drv.Control.cCtrShadowLabel(this.components);
            this.picArrow = new VisionBase.cCtrArrowGraphic();
            this.pnRightMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnScreen
            // 
            this.pnScreen.BackColor = System.Drawing.Color.Transparent;
            this.pnScreen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnScreen.Location = new System.Drawing.Point(10, 10);
            this.pnScreen.Name = "pnScreen";
            this.pnScreen.Size = new System.Drawing.Size(1714, 886);
            this.pnScreen.TabIndex = 458;
            // 
            // pnRightMenu
            // 
            this.pnRightMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(40)))), ((int)(((byte)(56)))));
            this.pnRightMenu.Controls.Add(this.lbMenu6);
            this.pnRightMenu.Controls.Add(this.lbMenu5);
            this.pnRightMenu.Controls.Add(this.lbMenu4);
            this.pnRightMenu.Controls.Add(this.lbMenu3);
            this.pnRightMenu.Controls.Add(this.lbMenu2);
            this.pnRightMenu.Controls.Add(this.lbMenu1);
            this.pnRightMenu.Controls.Add(this.lbMenu0);
            this.pnRightMenu.Controls.Add(this.picArrow);
            this.pnRightMenu.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnRightMenu.Location = new System.Drawing.Point(1724, 10);
            this.pnRightMenu.Name = "pnRightMenu";
            this.pnRightMenu.Size = new System.Drawing.Size(180, 886);
            this.pnRightMenu.TabIndex = 457;
            this.pnRightMenu.VisibleChanged += new System.EventHandler(this.pnRightMenu_VisibleChanged);
            // 
            // lbMenu6
            // 
            this.lbMenu6.Angle = 0F;
            this.lbMenu6.BackColor = System.Drawing.Color.Transparent;
            this.lbMenu6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbMenu6.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.lbMenu6.CornerRadius = 8;
            this.lbMenu6.DrawGradient = false;
            this.lbMenu6.EndColor = System.Drawing.Color.LightSkyBlue;
            this.lbMenu6.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbMenu6.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lbMenu6.ImageAlign = System.Drawing.ContentAlignment.BottomRight;
            this.lbMenu6.Location = new System.Drawing.Point(35, 692);
            this.lbMenu6.Name = "lbMenu6";
            this.lbMenu6.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lbMenu6.ShadowColor = System.Drawing.Color.DimGray;
            this.lbMenu6.Size = new System.Drawing.Size(140, 100);
            this.lbMenu6.StartColor = System.Drawing.Color.White;
            this.lbMenu6.TabIndex = 462;
            this.lbMenu6.Tag = "6";
            this.lbMenu6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbMenu6.Visible = false;
            this.lbMenu6.XOffset = 0.5F;
            this.lbMenu6.YOffset = 0.5F;
            this.lbMenu6.Click += new System.EventHandler(this.RightMenuClick_Event);
            // 
            // lbMenu5
            // 
            this.lbMenu5.Angle = 0F;
            this.lbMenu5.BackColor = System.Drawing.Color.Transparent;
            this.lbMenu5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbMenu5.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.lbMenu5.CornerRadius = 8;
            this.lbMenu5.DrawGradient = false;
            this.lbMenu5.EndColor = System.Drawing.Color.LightSkyBlue;
            this.lbMenu5.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbMenu5.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lbMenu5.ImageAlign = System.Drawing.ContentAlignment.BottomRight;
            this.lbMenu5.Location = new System.Drawing.Point(35, 579);
            this.lbMenu5.Name = "lbMenu5";
            this.lbMenu5.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lbMenu5.ShadowColor = System.Drawing.Color.DimGray;
            this.lbMenu5.Size = new System.Drawing.Size(140, 100);
            this.lbMenu5.StartColor = System.Drawing.Color.White;
            this.lbMenu5.TabIndex = 461;
            this.lbMenu5.Tag = "5";
            this.lbMenu5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbMenu5.Visible = false;
            this.lbMenu5.XOffset = 0.5F;
            this.lbMenu5.YOffset = 0.5F;
            this.lbMenu5.Click += new System.EventHandler(this.RightMenuClick_Event);
            // 
            // lbMenu4
            // 
            this.lbMenu4.Angle = 0F;
            this.lbMenu4.BackColor = System.Drawing.Color.Transparent;
            this.lbMenu4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbMenu4.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.lbMenu4.CornerRadius = 8;
            this.lbMenu4.DrawGradient = false;
            this.lbMenu4.EndColor = System.Drawing.Color.LightSkyBlue;
            this.lbMenu4.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbMenu4.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lbMenu4.ImageAlign = System.Drawing.ContentAlignment.BottomRight;
            this.lbMenu4.Location = new System.Drawing.Point(35, 466);
            this.lbMenu4.Name = "lbMenu4";
            this.lbMenu4.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lbMenu4.ShadowColor = System.Drawing.Color.DimGray;
            this.lbMenu4.Size = new System.Drawing.Size(140, 100);
            this.lbMenu4.StartColor = System.Drawing.Color.White;
            this.lbMenu4.TabIndex = 460;
            this.lbMenu4.Tag = "4";
            this.lbMenu4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbMenu4.Visible = false;
            this.lbMenu4.XOffset = 0.5F;
            this.lbMenu4.YOffset = 0.5F;
            this.lbMenu4.Click += new System.EventHandler(this.RightMenuClick_Event);
            // 
            // lbMenu3
            // 
            this.lbMenu3.Angle = 0F;
            this.lbMenu3.BackColor = System.Drawing.Color.Transparent;
            this.lbMenu3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbMenu3.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.lbMenu3.CornerRadius = 8;
            this.lbMenu3.DrawGradient = false;
            this.lbMenu3.EndColor = System.Drawing.Color.LightSkyBlue;
            this.lbMenu3.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbMenu3.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lbMenu3.ImageAlign = System.Drawing.ContentAlignment.BottomRight;
            this.lbMenu3.Location = new System.Drawing.Point(35, 353);
            this.lbMenu3.Name = "lbMenu3";
            this.lbMenu3.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lbMenu3.ShadowColor = System.Drawing.Color.DimGray;
            this.lbMenu3.Size = new System.Drawing.Size(140, 100);
            this.lbMenu3.StartColor = System.Drawing.Color.White;
            this.lbMenu3.TabIndex = 459;
            this.lbMenu3.Tag = "3";
            this.lbMenu3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbMenu3.Visible = false;
            this.lbMenu3.XOffset = 0.5F;
            this.lbMenu3.YOffset = 0.5F;
            this.lbMenu3.Click += new System.EventHandler(this.RightMenuClick_Event);
            // 
            // lbMenu2
            // 
            this.lbMenu2.Angle = 0F;
            this.lbMenu2.BackColor = System.Drawing.Color.Transparent;
            this.lbMenu2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbMenu2.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.lbMenu2.CornerRadius = 8;
            this.lbMenu2.DrawGradient = false;
            this.lbMenu2.EndColor = System.Drawing.Color.LightSkyBlue;
            this.lbMenu2.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbMenu2.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lbMenu2.ImageAlign = System.Drawing.ContentAlignment.BottomRight;
            this.lbMenu2.Location = new System.Drawing.Point(35, 240);
            this.lbMenu2.Name = "lbMenu2";
            this.lbMenu2.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lbMenu2.ShadowColor = System.Drawing.Color.DimGray;
            this.lbMenu2.Size = new System.Drawing.Size(140, 100);
            this.lbMenu2.StartColor = System.Drawing.Color.White;
            this.lbMenu2.TabIndex = 458;
            this.lbMenu2.Tag = "2";
            this.lbMenu2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbMenu2.Visible = false;
            this.lbMenu2.XOffset = 0.5F;
            this.lbMenu2.YOffset = 0.5F;
            this.lbMenu2.Click += new System.EventHandler(this.RightMenuClick_Event);
            // 
            // lbMenu1
            // 
            this.lbMenu1.Angle = 0F;
            this.lbMenu1.BackColor = System.Drawing.Color.Transparent;
            this.lbMenu1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbMenu1.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.lbMenu1.CornerRadius = 8;
            this.lbMenu1.DrawGradient = false;
            this.lbMenu1.EndColor = System.Drawing.Color.LightSkyBlue;
            this.lbMenu1.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbMenu1.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lbMenu1.ImageAlign = System.Drawing.ContentAlignment.BottomRight;
            this.lbMenu1.Location = new System.Drawing.Point(35, 127);
            this.lbMenu1.Name = "lbMenu1";
            this.lbMenu1.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lbMenu1.ShadowColor = System.Drawing.Color.DimGray;
            this.lbMenu1.Size = new System.Drawing.Size(140, 100);
            this.lbMenu1.StartColor = System.Drawing.Color.White;
            this.lbMenu1.TabIndex = 457;
            this.lbMenu1.Tag = "1";
            this.lbMenu1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbMenu1.Visible = false;
            this.lbMenu1.XOffset = 0.5F;
            this.lbMenu1.YOffset = 0.5F;
            this.lbMenu1.Click += new System.EventHandler(this.RightMenuClick_Event);
            // 
            // lbMenu0
            // 
            this.lbMenu0.Angle = 0F;
            this.lbMenu0.BackColor = System.Drawing.Color.Transparent;
            this.lbMenu0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbMenu0.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.lbMenu0.CornerRadius = 8;
            this.lbMenu0.DrawGradient = false;
            this.lbMenu0.EndColor = System.Drawing.Color.LightSkyBlue;
            this.lbMenu0.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbMenu0.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lbMenu0.ImageAlign = System.Drawing.ContentAlignment.BottomRight;
            this.lbMenu0.Location = new System.Drawing.Point(35, 14);
            this.lbMenu0.Name = "lbMenu0";
            this.lbMenu0.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lbMenu0.ShadowColor = System.Drawing.Color.DimGray;
            this.lbMenu0.Size = new System.Drawing.Size(140, 100);
            this.lbMenu0.StartColor = System.Drawing.Color.White;
            this.lbMenu0.TabIndex = 456;
            this.lbMenu0.Tag = "0";
            this.lbMenu0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbMenu0.Visible = false;
            this.lbMenu0.XOffset = 0.5F;
            this.lbMenu0.YOffset = 0.5F;
            this.lbMenu0.Click += new System.EventHandler(this.RightMenuClick_Event);
            // 
            // picArrow
            // 
            this.picArrow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(22)))), ((int)(((byte)(35)))));
            this.picArrow.Direction = VisionBase.cCtrArrowGraphic.eDirection.Right;
            this.picArrow.Location = new System.Drawing.Point(-1, 14);
            this.picArrow.Name = "picArrow";
            this.picArrow.RenderImage = null;
            this.picArrow.Size = new System.Drawing.Size(30, 100);
            this.picArrow.TabIndex = 444;
            // 
            // cFrmScreenMenuBase
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(22)))), ((int)(((byte)(35)))));
            this.BackgroundImage = null;
            this.ClientSize = new System.Drawing.Size(1914, 906);
            this.Controls.Add(this.pnScreen);
            this.Controls.Add(this.pnRightMenu);
            this.MaximumSize = new System.Drawing.Size(1914, 906);
            this.Name = "cFrmScreenMenuBase";
            this.Shown += new System.EventHandler(this.frmScreenMenuBase_Shown);
            this.VisibleChanged += new System.EventHandler(this.cFrmScreenMenuBase_VisibleChanged);
            this.pnRightMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private cCtrArrowGraphic picArrow;
        private Drv.Control.cCtrShadowLabel lbMenu6;
        private Drv.Control.cCtrShadowLabel lbMenu5;
        private Drv.Control.cCtrShadowLabel lbMenu4;
        private Drv.Control.cCtrShadowLabel lbMenu3;
        private Drv.Control.cCtrShadowLabel lbMenu2;
        private Drv.Control.cCtrShadowLabel lbMenu1;
        private Drv.Control.cCtrShadowLabel lbMenu0;
        protected Drv.Control.cCtrDoubleBufferPanel pnScreen;
        protected Drv.Control.cCtrDoubleBufferPanel pnRightMenu;
    }
}