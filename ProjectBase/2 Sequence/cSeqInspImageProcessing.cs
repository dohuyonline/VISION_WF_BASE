using Cognex.VisionPro;
using Cognex.VisionPro.ToolBlock;
using Drv.Control;
using Drv.Log;
using Drv.OpenCv;
using Drv.Util;
using ImageDisplayPlus;
using ProjectCommon.Points;
using Sequence;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using VisionBase._Comunication_CTR;
using static Drv.OpenCv.cImageProc;
using static VisionBase.cSeqInspImageProcessing;

namespace VisionBase
{

    public class cSeqInspImageProcessing : cSequenceBase<eStep>, ISequence
    {
        #region < Step >
        public enum eStep
        {
            READY,
            INIT,
            START,
            //
            INSP,
            _INSP_CHECK_IMAGE,
            _INSP_CHECK_INFO,
            _INSP_VPP_RUN,
            _INSP_VPP_WAIT,
            _INSP_SEND_RESULT,
            _INSP_FINISH,

        }
        #endregion

        private string FileDest = @"D:\Image3D";

        private bool mUseImageSave = false;
        private Size mCropSize;
        private string mInnerID;
        private string mCellID;
        // Image save tasks are created from several worker threads. Keep the
        // collection protected so a resize/enumeration cannot race with Add().
        private readonly List<Task> mImageSaveTask = new List<Task>();
        private readonly object mImageSaveTaskLock = new object();
        public CogToolBlock mToolBlock;
        public cSeqInspImageProcessing(string pSequenceName) : base(pSequenceName, 0)
        {
            RunMode = eRunMode.Always;
        }
        public override void LoadParameters()
        {
            try
            {
                cPopupEfectMessage.AddMessage("INSP PARAMETER LOADING...");
                cGlobal.mCurrentRcp = cParameter.Instance.GetEQP(cParams.eEquipment.WORK_RECIPE);
                cSequenceProc.Instance.SeqGetImage.mImageForderName = cParameter.Instance.Get(cParams.eEquipment.IMAGE_DIRECTORY);

                if (Directory.Exists(FileDest) == false) Directory.CreateDirectory(FileDest);

                mInnerID = DateTime.Now.ToString("yyMMddHHmmss");
                mCellID = DateTime.Now.ToString("yyMMddHHmmss");
                // load vvp file inspection 
            }
            catch (Exception) { }
            finally
            {
                cPopupEfectMessage.ClearMessage("INSP PARAMETER LOADING...");
            }


        }
        public void SetToolBlock(CogToolBlock pToolBlock)
        {

            mToolBlock = pToolBlock;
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

        private void CtrCom_MessageReceiveEvent(object sender, cCTRComBase e)
        {
            if (e is cCTRComMessages.FromControl.RequestTrigger trigger)
            {

                if (IsStopped)
                {
                    mInnerID = trigger.FuncParam.InnerID;
                    mCellID = trigger.FuncParam.CellID;

                    //DateTime.TryParseExact(trigger.ReelStartTime, "yyyyMMddHHmmssfff", CultureInfo.CurrentCulture, DateTimeStyles.None, out DateTime startTIme);
                    //mReelStartTime = startTIme;

                    //if (string.IsNullOrWhiteSpace(trigger.FuncParam.InnerID)) SendInspResponseMessage("INNER ID CANNOT NULL");
                    //if (string.IsNullOrWhiteSpace(trigger.FuncParam.ReelID)) SendInspResponseMessage("REEL ID CANNOT NULL");
                    //if (string.IsNullOrWhiteSpace(trigger.FuncParam.ReelStartTime)) SendInspResponseMessage("START TIME CANNOT NULL");

                    //int.TryParse(trigger.PartStartNumber, out int start);
                    //int.TryParse(trigger.PartEndNumber,out int end);

                    
                    //mStartIndex = start;
                    //mEndIndex = end;
                    StartSequence();
                }
                else
                {
                    //var response = new ResponseTrigger()
                    //{
                    //    ErrorMessage = "DO NOT PROCESS NOW IS RUNNING",

                    //};
                    //cSequenceProc.Instance.CtrCom.SendMessage(response);
                }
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

                case eStep.START:
                    NextStep();
                    break;

                //case eStep.INSP:
                //    if (CheckStepTimeOut(5000))
                //    {
                //        LastErrorMessage = "GRAP FAILED";
                //        JumpStep(eStep.RESULT_SEND_TO_CONTROL);
                //    }
                //    break;

                //case eStep.START_GRAP_WITH_BACK_LIGH:
                //    NextStep();
                //    break;

                //case eStep.START_GRAP:
                //    NextStep();
                //    break;

                //case eStep.IMAGE_PROCESS:
                //    if(UseSplitImage)
                //    {
                //        _ = Task.Run(()=>{ 
                //        ImageReadEvent?.Invoke(this, mReadImagesBrightenessNormal[0]);
                //        });
                //        JumpStep(eStep.RESULT_SEND_TO_CONTROL);
                //    }
                //    else if (mCurLightLevel == eBrightenessLevel.HIGH)
                //    {
                //        NextStep();
                //    }
                //    else
                //    {
                //        NextStep();
                //        mStepTasks.Add(Task.Run(() =>
                //        {
                //            FindModel();
                //        }));
                //    }
                //    break;

                //case eStep._WAIT_IMAGE_PROCESS:
                //    if (CheckStepTimeOut(20000))
                //    {
                //        LastErrorMessage = "IMAGE FIND FAILED";
                //        JumpStep(eStep.RESULT_SEND_TO_CONTROL);
                //    }
                //    break;




                //case eStep.WRITE_SHARED_IMAGE:
                //    NextStep();
                //    //mStepTasks.Add(Task.Run(() =>
                //    //{
                //    //    WriteSharedMemory();
                //    //}));
                //    break;


                //case eStep._WAIT_WRITE_SHARED_IMAGE:
                //    NextStep();
                //    if (CheckStepTimeOut(5000))
                //    {
                //        LastErrorMessage = "IMAGE WRITE FAILED";
                //        JumpStep(eStep.RESULT_SEND_TO_CONTROL);
                //    }
                //    break;


                //case eStep.SEND_INSP_START:

                //    //if (cSequenceProc.Instance.SdcCom.IsConnected == false)
                //    //{
                //    //    JumpStep(eStep.RESULT_SEND_TO_CONTROL);
                //    //}
                //    //else
                //    //{
                //    //    List<string> memoryNameList = new List<string>();

                //    //    memoryNameList.Add("REF_WITH_BL");

                //    //    if (mUseBrightnessExposure2Step)
                //    //    {
                //    //        memoryNameList.AddRange(mMemoryNames.Select(name => name + "_HIGH"));
                //    //        memoryNameList.AddRange(mMemoryNames.Select(name => name + "_LOW"));
                //    //    }
                //    //    else
                //    //    {
                //    //        memoryNameList.AddRange(mMemoryNames);
                //    //    }

                //    //    //var startRequest = new InspStartRequest()
                //    //    //{
                //    //    //    InspType = "2D",
                //    //    //    RecipeId = mCurrentRcpNumber,
                //    //    //    ImageWidth = mCropSize.Width,
                //    //    //    ImageHeight = mCropSize.Height,
                //    //    //    TapeCounts = mPartMaxCount,
                //    //    //    Numbers = mIndexResults.Select(p => p.Index).ToArray(),
                //    //    //    SharedMemoryCounts = mPartMaxCount,
                //    //    //    DataTypeLength = mPartMaxCount,
                //    //    //    ImageAddress = memoryNameList.ToArray(),
                //    //    //};
                //    //    //cSequenceProc.Instance.SdcCom.SendMessage(startRequest);
                //    //    NextStep();
                //    //}
                //    break;

                //case eStep._WAIT_INSP_START_RESPONSE:
                //    if (CheckStepTimeOut(1000))
                //    {
                //        LastErrorMessage = "INSPECTION START TIME OVER";
                //        JumpStep(eStep.RESULT_SEND_TO_CONTROL);
                //    }
                //    break;


                //case eStep.RESULT_SEND_TO_CONTROL:
                //    {
                //        //cSequenceProc.Instance.LightCtrl.SentSetOnOff("CH01", false);
                //        //if (Task.WaitAll(mStepTasks.ToArray(), 1))
                //        //{
                          
                //        //    var response = new ResponseVisionStartTrigger()
                //        //    {
                //        //        ErrorMessage = LastErrorMessage,
                //        //    };
                //        //    cSequenceProc.Instance.CtrCom.SendMessage(response);
                //        //    Reset();
                //        //}

                //        //Task[] imageSaveTasks = TakeImageSaveTasks();
                //        //try
                //        //{
                //        //    Task.WaitAll(imageSaveTasks);
                //        //}
                //        //finally
                //        //{
                //        //    for (int i = 0; i < imageSaveTasks.Length; i++)
                //        //    {
                //        //        imageSaveTasks[i]?.Dispose();
                //        //    }
                //        //}
                //    }
                //    break;

            }
        }
    }
}
