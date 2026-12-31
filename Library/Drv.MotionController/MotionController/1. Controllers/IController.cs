using RobotController;
using System;

namespace MotionController
{
    /// <summary>
    /// 컨트롤러 제어 인터 페이스
    /// </summary>
    public interface IController
    {
        event AxisMoveHandler BeforeMoveEvent;

        event TEventHandler<string> RequestLogWriteEvent;

        /// <summary>
        /// 모든 축의 Enable상태 리턴
        /// </summary>
        /// <returns></returns>
        bool GetStatusEnableAll();

        /// <summary>
        /// 각 축별 상태 에러 메시지 반환
        /// </summary>
        /// <returns></returns>
        string[] GetStatusErrMsg();

        /// <summary>
        /// 알람 이벤트
        /// </summary>
        void RequestLogWrite(object sender, string pStr);

        /// <summary>
        /// 제어기의 비상 정지 상태
        /// </summary>
        bool IsEmergency { get; }

        /// <summary>
        /// 제어기 별칭
        /// </summary>
        string Name { get; }

        /// <summary>
        /// 각각의 축을 묶고 있는 축관리 클레스
        /// </summary>
        cAxes Axes { get; }

        /// <summary>
        /// 제어기 초기화 및 연결
        /// </summary>
        /// <param name="pInitializeData">각 제어기에 맞는 초기화 데이터</param>
        /// <returns>초기화 성공 여부</returns>
        bool Initialize(cControllerData pData);

        /// <summary>
        /// 객체 제거
        /// </summary>
        void Dispose();
    }
}