using System;
using System.Globalization;

namespace RobotVision
{
    /// <summary>
    /// [KR] X/Y/T 차이를 담는 값입니다. X/Y는 mm, T는 degree이며 [-180,180)로 정규화합니다.
    ///      어떤 기준에서 뺀 값인지는 Offset 또는 Correction의 설명을 따릅니다.
    /// [VI] Giá trị chênh lệch X/Y/T. X/Y dùng mm; T dùng độ và được chuẩn hóa về [-180,180).
    ///      Chuẩn dùng để tính chênh lệch được mô tả ở Offset hoặc Correction.
    /// </summary>
    public struct Offset2D
    {
        public readonly double X;
        public readonly double Y;
        public readonly double T;

        public Offset2D(double x, double y, double t)
        {
            Guard.Finite(x, "x"); Guard.Finite(y, "y"); Guard.Finite(t, "t");
            X = x; Y = y; T = Math2D.NormalizeDeg(t);
        }

        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture,
                "X={0:F6}, Y={1:F6}, T={2:F6}", X, Y, T);
        }
    }

    /// <summary>
    /// [KR] 등록한 마스터 대비 물체의 틀어짐, 로봇 보정량과 최종 TCP 자세입니다.
    /// [VI] Độ lệch sản phẩm so với chuẩn đã đăng ký, lượng bù robot và tư thế TCP đích.
    /// </summary>
    public sealed class MasterOffsetResult2D
    {
        /// <summary>
        /// [KR] 현재−마스터. 현재 검출을 마스터 촬영 TCP 자세로 정규화한 후 같은 작업축에서 뺀 값입니다.
        ///      이 틀어짐의 부호만 바꾼 값을 로봇 보정량으로 사용하지 않습니다.
        /// [VI] Hiện tại−chuẩn. Đưa kết quả hiện tại về tư thế TCP chụp chuẩn rồi trừ theo cùng trục làm việc.
        ///      Không chỉ đổi dấu độ lệch này để dùng làm lượng bù robot.
        /// </summary>
        public Offset2D Offset { get; private set; }

        /// <summary>
        /// [KR] 최종 TCP−등록한 안착 TCP. X/Y는 로봇 작업축 방향 차이이고 T는 정규화한 각도 차이입니다.
        ///      현재 로봇 위치로부터의 상대 이동량이나 TCP 로컬축 이동량이 아닙니다.
        /// [VI] TCP đích−TCP đặt đã đăng ký. X/Y là chênh lệch theo trục làm việc; T là chênh lệch góc đã chuẩn hóa.
        ///      Không phải dịch chuyển tương đối từ vị trí robot hiện tại hoặc theo trục cục bộ TCP.
        /// </summary>
        public Offset2D Correction { get; private set; }

        /// <summary>
        /// [KR] 현재 잡힌 물체를 마스터와 같은 목표 자세로 놓기 위한 절대 TCP X/Y/T입니다.
        /// [VI] X/Y/T tuyệt đối của TCP để đặt sản phẩm đang gắp vào cùng tư thế mục tiêu như mẫu chuẩn.
        /// </summary>
        public Pose2D TargetTcpPose { get; private set; }

        internal MasterOffsetResult2D(Offset2D offset, Offset2D correction, Pose2D targetTcpPose)
        {
            Offset = offset; Correction = correction; TargetTcpPose = targetTcpPose;
        }
    }

    /// <summary>
    /// [KR] 정상 물체의 검출 X/Y/T와 촬영/안착 TCP를 한 번 등록하고 현재 물체의 틀어짐을 계산합니다.
    ///      캘리브레이션과 마스터는 같은 카메라·관찰 평면·TCP 정의를 사용해야 합니다.
    ///      검출 원점과 방향 기준을 유지하고, 촬영 후 물체가 그리퍼에서 미끄러지지 않아야 합니다.
    /// [VI] Đăng ký một lần X/Y/T của sản phẩm chuẩn cùng TCP chụp/đặt, rồi tính độ lệch của sản phẩm hiện tại.
    ///      Hiệu chuẩn và chuẩn phải dùng cùng camera, mặt phẳng quan sát và định nghĩa TCP.
    ///      Giữ cùng gốc/hướng phát hiện; sản phẩm không được trượt trong cơ cấu gắp sau khi chụp.
    /// </summary>
    public sealed class MasterAlignment2D
    {
        private readonly RobotVisionCalibration2D calibration;
        private readonly Pose2D masterPartRobotPose;

        public Pose2D MasterImagePose { get; private set; }
        public Pose2D MasterCaptureTcpPose { get; private set; }
        public Pose2D MasterPlacementTcpPose { get; private set; }
        public Pose2D MasterPartInTool { get; private set; }

        private MasterAlignment2D(RobotVisionCalibration2D calibration, Pose2D masterImagePose,
            Pose2D masterCaptureTcpPose, Pose2D masterPlacementTcpPose)
        {
            if (calibration == null) throw new ArgumentNullException("calibration");
            this.calibration = calibration;
            MasterImagePose = masterImagePose;
            MasterCaptureTcpPose = masterCaptureTcpPose;
            MasterPlacementTcpPose = masterPlacementTcpPose;
            masterPartRobotPose = calibration.ImagePoseToRobot(masterImagePose);
            MasterPartInTool = RobotVisionCalibration2D.GetPartPoseInTool(
                masterCaptureTcpPose, masterPartRobotPose);
        }

        /// <summary>
        /// [KR] 정상 물체의 영상 자세(pixel/degree), 실제 촬영 TCP와 기준 안착 TCP(mm/degree)를 등록합니다.
        ///      영상 T는 atan2(Δv,Δu) 기준 방향각이며, 기준과 현재 검출에서 같은 물체축을 사용합니다.
        /// [VI] Đăng ký tư thế ảnh chuẩn (pixel/độ), TCP thực lúc chụp và TCP đặt chuẩn (mm/độ).
        ///      T trên ảnh là hướng theo atan2(Δv,Δu); dùng cùng trục sản phẩm khi phát hiện chuẩn và hiện tại.
        /// </summary>
        public static MasterAlignment2D Register(RobotVisionCalibration2D calibration,
            Pose2D masterImagePose, Pose2D masterCaptureTcpPose, Pose2D masterPlacementTcpPose)
        {
            return new MasterAlignment2D(calibration, masterImagePose,
                masterCaptureTcpPose, masterPlacementTcpPose);
        }

        /// <summary>
        /// [KR] 촬영 위치에서 마스터와 일치시키는 경우입니다. 기준 안착 TCP로 마스터 촬영 TCP를 사용합니다.
        /// [VI] Dùng khi căn về chuẩn ngay tại vị trí chụp. Lấy TCP chụp chuẩn làm TCP đặt chuẩn.
        /// </summary>
        public static MasterAlignment2D Register(RobotVisionCalibration2D calibration,
            Pose2D masterImagePose, Pose2D masterCaptureTcpPose)
        {
            return Register(calibration, masterImagePose, masterCaptureTcpPose, masterCaptureTcpPose);
        }

        /// <summary>
        /// [KR] 현재 촬영 TCP가 마스터 등록 시와 같을 때 현재 검출 X/Y/T만 전달합니다.
        /// [VI] Chỉ truyền X/Y/T phát hiện hiện tại khi TCP chụp giống lúc đăng ký chuẩn.
        /// </summary>
        public MasterOffsetResult2D GetOffset(Pose2D currentImagePose)
        {
            return GetOffset(currentImagePose, MasterCaptureTcpPose);
        }

        /// <summary>
        /// [KR] 현재 촬영 당시 실제 TCP를 함께 사용하여 촬영 자세 차이와 물체 잡힘 차이를 분리합니다.
        ///      Offset은 마스터 촬영 자세로 정규화한 현재 물체−마스터 물체의 작업축 X/Y/T입니다.
        ///      Correction과 TargetTcpPose는 회전 때문에 함께 달라지는 X/Y 위치까지 반영합니다.
        /// [VI] Dùng TCP thực lúc chụp hiện tại để tách khác biệt tư thế chụp khỏi sai lệch gắp sản phẩm.
        ///      Offset là hiện tại−chuẩn theo trục làm việc, sau khi quy về tư thế chụp chuẩn.
        ///      Correction và TargetTcpPose có bù cả thay đổi X/Y do phép quay.
        /// </summary>
        public MasterOffsetResult2D GetOffset(Pose2D currentImagePose, Pose2D currentCaptureTcpPose)
        {
            Pose2D currentPartRobotPose = calibration.ImagePoseToRobot(currentImagePose);
            Pose2D currentPartInTool = RobotVisionCalibration2D.GetPartPoseInTool(
                currentCaptureTcpPose, currentPartRobotPose);
            Pose2D normalizedCurrentPart = MasterCaptureTcpPose.Compose(currentPartInTool);

            Offset2D offset = new Offset2D(
                normalizedCurrentPart.X - masterPartRobotPose.X,
                normalizedCurrentPart.Y - masterPartRobotPose.Y,
                normalizedCurrentPart.AngleDeg - masterPartRobotPose.AngleDeg);
            Pose2D target = RobotVisionCalibration2D.CalculatePlacementPose(
                MasterPlacementTcpPose, MasterPartInTool, currentPartInTool);
            Offset2D correction = new Offset2D(
                target.X - MasterPlacementTcpPose.X,
                target.Y - MasterPlacementTcpPose.Y,
                target.AngleDeg - MasterPlacementTcpPose.AngleDeg);
            return new MasterOffsetResult2D(offset, correction, target);
        }

        /// <summary>
        /// [KR] 원래 등록한 검출값과 TCP 자세를 저장용 구조체로 내보냅니다. 캘리브레이션 파일과 짝으로 보관합니다.
        /// [VI] Xuất giá trị phát hiện và tư thế TCP đã đăng ký sang cấu trúc lưu; lưu cùng cặp với tệp hiệu chuẩn.
        /// </summary>
        public MasterPositionData2D ExportData()
        {
            return new MasterPositionData2D
            {
                FormatVersion   = MasterPositionData2D.CurrentFormatVersion,
                MasterImageXpx  = MasterImagePose.X,
                MasterImageYpx  = MasterImagePose.Y,
                MasterImageTdeg = MasterImagePose.AngleDeg,
                CaptureTcpXmm   = MasterCaptureTcpPose.X,
                CaptureTcpYmm   = MasterCaptureTcpPose.Y,
                CaptureTcpTdeg  = MasterCaptureTcpPose.AngleDeg,
                PlacementTcpXmm = MasterPlacementTcpPose.X,
                PlacementTcpYmm = MasterPlacementTcpPose.Y,
                PlacementTcpTdeg = MasterPlacementTcpPose.AngleDeg
            };
        }

        /// <summary>
        /// [KR] 등록 당시와 같은 캘리브레이션으로 마스터 데이터를 복원하고 TCP→물체 관계를 다시 계산합니다.
        ///      데이터 파일은 캘리브레이션의 동일성을 자동 확인하지 않으므로 맞는 파일 쌍을 사용합니다.
        /// [VI] Khôi phục dữ liệu chuẩn bằng cùng hiệu chuẩn lúc đăng ký và tính lại quan hệ TCP→sản phẩm.
        ///      Tệp không tự xác minh danh tính hiệu chuẩn; phải dùng đúng cặp tệp.
        /// </summary>
        public static MasterAlignment2D FromData(RobotVisionCalibration2D calibration, MasterPositionData2D data)
        {
            if (calibration == null) throw new ArgumentNullException("calibration");
            MasterPositionData2D normalized = MasterPositionData2D.Normalize(data);
            return Register(calibration,
                new Pose2D(normalized.MasterImageXpx , normalized.MasterImageYpx , normalized.MasterImageTdeg),
                new Pose2D(normalized.CaptureTcpXmm  , normalized.CaptureTcpYmm  , normalized.CaptureTcpTdeg),
                new Pose2D(normalized.PlacementTcpXmm, normalized.PlacementTcpYmm, normalized.PlacementTcpTdeg));
        }
    }
}
