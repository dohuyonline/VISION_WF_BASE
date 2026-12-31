using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.Collections.Concurrent;
using System.Drawing;
using System.Linq;

using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Windows.Interop;
using Drv.Control;
using Drv.Control.Input;
using Drv.Log;
using Drv.Util;
using IO;
using IO.UserDefine.Address;
using Motion.UserDefine;
using MotionController;
using static MTP.cVisionPhyClone;
using static SDCIM.CimMessage;
using static SDCIM.CimMessage.EqToHost.SpecificationVersionStateReply;

namespace MTP
{
    public partial class cFrmManualVision : cFrmScreenBase
    {
        public readonly ConcurrentQueue<string> mTcpMsgQueue = new ConcurrentQueue<string>();
        public readonly ConcurrentQueue<string> mLogMsgQueue = new ConcurrentQueue<string>();

        public InterLockCheck InterlockCheck = null;
        private string SelectedChName
        {
            get
            {
                return Enum.GetNames(typeof (eChannel))[(int)Channel];
            }
        }
        IAxis mAxisX;
        IAxis mAxisY;
        IAxis mAxisZ;

        double mPosHoleMasterX;
        double mPosHoleMasterY;
        double mPosHoleMasterZ;
        double mPosHoleMasterX_1;
        double mPosHoleMasterY_1;
        double mPosHoleMasterZ_1;
        double mPosHoleMasterX_2;
        double mPosHoleMasterY_2;
        double mPosHoleMasterZ_2;
        double mPosHoleMasterX_3;
        double mPosHoleMasterY_3;
        double mPosHoleMasterZ_3;
        double mPosHoleMasterX_4;
        double mPosHoleMasterY_4;
        double mPosHoleMasterZ_4;

        double mPosOffsetMasterX;
        double mPosOffsetMasterY;
        double mPosOffsetMasterZ;

        double mPosSMarkMasterX;
        double mPosSMarkMasterY;
        double mPosSMarkMasterZ;

        double mVisionOffsetX;
        double mVisionOffsetY;
        private int iCountVisionRepeat = 0;
        private eChannel Channel
        {
            get
            {
                if (rbtnCh01.Checked) return eChannel.CH01;
                if (rbtnCh02.Checked) return eChannel.CH02;
                if (rbtnCh03.Checked) return eChannel.CH03;
                if (rbtnCh04.Checked) return eChannel.CH04;
                if (rbtnCh05.Checked) return eChannel.CH05;
                if (rbtnCh06.Checked) return eChannel.CH06;
                if (rbtnCh07.Checked) return eChannel.CH07;
                if (rbtnCh08.Checked) return eChannel.CH08;
                if (rbtnCh09.Checked) return eChannel.CH09;
                if (rbtnCh10.Checked) return eChannel.CH10;
                if (rbtnCh11.Checked) return eChannel.CH11;
                if (rbtnCh12.Checked) return eChannel.CH12;
                if (rbtnCh13.Checked) return eChannel.CH13;
                if (rbtnCh14.Checked) return eChannel.CH14;
                if (rbtnCh15.Checked) return eChannel.CH15;
                if (rbtnCh16.Checked) return eChannel.CH16;
                if (rbtnCh17.Checked) return eChannel.CH17;
                if (rbtnCh18.Checked) return eChannel.CH18;

                return eChannel.CH01;
            }
        }
        public cFrmManualVision()
        {
            InitializeComponent();
            LoadEvent();
            UpdateAxesAndPosition();
        }

        private void cFrmManualVision_Load(object sender, EventArgs e)
        {
            //cDevice.Vision.SendedEvent += Vision_SendedEvent;
            //cDevice.Vision.ReceivedEvent += Vision_ReceivedEvent;

            cLog.Instance.GetLogWriter(eLogKind.VISION_TCP).LogWrittenEvent    += CFrmManualVision_LogWrittenEvent;
            cDevice.Vision[Channel < eChannel.CH09 ? 0 : 1].VisionReceiveEvent += Vision_ReceivedEvent;

            cControlUtill.SetStyleRadioButtonSelectBackColor(this, Color.OliveDrab, Color.DimGray);

            ContextMenu ctMenu = new ContextMenu();

            for (var i = 0; i < 5; i++)
            {
                CbSelectPos.Items.Add(string.Format("POS_{0}", i + 1));
            }
            for (var i = 0; i < 2; i++)
            {
                cDevice.Vision[i].VisionReceiveEvent += Vision_ReceivedEvent;
            }


        }
        private void LoadEvent()
        {
            cDevice.Vision[0].GetPositionXY  += GetPositionXY_mm;
            cDevice.Vision[0].MovePositionXY += MovePositionXY_mm;
            cDevice.Vision[0].MovePositionZ  += MovePositionZ_mm;

            cDevice.Vision[1].GetPositionXY  += GetPositionXY_mm;
            cDevice.Vision[1].MovePositionXY += MovePositionXY_mm;
            cDevice.Vision[1].MovePositionZ  += MovePositionZ_mm;
        }
        private bool GetPositionXY_mm(int pCh, out double pX, out double pY)
        {
            pX = mAxisX.CommandPosition;
            pY = mAxisY.CommandPosition;
            return true;
        }
        private DateTime _CalibrationTimeOut = DateTime.Now;
        private bool MovePositionXY_mm(int pCh, double pX_mm, double pY_mm, int pTimeOut_Sec)
        {
            bool r1 = mAxisX.Move(pX_mm, 20, true);
            if (r1 == true)
            {
                bool r2 = mAxisY.Move(pY_mm, 20, true);
                if (r2 == true)
                {
                    _CalibrationTimeOut = DateTime.Now;
                    while (true)
                    {
                        bool r3 = mAxisX.GetInPosition(pX_mm);
                        bool r4 = mAxisY.GetInPosition(pY_mm);
                        if (r3 && r4)
                        {
                            return true;
                        }
                        else if ((DateTime.Now - _CalibrationTimeOut).TotalMilliseconds > 10000)
                        {
                            return false;
                        }
                        Thread.Sleep(100);
                    }

                }
            }
            return false;
        }
        private bool MovePositionZ_mm(int pCh, double pZ_mm, int pTimeOut_Sec)
        {
            bool r1 = mAxisZ.Move(pZ_mm, 20, true);
            if (r1 == true)
            {
                _CalibrationTimeOut = DateTime.Now;
                while (true)
                {
                    bool r2 = mAxisZ.GetInPosition(pZ_mm);
                    if (r2 == true)
                    {
                        return true;
                    }
                    else if ((DateTime.Now - _CalibrationTimeOut).TotalMilliseconds > 15000)
                    {
                        return false;
                    }
                    Thread.Sleep(100);

                }
            }
            return false;
        }
        private void btnJog_MouseDown(object sender, MouseEventArgs e)
        {
            if (Channel == eChannel.CH09 || Channel == eChannel.CH13) return;
            if (e.Button != MouseButtons.Left) return;
            if (CheckInterlock() == false) return;
            Label lb = (Label)sender;
            lb.BackColor = Color.GreenYellow;
            if (cIO.Instance.Get(eCCLINKBitX.AUTO_MODE_KEY))
            {
                cPopupMsgBox.Show("Is Auto Mode\r\nChange the manual mode");
                return;
            }
          
            string SelectedAxisName = string.Format("UPC_CH{0:00}_",(int)Channel + 1);


            if (sender.Equals(lbJobXP) || sender.Equals(lbJobXS))
            {
                SelectedAxisName = SelectedAxisName + "X";
            } else if (sender.Equals(lbJobYP) || sender.Equals(lbJobYS))
            {
                SelectedAxisName = SelectedAxisName + "Y";
            }
            else if (sender.Equals(lbJobZP) || sender.Equals(lbJobZS))
            {
                SelectedAxisName = SelectedAxisName + "Z";
            }
            string axisKey = SelectedAxisName;
            if (string.IsNullOrEmpty(axisKey) || axisKey == "None") return;


            bool validSpeed = int.TryParse("5", out int speed);
            if (validSpeed == false) return;

            IAxis axis = cMotion.Instance[axisKey];

            if (sender.Equals(lbJobXS)|| sender.Equals(lbJobYS)|| sender.Equals(lbJobZS)) speed *= -1;

            cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t {0}_Click\t {1}",lb.Name, SelectedAxisName));
            axis.MoveJog(speed);


            while (true)
            {

                Application.DoEvents();
                int downState = cUser32.GetAsyncKeyState(0x01);
                if (downState == 0)
                {
                    //btnHalt_Click(btnHalt, new EventArgs());
                    HaltAxis(SelectedAxisName);
                    lb.BackColor = Color.Gainsboro;
                    return;
                }
            }
        }
        private void HaltAxis(string SelectedAxisName)
        {
            //mIsRunRepeatMove = false;
            if (CheckInterlock() == false) return;
            string axisKey = SelectedAxisName;
            if (string.IsNullOrEmpty(axisKey) || axisKey == "None") return;
            IAxis axis = cMotion.Instance[axisKey];
            axis.Halt();
        }
        #region # Methods #
        private bool CheckInterlock()
        {
            if (InterlockCheck != null)
            {
                string buffer = "";
                bool ok = InterlockCheck(buffer);
                if (ok == false)
                {
                    cPopupMsgBox.Show(buffer);
                    return false;
                }
            }

            return true;
        }

