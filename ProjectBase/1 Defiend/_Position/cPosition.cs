using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using DBProc.SysConfig;
using Drv.Util;
using Motion.UserDefine;

namespace VisionBase
{
    public class cPosition
    {
        public class cInfomation
        {

            public double Velocity     { get; private set; }
            public double Acceleration { get; private set; }
            public double Deceleration { get; private set; }
            public bool   UseOffset    { get; private set; }
            public double OffsetMin    { get; private set; }
            public double OffsetMax    { get; private set; }

            public cInfomation()
            {
            }
            public cInfomation(double pVelocity, double pAcceleration, double pDeceleration, bool pUseOffset, double pOffsetMin, double pOffsetMax)
            {

                Velocity     = pVelocity;
                Acceleration = pAcceleration;
                Deceleration = pDeceleration;
                UseOffset    = pUseOffset;
                OffsetMin    = pOffsetMin;
                OffsetMax    = pOffsetMax;
            }
        }

        [Serializable]
        public class cData
        {
            public ePosition    Key          { get; set; }
            public double       Position     { get; set; }

            [XmlIgnore] public double       Offset       { get; set; }
            [XmlIgnore] public string       Name         { get; private set; }
            [XmlIgnore] public string       Discription  { get; private set; }
            [XmlIgnore] public eAxes        Axis         { get; private set; }
            [XmlIgnore] public cInfomation  Info         { get; private set; }

            public cData()
            {
            }
            public cData(ePosition pKey, string pName, string pDiscription, eAxes pAxis, cInfomation pInfo)
            {
                Key          = pKey;
                Name         = pName;
                Discription  = pDiscription;
                Axis         = pAxis;
                Info         = pInfo;
            }

            public void SetPosition(double pPosition)
            {
                Position = pPosition;
            }

            public double GetOriginalPosition()
            {
                return Position;
            }

            public double GetPosition()
            {
                if(Info.UseOffset) return Position + Offset;
                return Position;
            }

            public void SetOffset(double pOffset)
            {
                     if(pOffset < Info.OffsetMin) Offset = Info.OffsetMin;
                else if(pOffset > Info.OffsetMax) Offset = Info.OffsetMax;
                else                              Offset = pOffset;
            }

            public double GetOffset()
            {
                     if(Offset < Info.OffsetMin) return Info.OffsetMin;
                else if(Offset > Info.OffsetMax) return Info.OffsetMax;
                else                             return Offset;
            }
                 
        }

        #region < Singleton >
        private static readonly cPosition mInstance = new cPosition();
        public static cPosition Instance { get { return mInstance; } }
        #endregion

        private readonly Dictionary<ePosition,cData> mPosition = new Dictionary<ePosition,cData>();

        public cData this[ePosition pPt]
        {
            get
            {
                return mPosition[pPt];
            }
        }

        public cPosition()
        {
           
        }

        public void SetRecipeOffset(cParameter pParameter)
        {
            foreach (ePosition pt in Enum.GetValues(typeof(ePosition))) 
            {
                double offset = pParameter.GetValue<double>("OFFSET", pt);

                if(mPosition.ContainsKey(pt))
                {
                 mPosition[pt].Offset = offset;
                }
            }
        }

        public void LoadPosition(string pFilePath)
        {
            mPosition.Clear();
            cDBPositionProc.cData[] positionInfoData = cDBPositionProc.Instance.GetRows();
            cData[] loadDatas = cXml.Load<cData[]>(pFilePath);

            foreach (ePosition pt in Enum.GetValues(typeof(ePosition))) 
            {
                cDBPositionProc.cData infoData = positionInfoData.FirstOrDefault(p => p.Key == pt.ToString());
                cAxisAttribute axisAttr = cAxisAttribute.GetAttribute(pt);

                double  val       = 10;
                double  acc       = 10;
                double  dec       = 10;

                bool    useOffset = false;
                double  offsetMin = -1;
                double  offsetMax = 1;

                string name        = pt.ToString();
                eAxes  axis        = axisAttr.Axis;
                string discription = "";

                if (infoData != null)
                {
                    name = infoData.Name;
                    discription = infoData.Discription;

                    double.TryParse(infoData.Velocity         ,out val);
                    double.TryParse(infoData.Acceletation     ,out acc);
                    double.TryParse(infoData.Deceletation     ,out dec);
                    bool  .TryParse(infoData.UseOffset        ,out useOffset);
                    double.TryParse(infoData.NegativeMaxOffset,out offsetMin);
                    double.TryParse(infoData.PositiveMaxOffset,out offsetMax);
                }

                cInfomation info = new cInfomation(val, acc, dec, useOffset, offsetMin, offsetMax);
                cData       data = loadDatas?.FirstOrDefault(p => p.Key == pt);

                cData positionData = new cData(pt, name, discription, axis, info)
               {
                    Position = data == null ? 0 : data.Position
                };

                mPosition.Add(pt, positionData);
            }
        }

        public bool SavePosition(string pFilePath)
        {
            List<cData> dataArray = new List<cData>();
            foreach (var pt in mPosition)
                dataArray.Add(pt.Value);

            return cXml.Save(pFilePath, dataArray.ToArray());
        }

        public double Get(ePosition pPt)
        {
            return mPosition[pPt].GetPosition();
        }

        public double GetOriginal(ePosition pPt)
        {
            return mPosition[pPt].GetOriginalPosition();
        }

        public double GetOffset(ePosition pPt)
        {
            return mPosition[pPt].GetOffset();
        }

        public void SetOffset(ePosition pPt, double pValue)
        {
            mPosition[pPt].SetOffset(pValue);

        }

        public double GetOffsetMin(ePosition pPt)
        {
             return mPosition[pPt].Info.OffsetMin;
        }

        public double GetOffsetMax(ePosition pPt)
        {
             return mPosition[pPt].Info.OffsetMax;
        }

        public bool CheckRange(ePosition pPt, double pValue)
        {
            double min = GetOffsetMin(pPt);
            double max = GetOffsetMax(pPt);

            return (pValue >= min && pValue <= max);
        }

        internal bool ContainsKey(ePosition pt)
        {
            return mPosition.ContainsKey(pt);
        }
    }
}
