using System;
using System.Drawing;
using Steema.TeeChart.Drawing;

namespace RWeb6.UI.Windows.Chart
{
    public static class XYChartUltility
    {
        public static void DrawLineSelectionMark(XYChart chart,Graphics3D g, Color c, PointDouble p, int markSize)
        {
            Point screenPoint = chart.GetScreenCoordinate(p);
            Rectangle r = new Rectangle(screenPoint.X - markSize, screenPoint.Y - markSize,
                markSize * 2, markSize * 2);
            g.Brush.Color = c;
            g.Pen.Color = c;
            //g.Rectangle(r);
            g.FillRectangle(new SolidBrush(c), r.X, r.Y, r.Width, r.Height);
        }
    }
}
