using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using VisionBase;
using DBProc.SysConfig;
using IO.UserDefine.Address;
using ProjectCommon.IO.Attributes;
using SignalController;
using SignalController.Attributes;

namespace IO
{
    public partial class cIO
    {
        public delegate void UpdateMsg(string pMsg);

        public static UpdateMsg UpdateProgressMsg = null;

        public static cSignal Instance
        {
            get { return cSignal.Instance; }
        }
        //private static string CheckGroup(string pBoardKey, string pGroupName)
        //{
        //    cDBSGroupProc.cData[] gDatas = cDBSGroupProc.Instance.GetRows($"Boardkey = '{pBoardKey}' AND GroupName = '{pGroupName}'");

        //    string gIdx = "0";

        //    if (gDatas.Length == 0)
        //    {
        //        for(int i =0; i< 999; i++)
        //        {
        //            if(cDBSGroupProc.Instance.GetRowCount($"GroupIndex = '{i}'") == 0)
        //            {
        //                gIdx = i.ToString();
        //                cDBSGroupProc.Instance.InsertRow(new cDBSGroupProc.cData()
        //                {
        //                    GroupIndex = gIdx,
        //                    Boardkey = pBoardKey,
        //                    GroupName = pGroupName
        //                });
        //                break;
        //            }
        //        }
        //    }
        //    else
        //    {
        //        gIdx = gDatas[0].GroupIndex;
        //    }

        //    return gIdx;
        //}

        private static void CheckSignalDefine(int pBoardID, string pBoardKey, Type pDefine, cDBSignalBase pProc)
        {
            if(pDefine == null) return;

            foreach (Enum e in Enum.GetValues(pDefine))
            {
                UpdateProgressMsg($"{pBoardKey} {e} define check");

                cAddressAttribute gAttr = cAddressAttribute.GetAttribute(e);
                cXYDefineAttribute typeAttr = cXYDefineAttribute.GetAttribute(pDefine);

                eXYType xyType = typeAttr.Type;

                if (xyType == eXYType.XWORD_BIT)
                {
                    xyType = gAttr.Type == eWordAddressType.Bit ? eXYType.XWORD_BIT : eXYType.XWORD;
                }
                else if (xyType == eXYType.YWORD_BIT)
                {
                    xyType = gAttr.Type == eWordAddressType.Bit ? eXYType.YWORD_BIT : eXYType.YWORD;
                }

                string where = $"BoardID = '{pBoardID}' AND Type = '{xyType}' AND BitAddress = '{gAttr.BitAddress}' AND Key = '{e.ToString()}'";
                if (gAttr == null) continue;
                if (pProc.GetRowCount(where) > 0) continue;

                where = $"BoardID = '{pBoardID}' AND Type = '{xyType}' AND BitAddress = '{gAttr.BitAddress}'";
                cDBSignalBase.cData pOldData = pProc.GetRowsOne(where);

                if (gAttr == null) continue;

                UpdateProgressMsg($"{pBoardKey} {e} CHECK");

                int bitAddr        = gAttr.BitAddress;
                int WordAddr       = gAttr.WordAddress;
                int WordLen        = gAttr.WordLength;


                string addrName = gAttr.AddressName;
                if(string.IsNullOrEmpty(addrName))
                {
                    addrName = cDBSInputProc.Instance.Equals(pProc)? $"X{bitAddr:000}": $"Y{bitAddr:000}";
                }

                if (pOldData != null)
                {

                    pOldData.BoardID = pBoardID.ToString();
                    pOldData.Part = gAttr.GroupName;
                    pOldData.WordAddress = WordAddr.ToString();
                    pOldData.WordLength = WordLen.ToString();
                    // pOldData.BitAddress = bitAddr.ToString()  ;
                    pOldData.AddressName = addrName;
                    pOldData.Key = e.ToString();
                    pOldData.Name = e.ToString();
                    pOldData.Type = xyType.ToString();
                   
                    pProc.UpdateRows(pOldData, where);

                    UpdateProgressMsg($"{pBoardKey} {e} UPDATE");
                }
                else
                {
                    cDBSignalBase.cData sData = new cDBSignalBase.cData()
                    {
                        BoardID     = pBoardID.ToString(),
                        Part        = gAttr.GroupName,
                        WordAddress = WordAddr.ToString(),
                        WordLength  = WordLen.ToString(),
                        BitAddress  = bitAddr.ToString(),
                        AddressName = addrName,
                        Key         = e.ToString(),
                        Name        = e.ToString(),
                        Type        = xyType.ToString(),
                        Visible     = "TRUE",
                        Enable      = "TRUE",
                        Revers      = "FALSE",
                        Timeout     = "5000",
                    };
                    UpdateProgressMsg($"{pBoardKey} {e} INSERT");
                    if ( pProc.InsertRow(sData) == false)
                    {
                        
                    }
                }
            }
        }

