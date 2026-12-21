using System.Collections.Generic;
using RWeb6.UI.Windows.Chart;
using RWeb6.BO.FormationPressure.GraphView;

namespace RWeb6.FormationPressure.UI
{
    partial class PressureChart
    {
        public class PressureChartTextCollection : ChartTextCollection
        {
            public PressureChartTextCollection(PressureChart owner)
                : base(owner)
            { }

            public override ChartText Add(double x, double y)
            {

                Text t = Owner.View.AddText();
                if (Owner.potentialMode)
                {
                    double pressure = Owner.CalculatePressure(y, x);
                    t.PressureStart.SetValue(pressure);
                }
                else
                {
                    t.PressureStart.SetValue(x);
                }

                t.DepthStart.SetValue(y);

                return Add(t);
            }

            public PressureChartText Add(Text t)
            {
                PressureChartText pct = new PressureChartText(Owner, t);
                add(pct);
                return pct;
            }

            public PressureChartLabel AddChartLabel()
            {
                PressureChartLabel pcl = new PressureChartLabel(Owner);
                //add(pcl);

                return pcl;
            }

            public void Remove(PressureChartText ct)
            {
                base.Remove(ct);
            }

            public new PressureChart Owner
            {
                get
                {
                    return (PressureChart)base.Owner;
                }
            }
        }

        public class PressureChartLineCollection : XYChart.ChartLineCollection
        {
            public PressureChartLineCollection(PressureChart owner) : base(owner) { }

            public override ChartLine Add(Steema.TeeChart.Drawing.PointDouble startPos, Steema.TeeChart.Drawing.PointDouble endPos)
            {
                // Create a new gradient object
                Gradient g = Owner.view.AddGradient();

                // add a chartline if the initialStartPos and initialEndPos are provideed
                // Not trend line!!!
                g.IsRegression = false;

                g.DepthStart.SetValue(startPos.Y);
                g.DepthEnd.SetValue(endPos.Y);

                if (Owner.PotentialMode)
                {
                    g.PressureStart.SetValue(Owner.CalculatePressure(startPos.Y, startPos.X));
                    g.PressureEnd.SetValue(Owner.CalculatePressure(endPos.Y, endPos.X));
                }
                else
                {
                    g.PressureStart.SetValue(startPos.X);
                    g.PressureEnd.SetValue(endPos.X);
                }
                // ??? what is this?? why???
                g.CaptionOffsetX.SetValue(startPos.X - Owner.XAxis.Minimum);
                g.CaptionOffsetY.SetValue(endPos.Y - Owner.YAxis.Minimum);

                // Create line based on the gradient
                return Add(g);
            }

            public ChartLine Add(Gradient g)
            {
                if (g.IsRegression)
                {
                    PressureChartTrendLine tl = new PressureChartTrendLine(Owner, g);
                    add(tl);
                    return tl;
                }
                PressureChartLine cl = new PressureChartLine(Owner, g);
                add(cl);
                return cl;
            }

            private void cleanUpFromOutlierPoint(IList<XYChartSeriesPoint> gradientPoints)
            {
                //ARS-20130516
                //remove outlier point from gradientPoints, so there will be no N/A gradient in chart selector
                int i = 0;
                while(i < gradientPoints.Count)
                {
                    XYChartSeriesPoint p = gradientPoints[i] as XYChartSeriesPoint;
                    if (p.Key.StartsWith("O"))
                        gradientPoints.RemoveAt(i);
                    else
                        i++;
                }
            }

            public override TrendLine Add(IList<XYChartSeriesPoint> gradientPoints)
            {
                //    IList<XYChartSeriesPoint> points = GetSelectedPoints();
                cleanUpFromOutlierPoint(gradientPoints);

                if (gradientPoints.Count < 2)
                {
                    return null;
                }

                Gradient g = Owner.view.AddGradient();
                g.IsRegression = true;
                foreach (XYChartSeriesPoint p in gradientPoints)
                {
                    if (p is PressureChartPoint)
                    {
                        GradientPoint gp = g.AddGradientPoint();
                        gp.PointID = p.Key;
                        gp.Xcor.SetValue(p.X);
                        gp.Ycor.SetValue(p.Y);
                    }
                }

                return (TrendLine)Add(g);


                //    PressureChartTrendLine trend = AddTrendLine(g);
                //    return trend;
                //return base.Add(gradientPoints);
            }

            public new PressureChart Owner
            {
                get { return (PressureChart)base.Owner; }
            }
        }

        public class PressureChartHorizontalLineCollection : XYChart.HorizontalLineCollection
        {
            public PressureChartHorizontalLineCollection(PressureChart chart) : base(chart) { }


            public new PressureChart Owner
            {
                get { return base.Owner as PressureChart; }
            }

            public PressureChartHorizontalLine Add(Line BOHorizontalLine)
            {
                PressureChartHorizontalLine horizontalLine = new PressureChartHorizontalLine(Owner, BOHorizontalLine);
                return (PressureChartHorizontalLine)add(horizontalLine);
            }

            public override ChartHorizontalLine Add(double y, double x1, double x2)
            {
                Line l = Owner.View.AddLine();
                l.DepthStart.SetValue(y);
                l.PressureStart.SetValue(x1);
                l.PressureEnd.SetValue(x2);

                return Add(l);
            }

            public void Remove(PressureChartHorizontalLine item)
            {
                base.Remove(item);
                Owner.View.Lines.Remove(item.BOHorizontalLine);
            }
        }
    }
}