        #endregion
        private void CFrmManualVision_LogWrittenEvent(object pSender, sLogMsg pMsg)
        {
            mLogMsgQueue.Enqueue($"{pMsg.Time:yy-MM-dd HH:mm:ss.ff} {pMsg.Msg}");
        }

        private void Vision_ReceivedEvent(eCommand pCmd, eChannel pChannel, eInspection pInspection, string pData)
        {
            //string msg = Encoding.ASCII.GetString(pData);
            //mTcpMsgQueue.Enqueue($"{DateTime.Now:yy-MM-dd HH:mm:ss.ff} [RECV] {msg}");
            
            eChannel _channel = pChannel - 1;
            if (_channel == Channel)
            {
                string[] dataSplit = pData.Split(',');
                if(dataSplit.Length == 3)
                {
                    bool r1 = double.TryParse(dataSplit[1], out double x);
                    bool r2 = double.TryParse(dataSplit[2], out double y);

                    if(r1&&r2)
                    {
                        mVisionOffsetX = x; mVisionOffsetY = y ;
                    }
                }
            }
        }

        private void Vision_SendedEvent(object pSender, byte[] pData)
        {
            string msg = Encoding.ASCII.GetString(pData);
            mTcpMsgQueue.Enqueue($"{DateTime.Now:yy-MM-dd HH:mm:ss.ff} [SEND] {msg}");
        }

        private void cFrmManualChannel_VisibleChanged(object sender, EventArgs e)
        {
            cSequenceProc.Instance.IsTempManualControlMode = Visible;
        }
        private void rbtnCh10_CheckedChanged(object sender, EventArgs e)
        {
            if(sender is RadioButton btn)
            {
                if(btn.Checked)
                {
                    UpdateAxesAndPosition();
                }
            }
        }

