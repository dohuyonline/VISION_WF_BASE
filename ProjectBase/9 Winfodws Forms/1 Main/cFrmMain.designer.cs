namespace VisionBase
{
    partial class cFrmMain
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

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다.
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(cFrmMain));
            this.timerMonitoring = new System.Windows.Forms.Timer(this.components);
            this.timerGraphic = new System.Windows.Forms.Timer(this.components);
            this.pnMainScreen = new Drv.Control.cCtrDoubleBufferPanel();
            this.pnBottomMenu = new Drv.Control.cCtrDoubleBufferPanel();
            this.picArrow = new VisionBase.cCtrArrowGraphic();
            this.lbSystemAlarm = new System.Windows.Forms.Label();
            this.btnBuzzerOFF = new System.Windows.Forms.Label();
            this.btnManual = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnRecipe = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnHistory = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnMain = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnMonitor = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnSystem = new System.Windows.Forms.Label();
            this.btnAlarm = new Drv.Control.cCtrShadowLabel(this.components);
            this.pnTop = new Drv.Control.cCtrDoubleBufferPanel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbOnline = new Drv.Control.cCtrShadowLabel(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbBackLight = new System.Windows.Forms.Label();
            this.lbVisionComState = new System.Windows.Forms.Label();
            this.lbRecipe = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbCamComState = new System.Windows.Forms.Label();
            this.lbCtrComState = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.btnExit = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnLogin = new Drv.Control.cCtrShadowLabel(this.components);
            this.lbLoginLevel = new Drv.Control.cCtrShadowLabel(this.components);
            this.ctrWatch = new Drv.Control.cCtrWatchLabel(this.components);
            this.lbVer = new Drv.Control.cCtrShadowLabel(this.components);
            this.lbEqName = new Drv.Control.cCtrShadowLabel(this.components);
            this.pnBottomMenu.SuspendLayout();
            this.pnTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // timerMonitoring
            // 
            this.timerMonitoring.Enabled = true;
            this.timerMonitoring.Interval = 1000;
            this.timerMonitoring.Tick += new System.EventHandler(this.timerMonitoring_Tick);
            // 
            // timerGraphic
            // 
            this.timerGraphic.Enabled = true;
            this.timerGraphic.Interval = 500;
            // 
            // pnMainScreen
            // 
            this.pnMainScreen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(162)))));
            this.pnMainScreen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnMainScreen.Location = new System.Drawing.Point(2, 87);
            this.pnMainScreen.MinimumSize = new System.Drawing.Size(1274, 850);
            this.pnMainScreen.Name = "pnMainScreen";
            this.pnMainScreen.Size = new System.Drawing.Size(1914, 906);
            this.pnMainScreen.TabIndex = 5;
            this.pnMainScreen.TabStop = true;
            this.pnMainScreen.ControlAdded += new System.Windows.Forms.ControlEventHandler(this.pnMainScreen_ControlAdded);
            // 
            // pnBottomMenu
            // 
            this.pnBottomMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(40)))), ((int)(((byte)(56)))));
            this.pnBottomMenu.Controls.Add(this.picArrow);
            this.pnBottomMenu.Controls.Add(this.lbSystemAlarm);
            this.pnBottomMenu.Controls.Add(this.btnBuzzerOFF);
            this.pnBottomMenu.Controls.Add(this.btnManual);
            this.pnBottomMenu.Controls.Add(this.btnRecipe);
            this.pnBottomMenu.Controls.Add(this.btnHistory);
            this.pnBottomMenu.Controls.Add(this.btnMain);
            this.pnBottomMenu.Controls.Add(this.btnMonitor);
            this.pnBottomMenu.Controls.Add(this.btnSystem);
            this.pnBottomMenu.Controls.Add(this.btnAlarm);
            this.pnBottomMenu.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnBottomMenu.Location = new System.Drawing.Point(2, 993);
            this.pnBottomMenu.Name = "pnBottomMenu";
            this.pnBottomMenu.Size = new System.Drawing.Size(1914, 83);
            this.pnBottomMenu.TabIndex = 1;
            // 
            // picArrow
            // 
            this.picArrow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(22)))), ((int)(((byte)(35)))));
            this.picArrow.Direction = VisionBase.cCtrArrowGraphic.eDirection.Bottom;
            this.picArrow.Location = new System.Drawing.Point(58, -2);
            this.picArrow.Name = "picArrow";
            this.picArrow.RenderImage = null;
            this.picArrow.Size = new System.Drawing.Size(100, 30);
            this.picArrow.TabIndex = 0;
            this.picArrow.Click += new System.EventHandler(this.picArrow_Click);
            // 
            // lbSystemAlarm
            // 
            this.lbSystemAlarm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbSystemAlarm.BackColor = System.Drawing.Color.Transparent;
            this.lbSystemAlarm.Font = new System.Drawing.Font("맑은 고딕", 18F);
            this.lbSystemAlarm.ForeColor = System.Drawing.Color.Silver;
            this.lbSystemAlarm.Image = global::VisionBase.Properties.Resources.alarmArrow;
            this.lbSystemAlarm.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbSystemAlarm.Location = new System.Drawing.Point(1881, 55);
            this.lbSystemAlarm.Name = "lbSystemAlarm";
            this.lbSystemAlarm.Size = new System.Drawing.Size(23, 20);
            this.lbSystemAlarm.TabIndex = 20;
            this.lbSystemAlarm.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // btnBuzzerOFF
            // 
            this.btnBuzzerOFF.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBuzzerOFF.BackColor = System.Drawing.Color.Transparent;
            this.btnBuzzerOFF.Font = new System.Drawing.Font("맑은 고딕", 18F);
            this.btnBuzzerOFF.ForeColor = System.Drawing.Color.Silver;
            this.btnBuzzerOFF.Image = global::VisionBase.Properties.Resources.Melody_On;
            this.btnBuzzerOFF.Location = new System.Drawing.Point(1772, 20);
            this.btnBuzzerOFF.Name = "btnBuzzerOFF";
            this.btnBuzzerOFF.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.btnBuzzerOFF.Size = new System.Drawing.Size(66, 55);
            this.btnBuzzerOFF.TabIndex = 20;
            this.btnBuzzerOFF.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnBuzzerOFF.Visible = false;
            this.btnBuzzerOFF.Click += new System.EventHandler(this.btnBuzzerOFF_Click);
            // 
            // btnManual
            // 
            this.btnManual.Angle = 0F;
            this.btnManual.BackColor = System.Drawing.Color.Transparent;
            this.btnManual.BorderColor = System.Drawing.Color.Empty;
            this.btnManual.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.btnManual.DrawGradient = false;
            this.btnManual.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnManual.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnManual.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnManual.Image = ((System.Drawing.Image)(resources.GetObject("btnManual.Image")));
            this.btnManual.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnManual.Location = new System.Drawing.Point(407, 20);
            this.btnManual.Name = "btnManual";
            this.btnManual.ShadowColor = System.Drawing.Color.DimGray;
            this.btnManual.Size = new System.Drawing.Size(200, 55);
            this.btnManual.StartColor = System.Drawing.Color.White;
            this.btnManual.TabIndex = 11;
            this.btnManual.Text = "       Manual";
            this.btnManual.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnManual.XOffset = 0.5F;
            this.btnManual.YOffset = 0.5F;
            this.btnManual.Click += new System.EventHandler(this.BtnBottomMenu_Click);
            // 
            // btnRecipe
            // 
            this.btnRecipe.Angle = 0F;
            this.btnRecipe.BackColor = System.Drawing.Color.Transparent;
            this.btnRecipe.BorderColor = System.Drawing.Color.Empty;
            this.btnRecipe.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.btnRecipe.DrawGradient = false;
            this.btnRecipe.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnRecipe.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnRecipe.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnRecipe.Image = ((System.Drawing.Image)(resources.GetObject("btnRecipe.Image")));
            this.btnRecipe.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRecipe.Location = new System.Drawing.Point(207, 20);
            this.btnRecipe.Name = "btnRecipe";
            this.btnRecipe.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnRecipe.ShadowColor = System.Drawing.Color.DimGray;
            this.btnRecipe.Size = new System.Drawing.Size(200, 55);
            this.btnRecipe.StartColor = System.Drawing.Color.White;
            this.btnRecipe.TabIndex = 10;
            this.btnRecipe.Text = "       Recipe";
            this.btnRecipe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRecipe.XOffset = 0.5F;
            this.btnRecipe.YOffset = 0.5F;
            this.btnRecipe.Click += new System.EventHandler(this.BtnBottomMenu_Click);
            // 
            // btnHistory
            // 
            this.btnHistory.Angle = 0F;
            this.btnHistory.BackColor = System.Drawing.Color.Transparent;
            this.btnHistory.BorderColor = System.Drawing.Color.Empty;
            this.btnHistory.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.btnHistory.DrawGradient = false;
            this.btnHistory.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnHistory.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnHistory.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnHistory.Image = ((System.Drawing.Image)(resources.GetObject("btnHistory.Image")));
            this.btnHistory.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHistory.Location = new System.Drawing.Point(807, 20);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.ShadowColor = System.Drawing.Color.DimGray;
            this.btnHistory.Size = new System.Drawing.Size(200, 55);
            this.btnHistory.StartColor = System.Drawing.Color.White;
            this.btnHistory.TabIndex = 13;
            this.btnHistory.Text = "       History";
            this.btnHistory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHistory.XOffset = 0.5F;
            this.btnHistory.YOffset = 0.5F;
            this.btnHistory.Click += new System.EventHandler(this.BtnBottomMenu_Click);
            // 
            // btnMain
            // 
            this.btnMain.Angle = 0F;
            this.btnMain.BackColor = System.Drawing.Color.Transparent;
            this.btnMain.BorderColor = System.Drawing.Color.Empty;
            this.btnMain.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.btnMain.DrawGradient = false;
            this.btnMain.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnMain.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnMain.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnMain.Image = ((System.Drawing.Image)(resources.GetObject("btnMain.Image")));
            this.btnMain.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMain.Location = new System.Drawing.Point(7, 20);
            this.btnMain.Name = "btnMain";
            this.btnMain.ShadowColor = System.Drawing.Color.DimGray;
            this.btnMain.Size = new System.Drawing.Size(200, 55);
            this.btnMain.StartColor = System.Drawing.Color.White;
            this.btnMain.TabIndex = 9;
            this.btnMain.Text = "       Main";
            this.btnMain.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMain.XOffset = 0.5F;
            this.btnMain.YOffset = 0.5F;
            this.btnMain.Click += new System.EventHandler(this.BtnBottomMenu_Click);
            // 
            // btnMonitor
            // 
            this.btnMonitor.Angle = 0F;
            this.btnMonitor.BackColor = System.Drawing.Color.Transparent;
            this.btnMonitor.BorderColor = System.Drawing.Color.Empty;
            this.btnMonitor.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.btnMonitor.DrawGradient = false;
            this.btnMonitor.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnMonitor.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnMonitor.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnMonitor.Image = ((System.Drawing.Image)(resources.GetObject("btnMonitor.Image")));
            this.btnMonitor.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMonitor.Location = new System.Drawing.Point(607, 20);
            this.btnMonitor.Name = "btnMonitor";
            this.btnMonitor.ShadowColor = System.Drawing.Color.DimGray;
            this.btnMonitor.Size = new System.Drawing.Size(200, 55);
            this.btnMonitor.StartColor = System.Drawing.Color.White;
            this.btnMonitor.TabIndex = 12;
            this.btnMonitor.Text = "       Monitor";
            this.btnMonitor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMonitor.XOffset = 0.5F;
            this.btnMonitor.YOffset = 0.5F;
            this.btnMonitor.Click += new System.EventHandler(this.BtnBottomMenu_Click);
            // 
            // btnSystem
            // 
            this.btnSystem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSystem.BackColor = System.Drawing.Color.Transparent;
            this.btnSystem.Font = new System.Drawing.Font("맑은 고딕", 18F);
            this.btnSystem.ForeColor = System.Drawing.Color.Silver;
            this.btnSystem.Image = ((System.Drawing.Image)(resources.GetObject("btnSystem.Image")));
            this.btnSystem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSystem.Location = new System.Drawing.Point(1838, 20);
            this.btnSystem.Name = "btnSystem";
            this.btnSystem.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.btnSystem.Size = new System.Drawing.Size(66, 55);
            this.btnSystem.TabIndex = 19;
            this.btnSystem.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSystem.Click += new System.EventHandler(this.BtnBottomMenu_Click);
            // 
            // btnAlarm
            // 
            this.btnAlarm.Angle = 0F;
            this.btnAlarm.BackColor = System.Drawing.Color.Transparent;
            this.btnAlarm.BorderColor = System.Drawing.Color.Empty;
            this.btnAlarm.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.btnAlarm.DrawGradient = false;
            this.btnAlarm.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnAlarm.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnAlarm.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnAlarm.Image = global::VisionBase.Properties.Resources.AlarmW;
            this.btnAlarm.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAlarm.Location = new System.Drawing.Point(1013, 20);
            this.btnAlarm.Name = "btnAlarm";
            this.btnAlarm.ShadowColor = System.Drawing.Color.DimGray;
            this.btnAlarm.Size = new System.Drawing.Size(200, 55);
            this.btnAlarm.StartColor = System.Drawing.Color.White;
            this.btnAlarm.TabIndex = 14;
            this.btnAlarm.Text = "       Alarm";
            this.btnAlarm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAlarm.Visible = false;
            this.btnAlarm.XOffset = 0.5F;
            this.btnAlarm.YOffset = 0.5F;
            this.btnAlarm.Click += new System.EventHandler(this.BtnBottomMenu_Click);
            // 
            // pnTop
            // 
            this.pnTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(40)))), ((int)(((byte)(56)))));
            this.pnTop.Controls.Add(this.pictureBox1);
            this.pnTop.Controls.Add(this.lbOnline);
            this.pnTop.Controls.Add(this.panel1);
            this.pnTop.Controls.Add(this.btnExit);
            this.pnTop.Controls.Add(this.btnLogin);
            this.pnTop.Controls.Add(this.lbLoginLevel);
            this.pnTop.Controls.Add(this.ctrWatch);
            this.pnTop.Controls.Add(this.lbVer);
            this.pnTop.Controls.Add(this.lbEqName);
            this.pnTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnTop.Location = new System.Drawing.Point(2, 2);
            this.pnTop.Name = "pnTop";
            this.pnTop.Size = new System.Drawing.Size(1914, 85);
            this.pnTop.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(-2, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(148, 58);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseDown);
            // 
            // lbOnline
            // 
            this.lbOnline.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbOnline.Angle = 0F;
            this.lbOnline.BackColor = System.Drawing.Color.Transparent;
            this.lbOnline.BorderColor = System.Drawing.Color.Empty;
            this.lbOnline.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.lbOnline.DrawGradient = false;
            this.lbOnline.EndColor = System.Drawing.Color.LightSkyBlue;
            this.lbOnline.Font = new System.Drawing.Font("맑은 고딕", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbOnline.ForeColor = System.Drawing.Color.DarkGreen;
            this.lbOnline.Location = new System.Drawing.Point(3, 61);
            this.lbOnline.Name = "lbOnline";
            this.lbOnline.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lbOnline.ShadowColor = System.Drawing.Color.DimGray;
            this.lbOnline.Size = new System.Drawing.Size(143, 23);
            this.lbOnline.StartColor = System.Drawing.Color.White;
            this.lbOnline.TabIndex = 75;
            this.lbOnline.Text = "OFFLINE";
            this.lbOnline.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbOnline.XOffset = 0.5F;
            this.lbOnline.YOffset = 0.5F;
            this.lbOnline.Click += new System.EventHandler(this.lbOnline_Click);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.lbBackLight);
            this.panel1.Controls.Add(this.lbVisionComState);
            this.panel1.Controls.Add(this.lbRecipe);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.lbCamComState);
            this.panel1.Controls.Add(this.lbCtrComState);
            this.panel1.Controls.Add(this.label12);
            this.panel1.Location = new System.Drawing.Point(152, 58);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1762, 27);
            this.panel1.TabIndex = 74;
            // 
            // lbBackLight
            // 
            this.lbBackLight.AutoSize = true;
            this.lbBackLight.BackColor = System.Drawing.Color.Transparent;
            this.lbBackLight.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbBackLight.ForeColor = System.Drawing.Color.White;
            this.lbBackLight.Image = ((System.Drawing.Image)(resources.GetObject("lbBackLight.Image")));
            this.lbBackLight.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbBackLight.Location = new System.Drawing.Point(1690, 7);
            this.lbBackLight.Name = "lbBackLight";
            this.lbBackLight.Size = new System.Drawing.Size(66, 17);
            this.lbBackLight.TabIndex = 84;
            this.lbBackLight.Text = "    LIGHT";
            this.lbBackLight.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbVisionComState
            // 
            this.lbVisionComState.AutoSize = true;
            this.lbVisionComState.BackColor = System.Drawing.Color.Transparent;
            this.lbVisionComState.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbVisionComState.ForeColor = System.Drawing.Color.White;
            this.lbVisionComState.Image = ((System.Drawing.Image)(resources.GetObject("lbVisionComState.Image")));
            this.lbVisionComState.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbVisionComState.Location = new System.Drawing.Point(1618, 7);
            this.lbVisionComState.Name = "lbVisionComState";
            this.lbVisionComState.Size = new System.Drawing.Size(72, 17);
            this.lbVisionComState.TabIndex = 83;
            this.lbVisionComState.Text = "    VISION";
            this.lbVisionComState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbRecipe
            // 
            this.lbRecipe.BackColor = System.Drawing.Color.Transparent;
            this.lbRecipe.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbRecipe.ForeColor = System.Drawing.Color.White;
            this.lbRecipe.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbRecipe.Location = new System.Drawing.Point(63, 5);
            this.lbRecipe.Name = "lbRecipe";
            this.lbRecipe.Size = new System.Drawing.Size(161, 18);
            this.lbRecipe.TabIndex = 54;
            this.lbRecipe.Text = "None";
            this.lbRecipe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label4.Location = new System.Drawing.Point(3, 5);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 18);
            this.label4.TabIndex = 53;
            this.label4.Text = "Recipe :";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbCamComState
            // 
            this.lbCamComState.AutoSize = true;
            this.lbCamComState.BackColor = System.Drawing.Color.Transparent;
            this.lbCamComState.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbCamComState.ForeColor = System.Drawing.Color.White;
            this.lbCamComState.Image = global::VisionBase.Properties.Resources._Gray15;
            this.lbCamComState.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbCamComState.Location = new System.Drawing.Point(1560, 7);
            this.lbCamComState.Name = "lbCamComState";
            this.lbCamComState.Size = new System.Drawing.Size(58, 17);
            this.lbCamComState.TabIndex = 75;
            this.lbCamComState.Text = "    CAM";
            this.lbCamComState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbCtrComState
            // 
            this.lbCtrComState.AutoSize = true;
            this.lbCtrComState.BackColor = System.Drawing.Color.Transparent;
            this.lbCtrComState.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbCtrComState.ForeColor = System.Drawing.Color.White;
            this.lbCtrComState.Image = ((System.Drawing.Image)(resources.GetObject("lbCtrComState.Image")));
            this.lbCtrComState.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbCtrComState.Location = new System.Drawing.Point(1508, 7);
            this.lbCtrComState.Name = "lbCtrComState";
            this.lbCtrComState.Size = new System.Drawing.Size(52, 17);
            this.lbCtrComState.TabIndex = 48;
            this.lbCtrComState.Text = "    CTR";
            this.lbCtrComState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.Color.Gray;
            this.label12.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label12.ForeColor = System.Drawing.Color.DimGray;
            this.label12.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label12.Location = new System.Drawing.Point(2, 3);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(1, 20);
            this.label12.TabIndex = 73;
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnExit
            // 
            this.btnExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExit.Angle = 0F;
            this.btnExit.BackColor = System.Drawing.Color.Transparent;
            this.btnExit.BorderColor = System.Drawing.Color.Empty;
            this.btnExit.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnExit.DrawGradient = false;
            this.btnExit.DrawShadow = false;
            this.btnExit.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnExit.Font = new System.Drawing.Font("맑은 고딕", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnExit.ForeColor = System.Drawing.Color.LimeGreen;
            this.btnExit.Location = new System.Drawing.Point(1860, 5);
            this.btnExit.Name = "btnExit";
            this.btnExit.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnExit.ShadowColor = System.Drawing.Color.DimGray;
            this.btnExit.Size = new System.Drawing.Size(48, 23);
            this.btnExit.StartColor = System.Drawing.Color.White;
            this.btnExit.TabIndex = 41;
            this.btnExit.Text = "Exit";
            this.btnExit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnExit.XOffset = 0.5F;
            this.btnExit.YOffset = 0.5F;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnLogin
            // 
            this.btnLogin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogin.Angle = 0F;
            this.btnLogin.BackColor = System.Drawing.Color.Transparent;
            this.btnLogin.BorderColor = System.Drawing.Color.Empty;
            this.btnLogin.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.Box;
            this.btnLogin.DrawGradient = false;
            this.btnLogin.DrawShadow = false;
            this.btnLogin.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnLogin.Font = new System.Drawing.Font("맑은 고딕", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(1814, 5);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnLogin.ShadowColor = System.Drawing.Color.DimGray;
            this.btnLogin.Size = new System.Drawing.Size(46, 23);
            this.btnLogin.StartColor = System.Drawing.Color.White;
            this.btnLogin.TabIndex = 40;
            this.btnLogin.Text = "login";
            this.btnLogin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLogin.XOffset = 0.5F;
            this.btnLogin.YOffset = 0.5F;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // lbLoginLevel
            // 
            this.lbLoginLevel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbLoginLevel.Angle = 0F;
            this.lbLoginLevel.BackColor = System.Drawing.Color.Transparent;
            this.lbLoginLevel.BorderColor = System.Drawing.Color.Empty;
            this.lbLoginLevel.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.lbLoginLevel.DrawGradient = false;
            this.lbLoginLevel.DrawShadow = false;
            this.lbLoginLevel.EndColor = System.Drawing.Color.LightSkyBlue;
            this.lbLoginLevel.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbLoginLevel.ForeColor = System.Drawing.Color.White;
            this.lbLoginLevel.Location = new System.Drawing.Point(1600, 5);
            this.lbLoginLevel.Name = "lbLoginLevel";
            this.lbLoginLevel.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lbLoginLevel.ShadowColor = System.Drawing.Color.DimGray;
            this.lbLoginLevel.Size = new System.Drawing.Size(197, 23);
            this.lbLoginLevel.StartColor = System.Drawing.Color.White;
            this.lbLoginLevel.TabIndex = 38;
            this.lbLoginLevel.Text = "Login Level: Operator";
            this.lbLoginLevel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbLoginLevel.XOffset = 0.5F;
            this.lbLoginLevel.YOffset = 0.5F;
            // 
            // ctrWatch
            // 
            this.ctrWatch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ctrWatch.BackColor = System.Drawing.Color.Transparent;
            this.ctrWatch.EnableTick = false;
            this.ctrWatch.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ctrWatch.ForeColor = System.Drawing.Color.White;
            this.ctrWatch.Location = new System.Drawing.Point(1740, 36);
            this.ctrWatch.Name = "ctrWatch";
            this.ctrWatch.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.ctrWatch.Size = new System.Drawing.Size(173, 15);
            this.ctrWatch.TabIndex = 1;
            this.ctrWatch.Text = "2017-02-08 22:00:18";
            this.ctrWatch.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbVer
            // 
            this.lbVer.Angle = 0F;
            this.lbVer.AutoSize = true;
            this.lbVer.BackColor = System.Drawing.Color.Transparent;
            this.lbVer.BorderColor = System.Drawing.Color.Empty;
            this.lbVer.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.lbVer.DrawGradient = false;
            this.lbVer.DrawShadow = false;
            this.lbVer.EndColor = System.Drawing.Color.LightSkyBlue;
            this.lbVer.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbVer.ForeColor = System.Drawing.Color.White;
            this.lbVer.Location = new System.Drawing.Point(409, 34);
            this.lbVer.Name = "lbVer";
            this.lbVer.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lbVer.ShadowColor = System.Drawing.Color.DimGray;
            this.lbVer.Size = new System.Drawing.Size(109, 17);
            this.lbVer.StartColor = System.Drawing.Color.White;
            this.lbVer.TabIndex = 7;
            this.lbVer.Text = "Ver. 200205_1";
            this.lbVer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbVer.XOffset = 0.5F;
            this.lbVer.YOffset = 0.5F;
            // 
            // lbEqName
            // 
            this.lbEqName.Angle = 0F;
            this.lbEqName.BackColor = System.Drawing.Color.Transparent;
            this.lbEqName.BorderColor = System.Drawing.Color.Empty;
            this.lbEqName.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.lbEqName.DrawGradient = false;
            this.lbEqName.EndColor = System.Drawing.Color.LightSkyBlue;
            this.lbEqName.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbEqName.ForeColor = System.Drawing.Color.White;
            this.lbEqName.Location = new System.Drawing.Point(156, 0);
            this.lbEqName.Name = "lbEqName";
            this.lbEqName.ShadowColor = System.Drawing.Color.DimGray;
            this.lbEqName.Size = new System.Drawing.Size(228, 51);
            this.lbEqName.StartColor = System.Drawing.Color.White;
            this.lbEqName.TabIndex = 8;
            this.lbEqName.Text = "REEL VISION";
            this.lbEqName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbEqName.XOffset = 1F;
            this.lbEqName.YOffset = 1F;
            this.lbEqName.AutoSizeChanged += new System.EventHandler(this.lbEqName_AutoSizeChanged);
            // 
            // cFrmMain
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1918, 1078);
            this.ControlBox = false;
            this.Controls.Add(this.pnMainScreen);
            this.Controls.Add(this.pnBottomMenu);
            this.Controls.Add(this.pnTop);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximumSize = new System.Drawing.Size(1920, 1080);
            this.MinimumSize = new System.Drawing.Size(1705, 1017);
            this.Name = "cFrmMain";
            this.Padding = new System.Windows.Forms.Padding(2);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMain_FormClosing);
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.pnBottomMenu.ResumeLayout(false);
            this.pnTop.ResumeLayout(false);
            this.pnTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        
        private Drv.Control.cCtrDoubleBufferPanel pnBottomMenu;
        private Drv.Control.cCtrDoubleBufferPanel pnTop;
        private Drv.Control.cCtrWatchLabel ctrWatch;
        private Drv.Control.cCtrShadowLabel lbEqName;
        private Drv.Control.cCtrShadowLabel lbVer;
        private System.Windows.Forms.Label btnSystem;
        private Drv.Control.cCtrShadowLabel lbLoginLevel;
        private Drv.Control.cCtrShadowLabel btnExit;
        private Drv.Control.cCtrShadowLabel btnLogin;
        private System.Windows.Forms.Timer timerMonitoring;
        private Drv.Control.cCtrShadowLabel btnMain;
        private Drv.Control.cCtrShadowLabel btnHistory;
        private Drv.Control.cCtrShadowLabel btnMonitor;
        private Drv.Control.cCtrShadowLabel btnManual;
        private Drv.Control.cCtrShadowLabel btnRecipe;
        private cCtrArrowGraphic picArrow;
        private Drv.Control.cCtrDoubleBufferPanel pnMainScreen;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lbCtrComState;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lbRecipe;
        private System.Windows.Forms.Label btnBuzzerOFF;
        private System.Windows.Forms.Timer timerGraphic;
        private System.Windows.Forms.Label lbCamComState;
        private System.Windows.Forms.Label lbSystemAlarm;
        private Drv.Control.cCtrShadowLabel lbOnline;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Drv.Control.cCtrShadowLabel btnAlarm;
        private System.Windows.Forms.Label lbVisionComState;
        private System.Windows.Forms.Label lbBackLight;
    }
}

