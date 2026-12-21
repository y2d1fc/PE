using System;
using System.Windows.Forms;
using Microsoft.Practices.CompositeUI.SmartParts;
using RWeb.Infrastructure.Interface;
using Microsoft.Practices.CompositeUI;
using Microsoft.Practices.CompositeUI.Commands;
using Microsoft.Practices.CompositeUI.EventBroker;
using Infragistics.Win.UltraWinToolbars;
using RWeb.LogDataOnPE.Interface.Constants;
using RWeb6.BO.LogData;
using System.Collections.Generic;
using RWeb6.BO.WellData;
using RWeb.Infrastructure.Interface.Constants;
using RWeb6.UI.Windows.LogDataControlLib;
using RWeb.Infrastructure.Library.UI;
using RWeb6.FW.Templates;
using System.IO;
using System.Drawing;
using RWeb6.UI.Windows.ChartWorkspace;
using RWeb6.FormationPressure.UI;
using RWeb.Wireline.Interface;
using System.Collections;
using System.ComponentModel;
using RWeb6.BO.FormationPressure;
using RWeb6.BO.FormationPressure.GraphView;

namespace RWeb.LogDataOnPE
{
    public class LogDataRootWorkItemController : WorkItemController
    {
        //[EventPublication(Interface.Constants.EventTopicNames.TryAddCurve, PublicationScope.Global)]
        //public event EventHandler<AddCurveEventArgument> TryAddCurve;
        // publish identification of logdata root workitem
        [EventPublication(Interface.Constants.EventTopicNames.LogDataWorkItemCreated, PublicationScope.Global)]
        public event EventHandler<EventArgs<WorkItem>> LogDataWorkItemCreated;

        [EventPublication(Interface.Constants.EventTopicNames.StatusUpdate, PublicationScope.Global)]
        public event EventHandler<EventArgs<string>> UpdateStatus;

        [EventPublication(Interface.Constants.EventTopicNames.ChartPressureDataChanged, PublicationScope.Global)]
        public event EventHandler<EventArgs<PressureChart>> ChartPressureDataChanged;
        protected virtual void OnChartPressureDataChanged(PressureChart pc)
        {
            EventArgs<PressureChart> evrgs = new EventArgs<PressureChart>(pc);

            if (ChartPressureDataChanged != null)
                ChartPressureDataChanged(this, evrgs);

            if (MainWirelineRunChanged != null)
                MainWirelineRunChanged(this, new WirelineRunEventArgs(evrgs.Data.View.WirelineRun));
        }

        [EventPublication(Wireline.Interface.Constants.EventTopicNames.MainWirelineRunChanged, PublicationScope.Global)]
        public event EventHandler<WirelineRunEventArgs> MainWirelineRunChanged;


        //Add YFC 20260923 == Add Event Log Data Curves Selected
        [EventPublication(Interface.Constants.EventTopicNames.LogDataCurvesSelected, PublicationScope.Global)]
        public event EventHandler<EventArgs<List<Curve>>> LogDataCurvesSelected;
        protected virtual void OnLogDataCurvesSelected(EventArgs<List<Curve>> eventArgs)
        {
            if (LogDataCurvesSelected != null)
            {
                LogDataCurvesSelected(this, eventArgs);
            }
        }

        //Add YFC 20260923 == Add Event Curves Format
        [EventPublication(Interface.Constants.EventTopicNames.ChartFormatSelected, PublicationScope.Global)]
        public event EventHandler<EventArgs<Format>> ChartFormatSelected;
        protected virtual void OnChartFormatSelected(EventArgs<Format> eventArgs)
        {
            if (ChartFormatSelected != null)
            {
                ChartFormatSelected(this, eventArgs);
            }
        }

        ////Add YFC 20260923 == Add For Refresh Grid Curve View
        //[EventPublication(Interface.Constants.EventTopicNames.RefreshCurvesGrid, PublicationScope.Global)]
        //public event EventHandler RefreshCurvesGrid;
        //protected virtual void OnRefreshCurvesGrid()
        //{
        //    if (RefreshCurvesGrid != null)
        //    {
        //        RefreshCurvesGrid(this, new EventArgs());
        //    }
        //}


