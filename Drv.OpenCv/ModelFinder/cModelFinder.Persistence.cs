using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace Drv.OpenCv
{
    public sealed partial class cModelFinder
    {
        /// <summary>현재 알고리즘으로 특징을 다시 만들 수 있도록 모델 파일에 원본 화소를 저장합니다.</summary>
        [Serializable]
        public class ModelDocument
        {
            public int Version = 2;
            public string Algorithm = "OpenCvContourGradientPyramid2";
            public cModelFinderTrainParameters Parameters;
            public byte[] SourcePng;
            public byte[] ExclusionMaskPng;
        }

        /// <summary>모델 전체를 한 파일로 저장합니다. 직렬화가 성공한 뒤 기존 대상 파일을 교체합니다.</summary>
        public bool Save(string path, out string message)
        {
            lock (mSync)
            {
                string pending = null;
                try
                {
                    ThrowIfDisposed();
                    if (mModel == null) throw new InvalidOperationException("저장할 학습 모델이 없습니다.");
                    if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("모델 저장 경로가 없습니다.");
                    string destination = Path.GetFullPath(path);
                    string directory = Path.GetDirectoryName(destination);
                    Directory.CreateDirectory(directory);
                    var document = new ModelDocument
                    {
                        Parameters = mModel.Parameters,
                        SourcePng = EncodeImage(mModel.Source),
                        ExclusionMaskPng = mModel.Mask == null ? null : EncodeImage(mModel.Mask)
                    };
                    pending = Path.Combine(directory, "." + Path.GetFileName(destination) + "." + Guid.NewGuid().ToString("N") + ".tmp");
                    var serializer = new XmlSerializer(typeof(ModelDocument));
                    using (var stream = new FileStream(pending, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    using (XmlWriter writer = XmlWriter.Create(stream, new XmlWriterSettings { Indent = true }))
                        serializer.Serialize(writer, document);
                    if (File.Exists(destination)) File.Replace(pending, destination, null);
                    else File.Move(pending, destination);
                    pending = null;
                    message = "Succeed";
                    return true;
                }
                catch (Exception error) { message = error.Message; return false; }
                finally
                {
                    if (pending != null)
                    {
                        try { File.Delete(pending); }
                        catch (Exception error) { System.Diagnostics.Trace.TraceError("모델 임시 저장 파일 정리 실패: " + error.Message); }
                    }
                }
            }
        }

        /// <summary>파일 형식이 잘못되었거나 재학습에 실패하면 이전 모델을 유지합니다.</summary>
        public bool Load(string path, out string message)
        {
            lock (mSync)
            {
                try
                {
                    ThrowIfDisposed();
                    var serializer = new XmlSerializer(typeof(ModelDocument));
                    ModelDocument document;
                    using (XmlReader reader = XmlReader.Create(path, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
                        document = serializer.Deserialize(reader) as ModelDocument;
                    bool legacy = document != null && document.Version == 1 && document.Algorithm == "OpenCvGradientPyramid1";
                    bool current = document != null && document.Version == 2 && document.Algorithm == "OpenCvContourGradientPyramid2";
                    if (!legacy && !current)
                        throw new InvalidDataException("지원하지 않는 OpenCV 모델 형식입니다.");
                    if (legacy && document.Parameters != null)
                    {
                        // 버전 1에는 윤곽 설정이 없으므로 새 기본값으로 원본을 다시 학습합니다.
                        document.Parameters.EdgeThreshold = 80.0;
                        document.Parameters.MinContourLength = 30.0;
                        document.Parameters.FeatureSpacing = 4.0;
                    }
                    using (Bitmap source = DecodeImage(document.SourcePng))
                    using (Bitmap mask = document.ExclusionMaskPng == null ? null : DecodeImage(document.ExclusionMaskPng))
                        return Train(source, document.Parameters, mask, out message);
                }
                catch (Exception error) { message = error.Message; return false; }
            }
        }

        private static byte[] EncodeImage(Bitmap image)
        {
            using (var stream = new MemoryStream())
            {
                image.Save(stream, ImageFormat.Png);
                return stream.ToArray();
            }
        }

        private static Bitmap DecodeImage(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0) throw new InvalidDataException("모델 이미지가 없습니다.");
            using (var stream = new MemoryStream(bytes, false))
            using (var image = new Bitmap(stream)) return (Bitmap)image.Clone();
        }
    }
}