        private void UpdateAxesAndPosition()
        {
            cChannelAttribute attr = cChannelAttribute.GetAttribute(Channel);
            int upcChIndex = attr.Index;
            eMotionType pMotionType = eMotionType.NONE;
            pMotionType = attr.MotionType;
            if (pMotionType == eMotionType.SERVO)
            {
                int nOffSetAxis = upcChIndex < (int)eChannel.CH04 ? upcChIndex * 3 : upcChIndex < (int)eChannel.CH09 ? (upcChIndex - 1) * 3 : upcChIndex < (int)eChannel.CH13 ? (upcChIndex - 2) * 3 : (upcChIndex - 3) * 3;
                int nOffSetPos = upcChIndex < (int)eChannel.CH04 ? upcChIndex * 18 : upcChIndex < (int)eChannel.CH09 ? (upcChIndex - 1) * 18 : upcChIndex < (int)eChannel.CH13 ? (upcChIndex - 2) * 18 : (upcChIndex - 3) * 18;


                mAxisX = cMotion.Instance.GetAxis(eAxes.UPC_CH01_X + nOffSetAxis);
                mAxisY = cMotion.Instance.GetAxis(eAxes.UPC_CH01_Y + nOffSetAxis);
                mAxisZ = cMotion.Instance.GetAxis(eAxes.UPC_CH01_Z + nOffSetAxis);

                mPosHoleMasterX = cPosition.Instance.Get(ePosition.CH01_HOLE_X + nOffSetPos);
                mPosHoleMasterY = cPosition.Instance.Get(ePosition.CH01_HOLE_Y + nOffSetPos);
                mPosHoleMasterZ = cPosition.Instance.Get(ePosition.CH01_HOLE_Z + nOffSetPos);

                mPosHoleMasterX_1 = cPosition.Instance.Get(ePosition.CH01_HOLE_X_1 + nOffSetPos);
                mPosHoleMasterY_1 = cPosition.Instance.Get(ePosition.CH01_HOLE_Y_1 + nOffSetPos);
                mPosHoleMasterZ_1 = cPosition.Instance.Get(ePosition.CH01_HOLE_Z_1 + nOffSetPos);
                                                                                     
                mPosHoleMasterX_2 = cPosition.Instance.Get(ePosition.CH01_HOLE_X_2 + nOffSetPos);
                mPosHoleMasterY_2 = cPosition.Instance.Get(ePosition.CH01_HOLE_Y_2 + nOffSetPos);
                mPosHoleMasterZ_2 = cPosition.Instance.Get(ePosition.CH01_HOLE_Z_2 + nOffSetPos);
                                                                                     
                mPosHoleMasterX_3 = cPosition.Instance.Get(ePosition.CH01_HOLE_X_3 + nOffSetPos);
                mPosHoleMasterY_3 = cPosition.Instance.Get(ePosition.CH01_HOLE_Y_3 + nOffSetPos);
                mPosHoleMasterZ_3 = cPosition.Instance.Get(ePosition.CH01_HOLE_Z_3 + nOffSetPos);
                                                                                    
                mPosHoleMasterX_4 = cPosition.Instance.Get(ePosition.CH01_HOLE_X_4 + nOffSetPos);
                mPosHoleMasterY_4 = cPosition.Instance.Get(ePosition.CH01_HOLE_Y_4 + nOffSetPos);
                mPosHoleMasterZ_4 = cPosition.Instance.Get(ePosition.CH01_HOLE_Z_4 + nOffSetPos);

                mPosSMarkMasterX = cPosition.Instance.Get(ePosition.CH01_SMARK_X + nOffSetAxis);
                mPosSMarkMasterY = cPosition.Instance.Get(ePosition.CH01_SMARK_Y + nOffSetAxis);
                mPosSMarkMasterZ = cPosition.Instance.Get(ePosition.CH01_SMARK_Z + nOffSetAxis);

                mPosOffsetMasterX = cPosition.Instance.Get(ePosition.CH01_OFFSET_X + nOffSetPos);
                mPosOffsetMasterY = cPosition.Instance.Get(ePosition.CH01_OFFSET_Y + nOffSetPos);
                mPosOffsetMasterZ = cPosition.Instance.Get(ePosition.CH01_OFFSET_Z + nOffSetPos);

                lbXPosHome.Text = "0";
                lbYPosHome.Text = "0";
                lbZPosHome.Text = "0";
            }
            else
            {
                mAxisX = null;
                mAxisY = null;
                mAxisZ = null;

                mPosHoleMasterX   = mPosHoleMasterY   = mPosHoleMasterZ   = 0;
                mPosHoleMasterX_1 = mPosHoleMasterY_1 = mPosHoleMasterZ_1 = 0;
                mPosHoleMasterX_2 = mPosHoleMasterY_2 = mPosHoleMasterZ_2 = 0;
                mPosHoleMasterX_3 = mPosHoleMasterY_3 = mPosHoleMasterZ_3 = 0;
                mPosHoleMasterX_4 = mPosHoleMasterY_4 = mPosHoleMasterZ_4 = 0;
                
            }
        }
        private void SetUiPos(int nPos)
        {
            if (nPos == 0)
            {
                lbPos1.BackColor = Color.LimeGreen;
                lbPos2.BackColor = Color.DimGray;
                lbPos3.BackColor = Color.DimGray;
                lbPos4.BackColor = Color.DimGray;
                lbPos5.BackColor = Color.DimGray;
            }
            else if (nPos == 1)
            {
                lbPos1.BackColor = Color.DimGray;
                lbPos2.BackColor = Color.LimeGreen;
                lbPos3.BackColor = Color.DimGray;
                lbPos4.BackColor = Color.DimGray;
                lbPos5.BackColor = Color.DimGray;
            }
            else if (nPos == 2)
            {
                lbPos1.BackColor = Color.DimGray;
                lbPos2.BackColor = Color.DimGray;
                lbPos3.BackColor = Color.LimeGreen;
                lbPos4.BackColor = Color.DimGray;
                lbPos5.BackColor = Color.DimGray;
            }
            else if (nPos == 3)
            {
                lbPos1.BackColor = Color.DimGray;
                lbPos2.BackColor = Color.DimGray;
                lbPos3.BackColor = Color.DimGray;
                lbPos4.BackColor = Color.LimeGreen;
                lbPos5.BackColor = Color.DimGray;
            }
            else if (nPos == 4)
            {
                lbPos1.BackColor = Color.DimGray;
                lbPos2.BackColor = Color.DimGray;
                lbPos3.BackColor = Color.DimGray;
                lbPos4.BackColor = Color.DimGray;
                lbPos5.BackColor = Color.LimeGreen;
            }
        }
        private void timerUpdate_Tick(object sender, EventArgs e)
        {
            bool DoorClosed = cSequenceProc.Instance.GetDoorClosed() == false/* || cIO.Instance.Get(eMelsecBitX.DoorOpen) == true*/ ;

            if (DoorClosed == true)
            {
                if (Channel == eChannel.CH04 || Channel == eChannel.CH09 || Channel == eChannel.CH13 || Channel == eChannel.CH18)
                {
                    ;
                }
                else
                {
                    IAxis mAxis;

                    for (var i = 0; i < 42; i++)
                    {
                        mAxis = cMotion.Instance.GetAxis(eAxes.UPC_CH01_X + i);

                        mAxis.Halt();
                    }
                }
            }
            if (Channel == eChannel.CH04 || Channel == eChannel.CH09 || Channel == eChannel.CH13|| Channel == eChannel.CH18)
            {
                ;
            }
            else
            {
                lbXPos.Text = mAxisX.Position.ToString("0.000");
                lbYPos.Text = mAxisY.Position.ToString("0.000");
                lbZPos.Text = mAxisZ.Position.ToString("0.000");

                lbXPosPanelMark.Text = mPosHoleMasterX.ToString("0.000");
                lbYPosPanelMark.Text = mPosHoleMasterY.ToString("0.000");
                lbZPosPanelMark.Text = mPosHoleMasterZ.ToString("0.000");

                lbXPosPanelMark1.Text = mPosHoleMasterX_1.ToString("0.000");
                lbYPosPanelMark1.Text = mPosHoleMasterY_1.ToString("0.000");
                lbZPosPanelMark1.Text = mPosHoleMasterZ_1.ToString("0.000");

                lbXPosPanelMark2.Text = mPosHoleMasterX_2.ToString("0.000");
                lbYPosPanelMark2.Text = mPosHoleMasterY_2.ToString("0.000");
                lbZPosPanelMark2.Text = mPosHoleMasterZ_2.ToString("0.000");

                lbXPosPanelMark3.Text = mPosHoleMasterX_3.ToString("0.000");
                lbYPosPanelMark3.Text = mPosHoleMasterY_3.ToString("0.000");
                lbZPosPanelMark3.Text = mPosHoleMasterZ_3.ToString("0.000");

                lbXPosPanelMark4.Text = mPosHoleMasterX_4.ToString("0.000");
                lbYPosPanelMark4.Text = mPosHoleMasterY_4.ToString("0.000");
                lbZPosPanelMark4.Text = mPosHoleMasterZ_4.ToString("0.000");

                lbXPosSMark.Text = mPosSMarkMasterX.ToString("0.000");
                lbYPosSMark.Text = mPosSMarkMasterY.ToString("0.000");
                lbZPosSMark.Text = mPosSMarkMasterZ.ToString("0.000");

                lbXVision.Text = mVisionOffsetX.ToString("0.000");
                lbYVision.Text = mVisionOffsetY.ToString("0.000");
            }
          


            if (richTextLog.TextLength > richTextLog.MaxLength - 100)
            {
                richTextLog.Clear();
            }

            while (mLogMsgQueue.Count > 0)
            {
                if (mLogMsgQueue.TryDequeue(out string msg))
                {
                    Color color = msg.IndexOf("[SEND]") > 0? Color.Blue : Color.Red;
                   
                    richTextLog.AppendText($"{msg}\r\n");

                    richTextLog.Select(richTextLog.TextLength - msg.Length - 1, msg.Length);
                    richTextLog.SelectionColor = color;
                    richTextLog.SelectionLength = 0;

                }

                Application.DoEvents();
                Thread.Sleep(10);
            }
            SetUiPos(CbSelectPos.SelectedIndex);

           

            btMinotaAlignAuto.BackColor = MinotaVisionInprocessing == true ? Color.Lime : Color.DimGray;
            btMinotaAlignAuto.Text = String.Format("{0} - {1}", "MINOTA AUTO", nIndexMinota.ToString());

            btVisionSetEvent.BackColor = IsSet ? Color.Lime : Color.LightGray;
            btVisionSetEvent.Text = IsSet ? "SET EVENT MANUAL" : "UNSET VISION MANUAL";
        }

