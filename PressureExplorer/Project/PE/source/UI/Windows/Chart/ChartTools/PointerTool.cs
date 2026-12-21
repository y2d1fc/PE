using System;
using System.Collections.Generic;
using System.Collections;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using Steema.TeeChart.Drawing;
using Infragistics.Win.UltraWinToolbars;

namespace RWeb6.UI.Windows.Chart.ChartTools
{
    class PointerTool : SelectiveChartTool
    {
        #region private members

        private ArrayList selectedObjects;
        private object primarySelectedObject;

        private Point lastMousePos = Point.Empty;
        // if the pointer clicked at a point in 3 pixels near a line,
        // then the line will be selected
        private const int LINE_SELECTION_TOLERANCE = 3;
        protected bool mutipleSelect = false;

        private LineSelectablePart selectedLinePart = LineSelectablePart.NotSelected;

        private ToolBase addOrDeletePointFromTrendlineTool;

        #endregion

        #region enum
        enum LineSelectablePart
        {
            NotSelected = 0,
            StartPoint = 1,
            Line = 2,
            EndPoint = 3
        }
        #endregion

        #region constructor

        internal PointerTool(XYChart chart)
            : base(chart)
        {
            selectedObjects = new ArrayList();
            DefaultCursor = Cursors.Default;
            chart.ClickedBackground += new MouseEventHandler(chart_ClickedBackground);
            chart.ClickedSeries += new Steema.TeeChart.TChart.SeriesEventHandler(chart_ClickedSeries);
            chart.MouseUp += new MouseEventHandler(chart_MouseUp);
        }


        #endregion

        #region properties

        public override string ToolName
        {
            get { return "pointer"; }
        }

        #endregion

        #region event handlers

        private void chart_MouseUp(object sender, MouseEventArgs e)
        {
            ;
        }

        private void chart_ClickedBackground(object sender, MouseEventArgs e)
        {
            if (!IsCurrentTool)
                return;


            addOrDeletePointFromTrendlineTool = null;
            // ensure that this tool is the current tool
            if (Form.MouseButtons == MouseButtons.Left)
            {
                clearSelectedObjects(true);
            }
        }

        private void chart_ClickedSeries(object sender, Steema.TeeChart.Styles.Series s, int valueIndex, MouseEventArgs e)
        {
            if (!IsCurrentTool)
            {
                return;
            }

            addOrDeletePointFromTrendlineTool = null;

            XYChartSeries series = s as XYChartSeries;
            if (series == null)
            {
                return;
            }

            if (series.Count < 1)
            {
                return;
            }

            XYChartSeriesPoint point = series[valueIndex];

            //ARS-20130515: this code will avoid an outlier point to be selected in all events
            //if (isOutlierPoint(point.Key))  
            //    return;

            if (e.Button == MouseButtons.Left)
            {
                bool selectionHandled = false;

                // directly call tryAddOrDeletePointsFromTrendline()
                if (Form.ModifierKeys == Keys.Control)
                {
                    //mutipleSelect = true; //ARS
                    selectionHandled = tryAddOrDeletePointsFromTrendline(new XYChartSeriesPoint[] { point });
                }

                if (!selectionHandled)
                {
                    selectChartComponent(point);
                }
            }
            else if (e.Button == MouseButtons.Right)
            {                            
                //show dropdown menu....
                TrendLine trLine = Chart.PrimarySelection as TrendLine;
                if (trLine == null)
                {
                    return;
                }

                addOrDeletePointFromTrendlineTool = new ButtonTool("add_or_delete_point_from_trendline");
                
                if (trLine.Points.Contains(point))
                {
                    addOrDeletePointFromTrendlineTool.SharedProps.Caption = "Delete Point from Regression Line";
                }
                else
                {
                    addOrDeletePointFromTrendlineTool.SharedProps.Caption = "Add point to regression line";
                }

                addOrDeletePointFromTrendlineTool.ToolClick += delegate(object sender2, ToolClickEventArgs e2)
                {
                    tryAddOrDeletePointsFromTrendline(new XYChartSeriesPoint[] { point });

                    // delete the tool after click, it might be regenerated in the Clicked series
                    addOrDeletePointFromTrendlineTool = null;
                };

                // need to show the context menu of chartline, don't select the point at this time...
                // selectChartComponent(p);
            }
        }

