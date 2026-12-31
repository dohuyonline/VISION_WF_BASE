using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ControlTreeView;

namespace TextToFlow
{
    public class cCodeToFlow
    {
        private static string[] mTextLines;
        private static int      mIndex;

        public static void Make(cCtrControlTreeView pTree,string pText)
        {
            pTree.BeginUpdate();
            pTree.Nodes.Clear();
            if(string.IsNullOrWhiteSpace(pText)) return;
            mTextLines = pText.Split('\n');

            cTreeNode startNode = null;

            for (mIndex = 0 ; mIndex < mTextLines.Length ; mIndex++)
            {
                string txt = mTextLines[mIndex];

                if (pTree.Nodes.Count == 0 && string.IsNullOrWhiteSpace(txt) == false)                                         //첫줄은 시작으로
                {
                    cCtrNodeStart node = new cCtrNodeStart(txt);
                    node.UpdateSize();

                    startNode = new cTreeNode(mIndex.ToString(), node);
                    pTree.Nodes.Add(startNode);
                }

                UpdateTreeViewNode(startNode);
            }
            pTree.EndUpdate();

            pTree.Refresh();
        }

        private static void UpdateTreeViewNode(cTreeNode pNode)
        {
            if(pNode == null) return;
            mIndex++;

            for (; mIndex < mTextLines.Length ; mIndex++)
            {
                if(string.IsNullOrWhiteSpace(mTextLines[mIndex])) continue;
                else break;
            }

            if(mIndex >= mTextLines.Length) return;

            string txt = mTextLines[mIndex];
            string txtNoneSpace = txt.Trim(' ');

            for(int i=0; i< 100; i++)                                                                                           //탭 공백 모두 제거
            {
                if(txtNoneSpace[0] == ' ')txtNoneSpace = txt.Trim(' ');
                else if(txtNoneSpace[0] == '\t')txtNoneSpace = txt.Trim('\t');
                else break;
            }

            txtNoneSpace = txtNoneSpace.ToUpper();

            int  IdxIF      = txtNoneSpace.IndexOf("IF ");
            int  IdxElseIf  = txtNoneSpace.IndexOf("ELSE IF ");
            int  IdxElse    = txtNoneSpace.IndexOf("ELSE");
            int  IdxEndIf   = txtNoneSpace.IndexOf("END IF");
            
            if (IdxIF == 0)
            {
                txt = txt.Substring(txt.ToUpper().IndexOf("IF ") + 3);
                cCtrNodeIF nodeCtr =new cCtrNodeIF(txt);
                nodeCtr.UpdateSize();

                cTreeNode ifTreeNode =new  cTreeNode(mIndex.ToString(), nodeCtr);
                pNode.Nodes.Add(ifTreeNode);
                UpdateTreeViewNode(ifTreeNode);
            }
            else if (IdxElseIf == 0)
            {
                txt = txt.Substring(txt.ToUpper().IndexOf("ELSE IF ") + 8);
                cCtrNodeElseIF nodeCtr =new cCtrNodeElseIF(txt);
                nodeCtr.UpdateSize();

                cTreeNode ifNode = new cTreeNode(mIndex.ToString(),nodeCtr);
                pNode = FindTopIfNode(pNode);

                if (pNode.Control is cCtrNodeIF nodeif)
                {
                    nodeif.IfNode = cCtrNodeIF.eIfNode.Two;
                    pNode.Nodes.Add(ifNode);
                    UpdateTreeViewNode(ifNode);
                }
            }
            else if(IdxElse == 0)
            {
                pNode = FindTopIfNode(pNode);
                if (pNode.Control is cCtrNodeIF nodeif)
                {
                    nodeif.IfNode = cCtrNodeIF.eIfNode.Two;
                    //cTreeNode parentIfNode = FindParentIfNode(pNode);
                    UpdateTreeViewNode(pNode);
                }
            }
            else if(IdxEndIf == 0)
            {
                pNode = FindParentIfNode(pNode);
                UpdateTreeViewNode(pNode);
                return;
            }
            else
            {
                string methodTxt = "";
                for (; mIndex < mTextLines.Length ; mIndex++)
                {
                    methodTxt = string.IsNullOrEmpty(methodTxt) ? mTextLines[mIndex] : $"{methodTxt}\r\n{mTextLines[mIndex]}";

                    if (string.IsNullOrWhiteSpace(mTextLines[mIndex]) || mIndex + 1 >= mTextLines.Length)
                    {
                        cCtrNodeText nodeCtr = new cCtrNodeText(methodTxt);
                        nodeCtr.UpdateSize();

                        cTreeNode method = new cTreeNode(mIndex.ToString(),nodeCtr);
                        pNode.Nodes.Add(method);
                        pNode = method;
                        UpdateTreeViewNode(pNode);
                        return;
                    }
                }
            }
        }

        private static cTreeNode FindParentIfNode(cTreeNode pNode)
        {
            if(pNode == null) return pNode;
            int level = pNode.Level;
            for (int i = 0 ; i < level ; i++)
            {
                pNode = pNode.PrevNode ?? pNode.ParentNode;

                if (pNode.Control is cCtrNodeIF && pNode.Control is cCtrNodeElseIF == false)
                {
                    break;
                }
            }

            return pNode;
        }

        private static cTreeNode FindTopIfNode(cTreeNode pNode)
        {
            if (pNode == null)  return pNode;
            int level = pNode.Level;
            for (int i = 0 ; i < level ; i++)
            {
                pNode = pNode.PrevNode ?? pNode.ParentNode;

                if (pNode.Control is cCtrNodeIF || pNode.Control is cCtrNodeElseIF)
                {
                    break;
                }
            }
            return pNode;
        }

    }
}
