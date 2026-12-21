using System.Drawing;

namespace RWeb6.FormationPressure.UI
{
    /// <summary>
    /// Utility class for SeriesPointIcon resources file
    /// </summary>
    /// <history>
    ///     Created 20 Feb 2008
    /// </history>
    internal static class SeriesPointIconUtil
    {
        internal static Image GetSeriesPointStyleIcon(Steema.TeeChart.Styles.PointerStyles shape, Color color)
        {
            Bitmap icon;

            switch (shape)
            {
                case Steema.TeeChart.Styles.PointerStyles.Circle:
                    icon = SeriesPointIcon.Circle;
                    break;
                case Steema.TeeChart.Styles.PointerStyles.Cross:
                    icon = SeriesPointIcon.Cross;
                    break;
                case Steema.TeeChart.Styles.PointerStyles.DiagCross:
                    icon = SeriesPointIcon.DiagonalCross;
                    break;
                case Steema.TeeChart.Styles.PointerStyles.Diamond:
                    icon = SeriesPointIcon.Diamond;
                    break;
                case Steema.TeeChart.Styles.PointerStyles.DownTriangle:
                    icon = SeriesPointIcon.DownTriangle;
                    break;
                case Steema.TeeChart.Styles.PointerStyles.LeftTriangle:
                    icon = SeriesPointIcon.LeftTriangle;
                    break;
                case Steema.TeeChart.Styles.PointerStyles.Nothing:
                    icon = SeriesPointIcon.Nothing;
                    break;
                case Steema.TeeChart.Styles.PointerStyles.PolishedSphere:
                    icon = SeriesPointIcon.PolishedSphere;
                    break;
                case Steema.TeeChart.Styles.PointerStyles.Rectangle:
                    icon = SeriesPointIcon.Square;
                    break;
                case Steema.TeeChart.Styles.PointerStyles.RightTriangle:
                    icon = SeriesPointIcon.RightTriangle;
                    break;
                case Steema.TeeChart.Styles.PointerStyles.SmallDot:
                    icon = SeriesPointIcon.SmallDot;
                    break;
                case Steema.TeeChart.Styles.PointerStyles.Sphere:
                    icon = SeriesPointIcon.Sphere;
                    break;
                case Steema.TeeChart.Styles.PointerStyles.Star:
                    icon = SeriesPointIcon.Star;
                    break;
                case Steema.TeeChart.Styles.PointerStyles.Triangle:
                    icon = SeriesPointIcon.Triangle;
                    break;
                default:
                    icon = SeriesPointIcon.Square;
                    break;
            }

            // replace the color
            for (int x = 0; x < icon.Width; x++)
            {
                for (int y = 0; y < icon.Height; y++)
                {
                    Color c = icon.GetPixel(x, y);
                    if (c.R != 255 && c.G != 255 && c.B != 255)
                        icon.SetPixel(x, y, color);
                }
            }

            return icon;
        }
    }
}