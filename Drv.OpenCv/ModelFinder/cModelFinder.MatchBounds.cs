using System;
using System.Drawing;

namespace Drv.OpenCv
{
    public sealed partial class cModelFinder
    {
        private struct PyramidBoundaryPoint
        {
            public double X, Y;
        }

        private static void PopulateFeatureBounds(PyramidTransform transform, Feature[] originalFeatures,
            double cos, double sin, double scale)
        {
            if (originalFeatures == null || originalFeatures.Length == 0)
                throw new InvalidOperationException("경계를 계산할 학습 특징이 없습니다.");
            var transformed = new PyramidBoundaryPoint[originalFeatures.Length];
            double minX = double.PositiveInfinity, maxX = double.NegativeInfinity;
            double minY = double.PositiveInfinity, maxY = double.NegativeInfinity;
            double localMinX = double.PositiveInfinity, localMaxX = double.NegativeInfinity;
            double localMinY = double.PositiveInfinity, localMaxY = double.NegativeInfinity;
            for (int i = 0; i < originalFeatures.Length; i++)
            {
                Feature feature = originalFeatures[i];
                // 학습 특징은 정규화한 학습 영상 중심 기준의 원본 픽셀 오프셋입니다.
                // 사용자 원점은 검출 결과 반환에만 적용하고 경계 중심은 바꾸지 않습니다.
                double x = (cos * feature.X - sin * feature.Y) * scale;
                double y = (sin * feature.X + cos * feature.Y) * scale;
                transformed[i] = new PyramidBoundaryPoint { X = x, Y = y };
                minX = Math.Min(minX, x); maxX = Math.Max(maxX, x);
                minY = Math.Min(minY, y); maxY = Math.Max(maxY, y);
                localMinX = Math.Min(localMinX, feature.X); localMaxX = Math.Max(localMaxX, feature.X);
                localMinY = Math.Min(localMinY, feature.Y); localMaxY = Math.Max(localMaxY, feature.Y);
            }
            transform.BoundaryFeatures = transformed;
            transform.MinFeatureX = minX; transform.MaxFeatureX = maxX;
            transform.MinFeatureY = minY; transform.MaxFeatureY = maxY;

            // 일직선 특징의 중복 판정 면적이 0이 되지 않도록 해당 축에만 최소 한 픽셀 두께를 줍니다.
            // 영상·검색 영역 경계는 위의 실제 특징 점으로 판정하므로 이 보정의 영향을 받지 않습니다.
            if (localMaxX - localMinX < 1)
            {
                double center = (localMinX + localMaxX) / 2;
                localMinX = center - 0.5; localMaxX = center + 0.5;
            }
            if (localMaxY - localMinY < 1)
            {
                double center = (localMinY + localMaxY) / 2;
                localMinY = center - 0.5; localMaxY = center + 0.5;
            }
            transform.FeatureCorners = new[]
            {
                RotateFeatureCorner(localMinX, localMinY, cos, sin, scale),
                RotateFeatureCorner(localMaxX, localMinY, cos, sin, scale),
                RotateFeatureCorner(localMaxX, localMaxY, cos, sin, scale),
                RotateFeatureCorner(localMinX, localMaxY, cos, sin, scale)
            };
        }

        private static PointF RotateFeatureCorner(double x, double y, double cos, double sin, double scale)
        {
            return new PointF((float)((cos * x - sin * y) * scale), (float)((sin * x + cos * y) * scale));
        }

        /// <summary>특징 범위의 좌상·우상·우하·좌하 꼭짓점을 원본 영상 좌표로 반환합니다.</summary>
        private static PointF[] GetFeatureCorners(PyramidPose pose, PyramidTransform transform)
        {
            var corners = new PointF[transform.FeatureCorners.Length];
            for (int i = 0; i < corners.Length; i++)
                corners[i] = new PointF((float)(pose.X + transform.FeatureCorners[i].X), (float)(pose.Y + transform.FeatureCorners[i].Y));
            return corners;
        }
    }
}