        public static void CheckDefine()
        {

            foreach(Enum boardEnum in Enum.GetValues(typeof(eIOBoard)))
            {
                cSignalBoardAttribute attr = cSignalBoardAttribute.GetAttribute(boardEnum);
                cDBSBoardProc.cData[] data = cDBSBoardProc.Instance.GetRows($"Key = '{boardEnum}' AND BoardType = '{attr.BoardType}'");
                UpdateProgressMsg($"{attr.BoardType} board check...");

                int boardID = cDBSBoardProc.Instance.GetRowCount() + 1;

                if (data.Length == 0)
                {
                    cXYDefineAttribute xAttr = cXYDefineAttribute.GetAttribute(attr.XBitDefined);
                    cXYDefineAttribute yAttr = cXYDefineAttribute.GetAttribute(attr.YBitDefined);

                    cDBSBoardProc.cData boardData = new cDBSBoardProc.cData()
                    {
                        ID          = boardID.ToString(),
                        BoardType   = attr.BoardType.ToString(),
                        Key         = boardEnum.ToString(),
                        //InputCount  = xAttr.Count.ToString(),
                        //OutputCount = yAttr.Count.ToString()
                    };

                    UpdateProgressMsg($"{attr.BoardType} insert");
                    cDBSBoardProc.Instance.InsertRow(boardData);
                }
                else
                {
                    int id = Convert.ToInt32(data[0].ID);
                    if (boardEnum.Equals(eIOBoard.CCLINK))
                    {
                        //cDBSInputProc.Instance.DeleteRows(string.Format("BoardID = '{0}'", id));
                        //cDBSOutputProc.Instance.DeleteRows(string.Format("BoardID = '{0}'", id));
                    }

                    boardID = id;
                }


                UpdateProgressMsg($"{attr.BoardType} define check");
                CheckSignalDefine(boardID, boardEnum.ToString(), attr.XBitDefined, cDBSInputProc.Instance);
                CheckSignalDefine(boardID, boardEnum.ToString(), attr.YBitDefined, cDBSOutputProc.Instance);

                CheckSignalDefine(boardID, boardEnum.ToString(), attr.XWordDefined, cDBSInputProc.Instance);
                CheckSignalDefine(boardID, boardEnum.ToString(), attr.YWordDefined, cDBSOutputProc.Instance);
            }
        }


