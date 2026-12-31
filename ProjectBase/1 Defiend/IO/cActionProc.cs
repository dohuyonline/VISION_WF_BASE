using System;
using System.Collections.Generic;

using FlowChartPanel;
using IO.UserDefine.Address;
using SignalController.Attributes;

namespace IO
{
    public partial class cActionProc
    {
        public enum eState
        {
            IDLE                 = 0x00,
            RUNNING              = 0x01,
            RUN_ON               = 0x02 | 0x01,
            RUN_OFF              = 0x04 | 0x01,
            COMPLETE             = 0x10,
            INPUT_TIME_OUT_ERROR = 0x20 | 0x10,

        }

        private static readonly Dictionary<eAction, cActionItem> mActions = new Dictionary<eAction, cActionItem>();

        public static void ClearAction()
        {
            mActions.Clear();
        }

        public static void AddAction(eAction pKey, cActionItem pAction)
        {
            mActions.Add(pKey, pAction);
        }

        private static void SetGroupNameSync(cSaveFunctionData pData)
        {
            if(pData == null) return;
            foreach (var item in pData.Items)
            {
                switch (item.Type)
                {

                    case eItemType.SetOutput:
                        if (Enum.TryParse<eY>(item.DataString[1], out eY OutDefineEnum))
                            item.DataString[3] = cAddressAttribute.GetAttribute(OutDefineEnum).GroupName;

                        break;

                    case eItemType.GetInput:
                        if (Enum.TryParse<eX>(item.DataString[1], out eX inDefineEnum))
                            item.DataString[4] = cAddressAttribute.GetAttribute(inDefineEnum).GroupName;
                        break;
                }
            }
        }
        public static bool Initialize()
        {
            mActions.Clear();
            InitializeAction();

            foreach (eAction action in Enum.GetValues(typeof(eAction)))
            {
                if(mActions.ContainsKey(action) == false)
                {
                    cFunction on = new cFunction(action.ToString());
                    on.Items.Add(new cWait(500));

                    cFunction off = new cFunction(action.ToString());
                    off.Items.Add(new cWait(500));
                    mActions.Add(action, new cActionItem(on.Name, on, off));
                }
            }
            return true;

        }


        public static cFlowItem GetCurrentItem(eAction pAction, bool pOn)
        {

            return mActions[pAction].GetCurrentItem(pOn);
        }
        public static eState Run(eAction pAction, bool pOn)
        {
            return mActions[pAction].Run(pOn);
        }

        public static void Reset(eAction pAction)
        {
            mActions[pAction].Reset();
        }

        public static void ResetAll()
        {
            foreach(var action in mActions)
            {
                action.Value.Reset();
            }
        }

        public static cActionItem Get(eAction pAction)
        {
            if(mActions.ContainsKey(pAction) == false) return null;
            return mActions[pAction];
        }
    }
}
