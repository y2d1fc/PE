using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using Microsoft.Practices.CompositeUI;
using Microsoft.Practices.CompositeUI.SmartParts;
using System.Windows.Forms;
using System.ComponentModel;
using RWeb6.FW.Persistence;

namespace RWeb6.UI.Windows.ChartWorkspace
{
    public class ChartArrWorkspace : Panel, IComposableWorkspace<IChart, ChartSmartpartInfo>
    {
        private const int DEFAULT_MARGIN = 4;
     
        private readonly WorkspaceComposer<IChart, ChartSmartpartInfo> composer;
        private readonly List<IChart> charts = new List<IChart>();
        private readonly OrderedDictionary chartInfoDic = new OrderedDictionary();
        private IChart masterChart;
        private int hiddenCharts;

        #region enum
        public enum MoveOption
        {
            LeftMost,
            Left,
            RightMost,
            Right
        }

        #endregion

        //ARS-20120228
        public int HiddenCharts
        {
            get
            {
                return hiddenCharts;
            }
        }

        public ChartArrWorkspace()
        {
            composer = new WorkspaceComposer<IChart, ChartSmartpartInfo>(this);
        }

        [ServiceDependency]
        public WorkItem WorkItem
        {
            set { composer.WorkItem = value; }
        }

        #region IComposableWorkspace<IChart,ChartSmartpartInfo> Members

        public ChartSmartpartInfo ConvertFrom(ISmartPartInfo source)
        {
            return SmartPartInfo.ConvertTo<ChartSmartpartInfo>(source);
        }

        public void OnActivate(IChart smartPart)
        {
            Control chartControl = (Control)smartPart;

            if (charts.Contains(smartPart) && !chartControl.Visible)
            {
                chartControl.Show();
                hiddenCharts--;
                recalculateOrder();
            }
        }

        public void OnApplySmartPartInfo(IChart smartPart, ChartSmartpartInfo smartPartInfo)
        {
            // ordering
            // sort, ascending order
            if (smartPartInfo.Order.HasValue)
            {
                bool inserted = false;
                if (!chartInfoDic.Contains(smartPart))
                {
                    for (int i = 0; i < chartInfoDic.Count; i++)
                    {
                        ChartSmartpartInfo info = (ChartSmartpartInfo)chartInfoDic[i];                        

                        if (info.Order > smartPartInfo.Order.Value)
                        {
                            chartInfoDic.Insert(i, smartPart, smartPartInfo);
                            inserted = true;
                            break;
                        }                        
                    }

                    if (!inserted)
                    {                        
                        if (smartPart.GetType().Name == "CurveChart")
                        {
                            // locate second curve chart at left-most position
                            chartInfoDic.Insert(0, smartPart, smartPartInfo);
                        }                        
                        else
                        {
                            chartInfoDic.Add(smartPart, smartPartInfo);
                        }
                    }
                }

                recalculateOrder();
            }


            // width
            if (smartPartInfo.Width.HasValue)
            {
                Control vWidthChart = null;
                int occupiedWidth = 0;
                foreach (IChart chart in chartInfoDic.Keys)
                {
                    Control chartControl = chart as Control;
                    if (chartControl == null)
                        continue;

                    ChartSmartpartInfo info = (ChartSmartpartInfo)chartInfoDic[chartControl];
                    if (info.Width == 0)
                        vWidthChart = chartControl;
                    else if (chartControl == smartPart)
                    {
                        chartControl.Width = info.Width.Value;
                        occupiedWidth += info.Width.Value;
                    }
                    else
                        occupiedWidth += chartControl.Width;
                }
                if (vWidthChart != null)
                    vWidthChart.Width = Width - occupiedWidth;
            }
        }

        public void OnClose(IChart smartPart)
        {
            Control smartPartControl = (Control)smartPart;
            smartPartControl.Disposed -= ControlDisposed;
            smartPartControl.Enter -= SmartPartEntered;

            charts.Remove(smartPart);
            chartInfoDic.Remove(smartPart);
            recalculateOrder();
        }


        public void OnHide(IChart smartPart)
        {
            //Control smartPartControl = (Control)smartPart;
            //chartPanelDic[smartPart].Hide();
            //smartPartControl.Hide();
            Control chartControl = (Control)smartPart;
            if (chartControl.Visible)
            {
                chartControl.Hide();
                hiddenCharts++;
                recalculateOrder();
            }
        }

        public void OnShow(IChart smartPart, ChartSmartpartInfo smartPartInfo)
        {
            //if (!chartPanelDic.ContainsKey(smartPart))
            //    AddChart(smartPart);

            if (!charts.Contains(smartPart))
                charts.Add(smartPart);

            Activate(smartPart);
            ApplySmartPartInfo(smartPart, smartPartInfo);
            //chartPanelDic[smartPart].Show();
        }