        #endregion

        #region override ChartTool Action methods

        public override void PerformActionEndUsing(object[] parameters)
        {
            // clean up the state infomation
            // reset to default values
            clearSelectedObjects(false);

            base.PerformActionEndUsing(parameters);
        }

        public override void PerformActionChartMouseDown(MouseEventArgs e, object[] parameters)
        {
            System.Diagnostics.Debug.WriteLine("pointer mouse down");
            lastMousePos = e.Location;
            bool chartItemSelected = false;

            // right click an item, this item should also be selected....
            if (e.Button == MouseButtons.Left || e.Button == MouseButtons.Right)
            {
                // TODO: remove class ChartLine later, it's replaced by horizontalLine
                foreach (ChartLine tl in Chart.ChartLines)
                {
                    //TODO: Change ChartLine to TrendLine
                    if (tl is ChartLine)
                    {
                        this.selectedLinePart = getLineSelectedPart((ChartLine)tl, LINE_SELECTION_TOLERANCE, e.Location);

                        if (selectedLinePart != LineSelectablePart.NotSelected) // the line is selected
                        {
                            selectChartComponent(tl);
                            chartItemSelected = true;
                            //selected line is found, exit loop
                            break;
                        }
                    }
                }

                // check selected horizontal line if no chart line is selected
                if (!chartItemSelected)
                {
                    foreach (ChartHorizontalLine chl in Chart.HorizontalLines)
                    {
                        this.selectedLinePart = getHorizontalLineSelectedPart(chl, LINE_SELECTION_TOLERANCE, e.Location);

                        if (selectedLinePart != LineSelectablePart.NotSelected)
                        {
                            selectChartComponent(chl);
                            chartItemSelected = true;
                            break;
                        }

                    }
                }

                // check selected text if no item is selected
                if (!chartItemSelected)
                {
                    ChartText topComponent = null;

                    foreach (ChartText ct in Chart.ChartTexts)
                        if (ct.Visible && ct.Shape.ShapeBounds.Contains(e.Location))
                        {
                            //ARS-TASK5
                            ////original code (remarked)
                            //selectChartComponent(ct);
                            //chartItemSelected = true;
                            //break;
                            ////end of original code (remarked)

                            //ARS-TASK 5
                            //because of it is possible that a charttext lies on top of the other ones
                            //so, we'll take the latest charttext from foreach loop, that is the top charttext object
                            topComponent = ct;  
                        }

                    //ARS-TASK 5
                    //newCode
                    if (topComponent != null)
                    {
                        selectChartComponent(topComponent);
                        chartItemSelected = true;

                        //ARS-Task37
                        //ChartText ct = (ChartText)topComponent;
                        //isValidatePosition = isInsideChartArea(Chart, ct.Top, ct.Left, ct.Height, ct.Width);
                    }
                    //end of newCode
                }

                if (!chartItemSelected)
                {
                    if (Chart.Label.Shape.ShapeBounds.Contains(e.Location))
                    {
                        selectChartComponent(Chart.Label);
                        chartItemSelected = true;
                        Chart.Label.UpdatePosition(e.Location, true);
                    }
                }

                if (!chartItemSelected)
                {
                    if (Chart.Legend.Shape.ShapeBounds.Contains(e.Location))
                    {
                        //ARS-BugFound
                        //kode dibawah mengasumsikan jika tdk ada chart item ter-select
                        //maka select Legend tanpa terlebih dahulu cek apakah Legend tsb selectable dan visible
                        //sehingga point yang posisinya sama dengan posisi legend tdk dapat di-select
                        //walaupun legend invisible / not selectable
                        //fix with:
                        //  if (Chart.Legend.Visible && Chart.Legend.Selectable)    
                        
                        
                        selectChartComponent(Chart.Legend);
                        chartItemSelected = true;
                        Chart.Legend.UpdatePosition(e.Location, true);
                    }
                }

                //YFC 20140414
                if (!chartItemSelected)
                {
                    if (Chart.Zones.Shape.ShapeBounds.Contains(e.Location))
                    {
                        selectChartComponent(Chart.Zones);
                        chartItemSelected = true;
                        Chart.Zones.UpdatePosition(e.Location, true);
                    }
                }
            }

            base.PerformActionChartMouseDown(e, parameters);
        }

