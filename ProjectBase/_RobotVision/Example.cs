using System;
using System.Text;

namespace RobotVision
{
    /// <summary>
    /// [KR] WinForms에서 MessageBox.Show(CalibrationExample.Run())으로 확인할 수 있는 사용 예제입니다.
    /// [VI] Ví dụ có thể xem trong WinForms bằng MessageBox.Show(CalibrationExample.Run()).
    /// </summary>
    public static class CalibrationExample
    {
        /// <summary>
        /// [KR] 합성 데이터로 4/8/16점 중 선택한 캘리브레이션을 만듭니다.
        /// [VI] Tạo hiệu chuẩn 4/8/16 điểm đã chọn bằng dữ liệu tổng hợp.
        /// </summary>
        public static RobotVisionCalibration2D CreateCalibration(
            CalibrationPointCount pointCount = CalibrationPointCount.Points16)
        {
            // [KR] 아래 숫자는 계산 원리를 확인하기 위한 합성 데이터입니다. 실제 장비에서는 측정값으로 교체합니다.
            // [VI] Các số dưới đây là dữ liệu tổng hợp để kiểm tra cách tính. Thay bằng số đo thực trên máy.
            // [KR] 16점 촬영 동안 TCP의 Z, 기울기와 평면각 0°를 유지합니다. 단위는 mm입니다.
            // [VI] Giữ Z, độ nghiêng và góc mặt phẳng 0° của TCP trong 16 lần chụp. Đơn vị là mm.
            double[,] robotTcpXY =
            {
                {465,205}, {475,205}, {485,205}, {495,205},
                {465,215}, {475,215}, {485,215}, {495,215},
                {465,225}, {475,225}, {485,225}, {495,225},
                {465,235}, {475,235}, {485,235}, {495,235}
            };

            // [KR] 위 로봇 위치와 같은 순서로 찾은 동일 마크의 영상 좌표입니다. 단위는 pixel입니다.
            // [VI] Tọa độ ảnh của cùng dấu chuẩn, cùng thứ tự với các vị trí robot trên. Đơn vị là pixel.
            double[,] detectedXY =
            {
                {1500,2000}, {1700,2000}, {1900,2000}, {2100,2000},
                {1500,1800}, {1700,1800}, {1900,1800}, {2100,1800},
                {1500,1600}, {1700,1600}, {1900,1600}, {2100,1600},
                {1500,1400}, {1700,1400}, {1900,1400}, {2100,1400}
            };

            // [KR] 별도 회전 촬영입니다. TCP=(480,220) mm를 고정하고 절대 평면각만 바꿉니다.
            // [VI] Chụp quay riêng. Giữ TCP=(480,220) mm cố định và chỉ thay đổi góc tuyệt đối trên mặt phẳng.
            double[] rotationRobotAnglesDeg = { -30, -20, -10, 0, 10, 20, 30 };
            double[,] rotationDetectedXY =
            {
                {1723.2050807569,1786.6025403784},
                {1753.7365098246,1762.3732907437},
                {1779.5967328357,1733.2104108346},
                {1800.0000000000,1700.0000000000},
                {1814.3263683691,1663.7511397678},
                {1822.1405384897,1625.5652334135},
                {1823.2050807569,1586.6025403784}
            };

            // [KR] 4/8점은 일직선이 되지 않도록 아래/위 행에 분산된 점을 고릅니다.
            // [VI] Với 4/8 điểm, chọn các điểm trải trên hàng dưới/trên để không nằm trên một đường thẳng.
            int[] indices;
            if (pointCount == CalibrationPointCount.Points4)
                indices = new int[] { 0, 3, 12, 15 };
            else if (pointCount == CalibrationPointCount.Points8)
                indices = new int[] { 0, 1, 2, 3, 12, 13, 14, 15 };
            else if (pointCount == CalibrationPointCount.Points16)
                indices = new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            else
                throw new ArgumentOutOfRangeException("pointCount");

            // [KR] 품질 한계는 예시입니다. 공정 허용오차에 맞춰 설정하거나 null로 생략합니다.
            // [VI] Các giới hạn chất lượng chỉ là ví dụ. Đặt theo dung sai công đoạn hoặc dùng null để bỏ qua.
            CalibrationOptions options = new CalibrationOptions
            {
                PointCount = pointCount,
                MaxGridRmsErrorMm = 0.05,
                MaxRotationRmsErrorMm = 0.05,
                MaxExpectedRotationTcpErrorMm = 0.10
            };

            return RobotVisionCalibration2D.Calibrate(
                SelectRows(robotTcpXY, indices), SelectRows(detectedXY, indices), rotationDetectedXY, rotationRobotAnglesDeg,
                gridRobotAngleDeg: 0.0,
                expectedRotationTcpMm: new Point2D(480, 220),
                options: options);
        }

