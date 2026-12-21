using System;
using System.ComponentModel.Design;
using System.ComponentModel;
using Steema.TeeChart.Drawing;
using System.Drawing;
using System.Windows.Forms;

namespace RWeb6.UI.Windows.Chart
{
    //TODO: create a base owner class for ChartLine, TrendLine and HorizontalLine
    //TODO: lazy initialize the depth label, if the intersection never happen, do not create the depth label for performance reason

    /// <summary>
    /// the posible intersection point of two lines
    /// </summary>
    public class LineIntersectPoint : IXYChartComponent, IHasAnnotation, IDisposable
    {
        private ChartLine line1;
        private ChartLine line2;
        private XYChart chart;
        private bool selected;
        private double left;
        private double top;
        private bool visible = true;
        private bool showDepthLabel = false;
        private bool intersected;

        // TODO: make this configuable by the user ???
        const int INTERSECT_POINT_RADIUS = 3;
        public static readonly Color INTERSECT_POINT_COLOR = Color.Red;
        public static readonly Color INTERSECT_DEPTHLABEL_BACKCOLOR = Color.LightGreen;
        public static readonly Color INTERSECT_DEPTHLABEL_FORECOLOR = Color.Black;

        const int DEFAULT_DEPTHLABEL_OFFSET = 30;
        const string DEPTH_TEXT_FORMAT = "0.0";

        protected Pen drawingPen;

        private ChartLineText depthLabel;

        /// <summary>
        /// Create an intersect point of two owner segment
        /// </summary>
        /// <param name="chart">the xyChart where the intersect point is drawn</param>
        /// <param name="line1">one of the lines</param>
        /// <param name="line2">the other owner segment</param>
        internal LineIntersectPoint(XYChart chart, ChartLine line1, ChartLine line2)
        {
            this.line1 = line1;
            this.line2 = line2;
            this.chart = chart;
            //depthLabel = chart.ChartTexts.AddChartLineText(
            initializePen();

            //initialize depth label
            depthLabel = chart.ChartTexts.AddChartLineText(this);
            calculatePosition();
            depthLabel.Left = this.left + chart.XAxis.CalcPosPoint(DEFAULT_DEPTHLABEL_OFFSET) - chart.XAxis.CalcPosPoint(0);
            depthLabel.Top = this.top - chart.YAxis.CalcPosPoint(40) + chart.YAxis.CalcPosPoint(0);

            depthLabel.BorderVisible = false;
            depthLabel.BackColor = INTERSECT_DEPTHLABEL_BACKCOLOR;
            depthLabel.Font.Color = INTERSECT_DEPTHLABEL_FORECOLOR;
            depthLabel.Font.Bold = true;
            depthLabel.Callout.ArrowHeadSize = 3;

            labelFont = new XYChartFont(depthLabel.Font);   //ARS-20120801

            //setDepthLabelVisiblity();
            registerEvents();
        }

        #region font implementation //ARS-20120801

        XYChartFont labelFont;
        public XYChartFont Font
        {
            get
            {
                return labelFont;
            }
            set
            {
                this.depthLabel.Font.Bold = value.FontBold;
                this.depthLabel.Font.Italic = value.FontItalic;
                this.depthLabel.Font.Name = value.FontName;
                this.depthLabel.Font.Size = (int)value.FontSize;
                this.depthLabel.Font.Strikeout = value.FontStrikethru;
                this.depthLabel.Font.Underline = value.FontUnderline;
                //OnPropertyChanged("Font");
            }
        }

        public Color BackColor
        {
            get
            {
                return this.depthLabel.BackColor;

            }
            set
            {
                this.depthLabel.BackColor = value;
                //OnPropertyChanged("BackColor");
            }
        }

        #endregion

        #region properties

        /// <summary>
        /// Gets one of the two lines of this intersection
        /// </summary>
        public ChartLine Line2
        {
            get { return line2; }
        }

        /// <summary>
        /// Gets one of the two lines of this intersection
        /// </summary>
        public ChartLine Line1
        {
            get { return line1; }
        }


        public bool Visible
        {
            get { return visible; }
            set
            {
                if (value != visible)
                {
                    visible = value;
                    //if (visible)
                    //    calculatePosition();
                    setDepthLabelVisiblity();
                }
            }
        }

        /// <summary>
        /// Get or Sets the value to indicate whether the depth label is shown
        /// </summary>
        [DisplayName("Show Depth Label")]
        public bool ShowDepthLabel
        {
            get { return showDepthLabel; }
            set
            {
                showDepthLabel = value;
                setDepthLabelVisiblity();
            }
        }

        [Browsable(false)]
        public bool Intersected
        {
            get { return intersected; }
            private set
            {

                if (intersected != value)
                {
                    intersected = value;
                    setDepthLabelVisiblity();
                }
            }
        }

        #endregion

        #region public methods

        /// <summary>
        /// check if the line is
        /// </summary>
        /// <param name="line"></param>
        /// <returns></returns>
        public bool IsOnLine(ChartLine line)
        {
            return line1 == line || line2 == line;
        }

        #endregion

        #region XYChart, ChartLine  event handlers

        private void chart_AfterDraw(object sender, Steema.TeeChart.Drawing.Graphics3D g)
        {
            if (intersected && visible)
            {
                int leftScreenPos = chart.XAxis.CalcXPosValue(left);
                int topScreenPos = chart.YAxis.CalcYPosValue(top);

                Rectangle rect = new Rectangle(leftScreenPos - INTERSECT_POINT_RADIUS, topScreenPos - INTERSECT_POINT_RADIUS,
                    INTERSECT_POINT_RADIUS * 2, INTERSECT_POINT_RADIUS * 2);

                g.DrawArc(drawingPen, rect, 0, 360);
            }
        }