        private PopupMenuTool logDataMenu;
        const int LOG_CURVE_CHART_DEFAULT_WIDTH = 250;
        //const string BUTTON_CHANGE_SCALEMODE = "ChangeScaleMode";   //ARS-20130529

        public override void Run()
        {
            base.Run();
            createMenu();

            // create and run sub workitem controllers
            ControlledWorkItem<LasWorkItemController> lasWorkItem = WorkItem.WorkItems.AddNew<ControlledWorkItem<LasWorkItemController>>();
            lasWorkItem.Controller.Run();
            ControlledWorkItem<DBWorkItemController> dbWorkItem = WorkItem.WorkItems.AddNew<ControlledWorkItem<DBWorkItemController>>();
            dbWorkItem.Controller.Run();

            //the menu and toolbar visiblility depends on the state of workitem
            this.WorkItem.State.StateChanged += new EventHandler<StateChangedEventArgs>(State_StateChanged);
            this.WorkItem.Parent.State.StateChanged += new EventHandler<StateChangedEventArgs>(ParentWorkitem_State_StateChanged);
            checkParentWorkitemState();
           

            OnLogDataWorkItemCreated(new EventArgs<WorkItem>(this.WorkItem));
        }

        #region Workitem state changed handler

        private void State_StateChanged(object sender, StateChangedEventArgs e)
        {
            // update the command status when State of the workitem is changed
            checkWorkitemSate();
        }

        private void ParentWorkitem_State_StateChanged(object sender, StateChangedEventArgs e)
        {
            if (e.Key == "ActiveView")
                checkParentWorkitemState();
        }

        private void checkParentWorkitemState()
        {
            if (WorkItem.Parent.State["ActiveView"] == null)
                logDataMenu.SharedProps.Visible = false;
            else
                logDataMenu.SharedProps.Visible = true;
        }
        private void checkWorkitemSate()
        {
            object curves = WorkItem.State["selectedCurves"];
            if (curves == null)
                WorkItem.Commands[Interface.Constants.CommandNames.SaveFormat].Status = CommandStatus.Disabled;
            else
                WorkItem.Commands[Interface.Constants.CommandNames.SaveFormat].Status = CommandStatus.Enabled;
        }

        #endregion