        //ARS-Task37
        private bool isValidatePosition = false;
        
        //ARS-Task37 check is control in chart area or not
        private bool isInsideChartArea(XYChart chart, double top, double left, int height, int width)
        {
            if (left < chart.XAxis.Minimum ||
                chart.XAxis.CalcXPosValue(left) + width > chart.XAxis.CalcXPosValue(Chart.XAxis.Maximum) ||
                top < chart.YAxis.Minimum ||
                chart.YAxis.CalcYPosValue(top) + height > chart.YAxis.CalcYPosValue(Chart.YAxis.Maximum))
                return false;
            else
                return true;
        }
        
        public override void PerformActionChartMouseMove(MouseEventArgs e, object[] parameters)
        {
            base.PerformActionChartMouseMove(e, parameters);

            // start to drag the primarySelected object
            if (Dragging && primarySelectedObject != null && Form.MouseButtons == MouseButtons.Left)
            {

                // the mouse is moved to a new point, calculate the changed amount in pixels
                int offsetX = e.X - lastMousePos.X;
                int offsetY = e.Y - lastMousePos.Y;
                lastMousePos = e.Location;

                // in axis value
                double offsetXValue = Chart.XAxis.CalcPosPoint(offsetX) - Chart.XAxis.CalcPosPoint(0);
                double offsetYValue = Chart.YAxis.CalcPosPoint(offsetY) - Chart.YAxis.CalcPosPoint(0);

                // drag chart text
                if (primarySelectedObject is ChartText)
                {
                    
                    ChartText selectedChartText = (ChartText)primarySelectedObject;

                    //ARS-Task37 //remarked ARS-20130417
                    //if (!isValidatePosition)    // OFF can be ON, but ON cannot turn to be OFF
                    //    isValidatePosition = isInsideChartArea(Chart, selectedChartText.Top, selectedChartText.Left, selectedChartText.Height, selectedChartText.Width);

                    if (isValidatePosition || !isValidatePosition)
                    {
                        int ctlOffset = 5;
                        int objTop = Chart.YAxis.CalcYPosValue(selectedChartText.Top);
                        int objLeft = Chart.XAxis.CalcXPosValue(selectedChartText.Left);
                        int objHeight = selectedChartText.Height;
                        int objWidth = selectedChartText.Width;

                        int chartXMin = Chart.XAxis.CalcXPosValue(Chart.XAxis.Minimum);
                        int chartXMax = Chart.XAxis.CalcXPosValue(Chart.XAxis.Maximum);
                        int chartYMin = Chart.YAxis.CalcYPosValue(Chart.YAxis.Minimum);
                        int chartYMax = Chart.YAxis.CalcYPosValue(Chart.YAxis.Maximum);

                        int newObjLeft = Chart.XAxis.CalcXPosValue(selectedChartText.Left + offsetXValue);
                        int newObjTop = Chart.YAxis.CalcYPosValue(selectedChartText.Top + offsetYValue);

                        //check X
                        if (newObjLeft - ctlOffset < chartXMin || newObjLeft + objWidth + ctlOffset > chartXMax)
                            offsetXValue = 0;

                        //check Y
                        if (newObjTop - ctlOffset <= chartYMin || newObjTop + objHeight + ctlOffset >= chartYMax)
                            offsetYValue = 0;

                    }
                    //ARS-Task37 (end of)

                    // change the screen position of text directly for better performance??
                    selectedChartText.Left += offsetXValue;
                    selectedChartText.Top += offsetYValue;

                }

                else if (primarySelectedObject is ChartLabel)
                {
                    if (Chart.Label != null && primarySelectedObject.Equals(Chart.Label))
                        Chart.Label.UpdatePosition(e.Location, false);
                    else if (Chart.Legend != null && primarySelectedObject.Equals(Chart.Legend))
                        Chart.Legend.UpdatePosition(e.Location, false);

                    //YFC 20140414
                    else if (Chart.Zones != null && primarySelectedObject.Equals(Chart.Zones))
                        Chart.Zones.UpdatePosition(e.Location, false);
                }
                // drag chart line
                else if (primarySelectedObject is ChartLine) //TODO: change to TrendLine later
                {

                    //TODO: add logic here later
                    ChartLine cl = (ChartLine)primarySelectedObject;

                    PointDouble startPosCopy = cl.StartPos;
                    PointDouble endPosCopy = cl.EndPos;

                    switch (selectedLinePart)
                    {
                        case LineSelectablePart.NotSelected:
                            break;
                        case LineSelectablePart.StartPoint:
                            startPosCopy.X += offsetXValue;
                            startPosCopy.Y += offsetYValue;
                            break;
                        case LineSelectablePart.Line:
                            startPosCopy.X += offsetXValue;
                            startPosCopy.Y += offsetYValue;

                            endPosCopy.X += offsetXValue;
                            endPosCopy.Y += offsetYValue;
                            break;
                        case LineSelectablePart.EndPoint:
                            endPosCopy.X += offsetXValue;
                            endPosCopy.Y += offsetYValue;
                            break;
                        default:
                            break;
                    }

                    //contratin the trendLine
                    if (cl is TrendLine)
                    {
                        TrendLine trendline = (TrendLine)cl;

                        if (selectedLinePart == LineSelectablePart.Line)
                        {
                            // the length of the line should not be changed
                            if (startPosCopy.Y > trendline.PointsBoundaryTop)
                            {
                                endPosCopy.Y += trendline.PointsBoundaryTop - startPosCopy.Y;
                                startPosCopy.Y = trendline.PointsBoundaryTop;
                            }
                            else if (endPosCopy.Y < trendline.PointsBoundaryBottom)
                            {
                                startPosCopy.Y += trendline.PointsBoundaryBottom - endPosCopy.Y;
                                endPosCopy.Y = trendline.PointsBoundaryBottom;
                            }
                        }

                        trendline.StartPos = startPosCopy;
                        trendline.EndPos = endPosCopy;
                    }
                    else
                    {
                        if (cl.LockGradient)
                        {
                            return;
                        }
                        // for chartLine
                        cl.StartPos = startPosCopy;
                        cl.EndPos = endPosCopy;
                    }

                }

                // drag horizontal line
                else if (primarySelectedObject is ChartHorizontalLine)
                {
                    ChartHorizontalLine chl = (ChartHorizontalLine)primarySelectedObject;

                    switch (selectedLinePart)
                    {
                        case LineSelectablePart.NotSelected:
                            break;
                        case LineSelectablePart.StartPoint:
                            // change the x1 position only
                            chl.X1 += offsetXValue;
                            break;
                        case LineSelectablePart.Line:
                            // all three positioning properties should be changed 
                            // if the inner line body is selected
                            chl.X1 += offsetXValue;
                            chl.X2 += offsetXValue;
                            chl.Depth += offsetYValue;
                            break;
                        case LineSelectablePart.EndPoint:
                            chl.X2 += offsetXValue;
                            break;
                        default:
                            break;
                    }
                }
            }
        }