        private void btCheckState_Click(object sender, EventArgs e)
        {
            cDevice.Vision[Channel <= eChannel.CH09 ? 0:1].SendCommand(cVisionPhyClone.eCommand.STATUS_REQUEST, Channel, cVisionPhyClone.eInspection.None);
            cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t btCheckState_Click"));
        }

        private void btSystemReset_Click(object sender, EventArgs e)
        {
            cDevice.Vision[Channel <= eChannel.CH09 ? 0 : 1].SendCommand(cVisionPhyClone.eCommand.SYSTEM_RESET, Channel, cVisionPhyClone.eInspection.None);
            cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t btSystemReset_Click"));
        }

        private void btAlign_Click(object sender, EventArgs e)
        {
            double x = 0;
            double y = 0;
            if (Channel == eChannel.CH04 || Channel == eChannel.CH09 || Channel == eChannel.CH13 || Channel == eChannel.CH18)
            {
                x = 0;
                y = 0;
            }
            else
            {
                x = mAxisX.Position;
                y = mAxisY.Position;
            }
            

            string data = $"POS,{iCountVisionRepeat},{x:0.000},{y:0.000}";

            if (sender.Equals(btAlignSMark))
            {
                cDevice.Vision[Channel <= eChannel.CH09 ? 0 : 1].SendCommand(cVisionPhyClone.eCommand.ALIGN_START, Channel+1, cVisionPhyClone.eInspection.STANDARD_MARK, data);
                cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t btAlignSMark_Click"));
            }
            else if(sender.Equals(btAlignPanelMark))
            {
                cDevice.Vision[Channel <= eChannel.CH09 ? 0 : 1].SendCommand(cVisionPhyClone.eCommand.ALIGN_START, Channel+1, cVisionPhyClone.eInspection.UPC_HOLE, data);
                cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t btAlignPanelMark_Click"));
            }
            iCountVisionRepeat++;
        }
        private void btSetCurPos_Click(object sender, EventArgs e)
        {
            bool r1 = double.TryParse(lbXPos.Text, out double dbPosX);
            bool r2 = double.TryParse(lbYPos.Text, out double dbPosY);
            bool r3 = double.TryParse(lbZPos.Text, out double dbPosZ);
            if (r1 && r2 && r3)
            {
                if (sender.Equals(btSetCurPosPanelMark))
                {
                    if (CbSelectPos.SelectedIndex == 0)
                    {
                        mPosHoleMasterX = dbPosX; mPosHoleMasterY = dbPosY; mPosHoleMasterZ = dbPosZ;
                        lbXPosPanelMark.Text = lbXPos.Text;
                        lbYPosPanelMark.Text = lbYPos.Text;
                        lbZPosPanelMark.Text = lbZPos.Text;
                    }
                    else if (CbSelectPos.SelectedIndex == 1)
                    {
                        mPosHoleMasterX_1 = dbPosX; mPosHoleMasterY_1 = dbPosY; mPosHoleMasterZ_1 = dbPosZ;

                        lbXPosPanelMark1.Text = lbXPos.Text;
                        lbYPosPanelMark1.Text = lbYPos.Text;
                        lbZPosPanelMark1.Text = lbZPos.Text;
                    }
                    else if (CbSelectPos.SelectedIndex == 2)
                    {
                        mPosHoleMasterX_2 = dbPosX; mPosHoleMasterY_2 = dbPosY; mPosHoleMasterZ_2 = dbPosZ;
                        lbXPosPanelMark2.Text = lbXPos.Text;
                        lbYPosPanelMark2.Text = lbYPos.Text;
                        lbZPosPanelMark2.Text = lbZPos.Text;
                    }
                    else if (CbSelectPos.SelectedIndex == 3)
                    {
                        mPosHoleMasterX_3 = dbPosX; mPosHoleMasterY_3 = dbPosY; mPosHoleMasterZ_3 = dbPosZ;
                        lbXPosPanelMark3.Text = lbXPos.Text;
                        lbYPosPanelMark3.Text = lbYPos.Text;
                        lbZPosPanelMark3.Text = lbZPos.Text;
                    }
                    else if (CbSelectPos.SelectedIndex == 4)
                    {
                        mPosHoleMasterX_4 = dbPosX; mPosHoleMasterY_4 = dbPosY; mPosHoleMasterZ_4 = dbPosZ;
                        lbXPosPanelMark4.Text = lbXPos.Text;
                        lbYPosPanelMark4.Text = lbYPos.Text;
                        lbZPosPanelMark4.Text = lbZPos.Text;
                    }
                    cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t btSetCurPosPanelMark_Click"));
                }
                else if (sender.Equals(btSetCurPosSMark))
                {
                    mPosSMarkMasterX = dbPosX; mPosSMarkMasterY = dbPosY; mPosSMarkMasterZ = dbPosZ;
                    lbXPosSMark.Text = lbXPos.Text;
                    lbYPosSMark.Text = lbYPos.Text;
                    lbZPosSMark.Text = lbZPos.Text;
                    cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t btSetCurPosSMark_Click"));
                }
                else if (sender.Equals(btSetCurPosHome))
                {
                    //txtXPosHome.Text = lbXPos.Text;
                    //txtYPosHome.Text = lbYPos.Text;
                    //lbZPosHome.Text = lbZPos.Text;
                    cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t btSetCurPosSMark_Click"));
                }
            }
        }

