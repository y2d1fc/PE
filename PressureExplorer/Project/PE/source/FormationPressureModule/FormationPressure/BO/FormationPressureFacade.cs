using System;
using System.Collections;
using System.Reflection;
using RWeb.Infrastructure.Interface;
using RWeb.Infrastructure.Module.Constants;
using RWeb6.FW.Persistence;
using RWeb6.FW.Units;
using RWeb6.BO.FormationPressure.GraphView;
using RWeb6.BO.Wireline;
using RWeb.WellData.Interface;
using Microsoft.Practices.CompositeUI.EventBroker;
using System.Collections.Generic;
using RWeb6.BO.LogData;

namespace RWeb6.BO.FormationPressure
{
    /// <summary>
    /// Represents a facade for FormationPressure.
    /// </summary>
    public class FormationPressureFacade
    {
        private readonly CommandFactory commandFactory = new CommandFactory();

        # region Event Publication

        [EventPublication(RWeb.WellData.Interface.Constants.EventTopicNames.WellDeleting, PublicationScope.Global)]
        public event EventHandler<WellEventArgs> WellDeleting;

        #endregion

        #region Public methods

        /// <summary>
        /// Save View to database.
        /// </summary>
        /// <param name="sessionKey"></param>
        /// <param name="view"></param>
        /// <returns></returns>
        //[RWebPermission(SecurityAction.Demand, Name="Pressure View Save", PermissionId=16, Unrestricted=true, PermissionType=typeof(CanSavePressureViews))]
        public View Save(string sessionKey, View view)
        {
            //ARS-20120127 
            //if (view.ExtendedAttributes.Count == 0)
            //{
            //    view.AddExtendedAttribute();    
            //}
            ////end of ARS-20120127

            //view.SetUnitSystem(view.UnitSystem); 
            view.Modified = DateTime.Now;

            view = commandFactory.Execute(ActionNames.Save, this, sessionKey, view) as View;

            string _sessionKey = Guid.NewGuid().ToString();
            IList getViewCurveList = GetAllViewCurveByView(_sessionKey, view.ID);
            if (getViewCurveList.Count == 0)
            {
                foreach (Curve curve in view.LogCurveList)
                {
                    ViewCurve viewCurve = new ViewCurve();
                    viewCurve.ID = Guid.NewGuid();
                    viewCurve.ViewId = view.ID;
                    viewCurve.CurveId = curve.CurveID;

                    viewCurve = commandFactory.Execute(ActionNames.Save, this, _sessionKey, viewCurve) as ViewCurve;
                }
            }
            else
            {
                IList<Curve> resultViewCurveList = new List<Curve>(); 
                foreach (Curve curve in view.LogCurveList)
                {
                    bool bAda = false;
                    foreach (ViewCurve _viewCurve in getViewCurveList)
                    {
                        if (curve.CurveID == _viewCurve.CurveId)
                        {
                            bAda = true;
                            break;
                        }
                    }
                    if (!bAda)
                    {
                        resultViewCurveList.Add(curve);
                    }
                    
                }

                foreach (Curve _resultViewCurve in resultViewCurveList)
                {
                    ViewCurve viewCurve = new ViewCurve();
                    viewCurve.ID = Guid.NewGuid();
                    viewCurve.ViewId = view.ID;
                    viewCurve.CurveId = _resultViewCurve.CurveID;

                    viewCurve = commandFactory.Execute(ActionNames.Save, this, sessionKey, viewCurve) as ViewCurve;
                }
            }


            ////Save Relation Curve and View
            //foreach (Curve curve in view.LogCurveList)
            //{
            //    IList getViewCurveList = GetAllViewCurveByCurveId(sessionKey, curve.CurveID);
            //    if (getViewCurveList.Count == 0)
            //    {
            //        ViewCurve viewCurve = new ViewCurve();
            //        viewCurve.ID = Guid.NewGuid();
            //        viewCurve.ViewId = view.ID;
            //        viewCurve.CurveId = curve.CurveID;

            //        viewCurve = commandFactory.Execute(ActionNames.Save, this, sessionKey, viewCurve) as ViewCurve;
            //    }
            //    else
            //    {
            //        foreach (ViewCurve _viewCurve in getViewCurveList)
            //        {
            //            ViewCurve viewCurve = new ViewCurve();
            //            viewCurve.ID = _viewCurve.ID;
            //            viewCurve.ViewId = _viewCurve.ViewId;
            //            viewCurve.CurveId = _viewCurve.CurveId;

            //            viewCurve = commandFactory.Execute(ActionNames.Save, this, sessionKey, viewCurve) as ViewCurve;
            //        }
            //    }
            //}


            //if (view.LogCurveList.Count > 0)
            //{
            //    ////if (view.ViewCurve == null)
            //    ////{
            //    ////    view.ViewCurve = new ArrayList();
            //    ////}

            //    ////if (view.ViewCurve.Count == 0)
            //    //    view.ViewCurve = new ArrayList();

            //    //foreach (Curve curve in view.LogCurveList)
            //    //{
            //    //    bool found = false;
            //    //    IList getViewCurveList = GetAllViewCurveByCurveId(sessionKey, curve.CurveID);
            //    //    if (getViewCurveList.Count > 0)
            //    //    {
            //    //        found = true;
            //    //        break;
            //    //    }
            //    //    //foreach (ViewCurve vc in view.ViewCurve)
            //    //    //{
            //    //    //    if (vc.CurveId == curve.CurveID)
            //    //    //    {
            //    //    //        found = true;
            //    //    //        break;
            //    //    //    }
            //    //    //}

            //    //    if (!found)
            //    //    {
            //    //        ViewCurve newViewCurve = new ViewCurve();

            //    //        newViewCurve.ID = Guid.NewGuid();
            //    //        newViewCurve.View = view;
            //    //        newViewCurve.CurveId = curve.CurveID;

            //    //        view.ViewCurve.Add(newViewCurve);
            //    //    }
            //    //}



            //    IList<ViewCurve> viewCurveList = new List<ViewCurve>();
            //    //view.ViewCurve = new List<ViewCurve>();
            //    foreach (Curve curve in view.LogCurveList)
            //    {
            //        IList getViewCurveList = GetAllViewCurveByCurveId(sessionKey, curve.CurveID);
            //        if (getViewCurveList.Count == 0)
            //        {
            //            ViewCurve viewCurve = new ViewCurve();
            //            viewCurve.ID = Guid.NewGuid();
            //            viewCurve.View = view;
            //            viewCurve.CurveId = curve.CurveID;
            //            //view.ViewCurve.Add(viewCurve);
            //            viewCurveList.Add(viewCurve);
            //        }
            //        else
            //        {
            //            view.ViewCurve.Clear();
            //            foreach (ViewCurve _viewCurve in getViewCurveList)
            //            {

            //                ViewCurve viewCurve = new ViewCurve();
            //                viewCurve.ID = _viewCurve.ID;
            //                viewCurve.View = _viewCurve.View;
            //                viewCurve.CurveId = _viewCurve.CurveId;
            //                //view.ViewCurve.Add(viewCurve);
            //                viewCurveList.Add(viewCurve);
            //            }
            //        }

            //        //IList getViewCurveList = GetAllViewCurveByCurve(sessionKey, curve);
            //        //if (getViewCurveList.Count > 0)
            //        //    viewCurve = commandFactory.Execute(ActionNames.Delete, this, sessionKey, curve) as ViewCurve;



            //    }

            //    view.ViewCurve = (IList)viewCurveList;
            //}

            


            //view = commandFactory.Execute(ActionNames.Save, this, sessionKey, view) as View;
            //RefreshView(sessionKey, view); //Add For Refresh view

            if (view != null)
            {
                view.NotifyViewSaved();
            }
            return view;
        }


