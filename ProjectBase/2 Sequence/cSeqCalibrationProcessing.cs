using Cognex.VisionPro;
using Cognex.VisionPro.ToolBlock;
using Drv.Control;
using Drv.Log;
using Drv.OpenCv;
using Drv.Util;
using RobotVision;
using Sequence;
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using VisionBase._Comunication_CTR;
using VisionBase.Database;
using static Drv.OpenCv.cImageProc;
using static VisionBase.cSeqCalibrationProcessing;

namespace VisionBase
{
    public class cSeqCalibrationProcessing : cSequenceBase<eStep>, ISequence
    {
        #region < Step >
        public enum eStep
        {
            READY,
            INIT,
            CHECK_CALIB_MODE,
            CHECK_CALIB_START,
            _CALIB_MODE_WAIT_POS_ROBOT,
            _CALIB_MODE_WAIT_TRIGGER,
            _CALIB_MODE_MASTER_CHECK,
            _CALIB_MODE_MASTER_WAIT,
            _CALIB_MODE_SEND_DATA,
            _CALIB_MODE_MOVE,
            _CALIB_MODE_SEND_FINISH,
            _CALIB_MODE_CHECK_DATA,
            _CALIB_MODE_SAVE_DATA,

        }
        #endregion

        private string mImageDir;
        private int mIndexCalib = 0;
        private bool mFinishCalib
        {
            get
            {
                return mIndexCalib >= mRobotOffsets.Length;
            }
        }
        public CogToolBlock mToolBlock;
        private Task mTaskToolBlockRun;
        private bool mRobotMoveComp = false;
        private double mLowMatchingRate = 0.9;       
        private string mLightType = "NORMAL";
        public readonly ConcurrentQueue<cImageInfo> mImageList = new ConcurrentQueue<cImageInfo>();
        private cImageInfo mImageInfo = new cImageInfo();
        private readonly SemaphoreSlim mToolBlockSemaphore = new SemaphoreSlim(1, 1);
        private bool mIsWaitTookBlockRunFinish = false;
        private Pose2D[] mRobotOffsets = new Pose2D[]
        {
            new Pose2D(-15, -15, 0),//1
            new Pose2D(- 5, -15, 0),
            new Pose2D(+ 5, -15, 0),
            new Pose2D(+15, -15, 0),

            new Pose2D(+15, -5, 0),//5
            new Pose2D(+ 5, -5, 0),
            new Pose2D( -5, -5, 0),
            new Pose2D(-15, -5, 0),

            new Pose2D(-15, +5, 0),//9
            new Pose2D( -5, +5, 0),
            new Pose2D( +5, +5, 0),
            new Pose2D(+15, +5, 0),

            new Pose2D(+15, 15, 0),//13
            new Pose2D( +5, 15, 0),
            new Pose2D( -5, 15, 0),
            new Pose2D(-15, 15, 0),

            new Pose2D(  0,  0, 0),//17
            new Pose2D(  0,  0, 0),
            new Pose2D(  0,  0, 0),
            new Pose2D(  0,  0, 0),
            new Pose2D(  0,  0, 0),
            new Pose2D(  0,  0, 0),
            new Pose2D(  0,  0, 0) //23
        };
        private Pose2D[] mRobotCurrentPos = new Pose2D[]
        {
            new Pose2D(-15,-15,0),//1
            new Pose2D(- 5,-15,0),
            new Pose2D(+ 5,-15,0),
            new Pose2D(+15,-15,0),

            new Pose2D(+15,- 5,0),//5
            new Pose2D(+ 5,- 5,0),
            new Pose2D( -5,- 5,0),
            new Pose2D(-15,- 5,0),

            new Pose2D(-15,+ 5,0),//9
            new Pose2D( -5,+ 5,0),
            new Pose2D( +5,+ 5,0),
            new Pose2D(+15,+ 5,0),

            new Pose2D(+15,+15,0),//13
            new Pose2D( +5,+15,0),
            new Pose2D( -5,+15,0),
            new Pose2D(-15,+15,0),

            new Pose2D(0,0,-30),//17
            new Pose2D(0,0,-20),
            new Pose2D(0,0,-10),
            new Pose2D(0,0,0),
            new Pose2D(0,0,10),
            new Pose2D(0,0,20),
            new Pose2D(0,0,30) //23
        };
        private Point2D[] mVisionDetect = new Point2D[]
        {
            new Point2D(1500,2000),//1
            new Point2D(1700,2000),
            new Point2D(1900,2000),
            new Point2D(2100,2000),

            new Point2D(1500,1800),//5
            new Point2D(1700,1800),
            new Point2D(1900,1800),
            new Point2D(2100,1800),

            new Point2D(1500,1600),//9
            new Point2D(1700,1600),
            new Point2D(1900,1600),
            new Point2D(2100,1600),

            new Point2D(1500,1400),//13
            new Point2D(1700,1400),
            new Point2D(1900,1400),
            new Point2D(2100,1400),

            new Point2D(1723.2050807569,1786.6025403784),//17
            new Point2D(1753.7365098246,1762.3732907437),
            new Point2D(1779.5967328357,1733.2104108346),
            new Point2D(1800.0000000000,1700.0000000000),
            new Point2D(1814.3263683691,1663.7511397678),
            new Point2D(1822.1405384897,1625.5652334135),
            new Point2D(1823.2050807569,1586.6025403784) //23
        };
        public cSeqCalibrationProcessing(string pSequenceName) : base(pSequenceName, 0)
        {
            RunMode = eRunMode.Always;

            cSequenceProc.Instance.VisionReceiveEvent += Instance_VisionReceiveEvent;
        }

