using Cognex.VisionPro;
using Drv.Control;
using Drv.Log;
using Drv.OpenCv;
using Drv.Util;
using ImageDisplayPlus;
using ProjectCommon.Points;
using RobotVision;
using Sequence;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using VisionBase._Comunication_CTR;
using VisionBase.Database;
using static Drv.OpenCv.cImageProc;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;
using static VisionBase.cSeqGetImageProcessing;

namespace VisionBase
{

    public class cSeqGetImageProcessing : cSequenceBase<eStep>, ISequence
    {
        #region < Step >
        public enum eStep
        {
            READY,
            INIT,
            START,
            START_TRIGGER,
            _START_TRIGGER_WAIT,
            _START_TRIGGER_SEND_START,
            _START_TRIGGER_LIGHT_ON,
            _START_TRIGGER_LIGHT_ON_WAIT,
            _START_TRIGGER_CAMERA_CHECK,
            _START_TRIGGER_CAMERA_TRIGGER,
            __START_TRIGGER_CAMERA_TRIGGER_WAIT,
            _START_TRIGGER_READ_IMAGE,
            __START_TRIGGER_READ_IMAGE_WAIT,
            _START_TRIGGER_SEND_COMPLETE,
            IMAGE_SEND_IMAGE_TO_INSP,


        }
        #endregion

        public string LastErrorMessage = string.Empty;
        private bool mUseImageSave = false;
        private int mLightValue = 255;
        private int mExposureValue = 10;
        private cImageInfo mImageInfo;
        private string mImageTimeStamp = DateTime.Now.ToString("yyMMddHHmmssff");
        public string mImageForderName = string.Empty;
        string mImagePath = string.Empty;
        public bool mIsCameraConnect
        {
            get { return false; }
        }

        public bool mReady
        {
            get
            {
                return Step == eStep._START_TRIGGER_WAIT;
            }
        }
        public cSeqGetImageProcessing(string pSequenceName) : base(pSequenceName, 0)
        {
            RunMode = eRunMode.Always;
        }
        public override void LoadParameters()
        {
            try
            {
                cPopupEfectMessage.AddMessage("2D PARAMETER LOADING...");
                cGlobal.mCurrentRcp = cParameter.Instance.GetEQP(cParams.eEquipment.WORK_RECIPE);

                mLightValue = cParameter.Instance.Get(cParams.cRcp.eDefault.LIGHT_VALUE);
                mExposureValue = cParameter.Instance.Get(cParams.cRcp.eDefault.EXPOSURE_VALUE);

                mImageForderName = cParameter.Instance.Get(cParams.eEquipment.IMAGE_DIRECTORY);

                if (Directory.Exists(mImageForderName) == false) Directory.CreateDirectory(mImageForderName);
                mUseImageSave = cParameter.Instance.Get(cParams.eEquipment.USE_SAVE_ORIGINAL_IMAGE);
                mImageInfo = new cImageInfo();
                mImageInfo.InnerID = DateTime.Now.ToString("yyMMddHHmmss");
                mImageInfo.CellID = DateTime.Now.ToString("yyMMddHHmmss");
                cSequenceProc.Instance.VisionReceiveEvent += Instance_VisionReceiveEvent;
                // load vvp file inspection 
            }
            catch (Exception) { }
            finally
            {
                cPopupEfectMessage.ClearMessage("2D PARAMETER LOADING...");
            }


        }

        public void Instance_VisionReceiveEvent(object pSender, cCTRComBase pMsg)
        {
            if (pMsg is cCTRComMessages.FromControl.RequestTrigger trigger)
            {
                mImageInfo = new cImageInfo();
                if (mReady)
                {
                    mImageInfo.Camera = SequenceName;
                    mImageInfo.InnerID = trigger.FuncParam.InnerID;
                    mImageInfo.CellID  = trigger.FuncParam.CellID;
                    mImageInfo.Process = trigger.FuncParam.Process;
                    mImageInfo.FileNameSrc = trigger.SaveParam.FileName;
                    mImageInfo.TimeStart = DateTime.Now;
                    NextStep();
                }
                else
                {
                    var response = new cCTRComMessages.FromVision.ResponseStatus()
                    {
                        IsReady = false,
                        IsBusy = true,
                        Meassage = "DO NOT PROCESS NOW IS RUNNING",

                    };
                    cSequenceProc.Instance.CtrCom.SendMessage(response);
                }
            }
        }

        public override void ImmediateStop()
        {
            cPopupEfectMessage.ClearMessage();
            base.ImmediateStop();
        }

        private void ResetHomeSequence(eAlarm pAlarm = eAlarm.None)
        {
            cPopupEfectMessage.ClearMessage();
            if (pAlarm != eAlarm.None)
            {

                SetSequenceAlarm(pAlarm);
            }
            ImmediateStop();
            Reset();
        }
        //private void OpenFolder()
        //{
        //    using (var dialog =
        //        new System.Windows.Forms.FolderBrowserDialog())
        //    {
        //        if (dialog.ShowDialog() !=
        //            System.Windows.Forms.DialogResult.OK)
        //            return;

        //        mImageForderName = dialog.SelectedPath;
        //    }

        //    ImageFiles.Clear();

        //    foreach (string file in
        //             _imageService.GetImageFiles(FolderPath))
        //    {
        //        ImageFiles.Add(file);
        //    }

        //    SelectedIndex = ImageFiles.Count > 0 ? 0 : -1;
        //}

