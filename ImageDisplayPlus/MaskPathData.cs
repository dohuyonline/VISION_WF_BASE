using System.Drawing;


namespace ImageDisplayPlus
{
    struct MaskPathData
    {
        public PointF[] points;
        // 이후 브러시 설정이 바뀌어도 저장된 경로의 색상과 굵기는 유지합니다.
        public Color color;
        public float width;
    };
}
