using System;
using System.Collections.Generic;
using System.Linq;
using DBProc.SysConfig;
using Drv.Util;
using ProjectCommon.Parameters;

namespace VisionBase
{
    public class cParameter
    {
        #region < Singleton >
        public static bool IsCreated = false;
        private static readonly cParameter mInstance = new cParameter();
        public static cParameter Instance { get { return mInstance; } }
        #endregion

        private readonly List<cParameterGroup> mGroupList = new List<cParameterGroup>();

        public cParameterGroup this[string pKey]
        {
            get
            {
                return mGroupList.FirstOrDefault(p => p.GroupKey == pKey);
            }
        }

        public cParameterGroup this[Enum pKey]
        {
            get
            {

                //Type t = pKey.GetType();
                //string groupId = t.Name;

                return this[pKey.ToString()];
            }
        }

        #region < Constructor >
        public cParameter()
        {
           // if (IsCreated) throw new Exception("This Class is Singleton Design");

            IsCreated = true;
        }

        public void Dispose()
        {

        }
        #endregion

        public void AddGroup(string pKey)
        {
            if (mGroupList.Any(p => p.GroupKey == pKey) == false)
            {
                mGroupList.Add(new cParameterGroup(pKey));
            }
        }

        public void CheckDefineRcp()
        {
            Type t = typeof(cParams.cRcp);
            Type[] memArray = t.GetNestedTypes().Where(p => p.BaseType == typeof(Enum)).ToArray();

            int sortNumber = cDBParamsProc.Instance.GetRowCount("IsRecipe = 'TRUE'") + 1;

            //Valid 0 = 정상, 1 = 소스 코드 정의 안됨, 2 = 소스 코드와 타입 불일치
            cDBParamsProc.Instance.ExecuteNonQuery("UPDATE TB_PARAMS SET Valid = '1' WHERE IsRecipe = 'TRUE'"); 

            foreach (Type mem in memArray)
            {
                foreach (Enum eKey in mem.GetEnumValues())
                {
                    string key = eKey.ToString();
                    cParameterAttribute attr = cParameterAttribute.GetAttribute(eKey);
                    cDBParamsProc.cData[] datas = cDBParamsProc.Instance.GetRows($"GroupKey = '{mem.Name}' AND Key = '{key}'");
                    if (datas.Length == 0)
                    {
                        cDBParamsProc.cData data = new cDBParamsProc.cData(mem.Name,key)
                        {
                            IsRecipe     = "TRUE",
                            SortNumber   = sortNumber++.ToString(),
                            Type         = attr.Type.ToString(),
                            DefaultValue = attr.DefaultValue,
                            Min          = attr.Min,
                            Max          = attr.Max,
                            Name         = key,
                            Valid        = "0",
                            AccessLevel = eAccessLevel.Maker.ToString(),
                        };
                        cDBParamsProc.Instance.InsertRow(data);
                    }
                    else if(datas[0].Type != attr.Type.ToString())
                    {
                        cDBParamsProc.Instance.ExecuteNonQuery($"UPDATE TB_PARAMS SET Valid = '2' WHERE GroupKey = '{mem.Name}' AND Key = '{key}'"); 
                    }
                    else
                    {
                        cDBParamsProc.Instance.ExecuteNonQuery($"UPDATE TB_PARAMS SET Valid = '0' WHERE GroupKey = '{mem.Name}' AND Key = '{key}'"); 
                    }
                }
            }
        }
        
        public void CheckDefineSystem()
        {
            Type[] memArray = new Type[] { typeof(cParams.eEquipment), typeof(cParams.eSystem) };
            foreach (Type mem in memArray)
            {
                string groupKey   = mem.Equals(typeof(cParams.eEquipment))? "EQUIPMENT" : "SYSTEM";
                int    sortNumber = cDBParamsProc.Instance.GetRowCount($"GroupKey = '{groupKey}'") + 1;
                cDBParamsProc.Instance.ExecuteNonQuery($"UPDATE TB_PARAMS SET Valid = '1' WHERE GroupKey = '{groupKey}'"); 

                foreach (Enum eKey in mem.GetEnumValues())
                {
                    string key = eKey.ToString();
                    cParameterAttribute attr = cParameterAttribute.GetAttribute(eKey);
                    cDBParamsProc.cData[] datas = cDBParamsProc.Instance.GetRows($"GroupKey = '{groupKey}' AND Key = '{key}'");
                    if (datas.Length == 0)
                    {
                        cDBParamsProc.cData data = new cDBParamsProc.cData(groupKey, key)
                        {
                            SortNumber   = sortNumber++.ToString(),
                            Type         = attr.Type.ToString(),
                            DefaultValue = attr.DefaultValue,
                            Min          = attr.Min,
                            Max          = attr.Max,
                            Name         = key,
                            Valid        = "0",
                            AccessLevel  = eAccessLevel.Maker.ToString(),
                        };
                        cDBParamsProc.Instance.InsertRow(data);
                    }
                    else if(datas[0].Type != attr.Type.ToString())
                    {
                        cDBParamsProc.Instance.ExecuteNonQuery($"UPDATE TB_PARAMS SET Valid = '2' WHERE GroupKey = '{groupKey}' AND Key = '{key}'");
                    }
                    else
                    {
                        cDBParamsProc.Instance.ExecuteNonQuery($"UPDATE TB_PARAMS SET Valid = '0' WHERE GroupKey = '{groupKey}' AND Key = '{key}'");
                    }
                }
            }
        }