        public override void PerformActionChartMouseUp(MouseEventArgs e, object[] parameters)
        {
            base.PerformActionChartMouseUp(e, parameters);
            if (DrawSelectionRectangle) // no line and text is selected, try to get the point inside the selection rect
            {
                double selectionRectangleLeft = Math.Min(DragEndPos.X, DragStartPos.X);
                double selectionRectangleRight = Math.Max(DragEndPos.X, DragStartPos.X);

                double selectionRectangleTop = Math.Min(DragEndPos.Y, DragStartPos.Y);
                double selectionRectangleBottom = Math.Max(DragEndPos.Y, DragStartPos.Y);


                // select points
                List<XYChartSeriesPoint> points = new List<XYChartSeriesPoint>();
                foreach (XYChartSeries s in Chart.Series)
                {
                    // invisible series can not be selected by pointer tool!
                    if (s.Visible == false)
                        continue;

                    foreach (XYChartSeriesPoint p in s)
                    {
                        if ((selectionRectangleLeft < p.X && p.X < selectionRectangleRight)
                            && (selectionRectangleTop < p.Y && p.Y < selectionRectangleBottom))
                        {
                            //if (!isOutlierPoint(p.Key))     //ARS-20130515
                                points.Add(p);
                        }
                    }
                }
                if (points.Count > 0)
                {
                    //Chart.NewSelectedComponents = points;   //ARS-tell chart the real new selected / accessed

                    Chart.SetSelectedComponents(points, System.ComponentModel.Design.SelectionTypes.Auto);
                    tryAddOrDeletePointsFromTrendline(points);
                }
                //return points;
            }
            //mutipleSelect = false; //ARS
        }