        public View CloneView(View originalView, string newViewDesc, bool isDefinitive, WirelineRun newViewMainRun, System.Security.Principal.IIdentity user)
        {
            View copyView = new View();

            copyView.Description = newViewDesc;
            copyView.Definitive = isDefinitive;
            copyView.WirelineRun = newViewMainRun;

            copyView.ExtendedAttributes.Clear();
            copyView.AddExtendedAttribute();  //aRS-20120327

            if (user != null)
                copyView.User = user;

            copyView.Created = DateTime.Now;
            copyView.Modified = DateTime.Now ;
            copyView.SeriesGroup = originalView.SeriesGroup ;
            copyView.StatusFilter = originalView.StatusFilter ;
            copyView.EventCurveFrom = originalView.EventCurveFrom ;
            copyView.IsMobilityVisible = originalView.IsMobilityVisible;
            copyView.IsNormalized = originalView.IsNormalized;
            copyView.LogCurveList = originalView.LogCurveList;
            copyView.LWDRun = originalView.LWDRun;
            copyView.NormalGradient = originalView.NormalGradient ;
            copyView.PressureDataList = originalView.PressureDataList;
            copyView.SelectedAll = originalView.SelectedAll;

            copyView.Texts = new List<Text>();
            foreach (Text text in originalView.Texts)
            {
                Text copyText = new Text();

                copyText.DepthStart = text.DepthStart; 
                copyText.PressureStart = text.PressureStart ;
                copyText.Caption = text.Caption;
                copyText.FontName = text.FontName;
                copyText.FontBold = text.FontBold;
                copyText.FontColor = text.FontColor ;
                copyText.FontItalic = text.FontItalic;
                copyText.FontSize = text.FontSize;
                copyText.FontStrikethru = text.FontStrikethru;
                copyText.FontUnderline = text.FontUnderline;
                copyText.Visible = text.Visible;
                copyText.HasBorder = text.HasBorder;
                copyText.BackColor = text.BackColor;
                copyText.BorderColor = text.BorderColor;
                copyText.Transparent = text.Transparent;
                copyView.Texts.Add(text);
            }

            copyView.DataRuns = new List<DataRun>();
            foreach (DataRun dataRun in originalView.DataRuns)
            {
                DataRun copyDataRun = new DataRun();
                copyDataRun.View = dataRun.View;
                copyDataRun.WirelineRun = dataRun.WirelineRun;
                copyDataRun.LWDRun = dataRun.LWDRun;
                copyView.DataRuns.Add(copyDataRun);
            }

            copyView.Plots = new List<Plot>();
            foreach (Plot plot in originalView.Plots)
            {
                Plot copyPlot = new Plot();
                copyPlot.View = plot.View ;
                copyPlot.XAxis = plot.XAxis;
                copyPlot.YAxis = plot.YAxis;
                copyPlot.LabelTextFont= plot.LabelTextFont;
                copyPlot.ChartLabelFont = plot.ChartLabelFont;
                copyPlot.LegendFont = plot.LegendFont;
                copyPlot.LabelTitleFont= plot.LabelTitleFont;
                copyPlot.LabelSubTitleFont = plot.LabelSubTitleFont;
                copyPlot.ChartLabel = plot.ChartLabel;
                copyPlot.ShowChartLabel = plot.ShowChartLabel;
                copyPlot.ChartBackground = plot.ChartBackground;
                copyPlot.ShowLegend=plot.ShowLegend;
                copyPlot.LegendBackground = plot.LegendBackground;
                copyPlot.LegendBorderColor= plot.LegendBorderColor;
                copyPlot.LegendHAlign=plot.LegendHAlign;
                copyPlot.LegendVAlign=plot.LegendVAlign;
                copyPlot.ShowInterceptPoints=plot.ShowInterceptPoints;
                copyPlot.ShowInterceptDepth= plot.ShowInterceptDepth;
                copyPlot.ShowLabel=plot.ShowLabel;
                copyPlot.LabelBackground=plot.LabelBackground;
                copyPlot.LabelBorder=plot.LabelBorder;
                copyPlot.LabelHAlign = plot.LabelHAlign;
                copyPlot.LabelVAlign=plot.LabelVAlign;
                copyPlot.LabelTitle= plot.LabelTitle;
                copyPlot.LabelTitleMask= plot.LabelTitleMask;
                copyPlot.LabelSubTitle=plot.LabelSubTitle;
                copyPlot.LabelSubTitleMask=plot.LabelSubTitleMask;
                copyPlot.LabelText=plot.LabelText;
                copyPlot.LabelTextMask= plot.LabelTextMask;
                copyPlot.LegendOffsetX= plot.LegendOffsetX;
                copyPlot.LegendOffsetY=plot.LegendOffsetY;
                copyPlot.LabelOffsetX = plot.LabelOffsetX;
                copyPlot.LabelOffsetY = plot.LabelOffsetY;

                
                copyPlot.PlotsSeries  = new List<PlotSeries>();
                foreach(PlotSeries plotSeries in plot.PlotsSeries)
                {
                    PlotSeries copyPlotSeries = new PlotSeries();
                    copyPlotSeries.Plot = plotSeries.Plot ;
                    copyPlotSeries.DataLabelFont = plotSeries.DataLabelFont;
                    copyPlotSeries.SeriesID=plotSeries.SeriesID;
                    copyPlotSeries.DataLabelContents=plotSeries.DataLabelContents;
                    copyPlotSeries.DataLabelHzPos = plotSeries.DataLabelHzPos;
                    copyPlotSeries.DataLabelVtPos= plotSeries.DataLabelVtPos;
                    copyPlotSeries.LineColor=plotSeries.LineColor;
                    copyPlotSeries.LineSize=plotSeries.LineSize;
                    copyPlotSeries.LineStyle=plotSeries.LineStyle;
                    copyPlotSeries.Locked=plotSeries.Locked;
                    copyPlotSeries.MarkerBorder=plotSeries.MarkerBorder;
                    copyPlotSeries.MarkerBorderColor=plotSeries.MarkerBorderColor;
                    copyPlotSeries.ScaleMaxX=plotSeries.ScaleMaxX;
                    copyPlotSeries.ScaleMinX=plotSeries.ScaleMinX;
                    copyPlotSeries.ScaleXReverse= plotSeries.ScaleXReverse;
                    copyPlotSeries.SeriesLabel=plotSeries.SeriesLabel;
                    copyPlotSeries.SeriesShape=plotSeries.SeriesShape;
                    copyPlotSeries.SeriesShapeColor=plotSeries.SeriesShapeColor;
                    copyPlotSeries.SeriesShapeSize=plotSeries.SeriesShapeSize;
                    copyPlotSeries.ShowDataLabel=plotSeries.ShowDataLabel;
                    copyPlotSeries.ShowInLegend=plotSeries.ShowInLegend;
                    copyPlotSeries.ShowLine=plotSeries.ShowLine;
                    copyPlotSeries.ShowMarkers=plotSeries.ShowMarkers;
                    copyPlotSeries.ShowTrendLine=plotSeries.ShowTrendLine;
                    copyPlotSeries.SpecialSeries=plotSeries.SpecialSeries;
                    copyPlotSeries.TrendA_X=plotSeries.TrendA_X;
                    copyPlotSeries.TrendA_Y= plotSeries.TrendA_Y;
                    copyPlotSeries.TrendB_X= plotSeries.TrendB_X;
                    copyPlotSeries.TrendB_Y=plotSeries.TrendB_Y;
                    copyPlotSeries.TrendForecastBack=plotSeries.TrendForecastBack;
                    copyPlotSeries.TrendForecastFore=plotSeries.TrendForecastFore;
                    copyPlotSeries.TrendlineColor=plotSeries.TrendlineColor;
                    copyPlotSeries.TrendlineLabel=plotSeries.TrendlineLabel;
                    copyPlotSeries.TrendlineSize=plotSeries.TrendlineSize;
                    copyPlotSeries.TrendlineStyle=plotSeries.TrendlineStyle;
                    copyPlotSeries.Visible=plotSeries.Visible;
                    copyPlotSeries.CanShift=plotSeries.CanShift;
                    copyPlotSeries.ShiftDepth=plotSeries.ShiftDepth;
                    copyPlotSeries.ShiftPressure=plotSeries.ShiftPressure;
	                copyPlot.PlotsSeries.Add(copyPlotSeries );
                }

                copyView.Plots.Add (copyPlot );
            }

            copyView.Lines = new List <Line>();
            foreach (Line line in originalView.Lines)
            {
                Line copyLine = new Line();
                copyLine.View = line.View ;
                copyLine.DepthStart=line.DepthStart;
                copyLine.PressureStart=line.PressureStart;
                copyLine.DepthEnd=line.DepthEnd;
                copyLine.PressureEnd=line.PressureEnd;
                copyLine.Color=line.Color;
                copyLine.Label=line.Label;
                copyLine.FontName=line.FontName;
                copyLine.FontBold=line.FontBold;
                copyLine.FontColor= line.FontColor;
                copyLine.FontItalic=line.FontItalic;
                copyLine.FontSize=line.FontSize;
                copyLine.FontStrikethru=line.FontStrikethru;
                copyLine.FontUnderline=line.FontUnderline;
                copyLine.LineStyle=line.LineStyle;
                copyLine.LineSize=line.LineSize;
                copyLine.Visible=line.Visible;
                copyLine.CaptionOffsetX=line.CaptionOffsetX;
                copyLine.CaptionOffsetY=line.CaptionOffsetY;
                copyLine.CaptionHasBorder=line.CaptionHasBorder;
                copyLine.CaptionBackColor=line.CaptionBackColor;
                copyLine.CaptionBorderColor=line.CaptionBorderColor;
                copyLine.TaglineColor=line.TaglineColor;
                copyLine.TaglineStyle=line.TaglineStyle;
                copyLine.CaptionTransparent=line.CaptionTransparent;
                copyLine.ShowLabel=line.ShowLabel;
                copyLine.LineType=line.LineType;
                copyLine.AlignHoriz=line.AlignHoriz;
                copyLine.AlignVert=line.AlignVert;

                copyView.Lines.Add(copyLine );

            }


            copyView.Gradients = new List<Gradient>();
            foreach (Gradient gradient in originalView .Gradients)
            {
                Gradient copyGradient =new Gradient ();
                copyGradient.View=gradient.View;
                copyGradient.DepthStart=gradient.DepthStart;
                copyGradient.PressureStart=gradient.PressureStart;
                copyGradient.DepthEnd=gradient.DepthEnd;
                copyGradient.PressureEnd=gradient.PressureEnd;
                copyGradient.GradientValue=gradient.GradientValue;
                copyGradient.IsRegression=gradient.IsRegression;
                copyGradient.RSquare=gradient.RSquare;
                copyGradient.YSection=gradient.YSection;
                copyGradient.Slope=gradient.Slope;
                copyGradient.Color=gradient.Color;
                copyGradient.Caption=gradient.Caption;
                copyGradient.FontName=gradient.FontName;
                copyGradient.FontBold=gradient.FontBold;
                copyGradient.FontColor=gradient.FontColor;
                copyGradient.FontItalic=gradient.FontItalic;
                copyGradient.FontSize=gradient.FontSize;
                copyGradient.FontStrikethru= gradient.FontStrikethru;
                copyGradient.FontUnderline=gradient.FontUnderline;
                copyGradient.LineStyle= gradient.LineStyle;
                copyGradient.ShowEquation=gradient.ShowEquation;
                copyGradient.ShowInLegend= gradient.ShowInLegend;
                copyGradient.ShowRSquared= gradient.ShowRSquared;
                copyGradient.TrendLabel= gradient.TrendLabel;
                copyGradient.LineSize=gradient.LineSize;
                copyGradient.Visible=gradient.Visible;
                copyGradient.CaptionOffsetX=gradient.CaptionOffsetX;
                copyGradient.CaptionOffsetY=gradient.CaptionOffsetY;
                copyGradient.CaptionHasBorder=gradient.CaptionHasBorder;
                copyGradient.CaptionBackColor= gradient.CaptionBackColor;
                copyGradient.CaptionBorderColor=gradient.CaptionBorderColor;
                copyGradient.TaglineColor=gradient.TaglineColor;
                copyGradient.TaglineStyle=gradient.TaglineStyle;
                copyGradient.CaptionTransparent=gradient.CaptionTransparent;
                copyGradient.ShowGradient=gradient.ShowGradient;
                copyGradient.ShowLabel=gradient.ShowLabel;
                copyGradient.RegressionType=gradient.RegressionType;
                copyGradient.KeepWithData=gradient.KeepWithData;
                copyGradient.Options=gradient.Options;

                copyGradient.GradientPoints = new List<GradientPoint>();
                foreach(GradientPoint gradientPoint in gradient.GradientPoints)
                {
                    GradientPoint copyGradientPoint = new GradientPoint();
                    copyGradientPoint.Gradient = gradientPoint.Gradient;
                    copyGradientPoint.Xcor = gradientPoint.Xcor;
                    copyGradientPoint.Ycor= gradientPoint.Ycor;
                    copyGradientPoint.PointID=gradientPoint.PointID;

	                copyGradient.GradientPoints.Add (copyGradientPoint);
                }

                copyView.Gradients.Add (copyGradient );
            }
    
            copyView.UserCheckZone=originalView.UserCheckZone;
            copyView.ViewCurveList = originalView.ViewCurveList;
            copyView.ZonesList = originalView.ZonesList;

            return copyView;
        }