        private void btClearText_Click(object sender, EventArgs e)
        {
            richTextLog.Clear();
            cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t btClearText_Click"));
        }

        private void btMove_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            if (CheckInterlock() == false) return;
            if (Channel == eChannel.CH04 || Channel == eChannel.CH09 || Channel == eChannel.CH13 || Channel == eChannel.CH18) return;
            if (!cIO.Instance.Get(eCCLINKBitX.AUTO_MODE_KEY))
            {
                cPopupMsgBox.Show("Is Auto Mode\r\nChange the manual mode");
                return;
            }
            Label lb = (Label)sender;
            lb.BackColor = Color.GreenYellow;
            double mPosX = 0; double mPosY = 0; double mPosZ = 0;
            if(sender.Equals(btMovePanelMark))
            {
                mPosX = mPosHoleMasterX;
                mPosY = mPosHoleMasterY;
                mPosZ = mPosHoleMasterZ;
                iCountVisionRepeat = 0;
                //cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t btMovePanelMark_Click"));
            }
            if (sender.Equals(btMoveVisionPanelMark))
            {
                mPosX = mAxisX.Position + mVisionOffsetX;
                mPosY = mAxisY.Position + mVisionOffsetY;
                mPosZ = mPosHoleMasterZ;
                //cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t btMoveVisionPanelMark_Click"));
            }
            else if (sender.Equals(btMoveSMark))
            {
                mPosX = mPosSMarkMasterX;
                mPosY = mPosSMarkMasterY;
                mPosZ = mPosSMarkMasterZ;
                iCountVisionRepeat = 0;
                //cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t btMoveSMark_Click"));
            }
            else if (sender.Equals(btMoveVisionSMark))
            {
                mPosX = mAxisX.Position + mVisionOffsetX;
                mPosY = mAxisY.Position + mVisionOffsetY;
                mPosZ = mPosSMarkMasterZ;
                //cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t btMoveVisionSMark_Click"));
            }
            else if (sender.Equals(btMoveHome))
            {
                
                mPosX = 0;
                mPosY = 0;
                mPosZ = 0;
                //cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t btMoveHome_Click"));
            }
            
            
            while (true)
            {
                if (lb.Tag == null) lb.Tag = "0";
                if (!int.TryParse(lb.Tag.ToString(), out int iStep))
                {
                    lb.Tag = "0";
                }
                bool r1 = mAxisX.GetInPosition(mPosX, 0.001);
                bool r2 = mAxisY.GetInPosition(mPosY, 0.001);
                bool r3 = mAxisZ.GetInPosition(mPosZ, 0.001);
                if (r1 && r2 && r3)
                {
                    lb.BackColor = Color.Gainsboro;
                    lb.Tag = "0";
                    cPopupMsgBox.Show("MOVE COMPLETED");
                    return;
                }
                if (iStep == 0) { if (mAxisZ.Move(0, 10, false)) if(mAxisZ.GetInPosition(0,0.001)) lb.Tag = "1"; }
                else if (iStep == 1) { /*if (mAxisY.Move(0, 10, false)) if (mAxisY.GetInPosition(0))*/ lb.Tag = "2"; }
                else if (iStep == 2) { if (mAxisX.Move(mPosX, 10, false)) if (mAxisX.GetInPosition(mPosX,0.001)) lb.Tag = "3"; }
                else if (iStep == 3) { if (mAxisY.Move(mPosY, 10, false)) if (mAxisY.GetInPosition(mPosY, 0.001)) lb.Tag = "4"; }
                else if (iStep == 4) { if (mAxisZ.Move(mPosZ, 10, false)) lb.Tag = "5"; }

                Application.DoEvents();
                int downState = cUser32.GetAsyncKeyState(0x01);
                if (downState == 0)
                {
                    //btnHalt_Click(btnHalt, new EventArgs());
                    HaltAxis(mAxisX.AxisName);
                    HaltAxis(mAxisY.AxisName);
                    HaltAxis(mAxisZ.AxisName);
                    lb.BackColor = Color.Gainsboro;
                    lb.Tag = "0";
                    return;
                }
            }
        }
        private void btMove_Click(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            if (CheckInterlock() == false) return;
            if (cIO.Instance.Get(eCCLINKBitX.FRONT_SLIDE_DOOR_OPEN_CHECK) || 
                cIO.Instance.Get(eCCLINKBitX.LEFT_DOOR_1_OPEN_CHECK)  || cIO.Instance.Get(eCCLINKBitX.LEFT_DOOR_2_OPEN_CHECK)  || cIO.Instance.Get(eCCLINKBitX.LEFT_DOOR_3_OPEN_CHECK) || 
                cIO.Instance.Get(eCCLINKBitX.RIGHT_DOOR_1_OPEN_CHECK) || cIO.Instance.Get(eCCLINKBitX.RIGHT_DOOR_2_OPEN_CHECK) ||cIO.Instance.Get(eCCLINKBitX.RIGHT_DOOR_3_OPEN_CHECK))
            {
                cPopupMsgBox.Show("Door Open\r\nClose the Door");
                return;
            }
            Label lb = (Label)sender;
            lb.BackColor = Color.GreenYellow;
            double mPosX = 0; double mPosY = 0; double mPosZ = 0;
            if (sender.Equals(btMovePanelMark))
            {
                if (CbSelectPos.SelectedIndex == 0)
                {
                    mPosX = mPosHoleMasterX;
                    mPosY = mPosHoleMasterY;
                    mPosZ = mPosHoleMasterZ;
                }
                else if (CbSelectPos.SelectedIndex == 1)
                {
                    mPosX = mPosHoleMasterX_1;
                    mPosY = mPosHoleMasterY_1;
                    mPosZ = mPosHoleMasterZ_1;
                }
                else if (CbSelectPos.SelectedIndex == 2)
                {
                    mPosX = mPosHoleMasterX_2;
                    mPosY = mPosHoleMasterY_2;
                    mPosZ = mPosHoleMasterZ_2;
                }
                else if (CbSelectPos.SelectedIndex == 3)
                {
                    mPosX = mPosHoleMasterX_3;
                    mPosY = mPosHoleMasterY_3;
                    mPosZ = mPosHoleMasterZ_3;
                }
                else if (CbSelectPos.SelectedIndex == 4)
                {
                    mPosX = mPosHoleMasterX_4;
                    mPosY = mPosHoleMasterY_4;
                    mPosZ = mPosHoleMasterZ_4;
                }
                iCountVisionRepeat = 0;
                cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t btMovePanelMark_Click"));
            }
            if (sender.Equals(btMoveVisionPanelMark))
            {
                mPosX = mAxisX.Position + mVisionOffsetX;
                mPosY = mAxisY.Position + mVisionOffsetY;
                mPosZ = mPosHoleMasterZ;
                cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t btMoveVisionPanelMark_Click"));
            }
            else if (sender.Equals(btMoveSMark))
            {
                mPosX = mPosSMarkMasterX;
                mPosY = mPosSMarkMasterY;
                mPosZ = mPosSMarkMasterZ;
                iCountVisionRepeat = 0;
                cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t btMoveSMark_Click"));
            }
            else if (sender.Equals(btMoveVisionSMark))
            {
                mPosX = mAxisX.Position + mVisionOffsetX;
                mPosY = mAxisY.Position + mVisionOffsetY;
                mPosZ = mPosSMarkMasterZ;
                cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t btMoveVisionSMark_Click"));
            }
            else if (sender.Equals(btMoveHome))
            {

                mPosX = 0;
                mPosY = 0;
                mPosZ = 0;

                //double.TryParse(txtXPosHome.Text, out mPosX);
                //double.TryParse(txtYPosHome.Text, out mPosY);
                //double.TryParse(lbZPosHome.Text, out mPosZ);

                cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t btMoveHome_Click"));
            }
            //while (true)
            {
                if (lb.Tag == null) lb.Tag = "0";
                if (!int.TryParse(lb.Tag.ToString(), out int iStep))
                {
                    lb.Tag = "0";
                }
                bool r1 = mAxisX.GetInPosition(mPosX, 0.001);
                bool r2 = mAxisY.GetInPosition(mPosY, 0.001);
                bool r3 = mAxisZ.GetInPosition(mPosZ, 0.001);
                if (r1 && r2 && r3)
                {
                    lb.BackColor = Color.Gainsboro;
                    lb.Tag = "0";
                    cPopupMsgBox.Show("MOVE COMPLETED");
                    return;
                }
                mAxisZ.Move(0    , 10, true);
                mAxisY.Move(0    , 10, true);
                mAxisX.Move(mPosX, 10, true);
                mAxisY.Move(mPosY, 10, true);
                mAxisZ.Move(mPosZ, 10, true);
                
                lb.BackColor = Color.Gainsboro;
                lb.Tag = "0";
                cPopupMsgBox.Show("MOVE COMPLETED");
                
            }
        }
        private void lbSave_Click(object sender, EventArgs e)
        {
            if (Channel != eChannel.CH09 || Channel != eChannel.CH13 || Channel != eChannel.CH04 || Channel != eChannel.CH18)
            {
                cChannelAttribute attr = cChannelAttribute.GetAttribute(Channel);
                int upcChIndex = attr.Index;
                int nOffSetAxis = upcChIndex < (int)eChannel.CH04 ? upcChIndex * 3  : upcChIndex < (int)eChannel.CH09 ? (upcChIndex - 1) * 3  : upcChIndex < (int)eChannel.CH13 ? (upcChIndex - 2) * 3  : (upcChIndex - 3) * 3;
                int nOffSetPos  = upcChIndex < (int)eChannel.CH04 ? upcChIndex * 18 : upcChIndex < (int)eChannel.CH09 ? (upcChIndex - 1) * 18 : upcChIndex < (int)eChannel.CH13 ? (upcChIndex - 2) * 18 : (upcChIndex - 3) * 18;
                cPosition.cData positionData;

                positionData = cPosition.Instance[ePosition.CH01_HOLE_X   + nOffSetPos];
                positionData.SetPosition(mPosHoleMasterX);
                positionData = cPosition.Instance[ePosition.CH01_HOLE_X_1 + nOffSetPos];
                positionData.SetPosition(mPosHoleMasterX_1);
                positionData = cPosition.Instance[ePosition.CH01_HOLE_X_2 + nOffSetPos];
                positionData.SetPosition(mPosHoleMasterX_2);
                positionData = cPosition.Instance[ePosition.CH01_HOLE_X_3 + nOffSetPos];
                positionData.SetPosition(mPosHoleMasterX_3);
                positionData = cPosition.Instance[ePosition.CH01_HOLE_X_4 + nOffSetPos];
                positionData.SetPosition(mPosHoleMasterX_4);
                positionData = cPosition.Instance[ePosition.CH01_OFFSET_X + nOffSetPos];
                positionData.SetPosition(mPosOffsetMasterX);

                positionData = cPosition.Instance[ePosition.CH01_HOLE_Y   + nOffSetPos];
                positionData.SetPosition(mPosHoleMasterY);
                positionData = cPosition.Instance[ePosition.CH01_HOLE_Y_1 + nOffSetPos];
                positionData.SetPosition(mPosHoleMasterY_1);
                positionData = cPosition.Instance[ePosition.CH01_HOLE_Y_2 + nOffSetPos];
                positionData.SetPosition(mPosHoleMasterY_2);
                positionData = cPosition.Instance[ePosition.CH01_HOLE_Y_3 + nOffSetPos];
                positionData.SetPosition(mPosHoleMasterY_3);
                positionData = cPosition.Instance[ePosition.CH01_HOLE_Y_4 + nOffSetPos];
                positionData.SetPosition(mPosHoleMasterY_4);
                positionData = cPosition.Instance[ePosition.CH01_OFFSET_Y + nOffSetPos];
                positionData.SetPosition(mPosOffsetMasterY);

                positionData = cPosition.Instance[ePosition.CH01_HOLE_Z   + nOffSetPos];
                positionData.SetPosition(mPosHoleMasterZ);
                positionData = cPosition.Instance[ePosition.CH01_HOLE_Z_1 + nOffSetPos];
                positionData.SetPosition(mPosHoleMasterZ_1);
                positionData = cPosition.Instance[ePosition.CH01_HOLE_Z_2 + nOffSetPos];
                positionData.SetPosition(mPosHoleMasterZ_2);
                positionData = cPosition.Instance[ePosition.CH01_HOLE_Z_3 + nOffSetPos];
                positionData.SetPosition(mPosHoleMasterZ_3);
                positionData = cPosition.Instance[ePosition.CH01_HOLE_Z_4 + nOffSetPos];
                positionData.SetPosition(mPosHoleMasterZ_4);
                positionData = cPosition.Instance[ePosition.CH01_OFFSET_Z + nOffSetPos];
                positionData.SetPosition(mPosOffsetMasterZ);

                positionData.SetPosition(mPosHoleMasterZ);
                positionData = cPosition.Instance[ePosition.CH01_SMARK_X + nOffSetAxis];
                positionData.SetPosition(mPosSMarkMasterX);
                positionData = cPosition.Instance[ePosition.CH01_SMARK_Y + nOffSetAxis];
                positionData.SetPosition(mPosSMarkMasterY);
                positionData = cPosition.Instance[ePosition.CH01_SMARK_Z + nOffSetAxis];
                positionData.SetPosition(mPosSMarkMasterZ);

                mPosOffsetMasterX = double.Parse(txtOffsetX.Text);
                mPosOffsetMasterY = double.Parse(txtOffsetY.Text);
                mPosOffsetMasterZ = 0.0;

                if (cPosition.Instance.SavePosition(cFilePaths.PositionFilePath))
                {
                    cPopupMsgBox.Show("SAVE COMPLETED");
                    cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t lbSave_Click"));
                }
            }
            else
            {
                cPopupMsgBox.Show("PLEASE CHOISE ANOTHER CHANNEL");
            }
        
        }

