using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Alarm;
using Drv.Log;

namespace VisionBase
{
    public partial class cFrmAlarm : cFrmScreenBase
    {
        private readonly List<cAlarmInfo> mHistoryDataList = new List<cAlarmInfo>();
        //private readonly Controller mController;
        private Alarm.eAlarmLevel mViewAlarmLevel = Alarm.eAlarmLevel.ALL;

        public cFrmAlarm()
        {
            InitializeComponent();

        }
        private void OccuredAlarmUpdate()
        {
            if (cAlarmProc.Instance.IsLocalAlarm())
            {
                cAlarmInfo[] alarmParam = cAlarmProc.Instance.GetOccurredLocalAlarm(mViewAlarmLevel).OrderByDescending(p => p.RaiseTime).ToArray();
               // Alarm.Param[] alarmParam = mController.Alarm.GetOccuredAlarmArray(mViewAlarmLevel).OrderByDescending(p => p.OccurTime).ToArray();

                listOccuredAlarm.SuspendLayout();
                for (int i = 0; i < alarmParam.Length; i++)
                {
                    try
                    {
                        if (listOccuredAlarm.Items.Count <= i)
                        {
                            ListViewItem item = new ListViewItem();
                            
                            item.SubItems.Add("");
                            item.SubItems.Add("");
                            item.SubItems.Add("");
                            item.SubItems.Add("");
                            listOccuredAlarm.Items.Add(item);
                        }

                        if (alarmParam.Length > i)
                        {
                            if (listOccuredAlarm.Items[i].SubItems[0].Text != alarmParam[i].RaiseTime.ToString("yy-MM-dd HH:mm:ss.fff")
                                && listOccuredAlarm.Items[i].SubItems[3].Text != alarmParam[i].Number.ToString())
                            {
                                listOccuredAlarm.Items[i].SubItems[0].Text = alarmParam[i].RaiseTime.ToString("yy-MM-dd HH:mm:ss.fff");
                                listOccuredAlarm.Items[i].SubItems[1].Text = alarmParam[i].IsOccurred ? "Occurred" : "Release";
                                listOccuredAlarm.Items[i].SubItems[2].Text = alarmParam[i].Level == eAlarmLevel.High ? "Serious" : "Light";
                                listOccuredAlarm.Items[i].SubItems[3].Text = alarmParam[i].Number.ToString();
                                //listOccuredAlarm.Items[i].SubItems[4].Text = alarmParam[i].Text;

                                listOccuredAlarm.Items[i].SubItems[4].Text = ((eAlarm) alarmParam[i].Number).ToString();
                                listOccuredAlarm.Items[i].SubItems[4].ForeColor = alarmParam[i].IsOccurred ? Color.Red : Color.Brown;
                            }
                        }
                        else
                        {

                            listOccuredAlarm.Items[i].SubItems[0].Text = "";
                            listOccuredAlarm.Items[i].SubItems[1].Text = "";
                            listOccuredAlarm.Items[i].SubItems[2].Text = "";
                            listOccuredAlarm.Items[i].SubItems[3].Text = "";
                            listOccuredAlarm.Items[i].SubItems[4].Text = "";
                        }
                    }
                    catch { }

                }

                while (listOccuredAlarm.Items.Count > alarmParam.Length)
                {
                    listOccuredAlarm.Items.RemoveAt(alarmParam.Length);
                }

                listOccuredAlarm.ResumeLayout();
            }
            else
            {
                for (int i = 0; i < listOccuredAlarm.Items.Count; i++)
                {
                    listOccuredAlarm.Items[i].SubItems[0].Text = "";
                    listOccuredAlarm.Items[i].SubItems[1].Text = "";
                    listOccuredAlarm.Items[i].SubItems[2].Text = "";
                    listOccuredAlarm.Items[i].SubItems[3].Text = "";
                    listOccuredAlarm.Items[i].SubItems[4].Text = "";
                }
            }
        }

        private void timerUpdate_Tick(object sender, System.EventArgs e)
        {
            if (Visible == false) return;
            OccuredAlarmUpdate();
            ReadAlarmHistory();
        }
        public string[] WriteSafeReadAllLines(String path)
        {
            using (var csv = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var sr = new StreamReader(csv))
            {
                List<string> file = new List<string>();
                while (!sr.EndOfStream)
                {
                    file.Add(sr.ReadLine());
                }

                return file.ToArray();
            }
        }