        private void createMenu()
        {
            // Log data main menu
            logDataMenu = new PopupMenuTool(Interface.Constants.UIExtensionSiteNames.LogDataMenuDropdown);
            logDataMenu.SharedProps.Caption = "&Log Drawing";
            logDataMenu = WorkItem.Parent.UIExtensionSites[RWeb.PressureExplorer.Interface.Constants.UIExtensionSiteNames.PRESSURE_CHART_MENU]
                     .Add<PopupMenuTool>(logDataMenu);
            WorkItem.UIExtensionSites.RegisterSite(Interface.Constants.UIExtensionSiteNames.LogDataMenuDropdown, logDataMenu.Tools);
            WorkItem.UIExtensionSites.RegisterSite(Interface.Constants.UIExtensionSiteNames.LogDataMenu, logDataMenu);

            //// format menu
            //PopupMenuTool curveFormatMenu = new PopupMenuTool(Interface.Constants.UIExtensionSiteNames.FormatMenu);
            //curveFormatMenu.SharedProps.Caption = "&Format";
            //WorkItem.UIExtensionSites[Interface.Constants.UIExtensionSiteNames.LogDataMenuDropdown].Add<PopupMenuTool>(curveFormatMenu);
            //WorkItem.UIExtensionSites.RegisterSite(Interface.Constants.UIExtensionSiteNames.FormatMenu, curveFormatMenu.Tools);

            // new format button
            ButtonTool newFormat = new ButtonTool("NewFormat");
            newFormat.SharedProps.Caption = "&New Format";
            newFormat.SharedProps.AppearancesSmall.Appearance.Image = new Bitmap(GetType(), "Icon.new.gif");
            ButtonTool newFormatMenuItem = WorkItem.UIExtensionSites[Interface.Constants.UIExtensionSiteNames.LogDataMenuDropdown].Add<ButtonTool>(newFormat);
            ButtonTool newFormatOnToolbar = WorkItem.UIExtensionSites[PressureExplorer.Interface.Constants.UIExtensionSiteNames.PRESSURE_CHART_TOOLBAR_TOOLS].Add<ButtonTool>(newFormat);
            WorkItem.UIExtensionSites.RegisterSite(Interface.Constants.UIExtensionSiteNames.NewFormatMenuItem, newFormatMenuItem);
            newFormatOnToolbar.InstanceProps.IsFirstInGroup = true;
            WorkItem.Commands[Interface.Constants.CommandNames.NewFormat].AddInvoker(newFormat, "ToolClick");
            //checkWorkitemSate();

            // save format menu
            ButtonTool saveFormat = new ButtonTool("SaveFormat");
            saveFormat.SharedProps.Caption = "&Save Format";
            //saveFormat.SharedProps.AppearancesSmall.Appearance.Image = new Bitmap(GetType(), "Icon.savetemplate.png");
            saveFormat.SharedProps.AppearancesSmall.Appearance.Image = new Bitmap(GetType(), "Icon.save.gif");
            ButtonTool saveFormatMenuItem = WorkItem.UIExtensionSites[Interface.Constants.UIExtensionSiteNames.LogDataMenuDropdown].Add<ButtonTool>(saveFormat);
            ButtonTool saveFormatOnToolbar = WorkItem.UIExtensionSites[PressureExplorer.Interface.Constants.UIExtensionSiteNames.PRESSURE_CHART_TOOLBAR_TOOLS].Add<ButtonTool>(saveFormat);
            WorkItem.UIExtensionSites.RegisterSite(Interface.Constants.UIExtensionSiteNames.SaveFormatMenuItem, saveFormatMenuItem);
            WorkItem.Commands[Interface.Constants.CommandNames.SaveFormat].AddInvoker(saveFormat, "ToolClick");
            checkWorkitemSate();


            
        }

        #region Event publication/ subcription

