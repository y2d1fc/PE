using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using RWeb6.BO.LogData;
using Steema.TeeChart.Styles;
using Steema.TeeChart.Drawing;
using Steema.TeeChart;
using RWeb6.UI.Windows.ChartWorkspace;
using RWeb6.UI.Windows.Chart;
using Steema.TeeChart.Tools;
using RWeb6.UI.Windows.Chart.ChartTools;
using RWeb6.FormationPressure.UI;


namespace RWeb6.UI.Windows.LogDataControlLib
{
    public partial class LogCurveChart : UserControl, RWeb6.UI.Windows.ChartWorkspace.IChart, INotifyPropertyChanged 
    {
        private Curve[] curves;
        private readonly List<CurveType> curveTypes = new List<CurveType>();
        private readonly SteemaAxisWapper yAxis;
        public delegate void LasDroppedEventHandler(string lasFilePath);
        public event LasDroppedEventHandler LasFileDropped;
        private readonly BindingList<AxisTickMark> tickMarks;
        private Axis gridAxis;
        private List<double> depthTicks = new List<double>();

        private Annotation chartLegend;
        //private ChartToolBase currentTool;


        public Annotation Legend
        {
            get { return chartLegend; }
            set { chartLegend = value; }
        }

        //private Legend chartLegend1;

        //public Legend Legend1
        //{
        //    get { return chartLegend1; }
        //    set { chartLegend1 = value; }
        //}

        #region Constructor

        public LogCurveChart()
        {
            InitializeComponent();
            yAxis = new SteemaAxisWapper(tChart1.Axes.Left);
            yAxis.BindingContext = BindingContext;
            ChartFormat = new Format();
            tickMarks = new BindingList<AxisTickMark>();
            
            //tChart1.MouseDown +=new MouseEventHandler(tChart1_MouseDown); 
            //tChart1.MouseMove +=new MouseEventHandler(tChart1_MouseMove); 
            //tChart1.MouseUp +=new MouseEventHandler(tChart1_MouseUp);

            
            //ChartToolFactory toolFactory;
            //toolFactory = new ChartToolFactory(this);
            //currentTool = toolFactory.GetTool("HORIZONTALLINE"); 
            
            }

        #endregion

        #region properties

