namespace VisionBase
{
    partial class cFrmMainScreen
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
            this.timer_MainMonitoring = new System.Windows.Forms.Timer(this.components);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.displayVision = new ImageDisplayPlus.cCtrDisplayTrakerAndMask();
            this.lbBoader1 = new System.Windows.Forms.Label();
            this.lbTriggerByTestImage = new Drv.Control.cCtrEffectLabel();
            this.lbTriggerByGrap = new Drv.Control.cCtrEffectLabel();
            this.pnInsp = new Drv.Control.cCtrRoundedPanel();
            this.lbBoader2 = new System.Windows.Forms.Label();
            this.lb3DEndNumber = new Drv.Control.cCtrShadowLabel(this.components);
            this.lb3DStartNumber = new Drv.Control.cCtrShadowLabel(this.components);
            this.lb3DStep = new Drv.Control.cCtrShadowLabel(this.components);
            this.cCtrShadowLabel3 = new Drv.Control.cCtrShadowLabel(this.components);
            this.cCtrShadowLabel2 = new Drv.Control.cCtrShadowLabel(this.components);
            this.cCtrShadowLabel1 = new Drv.Control.cCtrShadowLabel(this.components);
            this.btnRecipe = new Drv.Control.cCtrShadowLabel(this.components);
            this.button1 = new System.Windows.Forms.Button();
            this.pnInsp.SuspendLayout();
            this.SuspendLayout();
            // 
            // timer_MainMonitoring
            // 
            this.timer_MainMonitoring.Enabled = true;
            this.timer_MainMonitoring.Interval = 500;
            this.timer_MainMonitoring.Tick += new System.EventHandler(this.timer_MainMonitoring_Tick);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.UpdateTimer_Tick);
            // 
            // displayVision
            // 
            this.displayVision.BackColor = System.Drawing.Color.Navy;
            this.displayVision.BaseImage = null;
            this.displayVision.CanImageContol = true;
            this.displayVision.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.displayVision.ForeColor = System.Drawing.Color.White;
            this.displayVision.IsPenMode = false;
            this.displayVision.Location = new System.Drawing.Point(34, 52);
            this.displayVision.Margin = new System.Windows.Forms.Padding(4);
            this.displayVision.MaskBrushSize = 10;
            this.displayVision.MiniMapScale = 0.2F;
            this.displayVision.Name = "displayVision";
            this.displayVision.OverlayImage = null;
            this.displayVision.ShowMenu = true;
            this.displayVision.ShowMiniMap = false;
            this.displayVision.ShowMousePosition = true;
            this.displayVision.Size = new System.Drawing.Size(852, 509);
            this.displayVision.TabIndex = 113;
            this.displayVision.UseCrossBar = false;
            this.displayVision.UseTrackerControlByKeyBoard = false;
            this.displayVision.ZoomFactor = 0.1F;
            // 
            // lbBoader1
            // 
            this.lbBoader1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(55)))), ((int)(((byte)(76)))));
            this.lbBoader1.Font = new System.Drawing.Font("Calibri", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lbBoader1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbBoader1.Location = new System.Drawing.Point(481, 572);
            this.lbBoader1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbBoader1.Name = "lbBoader1";
            this.lbBoader1.Size = new System.Drawing.Size(2, 100);
            this.lbBoader1.TabIndex = 116;
            this.lbBoader1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbTriggerByTestImage
            // 
            this.lbTriggerByTestImage.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.lbTriggerByTestImage.DirectionVertical = false;
            this.lbTriggerByTestImage.EndGradientColor = System.Drawing.Color.LightGray;
            this.lbTriggerByTestImage.Font = new System.Drawing.Font("Malgun Gothic", 8.25F);
            this.lbTriggerByTestImage.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.lbTriggerByTestImage.IsButtonStyle = false;
            this.lbTriggerByTestImage.IsNormalClose = false;
            this.lbTriggerByTestImage.Location = new System.Drawing.Point(1597, 869);
            this.lbTriggerByTestImage.Name = "lbTriggerByTestImage";
            this.lbTriggerByTestImage.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lbTriggerByTestImage.Size = new System.Drawing.Size(140, 27);
            this.lbTriggerByTestImage.StartGradientColor = System.Drawing.Color.White;
            this.lbTriggerByTestImage.TabIndex = 118;
            this.lbTriggerByTestImage.Text = "TEST By Test Image";
            this.lbTriggerByTestImage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbTriggerByTestImage.Click += new System.EventHandler(this.lbTrigger_Click);
            // 
            // lbTriggerByGrap
            // 
            this.lbTriggerByGrap.BorderStyle = System.Windows.Forms.Border3DStyle.RaisedOuter;
            this.lbTriggerByGrap.DirectionVertical = false;
            this.lbTriggerByGrap.EndGradientColor = System.Drawing.Color.LightGray;
            this.lbTriggerByGrap.Font = new System.Drawing.Font("Malgun Gothic", 8.25F);
            this.lbTriggerByGrap.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.lbTriggerByGrap.IsButtonStyle = false;
            this.lbTriggerByGrap.IsNormalClose = false;
            this.lbTriggerByGrap.Location = new System.Drawing.Point(1743, 869);
            this.lbTriggerByGrap.Name = "lbTriggerByGrap";
            this.lbTriggerByGrap.ShapeStyle = Drv.Control.eShapeStyle.Rectangle;
            this.lbTriggerByGrap.Size = new System.Drawing.Size(140, 27);
            this.lbTriggerByGrap.StartGradientColor = System.Drawing.Color.White;
            this.lbTriggerByGrap.TabIndex = 134;
            this.lbTriggerByGrap.Text = "TEST By Grap";
            this.lbTriggerByGrap.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbTriggerByGrap.Click += new System.EventHandler(this.LbTriggerByGrap_Click);
            // 
            // pnInsp
            // 
            this.pnInsp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(29)))), ((int)(((byte)(46)))));
            this.pnInsp.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(55)))), ((int)(((byte)(76)))));
            this.pnInsp.BorderWidth = 2;
            this.pnInsp.Controls.Add(this.lbBoader2);
            this.pnInsp.Controls.Add(this.lb3DEndNumber);
            this.pnInsp.Controls.Add(this.lb3DStartNumber);
            this.pnInsp.Controls.Add(this.lb3DStep);
            this.pnInsp.Controls.Add(this.cCtrShadowLabel3);
            this.pnInsp.Controls.Add(this.cCtrShadowLabel2);
            this.pnInsp.Controls.Add(this.cCtrShadowLabel1);
            this.pnInsp.Controls.Add(this.btnRecipe);
            this.pnInsp.Controls.Add(this.displayVision);
            this.pnInsp.Controls.Add(this.lbBoader1);
            this.pnInsp.CornerRadius = 15;
            this.pnInsp.Location = new System.Drawing.Point(28, 25);
            this.pnInsp.Name = "pnInsp";
            this.pnInsp.Size = new System.Drawing.Size(920, 686);
            this.pnInsp.TabIndex = 135;
            // 
            // lbBoader2
            // 
            this.lbBoader2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(55)))), ((int)(((byte)(76)))));
            this.lbBoader2.Font = new System.Drawing.Font("Calibri", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lbBoader2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbBoader2.Location = new System.Drawing.Point(684, 572);
            this.lbBoader2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbBoader2.Name = "lbBoader2";
            this.lbBoader2.Size = new System.Drawing.Size(2, 100);
            this.lbBoader2.TabIndex = 136;
            this.lbBoader2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb3DEndNumber
            // 
            this.lb3DEndNumber.Angle = 0F;
            this.lb3DEndNumber.BackColor = System.Drawing.Color.Transparent;
            this.lb3DEndNumber.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.lb3DEndNumber.DrawGradient = false;
            this.lb3DEndNumber.DrawShadow = false;
            this.lb3DEndNumber.EndColor = System.Drawing.Color.LightSkyBlue;
            this.lb3DEndNumber.Font = new System.Drawing.Font("Malgun Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb3DEndNumber.ForeColor = System.Drawing.Color.Snow;
            this.lb3DEndNumber.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb3DEndNumber.Location = new System.Drawing.Point(685, 613);
            this.lb3DEndNumber.Name = "lb3DEndNumber";
            this.lb3DEndNumber.ShadowColor = System.Drawing.Color.DimGray;
            this.lb3DEndNumber.Size = new System.Drawing.Size(200, 37);
            this.lb3DEndNumber.StartColor = System.Drawing.Color.White;
            this.lb3DEndNumber.TabIndex = 140;
            this.lb3DEndNumber.Text = "0";
            this.lb3DEndNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb3DEndNumber.XOffset = 0F;
            this.lb3DEndNumber.YOffset = 0F;
            // 
            // lb3DStartNumber
            // 
            this.lb3DStartNumber.Angle = 0F;
            this.lb3DStartNumber.BackColor = System.Drawing.Color.Transparent;
            this.lb3DStartNumber.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.lb3DStartNumber.DrawGradient = false;
            this.lb3DStartNumber.DrawShadow = false;
            this.lb3DStartNumber.EndColor = System.Drawing.Color.LightSkyBlue;
            this.lb3DStartNumber.Font = new System.Drawing.Font("Malgun Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb3DStartNumber.ForeColor = System.Drawing.Color.Snow;
            this.lb3DStartNumber.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb3DStartNumber.Location = new System.Drawing.Point(485, 613);
            this.lb3DStartNumber.Name = "lb3DStartNumber";
            this.lb3DStartNumber.ShadowColor = System.Drawing.Color.DimGray;
            this.lb3DStartNumber.Size = new System.Drawing.Size(200, 37);
            this.lb3DStartNumber.StartColor = System.Drawing.Color.White;
            this.lb3DStartNumber.TabIndex = 139;
            this.lb3DStartNumber.Text = "0";
            this.lb3DStartNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lb3DStartNumber.XOffset = 0F;
            this.lb3DStartNumber.YOffset = 0F;
            // 
            // lb3DStep
            // 
            this.lb3DStep.Angle = 0F;
            this.lb3DStep.BackColor = System.Drawing.Color.Transparent;
            this.lb3DStep.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.lb3DStep.DrawGradient = false;
            this.lb3DStep.DrawShadow = false;
            this.lb3DStep.EndColor = System.Drawing.Color.LightSkyBlue;
            this.lb3DStep.Font = new System.Drawing.Font("Malgun Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb3DStep.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.lb3DStep.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb3DStep.Location = new System.Drawing.Point(33, 613);
            this.lb3DStep.Name = "lb3DStep";
            this.lb3DStep.Padding = new System.Windows.Forms.Padding(1, 0, 0, 0);
            this.lb3DStep.ShadowColor = System.Drawing.Color.DimGray;
            this.lb3DStep.Size = new System.Drawing.Size(448, 37);
            this.lb3DStep.StartColor = System.Drawing.Color.White;
            this.lb3DStep.TabIndex = 138;
            this.lb3DStep.Text = "READY";
            this.lb3DStep.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lb3DStep.XOffset = 0F;
            this.lb3DStep.YOffset = 0F;
            // 
            // cCtrShadowLabel3
            // 
            this.cCtrShadowLabel3.Angle = 0F;
            this.cCtrShadowLabel3.BackColor = System.Drawing.Color.Transparent;
            this.cCtrShadowLabel3.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.cCtrShadowLabel3.DrawGradient = false;
            this.cCtrShadowLabel3.DrawShadow = false;
            this.cCtrShadowLabel3.EndColor = System.Drawing.Color.LightSkyBlue;
            this.cCtrShadowLabel3.Font = new System.Drawing.Font("Malgun Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cCtrShadowLabel3.ForeColor = System.Drawing.Color.White;
            this.cCtrShadowLabel3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cCtrShadowLabel3.Location = new System.Drawing.Point(685, 572);
            this.cCtrShadowLabel3.Name = "cCtrShadowLabel3";
            this.cCtrShadowLabel3.ShadowColor = System.Drawing.Color.DimGray;
            this.cCtrShadowLabel3.Size = new System.Drawing.Size(200, 37);
            this.cCtrShadowLabel3.StartColor = System.Drawing.Color.White;
            this.cCtrShadowLabel3.TabIndex = 139;
            this.cCtrShadowLabel3.Text = "END NO.";
            this.cCtrShadowLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cCtrShadowLabel3.XOffset = 0F;
            this.cCtrShadowLabel3.YOffset = 0F;
            // 
            // cCtrShadowLabel2
            // 
            this.cCtrShadowLabel2.Angle = 0F;
            this.cCtrShadowLabel2.BackColor = System.Drawing.Color.Transparent;
            this.cCtrShadowLabel2.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.cCtrShadowLabel2.DrawGradient = false;
            this.cCtrShadowLabel2.DrawShadow = false;
            this.cCtrShadowLabel2.EndColor = System.Drawing.Color.LightSkyBlue;
            this.cCtrShadowLabel2.Font = new System.Drawing.Font("Malgun Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cCtrShadowLabel2.ForeColor = System.Drawing.Color.White;
            this.cCtrShadowLabel2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cCtrShadowLabel2.Location = new System.Drawing.Point(485, 572);
            this.cCtrShadowLabel2.Name = "cCtrShadowLabel2";
            this.cCtrShadowLabel2.ShadowColor = System.Drawing.Color.DimGray;
            this.cCtrShadowLabel2.Size = new System.Drawing.Size(200, 37);
            this.cCtrShadowLabel2.StartColor = System.Drawing.Color.White;
            this.cCtrShadowLabel2.TabIndex = 138;
            this.cCtrShadowLabel2.Text = "START NO,";
            this.cCtrShadowLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cCtrShadowLabel2.XOffset = 0F;
            this.cCtrShadowLabel2.YOffset = 0F;
            // 
            // cCtrShadowLabel1
            // 
            this.cCtrShadowLabel1.Angle = 0F;
            this.cCtrShadowLabel1.BackColor = System.Drawing.Color.Transparent;
            this.cCtrShadowLabel1.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.cCtrShadowLabel1.DrawGradient = false;
            this.cCtrShadowLabel1.DrawShadow = false;
            this.cCtrShadowLabel1.EndColor = System.Drawing.Color.LightSkyBlue;
            this.cCtrShadowLabel1.Font = new System.Drawing.Font("Malgun Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cCtrShadowLabel1.ForeColor = System.Drawing.Color.White;
            this.cCtrShadowLabel1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cCtrShadowLabel1.Location = new System.Drawing.Point(33, 572);
            this.cCtrShadowLabel1.Name = "cCtrShadowLabel1";
            this.cCtrShadowLabel1.Padding = new System.Windows.Forms.Padding(1, 0, 0, 0);
            this.cCtrShadowLabel1.ShadowColor = System.Drawing.Color.DimGray;
            this.cCtrShadowLabel1.Size = new System.Drawing.Size(448, 37);
            this.cCtrShadowLabel1.StartColor = System.Drawing.Color.White;
            this.cCtrShadowLabel1.TabIndex = 137;
            this.cCtrShadowLabel1.Text = "SEQUENCE";
            this.cCtrShadowLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cCtrShadowLabel1.XOffset = 0F;
            this.cCtrShadowLabel1.YOffset = 0F;
            // 
            // btnRecipe
            // 
            this.btnRecipe.Angle = 0F;
            this.btnRecipe.BackColor = System.Drawing.Color.Transparent;
            this.btnRecipe.ClickEventType = Drv.Control.cCtrShadowLabel.eClickEventType.None;
            this.btnRecipe.DrawGradient = false;
            this.btnRecipe.EndColor = System.Drawing.Color.LightSkyBlue;
            this.btnRecipe.Font = new System.Drawing.Font("Malgun Gothic", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnRecipe.ForeColor = System.Drawing.Color.White;
            this.btnRecipe.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRecipe.Location = new System.Drawing.Point(28, 11);
            this.btnRecipe.Name = "btnRecipe";
            this.btnRecipe.ShadowColor = System.Drawing.Color.DimGray;
            this.btnRecipe.Size = new System.Drawing.Size(200, 37);
            this.btnRecipe.StartColor = System.Drawing.Color.White;
            this.btnRecipe.TabIndex = 136;
            this.btnRecipe.Text = "INSPECTION";
            this.btnRecipe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRecipe.XOffset = 1F;
            this.btnRecipe.YOffset = 1F;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(378, 799);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 136;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // cFrmMainScreen
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(22)))), ((int)(((byte)(35)))));
            this.ClientSize = new System.Drawing.Size(1914, 906);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lbTriggerByGrap);
            this.Controls.Add(this.lbTriggerByTestImage);
            this.Controls.Add(this.pnInsp);
            this.MaximumSize = new System.Drawing.Size(1914, 906);
            this.MinimumSize = new System.Drawing.Size(1705, 906);
            this.Name = "cFrmMainScreen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmMainScreen_Load);
            this.VisibleChanged += new System.EventHandler(this.cFrmMainScreen_VisibleChanged);
            this.pnInsp.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer timer_MainMonitoring;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Timer timer1;
        private ImageDisplayPlus.cCtrDisplayTrakerAndMask displayVision;
        private System.Windows.Forms.Label lbBoader1;
        private Drv.Control.cCtrEffectLabel lbTriggerByTestImage;
        private Drv.Control.cCtrEffectLabel lbTriggerByGrap;
        private Drv.Control.cCtrRoundedPanel pnInsp;
        private Drv.Control.cCtrShadowLabel btnRecipe;
        private Drv.Control.cCtrShadowLabel cCtrShadowLabel1;
        private System.Windows.Forms.Label lbBoader2;
        private Drv.Control.cCtrShadowLabel cCtrShadowLabel3;
        private Drv.Control.cCtrShadowLabel cCtrShadowLabel2;
        private Drv.Control.cCtrShadowLabel lb3DEndNumber;
        private Drv.Control.cCtrShadowLabel lb3DStartNumber;
        private Drv.Control.cCtrShadowLabel lb3DStep;
        private System.Windows.Forms.Button button1;
    }
}