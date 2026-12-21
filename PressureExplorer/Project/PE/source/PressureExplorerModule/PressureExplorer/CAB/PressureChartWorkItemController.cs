using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading;
using System.Windows.Forms;
using FW.Persistence.Interface;
using Microsoft.Practices.CompositeUI;
using Microsoft.Practices.CompositeUI.Commands;
using Microsoft.Practices.CompositeUI.EventBroker;
using Microsoft.Practices.CompositeUI.SmartParts;
using Microsoft.Practices.ObjectBuilder;

using Infragistics.Win.UltraWinTabbedMdi;
using Infragistics.Practices.CompositeUI.WinForms;

using RWeb.FormationPressure.Interface;
using RWeb.Infrastructure.Interface;
using RWeb.Infrastructure.Interface.Constants;
using RWeb.Infrastructure.Security.RWeb6Security;
using RWeb.Infrastructure.Unit;
using RWeb.Infrastructure.Unit.Interface;
using RWeb6.FormationPressure.Interface;
using RWeb6.UI.Windows.FormationPressure;
using CommandNames = RWeb.FormationPressure.Interface.Constants.CommandNames;
using RWeb.PressureExplorer.Views;
using RWeb6.BO.FormationPressure;
using RWeb6.BO.Wireline;
using BOView = RWeb6.BO.FormationPressure.GraphView.View;
using RWeb6.FormationPressure.UI;
using RWeb6.FW.Units;
using RWeb6.FW.Persistence;
using RWeb6.UI.Windows.Base;
using RWeb6.UI.Windows.PressureExplorer;
using RWeb.Wireline.Interface;
using RWeb6.BO.FormationPressure.GraphView;
using RWeb.Wireline.UI;
using RWeb6.BO.WellData;
using RWeb.Infrastructure.Module.Constants;
using System.Collections.Specialized;
using System.Xml.Serialization;
using System.IO;
using RWeb6.FW.Administration;
using RWeb.WellData.Interface;
using log4net;
using RWeb6.UI.Windows.ChartWorkspace;
using System.Diagnostics;
using RWeb.Wireline.Views.RunSelectorView;
using RWeb6.BO.LogData;
using RWeb6.UI.Windows.LogDataControlLib;  //ARS-20120228

//ARS-Task38
//using RWeb.Infrastructure.Security.Authentication.Interface;
//using RWeb.Infrastructure.Security.Authorization.Interface;
//using System.Security.Principal;

namespace RWeb.PressureExplorer
{
    public class PressureChartWorkItemController : WorkItemController
    {
        #region Logging
        //ARS-20120103
        private static readonly ILog logger = LogManager.GetLogger(typeof(PressureChartWorkItemController));
        #endregion

        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private static readonly string layoutSettingFilePath = RWebSettings.CommonAppDataPath + "\\RecentView.xml";

        #region Event Publication

        [EventPublication(RWeb.LogDataOnPE.Interface.Constants.EventTopicNames.LogDataCurvesFromGridSelected, PublicationScope.Global)]
        public event EventHandler<EventArgs<List<Curve>>> LogDataCurvesFromGridSelected;

        [EventPublication(EventTopicNames.PressureChartActivated, PublicationScope.Global)]
        public event EventHandler<EventArgs<PressureChart>> PressureChartActivated;

        [EventPublication(EventTopicNames.PressureChartClosing, PublicationScope.Global)]
        public event EventHandler<EventArgs<PressureChart>> PressureChartClosing;

        [EventPublication(EventTopicNames.PressureViewSelected, PublicationScope.Global)]
        public event EventHandler<ViewEventArgs> PressureViewSelected;

        [EventPublication(EventTopicNames.PressureViewSaved, PublicationScope.Global)]
        public event EventHandler<ViewEventArgs> PressureViewSaved;

        //ini PressureChartWorkItemController.ChartPressureDataChanged (WorkItemController)
        [EventPublication(EventTopicNames.ChartPressureDataChanged, PublicationScope.Global)]
        public event EventHandler<EventArgs<PressureChart>> ChartPressureDataChanged;

        [EventPublication(Wireline.Interface.Constants.EventTopicNames.SelectedRunsChanged, PublicationScope.Global)]
        public event EventHandler<WirelineRunsEventArgs> SelectedRunsChanged;

        [EventPublication(Wireline.Interface.Constants.EventTopicNames.MainWirelineRunChanged, PublicationScope.Global)]
        public event EventHandler<WirelineRunEventArgs> MainWirelineRunChanged;

        ////YFC 20260408 Add Event for LWD
        //[EventPublication(Wireline.Interface.Constants.EventTopicNames.SelectedLWDRunsChanged, PublicationScope.Global)]
        //public event EventHandler<LWDRunEventArgs> SelectedLWDRunsChanged;

        ////YFC 20260408 Add Event for LWD
        //[EventPublication(Wireline.Interface.Constants.EventTopicNames.MainLWDRunChanged, PublicationScope.Global)]
        //public event EventHandler<LWDRunEventArgs> MainLWDRunChanged;



        [EventPublication(Interface.Constants.EventTopicNames.UnitSystemChanged, PublicationScope.Global)]
        public event EventHandler<UnitSystemEventArgs> UnitSystemChanged;

        #endregion

        #region Private Members

        private ChartToolBarToolsManager toolsManager;
        //private RunSelectorView wirelineSelector;
        private UltraMdiTabWorkspace mdiTabWorkspace;
        private OpenDialog openDialog;

        ////YFC Example Buat Command Handler
        //[CommandHandler("GradientTester")]
        //private RWeb.PressureExplorer.UI.GradientReferenceDialog gradientLoadTester;

        private readonly IUnitService unitService;
        private bool isNotTerminating = true;



        private const string RUNTYPELWD = "LWD";
        private const string RUNTYPEWIRELINE = "WR";

        private const string ACTIVE_VIEW = "ActiveView";
        private const string ACTIVE_PRESSURECHART = "ActivePressureChart";
        private const string CLOSED_VIEW = "DeletedView";
        private bool isCancelSave;
        private int maxRun = 0;
        private ArrayList viewList = new ArrayList();
        private ArrayList runList = new ArrayList();

        // key is ViewID, value is object of RecentViewInfo
        private OrderedDictionary recentView = new OrderedDictionary();

        #endregion

        [InjectionConstructor]
        public PressureChartWorkItemController([ServiceDependency] IUnitService unitService)
        {
            this.unitService = unitService;
        }

        public override void Run()
        {
            base.Run();
            InitializeToolBar();
            mdiTabWorkspace = (UltraMdiTabWorkspace)WorkItem.Workspaces[WorkspaceNames.ContentWorkspace];
            mdiTabWorkspace.SmartPartActivated += TabWorkspace_SmartPartActivated;
            mdiTabWorkspace.SmartPartClosing += TabWorkspace_SmartPartClosing;
            mdiTabWorkspace.TabClosed += TabWorkspace_TabClosed;

            //AS
            //for test
            WorkItem.SmartParts.Added += new EventHandler<Microsoft.Practices.CompositeUI.Utility.DataEventArgs<object>>(SmartParts_Added);
            WorkItem.SmartParts.Removed += new EventHandler<Microsoft.Practices.CompositeUI.Utility.DataEventArgs<object>>(SmartParts_Removed);
            //end for test

            refreshToolBar();

            openDialog = WorkItem.Items.AddNew<OpenDialog>();

            ////YFC Example Buat Command Handler
            //[CommandHandler("GradientTester")]
            //gradientLoadTester = WorkItem.Items.AddNew<RWeb.PressureExplorer.UI.GradientReferenceDialog>(); 



            showNewView();
            recentView = deserializeRecentView();
        }


        void SmartParts_Removed(object sender, Microsoft.Practices.CompositeUI.Utility.DataEventArgs<object> e)
        {
            //ARS
            ;
        }

        string newSmartPartId = string.Empty;
        void SmartParts_Added(object sender, Microsoft.Practices.CompositeUI.Utility.DataEventArgs<object> e)
        {
            //ARS
            PressureChartView pcv = (e.Data as PressureChartView);
            if (pcv != null)
            {
                ;
            }
            else
            {
                PressureChart pc = (e.Data as PressureChart);
                string smartPartID = Interface.Constants.SmartPartID.GetPressureChartID(pc.View.UniqueViewID.ToString());
                newSmartPartId = smartPartID;
            }
            ;
        }

        #region Event handlers

        [EventSubscription(RWeb.Infrastructure.Interface.Constants.EventTopicNames.ApplicationShuttingDown, ThreadOption.UserInterface)]
        public void OnApplicationShuttingDown(object sender, CancelEventArgs<Object> eventArgs)
        {
            //closing views here

            ArrayList viewList = new ArrayList();

            foreach (KeyValuePair<string, object> akb in WorkItem.SmartParts)
            {
                PressureChartView chartView = (akb.Value as PressureChartView);
                if (chartView == null)
                {
                    continue;
                }
                //can't close directly here, will interfere with the loop count!
                viewList.Add(chartView);

            }

            foreach (PressureChartView pcv in viewList)
            {
                try
                {
                    mdiTabWorkspace.Close(pcv);
                }
                catch (Exception ex)
                {
                    //log any error we found!
                    log.Error(ex);
                }

            }

            if (WorkItem.SmartParts.Count > 0)
            {
                //if one still open, that mean somebody press cancel during save dialog!
                eventArgs.Cancel = true;
            }
        }

