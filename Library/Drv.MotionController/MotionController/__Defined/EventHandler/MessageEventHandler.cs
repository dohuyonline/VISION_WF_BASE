namespace MotionController
{
    /// <summary>
    /// 알람 이벤트 처리 핸들러
    /// </summary>
    /// <param name="pMsg">발생한 알람 메시지</param>
    public delegate void MessageEventHandler(IAxis sender, int pID, string pMsg);
}