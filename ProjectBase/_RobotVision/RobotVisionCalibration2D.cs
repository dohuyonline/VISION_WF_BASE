using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;

namespace RobotVision
{
    /// <summary>
    /// [KR] double 정밀도의 2차원 좌표. 단위는 사용하는 API에 따라 mm 또는 pixel입니다.
    /// [VI] Tọa độ 2D dùng double. Đơn vị là mm hoặc pixel tùy theo API.
    /// </summary>
    public struct Point2D
    {
        public readonly double X;
        public readonly double Y;

        public Point2D(double x, double y) { X = x; Y = y; }

        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, "({0:F6}, {1:F6})", X, Y);
        }
    }

    /// <summary>
    /// [KR] 평면 강체 자세. 위치 단위는 문맥에 따르며, 각도는 degree입니다.
    ///      로봇 자세에는 같은 작업 평면의 X/Y와 반시계 방향 양의 각도를 사용합니다.
    /// [VI] Tư thế vật rắn trên mặt phẳng. Đơn vị vị trí phụ thuộc ngữ cảnh; góc dùng độ.
    ///      Với robot, dùng X/Y trên cùng mặt phẳng làm việc và góc dương ngược chiều kim đồng hồ.
    /// </summary>
    public struct Pose2D
    {
        public readonly double X;
        public readonly double Y;
        public readonly double AngleDeg;

        /// <summary>
        /// [KR] X/Y/T 표기에서 T에 해당하는 각도(deg)입니다. AngleDeg와 같은 값입니다.
        /// [VI] Góc T trong ký hiệu X/Y/T, đơn vị độ. Có cùng giá trị với AngleDeg.
        /// </summary>
        public double T { get { return AngleDeg; } }

        public Pose2D(double x, double y, double angleDeg)
        {
            Guard.Finite(x, "x"); Guard.Finite(y, "y"); Guard.Finite(angleDeg, "angleDeg");
            X = x; Y = y; AngleDeg = Math2D.NormalizeDeg(angleDeg);
        }

        /// <summary>
        /// [KR] this * other. other를 먼저 적용하고 this를 적용하는 좌표 변환입니다.
        /// [VI] this * other. Áp dụng other trước, sau đó áp dụng this.
        /// </summary>
        public Pose2D Compose(Pose2D other)
        {
            Point2D t = Transform(new Point2D(other.X, other.Y));
            return new Pose2D(t.X, t.Y, AngleDeg + other.AngleDeg);
        }

        public Point2D Transform(Point2D point)
        {
            Guard.Point(point, "point");
            Point2D r = Math2D.Rotate(point, AngleDeg);
            return Guard.ResultPoint(X + r.X, Y + r.Y);
        }

        /// <summary>
        /// [KR] 역변환. 위치의 부호만 바꾸지 않고 역회전까지 적용합니다.
        /// [VI] Phép biến đổi nghịch đảo. Áp dụng cả phép quay ngược, không chỉ đổi dấu vị trí.
        /// </summary>
        public Pose2D Inverse()
        {
            Point2D t = Math2D.Rotate(new Point2D(-X, -Y), -AngleDeg);
            return new Pose2D(t.X, t.Y, -AngleDeg);
        }

        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture,
                "X={0:F6}, Y={1:F6}, AngleDeg={2:F6}", X, Y, AngleDeg);
        }
    }

    /// <summary>
    /// [KR] X=M11*u+M12*v+OffsetX, Y=M21*u+M22*v+OffsetY인 affine 변환입니다.
    ///      반전, 비등방 스케일과 skew를 허용합니다. 렌즈 왜곡과 원근 모델은 포함하지 않습니다.
    /// [VI] Phép affine: X=M11*u+M12*v+OffsetX, Y=M21*u+M22*v+OffsetY.
    ///      Hỗ trợ phản chiếu, tỷ lệ khác nhau theo trục và skew; không mô hình hóa méo thấu kính/phối cảnh.
    /// </summary>
    public struct Affine2D
    {
        public readonly double M11, M12, M21, M22, OffsetX, OffsetY;

        public Affine2D(double m11, double m12, double m21, double m22, double offsetX, double offsetY)
        {
            Guard.Finite(m11, "m11"); Guard.Finite(m12, "m12");
            Guard.Finite(m21, "m21"); Guard.Finite(m22, "m22");
            Guard.Finite(offsetX, "offsetX"); Guard.Finite(offsetY, "offsetY");
            M11 = m11; M12 = m12; M21 = m21; M22 = m22; OffsetX = offsetX; OffsetY = offsetY;
        }

        public Point2D Transform(Point2D p)
        {
            Guard.Point(p, "p");
            return Guard.ResultPoint(M11 * p.X + M12 * p.Y + OffsetX,
                                     M21 * p.X + M22 * p.Y + OffsetY);
        }

        public Point2D TransformVector(Point2D v)
        {
            Guard.Point(v, "v");
            return Guard.ResultPoint(M11 * v.X + M12 * v.Y, M21 * v.X + M22 * v.Y);
        }

        public Affine2D Inverse()
        {
            double scale = Math.Max(Math.Max(Math.Abs(M11), Math.Abs(M12)),
                                    Math.Max(Math.Abs(M21), Math.Abs(M22)));
            if (scale == 0.0)
                throw new InvalidOperationException("변환 행렬이 특이합니다. / Ma trận biến đổi suy biến.");
            double a = M11 / scale, b = M12 / scale, c = M21 / scale, d = M22 / scale;
            double det = a * d - b * c;
            // [KR] 음의 determinant는 정상적인 좌우 반전일 수 있습니다. 크기로만 특이성을 검사합니다.
            // [VI] Định thức âm có thể là phản chiếu hợp lệ. Chỉ kiểm tra độ lớn để phát hiện suy biến.
            if (Math.Abs(det) < 1e-12)
                throw new InvalidOperationException("변환 행렬이 특이하거나 불안정합니다. / Ma trận suy biến hoặc không ổn định.");
            double ia = (d / det) / scale, ib = (-b / det) / scale;
            double ic = (-c / det) / scale, id = (a / det) / scale;
            return new Affine2D(ia, ib, ic, id,
                -(ia * OffsetX + ib * OffsetY), -(ic * OffsetX + id * OffsetY));
        }
    }

    /// <summary>
    /// [KR] 위치 캘리브레이션에 사용할 점 수입니다. 회전 촬영의 샘플 수와는 별도입니다.
    /// [VI] Số điểm dùng để hiệu chuẩn vị trí, độc lập với số mẫu chụp quay.
    /// </summary>
    public enum CalibrationPointCount
    {
        Points4 = 4,
        Points8 = 8,
        Points16 = 16
    }

    /// <summary>
    /// [KR] 위치 점 수 선택과 선택적인 품질 한계입니다.
    /// [VI] Lựa chọn số điểm vị trí và giới hạn chất lượng tùy chọn.
    /// </summary>
    public sealed class CalibrationOptions
    {
        /// <summary>
        /// [KR] 4/8/16점 선택. null이면 배열 길이에서 결정하며, 지정하면 길이가 일치해야 합니다.
        /// [VI] Chọn 4/8/16 điểm. Nếu null thì lấy số phần tử; nếu chỉ định thì số phần tử phải khớp.
        /// </summary>
        public CalibrationPointCount? PointCount { get; set; }
        /// <summary>
        /// [KR] 허용할 최소 회전 범위(deg). 기본 1°는 이 클래스의 품질 정책이며 수학적 최소값이 아닙니다.
        /// [VI] Khoảng góc quay nhỏ nhất (độ). Mặc định 1° là chính sách chất lượng, không phải giới hạn toán học.
        /// </summary>
        public double MinimumRotationSpanDeg { get; set; } = 1.0;
        public double? MaxGridRmsErrorMm { get; set; }
        public double? MaxRotationRmsErrorMm { get; set; }
        public double? MaxExpectedRotationTcpErrorMm { get; set; }
    }

    /// <summary>
    /// [KR] 잔차는 각 점의 2D 거리(mm)입니다. RMS=sqrt(mean(dx²+dy²))이며 축별 RMS가 아닙니다.
    ///      학습 잔차는 실제 안착 정밀도를 보장하지 않습니다.
    /// [VI] Sai số là khoảng cách 2D của từng điểm (mm). RMS=sqrt(mean(dx²+dy²)), không phải RMS từng trục.
    ///      Sai số khớp dữ liệu không bảo đảm độ chính xác đặt sản phẩm thực tế.
    /// </summary>
    public sealed class CalibrationReport
    {
        public int GridSampleCount { get; private set; }
        public int RotationSampleCount { get; private set; }
        public double GridRmsErrorMm { get; private set; }
        public double GridMaxErrorMm { get; private set; }
        public double RotationRmsErrorMm { get; private set; }
        public double RotationMaxErrorMm { get; private set; }
        public double RotationAngleSpanDeg { get; private set; }

        /// <summary>
        /// [KR] 0~1의 회전 정보량. 0에 가까울수록 회전 중심과 오프셋 추정이 민감합니다.
        /// [VI] Mức thông tin góc quay từ 0 đến 1. Gần 0 làm ước lượng tâm quay và offset nhạy với nhiễu.
        /// </summary>
        public double RotationExcitation { get; private set; }
        public double? ExpectedRotationTcpErrorMm { get; private set; }
        public IReadOnlyList<double> GridErrorsMm { get; private set; }
        public IReadOnlyList<double> RotationErrorsMm { get; private set; }
        public IReadOnlyList<string> Warnings { get; private set; }

        internal CalibrationReport(double[] gridErrors, double[] rotationErrors, double span,
            double excitation, double? centerError, IList<string> warnings)
        {
            GridSampleCount = gridErrors.Length; RotationSampleCount = rotationErrors.Length;
            GridRmsErrorMm = Math2D.Rms(gridErrors); GridMaxErrorMm = Math2D.Max(gridErrors);
            RotationRmsErrorMm = Math2D.Rms(rotationErrors); RotationMaxErrorMm = Math2D.Max(rotationErrors);
            RotationAngleSpanDeg = span; RotationExcitation = excitation;
            ExpectedRotationTcpErrorMm = centerError;
            GridErrorsMm = Array.AsReadOnly((double[])gridErrors.Clone());
            RotationErrorsMm = Array.AsReadOnly((double[])rotationErrors.Clone());
            Warnings = new ReadOnlyCollection<string>(new List<string>(warnings));
        }
    }

    /// <summary>
    /// [KR] 물체 X/Y/T 틀어짐을 보상하는 결과입니다. 위치는 mm, 각도는 degree입니다.
    ///      Delta는 기준 TCP에서 목표 TCP까지의 작업좌표계 성분 차이이며 TCP 로컬 이동량이 아닙니다.
    /// [VI] Kết quả bù sai lệch X/Y/T của vật. Vị trí dùng mm, góc dùng độ.
    ///      Delta là chênh lệch theo trục hệ làm việc từ TCP chuẩn đến TCP đích, không phải dịch chuyển theo trục TCP.
    /// </summary>
    public sealed class ObjectCorrection2D
    {
        public Pose2D ReferenceTcpPose { get; private set; }
        public Pose2D TargetTcpPose { get; private set; }
        public Pose2D ReferencePartInTool { get; private set; }
        public Pose2D CurrentPartInTool { get; private set; }
        public double DeltaXmm { get; private set; }
        public double DeltaYmm { get; private set; }
        public double DeltaAngleDeg { get; private set; }

        /// <summary>
        /// [KR] 로봇에 적용할 X/Y 보정량(mm)과 T 보정량(deg)의 짧은 이름입니다.
        /// [VI] Tên ngắn của lượng bù X/Y (mm) và T (độ) áp dụng cho robot.
        /// </summary>
        public double DeltaX { get { return DeltaXmm; } }
        public double DeltaY { get { return DeltaYmm; } }
        public double DeltaT { get { return DeltaAngleDeg; } }

        internal ObjectCorrection2D(Pose2D referenceTcpPose, Pose2D targetTcpPose,
            Pose2D referencePartInTool, Pose2D currentPartInTool)
        {
            ReferenceTcpPose = referenceTcpPose; TargetTcpPose = targetTcpPose;
            ReferencePartInTool = referencePartInTool; CurrentPartInTool = currentPartInTool;
            Point2D delta = Guard.ResultPoint(targetTcpPose.X - referenceTcpPose.X,
                                               targetTcpPose.Y - referenceTcpPose.Y);
            DeltaXmm = delta.X; DeltaYmm = delta.Y;
            DeltaAngleDeg = Math2D.NormalizeDeg(targetTcpPose.T - referenceTcpPose.T);
        }
    }

    /// <summary>
    /// [KR] 하부 고정 카메라의 평면 로봇-비전 캘리브레이션입니다. 외부 패키지가 필요 없습니다.
    ///      4/8/16점 X/Y 촬영과 별도 TCP 고정 회전 촬영에 같은 마크를 사용합니다.
    ///      촬영면 높이, 기울기, 카메라 조건과 TCP→마크 관계를 일정하게 유지해야 합니다.
    /// [VI] Hiệu chuẩn robot-vision trên mặt phẳng cho camera cố định phía dưới, không cần gói ngoài.
    ///      Dùng cùng một dấu chuẩn cho 4/8/16 điểm X/Y và các ảnh quay riêng với TCP cố định.
    ///      Giữ nguyên độ cao, độ nghiêng, cấu hình camera và quan hệ TCP→dấu chuẩn.
    /// </summary>
    public sealed class RobotVisionCalibration2D
    {
        public Affine2D ImageToRobot { get; private set; }
        public Point2D ToolToMarkerOffsetMm { get; private set; }
        public Point2D EstimatedRotationTcpMm { get; private set; }

        /// <summary>
        /// [KR] 캘리브레이션 평면상의 회전 중심 영상 좌표입니다. 실제 TCP의 Z 위치를 투영한 점은 아닙니다.
        /// [VI] Tọa độ ảnh của tâm quay trên mặt phẳng hiệu chuẩn, không phải hình chiếu TCP tại độ cao Z thực.
        /// </summary>
        public Point2D RotationCenterOnCalibrationPlanePx { get; private set; }
        public double GridRobotAngleDeg { get; private set; }
        public CalibrationReport Report { get; private set; }
        private readonly Affine2D robotToImage;

        private RobotVisionCalibration2D(Affine2D transform, Point2D markerOffset,
            Point2D center, double gridAngle, CalibrationReport report)
        {
            ImageToRobot = transform; robotToImage = transform.Inverse();
            ToolToMarkerOffsetMm = markerOffset; EstimatedRotationTcpMm = center;
            RotationCenterOnCalibrationPlanePx = robotToImage.Transform(center);
            GridRobotAngleDeg = Math2D.NormalizeDeg(gridAngle); Report = report;
        }

        /// <summary>
        /// [KR] 배열 기반 캘리브레이션. X/Y 배열은 4/8/16점 중 하나여야 합니다.
        ///      robotTcpPositionsMm[i]와 gridImagePointsPx[i]는 같은 촬영의 TCP(mm)와 마크(pixel)입니다.
        ///      모든 위치점은 gridRobotAngleDeg를 유지하며, 서로 다른 회전각을 가진 회전 샘플은 3개 이상 필요합니다.
        ///      rotationRobotAnglesDeg는 gridRobotAngleDeg와 같은 기준의 절대 평면각(deg)입니다.
        ///      상대 회전각이면 호출 전에 gridRobotAngleDeg를 더합니다. J6 관절각을 그대로 넣지 않습니다.
        ///      expectedRotationTcpMm는 선택적인 실제 고정 TCP 좌표이며 독립 비교에만 사용합니다.
        /// [VI] Hiệu chuẩn bằng mảng. Mảng X/Y phải gồm 4, 8 hoặc 16 điểm.
        ///      robotTcpPositionsMm[i] và gridImagePointsPx[i] là TCP (mm) và dấu chuẩn (pixel) của cùng ảnh.
        ///      Giữ gridRobotAngleDeg khi lấy lưới; cần ít nhất 3 mẫu quay với các góc khác nhau.
        ///      rotationRobotAnglesDeg là góc tuyệt đối trên mặt phẳng (độ), cùng quy ước với gridRobotAngleDeg.
        ///      Nếu góc là tương đối, cộng gridRobotAngleDeg trước khi gọi. Không dùng trực tiếp góc khớp J6.
        ///      expectedRotationTcpMm là TCP cố định thực tế tùy chọn, chỉ dùng để kiểm tra độc lập.
        /// </summary>
        public static RobotVisionCalibration2D Calibrate(
            Point2D[] robotTcpPositionsMm, Point2D[] gridImagePointsPx,
            Point2D[] rotationImagePointsPx, double[] rotationRobotAnglesDeg,
            double gridRobotAngleDeg, Point2D? expectedRotationTcpMm = null,
            CalibrationOptions options = null)
        {
            Guard.PointArray(robotTcpPositionsMm, "robotTcpPositionsMm", 4);
            Guard.PointArray(gridImagePointsPx, "gridImagePointsPx", 4);
            Guard.PointArray(rotationImagePointsPx, "rotationImagePointsPx", 3);
            if (rotationRobotAnglesDeg == null) throw new ArgumentNullException("rotationRobotAnglesDeg");
            if (robotTcpPositionsMm.Length != gridImagePointsPx.Length)
                throw new ArgumentException("로봇/영상 위치 배열 길이가 다릅니다. / Số điểm robot và ảnh không bằng nhau.");
            if (rotationImagePointsPx.Length != rotationRobotAnglesDeg.Length)
                throw new ArgumentException("회전 영상/각도 배열 길이가 다릅니다. / Số điểm ảnh quay và góc không bằng nhau.");
            Guard.Finite(gridRobotAngleDeg, "gridRobotAngleDeg");
            if (expectedRotationTcpMm.HasValue) Guard.Point(expectedRotationTcpMm.Value, "expectedRotationTcpMm");
            options = options ?? new CalibrationOptions();
            ValidateOptions(options, expectedRotationTcpMm.HasValue);
            ValidatePointCount(robotTcpPositionsMm.Length);
            if (options.PointCount.HasValue && (int)options.PointCount.Value != robotTcpPositionsMm.Length)
                throw new ArgumentException("선택한 점 수와 배열 길이가 다릅니다. / Số điểm đã chọn không khớp số phần tử của mảng.");
            for (int i = 0; i < rotationRobotAnglesDeg.Length; i++)
                Guard.Finite(rotationRobotAnglesDeg[i], "rotationRobotAnglesDeg[" + i + "]");

            double span = Math2D.CircularSpanDeg(rotationRobotAnglesDeg);
            if (Math2D.DistinctAngles(rotationRobotAnglesDeg) < 3)
                throw new ArgumentException("서로 다른 회전각 3개 이상을 사용하세요. / Hãy dùng ít nhất 3 góc quay khác nhau.");
            if (span < options.MinimumRotationSpanDeg)
                throw new ArgumentException("회전각 범위가 설정한 최소값보다 작습니다. / Khoảng góc quay nhỏ hơn giá trị tối thiểu đã đặt.");

            // [KR] 1단계: 마크 영상 위치를 TCP 좌표에 맞춘 임시 affine F를 구합니다.
            //      F에는 고정 촬영각에서의 마크 오프셋이 평행이동으로 섞여 있습니다.
            // [VI] Bước 1: khớp affine tạm F từ ảnh dấu chuẩn sang tọa độ TCP.
            //      Thành phần tịnh tiến của F đang chứa ảnh hưởng offset dấu chuẩn tại góc chụp lưới.
            Affine2D provisional = FitAffine(gridImagePointsPx, robotTcpPositionsMm);
            provisional.Inverse();
            int n = rotationImagePointsPx.Length;
            Point2D[] q = new Point2D[n];
            double[] cs = new double[n], sn = new double[n];
            double mc = 0, ms = 0, mx = 0, my = 0;
            double gridAngle = Math2D.NormalizeDeg(gridRobotAngleDeg);
            for (int i = 0; i < n; i++)
            {
                q[i] = provisional.Transform(rotationImagePointsPx[i]);
                double delta = Math2D.NormalizeDeg(Math2D.NormalizeDeg(rotationRobotAnglesDeg[i]) - gridAngle);
                double radians = delta * Math.PI / 180.0;
                cs[i] = Math.Cos(radians); sn[i] = Math.Sin(radians);
                mc += (cs[i] - mc) / (i + 1); ms += (sn[i] - ms) / (i + 1);
                mx += (q[i].X - mx) / (i + 1); my += (q[i].Y - my) / (i + 1);
            }

            // [KR] 2단계: q_i = c + R(theta_i - gridTheta) * d 를 최소제곱으로 풉니다.
            //      d=R(gridTheta)*마크오프셋, 실제 고정 TCP=c+d, 최종 변환=F+d입니다.
            // [VI] Bước 2: giải bình phương tối thiểu q_i = c + R(theta_i - gridTheta) * d.
            //      d=R(gridTheta)*offset dấu chuẩn, TCP cố định=c+d, biến đổi cuối=F+d.
            double denominator = 0, nx = 0, ny = 0;
            for (int i = 0; i < n; i++)
            {
                double dc = cs[i] - mc, ds = sn[i] - ms;
                double dx = q[i].X - mx, dy = q[i].Y - my;
                denominator += dc * dc + ds * ds;
                nx += dc * dx + ds * dy;
                ny += -ds * dx + dc * dy;
            }
            double excitation = denominator / n;
            if (!Guard.IsFinite(excitation) || excitation <= 1e-12)
                throw new ArgumentException("회전 데이터의 각도 정보가 부족합니다. / Dữ liệu không đủ độ đa dạng góc quay.");
            Point2D d = Guard.ResultPoint(nx / denominator, ny / denominator);
            Point2D c = Guard.ResultPoint(mx - (mc * d.X - ms * d.Y),
                                          my - (ms * d.X + mc * d.Y));
            Point2D center = Guard.ResultPoint(c.X + d.X, c.Y + d.Y);
            Point2D toolOffset = Math2D.Rotate(d, -gridAngle);
            Affine2D calibrated = new Affine2D(provisional.M11, provisional.M12,
                provisional.M21, provisional.M22, provisional.OffsetX + d.X, provisional.OffsetY + d.Y);

            double[] gridErrors = new double[robotTcpPositionsMm.Length];
            for (int i = 0; i < gridErrors.Length; i++)
                gridErrors[i] = Math2D.Distance(provisional.Transform(gridImagePointsPx[i]), robotTcpPositionsMm[i]);
            double[] rotationErrors = new double[n];
            for (int i = 0; i < n; i++)
            {
                Point2D predicted = new Point2D(c.X + cs[i] * d.X - sn[i] * d.Y,
                                               c.Y + sn[i] * d.X + cs[i] * d.Y);
                rotationErrors[i] = Math2D.Distance(q[i], predicted);
            }
            double? centerError = expectedRotationTcpMm.HasValue
                ? (double?)Math2D.Distance(center, expectedRotationTcpMm.Value) : null;
            List<string> warnings = new List<string>();
            if (span < 15.0)
                warnings.Add("회전 범위가 작아 중심 추정이 노이즈에 민감할 수 있습니다. / Khoảng quay nhỏ, tâm ước lượng có thể nhạy với nhiễu.");
            if (Math2D.Length(toolOffset) <= Math.Max(1e-9, 10.0 * Math2D.Rms(rotationErrors)))
                warnings.Add("마크가 회전 중심 부근입니다. 별도 방향 마크로 각도를 검증하세요. / Dấu chuẩn gần tâm quay; hãy kiểm tra góc bằng dấu định hướng riêng.");
            CalibrationReport report = new CalibrationReport(gridErrors, rotationErrors,
                span, excitation, centerError, warnings);
            CheckLimit(report.GridRmsErrorMm, options.MaxGridRmsErrorMm, "Grid RMS");
            CheckLimit(report.RotationRmsErrorMm, options.MaxRotationRmsErrorMm, "Rotation RMS");
            if (centerError.HasValue)
                CheckLimit(centerError.Value, options.MaxExpectedRotationTcpErrorMm, "Rotation TCP difference");
            return new RobotVisionCalibration2D(calibrated, toolOffset, center, gridAngle, report);
        }

        /// <summary>
        /// [KR] double[N,2] 배열용 오버로드. 각 행은 X/Y 또는 u/v입니다.
        /// [VI] Phiên bản nhận mảng double[N,2]. Mỗi hàng là X/Y hoặc u/v.
        /// </summary>
        public static RobotVisionCalibration2D Calibrate(
            double[,] robotTcpPositionsMm, double[,] gridImagePointsPx,
            double[,] rotationImagePointsPx, double[] rotationRobotAnglesDeg,
            double gridRobotAngleDeg, Point2D? expectedRotationTcpMm = null,
            CalibrationOptions options = null)
        {
            return Calibrate(ToPoints(robotTcpPositionsMm, "robotTcpPositionsMm"),
                ToPoints(gridImagePointsPx, "gridImagePointsPx"),
                ToPoints(rotationImagePointsPx, "rotationImagePointsPx"),
                rotationRobotAnglesDeg, gridRobotAngleDeg, expectedRotationTcpMm, options);
        }

        /// <summary>
        /// [KR] 검출점 pixel → 같은 점의 로봇 작업 좌표(mm). 결과는 자동으로 TCP 좌표가 되지 않습니다.
        /// [VI] Pixel của điểm phát hiện → tọa độ robot (mm) của chính điểm đó; kết quả không tự động là TCP.
        /// </summary>
        public Point2D PixelToRobot(Point2D imagePointPx) { return ImageToRobot.Transform(imagePointPx); }
        public Point2D RobotToPixel(Point2D robotPointMm) { return robotToImage.Transform(robotPointMm); }

        /// <summary>
        /// [KR] 검출 X/Y/T 전체를 로봇 좌표계의 물체 X/Y/T로 변환합니다. 로봇 보정량은 CalculateObjectCorrection으로 구합니다.
        /// [VI] Đổi toàn bộ X/Y/T phát hiện sang X/Y/T của vật trong hệ robot. Dùng CalculateObjectCorrection để tính lượng bù robot.
        /// </summary>
        public Pose2D PixelToRobot(Pose2D imagePose) { return ImagePoseToRobot(imagePose); }

        /// <summary>
        /// [KR] 영상 방향각은 atan2(Δv, Δu), degree 기준입니다. 선형부로 방향 벡터를 변환합니다.
        ///      VisionPro가 이미 보정된 좌표계로 반환한 각도에는 다시 적용하지 않습니다.
        /// [VI] Góc ảnh dùng atan2(Δv, Δu), đơn vị độ. Biến đổi vectơ hướng bằng phần tuyến tính.
        ///      Không áp dụng lại nếu VisionPro đã trả góc trong hệ tọa độ đã hiệu chuẩn.
        /// </summary>
        public double ImageAngleToRobotDeg(double imageAngleDeg)
        {
            Guard.Finite(imageAngleDeg, "imageAngleDeg");
            double a = Math2D.NormalizeDeg(imageAngleDeg) * Math.PI / 180.0;
            Point2D v = ImageToRobot.TransformVector(new Point2D(Math.Cos(a), Math.Sin(a)));
            return Math2D.AngleOf(v);
        }

        /// <summary>
        /// [KR] 영상의 두 마크 A→B 방향을 로봇 평면각으로 변환합니다.
        /// [VI] Chuyển hướng A→B của hai dấu chuẩn trên ảnh thành góc trên mặt phẳng robot.
        /// </summary>
        public double ImageLineToRobotAngleDeg(Point2D imageA, Point2D imageB)
        {
            Guard.Point(imageA, "imageA"); Guard.Point(imageB, "imageB");
            Point2D v = new Point2D(imageB.X - imageA.X, imageB.Y - imageA.Y);
            if (Math2D.Length(v) <= 1e-12)
                throw new ArgumentException("방향을 구할 두 점이 같습니다. / Hai điểm xác định hướng trùng nhau.");
            return Math2D.AngleOf(ImageToRobot.TransformVector(v));
        }

        public Pose2D ImagePoseToRobot(Pose2D imagePose)
        {
            Point2D p = PixelToRobot(new Point2D(imagePose.X, imagePose.Y));
            return new Pose2D(p.X, p.Y, ImageAngleToRobotDeg(imagePose.AngleDeg));
        }

        /// <summary>
        /// [KR] 캘리브레이션 때와 같은 마크/TCP 관계에서 마크의 예상 실제 위치를 구합니다.
        /// [VI] Tính vị trí thực dự kiến của dấu chuẩn với quan hệ dấu chuẩn/TCP giống lúc hiệu chuẩn.
        /// </summary>
        public Point2D PredictCalibrationMarkerMm(Pose2D tcpPose)
        {
            return tcpPose.Transform(ToolToMarkerOffsetMm);
        }

        /// <summary>
        /// [KR] 같은 캘리브레이션 마크로부터 TCP의 XY를 구합니다. 임의 제품의 파지 오프셋에는 사용하지 마세요.
        /// [VI] Suy ra X/Y của TCP từ cùng dấu chuẩn hiệu chuẩn. Không dùng cho offset gắp của sản phẩm bất kỳ.
        /// </summary>
        public Point2D FindTcpFromMarker(Point2D markerImagePx, double robotAngleDeg)
        {
            Guard.Finite(robotAngleDeg, "robotAngleDeg");
            Point2D marker = PixelToRobot(markerImagePx);
            Point2D offset = Math2D.Rotate(ToolToMarkerOffsetMm, robotAngleDeg);
            return Guard.ResultPoint(marker.X - offset.X, marker.Y - offset.Y);
        }

        /// <summary>
        /// [KR] 촬영 당시 TCP 자세와 검출 부품 자세로 현재 TCP→부품 관계를 구합니다.
        ///      한 점의 위치만으로 부품 각도는 알 수 없으며 패턴 각도 또는 두 번째 마크가 필요합니다.
        /// [VI] Tính quan hệ TCP→sản phẩm từ tư thế TCP lúc chụp và tư thế sản phẩm đã phát hiện.
        ///      Một điểm không xác định được góc sản phẩm; cần góc của mẫu hoặc dấu chuẩn thứ hai.
        /// </summary>
        public static Pose2D GetPartPoseInTool(Pose2D captureTcpPose, Pose2D partRobotPose)
        {
            return captureTcpPose.Inverse().Compose(partRobotPose);
        }

        /// <summary>
        /// [KR] 목표 부품 자세를 유지하도록 안착 TCP 자세를 계산합니다. Z/기울기/이동 경로 제어는 포함하지 않습니다.
        ///      기준안착TCP * 기준잡힘관계 * inverse(현재잡힘관계) 순서입니다.
        /// [VI] Tính tư thế TCP đặt để giữ tư thế sản phẩm mục tiêu. Không điều khiển Z/độ nghiêng/quỹ đạo.
        ///      Thứ tự: TCP đặt chuẩn * quan hệ gắp chuẩn * inverse(quan hệ gắp hiện tại).
        /// </summary>
        public static Pose2D CalculatePlacementPose(Pose2D referencePlacementTcp,
            Pose2D referencePartInTool, Pose2D currentPartInTool)
        {
            return referencePlacementTcp.Compose(referencePartInTool).Compose(currentPartInTool.Inverse());
        }

        /// <summary>
        /// [KR] 촬영 위치에서 기준 물체와 일치시키기 위한 DeltaX/DeltaY/DeltaT를 구합니다.
        ///      기준/현재 촬영 TCP가 같은 경우에 사용합니다. Delta의 기준 TCP는 captureTcpPose입니다.
        /// [VI] Tính DeltaX/DeltaY/DeltaT để khớp vật chuẩn tại vị trí chụp.
        ///      Dùng khi TCP chụp chuẩn và hiện tại giống nhau. TCP gốc của Delta là captureTcpPose.
        /// </summary>
        public ObjectCorrection2D CalculateObjectCorrection(Pose2D referenceImagePose,
            Pose2D currentImagePose, Pose2D captureTcpPose)
        {
            return CalculateObjectCorrection(referenceImagePose, currentImagePose,
                captureTcpPose, captureTcpPose, captureTcpPose);
        }

        /// <summary>
        /// [KR] 기준/현재 촬영 TCP가 같은 경우, 지정된 기준 안착 TCP에 적용할 보정량을 구합니다.
        /// [VI] Khi TCP chụp chuẩn và hiện tại giống nhau, tính lượng bù áp dụng cho TCP đặt chuẩn đã chỉ định.
        /// </summary>
        public ObjectCorrection2D CalculateObjectCorrection(Pose2D referenceImagePose,
            Pose2D currentImagePose, Pose2D captureTcpPose, Pose2D referencePlacementTcpPose)
        {
            return CalculateObjectCorrection(referenceImagePose, currentImagePose,
                captureTcpPose, captureTcpPose, referencePlacementTcpPose);
        }

        /// <summary>
        /// [KR] 물체 검출 X/Y/T에서 로봇의 최종 X/Y/T 보정량을 계산하는 주 진입점입니다.
        ///      영상 X/Y는 pixel, T는 atan2(dv,du) 기준 degree이며 기준/현재의 같은 물체 원점과 기준축을 사용합니다.
        ///      상대 패턴각은 학습 기준 방향을 반영해야 합니다. 로봇 자세는 같은 작업좌표계의 mm/degree입니다.
        ///      회전에 따른 물체 기준점의 이동도 X/Y에 함께 보상합니다.
        ///      Delta는 현재 촬영 TCP가 아닌 referencePlacementTcpPose에 더하는 작업좌표계 보정량입니다.
        /// [VI] Điểm gọi chính để tính lượng bù X/Y/T cuối cùng cho robot từ X/Y/T phát hiện của vật.
        ///      X/Y ảnh dùng pixel; T dùng độ theo atan2(dv,du). Hai ảnh phải dùng cùng gốc và trục chuẩn của vật.
        ///      Góc tương đối của mẫu phải tính cả hướng chuẩn lúc học. Tư thế robot dùng mm/độ trong cùng hệ làm việc.
        ///      Bù cả dịch chuyển điểm chuẩn của vật do quay vào X/Y.
        ///      Cộng Delta theo hệ làm việc vào referencePlacementTcpPose, không cộng vào TCP chụp hiện tại.
        /// </summary>
        public ObjectCorrection2D CalculateObjectCorrection(Pose2D referenceImagePose,
            Pose2D currentImagePose, Pose2D referenceCaptureTcpPose,
            Pose2D currentCaptureTcpPose, Pose2D referencePlacementTcpPose)
        {
            Pose2D referencePartInTool = GetPartPoseInTool(referenceCaptureTcpPose, ImagePoseToRobot(referenceImagePose));
            Pose2D currentPartInTool = GetPartPoseInTool(currentCaptureTcpPose, ImagePoseToRobot(currentImagePose));
            Pose2D target = CalculatePlacementPose(referencePlacementTcpPose, referencePartInTool, currentPartInTool);
            return new ObjectCorrection2D(referencePlacementTcpPose, target, referencePartInTool, currentPartInTool);
        }

        /// <summary>
        /// [KR] 제품 마스터를 한 번 등록합니다. 반환된 객체에 현재 검출 자세를 넣어 마스터 대비 X/Y/T를 구합니다.
        ///      마스터 촬영 TCP와 기준 안착 TCP를 각각 등록합니다.
        /// [VI] Đăng ký vật chuẩn một lần. Truyền tư thế phát hiện hiện tại vào đối tượng trả về để tính X/Y/T so với chuẩn.
        ///      Đăng ký riêng TCP chụp chuẩn và TCP đặt chuẩn.
        /// </summary>
        public MasterAlignment2D RegisterMaster(Pose2D masterImagePose,
            Pose2D masterCaptureTcpPose, Pose2D masterPlacementTcpPose)
        {
            return MasterAlignment2D.Register(this, masterImagePose, masterCaptureTcpPose, masterPlacementTcpPose);
        }

        /// <summary>
        /// [KR] 촬영 위치에서 기준 물체에 맞추는 마스터를 등록합니다. 기준 안착 TCP도 촬영 TCP로 지정합니다.
        /// [VI] Đăng ký chuẩn để căn vật ngay tại vị trí chụp. TCP đặt chuẩn cũng bằng TCP chụp.
        /// </summary>
        public MasterAlignment2D RegisterMaster(Pose2D masterImagePose, Pose2D masterCaptureTcpPose)
        {
            return MasterAlignment2D.Register(this, masterImagePose, masterCaptureTcpPose);
        }

        /// <summary>
        /// [KR] 계산 결과를 저장용 구조체로 내보냅니다. 배열도 복사하여 기존 계산 결과와 독립시킵니다.
        /// [VI] Xuất kết quả sang struct để lưu. Sao chép cả mảng để dữ liệu độc lập với kết quả đang dùng.
        /// </summary>
        public CalibrationData2D ExportData()
        {
            string[] warnings = new string[Report.Warnings.Count];
            for (int i = 0; i < warnings.Length; i++) warnings[i] = Report.Warnings[i];
            return new CalibrationData2D
            {
                FormatVersion = CalibrationData2D.CurrentFormatVersion,
                GridPointCount = Report.GridSampleCount,
                GridRobotAngleDeg = GridRobotAngleDeg,
                M11 = ImageToRobot.M11, M12 = ImageToRobot.M12,
                M21 = ImageToRobot.M21, M22 = ImageToRobot.M22,
                OffsetX = ImageToRobot.OffsetX, OffsetY = ImageToRobot.OffsetY,
                ToolToMarkerXmm = ToolToMarkerOffsetMm.X, ToolToMarkerYmm = ToolToMarkerOffsetMm.Y,
                RotationTcpXmm = EstimatedRotationTcpMm.X, RotationTcpYmm = EstimatedRotationTcpMm.Y,
                GridErrorsMm = CopyValues(Report.GridErrorsMm), RotationErrorsMm = CopyValues(Report.RotationErrorsMm),
                RotationAngleSpanDeg = Report.RotationAngleSpanDeg, RotationExcitation = Report.RotationExcitation,
                ExpectedRotationTcpErrorMm = Report.ExpectedRotationTcpErrorMm, Warnings = warnings
            };
        }

        /// <summary>
        /// [KR] 저장 구조체를 검증한 뒤 계산 클래스를 복원합니다. 다시 촬영하거나 캘리브레이션할 필요가 없습니다.
        /// [VI] Kiểm tra struct đã lưu rồi khôi phục lớp tính toán. Không cần chụp hay hiệu chuẩn lại.
        /// </summary>
        public static RobotVisionCalibration2D FromData(CalibrationData2D data)
        {
            if (data.FormatVersion != CalibrationData2D.CurrentFormatVersion)
                throw new ArgumentException("지원하지 않는 캘리브레이션 파일 버전입니다. / Phiên bản tệp hiệu chuẩn không được hỗ trợ.");
            ValidatePointCount(data.GridPointCount);
            Guard.Finite(data.GridRobotAngleDeg, "GridRobotAngleDeg");
            ValidateErrors(data.GridErrorsMm, data.GridPointCount, "GridErrorsMm");
            ValidateErrors(data.RotationErrorsMm, -1, "RotationErrorsMm");
            Guard.Finite(data.RotationAngleSpanDeg, "RotationAngleSpanDeg");
            Guard.Finite(data.RotationExcitation, "RotationExcitation");
            if (data.RotationAngleSpanDeg <= 0 || data.RotationAngleSpanDeg > 360 ||
                data.RotationExcitation <= 1e-12 || data.RotationExcitation > 1.0 + 1e-12)
                throw new ArgumentException("저장된 회전 품질 정보가 유효하지 않습니다. / Thông tin chất lượng quay đã lưu không hợp lệ.");
            Guard.OptionalLimit(data.ExpectedRotationTcpErrorMm, "ExpectedRotationTcpErrorMm");
            if (data.Warnings == null) throw new ArgumentNullException("Warnings");
            for (int i = 0; i < data.Warnings.Length; i++)
                if (data.Warnings[i] == null) throw new ArgumentException("Warnings");
            Affine2D transform = new Affine2D(data.M11, data.M12, data.M21, data.M22, data.OffsetX, data.OffsetY);
            Point2D marker = Guard.ResultPoint(data.ToolToMarkerXmm, data.ToolToMarkerYmm);
            Point2D center = Guard.ResultPoint(data.RotationTcpXmm, data.RotationTcpYmm);
            CalibrationReport report = new CalibrationReport(data.GridErrorsMm, data.RotationErrorsMm,
                data.RotationAngleSpanDeg, data.RotationExcitation, data.ExpectedRotationTcpErrorMm, data.Warnings);
            CheckLimit(report.GridRmsErrorMm, null, "Grid RMS");
            CheckLimit(report.RotationRmsErrorMm, null, "Rotation RMS");
            return new RobotVisionCalibration2D(transform, marker, center, data.GridRobotAngleDeg, report);
        }

        private static double[] CopyValues(IReadOnlyList<double> values)
        {
            double[] copy = new double[values.Count];
            for (int i = 0; i < copy.Length; i++) copy[i] = values[i];
            return copy;
        }

        private static void ValidateErrors(double[] errors, int expectedCount, string name)
        {
            if (errors == null) throw new ArgumentNullException(name);
            if ((expectedCount >= 0 && errors.Length != expectedCount) || (expectedCount < 0 && errors.Length < 3))
                throw new ArgumentException("저장된 샘플 개수가 맞지 않습니다. / Số mẫu đã lưu không hợp lệ.", name);
            for (int i = 0; i < errors.Length; i++)
            {
                Guard.Finite(errors[i], name);
                if (errors[i] < 0) throw new ArgumentException("오차는 음수가 될 수 없습니다. / Sai số không được âm.", name);
            }
        }

        private static void ValidatePointCount(int count)
        {
            if (count != 4 && count != 8 && count != 16)
                throw new ArgumentException("위치 캘리브레이션은 4/8/16점 중 하나여야 합니다. / Hiệu chuẩn vị trí phải dùng 4, 8 hoặc 16 điểm.");
        }

        private static Point2D[] ToPoints(double[,] a, string name)
        {
            if (a == null) throw new ArgumentNullException(name);
            if (a.GetLength(1) != 2)
                throw new ArgumentException("좌표 배열은 [N,2]여야 합니다. / Mảng tọa độ phải có dạng [N,2].", name);
            Point2D[] result = new Point2D[a.GetLength(0)];
            for (int i = 0; i < result.Length; i++) result[i] = new Point2D(a[i, 0], a[i, 1]);
            return result;
        }

        private static void ValidateOptions(CalibrationOptions o, bool hasExpectedTcp)
        {
            if (o.PointCount.HasValue) ValidatePointCount((int)o.PointCount.Value);
            Guard.Finite(o.MinimumRotationSpanDeg, "MinimumRotationSpanDeg");
            if (o.MinimumRotationSpanDeg < 0 || o.MinimumRotationSpanDeg >= 360)
                throw new ArgumentOutOfRangeException("MinimumRotationSpanDeg");
            Guard.OptionalLimit(o.MaxGridRmsErrorMm, "MaxGridRmsErrorMm");
            Guard.OptionalLimit(o.MaxRotationRmsErrorMm, "MaxRotationRmsErrorMm");
            Guard.OptionalLimit(o.MaxExpectedRotationTcpErrorMm, "MaxExpectedRotationTcpErrorMm");
            if (o.MaxExpectedRotationTcpErrorMm.HasValue && !hasExpectedTcp)
                throw new ArgumentException("TCP 비교 한계에는 실제 TCP 좌표가 필요합니다. / Cần TCP thực tế để áp dụng giới hạn so sánh TCP.");
        }

        private static void CheckLimit(double actual, double? limit, string label)
        {
            if (!Guard.IsFinite(actual))
                throw new InvalidOperationException("계산 결과가 유한하지 않습니다. / Kết quả tính không hữu hạn.");
            if (limit.HasValue && actual > limit.Value)
                throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture,
                    "{0}: {1:G8} mm > {2:G8} mm. 품질 한계 초과 / Vượt giới hạn chất lượng.", label, actual, limit.Value));
        }

        private static Affine2D FitAffine(Point2D[] image, Point2D[] robot)
        {
            int n = image.Length;
            Point2D mi = Math2D.Mean(image), mr = Math2D.Mean(robot);
            double sx = 0, sy = 0;
            for (int i = 0; i < n; i++)
            {
                sx = Math2D.Hypot(sx, image[i].X - mi.X);
                sy = Math2D.Hypot(sy, image[i].Y - mi.Y);
            }
            sx /= Math.Sqrt(n); sy /= Math.Sqrt(n);
            if (!Guard.IsFinite(sx) || !Guard.IsFinite(sy) || sx <= 1e-12 || sy <= 1e-12)
                throw new ArgumentException("영상 점들의 2D 분포가 부족합니다. / Các điểm ảnh không đủ phân bố 2D.");
            // [KR] 양축에 공통 배율을 사용해 매우 얇은 점 분포의 불안정성을 숨기지 않습니다.
            // [VI] Dùng cùng một tỷ lệ cho hai trục để không che giấu phân bố điểm quá mỏng, thiếu ổn định.
            double scale = Math2D.Hypot(sx, sy);
            if (!Guard.IsFinite(scale))
                throw new ArgumentException("영상 좌표 범위가 너무 큽니다. / Phạm vi tọa độ ảnh quá lớn.");
            double[,] design = new double[n, 3];
            double[] x = new double[n], y = new double[n];
            for (int i = 0; i < n; i++)
            {
                design[i, 0] = (image[i].X - mi.X) / scale;
                design[i, 1] = (image[i].Y - mi.Y) / scale;
                design[i, 2] = 1;
                x[i] = robot[i].X - mr.X; y[i] = robot[i].Y - mr.Y;
            }
            // [KR] 정규화한 좌표에 Householder QR을 적용합니다. 정규방정식의 조건수 제곱을 피합니다.
            // [VI] Dùng Householder QR trên tọa độ đã chuẩn hóa, tránh bình phương số điều kiện của phương trình chuẩn.
            double[] cx = SolveLeastSquares(design, x), cy = SolveLeastSquares(design, y);
            double a = cx[0] / scale, b = cx[1] / scale, c = cy[0] / scale, d = cy[1] / scale;
            return new Affine2D(a, b, c, d, mr.X + cx[2] - a * mi.X - b * mi.Y,
                                          mr.Y + cy[2] - c * mi.X - d * mi.Y);
        }

        private static double[] SolveLeastSquares(double[,] design, double[] rhs)
        {
            int m = design.GetLength(0), n = design.GetLength(1);
            double[,] a = (double[,])design.Clone();
            double[] b = (double[])rhs.Clone();
            double largest = 0;
            for (int j = 0; j < n; j++)
            {
                double norm = 0;
                for (int i = 0; i < m; i++) norm = Math2D.Hypot(norm, a[i, j]);
                largest = Math.Max(largest, norm);
            }
            double tolerance = largest * 1e-10;
            for (int k = 0; k < n; k++)
            {
                double norm = 0;
                for (int i = k; i < m; i++) norm = Math2D.Hypot(norm, a[i, k]);
                if (!Guard.IsFinite(norm) || norm <= tolerance)
                    throw new ArgumentException("점이 일직선이거나 계산 조건이 불안정합니다. / Các điểm thẳng hàng hoặc điều kiện tính không ổn định.");
                double alpha = a[k, k] >= 0 ? -norm : norm;
                double[] v = new double[m - k];
                for (int i = k; i < m; i++) v[i - k] = a[i, k];
                v[0] -= alpha;
                double vn = 0;
                for (int i = 0; i < v.Length; i++) vn = Math2D.Hypot(vn, v[i]);
                for (int i = 0; i < v.Length; i++) v[i] /= vn;
                for (int j = k; j < n; j++)
                {
                    double dot = 0;
                    for (int i = k; i < m; i++) dot += v[i - k] * a[i, j];
                    for (int i = k; i < m; i++) a[i, j] -= 2 * v[i - k] * dot;
                }
                double projection = 0;
                for (int i = k; i < m; i++) projection += v[i - k] * b[i];
                for (int i = k; i < m; i++) b[i] -= 2 * v[i - k] * projection;
                a[k, k] = alpha;
                for (int i = k + 1; i < m; i++) a[i, k] = 0;
            }
            double[] solution = new double[n];
            for (int i = n - 1; i >= 0; i--)
            {
                double value = b[i];
                for (int j = i + 1; j < n; j++) value -= a[i, j] * solution[j];
                solution[i] = value / a[i, i];
                if (!Guard.IsFinite(solution[i]))
                    throw new InvalidOperationException("최소제곱 계산 범위를 벗어났습니다. / Kết quả bình phương tối thiểu vượt phạm vi số.");
            }
            return solution;
        }
    }

    internal static class Guard
    {
        internal static bool IsFinite(double x) { return !double.IsNaN(x) && !double.IsInfinity(x); }
        internal static void Finite(double x, string name)
        {
            if (!IsFinite(x)) throw new ArgumentException("NaN/Infinity는 사용할 수 없습니다. / Không được dùng NaN/Infinity.", name);
        }
        internal static void Point(Point2D p, string name) { Finite(p.X, name + ".X"); Finite(p.Y, name + ".Y"); }
        internal static Point2D ResultPoint(double x, double y)
        {
            if (!IsFinite(x) || !IsFinite(y))
                throw new InvalidOperationException("좌표 계산 범위를 벗어났습니다. / Phép tính tọa độ vượt phạm vi số.");
            return new Point2D(x, y);
        }
        internal static void PointArray(Point2D[] points, string name, int minimum)
        {
            if (points == null) throw new ArgumentNullException(name);
            if (points.Length < minimum)
                throw new ArgumentException("좌표 샘플이 부족합니다. / Không đủ mẫu tọa độ.", name);
            for (int i = 0; i < points.Length; i++) Point(points[i], name + "[" + i + "]");
        }
        internal static void OptionalLimit(double? limit, string name)
        {
            if (!limit.HasValue) return;
            Finite(limit.Value, name);
            if (limit.Value < 0) throw new ArgumentOutOfRangeException(name);
        }
    }

    internal static class Math2D
    {
        internal static double NormalizeDeg(double deg)
        {
            double a = deg % 360.0;
            if (a >= 180.0) a -= 360.0;
            if (a < -180.0) a += 360.0;
            return a == 0.0 ? 0.0 : a;
        }
        internal static Point2D Rotate(Point2D p, double deg)
        {
            double a = NormalizeDeg(deg) * Math.PI / 180.0;
            double c = Math.Cos(a), s = Math.Sin(a);
            return Guard.ResultPoint(c * p.X - s * p.Y, s * p.X + c * p.Y);
        }
        internal static double Hypot(double x, double y)
        {
            x = Math.Abs(x); y = Math.Abs(y);
            double largest = Math.Max(x, y), smallest = Math.Min(x, y);
            if (largest == 0) return 0;
            double r = smallest / largest;
            return largest * Math.Sqrt(1.0 + r * r);
        }
        internal static double Length(Point2D p) { return Hypot(p.X, p.Y); }
        internal static double Distance(Point2D a, Point2D b) { return Hypot(a.X - b.X, a.Y - b.Y); }
        internal static double AngleOf(Point2D v)
        {
            if (Length(v) == 0) throw new ArgumentException("방향 벡터 길이가 0입니다. / Vectơ hướng có độ dài bằng 0.");
            return NormalizeDeg(Math.Atan2(v.Y, v.X) * 180.0 / Math.PI);
        }
        internal static Point2D Mean(Point2D[] points)
        {
            double x = 0, y = 0;
            for (int i = 0; i < points.Length; i++)
            {
                x += (points[i].X - x) / (i + 1); y += (points[i].Y - y) / (i + 1);
            }
            return Guard.ResultPoint(x, y);
        }
        internal static double Rms(double[] errors)
        {
            double norm = 0;
            for (int i = 0; i < errors.Length; i++) norm = Hypot(norm, errors[i]);
            return norm / Math.Sqrt(errors.Length);
        }
        internal static double Max(double[] values)
        {
            double max = 0;
            for (int i = 0; i < values.Length; i++) max = Math.Max(max, values[i]);
            return max;
        }
        internal static double[] SortedAngles(double[] angles)
        {
            double[] a = new double[angles.Length];
            for (int i = 0; i < a.Length; i++)
            {
                a[i] = NormalizeDeg(angles[i]);
                if (a[i] < 0) a[i] += 360.0;
            }
            Array.Sort(a); return a;
        }
        internal static double CircularSpanDeg(double[] angles)
        {
            double[] a = SortedAngles(angles);
            double gap = a[0] + 360.0 - a[a.Length - 1];
            for (int i = 1; i < a.Length; i++) gap = Math.Max(gap, a[i] - a[i - 1]);
            return Math.Max(0.0, 360.0 - gap);
        }
        internal static int DistinctAngles(double[] angles)
        {
            double[] a = SortedAngles(angles);
            int count = 1;
            for (int i = 1; i < a.Length; i++) if (a[i] - a[i - 1] > 1e-9) count++;
            if (count > 1 && a[0] + 360.0 - a[a.Length - 1] <= 1e-9) count--;
            return count;
        }
    }
}