        [EventSubscription(Interface.Constants.EventTopicNames.LogDataCurvesFromGridSelected, ThreadOption.UserInterface)]
        public void OnFromGridCurveSelected(object sender, EventArgs<List<Curve>> eventArgs)
        {
            List<Curve> seletedCurves = eventArgs.Data;
            seletedCurves[0].EventCurveFrom = "SelectedCurveGrid"; 

            //Setting for xml curve design awal
            Format format = FormatManager.LoadFormat(seletedCurves[0].XmlDataCurve);

            BindingList<CurveFormat> curFormatList = new BindingList<CurveFormat>(); 
            //Get curve format dari masing2 curve
            foreach (Curve curve in seletedCurves)
            {
                Format f = FormatManager.LoadFormat(curve.XmlDataCurve);
                curFormatList.Add(f.CurveFormats[0]);
            }

            format.CurveFormats = curFormatList;

            if (format != null)
            {
                IList<Guid> curveId = new List<Guid>();
                List<string> curveTypesInFormat = new List<string>();
                foreach (CurveFormat cf in format.CurveFormats)
                {
                    curveTypesInFormat.Add(cf.CurveType);
                    curveId.Add(cf.CurveID);
                }

                if (seletedCurves.Count != 0)
                {
                    OnLogDataCurvesSelected(new EventArgs<List<Curve>>(seletedCurves));
                    WorkItem.State["FormatForCurve"] = seletedCurves;
                    WorkItem.Parent.State["FormatForCurve"] = seletedCurves;
                    OnChartFormatSelected(new EventArgs<Format>(format));
                    //OnRefreshCurvesGrid(); //YFC 20260923 == Add Event To Refresh Curve Grid
                }
            }
            

            //RWeb6.BO.FormationPressure.GraphView.View view = (RWeb6.BO.FormationPressure.GraphView.View)WorkItem.Parent.State["ActiveView"];
            //if (view == null)
            //{
            //    MessageBox.Show("Please open a pressure view!");
            //    return;
            //}
            //onUpdateStatus("Loading Curve....");


            //IWorkspace chartArrayWorkspace = getActiveChartArrayWorkspace();
            //WorkItem.State["selectedCurves"] = seletedCurves;


            //AddCurveEventArgument acea = new AddCurveEventArgument(seletedCurves);
            //acea.PressureViewID = view.UniqueViewID.ToString();
            //// empty guid means "load las file", else means "load curve template"
            //acea.TemplateID = sender as LoadFormatViewPresenter == null ? new Guid().ToString() : (sender as LoadFormatViewPresenter).TemplateID;


            ////TryAddCurve(this, acea);

            //if (!acea.Handled)
            //{
            //    string pressureChartSmartpartID = PressureExplorer.Interface.Constants.SmartPartID.GetPressureChartID(view.UniqueViewID.ToString());
            //    IChart pressureChart = (IChart)WorkItem.Parent.SmartParts[pressureChartSmartpartID];

            //    onUpdateStatus("Opening Logdata Curve Chart...");

            //    string newCurveChartID = getNewCurveChartSmartpartID(view.UniqueViewID);
            //    CurveChart curveChart = WorkItem.SmartParts.AddNew<CurveChart>(newCurveChartID);
            //    curveChart.ID = newCurveChartID;
            //    // needed to find out if curve template was loaded
            //    curveChart.TemplateID = acea.TemplateID;

            //    // move left, move right command
            //    WorkItem.Commands[curveChart.ID + "_MoveLeft"].ExecuteAction += MoveCurveChart;
            //    WorkItem.Commands[curveChart.ID + "_MoveRight"].ExecuteAction += MoveCurveChart;

            //    ChartSmartpartInfo smartpartInfo = new ChartSmartpartInfo();

            //    //set the default Y axis min/max and increment
            //    curveChart.YAxis.Maximum = pressureChart.YAxis.Maximum;
            //    curveChart.YAxis.Minimum = pressureChart.YAxis.Minimum;
            //    curveChart.YAxis.Increment = pressureChart.YAxis.Increment;
            //    smartpartInfo.Order = 0;
            //    smartpartInfo.Width = LOG_CURVE_CHART_DEFAULT_WIDTH;

            //    chartArrayWorkspace.Show(curveChart, smartpartInfo);
            //    checkCommandStatus();
            //}
            //onUpdateStatus("Ready");

            //OnChartPressureDataChanged((PressureChart)WorkItem.Parent.State["ActivePressureChart"]);
        }


