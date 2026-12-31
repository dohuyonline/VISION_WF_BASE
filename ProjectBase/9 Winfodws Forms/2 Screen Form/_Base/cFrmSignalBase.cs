using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

using Drv.Util;
using Drv.Control;

using IO;

using SignalController;

namespace VisionBase
{
    public class cFrmSignalBase : cFrmScreenBase
    {
        /// <summary>
        /// 페이지를 표시하는 수 (고정)
        /// </summary>
        protected int mMAX_PAGE_COUNT = 10;

        protected int mPAGE_PANEL_WIDTH = 270;
        protected int mDATA_PARSING_LEN = 16;



        #region # MEMBERS #

        protected int mSelectedGroupButtonIdx = 0;
        protected eIOBoard mBoardKey;
        protected ISignalBoard mBoard;
        protected bool mAvailableWordZone = false;

        protected ISignal[] mInputALL;
        protected ISignal[] mOutputALL;

        protected List<ISignal> mInputList  = new List<ISignal>();
        protected List<ISignal> mOutputList = new List<ISignal>();

        protected int mInSelectedPage  = -1;
        protected int mOutSelectedPage = -1; 

        protected Control mInputPagePanelNumber;
        protected Control mInputPrevButton;
        protected Control mInputNextButton;
        protected Control mInputPageLabel;
                  
        protected Control mOutputPagePanelNumber;
        protected Control mOutputPrevButton;
        protected Control mOutputNextButton;
        protected Control mOutputPageLabel;
                  
        protected Control mGroupPanel;
        protected Control mInputPanel;
        protected Control mOutputPanel;
        private Timer mMoinitoringTimer;
        #endregion


        #region # PROPERTIES #

        protected int InSelectedPage
        {
            get { return mInSelectedPage; }
            set
            {
                if(mInputPagePanelNumber == null) return;
                if (mInSelectedPage == value) return;                                                                                       //nInSelectedPage set: 변경되는 페이지 값이 같은 경우 리턴
                int p = value < mInSelectedPage ? value + 1 : value;


                mInSelectedPage = value;                 

                int offset = (mInSelectedPage / mMAX_PAGE_COUNT) * mPAGE_PANEL_WIDTH;
                mInputPagePanelNumber.Location = new Point(-offset, 0);


                if (mInSelectedPage < 0) mInSelectedPage = 0;                                                                               //페이지가 0 이하로 될수 없도록 제한
                else if (mInSelectedPage >= mInputPagePanelNumber.Controls.Count)
                {
                    mInSelectedPage = mInputPagePanelNumber.Controls.Count - 1;                                                                       //페이지가 최대 페이지 이상으로 될수 없도록 제한
                }

                mInputPrevButton.Enabled = mInSelectedPage > 0;                                                                                    // 페이지가 0보다 클경우만 이전 버튼 활성
                mInputNextButton.Enabled = mInSelectedPage < mInputPagePanelNumber.Controls.Count - 1;                                                       // 페이지가 최대 페이지가 아닐 경우만 다음 페이지 버튼 활성

                Control ctrlb = mInputPagePanelNumber.Controls[string.Format("btnAddrIdx{0}", mInSelectedPage)] as Label;                             //라벤 컨트롤 캐스팅

                if (ctrlb != null)
                {
                    if (!cControlTheme.IsSelected(ctrlb))
                        btnPageLabel_Click(mInputPagePanelNumber.Controls[string.Format("btnAddrIdx{0}", mInSelectedPage)], null);                    //페이지 변경 버튼 이벤트 강제 실행
                    SignalDataParsing(InSelectedPage, mInputList, true);
                }

                mInputPageLabel.Text = string.Format("{0}/{1}",mInSelectedPage + 1, mInputPagePanelNumber.Controls.Count);
            }
        }