        public TChart Chart
        {
            get { return tChart1; }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public Curve[] Curves
        {
            get { return curves; }
            set
            {
                curves = value;
                sortCurves();
                ReloadCurve();
            }
        }

        internal protected BindingList<AxisTickMark> TickMarks
        {
            get { return tickMarks; }
        }


        #endregion

        #region public methods


        public void SetDepthTicks(List<double> depthTicks)
        {
            this.depthTicks = depthTicks;
            Invalidate(true);
        }

        #endregion

        #region private && protected methods

        public void ReloadCurve()
        {
            // clean the chart first
            tChart1.Series.RemoveAllSeries();
            tChart1.Series.Clear();
            tChart1.Axes.Custom.Clear();
            curveTypes.Clear();
            
            tChart1.Refresh();
            //================================================================================================
            //remove all annotation Legend
            //YFC 20140308
            //================================================================================================
            int intCount;
            int intIndex;
            intCount = tChart1.Tools.Count;
            intIndex = 0;

            for (int i = 0; i < intCount; i++)
            {
                string Desc;
                Desc = tChart1.Tools[intIndex].Description;
                if (Desc == "Annotation")
                    tChart1.Tools.Remove(tChart1.Tools[intIndex] as Steema.TeeChart.Tools.Annotation);
                else
                    intIndex += 1;
            }
            //================================================================================================

            string[] sUnitArray = new string[curves.Length];
            string sUnit;

            Guid CurveId = new Guid("00000000-0000-0000-0000-000000000000");
            int q = 0;
            for (int i = 0; i < curves.Length; i++)
            {


                Curve cv = curves[i];
                Series fastLine = tChart1.Series[getCurveIndex(cv)];

                //YFC 20140309
                //Get Unit Name in Curve 
                if (CurveId != cv.CurveID)
                {
                    CurveId = cv.CurveID;
                    sUnit = string.Empty;
                    if (cv.Unit != null)
                        sUnit = "(" + cv.Unit.UnitName + ")";
                    sUnitArray[q] = sUnit;
                    q = q + 1;
                }
                
                fastLine.Title = cv.Name;

                //Update YFC 20151021
                if (cv.CurveDepthData == null)
                {
                    double topDepth = cv.TopDepth.GetValue().Value + cv.DepthOffset.GetValue().Value;
                    double interval = cv.SampleInterval.GetValue().Value;

                    fastLine.BeginUpdate();
                    for (int j = 0; j < cv.CurveData.Length; j++)
                    {
                        // skip bad sample data
                        if (cv.CurveData[j].Equals(cv.NullValue))
                            continue;

                        double depth = topDepth + interval * j;
                        fastLine.Add(cv.CurveData[j], depth);
                    }
                    fastLine.EndUpdate();
                }
                else
                {
                    fastLine.BeginUpdate();
                    for (int j = 0; j < cv.CurveData.Length; j++)
                    {
                        if (cv.CurveData[j].Equals(cv.NullValue))
                            continue;

                        if (cv.CurveDepthData[j].Equals(cv.NullValue))
                            continue;

                        //RWeb6.FW.Units.QtyTVDepth depth = new RWeb6.FW.Units.QtyTVDepth();
                        //depth.Unit = cv.TopDepth.Unit; // .TopDepth.Unit;
                        //depth.SetValue(cv.CurveDepthData[j]);

                        fastLine.Add(cv.CurveData[j], cv.CurveDepthData[j]); //  cv.CurveDepthData[j]);  
                    }
                    fastLine.EndUpdate();
                }
                
            }

            ApplyFormat(sUnitArray);

            tChart1.Refresh();
        }


        public void ReloadCurve(List<Curve> curve)
        {
            for (int i = 0; i < curves.Length; i++)
            {
                foreach (Curve cv in curve)
                {
                    if (cv.ID == curves[i].ID)
                    {
                        curves[i] = cv;
                    }
                }
            }
        }

        public void ReloadCurveMergeSplit(List<Curve> curve)
        {
            for (int i = 0; i < curves.Length; i++ )
            {
                bool isCurveExist = false;
                for (int j = 0; j < curve.Count; j++)
                {
                    Curve cv = curve[j];
                    if (cv.ID != curves[i].ID) continue;
                    curve.RemoveAt(j);
                    isCurveExist = true;
                    break;
                }

                if (isCurveExist) continue;
                curve.Add(curves[i]);
            }
            curves = curve.ToArray();
            sortCurves();
        }

        private int getCurveIndex(Curve cv)
        {
            int index;

            // if it'is the first curve of it's type, create fastline and axis for the type of curves
            if (!curveTypes.Contains(cv.Type))
            {
                if (curveTypes.Count >= 3)
                    throw new Exception(string.Format("maximum {0} curves can be displayed", 3));

                curveTypes.Add(cv.Type);
                index = curveTypes.IndexOf(cv.Type);

                Axis bottomAxis;
                if (index == 0)
                    bottomAxis = tChart1.Axes.Bottom;
                else
                {
                    // custom axis
                    bottomAxis = new Axis(tChart1.Chart);
                    tChart1.Axes.Custom.Add(bottomAxis);
                }

                bottomAxis.GetAxisDrawLabel += Bottom_GetAxisDrawLabel;

                //ARS-20130529
                bottomAxis.Logarithmic = this.Logarithmic;
                //bottomAxis.LogarithmicBase = 10;

                
                if (chartFormat.GetCurveFormatByName(cv.Name) != null)  //AS-20130815
                {
                    bottomAxis.LogarithmicBase = chartFormat.GetCurveFormatByName(cv.Name).LogarithmicBase;
                }
                else
                {
                    bottomAxis.LogarithmicBase = 10;
                }
                //end of ARS-20130529

                //bottomAxis.Title.Left = 2;

                bottomAxis.Automatic = false;
                bottomAxis.Horizontal = true;
                bottomAxis.RelativePosition = -5.2 * index;
                bottomAxis.Title.Text = cv.Unit == null ? cv.Name : string.Format("{0} ({1})", cv.Name, cv.Unit);

                //double titleLeft = bottomAxis.Title.Left;

                bottomAxis.Title.Font.Color = tChart1.BackColor;//Hide the title

                bottomAxis.Grid.Visible = false;
                bottomAxis.Labels.RoundFirstLabel = false;

                //fast line
                FastLine fastLine = new FastLine(tChart1.Chart);
                fastLine.Title = cv.Name;
                // change the behavior of fastline, by default it joints the point by the order of X values
                fastLine.XValues.Order = ValueListOrder.None;
                fastLine.YValues.Order = ValueListOrder.None;
                fastLine.DrawAllPoints = true;  //false;    //ARS-20130515
                fastLine.HorizAxis = HorizontalAxis.Custom;
                fastLine.CustomHorizAxis = bottomAxis;
                tChart1.Series.Add(fastLine);

                if (chartFormat.GetCurveFormatByName(cv.Name) == null)
                {
                    CurveFormat cf = chartFormat.AddNewCurveFormat(cv.Name, cv.CurveID);
                    cf.XAxisUnit = cv.Unit;

                    //YFC 20140308, Update curve colour dengan curve format color
                    cv.CurveColor = cf.CurveColor;
                }

                //if (chartFormat.GetCurveFormatByID(cv.CurveID) == null)
                //{
                //    CurveFormat cf = chartFormat.AddNewCurveFormat(cv.Name, cv.CurveID);
                //    cf.XAxisUnit = cv.Unit;
                //}

            }
            else
            {
                index = curveTypes.IndexOf(cv.Type);

            }

            //YFC 20140308, Update curve color dengan curve color format
            cv.CurveColor = chartFormat.CurveFormats[index].CurveColor;
            

            return index;
        }

        private static void setCurveColor(Series curve, Color color)
        {
            curve.Color = color;
            curve.GetHorizAxis.AxisPen.Color = color;
            curve.GetHorizAxis.Ticks.Color = color;
            curve.GetHorizAxis.Labels.Brush.Color = color;
            curve.GetHorizAxis.Labels.Pen.Color = color;
            curve.GetHorizAxis.Labels.Font.Color = color;
            curve.GetHorizAxis.Labels.Color = color;
            curve.GetHorizAxis.Title.Color = color;
            curve.GetHorizAxis.Title.Pen.Color = color;
            curve.GetHorizAxis.Title.Brush.Color = color;

        }

        private void sortCurves()
        {
            for (int i = 0; i < curves.Length; i++)
            {
                for (int j = i+1; j < curves.Length; j++)
                {
                    if (curves[i].Type == curves[j].Type &&
                        curves[i].TopDepth.GetValue().Value > curves[j].TopDepth.GetValue().Value)
                    {
                        Curve temp = curves[j];
                        curves[j] = curves[i];
                        curves[i] = temp;
                    }
                }
            }
        }
        #endregion

        #region about format

        private Format chartFormat;
        public Format ChartFormat
        {
            get { return chartFormat; }
            set
            {
                if (chartFormat != null)
                {
                    chartFormat.CurveFormats.ListChanged -= CurveFormats_ListChanged;
                    chartFormat.PropertyChanged -= chartFormat_PropertyChanged;
                    chartFormat.PresssureIndicator.PropertyChanged -= chartFormat_PropertyChanged;
                }

                chartFormat = value;
                chartFormat.CurveFormats.ListChanged += CurveFormats_ListChanged;
                chartFormat.PropertyChanged += chartFormat_PropertyChanged;
                chartFormat.PresssureIndicator.PropertyChanged += chartFormat_PropertyChanged;
                ApplyFormat();
            }

        }

        private void chartFormat_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            //AS-20130815
            if (e.PropertyName == "Logarithmic")
            {
                ReloadCurve();
                OnPropertyChanged(e.PropertyName);  //to raise event to CurveChart
            }

            ApplyFormat();
        }