        private void ReadAlarmHistory()
        {
            bool isFirst = mHistoryDataList.Count == 0;
            cLogWriter writer = cLog.Instance.GetLogWriter(eLogKind.ALARM);
            DateTime startTime = DateTime.Now; // DateTime.Now.Subtract(new TimeSpan(7, 0, 0, 0));
            string logDirPath = writer.LogDirectory;

            bool isChanged = false;
            int addDay = 0;
            while (true)
            {
                Thread.Sleep(5);
                DateTime serachDay = startTime.Subtract((new TimeSpan(addDay++, 0, 0, 0)));
                if (serachDay < DateTime.Now.Subtract(new TimeSpan(2, 0, 0, 0))) break;

                string fileDirectory = string.Format(@"{0}\{1}\ALARM", logDirPath, serachDay.ToString("yy-MM-dd"));

                if (Directory.Exists(fileDirectory) == false)
                {
                    if (serachDay > DateTime.Now) break;
                    else continue;
                }

                string[] files = Directory.GetFiles(fileDirectory);

                for(int i=0; i<files.Length; i++)
                {
                    string filePath = files[i];

                    if (File.Exists(filePath) == false) continue;

                   // FileStream stream =  File.OpenRead(filePath);

                    //모든 데이터를 읽음
                    string[] logs = WriteSafeReadAllLines(filePath).Reverse().ToArray();

                    foreach (string logtext in logs)
                    {

                        string[] dataParsingtxt = logtext.Split('\t');

                        //데이터 파싱하고 5개일 경우
                        if (dataParsingtxt.Length >= 5)
                        {
                            try
                            {
                                string strTime = dataParsingtxt[0].Trim(',');
                                DateTime time = DateTime.ParseExact(strTime, "yy-MM-dd HH:mm:ss.ffff", CultureInfo.InvariantCulture);

                                if (mHistoryDataList.Count >= 50)
                                {
                                    DateTime alarmTime = mHistoryDataList.Max(p => p.Time);

                                    if (time < alarmTime) break;
                                }

                                bool occurred = dataParsingtxt[1] == "Occurred";
                                int alarmNumber = Convert.ToInt32(dataParsingtxt[2]);

                                Enum.TryParse(dataParsingtxt[3],out eAlarmLevel level);
                                Enum.TryParse(dataParsingtxt[4], out eAlarmType Type);
                                   string text = dataParsingtxt[5];

                                if (mHistoryDataList.Any(p => p.Time == time && p.Number == alarmNumber))
                                {
                                    continue;
                                }

                                isChanged = true;
                                cAlarmInfo alarmInfo = new cAlarmInfo(alarmNumber, level, Type, text, "")
                                {
                                    IsOccurred = occurred,
                                    Time = time
                                };

                                if (mHistoryDataList.Count >= 50)
                                {
                                    mHistoryDataList.RemoveAt(49);
                                }

                                if (mViewAlarmLevel == Alarm.eAlarmLevel.ALL
                                    || (mViewAlarmLevel == Alarm.eAlarmLevel.Low && level == eAlarmLevel.Low)
                                    || (mViewAlarmLevel == Alarm.eAlarmLevel.High && level == eAlarmLevel.High))
                                {
                                    mHistoryDataList.Insert(0, alarmInfo);
                                }

                                if (isFirst && mHistoryDataList.Count >= 50) break;
                            }
                            catch { }
                        }
                    }
                    if (mHistoryDataList.Count >= 50) break;
                }
            }

            //if (isChanged)
            {
                ReflashAlarmHistory();
            }
        }
        private void ReflashAlarmHistory()
        {
            cAlarmInfo[] alarmHistory = mHistoryDataList.OrderByDescending(p => p.Time).ToArray();

            listViewLog.SuspendLayout();
            for (int i = 0; i < 50; i++)
            {
                if (listViewLog.Items.Count <= i)
                {
                    ListViewItem item = new ListViewItem();
                    item.SubItems.Add("");
                    item.SubItems.Add("");
                    item.SubItems.Add("");
                    item.SubItems.Add("");
                    listViewLog.Items.Add(item);
                }

                if (alarmHistory.Length > i)
                {
                    if (listViewLog.Items[i].SubItems[0].Text != alarmHistory[i].Time.ToString("yy-MM-dd HH:mm:ss.fff")
                        || listViewLog.Items[i].SubItems[3].Text != alarmHistory[i].Number.ToString()
                        || listViewLog.Items[i].SubItems[1].Text != (alarmHistory[i].IsOccurred ? "Occurred" : "Release"))
                    {
                        listViewLog.Items[i].SubItems[0].Text = alarmHistory[i].Time.ToString("yy-MM-dd HH:mm:ss.fff");
                        listViewLog.Items[i].SubItems[1].Text = alarmHistory[i].IsOccurred ? "Occurred" : "Release";
                        listViewLog.Items[i].SubItems[2].Text = alarmHistory[i].Level == eAlarmLevel.High ? "Serious" : "Light";
                        listViewLog.Items[i].SubItems[3].Text = alarmHistory[i].Number.ToString();
                        listViewLog.Items[i].SubItems[4].Text = alarmHistory[i].Text;
                    }
                }
                else
                {
                    listViewLog.Items[i].SubItems[0].Text = "";
                    listViewLog.Items[i].SubItems[1].Text = "";
                    listViewLog.Items[i].SubItems[2].Text = "";
                    listViewLog.Items[i].SubItems[3].Text = "";
                    listViewLog.Items[i].SubItems[4].Text = "";
                }

            }
            listViewLog.ResumeLayout();
        }

        private void ViewAlarmType(object sender, EventArgs e)
        {
            btnViewLight.BackColor = btnViewSerious.BackColor = btnViewAll.BackColor = Color.DimGray;

            if (sender.Equals(btnViewAll)) mViewAlarmLevel = Alarm.eAlarmLevel.ALL;
            else if (sender.Equals(btnViewSerious)) mViewAlarmLevel = Alarm.eAlarmLevel.High;
            else if (sender.Equals(btnViewLight)) mViewAlarmLevel = Alarm.eAlarmLevel.Low;

            if (sender is Label lb) lb.BackColor = Color.DodgerBlue;
            mHistoryDataList.Clear();
        }


        private void btnReset_Click(object sender, System.EventArgs e)
        {
            cAlarmProc.Instance.SetConfirm();
            System.Threading.Thread.Sleep(100);
            if(cAlarmProc.Instance.IsLocalAlarm(eAlarmLevel.High) == false)
            {
                if(TopLevelControl is cFrmMain main)
                {
                    main.ChangeMainScreen();
                }
            }
        }

        private void cFrmAlarm_Load(object sender, EventArgs e)
        {
            timerUpdate.Start();
        }
    }
}