        [EventSubscription(Interface.Constants.EventTopicNames.LogDataCurvesSelected, ThreadOption.UserInterface)]
        public void OnCurveSelected(object sender, EventArgs<List<Curve>> eventArgs)
        {
            List<Curve> seletedCurves = eventArgs.Data;


            RWeb6.BO.FormationPressure.GraphView.View view = (RWeb6.BO.FormationPressure.GraphView.View)WorkItem.Parent.State["ActiveView"];
            if (view == null)
            {
                MessageBox.Show("Please open a pressure view!");
                return;
            }
            onUpdateStatus("Loading Curve....");

            RWeb6.BO.FormationPressure.GraphView.ViewAttribute viewAttribute = (RWeb6.BO.FormationPressure.GraphView.ViewAttribute)view.ExtendedAttributes[0];
            //MessageBox.Show(viewAttribute.XAxisMax.ToString()); 

            IWorkspace chartArrayWorkspace = getActiveChartArrayWorkspace();
            WorkItem.State["selectedCurves"] = seletedCurves;


            AddCurveEventArgument acea = new AddCurveEventArgument(seletedCurves);
            acea.PressureViewID = view.UniqueViewID.ToString();
            // empty guid means "load las file", else means "load curve template"
            acea.TemplateID = sender as LoadFormatViewPresenter == null ? new Guid().ToString() : (sender as LoadFormatViewPresenter).TemplateID;


            //TryAddCurve(this, acea);

            if (!acea.Handled)
            {
                string pressureChartSmartpartID = PressureExplorer.Interface.Constants.SmartPartID.GetPressureChartID(view.UniqueViewID.ToString());
                IChart pressureChart = (IChart)WorkItem.Parent.SmartParts[pressureChartSmartpartID];

                onUpdateStatus("Opening Logdata Curve Chart...");

                string newCurveChartID = getNewCurveChartSmartpartID(view.UniqueViewID);
                CurveChart curveChart = WorkItem.SmartParts.AddNew<CurveChart>(newCurveChartID);
                
                curveChart.ID = newCurveChartID;
                // needed to find out if curve template was loaded
                curveChart.TemplateID = acea.TemplateID;

                // move left, move right command
                WorkItem.Commands[curveChart.ID + "_MoveLeft"].ExecuteAction += MoveCurveChart;
                WorkItem.Commands[curveChart.ID + "_MoveRight"].ExecuteAction += MoveCurveChart;

                ChartSmartpartInfo smartpartInfo = new ChartSmartpartInfo();

                //set the default Y axis min/max and increment
                curveChart.YAxis.Maximum = pressureChart.YAxis.Maximum;
                curveChart.YAxis.Minimum = pressureChart.YAxis.Minimum;
                curveChart.YAxis.Increment = pressureChart.YAxis.Increment;

                smartpartInfo.Order = 0;
                smartpartInfo.Width = LOG_CURVE_CHART_DEFAULT_WIDTH;

                

                chartArrayWorkspace.Show(curveChart, smartpartInfo);
                if (view.EventCurveFrom == null)
                {
                    CurveChartPresenter curvePresenter = curveChart.Presenter;
                    curveChart.Format = curvePresenter.UpdateLogCurveFromDB(curvePresenter, curveChart.Format);
                    curvePresenter.AddViewCurve(curvePresenter, curveChart.Format, view);


                }

                checkCommandStatus();

                if (view.EventCurveFrom == "LogCurveNew")
                {
                    CurveChartPresenter curvePresenter = curveChart.Presenter;
                    curveChart.Format.GroupLogId = Guid.NewGuid();
                    curvePresenter.UpdateLogCurveXMLData(curvePresenter, curveChart.Format);
                    curvePresenter.AddViewCurve(curvePresenter, curveChart.Format, view);
                }
                
                
                //string _sessionKey = "CurveSessionKey";
                //RWeb6.UI.Windows.LogDataControlLib.Format formatTemplate = (RWeb6.UI.Windows.LogDataControlLib.Format)curveChart.Format;
                //////Disini untuk simpan relatinship dan log curve
                //foreach (CurveFormat curveFormat in curveChart.Format.CurveFormats)
                //{
                //    Curve curveLog = curvePresenter.GetLogCurveByID(_sessionKey, curveFormat.CurveID);
                //    RWeb6.UI.Windows.LogDataControlLib.Format formatCurve = formatTemplate;
                //    BindingList<CurveFormat> curveFormatList = new BindingList<CurveFormat>();
                //    curveFormatList.Add(curveFormat);
                //    formatCurve.CurveFormats = curveFormatList;
                //    curveLog.XmlDataCurve = FormatManager.SaveFormat(formatCurve).ToString();

                //    curvePresenter.Save(_sessionKey, curveLog);
                //    ////OnRefreshCurvesGrid(); 
                //    if (view.CurveIdList == null)
                //        view.CurveIdList = new List<Guid>();

                //    if (view.LogCurveList == null)
                //        view.LogCurveList = new List<Curve>();

                //    view.CurveIdList.Add(curveFormat.CurveID);
                //    view.LogCurveList.Add(curveLog);
                //}

                
                 
            }
            onUpdateStatus("Ready");

            OnChartPressureDataChanged((PressureChart)WorkItem.Parent.State["ActivePressureChart"]);
        }

        void Presenter_UpdateCurveIdListView(object sender, EventArgs<CurveChart> e)
        {
            
        }

