
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Drv.Control
{
    /// <summary>
    /// 날짜 설정 컨트롤
    /// </summary>
    public partial class cCtrDateTime : Drv.Control.cThemedUserControl
    {
        #region # PUBLIC PROPERTIES #

        private DateTime mTimeValue;

        /// <summary>
        /// 현재 설정되어 있는 시간 값
        /// </summary>
        public DateTime TimeValue
        {
            get
            {
                return mTimeValue;
            }
            set
            {
                mTimeValue = value;

                lbYear.Text   = mTimeValue.Year.ToString("0000");
                lbMonth.Text  = mTimeValue.Month.ToString("00");
                lbDay.Text    = mTimeValue.Day.ToString("00");
                lbHour.Text   = mTimeValue.Hour.ToString("00");
                lbMinute.Text = mTimeValue.Minute.ToString("00");
            }
        }

        #endregion # PUBLIC PROPERTIES #

        #region # CONSTRUCTOR & DISTRUCTOR #

        public cCtrDateTime()
        {
            InitializeComponent();

            TimeValue = DateTime.Now;
        }

        #endregion # CONSTRUCTOR & DISTRUCTOR #

        /// <summary>
        /// 시간 클릭 이벤트
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TimeClickEvent(object sender, EventArgs e)
        {
            //선택 화면에 표시될 아이템 리스트
            List<string> selectItemsList = new List<string>();

            //선택한 타입에 따라 아이템을 추가 (년,월,일,시간,분)
            if (sender.Equals(lbYear))
            {
                //for (int i = 2010; i <= 3000; i++) selectItemsList.Add(i.ToString("0000"));
            }
            else if (sender.Equals(lbMonth))
            {
                //for (int i = 1; i <= 12; i++) selectItemsList.Add(i.ToString("00"));
            }
            else if (sender.Equals(lbDay))
            {
                //for (int i = 1; i <= DateTime.DaysInMonth(mTimeValue.Year, mTimeValue.Month); i++) selectItemsList.Add(i.ToString("00"));
            }
            else if (sender.Equals(lbHour))
            {
                for (int i = 0; i <= 23; i++) selectItemsList.Add(i.ToString("00"));
            }
            else if (sender.Equals(lbMinute))
            {
                for (int i = 0; i <= 59; i++) selectItemsList.Add(i.ToString("00"));
            }

            //현재 선택 된 라벨 색상을 변경
            Label eventLabel = sender as Label;
            cControlTheme.SetSelected(eventLabel, true);

            if(sender.Equals(lbYear) || sender.Equals(lbMonth) || sender.Equals(lbDay))
            {
                cControlTheme.SetSelected(lbYear, true);
                cControlTheme.SetSelected(lbMonth, true);
                cControlTheme.SetSelected(lbDay, true);

                using(cCtrCalendar calendar = new cCtrCalendar())
                {
                    calendar.SelecteDay(mTimeValue.Year, mTimeValue.Month,mTimeValue.Day);

                    using(cPopupControl frm = new cPopupControl(calendar))
                    {
                        calendar.DateChangedEvent += (ctr, time) =>
                        {
                            frm.Close();
                        };
                        frm.Location = PointToScreen(new Point(0, Height + 10));
                        frm.ShowDialog();
                        //if (frm.ShowDialog() == DialogResult.OK)
                        TimeValue = new DateTime(calendar.SelectedDate.Year, calendar.SelectedDate.Month, calendar.SelectedDate.Day, mTimeValue.Hour, mTimeValue.Minute, 0);
                    }
                }
                cControlTheme.SetSelected(lbYear, false);
                cControlTheme.SetSelected(lbMonth, false);
                cControlTheme.SetSelected(lbDay, false);
            }
            else
            {
                selectItemsList.Reverse();

                //선택 되어 있는 아이템의 인덱스를 구함
                int SelectedIndex = selectItemsList.IndexOf(eventLabel.Text);

                //아이템 선택 창을 표시
                using (cPopupListSet list = new cPopupListSet(SelectedIndex, selectItemsList.ToArray()))
                {
                    //아이템 선택창의 위치를 컨트롤의 위치로 이동
                    list.Location = PointToScreen(new Point(0, Height));

                    //아이템을 선택했을 경우
                    if (list.ShowDialog() == DialogResult.OK)
                    {
                        cControlTheme.SetSelected(eventLabel, false);

                        int selectedValue = Convert.ToInt32(selectItemsList[list.SelectedItemIdx]);

                        //날짜 변경
                        if (sender.Equals(lbYear))
                        {
                            TimeValue = new DateTime(selectedValue, mTimeValue.Month, mTimeValue.Day, mTimeValue.Hour, mTimeValue.Minute, 0);
                            //TimeClickEvent(lbMonth, null);
                        }
                        else if (sender.Equals(lbMonth))
                        {
                            TimeValue = new DateTime(mTimeValue.Year, selectedValue, mTimeValue.Day, mTimeValue.Hour, mTimeValue.Minute, 0);
                            //TimeClickEvent(lbDay, null);
                        }
                        else if (sender.Equals(lbDay))
                        {
                            TimeValue = new DateTime(mTimeValue.Year, mTimeValue.Month, selectedValue, mTimeValue.Hour, mTimeValue.Minute, 0);
                            //TimeClickEvent(lbHour, null);
                        }
                        else if (sender.Equals(lbHour))
                        {
                            TimeValue = new DateTime(mTimeValue.Year, mTimeValue.Month, mTimeValue.Day, selectedValue, mTimeValue.Minute, 0);
                            //TimeClickEvent(lbMinute, null);
                        }
                        else if (sender.Equals(lbMinute))
                        {
                            TimeValue = new DateTime(mTimeValue.Year, mTimeValue.Month, mTimeValue.Day, mTimeValue.Hour, selectedValue, 0);
                        }
                    }
                }
            }

            //컨트롤 색상 원복
            cControlTheme.SetSelected(eventLabel, false);
        }


    }
}
