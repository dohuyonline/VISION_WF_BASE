namespace VisionBase
{
    public enum eLogKind
    {
        #region <Base>
        EXCEPTION,
        MAIN,
        STEP,
        ALARM,
        OPERATION,
        //HMI,
        MOTION,
        #endregion

        #region < User Define >
        VisionProcess,
        //COMUNICATION,
        //ALIGN,
        CTR_COM,
        SDC_COM,
        CAM_COM,

        HMI,


        #endregion
    }
}
