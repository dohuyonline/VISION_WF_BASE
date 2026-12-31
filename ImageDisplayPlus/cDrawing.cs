using System;
using System.Drawing;
using System.Drawing.Drawing2D;


namespace ImageDisplayPlus
{
    public class cDrawing
    {

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------//

        public static void DrawRectangle(Graphics pG,Pen pPen, sPointD pCenter, SizeF pSize)
        {

            PointF pt = (pCenter - new sPointD(pSize.Width /2, pSize.Height /2)).ToPointF();
            
            pG.DrawRectangle(pPen,pt.X,pt.Y,pSize.Width,pSize.Height);
        }

        public static void DrawEllipse(Graphics pG, Pen pPen, sPointD pCenter, SizeF pSize)
        {
            PointF pt = (pCenter - new sPointD(pSize.Width / 2, pSize.Height / 2)).ToPointF();

            pG.DrawEllipse(pPen, pt.X, pt.Y, pSize.Width, pSize.Height);
        }

        public static void DrawAngle(Graphics pG, Color pColor, sPointD Vertext, sPointD pt1, sPointD pt2, float Radius, Font font)
        {
            double StartAngle = cCalculate.GetAngle(Vertext, pt1);

            double Angle = StartAngle - cCalculate.GetAngle(Vertext, pt2);

            if (Angle > 180) Angle -= 360;

            using (Pen p = new Pen(pColor))
            {

                p.EndCap = LineCap.Custom;
                p.StartCap = LineCap.Custom;
                p.CustomStartCap = new AdjustableArrowCap(5, 5);
                p.CustomEndCap = new AdjustableArrowCap(5, 5);

                pG.DrawArc(p, Convert.ToSingle(Vertext.X - Radius), Convert.ToSingle(Vertext.Y - Radius), Radius * 2, Radius * 2, Convert.ToSingle(StartAngle), Convert.ToSingle(-Angle));

                p.EndCap = LineCap.NoAnchor;
                p.StartCap = LineCap.NoAnchor;
                double a = cCalculate.GetAngle(Vertext, pt2);
                //double len = cCalculate.Ruler(Vertext, pt2) + 15;


                pG.DrawLine(p, cCalculate.Rotate(cCalculate.GetRadian(cCalculate.GetAngle(Vertext, pt2)), new sPointD(Vertext.X + Radius + 15, Vertext.Y), Vertext).ToPointF(), Vertext.ToPointF());


                pG.DrawLine(p, cCalculate.Rotate(cCalculate.GetRadian(StartAngle), new sPointD(Vertext.X + Radius + 15, Vertext.Y), Vertext).ToPointF(), Vertext.ToPointF());

            }

            PointF textPoint = cCalculate.Rotate(cCalculate.GetRadian(StartAngle + (-Angle / 2)), new sPointD(Vertext.X + Radius + 15, Vertext.Y), Vertext).ToPointF();
            using (SolidBrush sb = new SolidBrush(pColor))
            {
                string s = string.Format("{0} °", -Angle);
                if (Angle < 0) pG.DrawString(s, font, sb, textPoint);
                else
                {
                    pG.DrawString(s, font, sb, new PointF(textPoint.X - pG.MeasureString(s, font).Width, textPoint.Y));
                }

            }
        }

