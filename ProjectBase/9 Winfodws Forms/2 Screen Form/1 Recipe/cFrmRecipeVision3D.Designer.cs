namespace VisionBase
{
    partial class cFrmRecipeVision3D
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
            this.lbLightControl = new Drv.Control.cCtrEffectLabel();
            this.tbVisionSetting = new System.Windows.Forms.TabControl();
            this.tabLineAngle = new System.Windows.Forms.TabPage();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lbAngle = new System.Windows.Forms.Label();
            this.lbImageLoad = new Drv.Control.cCtrEffectLabel();
            this.label1 = new System.Windows.Forms.Label();
            this.lbDetectL = new Drv.Control.cCtrEffectLabel();
            this.pnLeftLine = new System.Windows.Forms.Panel();
            this.tabModel = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnSharedMemory = new Drv.Control.cCtrEffectLabel();
            this.cCtrEffectLabel1 = new Drv.Control.cCtrEffectLabel();
            this.btnCropImage = new Drv.Control.cCtrEffectLabel();
            this.cCtrEffectLabel2 = new Drv.Control.cCtrEffectLabel();
            this.pnModel = new System.Windows.Forms.Panel();
            this.tabPosition = new System.Windows.Forms.TabPage();
            this.listView1 = new System.Windows.Forms.ListView();
            this.ID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.X = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Y = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lbRemovePosition = new Drv.Control.cCtrEffectLabel();
            this.label2 = new System.Windows.Forms.Label();
            this.lbAddPosition = new Drv.Control.cCtrEffectLabel();
            this.lbRealSize = new Drv.Control.cCtrEffectLabel();
            this.displayMain = new ImageDisplayPlus.cCtrDisplayTrakerAndMask();
            this.lbFitSize = new Drv.Control.cCtrEffectLabel();
            this.lbGrap = new Drv.Control.cCtrEffectLabel();
            this.lbLoad = new Drv.Control.cCtrEffectLabel();
            this.lbLive = new Drv.Control.cCtrEffectLabel();
            this.lbSave = new Drv.Control.cCtrEffectLabel();
            this.timerMonitor = new System.Windows.Forms.Timer(this.components);
            this.pnOffset.SuspendLayout();
            this.tbVisionSetting.SuspendLayout();
            this.tabLineAngle.SuspendLayout();
            this.panel3.SuspendLayout();
            this.tabModel.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tabPosition.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnOffset
            // 
            this.pnOffset.BackColor = System.Drawing.Color.Transparent;
            this.pnOffset.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnOffset.Controls.Add(this.lbLightControl);
            this.pnOffset.Controls.Add(this.tbVisionSetting);
            this.pnOffset.Controls.Add(this.lbRealSize);
            this.pnOffset.Controls.Add(this.displayMain);
            this.pnOffset.Controls.Add(this.lbFitSize);
            this.pnOffset.Controls.Add(this.lbGrap);
            this.pnOffset.Controls.Add(this.lbLoad);
            this.pnOffset.Controls.Add(this.lbLive);
            this.pnOffset.Controls.Add(this.lbSave);
            this.pnOffset.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnOffset.Location = new System.Drawing.Point(10, 10);
            this.pnOffset.Name = "pnOffset";
            this.pnOffset.Size = new System.Drawing.Size(1394, 866);
            this.pnOffset.TabIndex = 0;
            // 
            // lbLightControl
            // 
            this.lbLightControl.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.lbLightControl.DirectionVertical = false;
            this.lbLightControl.EndGradientColor = System.Drawing.Color.LightGray;
            this.lbLightControl.Font = new System.Drawing.Font("맑은 고딕", 8.25F);
            this.lbLightControl.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.lbLightControl.IsButtonStyle = false;
            this.lbLightControl.IsNormalClose = false;
            this.lbLightControl.Location = new System.Drawing.Point(563, 617);
            this.lbLightControl.Name = "lbLightControl";
            this.lbLightControl.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lbLightControl.Size = new System.Drawing.Size(140, 27);
            this.lbLightControl.StartGradientColor = System.Drawing.Color.White;
            this.lbLightControl.TabIndex = 73;
            this.lbLightControl.Text = "LIGHT CONTROL";
            this.lbLightControl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbLightControl.Click += new System.EventHandler(this.lbLightControl_Click);
            // 
            // tbVisionSetting
            // 
            this.tbVisionSetting.Alignment = System.Windows.Forms.TabAlignment.Bottom;
            this.tbVisionSetting.Controls.Add(this.tabLineAngle);
            this.tbVisionSetting.Controls.Add(this.tabModel);
            this.tbVisionSetting.Controls.Add(this.tabPosition);
            this.tbVisionSetting.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tbVisionSetting.ItemSize = new System.Drawing.Size(64, 30);
            this.tbVisionSetting.Location = new System.Drawing.Point(0, 648);
            this.tbVisionSetting.Name = "tbVisionSetting";
            this.tbVisionSetting.SelectedIndex = 0;
            this.tbVisionSetting.Size = new System.Drawing.Size(1392, 216);
            this.tbVisionSetting.TabIndex = 74;
            this.tbVisionSetting.SelectedIndexChanged += new System.EventHandler(this.tbVisionSetting_SelectedIndexChanged);
            // 
            // tabLineAngle
            // 
            this.tabLineAngle.Controls.Add(this.panel3);
            this.tabLineAngle.Controls.Add(this.pnLeftLine);
            this.tabLineAngle.Location = new System.Drawing.Point(4, 4);
            this.tabLineAngle.Name = "tabLineAngle";
            this.tabLineAngle.Padding = new System.Windows.Forms.Padding(3);
            this.tabLineAngle.Size = new System.Drawing.Size(1384, 178);
            this.tabLineAngle.TabIndex = 1;
            this.tabLineAngle.Text = "1. ANGLE";
            this.tabLineAngle.UseVisualStyleBackColor = true;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.SystemColors.Control;
            this.panel3.Controls.Add(this.lbAngle);
            this.panel3.Controls.Add(this.lbImageLoad);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.lbDetectL);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(1148, 3);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(233, 172);
            this.panel3.TabIndex = 1;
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
            this.lbDetectL.Click += new System.EventHandler(this.lbDetectL_Click);
            // 
            // pnLeftLine
            // 
            this.pnLeftLine.BackColor = System.Drawing.SystemColors.Control;
            this.pnLeftLine.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnLeftLine.Location = new System.Drawing.Point(3, 3);
            this.pnLeftLine.Name = "pnLeftLine";
            this.pnLeftLine.Size = new System.Drawing.Size(1145, 172);
            this.pnLeftLine.TabIndex = 0;
            // 
            // tabModel
            // 
            this.tabModel.Controls.Add(this.panel1);
            this.tabModel.Controls.Add(this.pnModel);
            this.tabModel.ForeColor = System.Drawing.Color.DimGray;
            this.tabModel.Location = new System.Drawing.Point(4, 4);
            this.tabModel.Name = "tabModel";
            this.tabModel.Size = new System.Drawing.Size(1384, 178);
            this.tabModel.TabIndex = 2;
            this.tabModel.Text = "2. MODEL ORIGIN ";
            this.tabModel.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Control;
            this.panel1.Controls.Add(this.btnSharedMemory);
            this.panel1.Controls.Add(this.cCtrEffectLabel1);
            this.panel1.Controls.Add(this.btnCropImage);
            this.panel1.Controls.Add(this.cCtrEffectLabel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.ForeColor = System.Drawing.Color.Black;
            this.panel1.Location = new System.Drawing.Point(1145, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(239, 178);
            this.panel1.TabIndex = 2;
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
            this.btnSharedMemory.Location = new System.Drawing.Point(6, 53);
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
            this.cCtrEffectLabel1.Location = new System.Drawing.Point(-281, 60);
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
            this.btnCropImage.Location = new System.Drawing.Point(6, 8);
            this.btnCropImage.Name = "btnCropImage";
            this.btnCropImage.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.btnCropImage.Size = new System.Drawing.Size(230, 32);
            this.btnCropImage.StartGradientColor = System.Drawing.Color.White;
            this.btnCropImage.TabIndex = 76;
            this.btnCropImage.Text = "CROP IMAGE";
            this.btnCropImage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCropImage.Click += new System.EventHandler(this.BtnCropImage_Click);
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
            this.cCtrEffectLabel2.Location = new System.Drawing.Point(-281, 15);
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
            this.pnModel.BackColor = System.Drawing.SystemColors.Control;
            this.pnModel.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnModel.ForeColor = System.Drawing.Color.Black;
            this.pnModel.Location = new System.Drawing.Point(0, 0);
            this.pnModel.Name = "pnModel";
            this.pnModel.Size = new System.Drawing.Size(1145, 178);
            this.pnModel.TabIndex = 1;
            // 
            // tabPosition
            // 
            this.tabPosition.Controls.Add(this.listView1);
            this.tabPosition.Controls.Add(this.lbRemovePosition);
            this.tabPosition.Controls.Add(this.label2);
            this.tabPosition.Controls.Add(this.lbAddPosition);
            this.tabPosition.Location = new System.Drawing.Point(4, 4);
            this.tabPosition.Name = "tabPosition";
            this.tabPosition.Size = new System.Drawing.Size(1384, 178);
            this.tabPosition.TabIndex = 3;
            this.tabPosition.Text = "3. POSITION CORRECTION";
            this.tabPosition.UseVisualStyleBackColor = true;
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ID,
            this.X,
            this.Y});
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(277, 26);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(364, 131);
            this.listView1.TabIndex = 122;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // ID
            // 
            this.ID.Text = "ID";
            // 
            // X
            // 
            this.X.Text = "X";
            // 
            // Y
            // 
            this.Y.Text = "Y";
            // 
            // lbRemovePosition
            // 
            this.lbRemovePosition.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbRemovePosition.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.lbRemovePosition.DirectionVertical = false;
            this.lbRemovePosition.EndGradientColor = System.Drawing.Color.LightGray;
            this.lbRemovePosition.Font = new System.Drawing.Font("맑은 고딕", 8.25F);
            this.lbRemovePosition.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.lbRemovePosition.IsButtonStyle = false;
            this.lbRemovePosition.IsNormalClose = false;
            this.lbRemovePosition.Location = new System.Drawing.Point(30, 91);
            this.lbRemovePosition.Name = "lbRemovePosition";
            this.lbRemovePosition.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lbRemovePosition.Size = new System.Drawing.Size(201, 32);
            this.lbRemovePosition.StartGradientColor = System.Drawing.Color.White;
            this.lbRemovePosition.TabIndex = 121;
            this.lbRemovePosition.Text = "REMOVE";
            this.lbRemovePosition.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbRemovePosition.Click += new System.EventHandler(this.lbRemovePosition_Click);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 8.25F);
            this.label2.Location = new System.Drawing.Point(30, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 31);
            this.label2.TabIndex = 120;
            this.label2.Text = "Position";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbAddPosition
            // 
            this.lbAddPosition.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbAddPosition.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.lbAddPosition.DirectionVertical = false;
            this.lbAddPosition.EndGradientColor = System.Drawing.Color.LightGray;
            this.lbAddPosition.Font = new System.Drawing.Font("맑은 고딕", 8.25F);
            this.lbAddPosition.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.lbAddPosition.IsButtonStyle = false;
            this.lbAddPosition.IsNormalClose = false;
            this.lbAddPosition.Location = new System.Drawing.Point(30, 44);
            this.lbAddPosition.Name = "lbAddPosition";
            this.lbAddPosition.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lbAddPosition.Size = new System.Drawing.Size(201, 32);
            this.lbAddPosition.StartGradientColor = System.Drawing.Color.White;
            this.lbAddPosition.TabIndex = 76;
            this.lbAddPosition.Text = "ADD";
            this.lbAddPosition.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbAddPosition.Click += new System.EventHandler(this.lbAddPosition_Click);
            // 
            // lbRealSize
            // 
            this.lbRealSize.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.lbRealSize.DirectionVertical = false;
            this.lbRealSize.EndGradientColor = System.Drawing.Color.LightGray;
            this.lbRealSize.Font = new System.Drawing.Font("맑은 고딕", 8.25F);
            this.lbRealSize.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.lbRealSize.IsButtonStyle = false;
            this.lbRealSize.IsNormalClose = false;
            this.lbRealSize.Location = new System.Drawing.Point(143, 617);
            this.lbRealSize.Name = "lbRealSize";
            this.lbRealSize.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lbRealSize.Size = new System.Drawing.Size(140, 27);
            this.lbRealSize.StartGradientColor = System.Drawing.Color.White;
            this.lbRealSize.TabIndex = 76;
            this.lbRealSize.Text = "REAL SIZE";
            this.lbRealSize.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbRealSize.Click += new System.EventHandler(this.lbRealSize_Click);
            // 
            // displayMain
            // 
            this.displayMain.BackColor = System.Drawing.Color.Navy;
            this.displayMain.BaseImage = null;
            this.displayMain.CanImageContol = true;
            this.displayMain.Dock = System.Windows.Forms.DockStyle.Top;
            this.displayMain.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.displayMain.ForeColor = System.Drawing.Color.White;
            this.displayMain.IsPenMode = false;
            this.displayMain.Location = new System.Drawing.Point(0, 0);
            this.displayMain.Margin = new System.Windows.Forms.Padding(4);
            this.displayMain.MaskBrushSize = 10;
            this.displayMain.MiniMapScale = 0.2F;
            this.displayMain.Name = "displayMain";
            this.displayMain.OverlayImage = null;
            this.displayMain.ShowMenu = false;
            this.displayMain.ShowMiniMap = false;
            this.displayMain.ShowMousePosition = true;
            this.displayMain.Size = new System.Drawing.Size(1392, 610);
            this.displayMain.TabIndex = 53;
            this.displayMain.UseCrossBar = true;
            this.displayMain.UseTrackerControlByKeyBoard = false;
            this.displayMain.ZoomFactor = 0.1F;
            // 
            // lbFitSize
            // 
            this.lbFitSize.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.lbFitSize.DirectionVertical = false;
            this.lbFitSize.EndGradientColor = System.Drawing.Color.LightGray;
            this.lbFitSize.Font = new System.Drawing.Font("맑은 고딕", 8.25F);
            this.lbFitSize.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.lbFitSize.IsButtonStyle = false;
            this.lbFitSize.IsNormalClose = false;
            this.lbFitSize.Location = new System.Drawing.Point(3, 617);
            this.lbFitSize.Name = "lbFitSize";
            this.lbFitSize.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lbFitSize.Size = new System.Drawing.Size(140, 27);
            this.lbFitSize.StartGradientColor = System.Drawing.Color.White;
            this.lbFitSize.TabIndex = 75;
            this.lbFitSize.Text = "FIT SIZE";
            this.lbFitSize.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbFitSize.Click += new System.EventHandler(this.lbFitSize_Click);
            // 
            // lbGrap
            // 
            this.lbGrap.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.lbGrap.DirectionVertical = false;
            this.lbGrap.EndGradientColor = System.Drawing.Color.LightGray;
            this.lbGrap.Font = new System.Drawing.Font("맑은 고딕", 8.25F);
            this.lbGrap.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.lbGrap.IsButtonStyle = false;
            this.lbGrap.IsNormalClose = false;
            this.lbGrap.Location = new System.Drawing.Point(423, 617);
            this.lbGrap.Name = "lbGrap";
            this.lbGrap.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lbGrap.Size = new System.Drawing.Size(140, 27);
            this.lbGrap.StartGradientColor = System.Drawing.Color.White;
            this.lbGrap.TabIndex = 4;
            this.lbGrap.Text = "GRAP";
            this.lbGrap.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbGrap.Click += new System.EventHandler(this.lbGrap_Click);
            // 
            // lbLoad
            // 
            this.lbLoad.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.lbLoad.DirectionVertical = false;
            this.lbLoad.EndGradientColor = System.Drawing.Color.DodgerBlue;
            this.lbLoad.Font = new System.Drawing.Font("맑은 고딕", 8.25F);
            this.lbLoad.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.lbLoad.IsButtonStyle = false;
            this.lbLoad.IsNormalClose = false;
            this.lbLoad.Location = new System.Drawing.Point(1248, 617);
            this.lbLoad.Name = "lbLoad";
            this.lbLoad.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lbLoad.Size = new System.Drawing.Size(140, 27);
            this.lbLoad.StartGradientColor = System.Drawing.Color.DodgerBlue;
            this.lbLoad.TabIndex = 62;
            this.lbLoad.Text = "RELOAD";
            this.lbLoad.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbLoad.Click += new System.EventHandler(this.lbLoad_Click);
            // 
            // lbLive
            // 
            this.lbLive.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.lbLive.DirectionVertical = false;
            this.lbLive.EndGradientColor = System.Drawing.Color.LightGray;
            this.lbLive.Font = new System.Drawing.Font("맑은 고딕", 8.25F);
            this.lbLive.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.lbLive.IsButtonStyle = false;
            this.lbLive.IsNormalClose = false;
            this.lbLive.Location = new System.Drawing.Point(283, 617);
            this.lbLive.Name = "lbLive";
            this.lbLive.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lbLive.Size = new System.Drawing.Size(140, 27);
            this.lbLive.StartGradientColor = System.Drawing.Color.White;
            this.lbLive.TabIndex = 4;
            this.lbLive.Text = "LIVE";
            this.lbLive.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbLive.Click += new System.EventHandler(this.lbLive_Click);
            // 
            // lbSave
            // 
            this.lbSave.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.lbSave.DirectionVertical = false;
            this.lbSave.EndGradientColor = System.Drawing.Color.Green;
            this.lbSave.Font = new System.Drawing.Font("맑은 고딕", 8.25F);
            this.lbSave.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.lbSave.IsButtonStyle = false;
            this.lbSave.IsNormalClose = false;
            this.lbSave.Location = new System.Drawing.Point(1102, 617);
            this.lbSave.Name = "lbSave";
            this.lbSave.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lbSave.Size = new System.Drawing.Size(140, 27);
            this.lbSave.StartGradientColor = System.Drawing.Color.ForestGreen;
            this.lbSave.TabIndex = 56;
            this.lbSave.Text = "SAVE";
            this.lbSave.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbSave.Click += new System.EventHandler(this.lbSave_Click);
            // 
            // timerMonitor
            // 
            this.timerMonitor.Enabled = true;
            this.timerMonitor.Interval = 500;
            this.timerMonitor.Tick += new System.EventHandler(this.timerMonitor_Tick);
            // 
            // cFrmRecipeVision3D
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1414, 886);
            this.Controls.Add(this.pnOffset);
            this.MaximumSize = new System.Drawing.Size(1414, 886);
            this.Name = "cFrmRecipeVision3D";
            this.VisibleChanged += new System.EventHandler(this.cFrmRecipeFunction_VisibleChanged);
            this.pnOffset.ResumeLayout(false);
            this.tbVisionSetting.ResumeLayout(false);
            this.tabLineAngle.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.tabModel.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.tabPosition.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Drv.Control.cCtrDoubleBufferPanel pnOffset;
        private Drv.Control.cCtrEffectLabel lbGrap;
        private ImageDisplayPlus.cCtrDisplayTrakerAndMask displayMain;
        private System.Windows.Forms.Timer timerMonitor;
        private Drv.Control.cCtrEffectLabel lbSave;
        private System.Windows.Forms.TabControl tbVisionSetting;
        private System.Windows.Forms.TabPage tabLineAngle;
        private Drv.Control.cCtrEffectLabel lbLive;
        private System.Windows.Forms.TabPage tabModel;
        private Drv.Control.cCtrEffectLabel lbLoad;
        private Drv.Control.cCtrEffectLabel lbRealSize;
        private Drv.Control.cCtrEffectLabel lbFitSize;
        private Drv.Control.cCtrEffectLabel lbLightControl;
        private System.Windows.Forms.TabPage tabPosition;
        private Drv.Control.cCtrEffectLabel lbDetectL;
        private System.Windows.Forms.Panel pnLeftLine;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label1;
        private Drv.Control.cCtrEffectLabel lbImageLoad;
        private System.Windows.Forms.Label lbAngle;
        private Drv.Control.cCtrEffectLabel lbRemovePosition;
        private System.Windows.Forms.Label label2;
        private Drv.Control.cCtrEffectLabel lbAddPosition;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader ID;
        private System.Windows.Forms.ColumnHeader X;
        private System.Windows.Forms.ColumnHeader Y;
        private System.Windows.Forms.Panel pnModel;
        private Drv.Control.cCtrEffectLabel btnCropImage;
        private Drv.Control.cCtrEffectLabel btnSharedMemory;
        private System.Windows.Forms.Panel panel1;
        private Drv.Control.cCtrEffectLabel cCtrEffectLabel1;
        private Drv.Control.cCtrEffectLabel cCtrEffectLabel2;
    }
}