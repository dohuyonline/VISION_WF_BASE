using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Drv.Control;
using Drv.Control.Input;
using Drv.Log;
using Drv.Util;
using MotionController;
using Sequence;
namespace VisionBase
{
    public partial class cFrmManualSequence : cFrmScreenBase
    {
        public InterLockCheck InterlockCheck = null;

        private readonly List<ISequence> mSelectedSequence = new List<ISequence>();

        private DateTime mHistoryLastUpdateTime = DateTime.Now;
        private bool mIsRun = false;
        private Thread mRunThread;
        public cFrmManualSequence()
        {
            InitializeComponent();
        }

        bool mIsAutoCycle;
        private void frmManualSequence_Load(object sender, EventArgs e)
        {
            AddSequence(cSequenceProc.Instance.SeqList);

            timerMonitoring.Start();

            mRunThread = new Thread(Run);
            mRunThread.IsBackground = true;
            mRunThread.Start();
        }

        private void AddSequence(ISequence[] pSeqList, ISequence pParent = null)
        {
            foreach (ISequence seq in pSeqList) AddSequence(seq, pParent);
        }
        private void AddSequence(ISequence seq, ISequence pParent = null)
        {
            cCtrSequenceState state = new cCtrSequenceState(seq, pParent)
            {
                Name = seq.SequenceName,
                Dock = DockStyle.Top
            };

            if (seq.SubSeqList.Length > 0) AddSequence(seq.SubSeqList, seq);
            state.SelectEvent += SequenceSelectEvent;
            pnSequence.Controls.Add(state);

        }
        #region # Events #

        private void SelectSubSequence(cCtrSequenceState pCtrSeq, bool pSelect)
        {
            foreach (cCtrSequenceState c in pnSequence.Controls)
            {
                if (pCtrSeq.Sequence.SubSeqList.Any(p => p.Equals(c.Sequence)))
                {
                    c.IsSelected = pSelect;
                    if (pSelect && c.Sequence.Level == 2) mSelectedSequence.Add(c.Sequence);
                    if (c.Sequence.SubSeqList.Length > 0) SelectSubSequence(c, pSelect);
                }
            }
        }

        private void SequenceSelectEvent(object sender, EventArgs e)
        {
            cCtrSequenceState ctrSeq = sender as cCtrSequenceState;

            if (ctrSeq.IsSelected)
            {
                if (mSelectedSequence.Any(p => p.RunMode != ctrSeq.Sequence.RunMode))
                {
                    foreach (cCtrSequenceState c in pnSequence.Controls)
                    {
                        if (ctrSeq.Equals(c) == false) c.IsSelected = false;
                    }
                    mSelectedSequence.Clear();
                }

                if (ctrSeq.Sequence.Level == 0)
                {
                    mSelectedSequence.Add(ctrSeq.Sequence);
                    SelectSubSequence(ctrSeq, true);
                }
                else
                {
                    if (Convert.ToBoolean(Control.ModifierKeys & Keys.ControlKey) == false)
                    {
                        foreach (cCtrSequenceState c in pnSequence.Controls)
                        {
                            if (c.Sequence.Equals(ctrSeq.ParentSequence))
                            {
                                c.IsSelected = true;
                                mSelectedSequence.Add(ctrSeq.Sequence);
                            }
                        }
                    }
                    else
                    {
                        mSelectedSequence.Add(ctrSeq.Sequence);
                    }
                }
            }
            else
            {//
                if (ctrSeq.Sequence.Level == 0)
                // if (ctrSeq.Sequence.Level == 0 || ctrSeq.Sequence.SubSeqList.Length > 0)
                {
                    mSelectedSequence.Remove(ctrSeq.Sequence);
                    SelectSubSequence(ctrSeq, false);
                }
                else
                {
                    foreach (cCtrSequenceState c in pnSequence.Controls)
                    {
                        if (c.Sequence.Equals(ctrSeq.ParentSequence))
                        {
                            mSelectedSequence.Remove(ctrSeq.Sequence);
                            c.IsSelected = false;
                        }
                    }
                }
            }

            listViewLog.Items.Clear();
        }

        private void timerMonitoring_Tick(object sender, EventArgs e)
        {
            //if (this.Visible == false) return;
            if (mIsAutoCycle)
            {
                btnOneCycle.Enabled = !mIsRun;
            }

            btnOneCycle.BackColor = mIsRun ? Color.OliveDrab : Color.White;

            btnAutoCycle.ForeColor = mIsAutoCycle ? Color.Lime : Color.White;

            UpdateHistory();

            foreach (cCtrSequenceState ctrAxis in pnSequence.Controls) ctrAxis.UpdateState();

            //panel3.Enabled = Enabled = cSequenceProc.Instance.RunState == eRunState.Stop && cSequenceProc.Instance.RunMode == eRunMode.Manual;
        }

        #endregion


        private void Run()
        {

            while (!IsDisposed)
            {

                if (mIsRun == false)
                {
                    System.Threading.Thread.Sleep(100); continue;
                }
                else
                {
                    System.Threading.Thread.Sleep(1);
                }

                foreach (ISequence seq in mSelectedSequence) seq.RunMethod();
                if (cUser32.GetAsyncKeyState(0x01) == 0 && mIsAutoCycle == false)
                {
                    mIsRun = false;
                    try
                    {

                    }
                    catch (Exception ex) { }

                    foreach (IAxis axis in cMotion.Instance) axis.Halt();
                }

            }
        }
        #region # Methods #

