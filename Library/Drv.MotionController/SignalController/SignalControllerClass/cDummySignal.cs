using System;

namespace SignalController
{
    internal class cDummySignal : cSignalBoardBase, ISignalBoard
    {

        /// <summary>
        /// I/O board 초기화
        /// </summary>
        /// <returns></returns>
        public bool Initialize()
        {
            BitXBuffer  = new byte[1000];
            BitYBuffer = new byte[1000];

            
            WordXBuffer = new byte[1000];
            WordYBuffer = new byte[1000];

            return true;
        }

        /// <summary>
        /// I/O board 제거
        /// </summary>
        public void Dispose()
        {

        }

        public override void Update()
        {
            try
            {
                base.Update();
            }
            catch(Exception ex)
            {
                ExceptionEventMehtod(ex);
            }
        }
        public void SetBufferCount(int pInCnt, int pOutCnt)
        {
            BitXBuffer = new byte[pInCnt / 8];
            BitYBuffer = new byte[pOutCnt / 8];
        }
    }
}