        private string LoadSelectedImage()
        {
            using (var dialog =
                new System.Windows.Forms.OpenFileDialog())
            {
                if (dialog.ShowDialog() !=
                    System.Windows.Forms.DialogResult.OK)
                    return string.Empty;
                return dialog.FileName;
                //mImageForderName = dialog.SelectedPath;
            }
        }

        public ICogImage LoadImage(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException(
                    "Image not found.", filePath);

            using (var bitmap = new System.Drawing.Bitmap(filePath))
            {
                if (bitmap.PixelFormat ==
                    System.Drawing.Imaging.PixelFormat.Format8bppIndexed)
                {
                    return new CogImage8Grey(bitmap);
                }

                return new CogImage8Grey(bitmap);
            }
        }
        //private void SendResult(ReultInsp pResult)
        //{
        //    mSemaphore.Wait();

        //    cSequenceProc.Instance.CtrCom.SendMessage(pResult);

        //    List<string> imageNamePath = new List<string>();

        //    for (int i = 0; i < mReadImagesBrightenessNormal.Length; i++)
        //    {
        //        imageNamePath.Add($@"{mImageDir}\{mImageTimeStamp}_{mMemoryNames[i]}.jpg");
        //    }

        //    List<string> cropImageNamePath = new List<string>();

        //    for (int i = 0; i < mReadImagesBrightenessNormal.Length; i++)
        //    {
        //        cropImageNamePath.Add($@"{mImageDir}\{mImageTimeStamp}_{mMemoryNames[i]}_{pResult.Number}.jpg");
        //    }

        //    cDBHistoryResultProc.cData data = new cDBHistoryResultProc.cData()
        //    {
        //        InnerID = mInnerID,
        //        ReelID = mCellID,
        //        ReelStartTime = $"{mReelStartTime:yyyy-MM-dd HH:mm:ss}",
        //        InspectionType ="2D",
        //        Number = pResult.Number.ToString(),
        //        Result = pResult.Result,
        //        NgCode = pResult.NgCode.ToString(),
        //        NgText = pResult.NgText,
        //        ImageName = string.Join(",", imageNamePath),
        //        CropImageName = string.Join(",", cropImageNamePath),
        //    };

        //    cDBHistoryResultProc.Instance.AddData(data);
        //    mSemaphore.Release();
        //}

        //private void SendInspResponseMessage(string pMsg = null)
        //{
        //    var response = new ResponseInsp3DStartTrigger()
        //    {
        //        ErrorMessage = pMsg,
        //    };
        //    cSequenceProc.Instance.CtrCom.SendMessage(response);
        //}
        
        private void SendToControl(cCTRComBase pMsg)
        {
            cSequenceProc.Instance.SendToControl(pMsg);
        }
        private bool SendImageToCalibration(cImageInfo pImageInfo)
        {

            return cSequenceProc.Instance.SeqCalibProcess.ReceiverDataImage(pImageInfo);
        }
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
                    LoadParameters();
                    break;
                case eStep.INIT:
                    LastErrorMessage = "";
                    LoadParameters();
                    cSequenceProc.Instance.IsCalibMode = true;
                    NextStep();
                    break;
                case eStep.START:
                    mImageInfo = null;
                    NextStep();
                    break;
                case eStep.START_TRIGGER:
                    NextStep();
                    break;
                case eStep._START_TRIGGER_WAIT:
                    break;

                case eStep._START_TRIGGER_SEND_START:
                    cCTRComMessages.FromVision.ResponseTrigger response = new cCTRComMessages.FromVision.ResponseTrigger()
                    {
                        Camera = mImageInfo.Camera,
                        Accepted = true,
                        Status = "TRIGGER"
                    };
                    SendToControl(response);
                    NextStep();
                    break;

                case eStep._START_TRIGGER_LIGHT_ON:
                    NextStep();
                    break;

                case eStep._START_TRIGGER_LIGHT_ON_WAIT:
                    NextStep();
                    break;

                case eStep._START_TRIGGER_CAMERA_CHECK:
                    if(mIsCameraConnect) JumpStep(eStep._START_TRIGGER_CAMERA_TRIGGER);
                    else JumpStep(eStep._START_TRIGGER_READ_IMAGE);
                    break;

                case eStep._START_TRIGGER_CAMERA_TRIGGER:
                    NextStep();
                    break;

                case eStep.__START_TRIGGER_CAMERA_TRIGGER_WAIT:
                    JumpStep(eStep._START_TRIGGER_SEND_COMPLETE);
                    break;


                case eStep._START_TRIGGER_READ_IMAGE:
                    mImagePath = cDialogHelper.SelectImageFileSTA();
                    if (mImagePath != string.Empty)
                    {
                        mImageInfo.Image = LoadImage(mImagePath);
                        NextStep();
                    }
                    break;


                case eStep.__START_TRIGGER_READ_IMAGE_WAIT:
                    JumpStep(eStep._START_TRIGGER_SEND_COMPLETE);
                    break;

                case eStep._START_TRIGGER_SEND_COMPLETE:
                    NextStep();
                    break;
                case eStep.IMAGE_SEND_IMAGE_TO_INSP:
                    if (cSequenceProc.Instance.IsCalibMode)
                    {
                        if (SendImageToCalibration(mImageInfo)) JumpStep(eStep.START);
                    }
                    else
                    {
                        if (SendImageToCalibration(mImageInfo)) JumpStep(eStep.START);
                    }
                        break;
            }
        }
    }
    
}