        //ARS-Task38
        //param added: user
        //so the new view will be saved as current user's view
        public View SaveAs(string sessionKey, View originalView, string newViewDesc, bool isDefinitive, WirelineRun newViewMainRun, System.Security.Principal.IIdentity user)
        {
            //try
            //{
                //IList getViewCurveList = GetAllViewCurveByCurve(sessionKey, curve);

                //View viewOriginal = GetViewByID(sessionKey, originalView.ID);
                View copyView = CloneView(originalView, newViewDesc, isDefinitive, newViewMainRun, user); // (View)originalView.Clone(); // (View)viewOriginal.Clone(); // (View)originalView.Clone();

                //copyView.Description = newViewDesc;
                //copyView.Definitive = isDefinitive;
                //copyView.WirelineRun = newViewMainRun;

                ////ARS-20120127
                ////when save as view, we also update the view that referenced by extendedView
                //copyView.ExtendedAttributes.Clear();
                //copyView.AddExtendedAttribute();  //aRS-20120327
                ////v.View = copyView;
                ////copyView.ExtendedAttributes.Clear();
                ////copyView.ExtendedAttributes.Add(v);

                //if (user != null)
                //    copyView.User = user;

                ////RefreshView(sessionKey, originalView);

                ////return Save(sessionKey, copyView);

                //Save(sessionKey, copyView); //Coba Tutup ini mengakibatkan save 2x

                RefreshView(sessionKey, copyView);

                return copyView;
            //}
            //catch (Exception ex)
            //{
            //    string error = ex.Message.ToString();
            //    return null;
            //}
            
        }

