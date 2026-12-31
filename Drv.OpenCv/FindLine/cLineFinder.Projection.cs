using System;
using OpenCvSharp;

namespace Drv.OpenCv
{
    public sealed partial class cLineFinder
    {
        // OpenCV 4.10 CPU WarpAffine의 10비트 좌표/5비트 선형 보간 규칙에 맞춥니다.
        // 참고: https://github.com/opencv/opencv/blob/4.10.0/modules/imgproc/src/imgwarp.cpp
        // 보간 결과를 8비트로 반올림한 뒤 평균하여 기존 strip -> Reduce 순서를 유지합니다.
        private static unsafe bool TryProjectAxisAligned(Mat gray, double originX, double originY,
            double searchX, double searchY, double widthX, double widthY,
            int columns, int rows, CaliperWorker worker)
        {
            const double axisTolerance = 1e-12;
            bool verticalSearch = Math.Abs(searchX) < axisTolerance && Math.Abs(widthY) < axisTolerance
                && Math.Abs(searchY) > axisTolerance && Math.Abs(widthX) > axisTolerance;
            bool horizontalSearch = Math.Abs(searchY) < axisTolerance && Math.Abs(widthX) < axisTolerance
                && Math.Abs(searchX) > axisTolerance && Math.Abs(widthY) > axisTolerance;
            if (!verticalSearch && !horizontalSearch) return false;

            // 경계에 닿으면 기존 OpenCV 경계 처리로 돌아가며, 직접 읽기는 네 보간 픽셀이 모두 있는 경우만 합니다.
            if (!PrepareAxisCoordinates(verticalSearch ? originY : originX, verticalSearch ? searchY : searchX,
                    columns, verticalSearch ? gray.Height : gray.Width, true, worker.SearchCoordinates)
                || !PrepareAxisCoordinates(verticalSearch ? originX : originY, verticalSearch ? widthX : widthY,
                    rows, verticalSearch ? gray.Width : gray.Height, false, worker.WidthCoordinates)) return false;

            byte* source = (byte*)gray.Data;
            long stride = gray.Step();
            double[] profile = worker.Profile;
            int[] search = worker.SearchCoordinates, width = worker.WidthCoordinates;
            if (verticalSearch)
            {
                // 폭 방향을 안쪽 루프로 두어 원본의 가로 픽셀을 연속해서 읽습니다.
                for (int i = 0; i < columns; i++)
                {
                    int y = search[i] >> 5, fy = search[i] & 31;
                    byte* top = source + y * stride;
                    byte* bottom = top + stride;
                    int sum = 0;
                    for (int j = 0; j < rows; j++)
                    {
                        int x = width[j] >> 5, fx = width[j] & 31;
                        int a = top[x] * (32 - fx) + top[x + 1] * fx;
                        int b = bottom[x] * (32 - fx) + bottom[x + 1] * fx;
                        sum += (a * (32 - fy) + b * fy + 512) >> 10;
                    }
                    profile[i] = sum / (double)rows;
                }
            }
            else
            {
                Array.Clear(profile, 0, columns);
                // 가로 검색은 검색축을 안쪽 루프로 두어 같은 원본 행을 한 번에 처리합니다.
                for (int j = 0; j < rows; j++)
                {
                    int y = width[j] >> 5, fy = width[j] & 31;
                    byte* top = source + y * stride;
                    byte* bottom = top + stride;
                    for (int i = 0; i < columns; i++)
                    {
                        int x = search[i] >> 5, fx = search[i] & 31;
                        int a = top[x] * (32 - fx) + top[x + 1] * fx;
                        int b = bottom[x] * (32 - fx) + bottom[x + 1] * fx;
                        profile[i] += (a * (32 - fy) + b * fy + 512) >> 10;
                    }
                }
                for (int i = 0; i < columns; i++) profile[i] /= rows;
            }
            return true;
        }

        private static bool PrepareAxisCoordinates(double origin, double step, int count, int limit,
            bool searchAxis, int[] coordinates)
        {
            // 고정소수 좌표의 정수 범위와 원본 영상의 읽기 범위를 미리 제한합니다.
            if (!Finite(origin) || Math.Abs(origin) + Math.Abs(step) * (count - 1) >= 1048576) return false;
            int baseCoordinate = (int)Math.Round(origin * 1024, MidpointRounding.ToEven);
            for (int i = 0; i < count; i++)
            {
                int fixedCoordinate = searchAxis
                    ? baseCoordinate + (int)Math.Round(step * i * 1024, MidpointRounding.ToEven)
                    : (int)Math.Round((origin + step * i) * 1024, MidpointRounding.ToEven);
                int coordinate = (fixedCoordinate + 16) >> 5;
                int pixel = coordinate >> 5;
                if (pixel < 0 || pixel + 1 >= limit) return false;
                coordinates[i] = coordinate;
            }
            return true;
        }
    }
}