        private void TabWorkspace_SmartPartClosing(object sender, WorkspaceCancelEventArgs e)
        {
            PressureChartView chartView = e.SmartPart as PressureChartView;

            if (chartView == null || chartView.PressureChart == null)
                return;

            BOView closedView = WorkItem.State[CLOSED_VIEW] as BOView;
            BOView view = chartView.PressureChart.View;

            if (view == closedView)
            {
                WorkItem.State[CLOSED_VIEW] = null;
            }
            else
            {
                if (chartView.PressureChart.IsDirty && !isCancelSave)
                {
                    if (hasSavePermission(view, chartView.SessionKey))
                    {
                        DialogResult dialog = SaveConfirmationDialog.ShowDialog(view.Description, isNotTerminating);

                        if (dialog == DialogResult.Cancel)
                        {
                            e.Cancel = true;
                            return;
                        }
                        if (dialog == DialogResult.OK)
                        {
                            if (!saveView(chartView, false))
                            {
                                e.Cancel = true;
                                return;
                            }
                        }
                        else
                        {
                            try
                            {
                                DoNotSaveView(view, chartView, chartView.SessionKey);
                            }
                            catch (RWeb5AuthorizationException rex)
                            {
                                log.Warn(rex.Message);
                            }
                            catch (Exception ex)
                            {
                                ErrorDialog.ShowErrorDialog(ex, log);
                            }
                        }
                    }
                    else
                    {
                        // if chart dirty and no save permission
                        DialogResult dialog = MessageBox.Show("You do not have permission to perform command \"Save\" on object \"PressureChartView\" of module \""
                            + "PressureExplorer\". Do you want to discard the changes? ", "Discard Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (dialog == DialogResult.Yes)
                        {
                            try
                            {
                                DoNotSaveView(view, chartView, chartView.SessionKey);
                            }
                            catch (RWeb5AuthorizationException rex)
                            {
                                log.Warn(rex.Message);
                            }
                            catch (Exception ex)
                            {
                                ErrorDialog.ShowErrorDialog(ex, log);
                            }
                        }
                        else
                        {
                            e.Cancel = true;
                            return;
                        }
                    }
                }
            }

            WorkItem.SmartParts.Remove(chartView);
            OnPressureChartClosing(new EventArgs<PressureChart>(chartView.PressureChart));
        }

        private void setFocusAtTheNewLoadedTab()
        {
            //ARS-20110520
            //fixed for issue: new loaded view not focused automatically
            if (mdiTabWorkspace.TabGroups.Count > 0)
            {
                int tabGroupIndex = mdiTabWorkspace.ActiveTab.TabGroup.Index;
                int tabCount = mdiTabWorkspace.TabGroups[tabGroupIndex].Tabs.Count;
                MdiTab newTab = mdiTabWorkspace.TabGroups[tabGroupIndex].Tabs[tabCount - 1];
                newTab.Reposition(newTab, Infragistics.Win.UltraWinTabbedMdi.MdiTabPosition.First);
                mdiTabWorkspace.TabGroups[tabGroupIndex].SelectedTab = newTab;
            }
            //end of ARS-20110520
        }

        private void TabWorkspace_SmartPartActivated(object sender, WorkspaceEventArgs e)
        {
            PressureChartView chartView = e.SmartPart as PressureChartView;

            if (chartView != null)
            {
                WorkItem.State[ACTIVE_PRESSURECHART] = chartView.PressureChart;
                WorkItem.State[ACTIVE_VIEW] = chartView.PressureChart.View;

                PressureDataGrid.DataPressureGlobalList = chartView.PressureChart.View.PressureDataList; //YFC 20140414

                RWeb6.FormationPressure.UI.PressureChartZones.ChangePretestData = true; //YFC 20140519

                OnPressureChartActivated(new EventArgs<PressureChart>(chartView.PressureChart));

                if (unitService.UnitSystem != chartView.PressureChart.View.UnitSystem)
                {
                    unitService.UnitSystem = chartView.PressureChart.View.UnitSystem;
                    OnUnitSystemChanged(new UnitSystemEventArgs(unitService.UnitSystem, chartView));
                }
            }
            else
            {
                WorkItem.State[ACTIVE_PRESSURECHART] = null;
                WorkItem.State[ACTIVE_VIEW] = null;
                OnPressureChartActivated(new EventArgs<PressureChart>(null));
            }

            refreshToolBar();
        }

        private void TabWorkspace_TabClosed(object sender, MdiTabEventArgs e)
        {
            if (getActivePressureChartView() == null)
            {
                WorkItem.State[ACTIVE_VIEW] = null;
                WorkItem.State[ACTIVE_PRESSURECHART] = null;
                OnPressureChartActivated(new EventArgs<PressureChart>(null));
                refreshToolBar();
            }
        }

        #endregion

        #region Methods

        private void DoNotSaveView(BOView view, PressureChartView chartView, string sessionKey)
        {
            new FormationPressureFacade().RefreshView(sessionKey, view);
            mdiTabWorkspace.Hide(chartView);
        }

        private bool hasSavePermission(BOView view, string sessionKey)
        {
            return new FormationPressureFacade().HasSavePermission(sessionKey, view);
        }

        protected virtual void OnPressureViewSelected(ViewEventArgs eventArgs)
        {
            if (PressureViewSelected != null)
            {
                PressureViewSelected(this, eventArgs);
            }
        }

        protected virtual void OnPressureViewSaved(ViewEventArgs eventArgs)
        {
            WorkItem.EventTopics[EventTopicNames.PressureViewSaved].RemoveSubscription(this, "OnPressureViewSaved");

            if (PressureViewSaved != null)
            {
                PressureViewSaved(this, eventArgs);

                if (MainWirelineRunChanged != null)
                {
                    FormationPressureFacade facade = new FormationPressureFacade();
                    string _sessionKey = Guid.NewGuid().ToString();
                    BOView _view = facade.GetViewByID(_sessionKey, eventArgs.ViewID);
                    MainWirelineRunChanged(this, new WirelineRunEventArgs(_view.WirelineRun));
                    SessionManager.GetInstance().CloseSession(_sessionKey);
                }
            }

            WorkItem.EventTopics[EventTopicNames.PressureViewSaved].AddSubscription(this, "OnPressureViewSaved", WorkItem, ThreadOption.UserInterface);
        }

        public virtual void OnPressureChartRefresh(EventArgs<PressureChart> eventArgs)
        {
            if (PressureChartActivated != null)
            {
                PressureChartActivated(this, eventArgs);
            }

            if (SelectedRunsChanged != null)
            {
                if (eventArgs.Data != null)
                    SelectedRunsChanged(this, new WirelineRunsEventArgs(eventArgs.Data.View.WirelineRuns));
                else
                    SelectedRunsChanged(this, new WirelineRunsEventArgs());
            }

            if (MainWirelineRunChanged != null)
            {
                if (eventArgs.Data != null)
                    MainWirelineRunChanged(this, new WirelineRunEventArgs(eventArgs.Data.View.WirelineRun));
                else
                    MainWirelineRunChanged(this, WirelineRunEventArgs.EmptyArgs);
            }
        }

        protected virtual void OnPressureChartActivated(EventArgs<PressureChart> eventArgs)
        {
            if (PressureChartActivated != null)
            {
                PressureChartActivated(this, eventArgs);
            }

            if (SelectedRunsChanged != null)
            {
                if (eventArgs.Data != null)
                    SelectedRunsChanged(this, new WirelineRunsEventArgs(eventArgs.Data.View.WirelineRuns));
                else
                    SelectedRunsChanged(this, new WirelineRunsEventArgs());
            }

            if (MainWirelineRunChanged != null)
            {
                if (eventArgs.Data != null)
                    MainWirelineRunChanged(this, new WirelineRunEventArgs(eventArgs.Data.View.WirelineRun));
                else
                    MainWirelineRunChanged(this, WirelineRunEventArgs.EmptyArgs);
            }
        }

        protected virtual void OnPressureChartClosing(EventArgs<PressureChart> eventArgs)
        {
            if (PressureChartClosing != null)
            {
                PressureChartClosing(this, eventArgs);
            }
        }

        


        protected virtual void OnChartPressureDataChanged(PressureChart pc, string typeRun)
        {
            EventArgs<PressureChart> evrgs = new EventArgs<PressureChart>(pc);

            if (ChartPressureDataChanged != null)
                ChartPressureDataChanged(this, evrgs);

            if (MainWirelineRunChanged != null)
                MainWirelineRunChanged(this, new WirelineRunEventArgs(evrgs.Data.View.WirelineRun));

            //if (MainLWDRunChanged != null)
            //    MainLWDRunChanged(this, new LWDRunEventArgs(evrgs.Data.View.LWDRun));

        }

        protected virtual void OnUnitSystemChanged(UnitSystemEventArgs eventArgs)
        {
            WorkItem.EventTopics[EventTopicNames.UnitSystemChanged].RemoveSubscription(this, "OnUnitSystemChanged");

            if (UnitSystemChanged != null)
            {
                UnitSystemChanged(this, eventArgs);
            }

            WorkItem.EventTopics[EventTopicNames.UnitSystemChanged].AddSubscription(this, "OnUnitSystemChanged", WorkItem, ThreadOption.UserInterface);
        }

        /// <summary>
        /// show view for give view ID,
        /// if already loaded the the view obj, it is better use ShowView(BOView) instead
        /// </summary>
        /// <param name="viewID"></param>
        protected virtual void ShowView(Guid viewID)
        {
            LWDRun  lwdRun = null;
            FormationPressureFacade fpf = new FormationPressureFacade();
            BOView view;
            bool viewExists = true;

            // pcView is not null if view is opened
            PressureChartView pcView = FindPressureChartView(viewID, out view);// try to find Pressure Chart View

            if (pcView == null) // if can not find the Pressure Chart view or ViewID == Empty
            {
                //pcView = getActivePressureChartView();  // getActivePressureChartView();  //WorkItem.SmartParts.AddNew<PressureChartView>();//add new pressure Chart view  //
                //WorkItem.SmartParts.Remove(pcView);
                pcView = WorkItem.SmartParts.AddNew<PressureChartView>();


                // view does exist and but not opened yet
                if (viewID != Guid.Empty) // load the view
                {
                    try
                    {
                        view = fpf.GetViewByID(pcView.SessionKey, viewID);
                        //YFC 20260430 ==
                        if (view.WirelineRun.RunType == "LWD")
                        {
                            WirelineFacade wirelineFacade = new WirelineFacade();
                            lwdRun = wirelineFacade.GetLWDRunByID(pcView.SessionKey, view.WirelineRun.ID);
                            
                            
                            view.LWDRun = lwdRun;
                            view.WirelineRun.LWDRun = lwdRun;
                        }
                        

                    }
                    catch (RWeb5AuthorizationException rex)
                    {
                        log.Warn(rex.Message);
                    }
                }



                if (view != null)
                {
                    try
                    {
                        // throws lazy initialize exception when column XAxisID or YAxisID in table WLPView_Plot
                        // can't be found in its master table WLPView_PlotAxis column PVAxAuto
                        int plots = view.Plots.Count;



                        // throws lazy initialize exception when column DataID in table WLPView_DataRun
                        // can't be found in its master table Wireline_Run_Table column WRAuto
                        int runs = view.DataRuns.Count;

                    }
                    catch (Exception ex)
                    {
                        // corrupted data
                        MessageBox.Show("View is corrupted. " + ex.Message, "Error Opening View", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        WorkItem.SmartParts.Remove(pcView);
                        return;
                    }
                }

                if (view == null) // show new View, if Empty ID or Authorization fail
                {
                    view = fpf.CreateView();
                    view.User = Thread.CurrentPrincipal.Identity;
                    view.Description = generateNewViewDesc();
                    viewExists = false;
                }
                WorkItem.State[ACTIVE_VIEW] = view;//should be set before show!!!




                UltraMdiTabSmartPartInfo sinfo = new UltraMdiTabSmartPartInfo();
                sinfo.Title = view.Description;
                mdiTabWorkspace.Show(pcView, sinfo);

                //ARS-20120127
                if (viewID != Guid.Empty)       //ARS-20120214, load extended attribute only for an existing view
                    loadViewExtendedAttribute(view, pcView);

                //foreach (RWeb6.BO.FormationPressure.GraphView.Gradient g in view.Gradients)
                //{

                //}

                //foreach (RWeb6.BO.FormationPressure.GraphView.Plot p in view.Plots)
                //{

                //}

            }
            else
            {
                // view is already opened, set view as active view
                WorkItem.State[ACTIVE_VIEW] = view;
                mdiTabWorkspace.Activate(pcView);
            }

            // opened view is not new view
            if (viewID != Guid.Empty && viewExists)
            {
                // maintain recent open view info
                RecentViewInfo viewInfo = new RecentViewInfo(view);
                if (recentView.Contains(viewID))
                {
                    recentView.Remove(viewID);
                }
                recentView.Insert(0, viewID, viewInfo);
                serializeRecentView();
            }

            // viewID is not empty but view can't be found
            // probably deleted by another user or database has changed
            if (viewID != Guid.Empty && !viewExists)
            {
                MessageBox.Show("View can not be found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            refreshToolBar();   //ARS-Task48
        }



        protected virtual void ShowView(BOView view)
        {
            WorkItem.State[ACTIVE_VIEW] = view;

            BOView tempView;
            PressureChartView pcView = FindPressureChartView(view.ID, out tempView);//try to find Pressure Chart View

            if (pcView == null) //if can not find
            {
                pcView = WorkItem.SmartParts.AddNew<PressureChartView>();
                UltraMdiTabSmartPartInfo sinfo = new UltraMdiTabSmartPartInfo();
                sinfo.Title = view.Description;
                mdiTabWorkspace.Show(pcView, sinfo);
            }
            else
            {
                mdiTabWorkspace.Activate(pcView);
            }

            
        }

        protected virtual void OnLogDataFromGridCurvesSelected(EventArgs<List<Curve>> eventArgs)
        {
            if (LogDataCurvesFromGridSelected != null)
            {
                LogDataCurvesFromGridSelected(this, eventArgs);

            }
        }

        /// <summary>
        /// find the Pressure Chart View which shout the given ID view
        /// return null if not found
        /// </summary>
        /// <param name="viewID"></param>
        /// <param name="view"></param>
        /// <returns></returns>
        private PressureChartView FindPressureChartView(Guid viewID, out BOView view)
        {
            if (viewID != Guid.Empty)
            {
                foreach (KeyValuePair<string, object> akb in WorkItem.SmartParts)
                {
                    PressureChartView chartView = (akb.Value as PressureChartView);
                    if (chartView == null)
                    {
                        continue;
                    }

                    if (chartView.PressureChart.View.ID == viewID)
                    {
                        view = chartView.PressureChart.View;
                        return akb.Value as PressureChartView;
                    }
                }
            }
            view = null; //If not found, view = null
            return null;
        }

        protected virtual void InitializeToolBar()
        {
            toolsManager = WorkItem.Items.AddNew<ChartToolBarToolsManager>();
            //toolsManager = WorkItem.Items.AddNew<ChartToolBarToolsManager>("toolbarmanager");
            //wirelineSelector = WorkItem.SmartParts.AddNew<RunSelectorView>("runselector");
            //RWeb.Wireline.ModuleController.WorkItemWirelineSelector = WorkItem;
            //wirelineSelector = WorkItem.Items.AddNew<WirelineRunSelector>(); 
        }

        
        private void refreshToolBar()
        {
            refreshToolBar(getActivePressureChartView());
        }

        private void refreshToolBar(IPressureChartView pcv)
        {
            CommandStatus status;
            CommandStatus saveStatus;
            if (pcv == null)
            {
                toolsManager.Chart = null;
                toolsManager.ChartView = null; //YFC 20140401

                // if chart view is null, disable all buttons
                status = CommandStatus.Disabled;
                saveStatus = CommandStatus.Disabled;
            }
            else
            {
                toolsManager.Chart = pcv.PressureChart;
                toolsManager.ChartView = (PressureChartView)pcv; //YFC 20140401

                // if chart view is not null, enable all buttons
                status = CommandStatus.Enabled;
                // check for pressure view permission to enable/disable button
                saveStatus = new CommandFactory().CanExecute(ActionNames.Save, this, pcv.SessionKey, new RWeb6.BO.FormationPressure.GraphView.View()) ? CommandStatus.Enabled : CommandStatus.Disabled;
            }

            WorkItem.Commands[Interface.Constants.CommandNames.SaveView].Status = saveStatus;
            WorkItem.Commands[Interface.Constants.CommandNames.SaveViewAs].Status = saveStatus;
            WorkItem.Commands[Interface.Constants.CommandNames.CloseView].Status = status;
            WorkItem.Commands[Interface.Constants.CommandNames.CopyChart].Status = status;
            WorkItem.RootWorkItem.Commands[CommandNames.ExportPressureData].Status = status;
            WorkItem.RootWorkItem.Commands[Infrastructure.SharedUI.Interface.Constants.CommandNames.Print].Status = status;
        }

        private PressureChartView getActivePressureChartView()
        {
            return mdiTabWorkspace.ActiveTab != null ? mdiTabWorkspace.ActiveSmartPart as PressureChartView : null;
        }

        private static int viewConter;

        private static string generateNewViewDesc()
        {
            return string.Format("View{0}", ++viewConter);
        }

        private bool saveView(bool saveAs)
        {
            PressureChartView pcSmartpart = getActivePressureChartView();
            return pcSmartpart != null && saveView(pcSmartpart, saveAs);
        }

        private bool saveView(IPressureChartView chartView, bool saveAs)
        {
            SessionManager.GetInstance().CloseSession(chartView.SessionKey); //YFC 20140514
 
            chartView.PressureChart.updateAllViewObjects();

            BOView view = chartView.PressureChart.View;
            BOView newSavedView = null;
            bool result = false;

            //ARS-Task??
            //bool canBeSaved = new FormationPressureFacade().HasSavePermission(chartView.SessionKey, view);
            //Thread.CurrentPrincipal.Identity

            

            //ARS-Task38
            object owner = view.User;
            object user = Thread.CurrentPrincipal.Identity;

            bool forceSaveAs = !owner.Equals(user);

            //ARS-20120127  
            //ARS-20120327
            //if (!saveAs && !forceSaveAs)

            //bool setAtribute = false;
            //ViewAttribute vAttribute = (ViewAttribute)view.ExtendedAttributes[0];
            //if (vAttribute.UnitSystemId == "")
            //    setAtribute = true;
            //foreach(ViewAttribute vAttribute in view.ExtendedAttributes)
            //{
                
            //}

            //if (setAtribute)
            //Save View Attribute =====
            //if (!saveAs && !forceSaveAs)
            //saveViewExtendedAttribute(view);

            try
            {
                bool viewUnsaved = FormationPressureFacade.IsViewUnsaved(chartView.SessionKey, view);

                if (viewUnsaved)
                {
                    saveViewExtendedAttribute(view);
                    result = SaveDialog.ShowSave(chartView.SessionKey, view, null) == DialogResult.OK;
                }
                else if (saveAs || forceSaveAs)
                {
                    result = SaveDialog.ShowSaveAs(chartView.SessionKey, view, null, out newSavedView, Thread.CurrentPrincipal.Identity) == DialogResult.OK;
                }
                else
                {
                    //Handle Save With Empty Run
                    if (view.WirelineRun != null)
                    {
                        saveViewExtendedAttribute(view);
                        new FormationPressureFacade().Save(chartView.SessionKey, view);
                        result = true;


                    }
                    else
                    {
                        MessageBox.Show("Cannot save " + view + ", no run selected.", "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (RWeb5AuthorizationException rex)
            {
                log.Warn(rex.Message);
                MessageBox.Show(rex.Message, "Security Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // if terminating and save dialog canceled, 
            // return without saving and without canceling terminating process
            // return false will cancel terminating process, return true instead
            if (!isNotTerminating)
                return true;

            if (result)
            {
                if (newSavedView != null)
                {
                    ////ARS-20120327
                    if (saveAs || forceSaveAs)
                    {
                        saveViewExtendedAttribute(newSavedView);
                        new FormationPressureFacade().Save(chartView.SessionKey, newSavedView);
                    }

                    WorkItem.State[CLOSED_VIEW] = view;
                    view = newSavedView;

                    //Show the clone view
                    ShowView(view);

                    //IList viewCurveList = view.ViewCurveList;
                    List<ViewCurve> newViewCurveList = new List<ViewCurve>();

                    List<Guid> GroupLogIdList = new List<Guid>();
                    Guid GroupLogId = Guid.Empty;
                    string _sessionKey = Guid.NewGuid().ToString();
                    FormationPressureFacade ffacade = new FormationPressureFacade();
                    IList viewCurveList = ffacade.GetAllViewCurveByView(_sessionKey, view.ID);
                    foreach (ViewCurve viewCurve in viewCurveList)
                    {
                        LogDataFacade formationFacade = new LogDataFacade();
                        IList curveList = formationFacade.GetCurveListByID(_sessionKey, viewCurve.CurveId);
                        foreach (Curve curve in curveList)
                        {
                            Format format = FormatManager.LoadFormat(curve.XmlDataCurve);
                            if (GroupLogId == Guid.Empty)
                            {
                                GroupLogId = format.GroupLogId;
                                GroupLogIdList.Add(GroupLogId);
                            }
                            else if (GroupLogId != format.GroupLogId)
                            {
                                GroupLogId = format.GroupLogId;
                                GroupLogIdList.Add(GroupLogId);
                            }
                        }

                    }

                    GroupLogIdList.Sort(); // .Sort(new CompareViewCurveNoComparer());

                    List<Guid> NewGroupLogIdList = new List<Guid>();
                    Guid _flag = Guid.Empty;
                    foreach (Guid _id in GroupLogIdList)
                    {
                        if (_flag == Guid.Empty)
                        {
                            _flag = _id;
                            NewGroupLogIdList.Add(_flag);
                        }
                        else if (_flag != _id)
                        {
                            _flag = _id;
                            NewGroupLogIdList.Add(_flag);
                        }

                    }

                    foreach (Guid LoopGroupLogId in NewGroupLogIdList)
                    {
                        List<Curve> curveList = new List<Curve>();
                        foreach (ViewCurve viewCurve in viewCurveList)
                        {
                            LogDataFacade formationFacade = new LogDataFacade();
                            IList getCurveList = formationFacade.GetCurveListByID(_sessionKey, viewCurve.CurveId);
                            foreach (Curve curve in getCurveList)
                            {
                                //Curve curve = viewCurve.Curve;
                                Format format = FormatManager.LoadFormat(curve.XmlDataCurve);
                                if (LoopGroupLogId == format.GroupLogId)
                                    curveList.Add(curve);
                            }
                        }

                        //view.EventCurveFrom = "LoadViewCurve";
                        OnLogDataFromGridCurvesSelected(new EventArgs<List<Curve>>(curveList));
                        //break;

                    }

                    //Close the old view
                    mdiTabWorkspace.Close(chartView);
                }
                else
                {
                    UltraMdiTabSmartPartInfo tabInfo = new UltraMdiTabSmartPartInfo();
                    tabInfo.Title = view.Description;
                    mdiTabWorkspace.ApplySmartPartInfo(chartView, tabInfo);
                }

                OnPressureViewSaved(new ViewEventArgs(view));

                //ARS-Task48
                // maintain recent open view info
                RecentViewInfo viewInfo = new RecentViewInfo(view);
                if (recentView.Contains(view.ID))
                {
                    recentView.Remove(view.ID);
                }
                recentView.Insert(0, view.ID, viewInfo);
                serializeRecentView();
            }

            //ARS-Task48
            //original code
            //moved up
            ////// maintain recent open view info
            ////RecentViewInfo viewInfo = new RecentViewInfo(view);
            ////if (recentView.Contains(view.ID))
            ////{
            ////    recentView.Remove(view.ID);
            ////}
            ////recentView.Insert(0, view.ID, viewInfo);
            ////serializeRecentView();

            return result;
        }



        //ARS-20120228 - copied from MobilityPlottingWorkItemController
        private ChartArrWorkspace getActiveChartArrayWorkspace()
        {
            // the chartArray workspace is named by the id of the view in pressureChart
            RWeb6.BO.FormationPressure.GraphView.View view = (RWeb6.BO.FormationPressure.GraphView.View)WorkItem.Parent.State["ActiveView"];
            if (view == null)
                return null;
            else
                return (ChartArrWorkspace)WorkItem.Workspaces[view.UniqueViewID.ToString()];
        }


        //ARS-20120127 setViewExtendedAttribute
        private void saveViewExtendedAttribute(RWeb6.BO.FormationPressure.GraphView.View view)
        {
            //to avoid view that has no extended attribute record, so we add new empty extended attribute here
            view.AddExtendedAttribute();

            PressureChartView pcv = getActivePressureChartView();

            //ARS-20120328
            //when saving a view, all properties value shown in view Unitsystem's value,
            //but view will always be loaded in its default unitSystem taken from project's unitSystem
            //so we need to change view's unitSystem into its default unitSystem before save ViewAttribute
            //and change it back into activeView unitSystem
            UnitSystem viewUnitSystem = pcv.PressureChart.View.UnitSystem;  //keep existing viewUnitSystem
            pcv.PressureChart.View.SetUnitSystem(pcv.PressureChart.View.DefaultUnitSystem); //change into default UnitSystem

            //view.NormalGradient = (pcv.PressureChart.PotentialGradient.SIValue == null) ? 0 : (double)pcv.PressureChart.PotentialGradient.SIValue;
            view.NormalGradient = (double)pcv.PressureChart.PotentialGradient.Value;
            view.IsNormalized = pcv.PressureChart.PotentialMode;

            //note:
            //view.IsMobilityVisible was set in MobilityPlottingWorkItemController.mobility_ToolClick

            ViewAttribute v = (ViewAttribute)view.ExtendedAttributes[0];
            v.XAxisMax = pcv.PressureChart.XAxis.Maximum;
            v.XAxisMin = pcv.PressureChart.XAxis.Minimum;
            v.XAxisIncrement = pcv.PressureChart.XAxis.Increment;
            v.YAxisMax = pcv.PressureChart.YAxis.Maximum;
            v.YAxisMin = pcv.PressureChart.YAxis.Minimum;
            v.YAxisIncrement = pcv.PressureChart.YAxis.Increment;
            v.UnitSystemId = view.UnitSystem.ID;

            //PotentialGradientDepthOffset --> Gradient Offset
            //v.Elevation = (pcv.PressureChart.PotentialGradientDepthOffset.SIValue == null) ? 0 : (double)pcv.PressureChart.PotentialGradientDepthOffset.SIValue;
            v.Elevation = (double)pcv.PressureChart.PotentialGradientDepthOffset.Value;

            //mobilityChart //ARS-20120228
            if (pcv.ChartArray.SmartParts.Count <= 1)
                v.IsMobilityVisible = false;
            else
            {
                if (pcv.ChartArray.HiddenCharts == 0)
                    v.IsMobilityVisible = true;
                else
                    v.IsMobilityVisible = false;
            }


            //ARS-20120328
            pcv.PressureChart.View.SetUnitSystem(viewUnitSystem); //change into saved viewUnitSystem
        }

        private void loadViewExtendedAttribute(BOView view, PressureChartView pcView)
        {
            //ARS-20120127
            if (view.ExtendedAttributes.Count != 0)
            {

                if (pcView.PressureChart != null)
                {
                    ViewAttribute v = view.GetExtendedAttribute();
                    if (v.ID != Guid.Empty) //ARS-20120214
                    {
                        pcView.PressureChart.PotentialGradient.Value = v.NormalGradient;
                    }


                    pcView.PressureChart.PotentialMode = v.IsNormalized;
                    pcView.PressureChart.PotentialGradientDepthOffset.Value = v.Elevation;
                    pcView.PressureChart.View.IsMobilityVisible = v.IsMobilityVisible;


                    double minXvalue = ((PressureChart)pcView.PressureChart).MinXValue();
                    double maxXvalue = ((PressureChart)pcView.PressureChart).MaxXValue();
                    double minYvalue = ((PressureChart)pcView.PressureChart).MinYValue();
                    double maxYvalue = ((PressureChart)pcView.PressureChart).MaxYValue();

                    pcView.PressureChart.XAxis.Maximum = v.XAxisMax;
                    pcView.PressureChart.XAxis.Minimum = v.XAxisMin;
                    pcView.PressureChart.XAxis.Increment = v.XAxisIncrement;
                    pcView.PressureChart.YAxis.Maximum = v.YAxisMax;
                    pcView.PressureChart.YAxis.Minimum = v.YAxisMin;
                    pcView.PressureChart.YAxis.Increment = v.YAxisIncrement;

                }
            }
        }

        private void serializeRecentView()
        {
            // maintain 10 list of most recent views
            while (recentView.Count > 10)
            {
                recentView.RemoveAt(10);
            }

            try
            {
                RecentViewInfoCollection infoColl = new RecentViewInfoCollection();

                // write to xml
                TextWriter WriteFileStream = new StreamWriter(layoutSettingFilePath);
                XmlSerializer serializer = new XmlSerializer(typeof(RecentViewInfoCollection));

                for (int i = 0; i < this.recentView.Count; i++)
                {
                    ((RecentViewInfo)this.recentView[i]).Order = i;
                    infoColl.Add((RecentViewInfo)this.recentView[i]);
                }
                serializer.Serialize(WriteFileStream, infoColl);
                WriteFileStream.Close();

                // refresh open recent button at file menu
                toolsManager.RefreshRecentViewButton();
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // deserialize recent view from xml to instance of OrderedDictionary
        private OrderedDictionary deserializeRecentView()
        {
            OrderedDictionary result = new OrderedDictionary();

            try
            {
                if (File.Exists(layoutSettingFilePath))
                {
                    FileStream ReadFileStream = new FileStream(layoutSettingFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                    XmlSerializer serializer = new XmlSerializer(typeof(RecentViewInfoCollection));
                    RecentViewInfoCollection infoColl = (RecentViewInfoCollection)serializer.Deserialize(ReadFileStream);
                    ReadFileStream.Close();

                    for (int i = 0; i < infoColl.Count; i++)
                    {
                        result.Add(infoColl.GetRecentViewInfoByOrder(i).ViewID, infoColl.GetRecentViewInfoByOrder(i));
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return result;
        }

        private void showNewView()
        {
            ShowView(Guid.Empty);
            setFocusAtTheNewLoadedTab();
        }

        /*private void saveLastViewSettings()
        {
            PressureChartView chartView = getActivePressureChartView();

            if(chartView != null)
                Settings.Default.LastViewGUID = chartView.PressureChart.View.ID;
            else 
                Settings.Default.LastViewGUID = WorkItem.State[ACTIVE_VIEW] != null ? ((BOView) WorkItem.State[ACTIVE_VIEW]).ID : Guid.Empty;

            Settings.Default.Save();
        }

        private void loadLastViewSetting()
        {
            ShowView(Settings.Default.LastViewGUID);
        }*/

        #endregion

        #region Event Subscription
        [EventSubscription(EventTopicNames.PressureViewSelected, ThreadOption.UserInterface)]
        public void OnPressureViewSelected(object sender, ViewEventArgs eventArgs)
        {
            //getZones(pcv, run, true);
            ShowView(eventArgs.ViewID);
        }

        [EventSubscription(EventTopicNames.PressureViewDeleted, ThreadOption.UserInterface)]
        public void OnPressureViewDeleted(object sender, ViewEventArgs eventArgs)
        {
            // maintain recent view in xml
            if (recentView.Contains(eventArgs.ViewID))
            {
                recentView.Remove(eventArgs.ViewID);
            }
            serializeRecentView();
        }

        [EventSubscription(EventTopicNames.PressureViewDeleting, ThreadOption.UserInterface)]
        public void OnPressureViewDeleting(object sender, ViewCancelEventArgs eventArgs)
        {
            foreach (Object chartItem in mdiTabWorkspace.SmartParts)
            {
                BOView view = ((PressureChartView)chartItem).PressureChart.View;

                if (eventArgs.viewID == view.ID)
                {
                    eventArgs.Cancel = true;
                    mdiTabWorkspace.Activate(chartItem);
                    break;
                }
            }
        }

        //YFC 20140620
        //Add Subcriber untuk refresh data pressure chart dan pressure data grid
        [EventSubscription("RefreshPressureChart")]
        public void OnRefreshPressureChart(object sender, WorkspaceCancelEventArgs eventArgs)
        {
            try
            {
                //Add flag untuk process sync dilakukan
                PressureDataGrid.RefreshSynchronize = true;

                refreshToolBar();

                ReadOnlyCollection<Object> pressureChartList = mdiTabWorkspace.SmartParts;
                foreach (Object chartItem in pressureChartList)
                {
                    PressureChartView chartView = chartItem as PressureChartView;
                    //PressureChartView chartView = mdiTabWorkspace.ActiveSmartPart as PressureChartView;

                    if (chartView != null)
                    {
                        WorkItem.State[ACTIVE_PRESSURECHART] = chartView.PressureChart;
                        WorkItem.State[ACTIVE_VIEW] = chartView.PressureChart.View;

                        PressureDataGrid.DataPressureGlobalList = chartView.PressureChart.View.PressureDataList; //YFC 20140414

                        RWeb6.FormationPressure.UI.PressureChartZones.ChangePretestData = true; //YFC 20140519

                        OnPressureChartActivated(new EventArgs<PressureChart>(chartView.PressureChart));

                        if (unitService.UnitSystem != chartView.PressureChart.View.UnitSystem)
                        {
                            unitService.UnitSystem = chartView.PressureChart.View.UnitSystem;
                            OnUnitSystemChanged(new UnitSystemEventArgs(unitService.UnitSystem, chartView));
                        }
                    }
                    else
                    {
                        WorkItem.State[ACTIVE_PRESSURECHART] = null;
                        WorkItem.State[ACTIVE_VIEW] = null;
                        OnPressureChartActivated(new EventArgs<PressureChart>(null));
                    }

                    refreshToolBar();

                    //PressureChartView chartView = chartItem as PressureChartView;
                    //BOView view = chartView.PressureChart.View;
                    //chartView.PressureChart.LoadView(view, chartView.SessionKey);
                }
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                throw ex;
            }
        }

        //YFC 20140620
        //Add Subcriber untuk validasi save sebelum melakukan synchronized data
        [EventSubscription("ConfirmSynchronized")]
        public void OnConfirmSynchronized(object sender, WorkspaceCancelEventArgs eventArgs)
        {
            try
            {
                eventArgs.Cancel = false; 
                ReadOnlyCollection<Object> pressureChartList = mdiTabWorkspace.SmartParts;

                foreach (Object chartItem in pressureChartList)
                {
                    PressureChartView chartView = chartItem as PressureChartView;
                    BOView view = chartView.PressureChart.View;

                    

                    if (chartView.PressureChart.IsDirty && !isCancelSave)
                    {
                        MessageBox.Show("Please save view before synchronize.", "Synchronize Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop);

                        //chartView.PressureChart.LoadView(view, chartView.SessionKey);

                        eventArgs.Cancel = true;
                        break;
                    }
                }

                //MessageBox.Show("Event From Button Synchronized");
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                throw ex;
            }
        }

        [EventSubscription(EventTopicNames.PressureViewSaved, ThreadOption.UserInterface)]
        public void OnPressureViewSaved(object sender, ViewEventArgs eventArgs)
        {
            ReadOnlyCollection<Object> pressureChartList = mdiTabWorkspace.SmartParts;

            foreach (Object chartItem in pressureChartList)
            {
                PressureChartView chartView = chartItem as PressureChartView;

                if (chartView == null)
                    continue;

                BOView view = chartView.PressureChart.View;

                if (eventArgs.ViewID == view.ID)
                {
                    saveView(chartView, false);

                    BOView _viewArgs = new FormationPressureFacade().GetViewByID(chartView.SessionKey, view.ID);

                    UltraTabSmartPartInfo tabInfo = new UltraTabSmartPartInfo();
                    tabInfo.Title = _viewArgs.Description;

                    PressureChartView activeChart = getActivePressureChartView();
                    mdiTabWorkspace.ApplySmartPartInfo(chartItem, tabInfo);
                    mdiTabWorkspace.Activate(activeChart);
                    break;
                }
            }
        }

        [EventSubscription(Wireline.Interface.Constants.EventTopicNames.WirelineRunUpdated, ThreadOption.UserInterface)]
        public void OnWirelineRunUpdated(object sender, WirelineRunEventArgs eventArgs)
        {
            string _sessionKey = Guid.NewGuid().ToString();

            try
            {
                WirelineRun _run = new WirelineFacade().GetWirelineRunByID(_sessionKey, eventArgs.WirelineRunID);
                
                IList lstPressureData = new FormationPressureFacade().GetFormationPressureDataByWirelineRun(_sessionKey, _run);
                
                ////Add YFC 20260903 == Add Get Data By LWD or Wireline
                //IList lstPressureData = null; 
                //if (_run.RunType == "LWD")
                //    lstPressureData = new FormationPressureFacade().GetFormationPressureDataByLWDRun(_sessionKey, _run.LWDRun);
                //else
                //    lstPressureData = new FormationPressureFacade().GetFormationPressureDataByWirelineRun(_sessionKey, _run);

                //Update all opened Chart
                foreach (Object chartObject in mdiTabWorkspace.SmartParts)
                {
                    PressureChartView chartView = chartObject as PressureChartView;

                    if (chartView == null)
                        continue;

                    PressureChart chart = chartView.PressureChart;

                    if (!chart.View.WirelineRuns.Contains(_run))
                        continue;

                    //re-plot the chart
                    foreach (FormationPressureData pressureData in lstPressureData)
                    {
                        chart.Plotter.Plot(pressureData);
                    }

                    chart.Plotter.RemoveSeriesWithoutPoints();
                }
            }
            catch (Exception ex)
            {
                ErrorDialog.ShowErrorDialog(ex, log);
            }
            finally
            {
                SessionManager.GetInstance().CloseSession(_sessionKey);
            }
        }

        private static WirelineRun lastRun;
        public static WirelineRun LastRun
        {
            get { return lastRun; }
            set { lastRun = value; }
        }

        [EventSubscription(Wireline.Interface.Constants.EventTopicNames.WirelinerunSelected, ThreadOption.UserInterface)]
        public void OnWirelinerunSelected(object sender, WirelineRunEventArgs eventArgs)
        {
#if DEBUG
            logger.Info("Entering method " + "PressureChartWorkitemController.OnWirelinerunSelected");  //ARS-20120103
#endif
            PressureChartView pcv = getActivePressureChartView();
            if (pcv != null)
            {
                LastRun = null;
                WirelineRun run = null;
                //WirelineRun temprun = null;
                LWDRun lwdrun = null;

                WirelineFacade wirelineFacade = new WirelineFacade();
                run = wirelineFacade.GetWirelineRunByID(pcv.SessionKey, eventArgs.WirelineRunID);
                // YFC20260428 == Add kondisi jika lwd isi lwdrun 
                if (run.RunType == "LWD")
                {
                    lwdrun = wirelineFacade.GetLWDRunByID(pcv.SessionKey, eventArgs.WirelineRunID);
                    run.LWDRun = lwdrun;
                }
                
                //if (eventArgs.SuiteID == Guid.Empty)
                //{
                //    temprun = wirelineFacade.GetWirelineRunByID(pcv.SessionKey, eventArgs.WirelineRunID);
                //    if (temprun == null || (temprun != null && temprun.RunType == "LWD"))
                //    {
                //        lwdrun = wirelineFacade.GetLWDRunByID(pcv.SessionKey, eventArgs.WirelineRunID);
                //        //run = new WirelineRun();
                //        //run.ID = lwdrun.ID;
                //        //run.RunNumber = Convert.ToString(lwdrun.RunNo);
                //        //run.Comments = lwdrun.Comments;
                //        //run.ToolString = lwdrun.ToolStringDesc;
                //        //run.RunType = "LWD";
                //        run.LWDRun = lwdrun;
                //    }
                //    else
                //        run = temprun;
                    
                //}
                //else
                    


                LastRun = run;

                

                //If the View doesn't have primary run, the selected run will be a primary run. 
                //The default unit system for the View should follow unit system settings in the Project data of the 
                //primary run
                if (pcv.PressureChart.View.WirelineRun == null)
                {
                    UnitSystem defaulUnitSystem = null;
                    // YFC20260428 == Add kondisi jika lwd isi lwdrun 
                    if (run.RunType == "LWD")
                        defaulUnitSystem = lwdrun.SideTrack.Well.Project.DefaultUnitSystem;
                    else
                        defaulUnitSystem = run.WirelineSuite.SideTrack.Well.Project.DefaultUnitSystem;

                    if (unitService.UnitSystem != defaulUnitSystem)
                    {
                        pcv.PressureChart.View.SetUnitSystem(defaulUnitSystem);
                        unitService.UnitSystem = defaulUnitSystem;
                        OnUnitSystemChanged(new UnitSystemEventArgs(unitService.UnitSystem, pcv));
                    }
                }

                UnitSetter us = new UnitSetter(unitService.UnitSystem);
                us.SetUnits(run);

                IList<string> zones = new List<string>();
                bool first = false;
                getPressureData(pcv, run, ref zones, true, ref first);

                // YFC20260428 == Add kondisi jika lwd isi lwdrun 
                if (run.RunType == "LWD")
                {
                    pcv.PressureChart.View.LWDRun = lwdrun;
                    foreach (FormationPressureData fpd in pcv.PressureChart.PressureData) // pressureDataList)
                    {
                        fpd.LWDRun = lwdrun;
                    }
                }
                

                
                
                OnChartPressureDataChanged(pcv.PressureChart, RUNTYPEWIRELINE);
            }
#if DEBUG
            logger.Info("Exiting method " + "PressureChartWorkitemController.OnWirelinerunSelected");  //ARS-20120103
#endif
        }


        // YFC20260428 == Add property lwdrun 
        private static LWDRun lastLWDRun;
        public static LWDRun LastLWDRun
        {
            get { return lastLWDRun; }
            set { lastLWDRun = value; }
        }

        //YFC 20260402 Add Subcriber for LWDRun
        [EventSubscription(Wireline.Interface.Constants.EventTopicNames.LWDRunSelected, ThreadOption.UserInterface)]
        public void OnLWDRunSelected(object sender, LWDRunEventArgs eventArgs)
        {
            MessageBox.Show("Subriber LWDRun"); 
#if DEBUG
            logger.Info("Entering method " + "PressureChartWorkitemController.OnWirelinerunSelected");  
#endif
            PressureChartView pcv = getActivePressureChartView();
            if (pcv != null)
            {
                LastLWDRun = null;
                WirelineFacade wirelineFacade = new WirelineFacade();
                LWDRun run = wirelineFacade.GetLWDRunByID(pcv.SessionKey, eventArgs.LWDRunID);
                LastLWDRun = run;



                //If the View doesn't have primary run, the selected run will be a primary run. 
                //The default unit system for the View should follow unit system settings in the Project data of the 
                //primary run
                if (pcv.PressureChart.View.LWDRun  == null)
                {
                    UnitSystem defaulUnitSystem = run.SideTrack.Well.Project.DefaultUnitSystem;

                    if (unitService.UnitSystem != defaulUnitSystem)
                    {
                        pcv.PressureChart.View.SetUnitSystem(defaulUnitSystem);
                        unitService.UnitSystem = defaulUnitSystem;
                        OnUnitSystemChanged(new UnitSystemEventArgs(unitService.UnitSystem, pcv));
                    }
                }

                UnitSetter us = new UnitSetter(unitService.UnitSystem);
                us.SetUnits(run);

                getPressureData(pcv, run, true);

                //IList<string> zones = new List<string>();
                //bool first = false;
                //getPressureData(pcv, run, ref zones, true, ref first);


                OnChartPressureDataChanged(pcv.PressureChart, RUNTYPELWD);
            }
#if DEBUG
            logger.Info("Exiting method " + "PressureChartWorkitemController.OnWirelinerunSelected");  //ARS-20120103
#endif
        }

        

        [EventSubscription(Wireline.Interface.Constants.EventTopicNames.WirelineRunUnselected, ThreadOption.UserInterface)]
        public void OnWirelineRunUnselected(object sender, WirelineRunEventArgs eventArgs)
        {
            PressureChartView pcv = getActivePressureChartView();
            if (pcv != null)
            {
                WirelineFacade wirelineFacade = new WirelineFacade();
                WirelineRun run = wirelineFacade.GetWirelineRunByID(pcv.SessionKey, eventArgs.WirelineRunID);

                //YFC 20140414
                IList<string> zones = new List<string>();
                
                //pcv.PressureChart.View.SelectedAll = true;
                pcv.PressureChart.View.RemoveDataRun(run);
                pcv.PressureChart.View.PressureDataList.Remove(run.ID);
                PressureDataGrid.DataPressureGlobalList = pcv.PressureChart.View.PressureDataList;

                if (pcv.PressureChart.View.WirelineRuns.Count > 0)
                {
                    bool first = true;
                    foreach (WirelineRun wirelineRun in pcv.PressureChart.View.WirelineRuns)
                    {
                        if (run.ID != wirelineRun.ID)
                        {
                            getPressureData(pcv, wirelineRun, ref zones, false, ref first);
                        }
                    }
                }
                else
                {
                    pcv.PressureChart.View.ZonesList.Clear();
                }



                OnChartPressureDataChanged(pcv.PressureChart, RUNTYPEWIRELINE);
                //PressureDataGrid.SessionKeyGlobal = pcv.SessionKey; 
                
            }
        }

        [EventSubscription(Wireline.Interface.Constants.EventTopicNames.WirelineRunNodeBeforeUncheck, ThreadOption.UserInterface)]
        public void OnWirelineRunNodeBeforeUncheck(object sender, WirelineRunCancelEventArgs e)
        {
            PressureChartView chartView = getActivePressureChartView();

            if (chartView != null)
                e.Cancel = !(PressureChartTrendLine.VerifyChartTrendLine(chartView.PressureChart, e.WirelineRunID));
        }

        [EventSubscription(Wireline.Interface.Constants.EventTopicNames.WirelineRunDeleting, ThreadOption.UserInterface)]
        //This is where the logic related to all the views handling when deleting runs are handled!
        public void OnWirelineRunDeleting(object sender, WirelineRunCancelEventArgs cancelEventArgs)
        {
            maxRun++;

            ArrayList closedTabList = new ArrayList();
            WirelineFacade facade = new WirelineFacade();

            //Remove run from opened chart
            foreach (Object objChart in mdiTabWorkspace.SmartParts)
            {


                PressureChartView chartView = objChart as PressureChartView;

                if (chartView == null)
                    continue;

                PressureChart chart = chartView.PressureChart;
                IList runs = chart.View.WirelineRuns;

                WirelineRun _deletingRun = facade.GetWirelineRunByID(chartView.SessionKey, cancelEventArgs.WirelineRunID);

                if (runs.Contains(_deletingRun))
                {
                    if (MessageBox.Show("Do you want to close and delete active View \"" + chart.View.Description + "\"?", "Delete Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        isCancelSave = true;
                        chartView.OnCloseView();
                        isCancelSave = false;
                    }
                    else
                    {
                        cancelEventArgs.Cancel = true;
                    }
                }
            }

            ISessionManagerService sessionManagerService = WorkItem.Services.Get<ISessionManagerService>(true);
            string sessionKey = cancelEventArgs.SessionKey;

            FormationPressureFacade fpf = new FormationPressureFacade();
            WirelineRun deletingRun = facade.GetWirelineRunByID(sessionKey, cancelEventArgs.WirelineRunID);
            IList dataRuns = fpf.GetAllDataRun(sessionKey, deletingRun);
            ////sessionManagerService.CloseSession(sessionKey);

            if (dataRuns.Count > 0)
            {
                foreach (DataRun run in dataRuns)
                {
                    if (!runList.Contains(deletingRun))
                        runList.Add(deletingRun);

                    if (!viewList.Contains(((DataRun)run).View))
                        viewList.Add(((DataRun)run).View);
                }
            }

            if (maxRun == cancelEventArgs.MaxRun)
            {
                if (viewList.Count > 0)
                {
                    foreach (WirelineRun run in runList)
                    {
                        foreach (RWeb6.BO.FormationPressure.GraphView.View view in viewList)
                        {
                            //has relation with the deleting run BUT not as its primary run!
                            if (run.ID != view.WirelineRun.ID)
                            {
                                //cancel everything
                                cancelEventArgs.Cancel = true;

                                WirelineRunSelector wrs = sender as WirelineRunSelector;

                                if (wrs.ContextMenuNode != null)
                                {
                                    if (wrs.ContextMenuNode.Tag.GetType() == typeof(WirelineSuite))
                                    {
                                        if (run.WirelineSuite == view.WirelineRun.WirelineSuite)
                                        {
                                            cancelEventArgs.Cancel = false;
                                        }
                                    }
                                    else
                                    {
                                        if (wrs.ContextMenuNode.Tag.GetType() == typeof(Well))
                                        {
                                            if (run.WirelineSuite == view.WirelineRun.WirelineSuite)
                                            {
                                                cancelEventArgs.Cancel = false;
                                            }
                                        }
                                    }
                                }
                            }
                            if (cancelEventArgs.Cancel)
                            {
                                break; //once breaks then it's broken.
                            }
                        }
                        if (cancelEventArgs.Cancel)
                        {
                            break; //once breaks then it's broken.
                        }
                    }

                    if (!cancelEventArgs.Cancel)
                    {
                        if (MessageBox.Show(viewList.Count + " View(s) will be deleted. Continue?", "Delete Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
                        {
                            cancelEventArgs.Cancel = true;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Cannot delete run " + deletingRun + ", there is a view(s) containing this data.", "Delete Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
                maxRun = 0;
                runList.Clear();
                viewList.Clear();
            }

            //Close tab that have no data
            foreach (Object objChart in closedTabList)
            {
                WorkItem.State[CLOSED_VIEW] = ((PressureChartView)objChart).PressureChart.View;
                mdiTabWorkspace.Close(objChart);
            }
        }

        ////YFC 20140414
        //private void removeZones(PressureChartView pcv, WirelineRun wirelineRun)
        //{
        //    IList pressureDataList = new FormationPressureFacade().GetFormationPressureDataByWirelineRun(pcv.SessionKey, wirelineRun);
        //    IList<string> zones = new List<string>();
        //    string zonesName="";
        //    foreach (FormationPressureData fpd in pressureDataList)
        //    {
        //        if (fpd.Zones == null)
        //            zonesName = "N/A";
        //        else
        //            zonesName = fpd.Zones;

        private void getZones(ref IList<string> zones, ref PressureChartView pcv, IList pressureDataList, bool wirelineSelected, ref bool first)
        {
            bool zoneSame = true;
            string zonesName = "";

            foreach (DictionaryEntry pair in pcv.PressureChart.View.ZonesList)
            {
                zones.Add((string)pair.Key);
            }

            foreach (FormationPressureData fpd in pressureDataList)
            {
                if (fpd.Zones == null)
                    zonesName = "N/A";
                else
                    zonesName = fpd.Zones;

                if (!zones.Contains(zonesName))
                {
                    zones.Add(zonesName);
            
                    System.Collections.Hashtable zonesList = new System.Collections.Hashtable();
                    foreach (DictionaryEntry pair in pcv.PressureChart.View.ZonesList)
                    {
                        zonesList.Add(pair.Key, pair.Value);
                    }

                    foreach (DictionaryEntry pair in zonesList)
                    {
                        if ((string)pair.Key != zonesName)
                            zoneSame = false;
                        else
                        {
                            zoneSame = true;
                            break;
                        }
                    }

                    if (zonesList.Count == 0)
                        pcv.PressureChart.View.ZonesList.Add(zonesName, pcv.PressureChart.View.UserCheckZone ? CheckState.Unchecked : CheckState.Checked);
                    else if (!zoneSame)
                        pcv.PressureChart.View.ZonesList.Add(zonesName, pcv.PressureChart.View.UserCheckZone ? CheckState.Unchecked : CheckState.Checked);

                }
            }

            //Get zone removed
            if (!wirelineSelected && first) 
            {
                IList<string> zoneRemove = new List<string>();
                foreach (string zone in zones)
                {
                    bool zoneWirelineExist = false;
                    string zoneName = "";

                    foreach (WirelineRun wirelineRun in pcv.PressureChart.View.WirelineRuns)
                    {
                        //bool zoneExist = false;
                        
                        IList apressureDataList = new FormationPressureFacade().GetFormationPressureDataByWirelineRun(pcv.SessionKey, wirelineRun);
                        //IList apressureDataList = null;
                        //if (wirelineRun.RunType == "LWD")
                        //    apressureDataList = new FormationPressureFacade().GetFormationPressureDataByLWDRun(pcv.SessionKey, wirelineRun.LWDRun);
                        //else
                        //    apressureDataList = new FormationPressureFacade().GetFormationPressureDataByWirelineRun(pcv.SessionKey, wirelineRun);

                        foreach (FormationPressureData fpd in apressureDataList)
                        {
                            if (fpd.Zones == null || fpd.Zones == "")
                                zoneName = "N/A";
                            else
                                zoneName = fpd.Zones;

                            if (zone == zoneName)
                            {
                                //zoneExist = true;
                                zoneWirelineExist = true;
                                break;
                            }
                        }

                        if (!zoneWirelineExist)
                            continue;
                        else
                            break;
                       
                    }

                    if (!zoneWirelineExist)
                        zoneRemove.Add(zone);
                }

                IList<string> zonesPindah = new List<string>();
                foreach (string zone in zones)
                {
                    zonesPindah.Add(zone);  
                }

                Hashtable zonesPindahHastable = new Hashtable() ;
                foreach (DictionaryEntry pair in pcv.PressureChart.View.ZonesList)
                {
                    zonesPindahHastable.Add(pair.Key, pair.Value);   
                }

                foreach (string zoneClear in zoneRemove)
                {
                    foreach (string zone in zonesPindah)
                    {
                        if (zone == zoneClear)
                            zones.Remove(zoneClear);
                    }

                    foreach (DictionaryEntry zone in zonesPindahHastable)
                    {
                        if ((string)zone.Key == zoneClear)
                            pcv.PressureChart.View.ZonesList.Remove(zoneClear);
                    }
                }

                first = false;
            }
        }

        //YFC 20140414
        private void getPressureData(PressureChartView pcv, WirelineRun wirelineRun, ref IList<string> zones, bool wirelineSelected, ref bool first)
        {
            
            IList pressureDataList = new FormationPressureFacade().GetFormationPressureDataByWirelineRun(pcv.SessionKey, wirelineRun);
            //IList pressureDataList = null;
            //if (wirelineRun.RunType == "LWD")
            //    pressureDataList = new FormationPressureFacade().GetFormationPressureDataByLWDRun(pcv.SessionKey, wirelineRun.LWDRun);
            //else
            //    pressureDataList = new FormationPressureFacade().GetFormationPressureDataByWirelineRun(pcv.SessionKey, wirelineRun);

            if (wirelineSelected)
                pcv.PressureChart.PressureData = pressureDataList;


            getZones(ref zones, ref pcv, pressureDataList, wirelineSelected, ref first);
            
            if (wirelineSelected)
            {
                pcv.PressureChart.View.PressureDataList.Add(wirelineRun.ID, pressureDataList);
                PressureDataGrid.DataPressureGlobalList = pcv.PressureChart.View.PressureDataList;
                pcv.PressureChart.View.AddDataRun(wirelineRun, pressureDataList);
            }
        }


        //YFC 20260408 == Function for get LWD
        private void getPressureData(PressureChartView pcv, LWDRun lwdRun, bool lwdSelected)
        {
            IList pressureDataList = new FormationPressureFacade().GetFormationPressureDataByLWDRun(pcv.SessionKey, lwdRun);
            if (lwdSelected)
                pcv.PressureChart.PressureData = pressureDataList;


            if (lwdSelected)
            {
                pcv.PressureChart.View.PressureDataList.Add(lwdRun.ID, pressureDataList);
                PressureDataGrid.DataPressureGlobalList = pcv.PressureChart.View.PressureDataList;
                pcv.PressureChart.View.AddDataRun(lwdRun, pressureDataList);
            }
        }

        //YFC 20140414
        private void pressureChartAfterEdit(Guid wirelineID)
        {
            string _sessionKey = Guid.NewGuid().ToString();

            // get editted run
            WirelineFacade facade = new WirelineFacade();
            WirelineRun run = LastRun != null && LastRun.ID == wirelineID ? LastRun : facade.GetWirelineRunByID(_sessionKey, wirelineID);
            facade.Refresh(_sessionKey, run);
            SessionManager.GetInstance().CloseSession(_sessionKey);

            // check for all recentView that has editted run as primary run
            foreach (DictionaryEntry dic in recentView)
            {
                if ((dic.Value as RecentViewInfo).RunID == wirelineID)
                {
                    // change run number in xml file
                    (recentView[dic.Key] as RecentViewInfo).RunName = run.RunNumber;


                    // refresh open recent button at file menu
                    toolsManager.RefreshRecentViewButton();
                }
            }
            serializeRecentView();

            // refresh open recent button at file menu
            toolsManager.RefreshRecentViewButton();
        }

        // subscription objective is maintaining open recent view list
        [EventSubscription(RWeb.Wireline.Interface.Constants.EventTopicNames.WirelineRunAfterEdit, ThreadOption.UserInterface)]
        public void OnWirelineRunAfterEdit(object sender, WirelineRunEventArgs eventArgs)
        {
            this.pressureChartAfterEdit(eventArgs.WirelineRunID ); //YFC 20140414
        }

        //YFC 20140414
        //Ditambahkan untuk refresh pressurechart dan legend labelnya
        [EventSubscription(RWeb.Wireline.Interface.Constants.EventTopicNames.WirelineRunAfterEditExd, ThreadOption.UserInterface)]
        public void OnWirelineRunAfterEditExd(object sender, WirelineRunEventArgs eventArgs)
        {
            this.pressureChartAfterEdit(eventArgs.WirelineRunID); //YFC 20140414
        }


        // subscription objective is maintaining open recent view list
        [EventSubscription(RWeb.Wireline.Interface.Constants.EventTopicNames.WirelineSuiteAfterEdit, ThreadOption.UserInterface)]
        public void OnWirelineSuiteAfterEdit(object sender, WirelineRunEventArgs eventArgs)
        {
            // get editted suite
            string _sessionKey = Guid.NewGuid().ToString();
            WirelineFacade facade = new WirelineFacade();
            WirelineSuite suite = facade.GetWirelineSuiteByID(_sessionKey, eventArgs.SuiteID);
            facade.Refresh(_sessionKey, suite);
            SessionManager.GetInstance().CloseSession(_sessionKey);

            // check for all recentView that has editted suite as primary suite
            foreach (DictionaryEntry dic in recentView)
            {
                if ((dic.Value as RecentViewInfo).SuiteID == eventArgs.SuiteID)
                {
                    // change run number in xml file
                    (recentView[dic.Key] as RecentViewInfo).SuiteName = suite.Suite;

                    // refresh open recent button at file menu
                    toolsManager.RefreshRecentViewButton();
                }
            }
            serializeRecentView();

            // refresh open recent button at file menu
            toolsManager.RefreshRecentViewButton();
        }


        // subscription objective is maintaining open recent view list
        [EventSubscription(EventTopicNames.WellsUpdated, ThreadOption.UserInterface)]
        public void WellsUpdated(object sender, EventArgs eventArgs)
        {
            WirelineRunSelector runSelector = sender as WirelineRunSelector;

            if (runSelector == null)
            {
                return;
            }

            IWell well = runSelector.ContextMenuNode.Tag as IWell;

            if (well == null)
            {
                return;
            }

            // get editted well
            string _sessionKey = Guid.NewGuid().ToString();
            WellDataFacade facade = new WellDataFacade();
            well = facade.GetWellByID(_sessionKey, well.ID);
            SessionManager.GetInstance().CloseSession(_sessionKey);

            // check for all recentView that has editted well as primary well
            foreach (DictionaryEntry dic in recentView)
            {
                if ((dic.Value as RecentViewInfo).WellID == well.ID)
                {
                    // change run number in xml file
                    (recentView[dic.Key] as RecentViewInfo).WellName = well.WellName;

                    // refresh open recent button at file menu
                    toolsManager.RefreshRecentViewButton();
                }
            }
            serializeRecentView();

            // refresh open recent button at file menu
            toolsManager.RefreshRecentViewButton();
        }


        [EventSubscription(EventTopicNames.UnitSystemChanged, ThreadOption.UserInterface)]
        public void OnUnitSystemChanged(object sender, UnitSystemEventArgs eventArgs)
        {
            PressureChartView pcv = getActivePressureChartView();
            if (pcv != null)
            {
                pcv.PressureChart.View.SetUnitSystem(eventArgs.UnitSystem);
            }
        }

        

        [EventSubscription(FormationPressure.Interface.Constants.EventTopicNames.FormationPressureDataUpdated, ThreadOption.UserInterface)]
        public void OnFormationPressureDataUpdated(object sender, FormationPressureDataEventArgs e)
        {

            string _sessionKey = Guid.NewGuid().ToString();

            try
            {
                //FormationPressureData data = new FormationPressureFacade().GetPressureDataById(_sessionKey, e.formationPressureDataID);
                FormationPressureFacade facade = new FormationPressureFacade();
                FormationPressureData data = facade.GetPressureData(_sessionKey, e.formationPressureDataID.ToString());

                //Update all open Chart
                foreach (Object chartObject in mdiTabWorkspace.SmartParts)
                {
                    PressureChartView chartView = chartObject as PressureChartView;

                    if (chartView == null)
                        continue;

                    PressureChart chart = chartView.PressureChart;

                    if (!chart.View.WirelineRuns.Contains(data.WirelineRun))
                        continue;

                    //re-plot the chart
                    chart.Plotter.Plot(data);
                    chart.Plotter.RemoveSeriesWithoutPoints();
                }
            }
            catch (Exception ex)
            {
                ErrorDialog.ShowErrorDialog(ex, log);
            }
            finally
            {
                SessionManager.GetInstance().CloseSession(_sessionKey);
            }
        }

        [EventSubscription(FormationPressure.Interface.Constants.EventTopicNames.FormationPressureDataDeleting, ThreadOption.UserInterface)]
        public void OnFormationPressureDataDeleting(object sender, FormationPressureDataCancelEventArgs e)
        {
            PressureChartView chartView = getActivePressureChartView();

            if (chartView == null)
                return;

            FormationPressureFacade facade = new FormationPressureFacade();
            FormationPressureData data = facade.GetPressureDataById(chartView.SessionKey, e.formationPressureDataID);

            //Trendline verification for active chart
            if (!(PressureChartTrendLine.VerifyChartTrendLine(chartView.PressureChart, data)))
            {
                e.Cancel = true;
                return;
            }

            //Delete series point from all opened charts
            foreach (Object smartPart in mdiTabWorkspace.SmartParts)
            {
                chartView = smartPart as PressureChartView;

                if (chartView != null)
                {
                    foreach (PressureChartSeries series in chartView.PressureChart.Series)
                    {
                        series.Delete(data);
                    }

                    chartView.PressureChart.Plotter.RemoveSeriesWithoutPoints();
                }
            }
        }

        #endregion

        //YFC 20140403
        //Add Raise Event WirelineRunsAdded
        protected void OnWirelineRunsAdded(object[] runs)
        {
            if (this.WirelineRunsAdded != null)
            {
                this.WirelineRunsAdded(this, new EventArgs<object[]>(runs));
            }
        }

        //YFC 20140403
        //Create Publish Event untuk WirelineRundsAdded (Untuk Refresth RunSelector dan PretestData 
        //menggunakan method di runSelector) yang nanti dilisten oleh RunSelector
        [EventPublication("WirelineRunsAdded", PublicationScope.Global)]
        public event EventHandler<EventArgs<object[]>> WirelineRunsAdded;

        #region CommandHandler

        ////YFC Example Buat Command Handler
        //[CommandHandler("GradientTester")]
        //public void OnGradientTester(object sender, EventArgs e)
        //{
        //    PressureChartView activeChart = getActivePressureChartView();
        //    gradientLoadTester.PressureChart = activeChart.PressureChart;
        //    gradientLoadTester._sessionKey = activeChart.SessionKey;

        //    object[] runs = null; //YFC 20140403

        //    gradientLoadTester.ShowDialog();
        //    runs = gradientLoadTester.SelectedWirelineRuns;

        //    OnWirelineRunsAdded(runs); 
        //}

        [CommandHandler(Interface.Constants.CommandNames.OpenView)]
        public void OnOpenView(object sender, EventArgs e)
        {
            ////old code
            //openDialog.ShowDialog();

            //ARS-20110520
            //fixed for issue: new loaded view not focused automatically
            //mdiTabWorkspace.SmartPartActivated -= TabWorkspace_SmartPartActivated; //unregister event to avoid un-needed process run

            openDialog.ShowDialog();

            //mdiTabWorkspace.SmartPartActivated += TabWorkspace_SmartPartActivated; //re-register event to normalize process

            if (openDialog.DialogResult == DialogResult.OK)
            {
                setFocusAtTheNewLoadedTab(); //set the new opened view into first tab and set focus to it
            }
            //end of ARS-20110520
        }

        [CommandHandler(Interface.Constants.CommandNames.NewView)]
        public void OnNewView(object sender, EventArgs e)
        {
            showNewView();
        }

        [CommandHandler(Interface.Constants.CommandNames.SaveView)]
        public void OnSaveView(object sender, EventArgs e)
        {
            saveView(false);
        }

        [CommandHandler(Interface.Constants.CommandNames.SaveViewAs)]
        public void OnSaveAsView(object sender, EventArgs e)
        {
            saveView(true);
        }

        [CommandHandler(Interface.Constants.CommandNames.CloseView)]
        public void OnCloseView(object sender, EventArgs e)
        {
            if (getActivePressureChartView() != null)
            {
                mdiTabWorkspace.Close(getActivePressureChartView());
            }
        }

        [CommandHandler(Infrastructure.SharedUI.Interface.Constants.CommandNames.Print)]
        public void OnPrint(object sender, EventArgs e)
        {
            if (getActivePressureChartView() == null)
                return;

            PrintPreview printView = new PrintPreview();
            PressureChart chart = getActivePressureChartView().PressureChart;
            PressureChartView pressureChartView = getActivePressureChartView();

            foreach (WirelineRun wirelineRun in chart.View.WirelineRuns)
            {
                printView.AddWirelineRun(wirelineRun.ID);
            }

            //chart.CopyToClipboard();

            printView.UnitSystem = (unitService.UnitSystem ?? UnitSystem.METRIC);
            printView.SetActivePressureChartView(pressureChartView);
            try
            {
                printView.ShowDialog();
                printView.Dispose();
            }
            catch (Exception ex)
            {
                ErrorDialog.ShowErrorDialog(ex);
            }
        }

        [CommandHandler(Interface.Constants.CommandNames.View1)]
        [CommandHandler(Interface.Constants.CommandNames.View2)]
        [CommandHandler(Interface.Constants.CommandNames.View3)]
        [CommandHandler(Interface.Constants.CommandNames.View4)]
        [CommandHandler(Interface.Constants.CommandNames.View5)]
        public void OnRecentView(object sender, EventArgs e)
        {
            Guid viewID = (Guid)toolsManager.RecentView[(sender as Command).Name];
            ShowView(viewID);
        }
        #endregion


    }
}