        protected int OutSelectedPage
        {
            get { return mOutSelectedPage; }
            set
            {
                if(mOutputPagePanelNumber == null) return;
                if (mOutSelectedPage == value) return;                                                                                      //nOutSelectedPage set: 변경되는 페이지 값이 같은 경우 리턴
                int p = value < mOutSelectedPage ? value + 1 : value;

                //if (p % mMAX_PAGE_COUNT == 0)
                //{
                //    int x = (value / mMAX_PAGE_COUNT) * mPAGE_PANEL_WIDTH;
                //    mOutputPagePanelNumber.Location = new Point(-x, 0);
                //}

                mOutSelectedPage = value;                                                                                                   //값 변경

                int offset = (mOutSelectedPage / mMAX_PAGE_COUNT) * mPAGE_PANEL_WIDTH;
                mOutputPagePanelNumber.Location = new Point(-offset, 0);

                if (mOutSelectedPage < 0) mOutSelectedPage = 0;                                                                             //페이지가 0 이하로 될수 없도록 제한
                else if (mOutSelectedPage >= mOutputPagePanelNumber.Controls.Count) mOutSelectedPage = mOutputPagePanelNumber.Controls.Count - 1;               //페이지가 최대 페이지 이상으로 될수 없도록 제한

                mOutputPrevButton.Enabled = mOutSelectedPage > 0;                                                                                  // 페이지가 0보다 클경우만 이전 버튼 활성
                mOutputNextButton.Enabled = mOutSelectedPage < mOutputPagePanelNumber.Controls.Count - 1;                                                    // 페이지가 최대 페이지가 아닐 경우만 다음 페이지 버튼 활성

                Control ctrlb = mOutputPagePanelNumber.Controls[string.Format("btnAddrIdx{0}", mOutSelectedPage)] as Label;                           //라벤 컨트롤 캐스팅

                if (ctrlb != null)
                {
                    if (!cControlTheme.IsSelected(ctrlb))
                        btnPageLabel_Click(mOutputPagePanelNumber.Controls[string.Format("btnAddrIdx{0}", mOutSelectedPage)], null);                  //페이지 변경 버튼 이벤트 강제 실행
                    SignalDataParsing(mOutSelectedPage, mOutputList, false);
                }
                mOutputPageLabel.Text = string.Format("{0}/{1}",mOutSelectedPage + 1, mOutputPagePanelNumber.Controls.Count);
            }
        }

        #endregion # PROPERTIES #

         public cFrmSignalBase()
        {
            Load += CFrmSignalBase_Load;
            mMoinitoringTimer = new Timer();
            mMoinitoringTimer.Tick += MoinitoringTimer_Tick;
            mMoinitoringTimer.Interval = 100;
        }

        private void CFrmSignalBase_Load(object sender, EventArgs e)
        {
            if(DesignMode) return;
            mInputPagePanelNumber = FindControl(this, "pnInPageNum") ;
            mInputPrevButton      = FindControl(this, "btnInPrev"  ) ;
            mInputNextButton      = FindControl(this, "btnInNext"  ) ;
            mInputPageLabel       = FindControl(this, "lbInPage"   ) ;

            mOutputPagePanelNumber = FindControl(this, "pnOutPageNum");
            mOutputPrevButton      = FindControl(this, "btnOutPrev"  );
            mOutputNextButton      = FindControl(this, "btnOutNext"  );
            mOutputPageLabel       = FindControl(this, "lbOutPage"   );

            mGroupPanel  = FindControl(this, "pnGroupPage") ; 
            mInputPanel  = FindControl(this, "pnInput") ; 
            mOutputPanel = FindControl(this, "pnOutput") ;
            
            cControlUtill.SetMouseOverEvent(mInputPrevButton , Color.White, Color.Azure, p => p.Enabled == false);
            cControlUtill.SetMouseOverEvent(mInputNextButton , Color.White, Color.Azure, p => p.Enabled == false);
            cControlUtill.SetMouseOverEvent(mOutputPrevButton, Color.White, Color.Azure, p => p.Enabled == false);
            cControlUtill.SetMouseOverEvent(mOutputNextButton, Color.White, Color.Azure, p => p.Enabled == false);

            if(mInputPrevButton  != null) mInputPrevButton.Click  += btnInPrev_Click;
            if(mInputNextButton  != null) mInputNextButton.Click  += btnInPrev_Click;
            if(mOutputPrevButton != null) mOutputPrevButton.Click += btnInPrev_Click;
            if(mOutputNextButton != null) mOutputNextButton.Click += btnInPrev_Click;
            mPAGE_PANEL_WIDTH = mInputPagePanelNumber.Width;
            mMAX_PAGE_COUNT = mInputPagePanelNumber.Width / 30;
            Visible = true;

            if (mBoard == null) SetBoard(mBoardKey);

            cGlobalEvents.LoadInputDataEvent  += CGlobalEvents_LoadSignalDataEvent;
            cGlobalEvents.LoadOutputDataEvent += CGlobalEvents_LoadSignalDataEvent;
        }

