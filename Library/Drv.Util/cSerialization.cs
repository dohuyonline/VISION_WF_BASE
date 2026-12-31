using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace Drv.Util
{
    public class cSerialization
    {
        public static object SerializeCopy(object pTarget)
        {
            IFormatter formatter = new BinaryFormatter();

            using (System.IO.MemoryStream stream = new System.IO.MemoryStream())
            {
                try
                {
                    formatter.Serialize(stream, pTarget);
                    stream.Position = 0;
                    IFormatter Deserializeformatter = new BinaryFormatter();
                    object changedModel = Deserializeformatter.Deserialize(stream);
                    stream.Close();
                    return changedModel;
                }
                catch
                {
                    throw;
                }
            }
        }

        public static bool SerializationToBinary(object pObj, string pFilePath)
        {
            Stream stream = null;
            IFormatter formatter = new BinaryFormatter();
            try
            {
                stream = new FileStream(pFilePath, FileMode.Create, FileAccess.Write, FileShare.None);
                formatter.Serialize(stream, pObj);
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                if (stream != null)
                {
                    stream.Close();
                    stream.Dispose();
                }
            }
            return true;
        }

        public static T DeserializationToBinary<T>(string pFilePath)
        {
            T value = default(T);

            Stream stream = null;
            IFormatter formatter = new BinaryFormatter();
            try
            {
                stream = new FileStream(pFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                value = (T)formatter.Deserialize(stream);
                stream.Close();
            }
            catch
            {
                return default(T);
            }
            finally { if (stream != null) stream.Dispose(); }

            return value;
        }

    }
}