        #region # Calib
        private bool isDoorOpenX
        {
            get
            {
                return (cIO.Instance.Get(eCCLINKBitX.LEFT_DOOR_1_OPEN_CHECK)
                        || cIO.Instance.Get(eCCLINKBitX.LEFT_DOOR_2_OPEN_CHECK)
                        || cIO.Instance.Get(eCCLINKBitX.LEFT_DOOR_3_OPEN_CHECK)
                       
                        || cIO.Instance.Get(eCCLINKBitX.RIGHT_DOOR_1_OPEN_CHECK)
                        || cIO.Instance.Get(eCCLINKBitX.RIGHT_DOOR_2_OPEN_CHECK)
                        || cIO.Instance.Get(eCCLINKBitX.RIGHT_DOOR_3_OPEN_CHECK)
                        
                        || cIO.Instance.Get(eCCLINKBitX.FRONT_SLIDE_DOOR_OPEN_CHECK));
            }
        }
        private void lbBotCalStart_Click(object sender, EventArgs e)
        {
            if (isDoorOpenX == true)
            {
                cPopupMsgBox.Show("Please check door open");
                return;
            }
            {
                int x = (int)(mPosHoleMasterX * 1000);
                int y = (int)(mPosHoleMasterY * 1000);
                int Z = (int)(mPosHoleMasterZ * 1000);
                if (cDevice.Vision[Channel <= eChannel.CH09 ? 0 : 1].IsCalibrationProcessing) //??? Change
                {
                    cPopupMsgBox.Show("Already Calibration Processing");
                    return;
                }
                cDevice.Vision[Channel <= eChannel.CH09 ? 0 : 1].SetCallStartPos(x, y, 0, 0, 0);
                cDevice.Vision[Channel <= eChannel.CH09 ? 0 : 1].MinoltaBottomCalibrationStart((int)Channel + 1);
            }
        }