        public static string Run()
        {
            RobotVisionCalibration2D calibration = CreateCalibration(CalibrationPointCount.Points16);

            // [KR] 검출 마크의 실제 좌표를 구합니다. (1800,1700) pixel → (490,215) mm가 기대값입니다.
            // [VI] Tính tọa độ thực của dấu phát hiện. Kết quả mong đợi: (1800,1700) pixel → (490,215) mm.
            Point2D marker = calibration.PixelToRobot(new Point2D(1800, 1700));

            // [KR] 같은 캘리브레이션 마크의 TCP 역산입니다. 마크 오프셋 (10,-5) mm를 빼면 (480,220)입니다.
            // [VI] Tính ngược TCP của cùng dấu chuẩn. Trừ offset (10,-5) mm sẽ thu được (480,220).
            Point2D tcp = calibration.FindTcpFromMarker(new Point2D(1800, 1700), 0.0);

            // [KR] 생산 부품의 방향은 패턴 각도 또는 두 마크로 검출합니다. 이 예시는 각도 변환만 보여줍니다.
            // [VI] Phải phát hiện hướng sản phẩm bằng góc mẫu hoặc hai dấu. Ví dụ này chỉ minh họa đổi góc.
            double robotAngle = calibration.ImageLineToRobotAngleDeg(
                new Point2D(1800, 1700), new Point2D(1900, 1700));

            // [KR] 생산 부품 기준점은 캘리브레이션 마크와 달라도 됩니다. 기준/현재 검출에는 같은 부품 원점/축을 씁니다.
            // [VI] Điểm chuẩn sản phẩm có thể khác dấu hiệu chuẩn. Ảnh chuẩn/hiện tại phải dùng cùng gốc/trục của sản phẩm.
            // [KR] 이 예제는 검출 중심 X/Y가 같고 각도만 다릅니다. 영상 -10°는 이 카메라 변환에서 로봇 +10°입니다.
            // [VI] Ví dụ giữ nguyên tâm X/Y, chỉ đổi góc. Góc ảnh -10° tương ứng robot +10° với biến đổi camera này.
            Pose2D referenceDetected = new Pose2D(1800, 1600, 0);
            Pose2D currentDetected = new Pose2D(1800, 1600, -10);
            Pose2D captureTcp = new Pose2D(480, 220, 0);
            Pose2D referencePlacement = new Pose2D(500, 200, 0);

            // [KR] 최종 반환값은 로봇 X/Y/T 보정량입니다. 회전 때문에 변하는 X/Y 위치도 반영합니다.
            // [VI] Kết quả cuối là lượng bù X/Y/T của robot, tính cả dịch chuyển X/Y do quay.
            ObjectCorrection2D correction = calibration.CalculateObjectCorrection(
                referenceDetected, currentDetected, captureTcp, referencePlacement);
            double deltaX = correction.DeltaX;
            double deltaY = correction.DeltaY;
            double deltaT = correction.DeltaT;

            // [KR] 촬영 위치 자체에서 기준 물체에 맞추려면 세 인자 오버로드를 사용합니다.
            // [VI] Để khớp vật chuẩn ngay tại vị trí chụp, dùng phiên bản ba tham số.
            ObjectCorrection2D atCapture = calibration.CalculateObjectCorrection(
                referenceDetected, currentDetected, captureTcp);

            // [KR] 마스터를 한 번 등록한 다음 생산에서는 현재 검출 X/Y/T만 전달할 수 있습니다.
            // [VI] Đăng ký chuẩn một lần; khi sản xuất chỉ cần truyền X/Y/T phát hiện hiện tại.
            MasterAlignment2D master = calibration.RegisterMaster(
                referenceDetected, captureTcp, referencePlacement);
            MasterOffsetResult2D masterResult = master.GetOffset(currentDetected);

            // [KR] Offset은 현재-마스터 편차이고 Correction은 로봇 보정량입니다. 두 값 모두 X/Y/T입니다.
            // [VI] Offset là sai lệch hiện tại trừ chuẩn; Correction là lượng bù robot. Cả hai đều có X/Y/T.
            Offset2D objectOffset = masterResult.Offset;
            Offset2D robotCorrection = masterResult.Correction;

            StringBuilder result = new StringBuilder();
            result.AppendLine("=== 합성 데이터 예제 / Ví dụ dữ liệu tổng hợp ===");
            result.AppendLine("마크 좌표 / Vị trí dấu (mm): " + marker);
            result.AppendLine("TCP 좌표 / Vị trí TCP (mm): " + tcp);
            result.AppendLine("TCP→마크 / TCP→dấu (mm): " + calibration.ToolToMarkerOffsetMm);
            result.AppendLine("회전 TCP / TCP khi quay (mm): " + calibration.EstimatedRotationTcpMm);
            result.AppendLine("평면 회전 중심 / Tâm quay trên mặt phẳng (pixel): " + calibration.RotationCenterOnCalibrationPlanePx);
            result.AppendLine("방향 / Hướng (deg): " + robotAngle.ToString("F6"));
            result.AppendLine("Grid RMS (mm): " + calibration.Report.GridRmsErrorMm.ToString("G6"));
            result.AppendLine("Rotation RMS (mm): " + calibration.Report.RotationRmsErrorMm.ToString("G6"));
            result.AppendLine("DeltaX (mm): " + deltaX.ToString("F6"));
            result.AppendLine("DeltaY (mm): " + deltaY.ToString("F6"));
            result.AppendLine("DeltaT (deg): " + deltaT.ToString("F6"));
            result.AppendLine("목표 안착 TCP / TCP đặt đích: " + correction.TargetTcpPose);
            result.AppendLine("기대 보정량 / Lượng bù mong đợi: +0.151922 mm, +1.736482 mm, -10 deg");
            result.AppendLine("촬영 위치 보정 TCP / TCP bù tại vị trí chụp: " + atCapture.TargetTcpPose);
            result.AppendLine("마스터 대비 물체 편차 / Sai lệch vật so với chuẩn: " + objectOffset);
            result.AppendLine("마스터 기반 로봇 보정량 / Lượng bù robot theo chuẩn: " + robotCorrection);
            result.AppendLine("마스터 기반 목표 TCP / TCP đích theo chuẩn: " + masterResult.TargetTcpPose);
            return result.ToString();
        }