        public override void PerformActionChartAfterDraw(Graphics3D g)
        {
            base.PerformActionChartAfterDraw(g);

            if (primarySelectedObject is ChartLine && Dragging)
            {
                // dragging..  draw coordinate lines 
                Chart.DrawCoordinateLines(((ChartLine)primarySelectedObject).StartPos);
                Chart.DrawCoordinateLines(((ChartLine)primarySelectedObject).EndPos);
            }
        }

        #endregion

        #region methods about context menu

        public override Infragistics.Win.UltraWinToolbars.ToolBase[] GetContextMenuItems()
        {
            List<ToolBase> tools = new List<ToolBase>(base.GetContextMenuItems());
            if (Chart.PrimarySelection is IXYChartComponent)
            {
                IXYChartComponent chartComp = Chart.PrimarySelection as IXYChartComponent;
                tools.AddRange(chartComp.GetContextMenuItems());

                if (addOrDeletePointFromTrendlineTool != null)
                    tools.Insert(0, addOrDeletePointFromTrendlineTool);
            }

            return tools.ToArray();
        }

        #endregion

        #region key event handle


        #endregion

        #region private utilities for selection and positioning


        /// <summary>
        /// select a component of the chart
        /// the chart point is not included
        /// </summary>
        /// <param name="component"></param>
        private void selectChartComponent(object component)
        {
            if (!mutipleSelect)
                selectedObjects.Clear();

            primarySelectedObject = component;
            selectedObjects.Add(component);

            //Chart.NewSelectedComponents = selectedObjects; //ARS-tell chart real selected/accessed component

            Chart.SetSelectedComponents(selectedObjects);

            // don't draw the selection rect if the chart component is selected( such as lines, texts ..., except points)
            DrawSelectionRectangle = false;
        }

        /// <summary>
        /// clear the record of selected objects
        /// </summary>
        /// <param name="clearChartSelectedComponent">indicates whether to clear the selection of the Chart</param>
        private void clearSelectedObjects(bool clearChartSelectedComponent)
        {
            selectedObjects.Clear();
            primarySelectedObject = null;
            if (clearChartSelectedComponent)
                Chart.SetSelectedComponents(selectedObjects);
            DrawSelectionRectangle = true;
        }


        /// <summary>
        ///  check if an Horizontal line is selected when a point near it is clicked
        /// </summary>
        /// <param name="hl"></param>
        /// <param name="tolerance"></param>
        /// <param name="mousePos"></param>
        /// <returns></returns>
        private LineSelectablePart getHorizontalLineSelectedPart(ChartHorizontalLine hl, int tolerance, Point mousePos)
        {
            //TODO: make visibility of all the screen position property internal!!!!!
            int x1 = Chart.XAxis.CalcXPosValue(hl.X1);
            int x2 = Chart.XAxis.CalcXPosValue(hl.X2);
            int depth = Chart.YAxis.CalcYPosValue(hl.Depth);

            if (calculateDistance(x1, mousePos.X, depth, mousePos.Y) <= tolerance)
                return LineSelectablePart.StartPoint;
            else if (calculateDistance(x2, mousePos.X, depth, mousePos.Y) <= tolerance)
                return LineSelectablePart.EndPoint;
            else
            {

                Rectangle r = Rectangle.FromLTRB(
                    Math.Min(x1, x2) + tolerance,
                    depth - tolerance,
                    Math.Max(x1, x2) - tolerance,
                    depth + tolerance);

                if (r.Contains(mousePos))
                    return LineSelectablePart.Line;
                else
                    return LineSelectablePart.NotSelected;
            }

        }

