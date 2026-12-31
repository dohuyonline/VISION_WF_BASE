using System;

namespace VisionBase
{
    public class cGlobalEvents
    {
        public delegate void VoidEventHandler();
        public delegate void LoginEventHandler(eAccessLevel pLevel);

        public static event LoginEventHandler LoginEvent;
        public static void SetLoginEvent(eAccessLevel pLevel)
        {
            LoginEvent?.Invoke(pLevel);
        }

        public delegate void ValidationFailEventHandler(string pType, string pId);

        public static event ValidationFailEventHandler ValidationFailEvent;
        public static void SetValidationFailEvent(string pType, string pId)
        {
            ValidationFailEvent?.Invoke(pType, pId);
        }

        public static event VoidEventHandler RecipeSelectedEvent;
        public static void SetRecipeSelectedEvent()
        {
            RecipeSelectedEvent?.Invoke();
        }

        public static event VoidEventHandler LoadAxisHomeDataEvent;
        public static void LoadAxisHomeData()
        {
            LoadAxisHomeDataEvent?.Invoke();
        }

        public static event VoidEventHandler LoadInputDataEvent;
        public static void LoadInputData()
        {
            LoadInputDataEvent?.Invoke();
        }

        public static event VoidEventHandler LoadOutputDataEvent;
        public static void LoadOutputData()
        {
            LoadOutputDataEvent?.Invoke();
        }

        public static event VoidEventHandler LoadSysParameterDataEvent;
        public static void LoadSysParameterData()
        {
            LoadSysParameterDataEvent?.Invoke();
        }

        public static event VoidEventHandler LoadEqpParameterDataEvent;
        public static void LoadEqpParameterData()
        {
            LoadEqpParameterDataEvent?.Invoke();
        }

        public static event VoidEventHandler LoadRcpParameterDataEvent;
        public static void LoadRcpParameterData()
        {
            LoadRcpParameterDataEvent?.Invoke();
        }

        public static event VoidEventHandler LoadAlarmDataEvent;
        public static void LoadAlarmData()
        {
            LoadAlarmDataEvent?.Invoke();
        }

        public static event VoidEventHandler LoadAxisDataEvent;
        public static void LoadAxisData()
        {
            LoadAxisDataEvent?.Invoke();
        }

        public static event VoidEventHandler LoadAxisSpeedDataEvent;
        public static void LoadAxisSpeedData()
        {
            LoadAxisSpeedDataEvent?.Invoke();
        }

        public static event VoidEventHandler LoadAxisLimitDataEvent;
        public static void LoadAxisLimitData()
        {
            LoadAxisLimitDataEvent?.Invoke();
        }

        public static event VoidEventHandler LoadIOActionDataEvent;
        public static void LoadIOActionData()
        {
            LoadIOActionDataEvent?.Invoke();
        }

    }
}