        private void line_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            //if (!visible)
            //    return;

            if (e.PropertyName == "StartPos" || e.PropertyName == "EndPos")
            {
                calculatePosition();
            }
        }

        /// <summary>
        /// recalculate the position of the intersection, and reset the annotations callout position
        /// </summary>
        private void calculatePosition()
        {
            PointDouble p = line1.GetInterceptPoint(line2);
            if (p.IsEmpty)
                Intersected = false;
            else
            {
                Intersected = true;
                this.left = p.X;
                this.top = p.Y;
                depthLabel.Text = top.ToString(DEPTH_TEXT_FORMAT) + " " + chart.YAxis.Unit;
                depthLabel.moveAnchorPoint(GetAnnotationAnchorPos());
            }
        }

        #endregion

        #region IXYChartComponent Members

        [Browsable(false)]
        public string DisplayName
        {
            get { return "intercept point"; }
        }

        [Browsable(false)]
        public bool Selectable
        {
            get { return true; }
        }

        [Browsable(false)]
        public bool Selected
        {
            get
            {
                return selected;
            }
            set
            {
                if (selected != value)
                {
                    selected = value;
                    if (selected)
                        chart.SetSelectedComponents(new IXYChartComponent[] { depthLabel }, SelectionTypes.Add);
                    else
                        chart.SetSelectedComponents(new IXYChartComponent[] { depthLabel }, SelectionTypes.Remove);
                }
            }
        }

        public Infragistics.Win.UltraWinToolbars.ToolBase[] GetContextMenuItems()
        {
            //remark: add context menu here..
            return new Infragistics.Win.UltraWinToolbars.ToolBase[0];
        }

        [Browsable(false)]
        public XYChart Chart
        {
            get { return chart; }
        }

        [Browsable(false)]
        public bool Draggable
        {
            get { return false; }
        }

        [Browsable(false)]
        public double Left
        {
            get { return left; }
            set
            {
                // Do nothing, the position of the LineInterceptPoint is determine by it's two lines..
                //left = value;
            }
        }

        [Browsable(false)]
        public double Top
        {
            get { return top; }
            set
            {
                // Do nothing, the position of the LineInterceptPoint is determine by it's two lines..
                // top = value;
            }
        }

        public DialogResult ShowPropertiesDialog()
        {
            return DialogResult.None;
        }

        #endregion

        #region IHasAnnotation Members

        public Steema.TeeChart.Drawing.PointDouble GetAnnotationAnchorPos()
        {
            return new Steema.TeeChart.Drawing.PointDouble(this.left, this.top);
        }

        public Steema.TeeChart.Drawing.PointDouble GetAnnotationPos()
        {
            return new Steema.TeeChart.Drawing.PointDouble(depthLabel.Left, depthLabel.Top);
        }

        #endregion

        #region private methods
        private void initializePen()
        {
            drawingPen = new Pen(INTERSECT_POINT_COLOR, 1F);

        }
        private void registerEvents()
        {
            chart.AfterDraw += new Steema.TeeChart.PaintChartEventHandler(chart_AfterDraw);
            line1.PropertyChanged += new System.ComponentModel.PropertyChangedEventHandler(line_PropertyChanged);
            line2.PropertyChanged += new System.ComponentModel.PropertyChangedEventHandler(line_PropertyChanged);
        }

        private void unregisterEvents()
        {
            chart.AfterDraw -= new Steema.TeeChart.PaintChartEventHandler(chart_AfterDraw);
            line1.PropertyChanged -= new System.ComponentModel.PropertyChangedEventHandler(line_PropertyChanged);
            line2.PropertyChanged -= new System.ComponentModel.PropertyChangedEventHandler(line_PropertyChanged);
        }

        private void setDepthLabelVisiblity()
        {
            if (intersected && visible && showDepthLabel)
                depthLabel.Visible = true;
            else
                depthLabel.Visible = false;
        }

        #endregion

        #region overriden methods

        public override string ToString()
        {
            return string.Format("Intersection of \"{0}\" and \"{1}\"", line1.ToString(), line2.ToString());
        }

        #region equality operator override

        public override bool Equals(object obj)
        {
            return this == obj as LineIntersectPoint;
        }

        public static bool operator ==(LineIntersectPoint operandLeft, LineIntersectPoint operandRight)
        {
            if (object.ReferenceEquals(operandLeft, null) && object.ReferenceEquals(operandRight, null))
                return true;
            else if (object.ReferenceEquals(operandLeft, null) || object.ReferenceEquals(operandRight, null))
                return false;
            else
            {
                if (operandLeft.line1 == operandRight.line1 && operandLeft.line2 == operandRight.line2)
                    return true;

                if (operandLeft.line1 == operandRight.line2 && operandLeft.line2 == operandRight.line1)
                    return true;

                return false;
            }
        }

        public static bool operator !=(LineIntersectPoint operandLeft, LineIntersectPoint operandRight)
        {
            return !(operandLeft == operandRight);
        }

        public override int GetHashCode()
        {
            return line1.GetHashCode() * line2.GetHashCode();
        }
        #endregion

        #endregion

        #region IDisposable Members

        private bool isDisposed;
        [Browsable(false)]
        public bool IsDisposed
        {
            get { return isDisposed; }
        }

        public void Dispose()
        {
            chart.ChartTexts.Remove(depthLabel);

            unregisterEvents();
            isDisposed = true;
        }

        #endregion

        #region destructor

        ~LineIntersectPoint()
        {
            if (drawingPen != null)
                drawingPen.Dispose();
        }

        #endregion

        #region propertys for property editor display only

        public double Depth
        {
            get { return top; }
        }

        public double Pressure
        {
            get { return left; }
        }

        #endregion
    }
}
