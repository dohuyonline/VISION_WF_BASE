using System.Drawing;
using D2D1 = SharpDX.Direct2D1;

namespace ImageDisplayPlus
{
    public interface IShape
    {

        #region # PROPERTIES #
        /// <summary>
        ///     도형의 핸들 수
        /// </summary>
        int HandleCount { get; }

        /// <summary>
        ///     별칭
        /// </summary>
        string Name { get; set; }



        /// <summary>
        ///     도형의 변. 윤곽선.
        /// </summary>
        //GraphicsPath BorderOrigin { get; set; }
        D2D1.Geometry BorderGeometry { get; set; }

        D2D1.WindowRenderTarget RenderTarget { get; set; }
        /// <summary>
        ///     선택되어있는 상황인지 확인
        /// </summary>
        bool IsSelected { get; set; }

        /// <summary>
        ///     보여지고 선택이 되는 상태이면 True
        /// </summary>
        bool IsVisible { get; set; }


        double Angle { get; set; }

        sPointD Center { get; set; }

        double Width { get; set; }

        double Height { get; set; }

        bool AvailableAngle { get; }

        bool AvailableCenter { get; }

        bool AvailableWidth { get; }

        bool AvailableHeight { get; }

        bool ViewCenterMark { get; set; }


        #endregion

        #region # PUBLIC METHODS #

        /// <summary>
        ///     도형의 최외곽 사각 영역을 반환
        /// </summary>
        /// <returns></returns>
        RectangleF GetBound();

        /// <summary>
        /// </summary>
        /// <param name="pGrp"></param>
        /// <param name="pPan"></param>
        /// <param name="pScale"></param>
        void Draw(Graphics pGrp, sPointD pPan, double pScale);
        void Draw(sPointD pPan, double pScale);
        /// <summary>
        ///     해당 포인트가 핸들 또는 도형에 포함되어 있는지 확인.
        ///     포함되어있으면 해당 핸들번호를 반환하고, 프레임에 포함되어 있으면 핸들 갯수를, 포함되어있지 않으면 -1을 반환.
        /// </summary>
        int Contains(Point pOint);

        /// <summary>
        ///     트래커의 마우스에의한 변형
        /// </summary>
        /// <param name="pLocation"></param>
        /// <param name="pDragpoint"></param>
        /// <param name="pPan"></param>
        /// <param name="pScale"></param>
        void Transform(Point pLocation, Point pDragpoint, sPointD pPan, double pScale);

        /// <summary>
        ///     Handle 생성
        /// </summary>
        void UpdateShape(sPointD pPan, double pScale);

        void UpdateShape();
        //PointF[] UpdateBorder();

        //double GetHandleAngle(int HandleIdx);

        #endregion
    }
}