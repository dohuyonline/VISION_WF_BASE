using System.Collections.Generic;
using System.Linq;


namespace MotionController
{
    /// <summary>
    /// 축 관리 클레스
    /// </summary>
    public class cAxes : IAxes, System.Collections.IEnumerable
    {
        #region # PRIVATE READONLY MEMBERS #

        /// <summary>
        /// 축을 담고 있는 리스트 변수
        /// </summary>
        private readonly List<IAxis> mAxesList = new List<IAxis>();

        /// <summary>
        /// 상위 제어기 컨트롤러
        /// </summary>
        private readonly IController mParentController;

        #endregion # PRIVATE READONLY MEMBERS #

        #region # PUBLIC PROPERTIES #

        /// <summary>
        /// 축의 ID로 축을 가져온다
        /// </summary>
        /// <param name="pAxis">축 ID</param>
        /// <returns>제어할 축 반환</returns>
        public IAxis this[int pAxis]
        {
            get
            { return mAxesList.Cast<IAxis>().FirstOrDefault(p => p.ID == pAxis); }
        }

        /// <summary>
        /// 축의 이름으로 축을 가져온다
        /// </summary>
        /// <param name="pName">축 이름</param>
        /// <returns>제어할 축 반환</returns>
        public IAxis this[string pName]
        {
            get
            { return mAxesList.Cast<IAxis>().FirstOrDefault(pAxis => pAxis.AxisName == pName); }
        }

        #endregion # PUBLIC PROPERTIES #

        /// <summary>cn
        /// 생성자
        /// </summary>
        /// <param name="pMasterContoller">상위 컨트롤러 인터페이스</param>
        public cAxes(IController pMasterContoller)
        {
            mParentController = pMasterContoller;
        }
        /// <summary>
        /// 축 추가
        /// </summary>
        /// <param name="pAxis">축 정보</param>
        public void AddAxis(IAxis pAxis)
        {
            if (this[pAxis.ID] != null)
            {
                throw new cMotionControlerException(string.Format("{0}의 ID가 이미 추가되어 있습니다.", pAxis.ID));
            }
            if (this[pAxis.AxisName] != null)
            {
                throw new cMotionControlerException(string.Format("{0}가 이미 추가되어 있습니다.", pAxis.AxisName));
            }
            mAxesList.Add(pAxis);
        }

        /// <summary>
        /// Foreach 문을 사용하기 위한 함수
        /// </summary>
        /// <returns>축 1개씩 반환</returns>
        public System.Collections.IEnumerator GetEnumerator() {
            return mAxesList.GetEnumerator();
        }


        public bool MxMove(string[] pAxes, double[] pPos, int pSpeedPercent, bool pWaitMotionEnd = false)
        {
            return false;
        }

        public bool MxMove(string[] pAxes, double[] pPos, cSpeedData pSpeed, bool pWaitMotionEnd = false)
        {
            return false;
        }
    }
}