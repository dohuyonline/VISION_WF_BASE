namespace MotionController
{
    public class cControllerData
    {
        /// <summary>
        /// 컨트롤러 초기화 데이터
        /// </summary>
        public string InitData;

        public eControllerType ControllerType;
        /// <summary>
        /// 컨트롤러 이름
        /// </summary>
        public string ControllerName;
        /// <summary>
        /// 컨트롤러에 연결된 축정보
        /// </summary>
        public cAxisDatas[] AxisDatas = new cAxisDatas[0];
    }
}