        public static void DrawRuler(Graphics pG, Color pColor, sPointD pt1, sPointD pt2, float Distance, bool TextIsOver, Font font)
        {
            double Angle = cCalculate.GetAngle(pt1, pt2);
            double Len = cCalculate.Ruler(pt1, pt2);

            PointF LinePt1 = cCalculate.Rotate(cCalculate.GetRadian(Angle + 90), new sPointD(pt1.X + Distance + 15, pt1.Y), pt1).ToPointF();
            PointF LinePt2 = cCalculate.Rotate(cCalculate.GetRadian(Angle + 90), new sPointD(pt2.X + Distance + 15, pt2.Y), pt2).ToPointF();


            using (Pen p = new Pen(pColor))
            {
                pG.DrawLine(p, pt1.ToPointF(), LinePt1);
                pG.DrawLine(p, pt2.ToPointF(), LinePt2);

                LinePt1 = cCalculate.Rotate(cCalculate.GetRadian(Angle + 90), new sPointD(pt1.X + Distance, pt1.Y), pt1).ToPointF();
                LinePt2 = cCalculate.Rotate(cCalculate.GetRadian(Angle + 90), new sPointD(pt2.X + Distance, pt2.Y), pt2).ToPointF();

                p.EndCap = LineCap.Custom;
                p.StartCap = LineCap.Custom;
                p.CustomStartCap = new AdjustableArrowCap(5, 5);
                p.CustomEndCap = new AdjustableArrowCap(5, 5);
                pG.DrawLine(p, LinePt1, LinePt2);
            }

            PointF textPoint = ((pt1 + pt2) / 2).ToPointF();

            using (SolidBrush sb = new SolidBrush(pColor))
            {
                string s = string.Format("{0}", Len);
                pG.DrawString(s, font, sb, textPoint);
            }
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------//

        #region # GraphicsPath DrawCrossLine #

        public static GraphicsPath DrawCrossLine(sPointD pCenter, double Angle, double pLen)
        {
            return DrawCrossLine(pCenter, Angle, pLen, pLen);
        }

        public static GraphicsPath DrawCrossLine(sPointD pCenter, double pLen)
        {
            return DrawCrossLine(pCenter, 0, pLen, pLen);
        }

        /// <summary>
        /// 십자가 그래픽 패스를 반환
        /// </summary>
        /// <param name="pCenter">중심점</param>
        /// <param name="Angle">각도</param>
        /// <param name="pHLen">가로 길이</param>
        /// <param name="pVLen">세로 길이</param>
        /// <returns></returns>
        public static GraphicsPath DrawCrossLine(sPointD pCenter, double Angle, double pHLen, double pVLen)
        {
            try
            {
                GraphicsPath CenterPath = new GraphicsPath();

                CenterPath.Reset();


                PointF pt1 = cCalculate.Rotate(cCalculate.GetRadian(Angle), new sPointD(pCenter.X, pCenter.Y + pVLen / 2), pCenter).ToPointF();
                PointF pt2 = cCalculate.Rotate(cCalculate.GetRadian(Angle), new sPointD(pCenter.X, pCenter.Y - pVLen / 2), pCenter).ToPointF();

                CenterPath.AddLine(pt1, pt2);
                CenterPath.CloseFigure();

                pt1 = cCalculate.Rotate(cCalculate.GetRadian(Angle), new sPointD(pCenter.X - pHLen / 2, pCenter.Y), pCenter).ToPointF();
                pt2 = cCalculate.Rotate(cCalculate.GetRadian(Angle), new sPointD(pCenter.X + pHLen / 2, pCenter.Y), pCenter).ToPointF();
                CenterPath.AddLine(pt1, pt2);
                return CenterPath;
                //   System.Diagnostics.Debug.WriteLine(GetCenterOfRectangle(DrawingCenter.GetBounds()));
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message + ex.StackTrace); return null; }
        } 
        #endregion

        public static GraphicsPath CreateRoundedRectanglePath(RectangleF rect, float cornerRadius)
        {
            GraphicsPath roundedRect = new GraphicsPath();
            roundedRect.AddArc(rect.X, rect.Y, cornerRadius * 2, cornerRadius * 2, 180, 90);
            roundedRect.AddLine(rect.X + cornerRadius, rect.Y, rect.Right - cornerRadius * 2, rect.Y);
            roundedRect.AddArc(rect.X + rect.Width - cornerRadius * 2, rect.Y, cornerRadius * 2, cornerRadius * 2, 270, 90);
            roundedRect.AddArc(rect.X + rect.Width - cornerRadius * 2, rect.Y + rect.Height - cornerRadius * 2, cornerRadius * 2, cornerRadius * 2, 0, 90);
            roundedRect.AddLine(rect.Right - cornerRadius * 2, rect.Bottom, rect.X + cornerRadius * 2, rect.Bottom);
            roundedRect.AddArc(rect.X, rect.Bottom - cornerRadius * 2, cornerRadius * 2, cornerRadius * 2, 90, 90);
            roundedRect.CloseFigure();
            return roundedRect;
        }
    }
}