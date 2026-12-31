using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace Drv.Util
{
    public class cXml
    {
        public static void SaveTask(string pPath, object pSt)
        {
            _ = Task.Run(() =>
            {
                Save(pPath, pSt);
            });
        }

        public static bool Save(string pPath, object pSt)
        {
            TextWriter writer = null;

            try
            {
                if (pSt == null) return false;
                string dirPath = pPath?.Substring(0, pPath.LastIndexOf(@"\"));
                if (!Directory.Exists(dirPath))
                    Directory.CreateDirectory(dirPath);

                var serializer = new XmlSerializer(pSt.GetType());

                writer = new StreamWriter(pPath, false);

                serializer.Serialize(writer, pSt);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                return false;
            }
            finally
            {
                if (writer != null)
                {
                    writer.Close();
                    writer.Dispose();
                }
            }
            return true;
        }

        public static T Load<T> (string pFileName)
        {
            try
            {
                if (System.IO.File.Exists(pFileName) == false) return default;

                FileStream fs = null;
                T st = default;
                try
                {
                    var serializer = new XmlSerializer(typeof(T));

                    fs = new FileStream(pFileName, FileMode.OpenOrCreate);

                    st = (T)serializer.Deserialize(fs);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(pFileName);
                    Console.WriteLine(ex);
                    return default;
                }
                finally { if (fs != null) fs.Dispose(); }
                return st;
            }
            catch
            {

                return default;
            }
        }

        public static T XmlStreamToObject<T>(MemoryStream pMs)
        {
            try
            {
                T st = default;
                try
                {
                    pMs.Position = 0;
                    var serializer = new XmlSerializer(typeof(T));
                    st = (T)serializer.Deserialize(pMs);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                }
                return st;
            }
            catch
            {
                return default;
            }
        }

        public static T XmlStringToObject<T>(string pXmlString)
        {
            try
            {
                var ms = new MemoryStream();

                var buffer = Encoding.UTF8.GetBytes(pXmlString);
                ms.Write(buffer, 0, buffer.Length);

                return XmlStreamToObject<T>(ms);
            }
            catch
            {
                return default;
            }
        }

        public static string ObjectXmlString(object pSt)
        {
            MemoryStream mem = ObjectToXmlStream(pSt);
            byte[] bytes = mem.ToArray();   
            return Encoding.Default.GetString(bytes);
        }

        public static MemoryStream ObjectToXmlStream(object pSt)
        {
            var ms = new MemoryStream();
            try
            {
                var serializer = new XmlSerializer(pSt.GetType());


                TextWriter writer = new StreamWriter(ms);

                serializer.Serialize(writer, pSt);

            }
            catch (Exception)
            {
                return null;
            }
            return ms;
        }

        public static void ReadXmlElementData(XmlTextReader xtr, StringBuilder pSb)
        {
            string Element;

            Element = xtr.LocalName;

            if (xtr.NodeType == XmlNodeType.Element)
            {
                pSb.Append(string.Format("{0}\t", Element));


                if (xtr.IsEmptyElement)
                {

                    return;
                }

                while (xtr.Read())
                {
                    if (xtr.NodeType == XmlNodeType.Text)
                    {
                        pSb.Append(string.Format("{0}\t", xtr.Value));
                        while (xtr.Read()) if (xtr.NodeType == XmlNodeType.EndElement) break;

                        break;
                    }
                    else if (xtr.NodeType == XmlNodeType.Element)
                    {
                        ReadXmlElementData(xtr, pSb);
                    }
                    else if (xtr.NodeType == XmlNodeType.EndElement && xtr.LocalName == Element)
                    {
                        break;
                    }
                    else continue;
                }

            }

        }

        public static string ReadXml(Stream pSource, StringBuilder pSb)
        {
            XmlTextReader xtr = null;
            try
            {
                pSource.Position = 0;
                xtr = new XmlTextReader(pSource);

                xtr.Read();
                while (xtr.Read()) ReadXmlElementData(xtr, pSb);

                xtr.Close();

                return pSb.ToString();
            }
            catch (Exception)
            {
                return "";
            }
            finally
            {
                xtr.Close();
            }
        }
    }
}