        /// <summary>
        /// [KR] 저장 구조체의 JSON 저장/불러오기 예제입니다. filePath는 호출자가 지정합니다.
        /// [VI] Ví dụ lưu/đọc JSON của struct dữ liệu. Bên gọi chỉ định filePath.
        /// </summary>
        public static RobotVisionCalibration2D SaveAndReload(RobotVisionCalibration2D calibration, string filePath)
        {
            if (calibration == null) throw new ArgumentNullException("calibration");
            CalibrationData2D data = calibration.ExportData();
            data.SaveJson(filePath);
            CalibrationData2D loadedData = CalibrationData2D.LoadJson(filePath);
            return RobotVisionCalibration2D.FromData(loadedData);
        }

        /// <summary>
        /// [KR] 제품 마스터를 저장하고 같은 캘리브레이션과 함께 복원하는 예제입니다.
        /// [VI] Ví dụ lưu chuẩn sản phẩm rồi khôi phục cùng dữ liệu hiệu chuẩn đã dùng.
        /// </summary>
        public static MasterAlignment2D SaveAndReloadMaster(MasterAlignment2D master,
            RobotVisionCalibration2D calibration, string filePath)
        {
            if (master == null) throw new ArgumentNullException("master");
            MasterPositionData2D data = master.ExportData();
            data.SaveJson(filePath);
            return MasterAlignment2D.FromData(calibration, MasterPositionData2D.LoadJson(filePath));
        }

        private static double[,] SelectRows(double[,] values, int[] indices)
        {
            double[,] selected = new double[indices.Length, 2];
            for (int i = 0; i < indices.Length; i++)
            {
                selected[i, 0] = values[indices[i], 0];
                selected[i, 1] = values[indices[i], 1];
            }
            return selected;
        }
    }
}
