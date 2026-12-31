using System;
using VisionBase;
using FlowChartPanel;

namespace IO
{
    public partial class cActionProc
    {
        #region # MAKE ACTION 
        private static cFunction AddOutAction(cFunction pFun, eIOBoard pBoard, eParts pPart, bool pIsOn, params Enum[] pOn)
        {
            foreach (Enum on in pOn)
            {
                pFun.Items.Add(new cOutSignalDataItem(pBoard, pPart, on, pIsOn));
            }

            return pFun;
        }

        private static cFunction AddInAction(cFunction pFun, eIOBoard pBoard, eParts pPart, bool pIsOn, params Enum[] pOn)
        {
            foreach (Enum on in pOn)
            {
                pFun.Items.Add(new cInSignalDataItem(pBoard, pPart, on, pIsOn));
            }

            return pFun;
        }

        private static cFunction MakeCylinderAction(cFunction pFun, eIOBoard pBoard, eParts pPart, Enum pYOn, Enum pYOFF, Enum pXOn = null, Enum pXOFF = null)
        {
            pFun.Items.Add(new cOutSignalDataItem(pBoard, pPart, pYOn, true));
            pFun.Items.Add(new cOutSignalDataItem(pBoard, pPart, pYOFF, false));

            if (pXOn != null) pFun.Items.Add(new cInSignalDataItem(pBoard, pPart, pXOn, true));
            if (pXOFF != null) pFun.Items.Add(new cInSignalDataItem(pBoard, pPart, pXOFF, false));

            return pFun;
        }


        private static cFunction MakeCylinderVacuumAction(cFunction pFun, eIOBoard pBoard, eParts pPart, bool pIsOn, Enum pYOn, Enum pYOFF, Enum pXOn)
        {
            if (pIsOn)
            {
                pFun.Items.Add(new cOutSignalDataItem(pBoard, pPart, pYOn, true));
                pFun.Items.Add(new cOutSignalDataItem(pBoard, pPart, pYOFF, false));
                pFun.Items.Add(new cInSignalDataItem(pBoard, pPart, pXOn, true));
                pFun.Items.Add(new cWait(200));
            }
            else
            {
                pFun.Items.Add(new cOutSignalDataItem(pBoard, pPart, pYOFF, true));
                pFun.Items.Add(new cOutSignalDataItem(pBoard, pPart, pYOn, false));
                pFun.Items.Add(new cInSignalDataItem(pBoard, pPart, pXOn, false));
                pFun.Items.Add(new cWait(200));
                pFun.Items.Add(new cOutSignalDataItem(pBoard, pPart, pYOFF, false));
            }
            return pFun;
        }

        private static cFunction MakeCylinderVacuumAction(cFunction pFun, eIOBoard pBoard, eParts pPart, bool pIsOn, Enum[] pYOn, Enum[] pYOFF, Enum[] pXOn)
        {
            if (pIsOn)
            {
                AddOutAction(pFun, pBoard, pPart, true, pYOn);
                AddOutAction(pFun, pBoard, pPart, false, pYOFF);
                AddInAction(pFun, pBoard, pPart, true, pXOn/*[0]*/);
                pFun.Items.Add(new cWait(100));
            }
            else
            {
                AddOutAction(pFun, pBoard, pPart, true, pYOFF);
                AddOutAction(pFun, pBoard, pPart, false, pYOn);
                AddInAction(pFun, pBoard, pPart, false, pXOn);
                pFun.Items.Add(new cWait(200));
                AddOutAction(pFun, pBoard, pPart, false, pYOFF);
            }
            return pFun;
        }
        #endregion

        private static void InitializeAction()
        {
            //eParts part = eParts.ROBOT;
            //eAction actionEnum = eAction.CARRIER_CLMAP;
            //cFunction on = new cFunction(actionEnum.ToString());
            //cFunction off = new cFunction(actionEnum.ToString());

            //on  = MakeCylinderAction(new cFunction(actionEnum.ToString()), eIOBoard.Net, part, eY.ROBOT_CLAMP1   , eY.ROBOT_UNCLAMP1 , eX.ROBOT_CLAMP_SS1   , eX.ROBOT_UNCLAMP_SS1 );
            //on  = MakeCylinderAction(on                                  , eIOBoard.Net, part, eY.ROBOT_CLAMP2   , eY.ROBOT_UNCLAMP2 , eX.ROBOT_CLAMP_SS2   , eX.ROBOT_UNCLAMP_SS2 );
            //off = MakeCylinderAction(new cFunction(actionEnum.ToString()), eIOBoard.Net, part, eY.ROBOT_UNCLAMP1 , eY.ROBOT_CLAMP1   , eX.ROBOT_UNCLAMP_SS1 , eX.ROBOT_CLAMP_SS1   );
            //off = MakeCylinderAction(off                                 , eIOBoard.Net, part, eY.ROBOT_UNCLAMP2 , eY.ROBOT_CLAMP2   , eX.ROBOT_UNCLAMP_SS2 , eX.ROBOT_CLAMP_SS2   );
            //mActions.Add(actionEnum, new cActionItem(on.Name, on, off));

        }


    }
}
