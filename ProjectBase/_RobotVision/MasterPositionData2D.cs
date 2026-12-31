using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Xml;

namespace RobotVision
{
    /// <summary>
    /// [KR] 등록한 마스터의 원본 검출 X/Y/T와 촬영/안착 TCP 자세를 저장하는 구조체입니다.
    ///      영상 위치는 pixel, TCP 위치는 mm, 모든 각도는 degree입니다.
    ///      캘리브레이션 데이터와 맞는 쌍으로 저장/복원해야 하며, 서로의 동일성을 자동 확인하지 않습니다.
    /// [VI] Cấu trúc lưu X/Y/T phát hiện gốc của chuẩn và tư thế TCP chụp/đặt.
    ///      Vị trí ảnh dùng pixel, vị trí TCP dùng mm và tất cả góc dùng độ.
    ///      Phải lưu/khôi phục đúng cặp với dữ liệu hiệu chuẩn; không tự xác minh danh tính giữa hai tệp.
    /// </summary>
    [DataContract]
    public struct MasterPositionData2D
    {
        public const int CurrentFormatVersion = 1;

        // [KR] JSON 계약 버전입니다. 알 수 없는 버전은 기본값으로 읽지 않고 거부합니다.
        // [VI] Phiên bản hợp đồng JSON. Từ chối phiên bản chưa biết thay vì đọc bằng giá trị mặc định.
        [DataMember(Order = 0, IsRequired = true)]
        public int FormatVersion { get; set; }

        // [KR] 마스터 물체의 같은 기준점과 기준축으로 검출한 영상 X/Y(pixel)/T(degree)입니다.
        // [VI] X/Y (pixel)/T (độ) trên ảnh của cùng điểm gốc và trục chuẩn của sản phẩm chuẩn.
        [DataMember(Order = 1, IsRequired = true)]
        public double MasterImageXpx { get; set; }
        [DataMember(Order = 2, IsRequired = true)]
        public double MasterImageYpx { get; set; }
        [DataMember(Order = 3, IsRequired = true)]
        public double MasterImageTdeg { get; set; }

        // [KR] 마스터 이미지를 촬영한 순간의 실제 TCP 작업좌표 X/Y(mm)/T(degree)입니다.
        // [VI] X/Y (mm)/T (độ) của TCP thực trong hệ làm việc tại thời điểm chụp ảnh chuẩn.
        [DataMember(Order = 4, IsRequired = true)]
        public double CaptureTcpXmm { get; set; }
        [DataMember(Order = 5, IsRequired = true)]
        public double CaptureTcpYmm { get; set; }
        [DataMember(Order = 6, IsRequired = true)]
        public double CaptureTcpTdeg { get; set; }

        // [KR] 정상 물체를 목표 위치에 놓는 기준 TCP 작업좌표 X/Y(mm)/T(degree)입니다.
        // [VI] X/Y (mm)/T (độ) trong hệ làm việc của TCP đặt sản phẩm chuẩn vào tư thế mục tiêu.
        [DataMember(Order = 7, IsRequired = true)]
        public double PlacementTcpXmm { get; set; }
        [DataMember(Order = 8, IsRequired = true)]
        public double PlacementTcpYmm { get; set; }
        [DataMember(Order = 9, IsRequired = true)]
        public double PlacementTcpTdeg { get; set; }

        /// <summary>
        /// [KR] 버전과 유한값을 검증한 마스터 데이터를 UTF-8 JSON으로 저장합니다.
        ///      같은 폴더의 임시 파일을 완성한 후 대상 파일을 교체하거나 이동합니다.
        /// [VI] Lưu dữ liệu chuẩn thành JSON UTF-8 sau khi kiểm tra phiên bản và giá trị hữu hạn.
        ///      Ghi xong tệp tạm cùng thư mục rồi thay thế hoặc di chuyển thành tệp đích.
        /// </summary>
        public void SaveJson(string filePath)
        {
            string fullPath = GetFilePath(filePath);
            MasterPositionData2D snapshot = Normalize(this);
            string directory = Path.GetDirectoryName(fullPath);
            Directory.CreateDirectory(directory);
            string temporaryPath = Path.Combine(directory,
                "." + Path.GetFileName(fullPath) + "." + Guid.NewGuid().ToString("N") + ".tmp");
            bool temporaryCreated = false;

            try
            {
                DataContractJsonSerializer serializer = CreateSerializer();
                using (FileStream stream = new FileStream(temporaryPath, FileMode.CreateNew,
                    FileAccess.Write, FileShare.None))
                {
                    temporaryCreated = true;
                    using (XmlDictionaryWriter writer = JsonReaderWriterFactory.CreateJsonWriter(
                        stream, new UTF8Encoding(false), false, true))
                    {
                        serializer.WriteObject(writer, snapshot);
                        writer.Flush();
                    }
                    stream.Flush(true);
                }
                if (File.Exists(fullPath))
                    File.Replace(temporaryPath, fullPath, null);
                else
                    File.Move(temporaryPath, fullPath);
                temporaryCreated = false;
            }
            catch
            {
                if (temporaryCreated)
                {
                    try { File.Delete(temporaryPath); }
                    catch
                    {
                        // [KR] 임시 파일 정리 오류로 원래 저장 예외를 덮어쓰지 않습니다.
                        // [VI] Không để lỗi dọn tệp tạm thay thế ngoại lệ lưu ban đầu.
                    }
                }
                throw;
            }
        }

