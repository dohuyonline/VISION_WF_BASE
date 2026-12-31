using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using FASTECH.EziPluseE;

using MotionController;
using MotionController.EziMotionE;

namespace SignalController.EZ
{
    public class cEzIO  : cSignalBoardBase, ISignalBoard
    {
        private readonly uint[] mInBitAddr  = {0x04000000, 0x08000000, 0x10000000, 0x20000000, 0x40000000, 0x80000000 };
        private readonly uint[] mOutBitAddr = { 0x00008000, 0x00010000, 0x00020000, 0x00040000, 0x00080000, 0x00100000, 0x00200000, 0x00400000, 0x00800000 };

        //private const uint mInputMask  = 0x04000000 | 0x08000000 | 0x10000000 | 0x20000000 | 0x40000000 | 0x50000000;
        //private const uint mOutputMask = 0x00010000 | 0x00020000 | 0x00040000 | 0x00080000 | 0x00100000 | 0x00200000 | 0x00400000 | 0x00800000;
        private int[] mBDID = null;
        public bool Initialize()
        {
            List<int> bdID = new List<int>();

            foreach(IAxis axis in  cMotion.Instance) if(axis is cEzAxisE ezAxis) bdID.Add(axis.ID);
            
            if(bdID.Count == 0) return false;
            mBDID = bdID.OrderBy(p => p).ToArray();

            BitXBuffer = new byte[mBDID.Length * mInBitAddr.Length];
            BitYBuffer = new byte[mBDID.Length * mOutBitAddr.Length];
            return true;
          }

        /// <summary>
        /// I/O board 제거
        /// </summary>
        public void Dispose()
        {

        }


        protected override void UpdateIn()
        {
           int idx = 0;
           uint ioInput = 0;

            if (mBDID == null) return;
           for(int i = 0; i < mBDID.Length; i++)
           {
                EziPlusE.FAS_GetIOInput(mBDID[i],ref ioInput);

                for(int j = 0; j < mInBitAddr.Length; j++)
                {
                    bool isOn = Convert.ToBoolean(ioInput & mInBitAddr[j]);
                    SetInputOnlyOne(idx++,isOn);
                }
           }
        }

        protected override void UpdateOut()
        {
            int idx = 0;
            if (mBDID == null) return;
            for (int i = 0; i < mBDID.Length; i++)
            {
                for (int j = 0; j < mOutBitAddr.Length; j++)
                {
                    bool isOn = GetOutputOnlyOne(idx++);
                    uint output = isOn  ? 1U : 0U;
                    uint mask = mOutBitAddr[j];

                    if (isOn)
                    {
                        EziPlusE.FAS_SetIOOutput(mBDID[i], mask, 0);
                    }
                    else
                    {
                        EziPlusE.FAS_SetIOOutput(mBDID[i], 0, mask);
                    }
                    
                }
            }
        }
        public void SetBufferCount(int pInCnt, int pOutCnt)
        {
            BitXBuffer = new byte[pInCnt / 8];
            BitYBuffer = new byte[pOutCnt / 8];
        }
    }
}