        private void CGlobalEvents_LoadSignalDataEvent()
        {
            for (int i = 0; i < mDATA_PARSING_LEN; i++)
            {
                if (mInputPanel.Controls[string.Format("ctrInput_{0}", i)] is cCtrSignalControl ctrIn)
                    ctrIn.UpdateName();
                if (mOutputPanel.Controls[string.Format("ctrOutput_{0}", i)] is cCtrSignalControl ctrOut)
                    ctrOut.UpdateName();

            }
        }
        

        private Control FindControl(Control pContainer, string pName)
        {
            foreach (Control ctr1 in pContainer.Controls)
            {
                if(ctr1.Name == pName) return ctr1;
                if (ctr1.Controls.Count > 0)
                {
                    Control ctr2 = FindControl(ctr1, pName);
                    if(ctr2 != null) return ctr2;
                }
            }
            return null;
                 
        }

        public virtual bool SetBoard(eIOBoard pBoardKey)
        {
            mBoard = cIO.Instance[pBoardKey];

            if (mBoard == null)
                return false;

            mInputALL = mBoard.GetSignalInputALL();
            mOutputALL = mBoard.GetSignalOutputALL();

            CreateGroupButton();
            mMoinitoringTimer.Start();
            
           // mPAGE_PANEL_WIDTH = mInputPagePanelNumber.Width;
           
            OutSelectedPage = 0;
            InSelectedPage = 0;

            return true;
        }

        #region # CONTROL EVENTS #


        private void btnLeftGroup_Click(object sender, EventArgs e)
        {

            Label btn = sender as Label;

            mSelectedGroupButtonIdx = Convert.ToInt32(btn.Tag) - 1;

            mInputList  = new List<ISignal>();
            mOutputList = new List<ISignal>();

            if(btn.Text == "ALL")
            {
                mInputList.AddRange(mBoard.GetSignalInputALL().OrderBy(p => p.Address));
                mOutputList.AddRange(mBoard.GetSignalOutputALL().OrderBy(p => p.Address));
            }
            else
            {
                mInputList.AddRange(mBoard.GetSignalInputALL().Where(p => p.GroupName == btn.Text && p.Visible).OrderBy(p => p.Address).ToArray());
                mOutputList.AddRange(mBoard.GetSignalOutputALL().Where(p => p.GroupName == btn.Text && p.Visible).OrderBy(p => p.Address).ToArray());
            }

            CreatePageButton(mInputList, mInputPagePanelNumber);
            CreatePageButton(mOutputList, mOutputPagePanelNumber);

            SignalDataParsing(InSelectedPage, mInputList, true);
            SignalDataParsing(OutSelectedPage, mOutputList, false);

            //선택 상태는 표시 색상과 별도로 관리한다.
            foreach (Control ctr in mGroupPanel.Controls) cControlTheme.SetSelected(ctr, ctr == btn);

            mInSelectedPage = -1;
            InSelectedPage = 0;

            mOutSelectedPage = -1;
            OutSelectedPage = 0;
            
        }

        private void btnPageLabel_Click(object sender, EventArgs e)
        {
            if (!(sender is Label senderlb))
                return;
            if (cControlTheme.IsSelected(senderlb)) return;

            Panel pn = senderlb.Parent as Panel;

            foreach (Label lb in pn.Controls.OfType<Label>())   //라벨들만 가져옴
            {
                if (sender.Equals(lb))                          //클릭한 라벨이면
                {
                    cControlTheme.SetSelected(lb, true);
                    Drv.Util.cControlUtill.SetTextFontStyle(lb, FontStyle.Bold);

                    if (pn.Equals(mInputPagePanelNumber))                 //페이지 설정
                    {
                        InSelectedPage = Convert.ToInt32(lb.Tag);
                    }
                    else
                    {
                        OutSelectedPage = Convert.ToInt32(lb.Tag);
                    }
                }
                else
                {
                    Drv.Util.cControlUtill.SetTextFontStyle(lb, FontStyle.Regular);
                    cControlTheme.SetSelected(lb, false);
                }
            }
        }