        public void RaiseSmartPartActivated(WorkspaceEventArgs e)
        {
            if (SmartPartActivated != null)
                SmartPartActivated(this, e);
        }

        public void RaiseSmartPartClosing(WorkspaceCancelEventArgs e)
        {
            if (SmartPartClosing != null)
                SmartPartClosing(this, e);
        }

        #endregion

        #region Properties

        //private IVerticalAxis leftMostYAxis;

        //public IVerticalAxis LeftYAxis
        //{
        //    get { return leftMostYAxis; }
        //    protected set
        //    {
        //        if (leftMostYAxis != value)
        //        {
        //            leftMostYAxis = value;
        //        }
        //    }
        //}
        public IChart MasterChart
        {
            get { return masterChart; }
        }

        #endregion

        #region public methods

        public IChart LeftChart
        {
            get { return chartInfoDic.Count > 0 ? new ArrayList(chartInfoDic.Keys)[0] as IChart : null; }
        }

        public IChart RightChart
        {
            get { return chartInfoDic.Count > 0 ? new ArrayList(chartInfoDic.Keys)[chartInfoDic.Keys.Count - 1] as IChart : null; }
        }

        public void MoveChart(IChart chart, MoveOption option)
        {
            ArrayList orderedCharts = new ArrayList(chartInfoDic.Keys);
            int position = orderedCharts.IndexOf(chart);
            ChartSmartpartInfo thisSpi = (ChartSmartpartInfo)chartInfoDic[position];
            if (option == MoveOption.Left)
            {
                if (chart == LeftChart)
                    return;
                chartInfoDic.Remove(chart);
                chartInfoDic.Insert(position - 1, chart, thisSpi);
            }
            else if (option == MoveOption.Right)
            {
                if (chart == RightChart)
                    return;
                chartInfoDic.Remove(chart);
                chartInfoDic.Insert(position + 1, chart, thisSpi);
            }
            else
                throw new NotImplementedException("Not Implemented");

            recalculateOrder();
        }

        #endregion

        #region private methods

        private void ControlDisposed(object sender, EventArgs e)
        {
            IChart chart = sender as IChart;
            if (chart != null)
            {
                composer.ForceClose(chart);
            }
        }

        private void SmartPartEntered(object sender, EventArgs e)
        {
            IChart chart = sender as IChart;
            if (chart != null)
            {
                ((IComposableWorkspace<IChart, ChartSmartpartInfo>)this).Activate(chart);
            }
            else
            {
                composer.SetActiveSmartPart(null);
            }
        }

        private void recalculateOrder()
        {
            // rearrange, remove all the Charts and splitters
            Controls.Clear();
            removeChartBindings();

            OrderedDictionary visibleCharts = new OrderedDictionary();
            foreach (DictionaryEntry de in chartInfoDic)
            {
                if (((Control)de.Key).Visible)
                    visibleCharts.Add(de.Key, de.Value);
            }

            ArrayList orderedCharts = new ArrayList(visibleCharts.Keys);
            for (int i = visibleCharts.Count - 1; i >= 0; i--)
            {
                Control chartControl = orderedCharts[i] as Control;
                if (chartControl == null)
                {
                    throw new RWeb6Exception(" Object is not type of Control");
                }

                // skip invisible chart
                if (!chartControl.Visible)
                    continue;

                IChart chart = chartControl as IChart;
                if (chart == null)
                {
                    throw new RWeb6Exception("Object is not type of IChart");
                }


                IVerticalAxis yAxis = chart.YAxis;

                Controls.Add(chartControl);

                if (visibleCharts.Count == 1) //only one visible chart
                {
                    chartControl.Dock = DockStyle.Fill;

                    // left most chart, set the y axis of this chart as the LeftYAxis for the workspace
                    //this.LeftYAxis = yAxis;
                    //masterChart = chart;
                    yAxis.ShowAxis();
                    syncChartMargin();
                }
                else if (i == visibleCharts.Count - 1)   // the last chart
                {
                    chartControl.Dock = DockStyle.Fill;
                    addSplitter();
                    yAxis.HideAxis();

                }
                else if (i == 0) //not the last but the first
                {
                    chartControl.Dock = DockStyle.Left;

                    // left most chart, set the y axis of this chart as the LeftYAxis for the workspace
                    //this.LeftYAxis = yAxis;
                    //masterChart = chart;
                    yAxis.ShowAxis();
                    syncChartMargin();

                }
                else // in the middle
                {
                    chartControl.Dock = DockStyle.Left;
                    addSplitter();
                    yAxis.HideAxis();

                }
                if (((ChartSmartpartInfo)visibleCharts[i]).Width == 0)
                {
                    masterChart = (IChart)chartControl;
                }
            }

            bindCharts();
        }