        private void CurveFormats_ListChanged(object sender, ListChangedEventArgs e)
        {

            if (!isIgnoreCurveChanges) //ARS-20130709
                ApplyFormat();
        }


        private bool isIgnoreCurveChanges = false;

        private void applyFormatLogarithmic()
        {
            //ARS-20130529  'applyFormatLogarithmic
            //double xMin = 0;
            //double xMax = 0;

            foreach (Series curve in tChart1.Series)
            {
                CurveFormat curveFormat = chartFormat.GetCurveFormatByName(curve.Title);
                // jump to the next loop if the format for this curve is not defined
                if (curveFormat == null)
                    continue;

                //ARS-20130709 trying to change CurveMode, but this line causing stack overflow
                //isIgnoreCurveChanges = true;
                //curveFormat.CurveMode = CurveModeEnum.Log;
                //isIgnoreCurveChanges = false;

                curve.GetHorizAxis.Minimum = curveFormat.XMin == null ? curve.XValues.Minimum : curveFormat.XMin.Value;
                curve.GetHorizAxis.Maximum = curveFormat.XMax == null ? curve.XValues.Maximum : curveFormat.XMax.Value;

                ////test: set min and max value like mobility (0, 10, 100, 1000, 1000, ...)
                double minMobility = curve.GetHorizAxis.Minimum;
                double maxMobility = curve.GetHorizAxis.Maximum;
                int minX = (int)Math.Pow(10, Math.Floor(Math.Log10(minMobility)));
                int maxX = (int)Math.Pow(10, Math.Ceiling(Math.Log10(maxMobility)));

                curve.GetHorizAxis.Minimum = minX;
                curve.GetHorizAxis.Maximum = maxX;

                double range = Math.Abs(curve.GetHorizAxis.Maximum - curve.GetHorizAxis.Minimum);
                curve.GetHorizAxis.Increment = 0; // Math.Abs(range / curveFormat.AxisDivision);
                curve.GetHorizAxis.MinorTickCount = (int)curveFormat.AxisDivision - 1;  //AS-20130815

                curve.GetHorizAxis.AutomaticMinimum = (curveFormat.XMin == null);
                curve.GetHorizAxis.AutomaticMaximum = (curveFormat.XMax == null);

                curve.GetHorizAxis.Grid.Visible = true;
                curve.GetHorizAxis.MinorGrid.Visible = true;

                curve.GetHorizAxis.Grid.Color = chartFormat.VerticalGridLineColor;
                curve.GetHorizAxis.Grid.Style = chartFormat.VerticalGridLineStyle;

                curve.GetHorizAxis.MinorGrid.Color = chartFormat.VerticalGridLineColor;
                curve.GetHorizAxis.MinorGrid.Style = chartFormat.VerticalGridLineStyle;

                curve.GetHorizAxis.Inverted = curveFormat.Inversed;
                ((FastLine)curve).LinePen.Style = curveFormat.CurveLineStyle;

                ////((FastLine)curve).ShowInLegend = true;  //ARS-20130617

                setCurveColor(curve, curveFormat.CurveColor);

                //xMin = curve.XValues.Minimum;
                //xMax = curve.XValues.Maximum;
            }

            tChart1.BackColor = chartFormat.BackgroundColor;
            if (chartFormat.VerticalGridLines > 0)
            {
                if (gridAxis == null || tChart1.Axes.Custom.IndexOf(gridAxis) < 0)
                {
                    //gridAxis.SetMinMax(xMin, xMax);

                    gridAxis = new Axis(tChart1.Chart);
                    gridAxis.Title.Text = "Grid Axis";
                    gridAxis.Ticks.Visible = false;
                    gridAxis.MinorTicks.Visible = true;
                    tChart1.Axes.Custom.Add(gridAxis);
                }

                gridAxis.Visible = false;   //<--

                gridAxis.AxisPen.Width = 1;
                gridAxis.AxisPen.Transparency = 100;
                gridAxis.Automatic = false;
                gridAxis.Horizontal = true;
                gridAxis.Grid.Color = chartFormat.VerticalGridLineColor;
                gridAxis.Grid.Style = chartFormat.VerticalGridLineStyle;
                gridAxis.OtherSide = true;
                gridAxis.Labels.Style = AxisLabelStyle.Value;

            }
            else if (gridAxis != null)
                gridAxis.Visible = false;

            tChart1.Chart.Invalidate();
        }

