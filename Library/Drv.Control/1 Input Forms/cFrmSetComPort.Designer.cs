
namespace Drv.Control.Input
{
    partial class cFrmSetComPort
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
            this.ctrParamStopBits = new Drv.Control.cCtrUserSetParameter();
            this.ctrParamParity = new Drv.Control.cCtrUserSetParameter();
            this.ctrParamDatabits = new Drv.Control.cCtrUserSetParameter();
            this.ctrParamBaudrate = new Drv.Control.cCtrUserSetParameter();
            this.ctrParamComPort = new Drv.Control.cCtrUserSetParameter();
            this.pnUserArea.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnUserArea
            // 
            this.pnUserArea.Controls.Add(this.ctrParamStopBits);
            this.pnUserArea.Controls.Add(this.ctrParamParity);
            this.pnUserArea.Controls.Add(this.ctrParamDatabits);
            this.pnUserArea.Controls.Add(this.ctrParamBaudrate);
            this.pnUserArea.Controls.Add(this.ctrParamComPort);
            // 
            // ctrParamStopBits
            // 
            this.ctrParamStopBits.BackColor = System.Drawing.Color.Transparent;
            this.ctrParamStopBits.BtnForColor = System.Drawing.Color.Black;
            this.ctrParamStopBits.DataVaild = true;
            this.ctrParamStopBits.DesignForeColor = System.Drawing.Color.Black;
            this.ctrParamStopBits.LabelBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(40)))), ((int)(((byte)(70)))));
            this.ctrParamStopBits.LabelForeColor = System.Drawing.Color.White;
            this.ctrParamStopBits.LabelText = "STOPBITS";
            this.ctrParamStopBits.Location = new System.Drawing.Point(8, 183);
            this.ctrParamStopBits.MaximumSize = new System.Drawing.Size(900, 50);
            this.ctrParamStopBits.Name = "ctrParamStopBits";
            this.ctrParamStopBits.ParameterType = ((long)(0));
            this.ctrParamStopBits.Size = new System.Drawing.Size(805, 43);
            this.ctrParamStopBits.TabIndex = 9;
            // 
            // ctrParamParity
            // 
            this.ctrParamParity.BackColor = System.Drawing.Color.Transparent;
            this.ctrParamParity.BtnForColor = System.Drawing.Color.Black;
            this.ctrParamParity.DataVaild = true;
            this.ctrParamParity.DesignForeColor = System.Drawing.Color.Black;
            this.ctrParamParity.LabelBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(40)))), ((int)(((byte)(70)))));
            this.ctrParamParity.LabelForeColor = System.Drawing.Color.White;
            this.ctrParamParity.LabelText = "PARITY";
            this.ctrParamParity.Location = new System.Drawing.Point(8, 140);
            this.ctrParamParity.MaximumSize = new System.Drawing.Size(900, 50);
            this.ctrParamParity.Name = "ctrParamParity";
            this.ctrParamParity.ParameterType = ((long)(0));
            this.ctrParamParity.Size = new System.Drawing.Size(805, 43);
            this.ctrParamParity.TabIndex = 8;
            // 
            // ctrParamDatabits
            // 
            this.ctrParamDatabits.BackColor = System.Drawing.Color.Transparent;
            this.ctrParamDatabits.BtnForColor = System.Drawing.Color.Black;
            this.ctrParamDatabits.DataVaild = true;
            this.ctrParamDatabits.DesignForeColor = System.Drawing.Color.Black;
            this.ctrParamDatabits.LabelBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(40)))), ((int)(((byte)(70)))));
            this.ctrParamDatabits.LabelForeColor = System.Drawing.Color.White;
            this.ctrParamDatabits.LabelText = "DATABITS";
            this.ctrParamDatabits.Location = new System.Drawing.Point(8, 97);
            this.ctrParamDatabits.MaximumSize = new System.Drawing.Size(900, 50);
            this.ctrParamDatabits.Name = "ctrParamDatabits";
            this.ctrParamDatabits.ParameterType = ((long)(0));
            this.ctrParamDatabits.Size = new System.Drawing.Size(805, 43);
            this.ctrParamDatabits.TabIndex = 7;
            // 
            // ctrParamBaudrate
            // 
            this.ctrParamBaudrate.BackColor = System.Drawing.Color.Transparent;
            this.ctrParamBaudrate.BtnForColor = System.Drawing.Color.Black;
            this.ctrParamBaudrate.DataVaild = true;
            this.ctrParamBaudrate.DesignForeColor = System.Drawing.Color.Black;
            this.ctrParamBaudrate.LabelBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(40)))), ((int)(((byte)(70)))));
            this.ctrParamBaudrate.LabelForeColor = System.Drawing.Color.White;
            this.ctrParamBaudrate.LabelText = "BAUDRATE";
            this.ctrParamBaudrate.Location = new System.Drawing.Point(8, 54);
            this.ctrParamBaudrate.MaximumSize = new System.Drawing.Size(900, 50);
            this.ctrParamBaudrate.Name = "ctrParamBaudrate";
            this.ctrParamBaudrate.ParameterType = ((long)(0));
            this.ctrParamBaudrate.Size = new System.Drawing.Size(805, 43);
            this.ctrParamBaudrate.TabIndex = 6;
            // 
            // ctrParamComPort
            // 
            this.ctrParamComPort.BackColor = System.Drawing.Color.Transparent;
            this.ctrParamComPort.BtnForColor = System.Drawing.Color.Black;
            this.ctrParamComPort.DataVaild = true;
            this.ctrParamComPort.DesignForeColor = System.Drawing.Color.Black;
            this.ctrParamComPort.ForeColor = System.Drawing.Color.Black;
            this.ctrParamComPort.LabelBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(40)))), ((int)(((byte)(70)))));
            this.ctrParamComPort.LabelForeColor = System.Drawing.Color.White;
            this.ctrParamComPort.LabelText = "COM PORT NAME";
            this.ctrParamComPort.Location = new System.Drawing.Point(8, 11);
            this.ctrParamComPort.MaximumSize = new System.Drawing.Size(900, 50);
            this.ctrParamComPort.Name = "ctrParamComPort";
            this.ctrParamComPort.ParameterType = ((long)(0));
            this.ctrParamComPort.Size = new System.Drawing.Size(805, 43);
            this.ctrParamComPort.TabIndex = 5;
            // 
            // frmSetComPort
            // 
            this.ClientSize = new System.Drawing.Size(858, 563);
            this.Name = "frmSetComPort";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmSetComPort_FormClosing);
            this.pnUserArea.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private cCtrUserSetParameter ctrParamStopBits;
        private cCtrUserSetParameter ctrParamParity;
        private cCtrUserSetParameter ctrParamDatabits;
        private cCtrUserSetParameter ctrParamBaudrate;
        private cCtrUserSetParameter ctrParamComPort;
    }
}