using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace Drv.Util
{
    public class cUserINI : cConvert, IDisposable
    {
        #region < External Methods >
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        internal static extern bool WritePrivateProfileString(string lpAppName, string lpKeyName, string lpReturnString, string lpFilePath);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        internal static extern int GetPrivateProfileString(string lpAppName, string lpKeyName, string lpDefault, StringBuilder lpReturnedString, int size, string lpFilePath);
        [DllImport("kernel32.dll")]
        public static extern uint GetPrivateProfileSection(string IpAppName, byte[] IpPairValues, uint nSize, string IpFileName);
        #endregion

        #region < Static Methods >
        public static bool Serialize(string pPath, object pSource, string pSection = null)
        {
            try
            {
                cUserINI pUserINI = new cUserINI(pPath);

                if (pUserINI == null) return false;
                if (pSource == null) return false;

                Type fieldsType = pSource.GetType();
                FieldInfo[] fields = fieldsType.GetFields(BindingFlags.Public | BindingFlags.Instance);

                for (int i = 0; i < fields.Length; i++)
                {
                    string Key = fields[i].Name;
                    string SectionKey = pSection ?? fieldsType.Name;
                    object fieldValue = fields[i].GetValue(pSource);
                    string Value = "";
                    if (fields[i].FieldType.BaseType == typeof(Enum))
                    {
                        Value = Convert.ToInt32(fieldValue).ToString();
                    }
                    else if (fields[i].FieldType.BaseType == typeof(Array))
                    {
                        if (fieldValue is Array arrayValue)
                        {
                            foreach (object o in arrayValue)
                                Value = string.Format("{0}{1},", Value, o);
                            Value = Value.Remove(Value.Length - 1);
                        }
                    }
                    else
                    {
                        Value = (fieldValue == null) ? "" : fieldValue.ToString();
                    }
                    pUserINI.Save(SectionKey, Key, Value);
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool Deserialize(string pPath, object pSource, string pSection = null)
        {
            try
            {
                cUserINI pUserINI = new cUserINI(pPath);
                if (pUserINI == null) return false;
                if (pSource == null) return false;

                Type fieldsType = pSource.GetType();

                FieldInfo[] fields = fieldsType.GetFields(BindingFlags.Public | BindingFlags.Instance);

                for (int i = 0; i < fields.Length; i++)
                {
                    string Key = fields[i].Name;
                    string buffer = null;
                    string SectionKey = pSection ?? fieldsType.Name;
                    pUserINI.Load(SectionKey, Key, ref buffer);

                    object typeValue = StringConvert(buffer, fields[i].FieldType);
                    if (typeValue == null)
                    {
                        if (fields[i].FieldType.BaseType == typeof(Enum))
                        {
                            if (string.IsNullOrWhiteSpace(buffer) == true) continue;
                            object enumValue = Enum.Parse(fields[i].FieldType, buffer);
                            typeValue = enumValue;
                        }
                        else if (fields[i].FieldType.BaseType == typeof(Array))
                        {
                            if (string.IsNullOrWhiteSpace(buffer) == true) continue;

                            string[] arrayBuffer = buffer.Split(',');

                            if (fields[i].FieldType == typeof(bool[]))
                            {
                                bool[] arrayValue = new bool[arrayBuffer.Length];
                                for (int idx = 0; idx < arrayValue.Length; idx++) arrayValue[idx] = Convert.ToBoolean(arrayBuffer[idx]);
                                typeValue = arrayValue;
                            }
                            else if (fields[i].FieldType == typeof(string[]))
                            {
                                string[] arrayValue = new string[arrayBuffer.Length];
                                for (int idx = 0; idx < arrayValue.Length; idx++) arrayValue[idx] = arrayBuffer[idx];
                                typeValue = arrayValue;
                            }
                        }
                    }

                    if (typeValue != null) fields[i].SetValue(pSource, typeValue);
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        #endregion
        
        #region < Fields >
        private string mName = string.Empty;
        #endregion

        #region < Properties >
        public string FullName
        {
            get { return mName; }
            set { mName = value; }
        }
        #endregion

        #region < Constructors >
        public cUserINI() { }
        public cUserINI(string pFullName) 
        { 
            FullName = pFullName;

            string dir = FullName.Substring(0, FullName.LastIndexOf("\\"));

            if (System.IO.Directory.Exists(dir))
            {

            }
            else
            {
                System.IO.Directory.CreateDirectory(dir);
            }
        }

        public void Dispose()
        {
            mName = null;
        }
        #endregion

        #region < Methods >
        public void Load(string strSec, string strKey, ref bool bValue)
        {
            StringBuilder pBuffer = new StringBuilder(1024);
            GetPrivateProfileString(strSec.Trim(), strKey.Trim(), "", pBuffer, 1024, FullName);
            string strValue = pBuffer.ToString();
            if (strValue.Trim().Equals("1"))
                bValue = true;
            else
                bValue = false;
        }
        public void Save(string strSec, string strKey, bool bValue)
        {
            string strValue = (bValue) ? "1" : "0";

            WritePrivateProfileString(strSec.Trim(), strKey.Trim(), strValue.Trim(), FullName);
        }

        public void Load(string strSec, string strKey, ref byte nValue)
        {
            StringBuilder pBuffer = new StringBuilder(1024);
            GetPrivateProfileString(strSec.Trim(), strKey.Trim(), "", pBuffer, 1024, FullName);
            string strValue = pBuffer.ToString();
            byte.TryParse(strValue.Trim(), out nValue);
        }

        public void Load(string strSec, string strKey, ref short nValue)
        {
            StringBuilder pBuffer = new StringBuilder(1024);
            GetPrivateProfileString(strSec.Trim(), strKey.Trim(), "", pBuffer, 1024, FullName);
            string strValue = pBuffer.ToString();
            short.TryParse(strValue.Trim(), out nValue);
        }
        public void Save(string strSec, string strKey, short nValue)
        {
            string strValue = nValue.ToString();

            WritePrivateProfileString(strSec.Trim(), strKey.Trim(), strValue.Trim(), FullName);
        }

        public void Load(string strSec, string strKey, ref int nValue)
        {
            StringBuilder pBuffer = new StringBuilder(1024);
            GetPrivateProfileString(strSec.Trim(), strKey.Trim(), "", pBuffer, 1024, FullName);
            string strValue = pBuffer.ToString();
            int.TryParse(strValue.Trim(), out nValue);
        }
        public void Save(string strSec, string strKey, int nValue)
        {
            string strValue = nValue.ToString();

            WritePrivateProfileString(strSec.Trim(), strKey.Trim(), strValue.Trim(), FullName);
        }

        public void Load(string strSec, string strKey, ref uint nValue)
        {
            StringBuilder pBuffer = new StringBuilder(1024);
            GetPrivateProfileString(strSec.Trim(), strKey.Trim(), "", pBuffer, 1024, FullName);
            string strValue = pBuffer.ToString();
            uint.TryParse(strValue.Trim(), out nValue);
        }
        public void Save(string strSec, string strKey, uint nValue)
        {
            string strValue = nValue.ToString();

            WritePrivateProfileString(strSec.Trim(), strKey.Trim(), strValue.Trim(), FullName);
        }

        public void Load(string strSec, string strKey, ref long lValue)
        {
            StringBuilder pBuffer = new StringBuilder(1024);
            GetPrivateProfileString(strSec.Trim(), strKey.Trim(), "", pBuffer, 1024, FullName);
            string strValue = pBuffer.ToString();
            long.TryParse(strValue.Trim(), out lValue);
        }
        public void Save(string strSec, string strKey, long lValue)
        {
            string strValue = lValue.ToString();

            WritePrivateProfileString(strSec.Trim(), strKey.Trim(), strValue.Trim(), FullName);
        }

        public void Load(string strSec, string strKey, ref ulong lValue)
        {
            StringBuilder pBuffer = new StringBuilder(1024);
            GetPrivateProfileString(strSec.Trim(), strKey.Trim(), "", pBuffer, 1024, FullName);
            string strValue = pBuffer.ToString();
            ulong.TryParse(strValue.Trim(), out lValue);
        }
        public void Save(string strSec, string strKey, ulong lValue)
        {
            string strValue = lValue.ToString();

            WritePrivateProfileString(strSec.Trim(), strKey.Trim(), strValue.Trim(), FullName);
        }

        public void Load(string strSec, string strKey, ref float fValue)
        {
            StringBuilder pBuffer = new StringBuilder(1024);
            GetPrivateProfileString(strSec.Trim(), strKey.Trim(), "", pBuffer, 1024, FullName);
            string strValue = pBuffer.ToString();
            float.TryParse(strValue.Trim(), out fValue);
        }
        public void Save(string strSec, string strKey, float fValue)
        {
            string strValue = fValue.ToString();

            WritePrivateProfileString(strSec.Trim(), strKey.Trim(), strValue.Trim(), FullName);
        }

        public void Load(string strSec, string strKey, ref double dValue)
        {
            StringBuilder pBuffer = new StringBuilder(1024);
            GetPrivateProfileString(strSec.Trim(), strKey.Trim(), "", pBuffer, 1024, FullName);
            string strValue = pBuffer.ToString();
            double.TryParse(strValue.Trim(), out dValue);
        }
        public void Save(string strSec, string strKey, double dValue)
        {
            string strValue = dValue.ToString();

            WritePrivateProfileString(strSec.Trim(), strKey.Trim(), strValue.Trim(), FullName);
        }

        public void Load(string strSec, string strKey, ref string strValue)
        {
            StringBuilder pBuffer = new StringBuilder(1024);
            GetPrivateProfileString(strSec.Trim(), strKey.Trim(), "", pBuffer, 1024, FullName);
            strValue = pBuffer.ToString();
        }
        public void Save(string strSec, string strKey, string strValue)
        {
            bool bEnable = WritePrivateProfileString(strSec.Trim(), strKey.Trim(), strValue.Trim(), FullName);
            if (bEnable)
                return;
        }
        public string[] GetKeys(string section)
        {
            byte[] buffer = new byte[1024 * 24];
            uint flag = GetPrivateProfileSection(section, buffer, (uint)buffer.Length, FullName);

            return Encoding.Default.GetString(buffer).Split(new char[1] { '\0' }, StringSplitOptions.RemoveEmptyEntries);
        }
        public string LoadToString(string strSec, string strKey)
        {
            string result = "";
            Load(strSec, strKey, ref result);
            return result;
        }
        public string[] LoadToArrString(string section, string key)
        {
            string[] result;
            string[] strKeys = null;
            List<string> list = new List<string>();
            strKeys = GetKeys(section);
            foreach (string _key in strKeys)
            {

                string[] split = _key.Split('=');
                //if (split[0].Trim() == key)
                    list.Add(split[1].Trim());
            }
            result = list.ToArray();
            return result;
        }
        public Dictionary<string,string> LoadToArrString(string section)
        {
            string result;
            string[] strKeys = null;
            Dictionary<string, string> list = new Dictionary<string, string>();
            strKeys = GetKeys(section);
            foreach (string _key in strKeys)
            {
                string[] split = _key.Split('=');
                //if (split[0].Trim() == key)
                    list.Add(split[0], split[1]);
            }
            //result = list.ToArray();
            return list;
        }
        #endregion
    }
}