        //YFC 20140308
        //Add Function To Add Legend and Update Color Legend
        void ApplyLegend(int intSpace, Color curveColor, string title)
        {
            this.Legend = null;
            this.Legend = new Annotation(tChart1.Chart);
            this.Legend.Shape.Text = title + "\r\n";
            this.Legend.Left = 60 + intSpace;
            this.Legend.Top = 10;
            this.Legend.Shape.Shadow.Visible = false;
            this.Legend.Shape.Font.Color = curveColor;
            this.Legend.Shape.Transparency = 0;
            this.Legend.Shape.Transparent = true;
            this.Legend.Shape.Font.Bold = true;
        }

        //=======================================================
        //YFC 20140309
        //Add ApplyFormat Send Unit For Legend Text
        //=======================================================
        protected virtual void ApplyFormat(string[] sUnitArray)
        {
            if (this.Logarithmic)
            {
                applyFormatLogarithmic();
                return;
            }

            int intSpace;
            intSpace = 1;

            int intUnitArray;
            intUnitArray = 0;

            foreach (Series curve in tChart1.Series )
            {
                
                
                CurveFormat curveFormat = chartFormat.GetCurveFormatByName(curve.Title);
                // jump to the next loop if the format for this curve is not defined
                if (curveFormat == null)
                    continue;

                curve.GetHorizAxis.Maximum = curveFormat.XMax == null ? curve.XValues.Maximum : curveFormat.XMax.Value;
                curve.GetHorizAxis.Minimum = curveFormat.XMin == null ? curve.XValues.Minimum : curveFormat.XMin.Value;

                double range = Math.Abs(curve.GetHorizAxis.Maximum - curve.GetHorizAxis.Minimum);
                curve.GetHorizAxis.Increment = Math.Abs(range / curveFormat.AxisDivision);

                //to set grid appearance for linear scale chart
                curve.GetHorizAxis.Grid.Visible = false;
                curve.GetHorizAxis.MinorGrid.Visible = false; 

                curve.GetHorizAxis.Inverted = curveFormat.Inversed;
                ((FastLine)curve).LinePen.Style = curveFormat.CurveLineStyle;

                setCurveColor(curve, curveFormat.CurveColor);

                 
                //YFC 20140308
                ApplyLegend(intSpace, curveFormat.CurveColor, curve.Title + sUnitArray[intUnitArray]);
                intUnitArray = intUnitArray + 1; 
                intSpace = intSpace + 60;
            }
            

            tChart1.BackColor = chartFormat.BackgroundColor;
            if (chartFormat.VerticalGridLines > 0)
            {
                if (gridAxis == null || tChart1.Axes.Custom.IndexOf(gridAxis) < 0)
                {
                    gridAxis = new Axis(tChart1.Chart);
                    gridAxis.Title.Text = "Grid Axis";
                    gridAxis.Ticks.Visible = false;
                    gridAxis.MinorTicks.Visible = false;
                    tChart1.Axes.Custom.Add(gridAxis);
                }
                gridAxis.Visible = true;
                gridAxis.AxisPen.Width = 1;
                gridAxis.AxisPen.Transparency = 100;
                gridAxis.Automatic = false;
                gridAxis.Horizontal = true;
                gridAxis.Minimum = 0;
                gridAxis.Maximum = chartFormat.VerticalGridLines + 1;
                gridAxis.Increment = 1;
                gridAxis.Grid.Color = chartFormat.VerticalGridLineColor;
                gridAxis.Grid.Style = chartFormat.VerticalGridLineStyle;
                gridAxis.OtherSide = true;
                gridAxis.Labels.Style = AxisLabelStyle.Value;
                gridAxis.Grid.Visible = true;

            }
            else if (gridAxis != null)
                gridAxis.Visible = false;

            tChart1.Chart.Invalidate();
        }
        //=======================================================

