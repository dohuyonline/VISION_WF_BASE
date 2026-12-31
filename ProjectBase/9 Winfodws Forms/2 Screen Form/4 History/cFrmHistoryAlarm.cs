using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Alarm;
using Drv.Log;

namespace VisionBase
{
    public partial class cFrmHistoryAlarm : cFrmScreenBase
    {
        /// <summary>
        /// 검색된 데이터 리스트
        /// </summary>
        private readonly List<cAlarmInfo> mSerachedDataList = new List<cAlarmInfo>();

        /// <summary>
        /// 랭킹 선택 상태 변경 구분 변수
        /// 변경 될때마다 이벤트에서 처리할 경우 
        /// 선택/선택 해지 구분이 되지 않아 이벤트가 여러번 발생하게 되어 변경 상태만 구분하고 마우스 UP에서 처리
        /// </summary>
        private bool mIsLankingSelctedChanged = false;

        private Alarm.eAlarmLevel mViewAlarmLevel = Alarm.eAlarmLevel.ALL;
        public cFrmHistoryAlarm()
        {
            InitializeComponent();
            TimeSetClickEvents(lbTimeSetToday, null);
        }

        /// <summary>
        /// 시간설정 라벨의 색상을 모두 변경
        /// </summary>
        private void SetTimeSetBtnColorToGray()
        {
            lbTimeSetToday    .ForeColor = Color.Silver;
            lbTimeSetThisWeek .ForeColor = Color.Silver;
            lbTimeSetThisMonth.ForeColor = Color.Silver;
            lbTimeSetThisYear .ForeColor = Color.Silver;
            lbTimeSet7Days    .ForeColor = Color.Silver;
            lbTimeSet30Days   .ForeColor = Color.Silver;
        }

        /// <summary>
        /// 시간 설정 버튼 클릭 이벤트
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TimeSetClickEvents(object sender, EventArgs e)
        {
            SetTimeSetBtnColorToGray();

            dtEndTime.TimeValue = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 23, 59, 59, 999);