        public View SaveAs(string sessionKey, View originalView, string newViewDesc, bool isDefinitive, WirelineRun newViewMainRun)
        {
            //View copyView = (View)originalView.Clone();

            //copyView.Description = newViewDesc;
            //copyView.Definitive = isDefinitive;
            //copyView.WirelineRun = newViewMainRun;

            //RefreshView(sessionKey, originalView);

            //return Save(sessionKey, copyView);

            return SaveAs(sessionKey, originalView, newViewDesc, isDefinitive, newViewMainRun, null);
        }

        public FormationPressureData Save(string sessionKey, FormationPressureData fpd)
        {
            return commandFactory.Execute(ActionNames.Save, this, sessionKey, fpd) as FormationPressureData;
        }


        public SampleTable Save(string sessionKey, SampleTable fpd)
        {
            return commandFactory.Execute(ActionNames.Save, this, sessionKey, fpd) as SampleTable;
        }

        public SampleGas Save(string sessionKey, SampleGas fpd)
        {
            return commandFactory.Execute(ActionNames.Save, this, sessionKey, fpd) as SampleGas;
        }

        public SampleHydrocarbon Save(string sessionKey, SampleHydrocarbon fpd)
        {
            return commandFactory.Execute(ActionNames.Save, this, sessionKey, fpd) as SampleHydrocarbon;
        }

