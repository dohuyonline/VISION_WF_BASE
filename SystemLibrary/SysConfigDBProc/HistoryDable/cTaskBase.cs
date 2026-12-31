using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Threading;

namespace DBProc.SysConfig
{
    public abstract class cTaskBase<T> : cDBProcBase<T> where T : new()
    {
        private bool mIsDisposed = false;
        private Thread mThread;
        private readonly ConcurrentQueue<cUpdateData> UpdateQueue = new ConcurrentQueue<cUpdateData>();
        private readonly ConcurrentQueue<cInsertData> InsertQueue = new ConcurrentQueue<cInsertData>();
        private readonly ConcurrentQueue<string> QueryQueue = new ConcurrentQueue<string>();
        private string PrmaryKey;

        private SemaphoreSlim mSemaphore = new SemaphoreSlim(1);
        public cTaskBase(string pPrmaryKey)
        {
            PrmaryKey = pPrmaryKey;
            mThread = new Thread(UpdateThread);
            mThread.IsBackground = true;
            mThread.Start();
        }
        public void Dispose()
        {
            mIsDisposed = true;
        }

        public abstract bool AddData(string InnerID) ;


        public void AddData(T pData)
        {
            mSemaphore.Wait();
            try
            {
                
                string data = GetInsertQuery(pData);
                QueryQueue.Enqueue(data);
            }
            finally { mSemaphore.Release(); }
        }

        public virtual bool IsExist(string InnerID)
        {
            return GetRowCount($"{PrmaryKey} = '{InnerID}'") > 0;
        }

        public void AddUpdate(cUpdateData pData)
        {
            UpdateQueue.Enqueue(pData);
        }

        public void AddUpdateStringFormat(string pPrmaryKey, string[] pDataKey, string[] pValue)
        {
            mSemaphore.Wait();
            try
            {
                cUpdateData data = new cUpdateData(pPrmaryKey, pDataKey, pValue);
                UpdateQueue.Enqueue(data);
            }
            finally{ mSemaphore.Release(); }
        }

        public void AddInserStringFormat(string[] pDataKey, string[] pValue)
        {
            mSemaphore.Wait();
            try
            {
                cInsertData data = new cInsertData(pDataKey, pValue);
                InsertQueue.Enqueue(data);
            }
            finally { mSemaphore.Release(); }
        }




        public int QueueCount()
        {
            return UpdateQueue.Count;
        }

        private void UpdateThread()
        {
            while (mIsDisposed == false)
            {
                try
                {
                    if (UpdateQueue.Count > 0)
                    {
                        if (UpdateQueue.TryDequeue(out cUpdateData data))
                        {
                            if(string.IsNullOrWhiteSpace(data.PrmaryKey)) continue;

                            if (IsExist(data.PrmaryKey) == false) AddData(data.PrmaryKey);

                            StringBuilder sb = new StringBuilder();

                            for(int i = 0; i < data.DataKey.Length; i++)
                            {
                                if(data.DataKey[i] != null)
                                {
                                    sb.Append($"{data.DataKey[i]} = '{data.Value[i]}' ");

                                    sb.Append(",");
                                }
                            }
                            string setStr = sb.ToString();
                            if(setStr.EndsWith(",") )
                            {
                                setStr = setStr.Remove( setStr.LastIndexOf(","));
                            }
                            ExecuteNonQuery($"UPDATE {TableName} SET {setStr} WHERE {PrmaryKey} = '{data.PrmaryKey}'");
                        }
                    }
                    
                    if (InsertQueue.Count > 0)
                    {
                        if (InsertQueue.TryDequeue(out cInsertData data))
                        {
                            string key = string.Join(",", data.DataKey);
                            string values = string.Join("','", data.Value);
                            values = $"'{values}'";
                            string strQuery = string.Format("INSERT INTO {0} ({1}) VALUES ({2})", TableName, key, values);
                            ExecuteNonQuery(strQuery);
                        }
                    }

                    if (QueryQueue.Count > 0)
                    {
                        if (QueryQueue.TryDequeue(out string strQuery))
                        {
                            ExecuteNonQuery(strQuery);
                        }
                    }


                    Thread.Sleep(100);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("UpdateThread" + ex.ToString());
                }
            }
        }
    }
}
 