        private void AddHistory(ISequence pSeq, List<sStepHistory> pHistoryList)
        {

            pHistoryList.AddRange(pSeq.StepHistorys.Where(p => p.ChangedTime > mHistoryLastUpdateTime).ToArray());

            if (pSeq.SubSeqList.Length > 0)
            {
                foreach (ISequence seq in pSeq.SubSeqList) AddHistory(seq, pHistoryList);
            }
        }
        private void UpdateHistory()
        {
            // return;
            if (mSelectedSequence.Count != 0)
            {
                List<sStepHistory> historyList = new List<sStepHistory>();

                if (listViewLog.Items.Count == 0) mHistoryLastUpdateTime = DateTime.MinValue;
                foreach (ISequence seq in mSelectedSequence) AddHistory(seq, historyList);

                if (historyList.Count == 0) return;

                historyList = historyList.OrderBy(p => p.ChangedTime).ThenBy(p => p.SequenceName).ToList();
                for (int i = 0; i < historyList.Count; i++)
                {
                    sStepHistory step = historyList[i];
                    string[] datas = step.LogText.Split('\t');

                    ListViewItem item = new ListViewItem(step.ChangedTime.ToString("yy-MM-dd HH:mm:ss.fff"));
                    item.SubItems.Add(datas[0]);
                    item.SubItems.Add(datas[1]);
                    item.SubItems.Add(datas[2]);
                    item.SubItems.Add(datas[3]);
                    item.SubItems.Add(datas[4]);
                    listViewLog.Items.Insert(0, item);

                    if (i > 100) break;
                }
                if (listViewLog.Items.Count > 100)
                {
                    listViewLog.Items.RemoveAt(100);
                }
                mHistoryLastUpdateTime = historyList.Max(p => p.ChangedTime);
            }

        }
        private bool CheckInterlock()
        {
            if (InterlockCheck != null)
            {
                string buffer = "";
                bool ok = InterlockCheck(buffer);
                if (ok == false)
                {
                    cPopupMsgBox.Show(buffer);
                    return false;
                }
            }

            return true;
        }


        private void SetButtonStyle(object pLabelButton)
        {
            if (!(pLabelButton is cCtrEffectLabel btn))
                return;

            foreach (cCtrEffectLabel lb in btn.Parent.Controls.OfType<cCtrEffectLabel>())
            {
                lb.StartGradientColor = Color.FromArgb(168, 160, 162);
                if (lb.Equals(btn))
                {
                    lb.ForeColor = Color.Black;
                    lb.BorderStyle = Border3DStyle.Adjust;
                    lb.EndGradientColor = Color.LightGray;
                }
                else
                {
                    lb.ForeColor = Color.DimGray;
                    lb.BorderStyle = Border3DStyle.SunkenInner;
                    lb.EndGradientColor = Color.Silver;
                }
            }
        }
        #endregion

        private void btnOneShot_MouseUp(object sender, MouseEventArgs e)
        {
            btnOneCycle.BackColor = Color.White;
        }

        private void btnOneShot_MouseDown(object sender, MouseEventArgs e)
        {
            if (mSelectedSequence.Count == 0) return;



            int value = Convert.ToInt16(btnSpeed.Tag);
            cSequenceProc.Instance.SetSpeed(value);

            if (mSelectedSequence.Any(p => p.GetType() == typeof(cSeqCalibrationProcessing)))
            {
                for (int i = 0; i < mSelectedSequence.Count; i++)
                {
                    if (mSelectedSequence[i].GetType() != typeof(cSeqCalibrationProcessing))
                    {
                        mSelectedSequence.RemoveAt(i);
                        i = 0;
                    }
                }
            }

            foreach (ISequence seq in mSelectedSequence) seq.ResetStepTimeChecker();

            if (mSelectedSequence.Any(p => p.IsReady) || mSelectedSequence.Any(p => p.RunState == eRunState.Stop))
            {
                foreach (ISequence seq in mSelectedSequence)
                {
                    if (seq.Level == 2) continue;
                    seq.StartSequence();
                }
            }




            mIsRun = true;

        }

        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            foreach (cCtrSequenceState ctrAxis in pnSequence.Controls) ctrAxis.IsSelected = true;
            cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t btnSelectAll_Click"));
        }

        private void UnSelectAll_Click(object sender, EventArgs e)
        {
            foreach (cCtrSequenceState ctrAxis in pnSequence.Controls) ctrAxis.IsSelected = false;
            cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t UnSelectAll_Click"));
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            foreach (ISequence seq in mSelectedSequence) seq.Reset();
            cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t btnReset_Click"));
            listViewLog.Items.Clear();
        }

        private void btnOneCycle_Click(object sender, EventArgs e)
        {
            cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t btnOneCycle_Click"));
        }

        private void btnSpeed_Click(object sender, EventArgs e)
        {
            int value = Convert.ToInt16(btnSpeed.Tag);

            using (cFrmSetNumber frm = new cFrmSetNumber(value))
            {
                frm.SetMinMax(0, 20, "%");
                frm.ShowDialog();
                int changedValue = frm.Value.ToInt32(null);
                btnSpeed.Text = $"{changedValue} %";
                btnSpeed.Tag = changedValue;


            }
            cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t btnSpeed_Click"));
        }

        private void btnAutoCycle_Click(object sender, EventArgs e)
        {
            mIsAutoCycle = !mIsAutoCycle;
            cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MANNUAL\t btnAutoCycle_Click"));
        }

        private void cFrmManualSequence_VisibleChanged(object sender, EventArgs e)
        {
            cSequenceProc.Instance.IsManualSequenceMode = Visible;
        }
    }
}