        public void Instance_VisionReceiveEvent(object sender, cCTRComBase e)
        {
            if (e is cCTRComMessages.FromControl.RequestTrigger trigger)
            {
                if(trigger.Command == "Trigger")
                {
                    if(trigger.FuncParam.Process == "Calibration") cSequenceProc.Instance.IsCalibMode = true;
                    else cSequenceProc.Instance.IsCalibMode = false;
                }
            }
            else if (e is cCTRComMessages.FromControl.ResponseRobotStatus robot)
            {
                if (robot.Command == "RobotStatus")
                {
                    if (robot.RobotStatusParam.StatusMove == "MoveComp")
                    {
                        mRobotMoveComp = true;
                        string[] _splits = robot.RobotStatusParam.RobotPosition.Split(',');
                        if (_splits.Length == 4) return;
                        if (int.TryParse(_splits[0], out int _idxPos) && _idxPos == mIndexCalib)
                        {
                            mRobotCurrentPos[mIndexCalib] = new Pose2D(double.Parse(_splits[1]), 
                                                                       double.Parse(_splits[2]), 
                                                                       double.Parse(_splits[3]));
                        }
                    }
                    else if(robot.RobotStatusParam.StatusMove == "Reset")
                    {
                        ResetCalibVision();
                        ResetHomeSequence();
                    }
                }
            }
        }
        public override void LoadParameters()
        {
            try
            {
                cPopupEfectMessage.AddMessage("3D PARAMETER LOADING...");

                int currentRcpNumber = cParameter.Instance.GetEQP(cParams.eEquipment.WORK_RECIPE);

                mImageDir = cParameter.Instance.Get(cParams.eEquipment.IMAGE_DIRECTORY);

                mLowMatchingRate = cParameter.Instance.Get(cParams.cRcp.eDefault.MATCHING_RATE);

                if (Directory.Exists(mImageDir) == false) Directory.CreateDirectory(mImageDir);
            }
            catch (Exception ex) { }
            finally 
            {
                cPopupEfectMessage.ClearMessage("3D PARAMETER LOADING...");
            }
        }
        public void SetToolBlock(CogToolBlock pToolBlock)
        {

            mToolBlock = pToolBlock;
            mToolBlock.Ran += mToolBlock_Ran;
        }

        private void mToolBlock_Ran(object sender, EventArgs e)
        {
            ;
        }

