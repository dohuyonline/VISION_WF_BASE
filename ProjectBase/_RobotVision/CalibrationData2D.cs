using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Xml;

namespace RobotVision
{
    /// <summary>
    /// [KR] 저장 가능한 캘리브레이션 결과 구조체입니다. 계산 클래스와 분리된 데이터 스냅샷입니다.
    ///      위치 단위는 mm, 입력 영상 좌표는 pixel, 각도는 degree입니다.
    ///      배열은 참조형이므로 구조체를 대입하는 것만으로 배열까지 복제되지는 않습니다.
    ///      ExportData/FromData/LoadJson은 배열을 복제하여 계산 클래스와 데이터의 변경을 분리합니다.
    /// [VI] Cấu trúc kết quả hiệu chuẩn có thể lưu, là bản chụp dữ liệu tách khỏi lớp tính toán.
    ///      Vị trí dùng mm, tọa độ ảnh đầu vào dùng pixel và góc dùng độ.
    ///      Mảng là kiểu tham chiếu; gán cấu trúc không tự sao chép nội dung mảng.
    ///      ExportData/FromData/LoadJson sao chép mảng để tách thay đổi dữ liệu khỏi lớp tính toán.
    /// </summary>
    [DataContract]
    public struct CalibrationData2D
    {
        // [KR] JSON 계약을 변경하면 버전을 올리고 FromData에 호환/이관 정책을 추가합니다.
        // [VI] Khi đổi hợp đồng JSON, tăng phiên bản và thêm chính sách tương thích/chuyển đổi trong FromData.
        public const int CurrentFormatVersion = 1;

        /// <summary>
        /// [KR] 파일 형식 버전입니다. 지원하지 않는 버전은 불러오기에서 거부합니다.
        /// [VI] Phiên bản định dạng tệp. Từ chối phiên bản không được hỗ trợ khi đọc.
        /// </summary>
        [DataMember(Order = 0, IsRequired = true)]
        public int FormatVersion { get; set; }

        /// <summary>
        /// [KR] 위치 캘리브레이션에 사용한 점 수입니다. 4, 8, 16 중 하나입니다.
        /// [VI] Số điểm dùng để hiệu chuẩn vị trí: một trong các giá trị 4, 8 hoặc 16.
        /// </summary>
        [DataMember(Order = 1, IsRequired = true)]
        public int GridPointCount { get; set; }

        /// <summary>
        /// [KR] 위치 촬영 동안 고정한 로봇 작업 평면의 절대각(degree)입니다.
        /// [VI] Góc tuyệt đối trên mặt phẳng làm việc của robot, giữ cố định khi chụp vị trí (độ).
        /// </summary>
        [DataMember(Order = 2, IsRequired = true)]
        public double GridRobotAngleDeg { get; set; }

        // [KR] 최종 영상→로봇 affine: X=M11*u+M12*v+OffsetX, Y=M21*u+M22*v+OffsetY.
        //      M11~M22의 단위는 mm/pixel이고 OffsetX/Y는 mm입니다.
        // [VI] Affine cuối từ ảnh sang robot: X=M11*u+M12*v+OffsetX, Y=M21*u+M22*v+OffsetY.
        //      M11~M22 dùng mm/pixel, còn OffsetX/Y dùng mm.
        [DataMember(Order = 3, IsRequired = true)]
        public double M11 { get; set; }
        [DataMember(Order = 4, IsRequired = true)]
        public double M12 { get; set; }
        [DataMember(Order = 5, IsRequired = true)]
        public double M21 { get; set; }
        [DataMember(Order = 6, IsRequired = true)]
        public double M22 { get; set; }
        [DataMember(Order = 7, IsRequired = true)]
        public double OffsetX { get; set; }
        [DataMember(Order = 8, IsRequired = true)]
        public double OffsetY { get; set; }

        // [KR] 평면 TCP 좌표계에서 캘리브레이션 마크까지의 오프셋(mm)입니다.
        // [VI] Offset từ TCP đến dấu chuẩn trong hệ TCP trên mặt phẳng (mm).
        [DataMember(Order = 9, IsRequired = true)]
        public double ToolToMarkerXmm { get; set; }
        [DataMember(Order = 10, IsRequired = true)]
        public double ToolToMarkerYmm { get; set; }

        // [KR] 별도 회전 촬영에서 추정한 고정 TCP의 작업좌표계 X/Y(mm)입니다.
        // [VI] X/Y của TCP cố định ước lượng từ ảnh quay riêng, trong hệ làm việc (mm).
        [DataMember(Order = 11, IsRequired = true)]
        public double RotationTcpXmm { get; set; }
        [DataMember(Order = 12, IsRequired = true)]
        public double RotationTcpYmm { get; set; }