        /// <summary>
        /// [KR] 필수 JSON 항목, 버전과 유한값을 검사하고 정규화한 각도로 마스터 데이터를 반환합니다.
        ///      TCP→물체 관계를 복원할 때는 같은 캘리브레이션과 MasterAlignment2D.FromData를 사용합니다.
        /// [VI] Kiểm tra trường JSON bắt buộc, phiên bản và giá trị hữu hạn, rồi trả dữ liệu với góc đã chuẩn hóa.
        ///      Để khôi phục quan hệ TCP→sản phẩm, dùng cùng hiệu chuẩn và MasterAlignment2D.FromData.
        /// </summary>
        public static MasterPositionData2D LoadJson(string filePath)
        {
            string fullPath = GetFilePath(filePath);
            MasterPositionData2D data;
            using (FileStream stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                object value = CreateSerializer().ReadObject(stream);
                if (!(value is MasterPositionData2D))
                    throw new SerializationException(
                        "마스터 JSON 형식이 올바르지 않습니다. / Định dạng JSON chuẩn không hợp lệ.");
                data = (MasterPositionData2D)value;
            }
            return Normalize(data);
        }

        // [KR] 캘리브레이션 없이도 파일 계약과 수치 범위를 검사할 수 있도록 공통 검증을 분리합니다.
        // [VI] Tách kiểm tra chung để xác minh hợp đồng tệp và giá trị số ngay cả khi chưa có hiệu chuẩn.
        internal static MasterPositionData2D Normalize(MasterPositionData2D data)
        {
            if (data.FormatVersion != CurrentFormatVersion)
                throw new ArgumentException(
                    "지원하지 않는 마스터 데이터 버전입니다. / Phiên bản dữ liệu chuẩn không được hỗ trợ.", "data");
            Pose2D image = new Pose2D(data.MasterImageXpx, data.MasterImageYpx, data.MasterImageTdeg);
            Pose2D capture = new Pose2D(data.CaptureTcpXmm, data.CaptureTcpYmm, data.CaptureTcpTdeg);
            Pose2D placement = new Pose2D(data.PlacementTcpXmm, data.PlacementTcpYmm, data.PlacementTcpTdeg);
            return new MasterPositionData2D
            {
                FormatVersion = CurrentFormatVersion,
                MasterImageXpx = image.X, MasterImageYpx = image.Y, MasterImageTdeg = image.AngleDeg,
                CaptureTcpXmm = capture.X, CaptureTcpYmm = capture.Y, CaptureTcpTdeg = capture.AngleDeg,
                PlacementTcpXmm = placement.X, PlacementTcpYmm = placement.Y, PlacementTcpTdeg = placement.AngleDeg
            };
        }

        private static DataContractJsonSerializer CreateSerializer()
        {
            return new DataContractJsonSerializer(typeof(MasterPositionData2D));
        }

        private static string GetFilePath(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException(
                    "저장/불러오기 파일 경로를 입력하세요. / Hãy nhập đường dẫn tệp để lưu/đọc.", "filePath");
            string fullPath = Path.GetFullPath(filePath);
            if (string.IsNullOrEmpty(Path.GetFileName(fullPath)))
                throw new ArgumentException(
                    "폴더가 아닌 파일 경로를 입력하세요. / Hãy nhập đường dẫn tệp, không phải thư mục.", "filePath");
            return fullPath;
        }
    }
}
