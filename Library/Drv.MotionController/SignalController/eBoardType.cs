namespace SignalController
{
    /// <summary>
    /// I/O 제어기 모듈
    /// </summary>
    public enum eBoardType : byte
    {
        Simulator,
        DeviceNet,
        DeviceNetx,
        DeviceNetCifx,
        Modebus,
        Melsec,
        CC_LINK,
        HSSI,
        AJIN,
        EZSERVO_INNER_IO
   }
}