        public static bool InitializeSignal(bool pIsSimulator = false)
        {

            cDBSBoardProc.cData[] BoardDatas = cDBSBoardProc.Instance.GetRows("ID >= 0");

            //sLink[] MakeLink(string pLinkText)
            //{
            //    try
            //    {
            //        if (string.IsNullOrWhiteSpace(pLinkText))
            //            return null;

            //        string linkText  = pLinkText.Replace('\r', ' ').Trim(' ');
            //        string[] allLine = linkText.Split('\n');

            //        List<sLink> linkList = new List<sLink>();
            //        foreach (string line in allLine)
            //        {
            //            if (line.Length == 0)
            //                continue;

            //            string linetxt   = line.Trim(' ');
            //            string[] dataTxt = linetxt.Split(',');
            //            string key       = (dataTxt.Length == 1) ? dataTxt[0] : dataTxt[1];
            //            string option    = (dataTxt.Length == 1) ? "-1" : dataTxt[0];

            //            if (option == "AND" || option == "EQUAL" || option == "ON")
            //                option = "1";
            //            else if (option == "OR" || option == "REVERS" || option == "OFF")
            //                option = "2";

            //            sLink link = new sLink()
            //            {
            //                Key = key,
            //                Option = Convert.ToInt32(option)
            //            };
            //            linkList.Add(link);
            //        }

            //        return linkList.ToArray();
            //    }
            //    catch { return null; }

            //}


            for (int i = 0; i < BoardDatas.Length; i++)
            {

                cDBSBoardProc.cData boardData = BoardDatas[i];

                if(Enum.TryParse(BoardDatas[i].Key,out  eIOBoard definedBoard) == false)
                {
                    cPopupMsgBox.Show($"not defined cIO.eBoard.{BoardDatas[i].Key} in code");
                    continue;
                }

                cSignalBoardAttribute sigAttr = cSignalBoardAttribute.GetAttribute(definedBoard);
                string key = boardData.Key;

                Application.DoEvents();
                eBoardType boardType = (eBoardType)Enum.Parse(typeof(eBoardType), BoardDatas[i].BoardType);


                    boardType = pIsSimulator ? eBoardType.Simulator : boardType;
                //if (key == "Melsec") boardType = eBoardType.Simulator;
               // if (key == "VISION") boardType = eBoardType.Simulator;
                //if (key == "CCLINK") boardType = eBoardType.Simulator;
                ISignalBoard board = cIO.Instance.AddBoard(boardType, key, BoardDatas[i].BitXCount, BoardDatas[i].BitYCount, BoardDatas[i].Parameter1, BoardDatas[i].Parameter2, BoardDatas[i].Parameter3, BoardDatas[i].Parameter4
                , BoardDatas[i].Parameter5, BoardDatas[i].Parameter6, BoardDatas[i].Parameter7, BoardDatas[i].Parameter8);


                (board as cSignalBoardBase).IsSimulator = pIsSimulator;
               //if(key == "Melsec") (board as cSignalBoardBase).IsSimulator = true;
                //if (key == "VISION") (board as cSignalBoardBase).IsSimulator = true;
                //if(key == "CCLINK") (board as cSignalBoardBase).IsSimulator = true;
                #region # AddInput #
                cDBSignalBase.cData[] inList = cDBSInputProc.Instance.GetRows(string.Format("BoardID = '{0}'", BoardDatas[i].ID));

                foreach (cDBSignalBase.cData d in inList)
                {
                    if (Enum.TryParse<eX>(d.Key, out eX inDefineEnum))
                    {
                        d.Part = cAddressAttribute.GetAttribute(inDefineEnum).GroupName;
                    }

                    string strDryRunTime = d.DryRunTime;

                    int.TryParse(strDryRunTime, out int dryRunTime);
                    if(dryRunTime == 0) dryRunTime = 500;

                    if(Enum.TryParse(d.Type, out eXYType type))
                    {
                        if(type == eXYType.XWORD_BIT)
                        {
                        }
                    }
                    else
                    {
                    }

                    cInSignalData inSig = new cInSignalData()
                    {
                        GroupName   = string.IsNullOrWhiteSpace(d.Part)? eParts.SYSTEM.ToString() : d.Part,
                        Name        = d.Name,
                        Key         = d.Key,
                        XYType= type,
                        Address     = Convert.ToInt32(d.BitAddress),
                        Enable      = d.Enable .ToString().ToUpper() == "TRUE",
                        Visible     = d.Visible.ToString().ToUpper() == "TRUE",
                        Revers      = d.Revers .ToString().ToUpper() == "TRUE",
                        Timeout     = Convert.ToInt32(d.Timeout),
                        DryRunTime  = dryRunTime,
                        AddressName = d.AddressName,
                    };

                    if (Convert.ToBoolean(eXYType.BIT & type))
                    {
                        foreach (Enum e in sigAttr.XBitDefined.GetEnumValues()) if (e.ToString().Equals(d.Key)) inSig.eKey = e;
                    }
                    else if (Convert.ToBoolean(eXYType.WORD & type))
                    {
                        foreach (Enum ew in sigAttr.XWordDefined.GetEnumValues()) if (ew.ToString().Equals(d.Key)) inSig.eKey = ew;
                    }

                    if (inSig.eKey == null)
                    {
                    }
                   if (Instance[key].InGroup.ContainsKey(inSig.GroupName) && Instance[key].InGroup[inSig.GroupName][inSig.Key] != null)
                   {
                        cInSignalData updateTarget = Instance[key].InGroup[inSig.GroupName][inSig.Key] as cInSignalData;
                        updateTarget.Name        = inSig.Name      ;
                        updateTarget.Enable      = inSig.Enable      ;
                        updateTarget.Visible     = inSig.Visible     ;
                        updateTarget.Revers      = inSig.Revers      ;
                        updateTarget.Timeout     = inSig.Timeout     ;
                        updateTarget.AddressName = inSig.AddressName ;

                   }
                   else
                   {
                       inSig.SetControlBoard(board);
                       cIO.Instance[key].AddInput(inSig.GroupName, inSig);
                   }
                }
                #endregion

                #region # AddOutput #
                Instance[key].ClearAutoReturnList();
                cDBSignalBase.cData[] outList = cDBSOutputProc.Instance.GetRows(string.Format("BoardID = '{0}'", BoardDatas[i].ID));
                foreach (cDBSignalBase.cData d in outList)
                {
                    if(Enum.TryParse<eY>(d.Key,out eY outDefineEnum))
                    {
                        d.Part = cAddressAttribute.GetAttribute(outDefineEnum).GroupName;
                    }

                    //eXYType type = eXYType.BIT;
                    Enum.TryParse(d.Type,out eXYType type);
                    cOutSignalData outSig = new cOutSignalData()
                    {
                        GroupName   = string.IsNullOrWhiteSpace(d.Part)? eParts.SYSTEM.ToString() : d.Part,
                        Name        = d.Name,
                        Key         = d.Key,
                        XYType      = type,
                        Address     = Convert.ToInt32(d.BitAddress),
                        Enable      = d.Enable.ToString().ToUpper() == "TRUE",
                        Visible     = d.Visible.ToString().ToUpper() == "TRUE",
                        Revers      = d.Revers.ToString().ToUpper() == "TRUE",
                        Timeout     = Convert.ToInt32(d.Timeout),
                        AddressName = d.AddressName,

                    };

                    if (Convert.ToBoolean(eXYType.BIT & type))
                    {
                        foreach (Enum e in sigAttr.YBitDefined.GetEnumValues()) if (e.ToString().Equals(d.Key)) outSig.eKey = e;
                    }
                    else if (Convert.ToBoolean(eXYType.WORD & type))
                    {
                        foreach (Enum ew in sigAttr.YWordDefined.GetEnumValues()) if (ew.ToString().Equals(d.Key)) outSig.eKey = ew;
                    }

                    if (outSig.eKey == null)
                    {
                    }
                    //System.Diagnostics.Debug.WriteLine($"Not Defined Enum {sigAttr.YBitDefined}.{d.Key}");

                    if (Instance[key].OutGroup.ContainsKey(outSig.GroupName) && Instance[key].OutGroup[outSig.GroupName][outSig.Key] != null)
                    {
                        cOutSignalData updateTarget = Instance[key].OutGroup[outSig.GroupName][outSig.Key] as cOutSignalData;
                        updateTarget.Name        = outSig.Name;
                        updateTarget.Enable      = outSig.Enable;
                        updateTarget.Visible     = outSig.Visible;
                        updateTarget.Revers      = outSig.Revers;
                        updateTarget.Timeout     = outSig.Timeout;
                        updateTarget.AddressName = outSig.AddressName;
                    }
                    else
                    {
                        outSig.SetControlBoard(board);
                        cIO.Instance[key].AddOutput(outSig.GroupName, outSig);


                    }
                    if (int.TryParse(d.AutoOff, out int autoOffTime))
                    {
                        if (autoOffTime > 0)
                        {
                            Instance[key].AddAutoReturn(outSig.Address, autoOffTime, false);
                        }
                    }

                }
                #endregion

                #region # Virtua I/O #
                //cDBSVirtualBase.cData[] inVList = cDBSInputVirtualProc.Instance.GetRows();
                //foreach (cDBSVirtualBase.cData d in inVList)
                //{
                //    sLink[] linkList = MakeLink(d.LinkText);
                //    if(linkList == null) continue;
                //    cInVirtual inSig = new cInVirtual(linkList.ToArray())
                //    {
                //        GroupName   = string.IsNullOrWhiteSpace(d.Part)? eParts.SYSTEM.ToString() : d.Part,
                //        Name        = d.Name,
                //        Key         = d.Key,
                //        Enable      = d.Enable.ToString().ToUpper() == "TRUE",
                //        Visible     = d.Visible.ToString().ToUpper() == "TRUE",
                //        Revers      = d.Revers.ToString().ToUpper() == "TRUE",
                //        Timeout     = Convert.ToInt32(d.Timeout),
                //        AddressName = "VIn",

                //    };
                    
                //    inSig.SetControlBoard(board);
                //    cIO.Instance[key].AddInput(inSig.GroupName, inSig);
                //}

                //cDBSVirtualBase.cData[] outVList = cDBSOutputVirtualProc.Instance.GetRows();
                //foreach (cDBSVirtualBase.cData d in outVList)
                //{
                //    sLink[] linkList = MakeLink(d.LinkText);
                //    sLink[] onCheckList = MakeLink(d.OnCheckInput);
                //    sLink[] offCheckList = MakeLink(d.OffCheckInput);

                //    if(linkList == null) continue;

                //    cOutVirtual outSig = new cOutVirtual(linkList.ToArray())
                //    {
                //        GroupName   = string.IsNullOrWhiteSpace(d.Part)? eParts.SYSTEM.ToString() : d.Part,
                //        Name        = d.Name,
                //        Key         = d.Key,
                //        Enable      = d.Enable.ToString().ToUpper() == "TRUE",
                //        Visible     = d.Visible.ToString().ToUpper() == "TRUE",
                //        Revers      = d.Revers.ToString().ToUpper() == "TRUE",
                //        Timeout     = Convert.ToInt32(d.Timeout),
                //        AddressName = "VOut",
                //    };

                //    outSig.SetOnCheck(onCheckList);
                //    outSig.SetOffCheck(offCheckList);


                //    int.TryParse(d.OnDelay, out int onDelay);
                //    int.TryParse(d.OffDelay, out int offDelay);

                //    outSig.OnDelay = onDelay;
                //    outSig.OffDelay = offDelay;

                //    cIO.Instance[key].AddOutput(outSig.GroupName, outSig);
                //} 
                #endregion

            }


            cIO.Instance.StartUpdateThread();

            UpdateProgressMsg("");
            return true;
        } 
    }
}
