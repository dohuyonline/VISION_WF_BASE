using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.Threading.Tasks;
using IO;
using IO.UserDefine.Address;
using MotionController;
using SignalController;

namespace VisionBase
{
    public partial class cSequenceProc
    {
        public bool IsManualSequenceMode { get; internal set; }

        private void CSequenceProc_OutBitStateChangeEvent(cOutputBitBeforeChangeEventArg pArg)
        {
            string msg = "";

            if (Instance.RunMode == eRunMode.Manual)
            {
                if (Enum.TryParse(pArg.Signal.Key, out eY door))
                {
                    if (door == eY.FRONT_SLIDE_DOOR_OPEN && pArg.NewState == false && cIO.Instance.Get(eX.FRONT_SLIDE_DOOR_OPEN_CHECK)) pArg.IsCancel = true;
                }
            }


            if (RunMode != eRunMode.Auto && string.IsNullOrWhiteSpace(msg) == false)
            {
                _ = Task.Run(() =>
                {
                    cPopupMsgBox.Show(msg);
                });
            }
        }

        #region # AXES SAFETY #

        private void Axis_BeforeMoveEvent(IAxis pSender, cMoveEventArg e)
        {


        }

        #endregion
    }
}