        private void MoinitoringTimer_Tick(object sender, EventArgs e)
        {
            UpdateAll();
        }

        protected void btnInPrev_Click(object sender, EventArgs e)
        {
                 if (sender.Equals(mInputNextButton )) InSelectedPage  += 1;
            else if (sender.Equals(mInputPrevButton )) InSelectedPage  -= 1;
            else if (sender.Equals(mOutputNextButton)) OutSelectedPage += 1;
            else if (sender.Equals(mOutputPrevButton)) OutSelectedPage -= 1;
        }
        #endregion # CONTROL EVENTS #

        #region #  PRIVATE METHODS #
        
        protected virtual void CreateGroupButton()
        {
            if(mGroupPanel == null) return;
            mGroupPanel.Controls.Clear();
           
            //그룹 이름을 리스트에 추가
            string[] GroupKey = null;

            var keys = new List<string>
            {
                "ALL"
            };

            foreach (var input in
                from input in mBoard.InGroup
                let isContainsKey = keys.Any(pT => pT == input.Key)
                where isContainsKey == false
                select input) keys.Add(input.Key);

            foreach (var output in
                from output in mBoard.OutGroup
                let isContainsKey = keys.Any(pT => pT == output.Key)
                where isContainsKey == false
                select output) keys.Add(output.Key);

            GroupKey = keys.OrderBy(p => p).ToArray();

            int btnPageCnt = GroupKey.Length;
            int cntMaxBitPageCnt = 0; 
            mAvailableWordZone = (mInputALL.Any(p => p.AddressName == "W") || mOutputALL.Any(p => p.AddressName == "W"));   //워드 영역이 있는지 가져옴

            //워드 영역이 존재 할경우
            if (mAvailableWordZone)
            {
                ISignal[] ListInBit = mInputALL.Where(p => p.AddressName == "B").ToArray();
                ISignal[] ListOutBit = mOutputALL.Where(p => p.AddressName == "B").ToArray();

                ISignal[] ListInWord = mInputALL.Where(p => p.AddressName == "W").ToArray();
                ISignal[] ListOutWord = mOutputALL.Where(p => p.AddressName == "W").ToArray();

                int cntMaxBitArea = Math.Max(ListInBit.Length, ListOutBit.Length);

                cntMaxBitPageCnt = cntMaxBitArea / mDATA_PARSING_LEN + (cntMaxBitArea % mDATA_PARSING_LEN != 0 ? 1 : 0);

                int cntMaxWordArea = Math.Max(ListInWord.Length, ListOutWord.Length);

                int cntMaxWordPageCnt = cntMaxWordArea / mDATA_PARSING_LEN + (cntMaxWordArea % mDATA_PARSING_LEN != 0 ? 1 : 0);

                btnPageCnt = cntMaxBitPageCnt + cntMaxWordPageCnt;
            }


            //버튼 생성
            int labelTopPosition = 14;
            int labelHeight = 40;

            for (int i = 0; i < btnPageCnt; i++)
            {
                Label btnLabel = new Label()
                {
                    Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold),

                    BackColor   = Color.Transparent,
                    BorderStyle = BorderStyle.FixedSingle,
                    ForeColor   = Color.LightGray,
                    Location    = new Point(11, labelTopPosition),
                    Size        = new Size(mGroupPanel.Width - (22 + 25), labelHeight),
                    Cursor      = Cursors.Hand,
                    TextAlign   = ContentAlignment.MiddleLeft,
                    Name = string.Format("btnAddrIdx{0}", i),
                    Visible = true
                };

                btnLabel.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);

                if (mAvailableWordZone)
                {
                    if (i < cntMaxBitPageCnt) btnLabel.Text = string.Format("[B] Page #{0}", i + 1);
                    else btnLabel.Text = string.Format("[W] Page #{0}", (i + 1) - cntMaxBitPageCnt);
                }
                else
                {
                    btnLabel.Text = GroupKey[i];
                }

                btnLabel.Tag = i + 1;

                mGroupPanel.Controls.Add(btnLabel);

                labelTopPosition = labelTopPosition + labelHeight + 10;