        [EventSubscription(Interface.Constants.EventTopicNames.CurveChartDefaultWidth, ThreadOption.UserInterface)]
        public void OnCurveChartDefaultWidth(object sender, EventArgs<CurveChart> eventArgs)
        {
            ChartSmartpartInfo smartpartInfo = new ChartSmartpartInfo();
            smartpartInfo.Order = null;
            smartpartInfo.Width = LOG_CURVE_CHART_DEFAULT_WIDTH;
            IWorkspace activeChartArrWorkspace = getActiveChartArrayWorkspace();
            activeChartArrWorkspace.ApplySmartPartInfo(eventArgs.Data, smartpartInfo);
        }

        //ARS-20130529
        //bool isLogaritmicScale = false;
        [EventSubscription(Interface.Constants.EventTopicNames.CurveChartChangeScaleMode, ThreadOption.UserInterface)]
        public void OnCurveChartChangeScaleMode(object sender, EventArgs<CurveChart> eventArgs)
        {
            CurveChart curveChart = eventArgs.Data;
            LogCurveChart logCurveChart = curveChart.LogCurveChart;
            //string contextMenuCaption = string.Empty;

            if (logCurveChart != null)
            {
                logCurveChart.Logarithmic = !logCurveChart.Logarithmic;
                curveChart.RefreshContextMenuCaption();

            }
            //if (logCurveChart != null)
            //{
            //    logCurveChart.Logarithmic = !logCurveChart.Logarithmic;

            //    if (!logCurveChart.Logarithmic)
            //        contextMenuCaption = "Change to &Logarithmic Scale";
            //    else
            //        contextMenuCaption = "Change to &Linear Scale";

            //    curveChart.ContextMenuPopup.Tools[BUTTON_CHANGE_SCALEMODE].SharedProps.Caption = contextMenuCaption;
            //}
            
        }
        //end of ARS-20130529


        [EventSubscription(Interface.Constants.EventTopicNames.UpdateCurveIdListView, ThreadOption.UserInterface)]
        public void OnUpdateCurveIdListView(object sender, EventArgs<CurveChart> eventArgs)
        {
            RWeb6.BO.FormationPressure.GraphView.View view = (RWeb6.BO.FormationPressure.GraphView.View)WorkItem.Parent.State["ActiveView"];
            CurveChart curveChart = eventArgs.Data;
            CurveChartPresenter curvePresenter = curveChart.Presenter;
            string sessionKey = Guid.NewGuid().ToString();


            

            foreach (CurveFormat curveFormat in curveChart.Format.CurveFormats)
            {
                Curve curveLog = curvePresenter.GetLogCurveByID(sessionKey, curveFormat.CurveID);

                Curve curveToRemove = null;

                foreach (Curve curve in view.LogCurveList)
                {
                    if (curve.CurveID == curveLog.CurveID)
                    {
                        curveToRemove = curve;
                        break;
                    }
                }

                //if (curveToRemove != null)
                //{
                //    FormationPressureFacade ffacade = new FormationPressureFacade();
                //    IList getViewCurveList = ffacade.GetAllViewCurveByCurveId(sessionKey, curveToRemove.CurveID);
                //    foreach (ViewCurve viewCurveRemove in getViewCurveList)
                //    {
                //        // Hapus dari collection parent terlebih dahulu
                //        if (view.ViewCurve != null)
                //        {
                //            view.ViewCurve.Remove(viewCurveRemove);
                //        }

                //        // Jika all-delete-orphan berfungsi untuk relasi ini,
                //        // penghapusan child dilakukan oleh NHibernate saat flush.
                //        // Tidak perlu memanggil Delete() lagi.
                //    }

                //    view.LogCurveList.Remove(curveToRemove);
                //}

                if (curveToRemove != null)
                {
                    FormationPressureFacade ffacade = new FormationPressureFacade();
                    IList getViewCurveList = ffacade.GetAllViewCurveByView(sessionKey, view.ID); //  curveToRemove.CurveID);
                    if (getViewCurveList.Count > 0)
                    {
                        foreach (ViewCurve viewCurveRemove in getViewCurveList)
                        {
                            if (viewCurveRemove.CurveId == curveToRemove.CurveID)
                                ffacade.Delete(sessionKey, viewCurveRemove);
                        }
                    }

                    view.LogCurveList.Remove(curveToRemove);
                    //view.ViewCurve.Remove(curveToRemove);
                }

                //view.LogCurveList.Remove(curveLog);
            }
        }