        private void CheckDefinePosition()
        {

            //Type[] memArray = new Type[] { typeof(cDefineParms.cPt1), typeof(cDefineParms.cPt2), typeof(cDefineParms.cPt3), typeof(cDefineParms.cPt4) };

            //int id = cDBPositionProc.Instance.GetRowCount();
            //foreach (Type mem in memArray)
            //{
            //    string[] keys = mem.GetEnumNames();
            //    foreach (string key in keys)
            //    {
            //        int cnt = cDBPositionProc.Instance.GetRowCount("Key == '{0}'", key);

            //        if (cnt == 0)
            //        {
            //            while (cDBPositionProc.Instance.GetRowCount("ID == '{0}'", id.ToString()) == 1) id++;

            //            cDBPositionProc.cData data = new cDBPositionProc.cData(key)
            //            {
            //                ID = id.ToString()
            //            };
            //            cDBPositionProc.Instance.InsertRow(data);
            //        }
            //    }
            //}
        }

        public void CheckDefineParameter()
        {
            CheckDefineSystem();
            CheckDefinePosition();
            CheckDefineRcp();
        }

        public void InitRecipeParameter()
        {
            cDBParamsProc.cData[] datas = cDBParamsProc.Instance.GetRows();
            datas = datas.OrderBy(p => Convert.ToInt32( p.SortNumber)).ToArray();

            foreach (cDBParamsProc.cData param in datas) 
            {
                AddParameter(param);
            }

            cDBPositionProc.cData[] ptDatas = cDBPositionProc.Instance.GetRows("UseOffset = 'TRUE'");

            foreach (cDBPositionProc.cData param in ptDatas)
            {
                cDBParamsProc.cData pt = new cDBParamsProc.cData()
                {
                    GroupKey     = "OFFSET",
                    SortNumber   = "",
                    Type         = "DOUBLE",
                    Key          = param.Key,
                    Name         = param.Name,
                    Discription  = param.Discription,
                    Min          = param.NegativeMaxOffset,
                    Max          = param.PositiveMaxOffset,
                    Unit         = "mm",
                    AccessLevel  = "0",
                    Underline    = "False",
                    UserDefine   = "False",
                    Visible      = "False"
                };

                AddParameter(pt);
            }
        }

        public void AddParameter(cDBParamsProc.cData pData)
        {
            AddGroup(pData.GroupKey);

            if (Enum.TryParse(pData.Type, out eParamType paramType) == false) throw new Exception(string.Format("지원하지 않는 pData.Type입니다."));
                
            Enum.TryParse(pData.Type, out eAccessLevel accessLevel);

            //if (data != null)
            {
                cParamOption option = new cParamOption(pData.Key)
                {
                    Name         = pData.Name,
                    Discription  = pData.Discription,
                    Unit         = pData.Unit,
                    AccessLevel  = accessLevel,
                    UseUnderLine = pData.Underline.ToUpper() == "TRUE",
                    Visible      = pData.Visible  .ToUpper() == "TRUE",
                    ParamType    = paramType,
                    DetailType   = pData.TypeDetail
                };

                Type dataType = option.GetDataType();

                cValueTypeConvert.Set(dataType, pData.Min           , out dynamic min);
                cValueTypeConvert.Set(dataType, pData.Max           , out dynamic max);
                cValueTypeConvert.Set(dataType, pData.DefaultValue  , out dynamic defaultValue);

                option.Min = min;
                option.Max = max;
                option.Default = defaultValue;


                this[pData.GroupKey].AddParameter(option);
            }
        }

        public dynamic GetValue(string pGroupKey, string pParamerKey)
        {
            if (mGroupList.Any(p => p.GroupKey == pGroupKey) == false) return false;
             
            return this[pGroupKey][pParamerKey].Value;

        }



        public T GetValue<T>(string pGroupKey, Enum pParamerKey)
        {
            try
            {
                if(this[pGroupKey]?[pParamerKey]?.Value == null) return default(T);
                else return this[pGroupKey]?[pParamerKey]?.Value;
            }
            catch
            {
                return default;
            }
        }
        public T GetValue<T>(string pGroupKey, string pParamerKey)
        {
            try
            {
                return this[pGroupKey]?[pParamerKey]?.Value;
            }
            catch(Exception)
            {
                if(this[pGroupKey] == null) throw new Exception($"Group [{pGroupKey}] is not defined");
                if(this[pGroupKey][pParamerKey] == null) throw new Exception($"[{pGroupKey}][{pParamerKey}] is not defined");
                if(this[pGroupKey][pParamerKey].GetDataType() == null)
                {

                    throw new Exception($"Type of [{pGroupKey}][{pParamerKey}] is not defined");
                }
                throw;
            }
        }