            if (sender.Equals(lbTimeSetToday))
            {
                dtStartTime.TimeValue = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 00, 00, 00, 00);
            }
            else if (sender.Equals(lbTimeSetThisWeek))
            {
                dtStartTime.TimeValue = dtEndTime.TimeValue.Subtract(new TimeSpan((int)dtEndTime.TimeValue.DayOfWeek, 0, 0, 0, 0));
            }
            else if (sender.Equals(lbTimeSetThisMonth))
            {
                dtStartTime.TimeValue = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 00, 00, 00, 00);
            }
            else if (sender.Equals(lbTimeSetThisYear))
            {
                dtStartTime.TimeValue = new DateTime(DateTime.Now.Year, 1, 1, 00, 00, 00, 00);
            }
            else if (sender.Equals(lbTimeSet7Days))
            {
                dtStartTime.TimeValue = dtEndTime.TimeValue.Subtract(new TimeSpan(7, 0, 0, 0, 0));
            }
            else if (sender.Equals(lbTimeSet30Days))
            {
                dtStartTime.TimeValue = dtEndTime.TimeValue.Subtract(new TimeSpan(30, 0, 0, 0, 0));
            }

            Label lb = sender as Label;
            lb.ForeColor = Color.White;

            ReadAlarmLogDatas();
            SetViewDataRanking();
        }

        private void lbSerach_Click(object sender, EventArgs e)
        {
            SetTimeSetBtnColorToGray();
            ReadAlarmLogDatas();
            SetViewDataRanking();
        }

        /// <summary>
        /// 알람 로그 데이터를 읽어 온다
        /// </summary>
        private void ReadAlarmLogDatas()
        {
            mSerachedDataList.Clear();

            DateTime    startTime = dtStartTime.TimeValue;
            cLog        log       = cLog.Instance;
            cLogWriter  writer    = log.GetLogWriter(eLogKind.ALARM);

            if(writer == null) return;

            string logDirPath         = writer.LogDirectory;
            //string fileDatetimeFormat = writer.FileDateFormat;
            //string extension          = writer.Extension;

            string tempFilePath = string.Format(@"{0}\tempAlarm.log", logDirPath);

            int addDay = 0;
            while (true)
            {
                DateTime serachDay = startTime.AddDays(addDay++);
                string   fileDirectory  = string.Format(@"{0}\{1}\ALARM", logDirPath, serachDay.ToString("yy-MM-dd"));

                if(Directory.Exists(fileDirectory) == false) 
                {
                    if(serachDay > dtEndTime.TimeValue) break;
                    else continue;
                }
                string[] files = Directory.GetFiles(fileDirectory);

                for (int i = 0; i < files.Length; i++)
                {
                    string filePath = files[i];
                    if(File.Exists(filePath) == false) continue;

                    //읽어올 파일을 복사
                    File.Copy(filePath, tempFilePath, true);

                    //모든 데이터를 읽음
                    string[] logs = System.IO.File.ReadAllLines(tempFilePath);

                    foreach (string logtext in logs)
                    {
                        string[] dataParsingtxt = logtext.Split('\t');

                        //데이터 파싱하고 5개일 경우
                        if (dataParsingtxt.Length >= 5)
                        {
                            try
                            {
                                DateTime time = DateTime.ParseExact(dataParsingtxt[0], "yy-MM-dd HH:mm:ss.ffff", CultureInfo.InvariantCulture);

                                //검색한 시간안에 있을때 데이터 추가
                                if (time >= startTime && time <= dtEndTime.TimeValue)
                                {
                                    bool occurred = (dataParsingtxt[1] == "Occurred");

                                    int alarmNumber = Convert.ToInt32(dataParsingtxt[2]);
                                    eAlarmLevel level = (eAlarmLevel)Enum.Parse(typeof(eAlarmLevel), dataParsingtxt[3]);
                                    eAlarmType type = (eAlarmType)Enum.Parse(typeof(eAlarmType), dataParsingtxt[4]);

                                    if(mViewAlarmLevel == eAlarmLevel.High && level < eAlarmLevel.High) continue;
                                    if (mViewAlarmLevel == eAlarmLevel.Low && level > eAlarmLevel.Low) continue;



                                    string text = dataParsingtxt[5];

                                    cAlarmInfo alarmInfo = new cAlarmInfo(alarmNumber, level, type, text, "")
                                    {
                                        IsOccurred = occurred,
                                        Time = time
                                    };

                                   //if (dataParsingtxt.Length > 6 && string.IsNullOrWhiteSpace(dataParsingtxt[6]) == false)
                                        mSerachedDataList.Add(alarmInfo);
                                }
                            }
                            catch { }
                        }
                    }
                    
                }

                if (serachDay > dtEndTime.TimeValue) break;
            }

            if (System.IO.File.Exists(tempFilePath))
            {
                System.IO.File.Delete(tempFilePath);
            }
        }

        /// <summary>
        /// 알람 랭킹을 리스트뷰에 표시
        /// </summary>
        private void SetViewDataRanking()
        {
            lstRanking.Items.Clear();

            var alarms = mSerachedDataList.Where(p => p.IsOccurred);

            var alarmGroup = alarms.GroupBy(p => p.Number).Select(p => new { Count = p.Count(), p.First().Level, Number = p.Key, p.First().Text });

            int lank = 1;
            int OldCnt = 0;
            foreach (var rankData in alarmGroup.OrderByDescending(p => p.Count))
            {
                if (OldCnt > rankData.Count) lank++;

                ListViewItem item = new ListViewItem(lank.ToString());
                item.SubItems.Add(rankData.Count.ToString("0000"));
                item.SubItems.Add(rankData.Level.ToString());
                item.SubItems.Add(rankData.Number.ToString("0000"));
                item.SubItems.Add(rankData.Text.ToString());
                item.Tag = rankData.Number;
                item.Selected = true;
                OldCnt = rankData.Count;

                lstRanking.Items.Add(item);
            }
            lstRanking.Select();
            lstRanking.Focus();
            ReflashRankData();
        }

        private void ReflashRankData()
        {
            System.Diagnostics.Debug.WriteLine("1");
            List<cAlarmInfo> selectedAlarms = new List<cAlarmInfo>();
            listViewLog.Items.Clear();

            foreach (ListViewItem item in lstRanking.SelectedItems)
            {
                int alarmNumber = Convert.ToInt32(item.Tag);

                selectedAlarms.AddRange(mSerachedDataList.Where(p => p.Number == alarmNumber));
            }

            foreach (var alarm in selectedAlarms.OrderByDescending(p => p.Time))
            {
                ListViewItem item = new ListViewItem(alarm.Time.ToString("yy-MM-dd HH:mm:ss:ffff"));
                item.SubItems.Add(alarm.IsOccurred ? "Occurred" : "Released");
                item.SubItems.Add(alarm.Level.ToString());
                item.SubItems.Add(alarm.Number.ToString("0000"));
                item.SubItems.Add(alarm.Text.ToString());
                listViewLog.Items.Add(item);
                if (listViewLog.Items.Count > 1000) break;
            }
        }
        /// <summary>
        /// 랭킹의 아이템을 선택 햇을때 세부 항목 표시
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void lstRanking_SelectedIndexChanged(object sender, EventArgs e)
        {
            mIsLankingSelctedChanged = true;

        }

        private void lstRanking_MouseDown(object sender, MouseEventArgs e)
        {
            mIsLankingSelctedChanged = false;
        }

        private void lstRanking_MouseUp(object sender, MouseEventArgs e)
        {
            if (mIsLankingSelctedChanged) ReflashRankData();
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            btnViewLight.ForeColor = btnViewSerious.ForeColor = btnViewAll.ForeColor = Color.Silver;

            if (sender.Equals(btnViewAll)) mViewAlarmLevel = Alarm.eAlarmLevel.ALL;
            else if (sender.Equals(btnViewSerious)) mViewAlarmLevel = Alarm.eAlarmLevel.High;
            else if (sender.Equals(btnViewLight)) mViewAlarmLevel = Alarm.eAlarmLevel.Low;

            if (sender is Label lb) lb.ForeColor = Color.White;

            lbSerach_Click(lbSerach, EventArgs.Empty);
        }
    }
}