        private void lbBotCalStop_Click(object sender, EventArgs e)
        {
            if (isDoorOpenX == true)
            {
                cPopupMsgBox.Show("Please check door open");
                return;
            }
            cDevice.Vision[(int)Channel <= 9 ? 0 : 1].MinoltaBottomCalibrationStop();
        }

        private void lbTopCalStart_Click(object sender, EventArgs e)
        {
            if (isDoorOpenX == true)
            {
                cPopupMsgBox.Show("Please check door open");
                return;
            }
            {
                int x = (int)(mPosHoleMasterX_2 * 1000);
                int y = (int)(mPosHoleMasterY_2 * 1000);
                int Z = (int)(mPosHoleMasterZ_2 * 1000);
                if (cDevice.Vision[(int)Channel < 9 ? 0 : 1].IsCalibrationProcessing)
                {
                    cPopupMsgBox.Show("Already Calibration Processing");
                    return;
                }
                cChannelAttribute attr = cChannelAttribute.GetAttribute(Channel);
                int ChIndex = attr.Index;
                if (ChIndex < 9)
                {

                    cDevice.Vision[0].SetCallStartPos(0, 0, x, y, 0); 
                    cDevice.Vision[0].MinoltaTopCalibrationStart((int)Channel + 1);
                }
                else
                {
                    cDevice.Vision[1].SetCallStartPos(0, 0, x, y, 0);
                    cDevice.Vision[1].MinoltaTopCalibrationStart((int)Channel + 1);
                }

            }
        }

        private void lbTopCalStop_Click(object sender, EventArgs e)
        {
            if (isDoorOpenX == true)
            {
                cPopupMsgBox.Show("Please check door open");
                return;
            }
            cChannelAttribute attr = cChannelAttribute.GetAttribute(Channel);
            int ChIndex = attr.Index;
            if (ChIndex < 8)
            {
                cDevice.Vision[0].MinoltaBottomCalibrationStop();
            }
            else
            {
                cDevice.Vision[1].MinoltaBottomCalibrationStop();
            }
        }
        #endregion