        public void SetValue<T>(string pGroupKey, string pParamerKey, T pValue)
        {
            if (mGroupList.Any(p => p.GroupKey == pGroupKey) == false) return;

            cParameterGroup group = this[pGroupKey];
            cDataStruct data = group[pParamerKey];
            if(data == null) return;
            data.Value = pValue;

           // this[pGroupKey][pParamerKey].Value = pValue;
        }


        #region # Parameters Get & Set #
        public dynamic Get(Enum pKey)
        {
                 if(pKey.GetType() == typeof(cParams.eEquipment)) return GetEQP(pKey);
            else if(pKey.GetType() == typeof(cParams.eSystem   )) return GetSYS(pKey);
            else if(pKey.GetType().DeclaringType == typeof(cParams.cRcp      )) return GetRCP(pKey);
            return null;
        }
        public dynamic Set(Enum pKey, dynamic pValue)
        {
            if (pKey.GetType() == typeof(cParams.eEquipment)) return SetEQP(pKey, pValue);
            else if (pKey.GetType() == typeof(cParams.eSystem)) return SetSYS(pKey, pValue);
            else if (pKey.GetType().DeclaringType == typeof(cParams.cRcp)) return SetRCP(pKey, pValue);
            return null;
        }
        public dynamic GetEQP(Enum pKey)
        {
            return this["EQUIPMENT"][pKey].Value;
        }
        public dynamic SetEQP(Enum pKey, dynamic pValue)
        {
            return this["EQUIPMENT"][pKey].Value = pValue;
        }

        public dynamic GetSYS(Enum pKey)
        {
            return this["SYSTEM"][pKey].Value;
        }

        public dynamic SetSYS(Enum pKey, dynamic pValue)
        {
            return this["SYSTEM"][pKey].Value = pValue;
        }

        public dynamic GetRCP(Enum pRecipeEnum)
        {
            Type t = pRecipeEnum.GetType();

            string groupId = t.Name;
            cParameterGroup group = this[groupId];
            cDataStruct data = group[pRecipeEnum];

            return data.Value;
        }

        public dynamic SetRCP(Enum pRecipeEnum, dynamic pValue)
        {
            Type t = pRecipeEnum.GetType();

            string groupId = t.Name;
            cParameterGroup group = this[groupId];
            cDataStruct data = group[pRecipeEnum];
            data.Value = pValue;
            return data.Value;
        }
        #endregion

        #region # Parameters Save & Load #
        public bool Save(string pFilePath, params string[] GroupKey)
        {
            List<cSaveDataStruct> saveDataList = new List<cSaveDataStruct>();

            foreach (string pGKey in GroupKey)
            {
                cParameterGroup paramGroup = this[pGKey];

                if (paramGroup == null) continue;

                cSaveDataStruct saveData = new cSaveDataStruct
                {
                    GroupKey = pGKey,
                    Datas    = new cDataStruct[paramGroup.Count()]
                };

                for (int i = 0; i < saveData.Datas.Length; i++)
                {
                    saveData.Datas[i] = new cDataStruct
                    {
                        Key      = paramGroup[i].Key,
                        StrValue = paramGroup[i].StrValue
                    };
                }
                saveDataList.Add(saveData);
            }
            return cXml.Save(pFilePath, saveDataList.ToArray());
        }

        public void Load(string pFilePath, params string[] GroupKey)
        {
            cSaveDataStruct[] loadDatas = cXml.Load<cSaveDataStruct[]>(pFilePath);

            if (loadDatas == null)
            {
                Save(pFilePath, GroupKey);
                loadDatas = cXml.Load<cSaveDataStruct[]>(pFilePath);
            }

            foreach (cSaveDataStruct loadData in loadDatas)
            {
                cParameterGroup paramGroup = this[loadData.GroupKey];

                if (paramGroup == null) continue;

                for (int i = 0; i < paramGroup.Count(); i++)
                {
                    cDataStruct data = paramGroup[i];

                    if (data == null) continue;
                    cDataStruct loadDataValue = loadData.Datas.FirstOrDefault(p => p.Key == data.Key);

                    if (loadDataValue == null)
                    {
                        data.SetDefault();
                    }
                    else
                    {
                        if(loadDataValue.StrValue == null)
                        {
                            
                        }
                        else
                        {
                            data.StrValue = loadDataValue.StrValue;
                        }
                    }
                }
            }
        } 
        #endregion
    }
}
