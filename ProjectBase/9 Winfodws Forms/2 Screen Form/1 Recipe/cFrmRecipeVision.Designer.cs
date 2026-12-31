namespace VisionBase
{
    partial class cFrmRecipeVision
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
            this.pnOffset = new Drv.Control.cCtrDoubleBufferPanel();
            this.tbVisionSetting = new Drv.Control.cCtrRoundedTabControl();
            this.tabLineAngle = new Drv.Control.cCtrRoundedTabPage();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lbAngle = new System.Windows.Forms.Label();
            this.lbImageLoad = new Drv.Control.cCtrEffectLabel();
            this.label1 = new System.Windows.Forms.Label();
            this.lbDetectL = new Drv.Control.cCtrEffectLabel();
            this.pnLeftLine = new System.Windows.Forms.Panel();
            this.tabModel = new Drv.Control.cCtrRoundedTabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnSharedMemory = new Drv.Control.cCtrEffectLabel();
            this.cCtrEffectLabel1 = new Drv.Control.cCtrEffectLabel();
            this.btnCropImage = new Drv.Control.cCtrEffectLabel();
            this.cCtrEffectLabel2 = new Drv.Control.cCtrEffectLabel();
            this.pnModel = new System.Windows.Forms.Panel();
            this.tabPosition = new Drv.Control.cCtrRoundedTabPage();
            this.pnVisionInsp = new Drv.Control.cCtrRoundedPanel();
            this.label4 = new System.Windows.Forms.Label();
            this.lbLoad = new System.Windows.Forms.PictureBox();
            this.lbSave = new System.Windows.Forms.PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lbBoader2 = new System.Windows.Forms.Label();
            this.lbLightControl = new System.Windows.Forms.PictureBox();
            this.lbGrap = new System.Windows.Forms.PictureBox();
            this.lbLive = new System.Windows.Forms.PictureBox();
            this.lbRealSize = new System.Windows.Forms.PictureBox();
            this.lbFitSize = new System.Windows.Forms.PictureBox();
            this.displayMain = new ImageDisplayPlus.cCtrDisplayTrakerAndMask();
            this.cCtrShadowLabel13 = new Drv.Control.cCtrShadowLabel(this.components);
            this.timerMonitor = new System.Windows.Forms.Timer(this.components);
            this.pnOffset.SuspendLayout();
            this.tabLineAngle.SuspendLayout();
            this.panel3.SuspendLayout();
            this.tabModel.SuspendLayout();
            this.panel1.SuspendLayout();
            this.pnVisionInsp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lbLoad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lbSave)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lbLightControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lbGrap)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lbLive)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lbRealSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lbFitSize)).BeginInit();
            this.SuspendLayout();
            // 
            // pnOffset
            // 
            this.pnOffset.BackColor = System.Drawing.Color.Transparent;
            this.pnOffset.Controls.Add(this.tbVisionSetting);
            this.pnOffset.Controls.Add(this.pnVisionInsp);
            this.pnOffset.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnOffset.Location = new System.Drawing.Point(10, 10);
            this.pnOffset.Name = "pnOffset";
            this.pnOffset.Size = new System.Drawing.Size(1394, 866);
            this.pnOffset.TabIndex = 0;
            // 
            // tbVisionSetting
            // 
            this.tbVisionSetting.AccentColor = System.Drawing.Color.DodgerBlue;
            this.tbVisionSetting.Alignment = System.Windows.Forms.TabAlignment.Bottom;
            this.tbVisionSetting.BackColor = System.Drawing.Color.Transparent;
            this.tbVisionSetting.BorderColor = System.Drawing.Color.White;
            this.tbVisionSetting.ContentColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(32)))), ((int)(((byte)(46)))));
            this.tbVisionSetting.CornerRadius = 15;
            this.tbVisionSetting.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tbVisionSetting.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.tbVisionSetting.ForeColor = System.Drawing.Color.Gainsboro;
            this.tbVisionSetting.Location = new System.Drawing.Point(0, 636);
            this.tbVisionSetting.Name = "tbVisionSetting";
            this.tbVisionSetting.SelectedIndex = 0;
            this.tbVisionSetting.Size = new System.Drawing.Size(1394, 230);
            this.tbVisionSetting.TabColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(32)))), ((int)(((byte)(46)))));
            this.tbVisionSetting.TabIndex = 138;
            this.tbVisionSetting.TabPages.Add(this.tabLineAngle);
            this.tbVisionSetting.TabPages.Add(this.tabModel);
            this.tbVisionSetting.TabPages.Add(this.tabPosition);
            this.tbVisionSetting.SelectedIndexChanged += new System.EventHandler(this.tbVisionSetting_SelectedIndexChanged);
            // 
            // tabLineAngle
            // 
            this.tabLineAngle.BackColor = System.Drawing.Color.Transparent;
            this.tabLineAngle.Controls.Add(this.panel3);
            this.tabLineAngle.Controls.Add(this.pnLeftLine);
            this.tabLineAngle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabLineAngle.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.tabLineAngle.Location = new System.Drawing.Point(8, 8);
            this.tabLineAngle.Name = "tabLineAngle";
            this.tabLineAngle.Size = new System.Drawing.Size(1378, 176);
            this.tabLineAngle.TabIndex = 0;
            this.tabLineAngle.Text = "ANGLE";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Transparent;
            this.panel3.Controls.Add(this.lbAngle);
            this.panel3.Controls.Add(this.lbImageLoad);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.lbDetectL);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(1145, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(233, 176);
            this.panel3.TabIndex = 3;
            // 
            // lbAngle
            // 
            this.lbAngle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbAngle.Font = new System.Drawing.Font("맑은 고딕", 8.25F);
            this.lbAngle.Location = new System.Drawing.Point(91, 97);
            this.lbAngle.Name = "lbAngle";
            this.lbAngle.Size = new System.Drawing.Size(130, 23);
            this.lbAngle.TabIndex = 122;
            this.lbAngle.Text = "0";
            this.lbAngle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbImageLoad
            // 
            this.lbImageLoad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbImageLoad.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.lbImageLoad.DirectionVertical = false;
            this.lbImageLoad.EndGradientColor = System.Drawing.Color.LightGray;
            this.lbImageLoad.Font = new System.Drawing.Font("맑은 고딕", 8.25F);
            this.lbImageLoad.ForeColor = System.Drawing.Color.Black;
            this.lbImageLoad.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.lbImageLoad.IsButtonStyle = false;
            this.lbImageLoad.IsNormalClose = false;
            this.lbImageLoad.Location = new System.Drawing.Point(20, 10);
            this.lbImageLoad.Name = "lbImageLoad";
            this.lbImageLoad.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lbImageLoad.Size = new System.Drawing.Size(201, 32);
            this.lbImageLoad.StartGradientColor = System.Drawing.Color.White;
            this.lbImageLoad.TabIndex = 75;
            this.lbImageLoad.Text = "IMAGE LOAD";
            this.lbImageLoad.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbImageLoad.Click += new System.EventHandler(this.lbImageLoad_Click);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 8.25F);
            this.label1.Location = new System.Drawing.Point(20, 97);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 23);
            this.label1.TabIndex = 119;
            this.label1.Text = "ANGLE: ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbDetectL
            // 
            this.lbDetectL.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbDetectL.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.lbDetectL.DirectionVertical = false;
            this.lbDetectL.EndGradientColor = System.Drawing.Color.LightGray;
            this.lbDetectL.Font = new System.Drawing.Font("맑은 고딕", 8.25F);
            this.lbDetectL.ForeColor = System.Drawing.Color.Black;
            this.lbDetectL.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.lbDetectL.IsButtonStyle = false;
            this.lbDetectL.IsNormalClose = false;
            this.lbDetectL.Location = new System.Drawing.Point(20, 42);
            this.lbDetectL.Name = "lbDetectL";
            this.lbDetectL.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lbDetectL.Size = new System.Drawing.Size(201, 32);
            this.lbDetectL.StartGradientColor = System.Drawing.Color.White;
            this.lbDetectL.TabIndex = 74;
            this.lbDetectL.Text = "DETECT";
            this.lbDetectL.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnLeftLine
            // 
            this.pnLeftLine.BackColor = System.Drawing.Color.Transparent;
            this.pnLeftLine.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnLeftLine.Location = new System.Drawing.Point(0, 0);
            this.pnLeftLine.Name = "pnLeftLine";
            this.pnLeftLine.Size = new System.Drawing.Size(1145, 176);
            this.pnLeftLine.TabIndex = 2;
            // 
            // tabModel
            // 
            this.tabModel.BackColor = System.Drawing.Color.Transparent;
            this.tabModel.Controls.Add(this.panel1);
            this.tabModel.Controls.Add(this.pnModel);
            this.tabModel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabModel.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.tabModel.Location = new System.Drawing.Point(8, 8);
            this.tabModel.Name = "tabModel";
            this.tabModel.Size = new System.Drawing.Size(1378, 176);
            this.tabModel.TabIndex = 1;
            this.tabModel.Text = "MODEL";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.btnSharedMemory);
            this.panel1.Controls.Add(this.cCtrEffectLabel1);
            this.panel1.Controls.Add(this.btnCropImage);
            this.panel1.Controls.Add(this.cCtrEffectLabel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.ForeColor = System.Drawing.Color.Black;
            this.panel1.Location = new System.Drawing.Point(1145, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(233, 176);
            this.panel1.TabIndex = 4;
            // 
            // btnSharedMemory
            // 
            this.btnSharedMemory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSharedMemory.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.btnSharedMemory.DirectionVertical = false;
            this.btnSharedMemory.EndGradientColor = System.Drawing.Color.LightGray;
            this.btnSharedMemory.Font = new System.Drawing.Font("맑은 고딕", 8.25F);
            this.btnSharedMemory.ForeColor = System.Drawing.Color.Black;
            this.btnSharedMemory.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.btnSharedMemory.IsButtonStyle = false;
            this.btnSharedMemory.IsNormalClose = false;
            this.btnSharedMemory.Location = new System.Drawing.Point(0, 53);
            this.btnSharedMemory.Name = "btnSharedMemory";
            this.btnSharedMemory.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.btnSharedMemory.Size = new System.Drawing.Size(230, 32);
            this.btnSharedMemory.StartGradientColor = System.Drawing.Color.White;
            this.btnSharedMemory.TabIndex = 77;
            this.btnSharedMemory.Text = "IMAGE SHARE";
            this.btnSharedMemory.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cCtrEffectLabel1
            // 
            this.cCtrEffectLabel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cCtrEffectLabel1.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.cCtrEffectLabel1.DirectionVertical = false;
            this.cCtrEffectLabel1.EndGradientColor = System.Drawing.Color.LightGray;
            this.cCtrEffectLabel1.Font = new System.Drawing.Font("맑은 고딕", 8.25F);
            this.cCtrEffectLabel1.ForeColor = System.Drawing.Color.Black;
            this.cCtrEffectLabel1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.cCtrEffectLabel1.IsButtonStyle = false;
            this.cCtrEffectLabel1.IsNormalClose = false;
            this.cCtrEffectLabel1.Location = new System.Drawing.Point(-287, 60);
            this.cCtrEffectLabel1.Name = "cCtrEffectLabel1";
            this.cCtrEffectLabel1.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.cCtrEffectLabel1.Size = new System.Drawing.Size(230, 32);
            this.cCtrEffectLabel1.StartGradientColor = System.Drawing.Color.White;
            this.cCtrEffectLabel1.TabIndex = 77;
            this.cCtrEffectLabel1.Text = "IMAGE SHARE";
            this.cCtrEffectLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCropImage
            // 
            this.btnCropImage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCropImage.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.btnCropImage.DirectionVertical = false;
            this.btnCropImage.EndGradientColor = System.Drawing.Color.LightGray;
            this.btnCropImage.Font = new System.Drawing.Font("맑은 고딕", 8.25F);
            this.btnCropImage.ForeColor = System.Drawing.Color.Black;
            this.btnCropImage.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.btnCropImage.IsButtonStyle = false;
            this.btnCropImage.IsNormalClose = false;
            this.btnCropImage.Location = new System.Drawing.Point(0, 8);
            this.btnCropImage.Name = "btnCropImage";
            this.btnCropImage.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.btnCropImage.Size = new System.Drawing.Size(230, 32);
            this.btnCropImage.StartGradientColor = System.Drawing.Color.White;
            this.btnCropImage.TabIndex = 76;
            this.btnCropImage.Text = "CROP IMAGE";
            this.btnCropImage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cCtrEffectLabel2
            // 
            this.cCtrEffectLabel2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cCtrEffectLabel2.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.cCtrEffectLabel2.DirectionVertical = false;
            this.cCtrEffectLabel2.EndGradientColor = System.Drawing.Color.LightGray;
            this.cCtrEffectLabel2.Font = new System.Drawing.Font("맑은 고딕", 8.25F);
            this.cCtrEffectLabel2.ForeColor = System.Drawing.Color.Black;
            this.cCtrEffectLabel2.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.cCtrEffectLabel2.IsButtonStyle = false;
            this.cCtrEffectLabel2.IsNormalClose = false;
            this.cCtrEffectLabel2.Location = new System.Drawing.Point(-287, 15);
            this.cCtrEffectLabel2.Name = "cCtrEffectLabel2";
            this.cCtrEffectLabel2.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.cCtrEffectLabel2.Size = new System.Drawing.Size(230, 32);
            this.cCtrEffectLabel2.StartGradientColor = System.Drawing.Color.White;
            this.cCtrEffectLabel2.TabIndex = 76;
            this.cCtrEffectLabel2.Text = "CROP IMAGE";
            this.cCtrEffectLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnModel
            // 
            this.pnModel.BackColor = System.Drawing.Color.Transparent;
            this.pnModel.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnModel.ForeColor = System.Drawing.Color.Black;
            this.pnModel.Location = new System.Drawing.Point(0, 0);
            this.pnModel.Name = "pnModel";
            this.pnModel.Size = new System.Drawing.Size(1145, 176);
            this.pnModel.TabIndex = 3;
            // 
            // tabPosition
            // 
            this.tabPosition.BackColor = System.Drawing.Color.Transparent;
            this.tabPosition.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPosition.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.tabPosition.Location = new System.Drawing.Point(0, 0);
            this.tabPosition.Name = "tabPosition";
            this.tabPosition.Size = new System.Drawing.Size(200, 100);
            this.tabPosition.TabIndex = 2;
            // 
            // pnVisionInsp
            // 
            this.pnVisionInsp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(29)))), ((int)(((byte)(46)))));
            this.pnVisionInsp.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(55)))), ((int)(((byte)(76)))));
            this.pnVisionInsp.BorderWidth = 2;
            this.pnVisionInsp.Controls.Add(this.label4);
            this.pnVisionInsp.Controls.Add(this.lbLoad);
            this.pnVisionInsp.Controls.Add(this.lbSave);
            this.pnVisionInsp.Controls.Add(this.label3);
            this.pnVisionInsp.Controls.Add(this.lbBoader2);
            this.pnVisionInsp.Controls.Add(this.lbLightControl);
            this.pnVisionInsp.Controls.Add(this.lbGrap);
            this.pnVisionInsp.Controls.Add(this.lbLive);
            this.pnVisionInsp.Controls.Add(this.lbRealSize);
            this.pnVisionInsp.Controls.Add(this.lbFitSize);
            this.pnVisionInsp.Controls.Add(this.displayMain);
            this.pnVisionInsp.Controls.Add(this.cCtrShadowLabel13);
            this.pnVisionInsp.CornerRadius = 15;
            this.pnVisionInsp.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnVisionInsp.Location = new System.Drawing.Point(0, 0);
            this.pnVisionInsp.Name = "pnVisionInsp";
            this.pnVisionInsp.Size = new System.Drawing.Size(1394, 630);
            this.pnVisionInsp.TabIndex = 137;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(55)))), ((int)(((byte)(76)))));
            this.label4.Font = new System.Drawing.Font("Calibri", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.label4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label4.Location = new System.Drawing.Point(1281, 11);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(2, 37);
            this.label4.TabIndex = 147;
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbLoad
            // 
            this.lbLoad.BackgroundImage = global::VisionBase.Properties.Resources.Retry;
            this.lbLoad.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.lbLoad.Location = new System.Drawing.Point(1337, 11);
            this.lbLoad.Name = "lbLoad";
            this.lbLoad.Size = new System.Drawing.Size(46, 39);
            this.lbLoad.TabIndex = 146;
            this.lbLoad.TabStop = false;
            this.lbLoad.Click += new System.EventHandler(this.lbLoad_Click);
            // 
            // lbSave
            // 
            this.lbSave.BackgroundImage = global::VisionBase.Properties.Resources.Save;
            this.lbSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.lbSave.Location = new System.Drawing.Point(1291, 11);
            this.lbSave.Name = "lbSave";
            this.lbSave.Size = new System.Drawing.Size(46, 39);
            this.lbSave.TabIndex = 145;
            this.lbSave.TabStop = false;
            this.lbSave.Click += new System.EventHandler(this.lbSave_Click);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(55)))), ((int)(((byte)(76)))));
            this.label3.Font = new System.Drawing.Font("Calibri", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.label3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label3.Location = new System.Drawing.Point(1171, 11);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(2, 37);
            this.label3.TabIndex = 144;
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbBoader2
            // 
            this.lbBoader2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(55)))), ((int)(((byte)(76)))));
            this.lbBoader2.Font = new System.Drawing.Font("Calibri", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lbBoader2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbBoader2.Location = new System.Drawing.Point(1061, 11);
            this.lbBoader2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbBoader2.Name = "lbBoader2";
            this.lbBoader2.Size = new System.Drawing.Size(2, 37);
            this.lbBoader2.TabIndex = 143;
            this.lbBoader2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbLightControl
            // 
            this.lbLightControl.BackgroundImage = global::VisionBase.Properties.Resources.Light;
            this.lbLightControl.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.lbLightControl.Location = new System.Drawing.Point(1007, 11);
            this.lbLightControl.Name = "lbLightControl";
            this.lbLightControl.Size = new System.Drawing.Size(46, 39);
            this.lbLightControl.TabIndex = 142;
            this.lbLightControl.TabStop = false;
            this.lbLightControl.Click += new System.EventHandler(this.lbLightControl_Click);
            // 
            // lbGrap
            // 
            this.lbGrap.BackgroundImage = global::VisionBase.Properties.Resources.Grap;
            this.lbGrap.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.lbGrap.Location = new System.Drawing.Point(1227, 11);
            this.lbGrap.Name = "lbGrap";
            this.lbGrap.Size = new System.Drawing.Size(46, 39);
            this.lbGrap.TabIndex = 141;
            this.lbGrap.TabStop = false;
            this.lbGrap.Click += new System.EventHandler(this.lbGrap_Click);
            // 
            // lbLive
            // 
            this.lbLive.BackgroundImage = global::VisionBase.Properties.Resources.live;
            this.lbLive.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.lbLive.Enabled = false;
            this.lbLive.Location = new System.Drawing.Point(1181, 11);
            this.lbLive.Name = "lbLive";
            this.lbLive.Size = new System.Drawing.Size(46, 39);
            this.lbLive.TabIndex = 140;
            this.lbLive.TabStop = false;
            // 
            // lbRealSize
            // 
            this.lbRealSize.BackgroundImage = global::VisionBase.Properties.Resources.Full;
            this.lbRealSize.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.lbRealSize.Location = new System.Drawing.Point(1117, 11);
            this.lbRealSize.Name = "lbRealSize";
            this.lbRealSize.Size = new System.Drawing.Size(46, 39);
            this.lbRealSize.TabIndex = 139;
            this.lbRealSize.TabStop = false;
            this.lbRealSize.Click += new System.EventHandler(this.lbRealSize_Click);
            // 
            // lbFitSize
            // 
            this.lbFitSize.BackgroundImage = global::VisionBase.Properties.Resources.fit;
            this.lbFitSize.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.lbFitSize.Location = new System.Drawing.Point(1071, 11);
            this.lbFitSize.Name = "lbFitSize";
            this.lbFitSize.Size = new System.Drawing.Size(46, 39);
            this.lbFitSize.TabIndex = 138;
            this.lbFitSize.TabStop = false;
            this.lbFitSize.Click += new System.EventHandler(this.lbFitSize_Click);
            // 
            // displayMain
            // 
            this.displayMain.BackColor = System.Drawing.Color.Navy;
            this.displayMain.BaseImage = null;
            this.displayMain.CanImageContol = true;
            this.displayMain.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.displayMain.ForeColor = System.Drawing.Color.White;
            this.displayMain.IsPenMode = false;
            this.displayMain.Location = new System.Drawing.Point(11, 52);
            this.displayMain.Margin = new System.Windows.Forms.Padding(4);
            this.displayMain.MaskBrushSize = 10;
            this.displayMain.MiniMapScale = 0.2F;
            this.displayMain.Name = "displayMain";
            this.displayMain.OverlayImage = null;
            this.displayMain.PixelGridMinPixelSize = 100;
            this.displayMain.ShowMenu = false;
            this.displayMain.ShowMiniMap = false;
            this.displayMain.ShowMousePosition = true;
            this.displayMain.Size = new System.Drawing.Size(1372, 566);
            this.displayMain.TabIndex = 53;
            this.displayMain.UseCrossBar = true;
            this.displayMain.UseTrackerControlByKeyBoard = false;
            this.displayMain.ZoomFactor = 0.1F;
            // 
            // cCtrShadowLabel13
            // 
            this.cCtrShadowLabel13.Angle = 0F;
            this.cCtrShadowLabel13.BackColor = System.Drawing.Color.Transparent;
            this.cCtrShadowLabel13.BorderColor = System.Drawing.Color.Empty;
            this.cCtrShadowLabel13.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.cCtrShadowLabel13.DrawGradient = false;
            this.cCtrShadowLabel13.EndColor = System.Drawing.Color.LightSkyBlue;
            this.cCtrShadowLabel13.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cCtrShadowLabel13.ForeColor = System.Drawing.Color.White;
            this.cCtrShadowLabel13.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cCtrShadowLabel13.Location = new System.Drawing.Point(6, 11);
            this.cCtrShadowLabel13.Name = "cCtrShadowLabel13";
            this.cCtrShadowLabel13.ShadowColor = System.Drawing.Color.DimGray;
            this.cCtrShadowLabel13.Size = new System.Drawing.Size(370, 37);
            this.cCtrShadowLabel13.StartColor = System.Drawing.Color.White;
            this.cCtrShadowLabel13.TabIndex = 136;
            this.cCtrShadowLabel13.Text = "2D VISION INSPECTION TEACHING";
            this.cCtrShadowLabel13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cCtrShadowLabel13.XOffset = 1F;
            this.cCtrShadowLabel13.YOffset = 1F;
            // 
            // timerMonitor
            // 
            this.timerMonitor.Enabled = true;
            this.timerMonitor.Interval = 500;
            this.timerMonitor.Tick += new System.EventHandler(this.timerMonitor_Tick);
            // 
            // cFrmRecipeVision
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1414, 886);
            this.Controls.Add(this.pnOffset);
            this.MaximumSize = new System.Drawing.Size(1414, 886);
            this.Name = "cFrmRecipeVision";
            this.VisibleChanged += new System.EventHandler(this.cFrmRecipeFunction_VisibleChanged);
            this.pnOffset.ResumeLayout(false);
            this.tabLineAngle.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.tabModel.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.pnVisionInsp.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.lbLoad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lbSave)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lbLightControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lbGrap)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lbLive)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lbRealSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lbFitSize)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Drv.Control.cCtrDoubleBufferPanel pnOffset;
        private ImageDisplayPlus.cCtrDisplayTrakerAndMask displayMain;
        private System.Windows.Forms.Timer timerMonitor;
        private Drv.Control.cCtrRoundedPanel pnVisionInsp;
        private Drv.Control.cCtrShadowLabel cCtrShadowLabel13;
        private System.Windows.Forms.PictureBox lbLightControl;
        private System.Windows.Forms.PictureBox lbGrap;
        private System.Windows.Forms.PictureBox lbLive;
        private System.Windows.Forms.PictureBox lbRealSize;
        private System.Windows.Forms.PictureBox lbFitSize;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbBoader2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.PictureBox lbLoad;
        private System.Windows.Forms.PictureBox lbSave;
        private Drv.Control.cCtrRoundedTabControl tbVisionSetting;
        private Drv.Control.cCtrRoundedTabPage tabLineAngle;
        private Drv.Control.cCtrRoundedTabPage tabModel;
        private Drv.Control.cCtrRoundedTabPage tabPosition;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lbAngle;
        private Drv.Control.cCtrEffectLabel lbImageLoad;
        private System.Windows.Forms.Label label1;
        private Drv.Control.cCtrEffectLabel lbDetectL;
        private System.Windows.Forms.Panel pnLeftLine;
        private System.Windows.Forms.Panel panel1;
        private Drv.Control.cCtrEffectLabel btnSharedMemory;
        private Drv.Control.cCtrEffectLabel cCtrEffectLabel1;
        private Drv.Control.cCtrEffectLabel btnCropImage;
        private Drv.Control.cCtrEffectLabel cCtrEffectLabel2;
        private System.Windows.Forms.Panel pnModel;
    }
}