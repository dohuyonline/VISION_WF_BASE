using System;
using System.Drawing;
using System.Net;
using System.Xml.Serialization;
namespace ProjectCommon.Parameters
{
    [Serializable]
    public class cDataStruct
    {
        public string Key { get;  set; }

        public string StrValue { get; set; }

        public object Tag { get; set; }

       [XmlIgnore]
        public dynamic Value
        {
            get
            {
                cParamOption option = this as cParamOption;

                Type t = option.GetDataType();

                if(string.IsNullOrWhiteSpace(StrValue))
                {
                    if (Default == null)
                    {
                        StrValue = Activator.CreateInstance(t).ToString();
                    }
                    else
                    {
                        StrValue = Default.ToString();
                    }
                }

                cValueTypeConvert.Set(t, StrValue, out dynamic dest);


                return  CheckValue(t, dest);
            }
            set
            {
                cParamOption option = this as cParamOption;
                Type t = option.GetDataType();

                if (cValueTypeConvert.Set(t, value.ToString(), out dynamic dest))
                {
                    StrValue = CheckValue(t, dest).ToString();
                }
            }
        }

       [XmlIgnore]
       public dynamic Min { get; set; }
       [XmlIgnore]
       public dynamic Max { get; set; }
       [XmlIgnore]
       public dynamic Default { get; set; }

        public cDataStruct(){}
        public cDataStruct(string pKey)
        {
            Key = pKey;
            Tag = null;

        }

        public virtual void Update(object pValue)
        {
            StrValue = pValue.ToString();
        }

        public virtual Type GetDataType()
        {
            return typeof(bool);
        }


        public virtual void SetDefault()
        {
        }

        #region # Check Value Bounds #

        private Size CheckValue(Size pValue, Size pMax, Size pMin)
        {
            if (pValue.Width > pMax.Width) pValue.Width = pMax.Width;
            else if (pValue.Width < pMin.Width) pValue.Width = pMin.Width;
            if (pValue.Height > pMax.Height) pValue.Height = pMax.Height;
            else if (pValue.Height < pMin.Height) pValue.Height = pMin.Height;

            return pValue;
        }

        private SizeF CheckValue(SizeF pValue, SizeF pMax, SizeF pMin)
        {
            if (pValue.Width > pMax.Width) pValue.Width = pMax.Width;
            else if (pValue.Width < pMin.Width) pValue.Width = pMin.Width;
            if (pValue.Height > pMax.Height) pValue.Height = pMax.Height;
            else if (pValue.Height < pMin.Height) pValue.Height = pMin.Height;
            return pValue;
        }

        private Point CheckValue(Point pValue, Point pMax, Point pMin)
        {
            if (pValue.X > pMax.X) pValue.X = pMax.X;
            else if (pValue.X < pMin.X) pValue.X = pMin.X;
            if (pValue.Y > pMax.Y) pValue.Y = pMax.Y;
            else if (pValue.Y < pMin.Y) pValue.Y = pMin.Y;
            return pValue;
        }

        private PointF CheckValue(PointF pValue, PointF pMax, PointF pMin)
        {

            if (pValue.X > pMax.X) pValue.X = pMax.X;
            else if (pValue.X < pMin.X) pValue.X = pMin.X;
            if (pValue.Y > pMax.Y) pValue.Y = pMax.Y;
            else if (pValue.Y < pMin.Y) pValue.Y = pMin.Y;
            return pValue;
        }

        protected double CheckValue(double pValue, double pMax, double pMin)
        {
            if (pMax == 0 && pMin == 0) return pValue;
            if (pValue > pMax) pValue = pMax;
            else if (pValue < pMin) pValue = pMin;
            return pValue;
        }

        protected int CheckValue(int pValue, int pMax, int pMin)
        {
            if (pMax == 0 && pMin == 0) return pValue;
            if (pValue > pMax) pValue = pMax;
            else if (pValue < pMin) pValue = pMin;
            return pValue;
        }

        protected bool CheckValue(bool pValue, bool pMax = false, bool pMin = false)
        {
            if(pMax && pMin) return true;
            if(!pMax && !pMin) return false;
            return pValue;
        }

        public dynamic CheckValue(Type pT,dynamic pValue)
        {
             if (pT == typeof (string))
            {
                if(pValue == null) return Convert.ChangeType("", pT);
                return pValue;
            }

            if (pValue.GetType().BaseType == typeof(Enum))
            {
                var v = this.CheckValue(Convert.ToInt32(pValue), Convert.ToInt32(Max), Convert.ToInt32(Min));

                if (pValue.GetType() == typeof(Enum)) return pValue;
                var enumName = Enum.GetName(pT, v);

                var checkResult = Convert.ChangeType(Enum.Parse(pT, enumName), pT);
                return checkResult;
            }
            else if (pValue.GetType() == typeof(IPAddress))
            {
                return pValue;
            }
            if (Max == null) Max = pValue;
            if(Min == null) Min = pValue;
            return CheckValue(pValue, Max, Min);
        }

        public dynamic CheckValue(dynamic pValue)
        {
            return CheckValue(pValue);
        }
        #endregion

    }

    

}