namespace MotionController
{
    /// <summary>
    /// Emergency 상태 변경 이벤트
    /// </summary>
    /// <param name="pIsEmergency">True = Emo 발생 False = Emo 해제</param>
    public delegate void EmergencyEventHandler(bool pIsEmergency);
}