        protected virtual void ApplyFormat()
        {
            if (this.Logarithmic)
            {
                applyFormatLogarithmic();
                return;
            }

            foreach (Series curve in tChart1.Series)
            {
                CurveFormat curveFormat = chartFormat.GetCurveFormatByName(curve.Title);
                // jump to the next loop if the format for this curve is not defined
                if (curveFormat == null)
                    continue;

                //ARS-20130709 trying to change CurveMode
                //isIgnoreCurveChanges = true;
                //curveFormat.CurveMode = CurveModeEnum.Linear; //this statement will cause stack overflow
                //isIgnoreCurveChanges = false;

                curve.GetHorizAxis.Maximum = curveFormat.XMax == null ? curve.XValues.Maximum : curveFormat.XMax.Value;

                curve.GetHorizAxis.Minimum = curveFormat.XMin == null ? curve.XValues.Minimum : curveFormat.XMin.Value;

                double range = Math.Abs(curve.GetHorizAxis.Maximum - curve.GetHorizAxis.Minimum);
                curve.GetHorizAxis.Increment = Math.Abs(range / curveFormat.AxisDivision);

                //to set grid appearance for linear scale chart
                curve.GetHorizAxis.Grid.Visible = false;
                curve.GetHorizAxis.MinorGrid.Visible = false;

                curve.GetHorizAxis.Inverted = curveFormat.Inversed;
                ((FastLine)curve).LinePen.Style = curveFormat.CurveLineStyle;

                setCurveColor(curve, curveFormat.CurveColor);

            }

            tChart1.BackColor = chartFormat.BackgroundColor;
            if (chartFormat.VerticalGridLines > 0)
            {
                if (gridAxis == null || tChart1.Axes.Custom.IndexOf(gridAxis) < 0)
                {
                    gridAxis = new Axis(tChart1.Chart);
                    gridAxis.Title.Text = "Grid Axis";
                    gridAxis.Ticks.Visible = false;
                    gridAxis.MinorTicks.Visible = false;
                    tChart1.Axes.Custom.Add(gridAxis);
                }
                gridAxis.Visible = true;
                gridAxis.AxisPen.Width = 1;
                gridAxis.AxisPen.Transparency = 100;
                gridAxis.Automatic = false;
                gridAxis.Horizontal = true;
                gridAxis.Minimum = 0;
                gridAxis.Maximum = chartFormat.VerticalGridLines + 1;
                gridAxis.Increment = 1;
                gridAxis.Grid.Color = chartFormat.VerticalGridLineColor;
                gridAxis.Grid.Style = chartFormat.VerticalGridLineStyle;
                gridAxis.OtherSide = true;
                gridAxis.Labels.Style = AxisLabelStyle.Value;
                gridAxis.Grid.Visible = true;

            }
            else if (gridAxis != null)
                gridAxis.Visible = false;

            tChart1.Chart.Invalidate();
        }



        #endregion

        #region drag drop

        private void tChart1_DragDrop(object sender, DragEventArgs e)
        {
            if (isLas(e) && LasFileDropped != null)
                LasFileDropped(getFileName(e));
        }

        private void tChart1_DragEnter(object sender, DragEventArgs e)
        {
            if (isLas(e))
                e.Effect = DragDropEffects.Copy | DragDropEffects.Move;
        }

        private bool isLas(DragEventArgs e)
        {
            string fileName = getFileName(e);
            string ext = System.IO.Path.GetExtension(fileName);
            return string.Compare(ext, ".las", true) == 0;
        }

        private string getFileName(DragEventArgs e)
        {
            return ((string[])e.Data.GetData("FileName"))[0];
        }

        #endregion