        private void addSplitter()
        {
            Splitter splitter = new Splitter();
            splitter.Dock = DockStyle.Left;
            Controls.Add(splitter);
            splitter.SplitterMoved += splitter_SplitterMoved;
            splitter.MouseDown += splitter_MouseDown;
            splitter.MouseUp += splitter_MouseUp;
        }

        void splitter_MouseUp(object sender, MouseEventArgs e)
        {
            ResumeLayout();
        }

        private void splitter_MouseDown(object sender, MouseEventArgs e)
        {
            SuspendLayout();
        }

        void splitter_SplitterMoved(object sender, SplitterEventArgs e)
        {
            Splitter splitter = (Splitter)sender;
            Control rightChart = Controls[Controls.IndexOf(splitter) - 1];
            int width = rightChart.Width - splitter.Offset;
            if (width > 0)
                rightChart.Width = width;
            ResumeLayout();
        }

        private void syncChartMargin()
        {
            double topMargin = DEFAULT_MARGIN;
            double bottomMargin = DEFAULT_MARGIN;
            bool isMarginEqual = false;

            while (!isMarginEqual)
            {
                isMarginEqual = true;
                foreach (IChart chart in charts)
                {
                    if (topMargin < chart.TopMargin)
                    {
                        topMargin = chart.TopMargin;
                        isMarginEqual = false;
                    }

                    if (chart.TopMargin != topMargin)
                    {
                        chart.TopMargin = topMargin;
                    }

                    chart.BottomMargin = chart.TotalCustomHorizontalAxes < 3 ? DEFAULT_MARGIN : 6.4;

                    if (bottomMargin < chart.BottomMargin)
                    {
                        bottomMargin = chart.BottomMargin;
                        isMarginEqual = false;
                    }

                    if (chart.BottomMargin != bottomMargin)
                    {
                        chart.BottomMargin = bottomMargin;
                    }
                }
            }
        }

        #endregion

        #region about binding

        private void removeYAxesBinding(IVerticalAxis masterYAxis, IBindableComponent yAxis)
        {
            IVerticalAxis leftMostYAxis = masterYAxis;

            removeBinding(yAxis, "Maximum", leftMostYAxis);
            removeBinding(yAxis, "Minimum", leftMostYAxis);
            removeBinding(yAxis, "Increment", leftMostYAxis);
            removeBinding(yAxis, "MinorTickCount", leftMostYAxis);

            removeBinding(yAxis, "MajorGridLinesStyle", leftMostYAxis);
            removeBinding(yAxis, "MajorGridLinesColor", leftMostYAxis);
            removeBinding(yAxis, "MajorGridLinesVisible", leftMostYAxis);
            removeBinding(yAxis, "MinorGridLinesColor", leftMostYAxis);
            removeBinding(yAxis, "MinorGridLinesStyle", leftMostYAxis);
            removeBinding(yAxis, "MinorGridLinesVisible", leftMostYAxis);

            removeBinding(yAxis, "TitleText", leftMostYAxis);
            removeBinding(yAxis, "TitleFont", leftMostYAxis);
            removeBinding(yAxis, "TitleColor", leftMostYAxis);

        }

        private void removeBinding(IBindableComponent component, string property, object datasource)
        {
            Binding objBinding = component.DataBindings[property];

            if (objBinding != null && objBinding.DataSource == datasource)
            {
                component.DataBindings.Remove(objBinding);
            }
        }

        private void bindCharts()
        {
            // no need to bind if there are less then 2 charts in the workspace
            if (charts.Count < 2)
                return;

            // bind chart title properties
            if (masterChart is INotifyPropertyChanged)
                ((INotifyPropertyChanged)masterChart).PropertyChanged += masterChart_PropertyChanged;
            setChartTitleFont();

            foreach (IChart chart in charts)
            {
                if (chart != masterChart)
                {
                    //if (masterChart is INotifyPropertyChanged)
                    //{
                    //    //PressureChart implements custom PropertyDescriptor, hides it's properties, could not use databinding..
                    //    chart.DataBindings.Add(createPropertyChangedBinding("ShowTitle", (INotifyPropertyChanged)masterChart, chart));
                    //    chart.DataBindings.Add(createPropertyChangedBinding("TitleFontSize", (INotifyPropertyChanged)masterChart, chart));
                    //    chart.DataBindings.Add(createPropertyChangedBinding("TitleFontBold", (INotifyPropertyChanged)masterChart, chart));
                    //}
                    bindYAxes(masterChart.YAxis, chart.YAxis);
                }
            }
        }

