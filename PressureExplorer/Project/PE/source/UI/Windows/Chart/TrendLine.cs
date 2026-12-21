using System;
using System.Collections.Generic;
using System.ComponentModel;
using Steema.TeeChart.Drawing;

namespace RWeb6.UI.Windows.Chart
{
    /// <summary>
    /// Represents a regression line for a collection of points.
    /// </summary>
    public class TrendLine : ChartLine
    {
        #region This instance's states

        protected List<XYChartSeriesPoint> points = new List<XYChartSeriesPoint>();
        private double rSquared;

        #endregion

        #region Private variables

        private double pointsBoundaryTop;
        private double pointsBoundaryBottom;
        private bool checkBoundary = true;
        #endregion

        #region Constructor

        public TrendLine(XYChart chart, ICollection<XYChartSeriesPoint> points)
            : this(chart)
        {
            this.points = new List<XYChartSeriesPoint>(points);

            if (points.Count > 1)
            {
                DrawRegressionLine();
            }
        }

        protected TrendLine(XYChart chart)
            : base(chart)
        {
            lineTool = chart.GetChartLineTool();

            // by default, the trendline annotation shows the Gradient and rSquared
            LineDisplayAttributes = DisplayAttributes.ShowGradient | DisplayAttributes.ShowRSquared;
        }

        #endregion

        #region Accessors

        public bool CheckBoundary
        {
            get { return checkBoundary; }
            set { checkBoundary = value; }
        }

        internal double PointsBoundaryTop
        {
            get { return pointsBoundaryTop; }
        }

        internal double PointsBoundaryBottom
        {
            get { return pointsBoundaryBottom; }
        }

        public override PointDouble StartPos
        {
            get
            {
                return base.StartPos;
            }
            set
            {
                //constrain the startPos, the trendline can not become too short!!
                //value = checkPointOutsideBoundary(value);
                if (checkBoundary && value.Y > pointsBoundaryTop)
                    value.Y = pointsBoundaryTop;

                double? x = CalculateX(value.Y);
                if (x != null)
                {
                    PointDouble startPos = new PointDouble();
                    startPos.X = x.Value;
                    startPos.Y = value.Y;
                    base.StartPos = startPos;
                }
            }
        }

        public override PointDouble EndPos
        {
            get
            {
                return base.EndPos;
            }
            set
            {
                //constrain the EndPos
                //value = checkPointOutsideBoundary(value);
                if (checkBoundary && value.Y < pointsBoundaryBottom)
                    value.Y = pointsBoundaryBottom;

                double? x = CalculateX(value.Y);
                if (x != null)
                {
                    PointDouble endPos = new PointDouble();
                    endPos.X = x.Value;
                    endPos.Y = value.Y;
                    base.EndPos = endPos;
                }
            }
        }

        //private PointDouble checkPointOutsideBoundary(PointDouble p)
        //{
        //    if (p.Y > pointsBoundaryTop && p.Y < pointsBoundaryBottom)
        //    {
        //        if (p.Y > (pointsBoundaryTop + pointsBoundaryBottom) / 2)
        //            p.Y = pointsBoundaryBottom;
        //        else
        //            p.Y = pointsBoundaryTop;
        //    }

        //    return p;
        //}

        /// <summary>
        /// Indicator whether this trend line is being selected or not.
        /// </summary>
        public override bool Selected
        {
            get { return base.Selected; }
            set
            {
                if (base.Selected != value)
                {
                    base.Selected = value;

                    if (value)
                    {
                        if (visible)
                            Chart.SetSelectedComponents(points, System.ComponentModel.Design.SelectionTypes.Add);
                    }
                    else
                        Chart.SetSelectedComponents(points, System.ComponentModel.Design.SelectionTypes.Remove);
                }
            }
        }

        /// <summary>
        /// Points for this trend line.
        /// </summary>
        [Browsable(false)]
        public IList<XYChartSeriesPoint> Points
        {
            get { return points.AsReadOnly(); }
            //set { points = value; }
        }

        // add point to the trendline
        public virtual void AddPoint(XYChartSeriesPoint point)
        {
            if (!points.Contains(point))
            {
                points.Add(point);
                point.Disposed += point_Disposed;
                RecalculateRegression(false);
            }
        }

        //delete point from the trendline
        public virtual void DeletePoint(XYChartSeriesPoint point)
        {
            points.Remove(point);
            point.Disposed -= point_Disposed;
            if (points.Count < 2)
                Delete();
            else
                RecalculateRegression(false);
        }

        [Browsable(true)]
        public double RSquared
        {
            get
            {
                // return Math.Round(rSquared, 3);
                return rSquared;
            }
        }


        // the slope property is already exist in the base class
        //why override the base class slope property and provide the same
        // implementation??????
        ///// <summary>
        ///// Get the slope for this trend line.
        ///// </summary>
        //public double? Slope
        //{
        //    get
        //    {
        //        return slope;
        //    }
        //}

        [Browsable(true)]
        public int SelectedPoint
        {
            get { return points.Count; }
        }

        #endregion

        #region Public methods

