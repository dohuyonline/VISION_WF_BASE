using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ScaraController
{
    public interface IScaraRobot
    {
        runState GetRunState();
        /// <summary>
        /// 모터 즉시 정지
        /// </summary>
        void Halt();
        string Send(string pCommand);
        void MoveNotWait(Point pt, bool MVS);
        void SetCnt(int Count);
        void MoveCnt(bool MVS, params Point[] pt);

        void ContinueousMove(Point[] pt, bool[] MVS, int Speed);
        void ContinueousMoveNotWait(Point[] pt, bool[] MVS, int Speed);
        void WaitProgramEnd();
        void MultiMove(double pPos1, double pPos2, int pSpeed);


        /// <summary>
        /// 조그 동작 함수
        /// </summary>
        /// <param name="Axis">X:0, Y:1, Z:2, C:3 </param>
        /// <param name="pDirection">움직일 방향(키의 아스키값을 2로 나눠서 0이면 -방향)</param>
        void MoveJog(string Axis, System.Windows.Forms.Keys pDirection, int pSpeed);

        void CircleMove(Point[] Points, int pSpeed);
        /// <summary>
        /// Point 변수를 이용해서 관절보간이동(최적거리) 혹은 직선보간이동(궤적 지킴) 이동을 한다.
        /// </summary>
        /// <param name="pt">이동할 위치</param>
        /// <param name="MVS">직선 보간이동 여부</param>
        /// <param name="Speed">이동할 속도</param>
        void MoveNotWait(Point pt, bool MVS, int Speed);
        /// <summary>
        /// Joint 변수를 이용해서 관절보간이동(최적거리)을 한다.
        /// </summary>
        /// <param name="jt"></param>
        void MoveNotWait(Joint jt, int Speed);
        /// <summary>
        /// Point 변수를 이용해서 관절보간이동(최적거리) 혹은 직선보간이동(궤적 지킴) 이동을 한다.
        /// </summary>
        /// <param name="pt"></param>
        /// <param name="MVS"></param>
        void Move(Point pt, bool MVS, int Speed);
        void FineMove(Point[] pt, bool[] MVS, int Speed);
        void MoveOneAxis(string Axis,double pt, int Speed);

        /// <summary>
        ///  Joint 변수를 이용해서 관절보간이동(최적거리)을 한다.
        /// </summary>
        /// <param name="jt"></param>
        void Move(Joint jt, int Speed);
        /// <summary>
        /// 움직임이 종료 될때까지 대기 후 Joint 값을 비교
        /// </summary>
        /// <param name="jt"></param>
        void WaitMotionEnd(Joint jt);
        /// <summary>
        /// 움직임이 종료 될때까지 대기 후 Point 값을 비교
        /// </summary>
        /// <param name="pt"></param>
        void WaitMotionEnd(Point pt);
        /// <summary>
        /// 움직임이 종료 될때까지 대기
        /// </summary>
        void WaitMotionEnd();
        /// <summary>
        ///  /// 현재 X,Y,Z,A,B,C 포인트값을 컨트롤러로부터 읽어온다.
        /// </summary>
        /// <returns></returns>
        Point GetCurrentPoints();

        /// <summary>
        ///  /// 로봇 서보 오프
        /// </summary>
        /// <returns></returns>
        void DisableServo();

        /// <summary>
        ///  /// 로봇 서보 온
        /// </summary>
        /// <returns></returns>
        void EnableServo();

#warning 추가됨(가속도/감속도 읽어오기)
        /// <summary>
        ///가속도 읽기.  
        /// </summary>
        int GetAcceleration();

        /// <summary>
        ///감속도 읽기.  
        /// </summary>
        int GetDeceleration();

        void ResetAlarm();
    }
}