        public override void ImmediateStop()
        {

            cPopupEfectMessage.ClearMessage();
            base.ImmediateStop();
        }
        public bool ReceiverDataImage(cImageInfo pImageData)
        {
            mImageList.Enqueue(pImageData);
            return true;
        }
        private void SendToControl(cCTRComBase pMsg)
        {
            cSequenceProc.Instance.SendToControl(pMsg);
        }
        private void SendRequestRobotMove(int pRobotIndex, Pose2D pRbOffset )
        {
            cCTRComMessages.FromVision.RequestRobotStatus request = new cCTRComMessages.FromVision.RequestRobotStatus()
            {
                RobotStatusParam = new cCTRComMessages.FromControl.ResponseRobotStatusParam
                {
                    RobotPosition = $"{pRobotIndex}, {pRbOffset.X}, {pRbOffset.Y}, {pRbOffset.AngleDeg}",
                    StatusMove = "MoveCalibration",

                }
                
            };
            SendToControl(request);
        }
        private void SendVisionReady(bool pIsReady)
        {
            cCTRComMessages.FromVision.ResponseStatus status = new cCTRComMessages.FromVision.ResponseStatus()
            {
                IsReady = pIsReady,
                IsBusy = !pIsReady,
                IsAuto = true,
                Meassage = "CalibrationMode"
            };
            SendToControl(status);
        }
        private void SendVisionFinish(bool pIsReady)
        {
            cCTRComMessages.FromVision.ResponseStatus status = new cCTRComMessages.FromVision.ResponseStatus()
            {
                IsReady = pIsReady,
                IsBusy = !pIsReady,
                IsAuto = true,
                Meassage = "CalibrationFinish"
            };
            SendToControl(status);
        }
        public void ResetCalibVision( )
        {
            mIndexCalib = 0;
        }
        private void RunToolBlock(cImageInfo pImageInfo, int pRunMode, int pIndexRobot, Pose2D pRobotPos)
        {
            try
            {
                ICogImage _image = pImageInfo.Image;

                bool ok; double score; string error;
                if (mToolBlock == null) throw new InvalidOperationException("ToolBlock not loaded");
                // VisionPro 9.x CogImage8Grey supports Bitmap input; ensure camera outputs Mono8.
                //using (var grey = new Bitmap(bitmap.Width, bitmap.Height, System.Drawing.Imaging.PixelFormat.Format24bppRgb))
                //{
                //    using (var g = Graphics.FromImage(grey)) g.DrawImageUnscaled(bitmap, 0, 0);
                //mToolBlock.Inputs["InputImage"].Value = new CogImage24PlanarColor(_image);
                mToolBlock.Inputs["InputImage"].Value = _image;
                mToolBlock.Inputs["RunMode"].Value = pRunMode;
                mToolBlock.Inputs["RobotStep"].Value = pIndexRobot;
                mToolBlock.Inputs["RobotPos"].Value = $"{pRobotPos.X},{pRobotPos.Y},{pRobotPos.T}";
                //}
                mToolBlock.Run();
                if (mToolBlock.RunStatus.Result != CogToolResultConstants.Accept)
                    throw new InvalidOperationException("Vision run failed: " + mToolBlock.RunStatus.Message);
                //ok = Convert.ToBoolean(mToolBlock.Outputs["IsOK"].Value);
                //score = Convert.ToDouble(mToolBlock.Outputs["Score"].Value);
                //error = Convert.ToString(mToolBlock.Outputs["ErrorCode"].Value);
            }
            catch (Exception e) { }
        }
        private async Task RunToolBlockAsync(cImageInfo pImageInfo, int pRunMode, int pIndexRobot, Pose2D pRobotPos)
        {
            if (mIsWaitTookBlockRunFinish == false)
            {
                mIsWaitTookBlockRunFinish = true;
                await mToolBlockSemaphore.WaitAsync();

                var sw = Stopwatch.StartNew();
                try
                {
                    await Task.Run(() =>
                    {
                        RunToolBlock(pImageInfo, pRunMode, pIndexRobot, pRobotPos);
                        mIsWaitTookBlockRunFinish = false;
                        sw.Stop();
                    });
                }
                finally
                {
                    mToolBlockSemaphore.Release();
                }
                
            }
        }
        public void ResetHomeSequence(eAlarm pAlarm = eAlarm.None)
        {
            cPopupEfectMessage.ClearMessage();
            if (pAlarm != eAlarm.None)
            {
                SetSequenceAlarm(pAlarm);
            }
            ImmediateStop();
            Reset();
        }
        //private void SendResult(ResponseTrigger pResult)
        //{
        //    mSemaphore.Wait();