                btnLabel.Click += btnLeftGroup_Click;
            }
            cControlTheme.Apply(mGroupPanel);
            btnLeftGroup_Click(mGroupPanel.Controls[mSelectedGroupButtonIdx], null);
            

            mInSelectedPage = -1;
            InSelectedPage = 0;

            mOutSelectedPage = -1;
            OutSelectedPage = 0;
        }

        protected void CreatePageButton(List<ISignal> pList, Control pContainer)
        {
            pContainer.Controls.Clear();

            if (pList.Count == 0) return;                                                                                                   //수량이 없을 경우 실행 안함

            int nPageMaxCnt = pList.Count / mDATA_PARSING_LEN + (pList.Count % mDATA_PARSING_LEN != 0 ? 1 : 0);                               //만들어야할 페이지 총 수량

            int nBitPageMaxCnt  = 0;                                                                                                        //비트 영역 최대 페이지 수량
            int nWordPageMaxCnt = 0;                                                                                                        //워드 영역 최대 페이지 수량

            mAvailableWordZone = pList.Any(p => p.AddressName == "WORD");
            if (mAvailableWordZone)                                                                                                         //워드 영역이 존재 할경우
            {
                ISignal[] ListBit = pList.Where(p => p.AddressName == "BIT").ToArray();                                                     //비트 영역의 데이터를 가져옴
                nBitPageMaxCnt = ListBit.Length / mDATA_PARSING_LEN + (ListBit.Length % mDATA_PARSING_LEN != 0 ? 1 : 0);                      //비트 영역 페이지 수량 계산

                ISignal[] ListWord = pList.Where(p => p.AddressName == "WORD").ToArray();                                                   //워드 영역의 데이터를 가져옴
                nWordPageMaxCnt = ListWord.Length / mDATA_PARSING_LEN + (ListWord.Length % mDATA_PARSING_LEN != 0 ? 1 : 0);                   //워드 영역 페이지 수량 계산

                nPageMaxCnt = nBitPageMaxCnt + nWordPageMaxCnt;                                                                             //최대 페이지 수량 다시 계산
            }


            if (pList[0] is cInSignalData) 
            {
                mInputPagePanelNumber.Width = mPAGE_PANEL_WIDTH * (nPageMaxCnt / mMAX_PAGE_COUNT + 1);
            }
            else
            {
                mOutputPagePanelNumber.Width = mPAGE_PANEL_WIDTH * (nPageMaxCnt / mMAX_PAGE_COUNT + 1);
            }

            int labelWidth     = 30;//Convert.ToInt32((double)mPAGE_PANEL_WIDTH / mMAX_PAGE_COUNT);                                                    //라벨의 가로 크기
            int labelPositionX = 0;

            for (int i = 0; i < nPageMaxCnt; i++)
            {
                Label btnLabel = new Label()
                {
                    Font        = new Font("맑은 고딕", 12F, FontStyle.Bold),
                    BackColor   = Color.Transparent,
                    BorderStyle = BorderStyle.None,
                    ForeColor   = Color.LightGray,
                    Location    = new Point(labelPositionX, 0),
                    Size        = new Size(labelWidth, 35),
                    TextAlign   = ContentAlignment.MiddleCenter,
                    Name        = string.Format("btnAddrIdx{0}", i),
                    Visible     = true
                };

                if (mAvailableWordZone)
                {
                    if (i < nBitPageMaxCnt) btnLabel.Text = string.Format("B.{0}", i + 1);
                    else btnLabel.Text = string.Format("W.{0}", (i + 1) - nBitPageMaxCnt);
                }
                else btnLabel.Text = string.Format("{0}", i + 1);

                btnLabel.Tag = i;

                pContainer.Controls.Add(btnLabel);

                labelPositionX += labelWidth;

                int offset = ((i % mMAX_PAGE_COUNT) * labelWidth) % mPAGE_PANEL_WIDTH;


                // if (mPAGE_PANEL_WIDTH - (offset + labelWidth)  < labelWidth)
                //if (i + 1 == 9 || i + 1 == 18)
                if ((i + 1) % 9  == 0)
                {
                    labelPositionX += mPAGE_PANEL_WIDTH - (mMAX_PAGE_COUNT * labelWidth);
                }

                if(pContainer.Width <= btnLabel.Right)
                {
                    pContainer.Width = pContainer.Width + mPAGE_PANEL_WIDTH;
                }
                //if (pList[0] is cInSignalData)
                //{
                //    mInputPagePanelNumber.Width = btnLabel.Right;
                //}
                //else
                //{
                //    mOutputPagePanelNumber.Width = btnLabel.Right;
                //}
                btnLabel.Click += btnPageLabel_Click;
            }
            
            cControlTheme.Apply(pContainer);
            
        }

        protected void SignalDataParsing(int pPageIndex, List<ISignal> pList, bool pIsInput)
        {
            ISignal[] list = null;

            int startIdx = pPageIndex * mDATA_PARSING_LEN;

            //워드 영역이 존재 할경우
            if (mAvailableWordZone)
            {
                ISignal[] ListInBit = pList.Where(p => p.AddressName == "BIT").ToArray();
                ISignal[] ListInWord = pList.Where(p => p.AddressName == "WORD").ToArray();

                int cntMaxBitPageCnt = ListInBit.Length / mDATA_PARSING_LEN + (ListInBit.Length % mDATA_PARSING_LEN != 0 ? 1 : 0);

                if (pPageIndex < cntMaxBitPageCnt)
                {
                    int count = startIdx + mDATA_PARSING_LEN < ListInBit.Length ? mDATA_PARSING_LEN : ListInBit.Length - startIdx;
                    if (count > 0) list = ListInBit.ToList().GetRange(startIdx, count).ToArray();
                }
                else
                {
                    startIdx = (pPageIndex - cntMaxBitPageCnt) * mDATA_PARSING_LEN;
                    int count = startIdx + mDATA_PARSING_LEN < ListInWord.Length ? mDATA_PARSING_LEN : ListInWord.Length - startIdx;
                    if (count > 0) list = ListInWord.ToList().GetRange(startIdx, count).ToArray();
                }
            }
            else
            {
                if (startIdx >= 0 && pList.Count > 0)
                {
                    List<ISignal> listTemp = new List<ISignal>();
                    for (int i = startIdx; i < startIdx + mDATA_PARSING_LEN && i < pList.Count; i++)
                    {
                        listTemp.Add(pList[i]);
                    }
                    list = listTemp.ToArray();
                }
                else
                {
                    list = new ISignal[0];
                }
            }

            for (int i = 0; i < mDATA_PARSING_LEN; i++)
            {
                if (pIsInput)
                {
                    if (mInputPanel.Controls[string.Format("ctrInput_{0}", i)] is cCtrSignalControl ctr)
                    {
                        ctr.Visible = list != null && (list.Length > i);

                        if (ctr.Visible)
                        {
                            ctr.Visible = list[i].Visible;
                            ctr.SetSignalData(list[i]);
                        }
                        else
                            ctr.SetSignalData(null);
                    }
                }
                else
                {
                    if (mOutputPanel.Controls[string.Format("ctrOutput_{0}", i)] is cCtrSignalControl ctr)
                    {
                        ctr.Visible = list != null && (list.Length > i);

                        if (ctr.Visible)
                        {
                            ctr.Visible = list[i].Visible;
                            ctr.SetSignalData(list[i]);
                        }
                        else
                            ctr.SetSignalData(null);
                    }
                }
            }

            UpdateAll();

            //Drv.Util.cControlUtill.SetTextFontStyle(btnInNext , FontStyle.Regular);
            //Drv.Util.cControlUtill.SetTextFontStyle(btnOutNext, FontStyle.Regular);
            //Drv.Util.cControlUtill.SetTextFontStyle(btnInPrev , FontStyle.Regular);
            //Drv.Util.cControlUtill.SetTextFontStyle(btnOutPrev, FontStyle.Regular);
        }

        protected void UpdateAll()
        {
            if(Visible == false) return;
            if (mBoard == null) return;


            foreach (Control ctr in mInputPanel.Controls)
            {
                cCtrSignalControl signalctr = ctr as cCtrSignalControl;
                if (signalctr.IsAvailable) signalctr.UpdateSignalState();
            }

            foreach (Control ctr in mOutputPanel.Controls)
            {
                cCtrSignalControl signalctr = ctr as cCtrSignalControl;
                if (signalctr.IsAvailable) signalctr.UpdateSignalState();
            }
        }

        #endregion #  PRIVATE METHODS #

    }
}