        #region IChart Members

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public bool ShowTitle
        {
            get
            {
                return tChart1.Header.Visible;
            }
            set
            {
                tChart1.Header.Visible = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public int TitleFontSize
        {
            get
            {
                return tChart1.Header.Font.Size;
            }
            set
            {
                tChart1.Header.Font.Size = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public bool TitleFontBold
        {
            get
            {
                return tChart1.Header.Font.Bold;
            }
            set
            {
                tChart1.Header.Font.Bold = value;
            }
        }


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public double TopMargin
        {
            get
            {
                return tChart1.Panel.MarginTop;
            }
            set
            {
                tChart1.Panel.MarginTop = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public double BottomMargin
        {
            get
            {
                return tChart1.Panel.MarginBottom;
            }
            set
            {
                tChart1.Panel.MarginBottom = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public double LeftMargin
        {
            get
            {
                return tChart1.Panel.MarginLeft;
            }
            set
            {
                tChart1.Panel.MarginLeft = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public double RightMargin
        {
            get
            {
                return tChart1.Panel.MarginRight;
            }
            set
            {
                tChart1.Panel.MarginRight = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public IVerticalAxis YAxis
        {
            get { return yAxis; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public int TotalCustomHorizontalAxes
        {
            get
            {
                int i = 0;

                foreach (Axis axis in Chart.Axes.Custom)
                {
                    if (axis.Horizontal)
                    {
                        i += 1;
                    }
                }

                return i ; 
            }
        }

        #endregion

        private void Bottom_GetAxisDrawLabel(object sender, GetAxisDrawLabelEventArgs e)
        {
            Axis bottom = (Axis) sender;

            int min = bottom.CalcPosValue(bottom.Minimum);
            int max = bottom.CalcPosValue(bottom.Maximum);
            int median = min + ((max - min)/2);

            if (e.X == min)
            {
                bottom.Chart.Graphics3D.TextAlign = StringAlignment.Near;
            }
            else if (e.X == max)
            {
                bottom.Chart.Graphics3D.TextAlign = StringAlignment.Far;
            }
            else if (Math.Abs(e.X - median) < 2) //tolerance for median 0 - 1
            {
                //YFC 20140309
                //Remark label in line....
                //e.Text = bottom.Title.Text;
            }
        }

        private void tChart1_DoubleClick(object sender, EventArgs e)
        {
            //MessageBox.Show("Double Click");
            //TODO: Display format editor for current chart
            //List<Curve> crvs = new List<Curve>();
            //for (int i = 0; i < curves.Length; i++)
            //{
            //    crvs.Add(curves[i]);
            //}

            //FormatEditor editor = new FormatEditor (this.ChartFormat, crvs);

            //ARS-20130515
            //testing to change view scale to logaritmic scale
            //changeScale();

        }


        #region "Log Scale test"
        //ARS-20130529
        //private bool isLogaritmic = false;

        //bool _logarithmic = false;   //default is Linear Scale    

        //public bool Logarithmic
        //{
        //    get { return _logarithmic; }
        //    set
        //    {
        //        _logarithmic = value;
        //        ReloadCurve();
        //    }
        //}

        //AS-20130815 using ChartFormat instead of local variable
        public bool Logarithmic
        {   
            get { return ChartFormat.Logarithmic; }
            set 
            { 
                ChartFormat.Logarithmic = value;
                ReloadCurve();
            }
        }
	

        //public bool ChangeToLinearScale()
        //{
        //    tChart1.Axes.Bottom.Logarithmic = false;
        //    ReloadCurve();
        //    return true;
        //}

        //public bool ChangeToLogaritmicScale()
        //{
        //    tChart1.Axes.Bottom.Minimum = 0;
        //    tChart1.Axes.Bottom.Logarithmic = true;
        //    tChart1.Axes.Bottom.LogarithmicBase = 10;
        //    ReloadCurve();
        //    return true;
        //}

        #endregion

        private void tChart1_AfterDraw(object sender, Graphics3D g)
        {
            if (ChartFormat.PresssureIndicator.Visible)
            {
                int x = 0;
                if (ChartFormat.PresssureIndicator.Position == AxisTickMark.TickMarkPosition.Left)
                    x = tChart1.Axes.Bottom.CalcPosValue(tChart1.Axes.Bottom.Minimum);
                else if (ChartFormat.PresssureIndicator.Position == AxisTickMark.TickMarkPosition.Right)
                    x = tChart1.Axes.Bottom.CalcPosValue(tChart1.Axes.Bottom.Maximum);

                double max = Math.Max(tChart1.Axes.Left.Maximum, tChart1.Axes.Left.Minimum);
                double min = Math.Min(tChart1.Axes.Left.Maximum, tChart1.Axes.Left.Minimum);

                foreach (double depth in depthTicks)
                {
                    if (depth > max || depth < min)
                        continue;

                    int depthCoordinate = tChart1.Axes.Left.CalcPosValue(depth);
                    ChartFormat.PresssureIndicator.Paint(g, new Point(x, depthCoordinate));
                }
            }
        }

        //private object primarySelectedObject;

        //bool isLegendSelected(Point mouseLocation)
        //{
        //    if (mouseLocation.X > this.Legend.Left &&
        //        mouseLocation.X < this.Legend.Left + this.Legend.Width &&
        //        mouseLocation.Y > this.Legend.Top &&
        //        mouseLocation.Y < this.Legend.Top + this.Legend.Height)
        //        return true;
        //    else
        //        return false;
        //}

        //int posisiLastX;
        //int posisiLastY;

        //private void tChart1_MouseDown(object sender, MouseEventArgs e)
        //{
        //    if (isLegendSelected(e.Location))
        //    {
        //        primarySelectedObject = this.Legend;

        //        this.posisiLastX = this.Legend.Left;
        //        this.posisiLastY = this.Legend.Top; 

        //        //PerformActionChartMouseDown(e, null);
        //    }
        //    else
        //        primarySelectedObject = null;
        //    //primarySelectedObject = this.Legend;

        //    //currentTool.PerformActionChartMouseDown(e);
        //}

        //private void tChart1_MouseMove(object sender, MouseEventArgs e)
        //{
        //    if (primarySelectedObject != null)
        //    {
        //        tempOffsetX =  e.Location.X - this.posisiLastX;
        //        tempOffsetY = e.Location.Y - this.posisiLastY;
        //    }
        //        //this.PerformActionChartMouseMove(e,null);
        //}

        //private void tChart1_MouseUp(object sender, MouseEventArgs e)
        //{
        //    if (primarySelectedObject == this.Legend)
        //    {
        //        this.Legend.Left += tempOffsetX;
        //        this.Legend.Top += tempOffsetY;
        //        //primarySelectedObject = null;
        //    }
        //    //currentTool.PerformActionChartMouseUp(e);
        //}

        private Point lastMousePos = Point.Empty;

        //private int tempOffsetX;
        //private int tempOffsetY;
        //private int anchorX = 0;
        //private int anchorY = 0;
        //private double offsetX = 0;
        //private double offsetY = 0;

        ///// <summary>
        ///// Get horizontal position of the object from Chart's left edge (pixels)
        ///// </summary>
        //private int LeftScrPos
        //{
        //    get { return base.Left; }
        //    set
        //    {
        //        if (base.Left != value)
        //        {
        //            base.Left = value;
        //            offsetX = base.Left - anchorX;
        //            OnPropertyChanged("LeftScrPos");
        //        }
        //    }
        //}

        ///// <summary>
        ///// Get vertical position of the object from Chart's top edge (pixels)
        ///// </summary>
        //private int TopScrPos
        //{
        //    get { return base.Top; }
        //    set
        //    {
        //        if (base.Top != value)
        //        {
        //            base.Top = value;
        //            offsetY = base.Top - anchorY;
        //            OnPropertyChanged("TopScrPos");
        //        }
        //    }
        //}

        //void UpdatePosition(Point position, bool isMouseDown)
        //{
        //    if (isMouseDown)
        //    {
        //        tempOffsetX = position.X - LeftScrPos;
        //        tempOffsetY = position.Y - TopScrPos;
        //    }
        //    else
        //    {
        //        LeftScrPos = position.X - tempOffsetX;
        //        TopScrPos = position.Y - tempOffsetY;
        //    }
        //}

        //public void PerformActionChartMouseUp(MouseEventArgs e, object[] parameters)
        //{
            
        //}

        //private void PerformActionChartMouseDown(MouseEventArgs e, object[] parameters)
        //{
        //    lastMousePos = e.Location;
        //    bool chartItemSelected = false;

        //    // right click an item, this item should also be selected....
        //    if (e.Button == MouseButtons.Left || e.Button == MouseButtons.Right)
        //    {
        //        if (!chartItemSelected)
        //        {
        //            if (this.Legend.Shape.ShapeBounds.Contains(e.Location))
        //            {
        //                chartItemSelected = true;
        //                this.UpdatePosition(e.Location, true);
        //            }
        //        }
        //    }
        //}

        //public void PerformActionChartMouseMove(MouseEventArgs e, object[] parameters)
        //{
        //    // start to drag the primarySelected object
        //    if (Form.MouseButtons == MouseButtons.Left)
        //    {

        //        //// the mouse is moved to a new point, calculate the changed amount in pixels
        //        //int offsetX = e.X - lastMousePos.X;
        //        //int offsetY = e.Y - lastMousePos.Y;
        //        //lastMousePos = e.Location;

        //        tempOffsetX = e.Location.X - LeftScrPos;
        //        tempOffsetY = e.Location.Y - TopScrPos;


        //        //if (primarySelectedObject is Annotation)
        //        //{
        //        //    if (this.Legend != null && primarySelectedObject.Equals(this.Legend))
        //        //        this.UpdatePosition(e.Location, true);
        //        //}




        //        //{
        //        //    if (Chart.Label != null && primarySelectedObject.Equals(Chart.Label))
        //        //        Chart.Label.UpdatePosition(e.Location, false);
        //        //    else if (Chart.Legend != null && primarySelectedObject.Equals(Chart.Legend))
        //        //        Chart.Legend.UpdatePosition(e.Location, false);

        //        //// in axis value
        //        //double offsetXValue = Chart.XAxis.CalcPosPoint(offsetX) - Chart.XAxis.CalcPosPoint(0);
        //        //double offsetYValue = Chart.YAxis.CalcPosPoint(offsetY) - Chart.YAxis.CalcPosPoint(0);

        //        //// drag chart text
        //        //if (primarySelectedObject is ChartText)
        //        //{

        //        //    ChartText selectedChartText = (ChartText)primarySelectedObject;

        //        //    //ARS-Task37 //remarked ARS-20130417
        //        //    //if (!isValidatePosition)    // OFF can be ON, but ON cannot turn to be OFF
        //        //    //    isValidatePosition = isInsideChartArea(Chart, selectedChartText.Top, selectedChartText.Left, selectedChartText.Height, selectedChartText.Width);

        //        //    if (isValidatePosition || !isValidatePosition)
        //        //    {
        //        //        int ctlOffset = 5;
        //        //        int objTop = Chart.YAxis.CalcYPosValue(selectedChartText.Top);
        //        //        int objLeft = Chart.XAxis.CalcXPosValue(selectedChartText.Left);
        //        //        int objHeight = selectedChartText.Height;
        //        //        int objWidth = selectedChartText.Width;

        //        //        int chartXMin = Chart.XAxis.CalcXPosValue(Chart.XAxis.Minimum);
        //        //        int chartXMax = Chart.XAxis.CalcXPosValue(Chart.XAxis.Maximum);
        //        //        int chartYMin = Chart.YAxis.CalcYPosValue(Chart.YAxis.Minimum);
        //        //        int chartYMax = Chart.YAxis.CalcYPosValue(Chart.YAxis.Maximum);

        //        //        int newObjLeft = Chart.XAxis.CalcXPosValue(selectedChartText.Left + offsetXValue);
        //        //        int newObjTop = Chart.YAxis.CalcYPosValue(selectedChartText.Top + offsetYValue);

        //        //        //check X
        //        //        if (newObjLeft - ctlOffset < chartXMin || newObjLeft + objWidth + ctlOffset > chartXMax)
        //        //            offsetXValue = 0;

        //        //        //check Y
        //        //        if (newObjTop - ctlOffset <= chartYMin || newObjTop + objHeight + ctlOffset >= chartYMax)
        //        //            offsetYValue = 0;

        //        //    }
        //        //    //ARS-Task37 (end of)

        //        //    // change the screen position of text directly for better performance??
        //        //    selectedChartText.Left += offsetXValue;
        //        //    selectedChartText.Top += offsetYValue;

        //        //}

        //        //else if (primarySelectedObject is ChartLabel)
        //        //{
        //        //    if (Chart.Label != null && primarySelectedObject.Equals(Chart.Label))
        //        //        Chart.Label.UpdatePosition(e.Location, false);
        //        //    else if (Chart.Legend != null && primarySelectedObject.Equals(Chart.Legend))
        //        //        Chart.Legend.UpdatePosition(e.Location, false);
        //        //}
        //        //// drag chart line
        //        //else if (primarySelectedObject is ChartLine) //TODO: change to TrendLine later
        //        //{

        //        //    //TODO: add logic here later
        //        //    ChartLine cl = (ChartLine)primarySelectedObject;

        //        //    PointDouble startPosCopy = cl.StartPos;
        //        //    PointDouble endPosCopy = cl.EndPos;

        //        //    switch (selectedLinePart)
        //        //    {
        //        //        case LineSelectablePart.NotSelected:
        //        //            break;
        //        //        case LineSelectablePart.StartPoint:
        //        //            startPosCopy.X += offsetXValue;
        //        //            startPosCopy.Y += offsetYValue;
        //        //            break;
        //        //        case LineSelectablePart.Line:
        //        //            startPosCopy.X += offsetXValue;
        //        //            startPosCopy.Y += offsetYValue;

        //        //            endPosCopy.X += offsetXValue;
        //        //            endPosCopy.Y += offsetYValue;
        //        //            break;
        //        //        case LineSelectablePart.EndPoint:
        //        //            endPosCopy.X += offsetXValue;
        //        //            endPosCopy.Y += offsetYValue;
        //        //            break;
        //        //        default:
        //        //            break;
        //        //    }

        //        //    //contratin the trendLine
        //        //    if (cl is TrendLine)
        //        //    {
        //        //        TrendLine trendline = (TrendLine)cl;

        //        //        if (selectedLinePart == LineSelectablePart.Line)
        //        //        {
        //        //            // the length of the line should not be changed
        //        //            if (startPosCopy.Y > trendline.PointsBoundaryTop)
        //        //            {
        //        //                endPosCopy.Y += trendline.PointsBoundaryTop - startPosCopy.Y;
        //        //                startPosCopy.Y = trendline.PointsBoundaryTop;
        //        //            }
        //        //            else if (endPosCopy.Y < trendline.PointsBoundaryBottom)
        //        //            {
        //        //                startPosCopy.Y += trendline.PointsBoundaryBottom - endPosCopy.Y;
        //        //                endPosCopy.Y = trendline.PointsBoundaryBottom;
        //        //            }
        //        //        }

        //        //        trendline.StartPos = startPosCopy;
        //        //        trendline.EndPos = endPosCopy;
        //        //    }
        //        //    else
        //        //    {
        //        //        if (cl.LockGradient)
        //        //        {
        //        //            return;
        //        //        }
        //        //        // for chartLine
        //        //        cl.StartPos = startPosCopy;
        //        //        cl.EndPos = endPosCopy;
        //        //    }

        //        //}

        //        //// drag horizontal line
        //        //else if (primarySelectedObject is ChartHorizontalLine)
        //        //{
        //        //    ChartHorizontalLine chl = (ChartHorizontalLine)primarySelectedObject;

        //        //    switch (selectedLinePart)
        //        //    {
        //        //        case LineSelectablePart.NotSelected:
        //        //            break;
        //        //        case LineSelectablePart.StartPoint:
        //        //            // change the x1 position only
        //        //            chl.X1 += offsetXValue;
        //        //            break;
        //        //        case LineSelectablePart.Line:
        //        //            // all three positioning properties should be changed 
        //        //            // if the inner line body is selected
        //        //            chl.X1 += offsetXValue;
        //        //            chl.X2 += offsetXValue;
        //        //            chl.Depth += offsetYValue;
        //        //            break;
        //        //        case LineSelectablePart.EndPoint:
        //        //            chl.X2 += offsetXValue;
        //        //            break;
        //        //        default:
        //        //            break;
        //        //    }
        //        //}
        //    }
        //}

        #region INotifyPropertyChanged Members

        //AS-20130815

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        #endregion
    }
}