        public SampleWaterFiltrateMud_Data Save(string sessionKey, SampleWaterFiltrateMud_Data fpd)
        {
            return commandFactory.Execute(ActionNames.Save, this, sessionKey, fpd) as SampleWaterFiltrateMud_Data;
        }

        // check if object can be saved or not
        public bool HasSavePermission(string sessionKey, object obj)
        {
            return commandFactory.CanExecute(ActionNames.Save, this, sessionKey, obj);
        }

        public bool HasReadPermission(string sessionKey, object obj)
        {
            return commandFactory.CanExecute(ActionNames.Load, this, sessionKey, obj);
        }

        public View GetViewByID(string sessionKey, Guid id)
        {
            View view = new ObjectLoader().Get<View>(sessionKey, id);
            return view;
        }

        #region IList

        public IList GetAllViewCurveByCurve(string sessionKey, Curve curve)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(ViewCurve), "Curve", curve);
        }

        public IList GetAllViewCurveByCurveId(string sessionKey, Guid curveId)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(ViewCurve), "CurveId", curveId);
        }

        public IList GetAllViewCurveByView(string sessionKey, Guid viewId)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(ViewCurve), "ViewId", viewId);
        }
       

        public IList GetAllSampleByPressure(string sessionKey, FormationPressureData pressureData)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(SampleTable), "FormationPressureData", pressureData);
        }

        public IList GetAllHydrocarbonBySample(string sessionKey, SampleTable sampleTable)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(SampleHydrocarbon), "SampleTable", sampleTable);
        }

        public IList GetAllGasBySample(string sessionKey, SampleTable sampleTable)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(SampleGas), "SampleTable", sampleTable);
        }

        public IList GetAllWaterBySample(string sessionKey, SampleTable sampleTable)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(SampleWaterFiltrateMud_Data), "SampleTable", sampleTable);
        }

        public IList GetAllDataRun(string sessionKey, WirelineRun wirelineRun)
        {
            CollectionLoader cl = new CollectionLoader();
            IList runs = cl.LoadCollection(sessionKey, typeof(DataRun), "WirelineRun.ID", wirelineRun.ID);
            return runs;
        }

        //YFC 20140414
        public IList GetAllDataPressure(string sessionKey)
        {
            CollectionLoader cl = new CollectionLoader();
            IList pressure = cl.LoadCollection(sessionKey, typeof(FormationPressureData), "Zones");
            return pressure;
        }

        public IList GetViewList(string sessionKey)
        {
            CollectionLoader cl = new CollectionLoader();
            IList views = cl.LoadViewWithWireline(sessionKey, typeof(View)); // cl.LoadCollection(sessionKey, typeof(View), "Description");
            return views;
        }

        public IList GetAllSampleType(string sessionKey)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(SampleType));
        }


        //YFC 20140326
        //Get Gradient yang Reference
        public IList GetGradientList(string sessionKey)
        {
            CollectionLoader cl = new CollectionLoader();
            KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>[] criterias = new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>[1];
            KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>> criteria = new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>(CollectionLoader.Operator.Equals, new KeyValuePair<string, object>("Options", "Reference"));
            criterias[0] = criteria;

            KeyValuePair<CollectionLoader.SortOrder, string>[] sorts = new KeyValuePair<CollectionLoader.SortOrder, string>[1];
            KeyValuePair<CollectionLoader.SortOrder, string> sort = new KeyValuePair<CollectionLoader.SortOrder, string>(CollectionLoader.SortOrder.Ascending, "TrendLabel");
            sorts[0] = sort;

            IList gradients = cl.LoadCollection(sessionKey, typeof(Gradient), criterias, sorts);
            //ICriteria criteria = session.CreateCriteria(objectType);
            //criteria.Add(Expression.IsNotNull(propertyName));
            //IList list = criteria.List();
            return gradients;
        }

        //Get Wireline Pressure data berdasarkan wireline id
        public FormationPressureData GetPressureData(string sessionKey, string key)
        {
            ObjectLoader ol = new ObjectLoader();
            FormationPressureData fpd = (FormationPressureData)ol.Load(sessionKey, typeof(FormationPressureData), new Guid(key.ToString()));
            return fpd;
        }
        //YFC 20140326

        public FormationPressureData GetPressureDataById(string sessionKey, Guid id)
        {
            return (FormationPressureData)new ObjectLoader().Load(sessionKey, typeof(FormationPressureData), id);
        }

        public IList GetFormationPressureDataByWirelineRun(string sessionKey, WirelineRun wirelineRun)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(FormationPressureData), "WirelineRun", wirelineRun);
        }

        //YFC 20260408 == Add Function for Pressure by LWD Run
        public IList GetFormationPressureDataByLWDRun(string sessionKey, LWDRun lwdRun)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(FormationLWDPressureData), "LWDRun", lwdRun );
        }


        #endregion

        public View CreateView()
        {
            View newView = new View();
            return newView;
        }

        #region Delete

        public void Delete(string sessionKey, View v)
        {
            commandFactory.Execute(ActionNames.Delete, this, sessionKey, v);
        }

        public void Delete(string sessionKey, ViewCurve vc)
        {
            commandFactory.Execute(ActionNames.Delete, this, sessionKey, vc);
        }

        public void Delete(string sessionKey, FormationPressureData fpd)
        {
            commandFactory.Execute(ActionNames.Delete, this, sessionKey, fpd);

            ObjectLoader ol = new ObjectLoader();
            ol.RefreshObject(sessionKey, fpd.WirelineRun);
        }

        public bool HasDeletePermission(string sessionKey, FormationPressureData fpd)
        {
            return commandFactory.CanExecute(ActionNames.Delete, this, sessionKey, fpd);

            //ObjectLoader ol = new ObjectLoader();
            //ol.RefreshObject(sessionKey, fpd.WirelineRun);
        }


        public void Delete(string sessionKey, SampleHydrocarbon fpd)
        {
            commandFactory.Execute(ActionNames.Delete, this, sessionKey, fpd);

            ObjectLoader ol = new ObjectLoader();
            ol.RefreshObject(sessionKey, fpd.SampleTable);
        }

        public void Delete(string sessionKey, SampleTable fpd)
        {
            commandFactory.Execute(ActionNames.Delete, this, sessionKey, fpd);

            ObjectLoader ol = new ObjectLoader();
            ol.RefreshObject(sessionKey, fpd.FormationPressureData);
        }

        public void Delete(string sessionKey, SampleGas fpd)
        {
            commandFactory.Execute(ActionNames.Delete, this, sessionKey, fpd);

            ObjectLoader ol = new ObjectLoader();
            ol.RefreshObject(sessionKey, fpd.SampleTable );
        }

        public void Delete(string sessionKey, SampleWaterFiltrateMud_Data fpd)
        {
            commandFactory.Execute(ActionNames.Delete, this, sessionKey, fpd);

            ObjectLoader ol = new ObjectLoader();
            ol.RefreshObject(sessionKey, fpd.SampleTable);
        }

        #endregion

        /// <summary>
        /// Refresh view and discard any changes has been made to the view object
        /// </summary>
        /// <param name="sessionKey"></param>
        /// <param name="view"></param>
        public void RefreshView(string sessionKey, View view)
        {
            ObjectLoader ol = new ObjectLoader();

            if (IsViewUnsaved(sessionKey, view))
                return;

            ol.RefreshObject(sessionKey, view);

            foreach (Text text in view.Texts)
                ol.RefreshObject(sessionKey, text);

            foreach (Gradient gradient in view.Gradients)
            {
                if (gradient.ID != Guid.Empty)
                    ol.RefreshObject(sessionKey, gradient);
            }


            foreach (Line line in view.Lines)
                ol.RefreshObject(sessionKey, line);

            if (view.Plots.Count > 0)
            {
                Plot plot = (Plot)view.Plots[0];

                ol.RefreshObject(sessionKey, plot);
                ol.RefreshObject(sessionKey, plot.XAxis);
                ol.RefreshObject(sessionKey, plot.YAxis);

                foreach (PlotSeries series in plot.PlotsSeries)
                    ol.RefreshObject(sessionKey, series);
            }
        }

        public static bool IsViewUnsaved(string sessionKey, View objView)
        {
            ObjectLoader ol = new ObjectLoader();
            return ol.Get<View>(sessionKey, objView.ID) == null;
        }

        public IList GetPretestResults()
        {
            IList results = new ArrayList();
            results.Add("Aborted");
            results.Add("Dry");
            results.Add("Not Valid");
            results.Add("Seal Failure");
            results.Add("Super Charged");
            results.Add("Tight");
            results.Add("Valid");
            return results;
        }

        #endregion

        # region Event Handlers
        public virtual void OnWellDeleting(WellEventArgs eventArgs)
        {
            if (WellDeleting != null)
            {
                WellDeleting(this, eventArgs);
            }
        }
        # endregion
    }
}
