using System.Collections.Generic;
using System.Linq;
namespace DBProc.SysConfig
{
    public class cDBParamsProc : cDBProcBase<cDBParamsProc.cData>
    {
        [cDBTable("TB_PARAMS")]
        public class cData : cDBDataBase
        {
            [cDBField(cDBFieldAttribute.eDataType.BOOLEAN   , 4, false, true , "FALSE")] public string IsRecipe    { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT      , 0, true , true , "")     ] public string GroupKey    { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.INTEGER   , 0, false, true , "")     ] public string SortNumber  { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT      , 0, false, true , "")     ] public string Type        { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT      , 0, false, true , "")     ] public string TypeDetail  { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT      , 0, true , true , "")     ] public string Key         { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT      , 0, false, true , "")     ] public string Name        { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT      , 0, false, false, "")     ] public string Discription { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT      , 0, false, false, "")     ] public string Min         { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT      , 0, false, false, "")     ] public string Max         { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT      , 0, false, true , "")     ] public string DefaultValue{ get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT      , 0, false, false, "")     ] public string Unit        { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.INTEGER   , 0, false, false, "0")    ] public string AccessLevel { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.BOOLEAN   , 4, false, false, "FALSE")] public string Underline   { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.BOOLEAN   , 4, false, false, "FALSE")] public string UserDefine  { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.BOOLEAN   , 4, false, false, "TRUE") ] public string Visible     { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.BOOLEAN   , 4, false, true , "FALSE")] public string Valid       { get; set; }
            //Valid 0 = 정상, 1 = 소스 코드 정의 안됨, 2 = 소스 코드와 타입 불일치, 3 = 키 값 불일치

            public cData(){}
            public cData(string pGKey, string pKey)
            {
                IsRecipe = "FALSE";
                GroupKey = pGKey;
                Type = "UNKNOWN";
                TypeDetail = "None"; 
                Key = pKey;
                Name = "NEW";
                Discription = "";
                Min = "";
                Max = "";
                DefaultValue = "";
                Unit = "";
                Underline = "FALSE";
                UserDefine = "FALSE";
                Visible = "TRUE";
            }

        }

        #region < Singleton >
        private static readonly cDBParamsProc mInstance = new cDBParamsProc();
        public static cDBParamsProc Instance { get { return mInstance; } }
        #endregion

        #region < Constructors >
        public cDBParamsProc(){ }
        #endregion

        #region < Public Methods >
        public void Initialize(string pFilePath, bool pIsKeepCon)
        {
            Query = new cSQLiteQueryProc(pFilePath,pIsKeepCon);
            base.Initialize(Query);
        }


        public string[] GetRecipeGroupList()
        {
            cDBParamsProc.cData[] datas = cDBParamsProc.Instance.GetRows("IsRecipe = 'TRUE' GROUP BY GroupKey");

            List<string> list = new List<string>();
            list.AddRange(datas.Select(p => p.GroupKey).ToArray());
            list.Add("OFFSET");

            for(int i= 0; i< list.Count - 1; i++)
            {
                string key = list[i];

                for(int j= i + 1; j< list.Count; j++)
                {
                    if(list[i] == list[j]) list.Remove(list[j]);
                }
            }
            return list.ToArray();
       }
        #endregion
    }
}