        // [KR] 각 샘플의 2D 거리 잔차(mm)입니다. RMS/최대 오차는 복원할 때 다시 계산합니다.
        // [VI] Sai số khoảng cách 2D từng mẫu (mm). Tính lại RMS/sai số lớn nhất khi khôi phục.
        [DataMember(Order = 13, IsRequired = true)]
        public double[] GridErrorsMm { get; set; }
        [DataMember(Order = 14, IsRequired = true)]
        public double[] RotationErrorsMm { get; set; }

        // [KR] 회전각 범위(degree)와 무차원 회전 정보량입니다.
        // [VI] Khoảng góc quay (độ) và mức thông tin quay không có đơn vị.
        [DataMember(Order = 15, IsRequired = true)]
        public double RotationAngleSpanDeg { get; set; }
        [DataMember(Order = 16, IsRequired = true)]
        public double RotationExcitation { get; set; }

        /// <summary>
        /// [KR] 실제 고정 TCP와 추정값의 차이(mm). 비교하지 않았으면 null입니다.
        /// [VI] Sai lệch giữa TCP cố định thực tế và giá trị ước lượng (mm); null nếu chưa so sánh.
        /// </summary>
        [DataMember(Order = 17, IsRequired = true)]
        public double? ExpectedRotationTcpErrorMm { get; set; }

        /// <summary>
        /// [KR] 캘리브레이션 품질 경고입니다. 경고가 없으면 빈 배열을 저장합니다.
        /// [VI] Cảnh báo chất lượng hiệu chuẩn. Lưu mảng rỗng khi không có cảnh báo.
        /// </summary>
        [DataMember(Order = 18, IsRequired = true)]
        public string[] Warnings { get; set; }

        /// <summary>
        /// [KR] 검증한 데이터를 UTF-8 JSON으로 저장합니다. 필요하면 대상 폴더를 만듭니다.
        ///      같은 폴더의 임시 파일을 완성한 후 기존 파일은 교체하고 새 파일은 이동합니다.
        ///      파일 쓰기나 교체가 실패하면 예외를 전달하며, 오류를 숨기고 기존 파일을 직접 덮어쓰지 않습니다.
        /// [VI] Lưu dữ liệu đã kiểm tra dưới dạng JSON UTF-8; tạo thư mục đích nếu cần.
        ///      Ghi xong tệp tạm cùng thư mục rồi thay thế tệp cũ hoặc di chuyển thành tệp mới.
        ///      Nếu ghi/thay thế thất bại, truyền ngoại lệ; không giấu lỗi rồi ghi đè trực tiếp lên tệp cũ.
        /// </summary>
        public void SaveJson(string filePath)
        {
            string fullPath = GetFilePath(filePath);
            CalibrationData2D snapshot = RobotVisionCalibration2D.FromData(this).ExportData();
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

                // [KR] 임시 파일과 대상 파일은 같은 폴더에 두어 볼륨 간 복사를 피합니다.
                // [VI] Đặt tệp tạm và tệp đích cùng thư mục để tránh sao chép giữa các ổ đĩa.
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
                        // [KR] 정리 실패가 원래 저장 오류를 덮어쓰지 않도록 원래 예외를 유지합니다.
                        // [VI] Giữ ngoại lệ lưu ban đầu, không để lỗi dọn dẹp thay thế lỗi đó.
                    }
                }
                throw;
            }
        }

        /// <summary>
        /// [KR] JSON 필수 항목, 형식 버전, 점 수, 유한값과 변환 행렬을 확인한 뒤 데이터를 반환합니다.
        ///      잘못된 파일을 기본값으로 대신하지 않으며, 불러오기 오류는 호출자에게 전달합니다.
        /// [VI] Trả dữ liệu sau khi kiểm tra trường bắt buộc, phiên bản, số điểm, giá trị hữu hạn và ma trận.
        ///      Không thay tệp lỗi bằng giá trị mặc định; truyền lỗi đọc cho bên gọi.
        /// </summary>
        public static CalibrationData2D LoadJson(string filePath)
        {
            string fullPath = GetFilePath(filePath);
            CalibrationData2D data;
            using (FileStream stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                object value = CreateSerializer().ReadObject(stream);
                if (!(value is CalibrationData2D))
                    throw new SerializationException(
                        "캘리브레이션 JSON 형식이 올바르지 않습니다. / Định dạng JSON hiệu chuẩn không hợp lệ.");
                data = (CalibrationData2D)value;
            }
            return RobotVisionCalibration2D.FromData(data).ExportData();
        }

        private static DataContractJsonSerializer CreateSerializer()
        {
            return new DataContractJsonSerializer(typeof(CalibrationData2D));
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