        //    cSequenceProc.Instance.CtrCom.SendMessage(pResult);



        //    cDBHistoryResultProc.cData data = new cDBHistoryResultProc.cData()
        //    {
        //        InnerID = mInnerID,
        //        ReelID = mCellID,
        //        //ReelStartTime = $"{mReelStartTime:yyyy-MM-dd HH:mm:ss}",
        //        InspectionType = "3D",
        //        //Number = pResult.Number.ToString(),
        //        Result = pResult.Result,
        //        //NgCode = pResult.NgCode.ToString(),
        //        //NgText = pResult.NgText,

        //    };

        //    cDBHistoryResultProc.Instance.AddData(data);
        //    mSemaphore.Release();
        //}
       
        public override void RunMethod()
        {
            if (RunState == eRunState.Stop) return;
            if (MustStop)
            {
                cPopupEfectMessage.ClearMessage();
                ImmediateStop();
                Reset();
                return;
            }

            switch (Step)
            {
                case eStep.READY:
                    break;
                case eStep.INIT:
                    LoadParameters();
                    NextStep();
                    break;

                case eStep.CHECK_CALIB_MODE:
                    if (cSequenceProc.Instance.IsCalibMode)
                    {
                        ResetCalibVision();
                        SendVisionReady(true);
                        NextStep();
                    }
                    break;
                case eStep.CHECK_CALIB_START:
                    SendRequestRobotMove(mIndexCalib, mRobotOffsets[mIndexCalib]);
                    NextStep();
                    break;

                case eStep._CALIB_MODE_WAIT_POS_ROBOT:
                    if (mRobotMoveComp)
                    {
                        mRobotMoveComp = false;
                        NextStep();
                    }
                    break;

                case eStep._CALIB_MODE_WAIT_TRIGGER:
                    if (mImageList.Count > 0)
                    {
                        if (mImageList.TryDequeue(out mImageInfo))
                        {
                            mTaskToolBlockRun = RunToolBlockAsync(mImageInfo, 0, mIndexCalib, mRobotCurrentPos[mIndexCalib]);
                            NextStep();
                        }
                    }
                    break;
                case eStep._CALIB_MODE_MASTER_CHECK:
                    //Task _tast = RunToolBlockAsync(mImageInfo, 0, mIndexCalib, mRobotCurrentPos[mIndexCalib]);
                    if(mTaskToolBlockRun.IsCompleted && !mIsWaitTookBlockRunFinish) NextStep();
                    break;
                case eStep._CALIB_MODE_MASTER_WAIT:
                    NextStep();
                    break;

                case eStep._CALIB_MODE_SEND_DATA:
                    NextStep();
                    break;
                case eStep._CALIB_MODE_MOVE:
                    //Send robot Move
                    if (!mFinishCalib)
                    {
                        mIndexCalib++;
                        JumpStep(eStep.CHECK_CALIB_START);
                    }
                    else
                    {
                        JumpStep(eStep._CALIB_MODE_SEND_FINISH);
                    }
                    break;
                case eStep._CALIB_MODE_SEND_FINISH:
                    SendVisionFinish(true);
                    NextStep();
                    break;

                case eStep._CALIB_MODE_CHECK_DATA:
                    NextStep();
                    break;
                case eStep._CALIB_MODE_SAVE_DATA:
                    {
                        //var response = new ResponseInsp3DStartTrigger();
                        //{
                        //    response.ErrorMessage = LastErrorMessage;
                        //}
                        //cSequenceProc.Instance.CtrCom.SendMessage(response);
 
                        Reset();
                    }
                    break;

            }
        }


    }
}