        #region # Vision Test
        private bool[] VisionStart = new bool[16];
        private int nIndexMinota = 0;
        private bool MinotaIsStart = false;
        private DateTime _timeCheck = DateTime.Now;
        private Thread MinotaCamTest = null;
        private bool MinotaVisionInprocessing = false;
        private bool IsSet = false;
        private void StartMinotaMehodAuto()
        {
            bool isResult = false;
            while (MinotaIsStart == true)
            {
                if (nIndexMinota < 23)
                {
                    isResult = MinotaProcessStart();
                    if (isResult == true)
                    {
                        nIndexMinota++;
                    }
                }
                else
                {
                    MinotaIsStart = false;
                    MinotaVisionInprocessing = false;
                    if (!MinotaCamTest.Join(500))
                    {
                        MinotaCamTest.Join();
                        MinotaCamTest.Abort();
                        MinotaCamTest = null;
                        nIndexMinota = 0;
                    }

                    cPopupMsgBox.Show("Completed");

                }
            }
        }
        private bool MinotaProcessStart()
        {
            bool Result = false;
            Result = cDevice.Vision[(Channel <= eChannel.CH09 ? 0 : 1)].MinotaProcess(Channel, 0, "TEST_VISION_MINOTA", 0, 0);
            return Result;
        }
        private void btMinotaAlignAuto_Click(object sender, EventArgs e)
        {
            if (isDoorOpenX == true)
            {
                cPopupMsgBox.Show("Please check door open");
                return;
            }
            if (MinotaVisionInprocessing == false)
            {
                nIndexMinota = 0;
                MinotaVisionInprocessing = true;
                MinotaIsStart = true;
                MinotaCamTest = new Thread(StartMinotaMehodAuto)
                {
                    IsBackground = true,
                    Name = string.Format("MinotaCamTest"),
                    Priority = ThreadPriority.BelowNormal
                };
                MinotaCamTest.Start();
            }
            else
            {
                cPopupMsgBox.Show("VISION MINOTA IN PROCESSING");
            }
        }

        private void btMinotaAlignManual_Click(object sender, EventArgs e)
        {
            if (isDoorOpenX == true)
            {
                cPopupMsgBox.Show("Please check door open");
                return;
            }
            bool Result = false;
            Result = cDevice.Vision[Channel <= eChannel.CH09 ? 0 : 1].MinotaProcess(Channel, 0, "TEST11111", 0, 0);
            Thread.Sleep(1000);
            if (Result == true)
            {
                cPopupMsgBox.Show("Minota Align Completed");
            }
            else
            {
                cPopupMsgBox.Show("Minota Align Fail");
            }
        }

        private void btVisionStop_Click(object sender, EventArgs e)
        {
            if (isDoorOpenX == true)
            {
                cPopupMsgBox.Show("Please check door open");
                return;
            }
            MinotaIsStart = false;
            MinotaVisionInprocessing = false;
            if (!MinotaCamTest.Join(500))
            {
                MinotaCamTest.Join();
                MinotaCamTest.Abort();
                MinotaCamTest = null;
                nIndexMinota = 0;
            }
            cPopupMsgBox.Show("Stop Minota Vision Process");
        }
        private void btVisionSetEvent_Click(object sender, EventArgs e)
        {
            if (IsSet == false)
            {
                IsSet = true;
            }
            else
            {
                IsSet = false;
            }
            cDevice.Vision[0].SetEventVision(IsSet);
            cDevice.Vision[1].SetEventVision(IsSet);
        }

        #endregion

        private void btHomeAxisZ_Click(object sender, EventArgs e)
        {
            if (cIO.Instance.Get(eCCLINKBitX.AUTO_MODE_KEY) == false)
            {
                cPopupMsgBox.Show("Please check key auto mode");
                return;
            }
            if (mAxisZ == null)
            {
                cPopupMsgBox.Show("Please check channel has servo");
                return;
            }
            if (isDoorOpenX == true)
            {
                cPopupMsgBox.Show("Please check door open");
                return;
            }
            if (mAxisZ.SetServoOn(true))
            {
                if (mAxisZ.GoHome())
                {
                   

                    int nIndex = mAxisZ.ID;
                    eAxes axis = eAxes.UPC_CH01_X;
                    axis = (eAxes)nIndex;
                    cMotion.Instance[axis].HomeEnd();
                    cMotion.Instance[axis].WasInitiated = true;
                    mAxisZ.HomeEnd();

                    cPopupMsgBox.Show("Axis Z go home");
                }
            }
        }

        private void btHomingAxisY_Click(object sender, EventArgs e)
        {
            if (cIO.Instance.Get(eCCLINKBitX.AUTO_MODE_KEY) == false)
            {
                cPopupMsgBox.Show("Please check key auto mode");
                return;
            }
            if (mAxisY == null)
            {
                cPopupMsgBox.Show("Please check channel has servo");
                return;
            }
            if (isDoorOpenX == true)
            {
                cPopupMsgBox.Show("Please check door open");
                return;
            }
            if (mAxisZ.GetInPosition(0))
            {
                if (mAxisY.SetServoOn(true))
                {
                    if (mAxisY.GoHome())
                    {
                        int nIndex = mAxisY.ID;
                        eAxes axis = eAxes.UPC_CH01_X;
                        axis = (eAxes)nIndex;
                        cMotion.Instance[axis].HomeEnd();
                        cMotion.Instance[axis].WasInitiated = true;
                        mAxisY.HomeEnd();
                        cPopupMsgBox.Show("Axis Y go home");
                    }
                }
            }
        }

        private void btHomingAxisX_Click(object sender, EventArgs e)
        {
            if (cIO.Instance.Get(eCCLINKBitX.AUTO_MODE_KEY) == false)
            {
                cPopupMsgBox.Show("Please check key auto mode");
                return;
            }
            if (mAxisX == null)
            {
                cPopupMsgBox.Show("Please check channel has servo");
                return;
            }
            if (isDoorOpenX == true)
            {
                cPopupMsgBox.Show("Please check door open");
                return;
            }
            if (mAxisZ.GetInPosition(0) && mAxisY.GetInPosition(0))
            {
                if (mAxisX.SetServoOn(true))
                {
                    if (mAxisX.GoHome())
                    {
                        int nIndex = mAxisX.ID;
                        eAxes axis = eAxes.UPC_CH01_X;
                        axis = (eAxes)nIndex;
                        cMotion.Instance[axis].HomeEnd();
                        cMotion.Instance[axis].WasInitiated = true;
                        mAxisX.HomeEnd();
                        cPopupMsgBox.Show("Axis X go home");
                    }
                }

            }
        }

        private void btScoreTest_Click(object sender, EventArgs e)
        {
            for (var i = 0; i < 18; i++)
            {
                string data1 = $"POS,{iCountVisionRepeat},{0:0.000},{0:0.000}";
                eChannel channel = eChannel.Empty;

                channel = (eChannel)i;
                cDevice.Vision[channel <= eChannel.CH09 ? 0 : 1].SendCommand(cVisionPhyClone.eCommand.MARDRATE_REQUEST, channel + 1, cVisionPhyClone.eInspection.None, data1);
                Thread.Sleep(5);
            }
            
        }
    }
}