        private void masterChart_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            setChartTitleFont();
        }

        private void setChartTitleFont()
        {
            foreach (IChart chart in charts) 
            {
                if (chart != masterChart)
                {
                    chart.ShowTitle = masterChart.ShowTitle;
                    chart.TitleFontBold = masterChart.TitleFontBold;
                    chart.TitleFontSize = masterChart.TitleFontSize;
                }
            }
        }

        private void bindYAxes(IVerticalAxis masterYAxis, IBindableComponent yAxis)
        {

            //initializeVirtualYAxis();
            IVerticalAxis leftMostYAxis = masterYAxis;

            yAxis.DataBindings.Add(createPropertyChangedBinding("Maximum", leftMostYAxis));
            yAxis.DataBindings.Add(createPropertyChangedBinding("Minimum", leftMostYAxis));
            yAxis.DataBindings.Add(createPropertyChangedBinding("Increment", leftMostYAxis));
            yAxis.DataBindings.Add(createPropertyChangedBinding("MinorTickCount", leftMostYAxis));

            yAxis.DataBindings.Add(createPropertyChangedBinding("MajorGridLinesStyle", leftMostYAxis));
            yAxis.DataBindings.Add(createPropertyChangedBinding("MajorGridLinesColor", leftMostYAxis));
            yAxis.DataBindings.Add(createPropertyChangedBinding("MajorGridLinesVisible", leftMostYAxis));
            yAxis.DataBindings.Add(createPropertyChangedBinding("MinorGridLinesColor", leftMostYAxis));
            yAxis.DataBindings.Add(createPropertyChangedBinding("MinorGridLinesStyle", leftMostYAxis));
            yAxis.DataBindings.Add(createPropertyChangedBinding("MinorGridLinesVisible", leftMostYAxis));

            yAxis.DataBindings.Add(createPropertyChangedBinding("TitleText", leftMostYAxis));
            yAxis.DataBindings.Add(createPropertyChangedBinding("TitleFont", leftMostYAxis));
            yAxis.DataBindings.Add(createPropertyChangedBinding("TitleColor", leftMostYAxis));

        }


        private Binding createPropertyChangedBinding(string propertyName, INotifyPropertyChanged datasource)
        {
            const DataSourceUpdateMode datasourceUpdateMode = DataSourceUpdateMode.OnPropertyChanged;

            Binding binding = new Binding(propertyName, datasource, propertyName);
            binding.ControlUpdateMode = ControlUpdateMode.OnPropertyChanged;
            binding.DataSourceUpdateMode = datasourceUpdateMode;

            return binding;
        }


        private void removeChartBindings()
        {
            if (masterChart == null)
                return;

            if (masterChart is INotifyPropertyChanged)
                ((INotifyPropertyChanged)masterChart).PropertyChanged -= masterChart_PropertyChanged;

            foreach (IChart chart in charts)
            {
                //if (masterChart is INotifyPropertyChanged)
                //{
                //    removeBinding(chart, "ShowTitle", masterChart);
                //    removeBinding(chart, "TitleFontSize", masterChart);
                //    removeBinding(chart, "TitleFontBold", masterChart);
                //}

                removeYAxesBinding(masterChart.YAxis, chart.YAxis);
            }
        }

        #endregion

        #region IWorkspace Members

        public void Activate(object smartPart)
        {
            composer.Activate(smartPart);
        }

        public object ActiveSmartPart
        {
            get { return composer.ActiveSmartPart; }
        }

        public void ApplySmartPartInfo(object smartPart, ISmartPartInfo smartPartInfo)
        {
            composer.ApplySmartPartInfo(smartPart, smartPartInfo);
        }

        public void Close(object smartPart)
        {
            composer.Close(smartPart);
        }

        public void Hide(object smartPart)
        {
            composer.Hide(smartPart);
        }

        public void Show(object smartPart)
        {
            composer.Show(smartPart);
        }

        public void Show(object smartPart, ISmartPartInfo smartPartInfo)
        {
            composer.Show(smartPart, smartPartInfo);
        }

        public event EventHandler<WorkspaceEventArgs> SmartPartActivated;

        public event EventHandler<WorkspaceCancelEventArgs> SmartPartClosing;

        public System.Collections.ObjectModel.ReadOnlyCollection<object> SmartParts
        {
            get { return composer.SmartParts; }
        }

        #endregion

    }
}
