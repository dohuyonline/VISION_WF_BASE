
using Drv.Control;
using ImageDisplayPlus;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using VisionBase.Database;

using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace VisionBase
{
    public partial class cFrmHistoryInsp : cFrmScreenBase
    {
        private enum eImageKind { 
            WITH_BACK_LIGHT = 0x01, 
            REF= 0x02,
            RGH= 0x03,
            RGV= 0x04,
            RG2= 0x05,
            INH= 0x06,
            INV= 0x07,
            IN2 = 0x08, 
            //CROPPED_WITH_BACK_LIGHT = 0x11, 
            //CROPPED_REF= 0x12, 
            //CROPPED_RGH= 0x13, 
            //CROPPED_RGV= 0x14, 
            //CROPPED_RG2= 0x15, 
            //CROPPED_INH= 0x16,
            //CROPPED_INV= 0x17, 
            //CROPPED_IN2 = 0x18
        }

        private enum eImageSize
        {
            FULL,
            CROPPED
        }
        private eBrightenessLevel mImageLightLevel = eBrightenessLevel.NORMAL;
        private eImageKind mImageKind = eImageKind.REF;
        private eImageSize mImageSize = eImageSize.CROPPED;

        private List<List<cDBHistoryResultProc.cData>> searchReelGroup;
        private string mReelID;
        private DateTime mReelStartTime;
        private string mPartNumber;
        public cFrmHistoryInsp()
        {
            InitializeComponent();

            dtStartTime.TimeValue = DateTime.Now;
            dtEndTime.TimeValue = DateTime.Now;

            SetBorderStyleClickEvent(lbSerach, BorderStyle.None, BorderStyle.Fixed3D);
            SetBorderStyleClickEvent(lbTimeSetToday, BorderStyle.None, BorderStyle.Fixed3D);
            SetBorderStyleClickEvent(lbTimeSet7Days, BorderStyle.None, BorderStyle.Fixed3D);
            SetBorderStyleClickEvent(lbTimeSet30Days, BorderStyle.None, BorderStyle.Fixed3D);
        }

        private void TimeSetClickEvents(object sender, System.EventArgs e)
        {
            lbTimeSetToday.ForeColor = Color.Silver;
            lbTimeSet7Days.ForeColor = Color.Silver;
            lbTimeSet30Days.ForeColor = Color.Silver;

            dtEndTime.TimeValue = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 23, 59, 59, 999);

            if (sender.Equals(lbTimeSetToday))
            {
                dtStartTime.TimeValue = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 00, 00, 00, 00);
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

            LoadHistory();
            

        }


        private void timer1_Tick(object sender, EventArgs e)
        {
            if (Visible == false) return;
            foreach (cCtrEffectLabel lb in pnImageSelect.Controls.OfType<cCtrEffectLabel>())
            {
                if (lb.Text == mImageLightLevel.ToString() || lb.Text == mImageKind.ToString() || lb.Text == mImageSize.ToString())
                {
                    lb.BorderStyle = Border3DStyle.SunkenOuter;
                    lb.ForeColor = Color.Green;
                }
                else
                {
                    lb.BorderStyle = Border3DStyle.RaisedOuter;
                    lb.ForeColor = Color.Black;
                }
            }

        }

        public void LoadHistory()
        {
            lstHistory.Items.Clear();


            cDBHistoryResultProc.cData[] data = cDBHistoryResultProc.Instance.GetRows($"ReelStartTime >= '{dtStartTime.TimeValue:yyyy-MM-dd HH:mm}' AND ReelStartTime <= '{dtEndTime.TimeValue:yyyy-MM-dd HH:mm}'").
                OrderBy( p => int.Parse( p.Number)).
                ThenBy( p => DateTime.ParseExact(p.ReelStartTime, "yyyy-MM-dd HH:mm:ss", CultureInfo.CurrentCulture)  ).ToArray();

            if (data == null || data.Length == 0) return;

            searchReelGroup = data.GroupBy(p => new { p.ReelID, p.ReelStartTime }).Select(p => p.ToList()).ToList();

            //var reelGroup = data.GroupBy(p => new { p.ReelID, p.ReelStartTime });

            List<ListViewItem> itemList = new List<ListViewItem>();

            foreach (List < cDBHistoryResultProc.cData> groupData in searchReelGroup)
            {
                if (groupData.Count > 0)
                {
                    ListViewItem items = new ListViewItem(groupData[0].ReelID);

                    items.SubItems.Add(groupData[0].ReelStartTime);
                    itemList.Add(items);
                }
            }

            lstHistory.Items.AddRange(itemList.ToArray());

        }

        public void LoadHistorySelectedReel()
        {

        }

        private void lbSerach_Click(object sender, EventArgs e)
        {

            if (lstHistory.Columns.Count == 0)
            {

                //lstHistory.AutoResizeColumns(ColumnHeaderAutoResizeStyle.None);
                //lstHistory.Columns.Add("Time",150);
                //if (mInspectionSequenceType == eInspectionSequenceType.MTP)
                //{
                //    foreach (string header in Enum.GetNames(typeof(eCellLogHeaderMtp)))
                //    {
                //        lstHistory.Columns.Add(header, 150);
                //    }
                //}
                //else
                //{
                //    foreach (string header in Enum.GetNames(typeof(eCellLogHeaderUpc)))
                //    {
                //        lstHistory.Columns.Add(header, 150);
                //    }
                //}
               // lstHistory.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
            }
            LoadHistory();
        }

        private void btnViewMtp_Click(object sender, EventArgs e)
        {
            lstHistory.Items.Clear();
            lstHistory.Columns.Clear();
            //btnViewMtp.ForeColor = sender.Equals(btnViewMtp) ? Color.White : Color.Silver;
            //btnViewUpc.ForeColor = sender.Equals(btnViewUpc) ? Color.White : Color.Silver;
          //  mInspectionSequenceType = sender.Equals(btnViewMtp)? eInspectionSequenceType.MTP: eInspectionSequenceType.UPC;
        }

        private void LoadHistorySelectedReel(object sender, EventArgs e)
        {
            if (lstHistory.SelectedItems == null || searchReelGroup.Count == 0 || lstHistory.SelectedItems.Count == 0) return;
            try
            {
                lstInspResult.Items.Clear();
                mReelID = lstHistory.SelectedItems[0].SubItems[0].Text;
                string reelStartTimeStr = lstHistory.SelectedItems[0].SubItems[1].Text;

                //2026-07-08 11:24:34
                DateTime.TryParseExact(reelStartTimeStr, "yyyy-MM-dd HH:mm:ss", CultureInfo.CurrentCulture, DateTimeStyles.None, out DateTime startTIme);
                mReelStartTime = startTIme;
                List<cDBHistoryResultProc.cData> groupData = searchReelGroup.FirstOrDefault(p => p.Count > 0 && p[0].ReelID == mReelID && p[0].ReelStartTime == reelStartTimeStr);


                List<ListViewItem> itemList = new List<ListViewItem>();

                foreach (cDBHistoryResultProc.cData data in groupData)
                {

                    ListViewItem items = new ListViewItem(data.InspectionType);

                    items.SubItems.Add(data.Number);
                    items.SubItems.Add(data.Result);
                    items.SubItems.Add(data.NgCode);
                    items.SubItems.Add(data.NgText);

                    itemList.Add(items);
                }
                lstInspResult.Items.AddRange(itemList.ToArray());
            }
            catch (Exception ex) { }
        }

        private void lstInspResult_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            if (lstInspResult.SelectedItems == null || searchReelGroup.Count == 0 || lstInspResult.SelectedItems.Count == 0) return;
            mPartNumber = lstInspResult.SelectedItems[0].SubItems[1].Text;

            string imageType = lstInspResult.SelectedItems[0].SubItems[0].Text;
            if (imageType == "3D")
                ImageLoad3D();
            else ImageLoad();
        }
        private void ImageLoad3D()
        {
            string imageDir = cParameter.Instance.Get(cParams.eEquipment.IMAGE_DIRECTORY);
            displayVision3D.BaseImage = null;
            //  string cropImageSavePath = $@"{mImageDir}\{mReelID}_{mReelStartTime:yyMMddHHmm}\CROPPED\3D\{mIndexResults[index].Index}.jpg";
            if (mImageSize == eImageSize.CROPPED)
            {
                string resultImagPath = $@"{imageDir}\{mReelID}_{mReelStartTime:yyMMddHHmm}\CROPPED\3D\{mPartNumber}.jpg";
                if (File.Exists(resultImagPath))
                {
                    displayVision3D.BaseImage = Image.FromFile(resultImagPath);
                }
            }
            else if(mImageSize == eImageSize.FULL)
            {
                string dir = $@"{imageDir}\{mReelID}_{mReelStartTime:yyMMddHHmm}\3D_DOWNLOAD\";
                if (Directory.Exists(dir) == false) return;
                string[] files = Directory.GetFiles(dir);

                int.TryParse(mPartNumber, out int num);

                for (int i = 0; i < files.Length; i++)
                {
                    int dirEnd = files[i].LastIndexOf('\\');

                    int exS = files[i].LastIndexOf('.');

                    string fileName = files[i].Substring(dirEnd + 1, exS - dirEnd -1);

                    string[] idxSplit = fileName.Split('_');

                    if (idxSplit.Length >= 2)
                    {
                        for (int s = 0; s < idxSplit.Length; s++)
                        {

                            int.TryParse(idxSplit[0], out int start);
                            int.TryParse(idxSplit[1], out int end);

                            if (num >= start && num <= end)
                            {

                                displayVision3D.BaseImage = Image.FromFile(files[i]);

                                return;
                            }
                        }
                    }
                }

                
            }
        }
        private void ImageLoad()
        {
            try
            {
                string imageDir = cParameter.Instance.Get(cParams.eEquipment.IMAGE_DIRECTORY);
                displayVision3D.BaseImage = null;
                if (mImageSize == eImageSize.CROPPED)
                {
                    string memoryName = mImageKind.ToString();
                    string resultImagPath = $@"{imageDir}\{mReelID}_{mReelStartTime:yyMMddHHmm}\CROPPED\{mPartNumber}\{mImageLightLevel}_{memoryName}_{mPartNumber}.jpg";

                    if (File.Exists(resultImagPath))
                    {
                        displayVision3D.BaseImage = Image.FromFile(resultImagPath);
                    }

                }
                else
                {
                    string memoryName = mImageKind.ToString();

                    string dir = $@"{imageDir}\{mReelID}_{mReelStartTime:yyMMddHHmm}\{memoryName}\";
                    if (Directory.Exists(dir) == false) return;
                    string[] files = Directory.GetFiles(dir);

                    int.TryParse(mPartNumber, out int num);

                    for (int i = 0; i < files.Length; i++)
                    {
                        int dirEnd = files[i].LastIndexOf('\\');

                        int exS = files[i].LastIndexOf('.');

                        string fileName = files[i].Substring(dirEnd + 1, exS - dirEnd - 1);

                        string[] idxSplit = fileName.Split('_');

                        if (idxSplit.Length > 2)
                        {

                            int.TryParse(idxSplit[1], out int start);
                            int.TryParse(idxSplit[2], out int end);

                            if (num >= start && num <= end)
                            {

                                displayVision3D.BaseImage = Image.FromFile(files[i]);

                                return;
                            }

                            //for (int s = 0; s < idxSplit.Length; s++)
                            //{

                            //}
                        }
                    }
                }
            }
            catch (Exception ex) { }
        }

        private void ImageSelect(object sender, EventArgs e)
        {
            try
            {
                if (sender is cCtrEffectLabel lb)
                {
                    if (lb.Text == "NORMAL") mImageLightLevel = eBrightenessLevel.NORMAL;
                    else if (lb.Text == "HIGH") mImageLightLevel = eBrightenessLevel.HIGH;
                    else if (lb.Text == "LOW") mImageLightLevel = eBrightenessLevel.LOW;

                    else if (lb.Text == "FULL") mImageSize = eImageSize.FULL;
                    else if (lb.Text == "CROPPED") mImageSize = eImageSize.CROPPED;


                    else if (lb.Text.Replace(" ", "_") == eImageKind.REF.ToString()) mImageKind = eImageKind.REF;
                    else if (lb.Text.Replace(" ", "_") == eImageKind.RGH.ToString()) mImageKind = eImageKind.RGH;
                    else if (lb.Text.Replace(" ", "_") == eImageKind.RGV.ToString()) mImageKind = eImageKind.RGV;
                    else if (lb.Text.Replace(" ", "_") == eImageKind.RG2.ToString()) mImageKind = eImageKind.RG2;
                    else if (lb.Text.Replace(" ", "_") == eImageKind.INH.ToString()) mImageKind = eImageKind.INH;
                    else if (lb.Text.Replace(" ", "_") == eImageKind.INV.ToString()) mImageKind = eImageKind.INV;
                    else if (lb.Text.Replace(" ", "_") == eImageKind.IN2.ToString()) mImageKind = eImageKind.IN2;
                    else if (lb.Text.Replace(" ", "_") == eImageKind.WITH_BACK_LIGHT.ToString()) mImageKind = eImageKind.WITH_BACK_LIGHT;
                    //else if (lb.Text.Replace(" ", "_") == eImageKind.CROPPED_REF.ToString()) mImageKind = eImageKind.CROPPED_REF;
                    //else if (lb.Text.Replace(" ", "_") == eImageKind.CROPPED_RGH.ToString()) mImageKind = eImageKind.CROPPED_RGH;
                    //else if (lb.Text.Replace(" ", "_") == eImageKind.CROPPED_RGV.ToString()) mImageKind = eImageKind.CROPPED_RGV;
                    //else if (lb.Text.Replace(" ", "_") == eImageKind.CROPPED_RG2.ToString()) mImageKind = eImageKind.CROPPED_RG2;
                    //else if (lb.Text.Replace(" ", "_") == eImageKind.CROPPED_INH.ToString()) mImageKind = eImageKind.CROPPED_INH;
                    //else if (lb.Text.Replace(" ", "_") == eImageKind.CROPPED_INV.ToString()) mImageKind = eImageKind.CROPPED_INV;
                    //else if (lb.Text.Replace(" ", "_") == eImageKind.CROPPED_IN2.ToString()) mImageKind = eImageKind.CROPPED_IN2;
                    //else if (lb.Text.Replace(" ", "_") == eImageKind.CROPPED_WITH_BACK_LIGHT.ToString()) mImageKind = eImageKind.CROPPED_WITH_BACK_LIGHT;
                }

                ImageLoad();
            }
            catch { }

        }

    }
}