        protected virtual void OnLogDataWorkItemCreated(EventArgs<WorkItem> eventArgs)
        {
            if (LogDataWorkItemCreated != null)
            {
                LogDataWorkItemCreated(this, eventArgs);
            }
        }

        private void onUpdateStatus(string status)
        {
            if (UpdateStatus != null)
                UpdateStatus(this, new EventArgs<string>(status));
        }

        #endregion

        #region private methods


        private void MoveCurveChart(object sender, EventArgs e)
        {
            ChartArrWorkspace workspace = getActiveChartArrayWorkspace();
            if (workspace == null)
                return;
            string chartId = string.Empty;
            string commandName = ((Command)sender).Name;
            ChartArrWorkspace.MoveOption option = 0;
            if (commandName.EndsWith("_MoveLeft"))
            {
                option = ChartArrWorkspace.MoveOption.Left;
                chartId = commandName.Remove(commandName.Length - "_MoveLeft".Length);
            }
            else if (commandName.EndsWith("_MoveRight"))
            {
                option = ChartArrWorkspace.MoveOption.Right;
                chartId = commandName.Remove(commandName.Length - "_MoveRight".Length);
            }
            else
                return;

            IChart chart = (IChart)WorkItem.SmartParts[chartId];
            if (chart == null)
                return;
            workspace.MoveChart(chart, option);
            checkCommandStatus();
        }

        private void checkCommandStatus()
        {
            ChartArrWorkspace workspace = getActiveChartArrayWorkspace();

            foreach (IChart chart in workspace.SmartParts)
            {
                CurveChart curveChart = chart as CurveChart;

                if (curveChart == null)
                    continue;

                WorkItem.Commands[curveChart.ID + "_MoveLeft"].Status = workspace.LeftChart == chart ? CommandStatus.Disabled : CommandStatus.Enabled;
                WorkItem.Commands[curveChart.ID + "_MoveRight"].Status = workspace.RightChart == chart ? CommandStatus.Disabled : CommandStatus.Enabled;
            }
        }


        private ChartArrWorkspace getActiveChartArrayWorkspace()
        {
            // the chartArray workspace is named by the id of the view in pressureChart
            RWeb6.BO.FormationPressure.GraphView.View view = (RWeb6.BO.FormationPressure.GraphView.View)WorkItem.Parent.State["ActiveView"];
            return view == null ? null : (ChartArrWorkspace) WorkItem.Workspaces[view.UniqueViewID.ToString()];
        }

        // Curve chart ID syntax is "viewID_CurveChart_{Seq}"
        // {Seq} is calculated by getting the biggest {Seq} (from visible curve charts) then add 1
        private string getNewCurveChartSmartpartID(Guid viewID)
        {
            int biggestNumber = 0;
            foreach (KeyValuePair<string, object> smartpart in WorkItem.SmartParts)
            {
                if (smartpart.Value is CurveChart &&
                    smartpart.Key.Substring(0, 36) == viewID.ToString() &&
                    biggestNumber < Convert.ToInt16(smartpart.Key.Substring(smartpart.Key.Length - 1, 1)))
                {
                    biggestNumber = Convert.ToInt16(smartpart.Key.Substring(smartpart.Key.Length - 1, 1));
                }
            }

            return string.Format("{0}_CurveChart_{1}", viewID.ToString(), biggestNumber + 1);
        }

        #endregion


    }

    public class AddCurveEventArgument : EventArgs<List<Curve>>
    {
        private bool handled = false;
        private string handledBy;
        private string pressureViewID;
        private string templateID;

        public AddCurveEventArgument(List<Curve> data) : base(data) { }

        public string PressureViewID
        {
            get { return pressureViewID; }
            set { pressureViewID = value; }
        }

        public string HandledBy
        {
            get { return handledBy; }
            set { handledBy = value; }
        }

        public bool Handled
        {
            get { return handled; }
            set { handled = value; }
        }

        
        public string TemplateID
        {
            get { return templateID; }
            set { templateID = value; }
        }
    }
}