        //TODO: change ChartLine all to TrendLine, and eliminate all instance of ChartLine ( make it asbstract or delete this class??)
        private LineSelectablePart getLineSelectedPart(ChartLine line, int tolerance, Point mousePos)
        {
            // can not select invisible line
            if (!line.Visible)
                return LineSelectablePart.NotSelected;

            Point startPos = Chart.GetScreenCoordinate(line.StartPos);
            Point endPos = Chart.GetScreenCoordinate(line.EndPos);

            if (calculateDistance(startPos.X, mousePos.X, startPos.Y, mousePos.Y) <= tolerance)
                return LineSelectablePart.StartPoint;
            else if (calculateDistance(endPos.X, mousePos.X, endPos.Y, mousePos.Y) <= tolerance)
                return LineSelectablePart.EndPoint;
            //else if (calculateDistanceToLine(startPos, endPos, mousePos) <= tolerance)
            //    return LineSelectablePart.Line;
            else if (line.CalculateScreenDistance(mousePos) <= tolerance &&
                Math.Min(startPos.X, endPos.X) < mousePos.X && mousePos.X < Math.Max(startPos.X, endPos.X) &&
                Math.Min(startPos.Y, endPos.Y) < mousePos.Y && mousePos.Y < Math.Max(startPos.Y, endPos.Y)) // check if the mousePos is in the rectangle formed by the line

                return LineSelectablePart.Line;

            else
                return LineSelectablePart.NotSelected;
        }

        /// <summary>
        /// calculate the distance between two points
        /// </summary>
        /// <param name="x1"></param>
        /// <param name="x2"></param>
        /// <param name="y1"></param>
        /// <param name="y2"></param>
        /// <returns></returns>
        private double calculateDistance(double x1, double x2, double y1, double y2)
        {
            return Math.Sqrt(Math.Pow(x1 - x2, 2) + Math.Pow(y1 - y2, 2));
        }

        private double calculateDistanceToLine(Point lineP1, Point lineP2, Point point)
        {
            if (lineP1.Y == lineP2.Y)
                return Math.Abs(point.Y - lineP1.Y);

            //// A = y2 - y1 
            //// B = x1 - x2 
            //// C = x2y1 - x1y2 
            //distance = |A*x0 + B*y0 + C|/¡Ì(A^2 + B^2) 


            int a = lineP2.Y - lineP1.Y;
            int b = lineP1.X - lineP2.X;
            int c = lineP2.X * lineP1.Y - lineP1.X * lineP2.Y;

            double d = Math.Abs(a * point.X + b * point.Y + c) / Math.Sqrt(a * a + b * b);
            return d;
        }

        #endregion

        #region private methods for manage context menu

        /// <summary>
        ///   if a trend is primary selected, add or delete the points from that trendline
        /// </summary>
        /// <returns>true if the selection is handle by this function</returns>
        /// <param name="trline"></param>
        /// <param name="points"></param>
        private bool tryAddOrDeletePointsFromTrendline(ICollection<XYChartSeriesPoint> points)
        {
            if (Chart.PrimarySelection is TrendLine)
            {
                TrendLine trLine = Chart.PrimarySelection as TrendLine;
                foreach (XYChartSeriesPoint p in points)
                {
                    //ARS-20130516 avoid outlier points to be added to trendline when Ctrl+click pressed
                    if (!isOutlierPoint(p.Key))
                    {
                        if (!trLine.Points.Contains(p))
                        {
                            trLine.AddPoint(p);
                            //add point to the selected components
                            Chart.SetSelectedComponents(new object[] { p }, System.ComponentModel.Design.SelectionTypes.Add);
                        }
                        else
                        {
                            trLine.DeletePoint(p);

                            //remove the point from the selectedd components
                            Chart.SetSelectedComponents(new object[] { p }, System.ComponentModel.Design.SelectionTypes.Remove);
                        }
                    }
                }
                return true;
            }
            else
                return false;
        }

        #endregion

        private bool isOutlierPoint(string key)
        {
            //ARS-20130515
            return (key.StartsWith("O"));
        }

    }
}
