using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace MotionController
{
    public partial class cFrmControllerSetting : Form
    {
        private readonly List<cControllerData> mControllerDataList = new List<cControllerData>();

        public cFrmControllerSetting()
        {
            InitializeComponent();
        }

        private void frmControllerSetting_Load(object sender, EventArgs e)
        {
            trList.Nodes.Clear();

            cmbControllerType.Items.AddRange(Enum.GetNames(typeof(eControllerType)));
        }

        #region # BUTTON EVENTS #
        /// <summary>
        /// 컨트롤러 추가 버튼 클릭
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAddCtr_Click(object sender, EventArgs e)
        {
            cControllerData ctr = null;

            if ( trList.SelectedNode != null && trList.SelectedNode.Level == 0 )
            {
                ctr = mControllerDataList.FirstOrDefault(p => p.ControllerName == trList.SelectedNode.Name);
                SaveControllerData(ctr);
            }

            ctr = new cControllerData
            {
                ControllerName = "NewCtr"
            };

            if (mControllerDataList.Any(p => p.ControllerName == ctr.ControllerName) == false)
            {
                mControllerDataList.Add(ctr);
            }
            else
            {
                cPopupMsgBox.Show(string.Format("'{0}'이 이미 있습니다.", ctr.ControllerName));
            }

            ReDrawList();

            trList.SelectedNode = trList.Nodes["NewCtr"];
        }

        /// <summary>
        /// 축 추가 버튼 클릭
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAddAxis_Click(object sender, EventArgs e)
        {
            if (trList.SelectedNode == null)
            {
                return;
            }
            else
            {
                cControllerData ctr = null;
                if (trList.SelectedNode.Level == 0)
                {
                    ctr = mControllerDataList.FirstOrDefault(p => p.ControllerName == trList.SelectedNode.Name);
                    SaveControllerData(ctr);
                }
                else
                {
                    ctr = mControllerDataList.FirstOrDefault(p => p.ControllerName == trList.SelectedNode.Parent.Name);
                    cAxisDatas axis = trList.SelectedNode.Tag as cAxisDatas;
                    SaveAxisData(axis);
                }

                if (ctr != null)
                {
                    int Idx = 0;
                    string Name = "NewAxis";

                    if (ctr.AxisDatas == null || ctr.AxisDatas.Length == 0)
                    {
                        ctr.AxisDatas = new cAxisDatas[0];
                    }
                    else
                    {
                        Idx = ctr.AxisDatas.Max(p => p.ID) + 1;
                    }

                    if (ctr.AxisDatas.Any(p => p.AxisName == Name) == false)
                    {
                        cAxisDatas[] temp = ctr.AxisDatas;
                        ctr.AxisDatas = new cAxisDatas[temp.Length + 1];

                        for (int i = 0; i < temp.Length; i++)
                        {
                            ctr.AxisDatas[i] = temp[i];
                        }
                        cAxisDatas data = new cAxisDatas
                        {
                            AxisName = Name,
                            ID = Idx
                        };
                        ctr.AxisDatas[temp.Length] = data;

                        ReDrawList();
                        trList.SelectedNode = trList.Nodes[ctr.ControllerName].Nodes["NewAxis"];
                    }
                    else
                    {
                        cPopupMsgBox.Show(string.Format("'{0}'이 이미 있습니다.", Name));
                    }
                }
            }
        }

        /// <summary>
        /// 축/컨트롤러 삭제 버튼
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (trList.SelectedNode == null)
            {
                return;
            }
            else
            {
                if (trList.SelectedNode.Level == 0)
                {
                    cControllerData ctr = mControllerDataList.FirstOrDefault(p => p.ControllerName == trList.SelectedNode.Name);
                    mControllerDataList.Remove(ctr);
                }
                else
                {
                    cControllerData ctr = mControllerDataList.FirstOrDefault(p => p.ControllerName == trList.SelectedNode.Parent.Name);
                    cAxisDatas deleteAxis = trList.SelectedNode.Tag as cAxisDatas;


                    cAxisDatas[] temp = ctr.AxisDatas;
                    ctr.AxisDatas = new cAxisDatas[temp.Length - 1];

                    for (int i = 0, idx = 0; i < temp.Length; i++)
                    {
                        if (deleteAxis.Equals(temp[i]) == false)
                        {
                            ctr.AxisDatas[idx++] = temp[i];
                        }
                    }
                }
                pnAxisData.Visible = false;
                ReDrawList();
            }
        }

        /// <summary>
        /// 파일 불러 오기
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (System.Windows.Forms.OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "XML files|*.xml";

                if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    mControllerDataList.Clear();

                    XmlSerializer serializer = new XmlSerializer(typeof(cControllerData[]));

                    using (FileStream fs = new FileStream(dlg.FileName, FileMode.OpenOrCreate))
                    {
                        if (serializer.Deserialize(fs) is cControllerData[] st)
                        {
                            mControllerDataList.AddRange(st);
                            ReDrawList();
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 파일 저장 하기
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (System.Windows.Forms.SaveFileDialog dlg = new SaveFileDialog())
                {
                    dlg.Filter = "XML files|*.xml";

                    if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        Type type = typeof(cControllerData[]);
                        XmlSerializer serializer = new XmlSerializer(type);

                        using (TextWriter writer = new StreamWriter(dlg.FileName, false))
                        {
                            serializer.Serialize(writer, mControllerDataList.ToArray());
                        }
                    }
                }
            }
            catch (Exception)
            {

            }
            finally
            {
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        } 
        #endregion

        #region # TREE VIEW EVENTS #
        /// <summary>
        /// 트리뷰 선택 후 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void trList_AfterSelect(object sender, TreeViewEventArgs e)
        {
            pnControllerData.Enabled = (e.Node.Level == 0);
            pnControllerInitData.Enabled = (e.Node.Level == 0);
            pnAxisData.Visible = (e.Node.Level == 1);

            if (trList.SelectedNode.Level == 0)
            {
                cControllerData ctr = mControllerDataList.FirstOrDefault(p => p.ControllerName == trList.SelectedNode.Name);
                SetControllerDataView(ctr);

            }
            else
            {
                cControllerData ctr = mControllerDataList.FirstOrDefault(p => p.ControllerName == trList.SelectedNode.Parent.Name);
                SetControllerDataView(ctr);

                if (trList.SelectedNode.Tag is cAxisDatas axis)
                {
                    SetAxisDataView(axis);
                }
            }
        }

        /// <summary>
        /// 트리뷰 선택 전
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void trList_BeforeSelect(object sender, TreeViewCancelEventArgs e)
        {
            if (trList.SelectedNode != null)
            {
                if (trList.SelectedNode.Level == 0)
                {
                    cControllerData ctr = mControllerDataList.FirstOrDefault(p => p.ControllerName == trList.SelectedNode.Name); //선택한 컨트롤러 가져옴

                    if (ctr != null)                                                                //선택한 노드가 변경되기전 컨트롤러 데이터 저장
                    {
                        if (SaveControllerData(ctr) == false)
                        {
                            e.Cancel = true;
                            return;
                        }
                    }
                }
                else                                                                                //선택한 노드가 변경되기전 축 데이터 저장
                {
                    if (trList.SelectedNode.Tag is cAxisDatas axis)
                    {
                        if (SaveAxisData(axis) == false)
                        {
                            e.Cancel = true;
                            return;
                        }
                    }
                }
            }
        } 
        #endregion

        #region # PRIVATE METHODS #
        /// <summary>
        /// 컨트롤러 데이터 저장
        /// </summary>
        /// <param name="pData">저장할 컨트롤러 데이터</param>
        private bool SaveControllerData(cControllerData pData)
        {
            if (mControllerDataList.Any(p => pData.Equals(p) == false && p.ControllerName == txtControllerName.Text) == true)
            {
                cPopupMsgBox.Show(string.Format("'{0}'이 이미 있습니다.", txtControllerName.Text));
                return false;
            }
            if (cmbControllerType.SelectedIndex < 0)
            {
                cPopupMsgBox.Show("컨트롤러 타입 선택이 잘못 되었습니다.");
                return false;
            }


            pData.ControllerName = txtControllerName.Text;
            pData.ControllerType = (eControllerType)cmbControllerType.SelectedIndex;
            return true;
        }

        /// <summary>
        /// 축 데이터 저장
        /// </summary>
        /// <param name="pData">저장할 축 데이터</param>
        private bool SaveAxisData(cAxisDatas pData)
        {
            foreach (cControllerData ctrData in mControllerDataList)
            {
                if(ctrData.AxisDatas.Any(p => p.Equals(pData)))
                {
                    if (ctrData.AxisDatas.Any(p => pData.Equals(p) == false && p.AxisName == txtAxisName.Text) == true)
                    {
                        cPopupMsgBox.Show(string.Format("'{0}'이 이미 있습니다.", txtAxisName.Text));
                        return false;
                    }
                    int id = Convert.ToInt32(numAxisIndex.Value);
                    if (ctrData.AxisDatas.Any(p => pData.Equals(p) == false && p.ID == id) == true)
                    {
                        cPopupMsgBox.Show(string.Format("'{0}' ID가 이미 있습니다.", id));
                        return false;
                    }
                }
            }

            pData.AxisName = txtAxisName.Text;
            pData.ID = Convert.ToInt32(numAxisIndex.Value);
            pData.MaxSpeed.Velocity = Convert.ToDouble(numVelocity.Value);
            pData.MaxSpeed.Acceleration = Convert.ToDouble(numAcceleration.Value);

            pData.MaxSpeed.Deceleration = Convert.ToDouble(numDeceleration.Value);
            pData.MaxSpeed.Jerk = Convert.ToDouble(numJerk.Value);
            pData.MaxSpeed.KillDeceleration = Convert.ToDouble(numKillDeceleration.Value);

            pData.Limit.Positive = Convert.ToDouble(numPositive.Value);
            pData.Limit.Negative = Convert.ToDouble(numNegative.Value);

            return true;
        }

        private void SetControllerDataView(cControllerData pData)
        {
            txtControllerName.Text = pData.ControllerName;
            cmbControllerType.SelectedIndex = (int)pData.ControllerType;
        }

        private void SetAxisDataView(cAxisDatas pData)
        {
            pData.AxisName = txtAxisName.Text = pData.AxisName;
            numAxisIndex.Value = pData.ID;
            if (pData.MaxSpeed == null)
            {
                pData.MaxSpeed = new cSpeedData();
            }
            numVelocity.Value = Convert.ToDecimal(pData.MaxSpeed.Velocity);
            numAcceleration.Value = Convert.ToDecimal(pData.MaxSpeed.Acceleration);
            numDeceleration.Value = Convert.ToDecimal(pData.MaxSpeed.Deceleration);
            numJerk.Value = Convert.ToDecimal(pData.MaxSpeed.Jerk);
            numKillDeceleration.Value = Convert.ToDecimal(pData.MaxSpeed.KillDeceleration);
            numPositive.Value = Convert.ToDecimal(pData.Limit.Positive);
            numNegative.Value = Convert.ToDecimal(pData.Limit.Negative);
        }

        private void ReDrawList()
        {
            trList.Nodes.Clear();
            foreach (cControllerData ctrData in mControllerDataList)
            {
                TreeNode ctrNode = new TreeNode(ctrData.ControllerName)
                {
                    Name = ctrData.ControllerName
                };

                trList.Nodes.Add(ctrNode);

                foreach (cAxisDatas axisData in ctrData.AxisDatas)
                {
                    TreeNode axisNode = new TreeNode(string.Format("{0}: {1}", axisData.ID, axisData.AxisName))
                    {
                        Name = axisData.AxisName
                    };

                    ctrNode.Nodes.Add(axisNode);

                    axisNode.Tag = axisData;
                }
            }
            trList.ExpandAll();
        } 
        #endregion

    }
}
