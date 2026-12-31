using System;
using System.Collections.Generic;
using System.Linq;


namespace SignalController
{
    /// <summary>
    /// I/O 그룹 클레스
    /// </summary>
    public class cSignalGroup
    {
        /// <summary>
        /// I/O를 같고 있는 시그널 보드
        /// </summary>
        private readonly ISignalBoard mBoard;

        /// <summary>
        /// I/O 리스트
        /// </summary>
        public List<ISignal> ListISignal = new List<ISignal>();

        /// <summary>
        /// ISignal[Key]
        /// </summary>
        /// <param name="pName">가져올 Signal의 Key</param>
        /// <returns>해당 Key값의 ISignal</returns>
        public ISignal this[string pName]
        {
            get
            {
                ISignal sig = ListISignal.FirstOrDefault(pS => pS.Key == pName);
                //if(sig == null) System.Diagnostics.Debug.WriteLine(string.Format("{0} == null",pName));
                return sig;
            }
        }

        /// <summary>
        /// ISignal[Key]
        /// </summary>
        /// <param name="pName">가져올 Signal의 Key</param>
        /// <returns>해당 Key값의 ISignal</returns>
        public ISignal this[Enum pKey]
        {
            get
            {
                return this[pKey.ToString()];

            }
        }

        /// <summary>
        /// ISignal[Number]
        /// </summary>
        /// <param name="pNum">가져올 Signal의 Number</param>
        /// <returns>해당 Number값의 ISignal</returns>
        public ISignal this[int pNum]
        {
            get
            {
                return ListISignal.FirstOrDefault(pS => pS.Address == pNum); 
                
            }
        }

        /// <summary>
        /// 생성자
        /// </summary>
        /// <param name="pBoard">그룹에 연결된 I/O 보드</param>
        public cSignalGroup(ISignalBoard pBoard)
        {
            mBoard = pBoard;

            
        }

        /// <summary>
        /// 신호 추가
        /// </summary>
        /// <param name="pSignal">추가할 신호 ISignal</param>
        public void AddSignal(ISignal pSignal)
        {
            pSignal.SetControlBoard(mBoard);
            ListISignal.Add(pSignal);
        }
    }
}