        //TODO: FIX THIS!!!
        internal protected override void Delete()
        {
            Chart.SetSelectedComponents(points, System.ComponentModel.Design.SelectionTypes.Remove);

            base.Delete();
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Draw a regression line for selected points.
        /// </summary>
        protected void DrawRegressionLine()
        {
            RecalculateRegression(true);

            // label.SetCalloutAnchorPosition();
            label.SetTextDefaultPosition();
        }

        protected virtual void RecalculateRegression(bool resetLineLength)
        {
            // Trend line requires 2 points minimum (TODO: shouldn't we delete this line if collection of points reduced to 1?)
            if (points.Count < 2)
                return;

            // Calculate regression numbers
            PointDouble[] pd = createArrayOfSelectedPoints();

            // the slope of base class is  (X increment / Y increment) -_- ! ......
            // here is the real slope (Y increment / X increment)
            double realSlope = 0;
            double yIntercept = 0;

            CalculateRegressions(pd, ref realSlope, ref yIntercept, ref rSquared);

            //get boundary of this trendline (the rectangle region of points)
            double x1 = 0, x2 = 0, y1 = 0, y2 = 0;
            getPointsBoundary(ref x1, ref y1, ref x2, ref y2);

            // start to calculate the position of this line base on slope,yIntercept and the boundary
            PointDouble initialStartPos = new PointDouble();
            PointDouble initialEndPos = new PointDouble();

            //the equation of line is  X = realslope * y + yIntercept, so we have:
            initialStartPos.Y = y1;
            initialEndPos.Y = y2;

            if (!Double.IsNaN(realSlope) && !Double.IsNegativeInfinity(realSlope) && !Double.IsPositiveInfinity(realSlope))
            {
                initialStartPos.X = (realSlope * y1) + yIntercept;
                initialEndPos.X = (realSlope * y2) + yIntercept;
            }
            else
            {
                initialStartPos.X = x1;
                initialEndPos.X = x2;
            }

            // record the previous
            double startYCopy = StartPos.Y;
            double endYCopy = EndPos.Y;

            // don't set the StartPos of trendLine because the slope is a constant
            base.StartPos = initialStartPos;
            base.EndPos = initialEndPos;

            // for constrain the minimum length of this trendline
            pointsBoundaryTop = y1;
            pointsBoundaryBottom = y2;

            // extend the line 5 pixels
            const int EXTEND_SIZE = 5;
            double extendSizeValue = Chart.YAxis.CalcPosPoint(EXTEND_SIZE) - Chart.YAxis.CalcPosPoint(0);
            StartDepth -= extendSizeValue;
            EndDepth += extendSizeValue;

            //keep the length
            if (!resetLineLength)
            {
                if (startYCopy < StartDepth)
                    StartDepth = startYCopy;
                if (endYCopy > EndDepth)
                    EndDepth = endYCopy;
            }
        }

        private void getPointsBoundary(ref double x1, ref double y1, ref double x2, ref double y2)
        {
            for (int i = 0; i < points.Count; i++)
            {
                if (i == 0)
                {
                    // Initialization
                    x1 = x2 = points[i].X;
                    y1 = y2 = points[i].Y;
                }
                else
                {
                    // Compare X
                    if (points[i].X < x1)
                        x1 = points[i].X;
                    else if (points[i].X > x2)
                        x2 = points[i].X;

                    // Compare Y
                    if (points[i].Y < y1)
                        y1 = points[i].Y;
                    else if (points[i].Y > y2)
                        y2 = points[i].Y;
                }
            }
        }

        /// <summary>
        /// Create an array of points from selected points - useful for regression calculation.
        /// </summary>
        /// <returns></returns>
        private PointDouble[] createArrayOfSelectedPoints()
        {
            PointDouble[] pd = new PointDouble[points.Count];
            for (int i = 0; i < points.Count; i++)
            {
                pd[i].X = points[i].X;
                pd[i].Y = points[i].Y;
            }
            return pd;
        }

        /// <summary>
        /// Calculate slope, intercept with Y-Axis, and R-Squared for an array of points.
        /// </summary>
        /// <param name="points"></param>
        /// <param name="slope"></param>
        /// <param name="yIntercept"></param>
        /// <param name="rSquared"></param>
        /// <remarks>Calculate using reverse regression formula x = ay + b (Pressure = Slope * Depth + Intercept)</remarks>
        public static void CalculateRegressions(PointDouble[] points, ref double slope, ref double yIntercept, ref double rSquared)
        {
            double sumOfX = 0, sumOfY = 0, sumOfXSq = 0, sumOfYSq = 0;
            double sumCodeviates = 0;

            int pointCount = points.Length;
            for (int i = 0; i < pointCount; i++)
            {
                double x = Math.Round(points[i].X, 2);
                double y = Math.Round(points[i].Y, 2);
                sumCodeviates += (x * y);
                sumOfX += x;
                sumOfY += y;
                sumOfXSq = sumOfXSq + (x * x);
                sumOfYSq = sumOfYSq + (y * y);
            }

            // Slope
            double ssY = sumOfYSq - ((sumOfY * sumOfY) / pointCount);
            double RNumerator = (pointCount * sumCodeviates) - (sumOfX * sumOfY);
            double RDenom = (pointCount * sumOfXSq - (Math.Pow(sumOfX, 2))) * (pointCount * sumOfYSq - (Math.Pow(sumOfY, 2)));
            double sCo = sumCodeviates - ((sumOfX * sumOfY) / pointCount);

            slope = (sCo / ssY);

            // Intercept with Y-Axis
            double meanX = sumOfX / pointCount;
            double meanY = sumOfY / pointCount;
            yIntercept = meanX - (slope * meanY);

            // R-Squared
            double dblR = RNumerator / Math.Sqrt(RDenom);
            rSquared = Math.Pow(dblR, 2);
        }

        void point_Disposed(object sender, EventArgs e)
        {
            DeletePoint((XYChartSeriesPoint)sender);
        }

        #endregion

        #region IHasAnnotation override

        public override bool HasRSquared
        {
            get
            {
                return true;
            }
        }

        public override double GetRSquared()
        {
            return RSquared;
        }

        #endregion
    }
}
