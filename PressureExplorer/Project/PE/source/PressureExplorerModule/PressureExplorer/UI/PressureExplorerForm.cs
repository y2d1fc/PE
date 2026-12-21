using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Security.Permissions;
using System.Windows.Forms;
using RWeb6.FW.Persistence;
using RWeb6.FW.Units;
using RWeb6.BO.FormationPressure;
using RWeb6.BO.Wireline;
using RWeb6.BO.WellData;
using RWeb6.UI.Windows.FormationPressure;
using RWeb6.UI.Windows.Chart;
using RWeb6.UI.Windows.Importer;
using RWeb6.UI.Windows.Wireline;
using Infragistics.Win;
using Infragistics.Win.UltraWinToolbars;
using Infragistics.Win.UltraWinTabbedMdi;
using Infragistics.Win.UltraWinDock;
using RWeb6.FW.Help;
using RWeb6.UI.Windows.WellData;
using System.Threading;
using RWeb6.UI.Windows.Base;
using RWeb6.UI.Windows.Database;
using log4net;
//using RWeb6.UI.Windows.Security.Authentication;
using Microsoft.Practices.CompositeUI.SmartParts;
using RWeb6.UI.Windows.ChartWorkspace;
using Microsoft.Practices.CompositeUI.EventBroker;
using RWeb.PressureExplorer.Properties;



namespace RWeb6.UI.Windows.PressureExplorer
{
    /// <summary>
    /// Represents the main form for Pressure Module.
    /// </summary>
    public partial class PressureExplorerForm : Form
    {
        #region Logging

        private static ILog logger = LogManager.GetLogger(typeof(PressureExplorerForm));

        #endregion

        #region Constants for Toolbar's tool key

        private const string ToolbarKeyStandard = "Standard";
        private const string ToolbarKeyChart = "Chart";

        private const string ToolKeyOpenDatabase = "Open Database";
        private const string ToolKeyHelpTopics = "Help Topics";
        private const string ToolKeyProjects = "Projects";
        private const string ToolKeyWells = "Wells";
        private const string ToolKeyNew = "New";
        private const string ToolKeyNewPressureView = "New Pressure View";
        private const string ToolKeyClose = "Close";
        private const string ToolKeyMetric = "Metric";
        private const string ToolKeyApi = "API";
        private const string ToolKeyImperial = "Imperial";
        private const string ToolKeyCustom = "Custom";
        private const string ToolKeyAbout = "About Pressure Workbench";
        private const string ToolKeyUnitSystem = "Unit System";
        private const string ToolKeyOpen = "Open";
        private const string ToolKeySave = "Save";
        private const string ToolKeySaveAs = "Save As...";
        private const string ToolKeyImportDataMenu = "Import Data Menu";
        private const string ToolKeyExportDataMenu = "Export Data Menu";
        private const string ToolKeyPrintMenu = "Print Menu";
        private const string ToolKeyWirelineRunList = "RunList";
        private const string ToolKeyExit = "Exit";

        private const string ToolKeyCopy = "Copy";

        private const string ToolKeyWirelineRunSelector = "Wireline Run Selector";
        private const string ToolKeyViewList = "View List";
        private const string ToolKeyChartNavigator = "Chart Navigator";
        private const string ToolKeyPretestData = "Pretest Data";
        private const string ToolKeyProperties = "Properties";
        private const string ToolKeySync = "Sync";

        private const string ToolKeyPointer = "Pointer";
        private const string ToolKeyZoom = "Zoom";
        private const string ToolKeyUnzoom = "Restore View";
        private const string ToolKeyGradient = "Gradient";
        private const string ToolKeyRegressionLine = "Regression Line";
        private const string ToolKeyText = "Text";
        private const string ToolKeyCopyChart = "Copy Chart";
        private const string ToolKeyLegend = "Legend";
        private const string ToolKeyPrint = "Print";
        private const string ToolKeyNormalized = "Normalized";
        private const string ToolKeySeriesSelection = "Series Selection";

        #endregion

        #region Constants for Dockable area

        private const string DockAreaKeyLeft = "Left";
        private const string DockAreaKeyBottom = "Bottom";
        private const string DockPaneKeyWirelineRunSelector = "Wireline Run Selector";
        private const string DockPaneKeyViewList = "View List";
        private const string DockPaneKeyPretestData = "Pretest Data";
        private const string DockPaneKeyProperties = "Properties";
        private const string DockPaneKeyChartNavigator = "Chart Navigator";
        private const string DockPaneKeyDataArea = "DataArea";

        #endregion

        #region Constants for this control
        private readonly string appSettingsFolder = Application.LocalUserAppDataPath;
        private readonly string layoutSettingFilePath = Application.LocalUserAppDataPath + "\\PressureExplorerLayout.xml";

        #endregion

        #region Event fires by this control
        public delegate void ActiveChartFormChangedEventHandler(PressureChartForm activeForm);
        public event ActiveChartFormChangedEventHandler ActiveChartFormChanged;

        public delegate void ViewLoadedEventHandler(RWeb6.BO.FormationPressure.GraphView.View loadedView);
        public event ViewLoadedEventHandler ViewLoaded;

        public event EventHandler<UnitChangedEventArgs> UnitSystemChanged;
        public class UnitChangedEventArgs : EventArgs
        {
            public UnitChangedEventArgs(UnitSystem newUnitSystem, UnitSystem oldUnitSystem)
            {
                this.newUnitSystem = newUnitSystem; this.oldUnitSystem = oldUnitSystem;
            }
            private UnitSystem newUnitSystem;
            public UnitSystem NewUnitSystem
            {
                get { return newUnitSystem; }
            }
            private UnitSystem oldUnitSystem;
            public UnitSystem OldUnitSystem
            {
                get { return oldUnitSystem; }
            }
        }

        #endregion

        #region Private members

        private UnitSystem currentUnitSystem = UnitSystem.METRIC; // Unit system for entire module
        private bool updatingToolbar = false;
        private PotentialModelDialogController potentialModeComponent;

        #endregion

        #region Constructor

        public PressureExplorerForm()
        {
            //// make the form invisible when loading...
            //this.Visible = false;

            InitializeComponent();

            if (!DesignMode)
            {
                // NOTE: for the trial version, we can disable these parts easily
                potentialModeComponent = new PotentialModelDialogController(this);
                // NOTE: uncomment this to add plotSeriesSelecotor menu item to the main menu..
                // PlotSeriesSelectorController PlotSeriesSelectorComponent = new PlotSeriesSelectorController(this);

                openDialog = new OpenDialog();
                printPreview = new PrintPreview();

                registerEventHandler();
            }
        }

        #endregion

        #region properties

        public UltraToolbarsManager ToolBarsManager
        {
            //TODO: necessary permission???
            [UIPermission(SecurityAction.Demand, Unrestricted = true)]
            get { return this.ultraToolbarsManager; }
        }

        public UltraToolbar MainMenu
        {
            get { return ToolBarsManager.Toolbars["Menu Bar"]; }
        }

        public UnitSystem CurrentUnitSystem
        {
            get { return currentUnitSystem; }
        }

        #endregion

        #region Form event handler

        private void PressureWorkbenchForm_Load(object sender, EventArgs e)
        {
            if (!DesignMode)
            {
                setCurrentUnitSystemOnToolbar();

                loadSettings();

                authorizeToolbar();

                updateToolbar();
                updateStatusBar();
                //propertyList.AddSelectionService(viewList1);
                //propertyList.AddSelectionService(pressureDataGrid);
                wirelineRunSelector.UnitSystem = currentUnitSystem;
                pressureDataGrid.ReadOnly = false;

                Activate();//Set the focus to this form
            }
        }

        private void PressureWorkbenchForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            saveSettings();
        }

        private void updateStatusBar()
        {
            try
            {
                ultraStatusBar.Panels["User"].Text = System.Threading.Thread.CurrentPrincipal.Identity.Name;
                ultraStatusBar.Panels["Database"].Text = SessionFactory.Instance().Database;
                ultraStatusBar.Panels["Server"].Text = SessionFactory.Instance().Server;
            }
            catch(Exception ex)
            {
                logger.Error(ex.Message, ex);
            }
        }

        #endregion

        #region WirelineRun selector event handler

        private void wirelineRunSelector_WirelineRunNodeBeforeUncheck(object sender, WirelineRunCancelEventArgs e)
        {
            PressureChartForm pcm = GetActivePressureChartForm();

            if (pcm != null)
                e.Cancel = !(PressureChartTrendLine.VerifyChartTrendLine(pcm.Chart, e.WirelineRun));
        }

        private void wirelineRunSelector_WirelineRunSelected(Object sender, WirelineRunEventArgs e)
        {
            WirelineRun wirelineRun = e.WirelineRun;
            viewList1.AddWirelineRun(wirelineRun);
            openDialog.AddWirelineRun(wirelineRun);

            PressureChartForm form = GetActivePressureChartForm();
            if (form == null)
            {
                return;
            }
            Cursor = Cursors.WaitCursor;
            setUnit(wirelineRun);
            form.Chart.View.AddDataRun(wirelineRun);
            pressureDataGrid.AddWirelineRun(wirelineRun);

            //refreshToolbarRunList(form.Chart.View);
            Cursor = Cursors.Default;
        }

        private void wirelineRunSelector_WirelineRunUnselected(Object sender, WirelineRunEventArgs e)
        {
            WirelineRun wirelineRun = e.WirelineRun;
            viewList1.RemoveWirelineRun(wirelineRun);
            openDialog.RemoveWirelineRun(wirelineRun);

            PressureChartForm form = GetActivePressureChartForm();
            if (form == null)
            {
                return;
            }
            form.Chart.View.RemoveDataRun(wirelineRun);
            pressureDataGrid.RemoveWirelineRun(wirelineRun);
            // refreshToolbarRunList(form.Chart.View);
        }

        private void wirelineRunSelector_WirelinerunDeleting(Object sender, WirelineRunCancelEventArgs e)
        {
            ArrayList closedTabList = new ArrayList();

            //Remove run from opened chart
            foreach (MdiTabGroup tabGroup in ultraTabbedMdiManager.TabGroups)
            {
                foreach (MdiTab tab in tabGroup.Tabs)
                {
                    PressureChart chart = ((PressureChartForm)tab.Form).Chart;
                    IList runs = chart.View.WirelineRuns;

                    if (runs.Contains(e.WirelineRun))
                    {
                        //If the view only contain 1 run, don't removed the run. So the view can be deleted by cascade mechanism
                        if ((runs.Count - 1) == 0)
                            closedTabList.Add(tab);
                        else
                            chart.View.RemoveDataRun(e.WirelineRun);

                        //Clean up run data from pressuredatagrid
                        if (tab.IsSelected)
                            pressureDataGrid.RemoveWirelineRun(e.WirelineRun);
                    }
                }
            }

            //Close tab that have no data
            foreach (MdiTab tab in closedTabList)
                closeTab(tab, false);

        }

        private void wirelineRunSelector_WirelinerunDeleted(Object sender, EventArgs e)
        {
            viewList1.RefreshList();
        }

        private bool wirelineRunSelector_PrimaryWirelineRun(WirelineRun wirelineRun)
        {
            PressureChartForm pcm = GetActivePressureChartForm();
            RWeb6.BO.FormationPressure.GraphView.View view;
            bool result = false;

            if (pcm != null)
            {
                view = pcm.Chart.View;
                bool viewSaved = !FormationPressureFacade.isObjectUnsaved(view);
                //if (view != null && view.ID != Guid.Empty)
                //{
                //    foreach (WirelineRun wr in view.WirelineRuns)
                //    {
                //        if (wr == wirelineRun && view.WirelineRun != wr)
                //            result = true;
                //    }
                //}

                if (view != null && viewSaved)
                {
                    foreach (WirelineRun wr in view.WirelineRuns)
                    {
                        if (wr == wirelineRun && view.WirelineRun != wr)
                            result = true;
                    }
                }
            }

            return result;
        }

        private void wirelineRunSelector_WirelineRunSetAsPrimaryRun(WirelineRun wirelineRun, bool changePrimaryRun)
        {
            PressureChartForm pcm = GetActivePressureChartForm();
            RWeb6.BO.FormationPressure.GraphView.View view;

            if (pcm != null)
            {
                view = pcm.Chart.View;
                bool viewSaved = !FormationPressureFacade.isObjectUnsaved(view);
                if (view != null && viewSaved)
                {
                    if (changePrimaryRun)
                    {
                        if (view.WirelineRuns.Count > 1)
                        {
                            foreach (WirelineRun wr in view.WirelineRuns)
                            {
                                if (wr != wirelineRun)
                                    wirelineRun = wr;
                            }
                        }
                    }

                    view.WirelineRun = wirelineRun;
                    view.ChangePrimaryRun();
                }
            }
        }

        private void wirelineRunSelector_ImportJob(Project project, Well well)
        {
            openImportDataWizard(project, well);
        }

        private void wirelineRunSelector_WirelineRunColorChanged(Object sender, WirelineRunEventArgs e)
        {
            foreach (MdiTabGroup tabGroup in ultraTabbedMdiManager.TabGroups)
            {
                foreach (MdiTab tab in tabGroup.Tabs)
                {
                    if (tab.Form is PressureChartForm)
                    {
                        PressureChartForm pcm = (PressureChartForm)tab.Form;

                        if (pcm.Chart.View.WirelineRuns.Contains(e.WirelineRun))
                        {
                            pcm.Chart.Plotter.Plot(e.WirelineRun);
                            pcm.Chart.Plotter.RemoveSeriesWithoutPoints();
                        }
                    }
                }
            }
        }

        private void wirelineRunSelector_WellsDataChanged(object sender, EventArgs e)
        {
            PressureChartForm pcm = GetActivePressureChartForm();

            if (pcm != null)
                pressureDataGrid.SetSelectedWirelineRun(pcm.Chart.View.WirelineRuns);
        }

        #endregion

        #region PressureDataGrid event handler

        void pressureDataGrid_FormationPressureDataDeleting(object sender, Infragistics.Win.UltraWinDataSource.RowDeletingEventArgs e)
        {

            FormationPressureData fpData = ((PressureDataGrid)sender).CurrentFormationPressureData;

            PressureChartForm pcm = GetActivePressureChartForm();

            if (pcm != null)
            {
                //Trendline verification for active chart
                if (!(PressureChartTrendLine.VerifyChartTrendLine(pcm.Chart, fpData)))
                {
                    e.Cancel = true;
                    return;
                }
            }

            //Delete series point from all opened charts
            foreach (MdiTabGroup tabGroup in ultraTabbedMdiManager.TabGroups)
            {
                foreach (MdiTab tab in tabGroup.Tabs)
                {
                    if (tab.Form is PressureChartForm)
                    {
                        pcm = (PressureChartForm)tab.Form;

                        List<PressureChartSeries> removedSeries = new List<PressureChartSeries>();

                        foreach (PressureChartSeries series in pcm.Chart.Series)
                        {
                            series.Delete(fpData);
                            if (series.Count == 0) removedSeries.Add(series);
                        }

                        //Clean chart from series that has empty data
                        foreach (PressureChartSeries series in removedSeries)
                            pcm.Chart.RemoveSeries(series);
                    }
                }
            }

            FormationPressureFacade fpFacade = new FormationPressureFacade();

            //Persist to database
            fpFacade.Delete(fpData);
        }

        private void pressureDataGrid_FormationPressureDataUpdated(object sender, FormationPressureData pressureData)
        {
            //Update all opened Chart
            foreach (MdiTabGroup tabGroup in ultraTabbedMdiManager.TabGroups)
            {
                foreach (MdiTab tab in tabGroup.Tabs)
                {
                    if (!(tab.Form is PressureChartForm)) 
                        continue;

                    PressureChartForm pcm = (PressureChartForm)tab.Form;

                    if (!pcm.Chart.View.WirelineRuns.Contains(pressureData.WirelineRun)) 
                        continue;

                    //re-plot the chart
                    pcm.Chart.Plotter.Plot(pressureData.WirelineRun);
                    pcm.Chart.Plotter.RemoveSeriesWithoutPoints();
                }
            }

            //Refresh the icon in the run selector
            if (pressureData.WirelineRun.FormationPressureData.Count == 1)
            {
                wirelineRunSelector.Reload();
                setSelectedWirelineRuns();
            }
        }

        #endregion

        #region TabbedMdi event handler

        /// <summary>
        /// A chart is in tab selected.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ultraTabbedMdiManager_TabActivated(object sender, Infragistics.Win.UltraWinTabbedMdi.MdiTabEventArgs e)
        {
            PressureChartForm form = GetActivePressureChartForm();
            if (form != null && form.Chart.View != null) // TODO: Add flag for normalize view
            {
                if (!form.Chart.View.UnitSystem.Equals(currentUnitSystem))
                {
                    form.Chart.View.SetUnitSystem(currentUnitSystem);
                }

                wirelineRunSelector.WirelineRunNodeBeforeUncheck -= wirelineRunSelector_WirelineRunNodeBeforeUncheck;
                wirelineRunSelector.SetSelectedWirelineRuns(form.Chart.View.WirelineRuns);
                wirelineRunSelector.WirelineRunNodeBeforeUncheck += wirelineRunSelector_WirelineRunNodeBeforeUncheck;

                //// set Main wirelineRun
                //if (form.Chart.View.ID != new Guid("{00000000-0000-0000-0000-000000000000}"))
                //    wirelineRunSelector.SetMainWirelineRun(form.Chart.View.WirelineRun);
                // set Main wirelineRun
                if (!FormationPressureFacade.isObjectUnsaved(form.Chart.View))
                    wirelineRunSelector.SetMainWirelineRun(form.Chart.View.WirelineRun);
                else
                    wirelineRunSelector.UnsetMainWirelineRun();
                pressureDataGrid.SetSelectedWirelineRun(form.Chart.View.WirelineRuns);
                pressureChartNavigator.LoadPressureChart(form.Chart);
                updateToolbar();
            }

            OnActiveChartFormChanged(form);
        }

        private void ultraTabbedMdiManager_TabClosing(object sender, CancelableMdiTabEventArgs e)
        {
            PressureChartForm pcf = e.Tab.Form as PressureChartForm;

            if (pcf != null)
            {
                if (pcf.Chart.IsDirty && enableSaveConfirmation)
                {
                    e.Tab.Activate();
                    DialogResult dialog = SaveConfirmationDialog.ShowDialog(pcf.Chart.View);

                    if (dialog == DialogResult.Cancel)
                    {
                        e.Cancel = true;
                        return;
                    }
                    else if (dialog == DialogResult.OK)
                    {
                        if (!saveView())
                        {
                            e.Cancel = true;
                            return;
                        }
                    }
                }
                e.Tab.Tag = pcf.Chart;
                wirelineRunSelector.UnsetMainWirelineRun();
            }
        }

        private void ultraTabbedMdiManager_TabClosed(object sender, MdiTabEventArgs e)
        {
            PressureChart pressureChart = e.Tab.Tag as PressureChart;

            if (pressureChart != null)
            {
                //unsubscribe from property list
                propertyList.RemoveSelectionService(pressureChart);

                bool viewSaved = !FormationPressureFacade.isObjectUnsaved(pressureChart.View);
                if (pressureChart.IsDirty && viewSaved && enableSaveConfirmation)
                    new FormationPressureFacade().RefreshView(pressureChart.View);
            }

            // no Chart form active
            if (ultraTabbedMdiManager.ActiveTab == null)
            {
                pressureChartNavigator.Reset();
                wirelineRunSelector.SetSelectedWirelineRuns(null);
                pressureDataGrid.SetSelectedWirelineRun(null);

                OnActiveChartFormChanged(null);
            }

            enableSaveConfirmation = true;
        }

        private void ultraTabbedMdiManager_MouseEnterElement(object sender, UIElementEventArgs e)
        {
            if (!fullscreenEventHandlerAdded)
            {
                e.Element.Control.DoubleClick += UIElementControl_DoubleClick;
                fullscreenEventHandlerAdded = true;
            }
        }

        private void ultraTabbedMdiManager_MouseLeaveElement(object sender, UIElementEventArgs e)
        {
            if (fullscreenEventHandlerAdded)
            {
                e.Element.Control.DoubleClick -= UIElementControl_DoubleClick;
                fullscreenEventHandlerAdded = false;
            }
        }

        private void UIElementControl_DoubleClick(object sender, EventArgs e)
        {
            FullScreen = !FullScreen;
        }

        #endregion

        #region UltraToolbar event handler

        private void ultraToolbarsManager_ToolClick(object sender, Infragistics.Win.UltraWinToolbars.ToolClickEventArgs e)
        {
            if (updatingToolbar)
            {
                return;
            }

            //try
            //{
            switch (e.Tool.Key)
            {
                // File menu
                case ToolKeyOpenDatabase:
                    DBConnectionFacade.SetDatabaseConnection();
                    break;
                case ToolKeyProjects:
                    openProjectDialog();
                    break;
                case ToolKeyWells:
                    openWellDialog();
                    break;
                case ToolKeyNewPressureView:
                    newView();
                    break;
                case ToolKeyOpen:
                    openView();
                    break;
                case ToolKeySave:
                    saveView();
                    break;
                case "SaveMenu":
                    saveView();
                    break;
                case ToolKeySaveAs:
                    saveView(true);
                    break;
                case ToolKeyClose:
                    closeActiveView();
                    break;
                case ToolKeyHelpTopics:
                    openHelpTopics();
                    break;
                case ToolKeyAbout:
                    SplashScreen.ShowAboutDialog();
                    break;
                case ToolKeyExit:
                    Close();
                    break;
                // Edit menu
                case ToolKeyCopy:
                    if (GetActivePressureChartForm() != null)
                        GetActivePressureChartForm().Chart.CopyToClipboard();
                    break;
                // View menu
                case ToolKeyWirelineRunSelector:
                    showAndActivateDockPane(DockPaneKeyWirelineRunSelector);
                    break;
                case ToolKeyViewList:
                    showAndActivateDockPane(DockPaneKeyDataArea);
                    activateTab("ViewList");
                    break;
                case ToolKeyPretestData:
                    showAndActivateDockPane(DockPaneKeyDataArea);
                    activateTab("PretestData");
                    break;
                case ToolKeyProperties:
                    showAndActivateDockPane(DockPaneKeyProperties);
                    break;
                case ToolKeyChartNavigator:
                    showAndActivateDockPane(DockPaneKeyChartNavigator);
                    break;
                case ToolKeySync:
                    //synchronizeDatabase();
                    break;

                // Chart menu
                case ToolKeyPointer:
                    setToolToCurrentChart("Pointer", ((StateButtonTool)e.Tool).Checked);
                    break;
                case "drag":
                    setToolToCurrentChart("drag", ((StateButtonTool)e.Tool).Checked);
                    break;
                case ToolKeyZoom:
                    setToolToCurrentChart("ZoomIn", ((StateButtonTool)e.Tool).Checked);
                    break;
                case ToolKeyUnzoom:
                    setToolToCurrentChart("ZoomOut", true);
                    break;
                case ToolKeyGradient:
                    setToolToCurrentChart("Line", ((StateButtonTool)e.Tool).Checked);
                    break;
                case ToolKeyRegressionLine:
                    setToolToCurrentChart("Regression", ((StateButtonTool)e.Tool).Checked);
                    break;
                case ToolKeySeriesSelection:
                    setToolToCurrentChart("SeriesSelection", ((StateButtonTool)e.Tool).Checked);
                    break;
                case ToolKeyText:
                    setToolToCurrentChart("Text", ((StateButtonTool)e.Tool).Checked);
                    break;
                case "Horizontal Line":
                    setToolToCurrentChart("HorizontalLine", ((StateButtonTool)e.Tool).Checked);
                    break;
                case ToolKeyCopyChart:
                    if (GetActivePressureChartForm() != null)
                        GetActivePressureChartForm().Chart.CopyToClipboard();
                    break;
                case ToolKeyPrint:
                    doPrintPreview();
                    break;
                case ToolKeyPrintMenu:
                    doPrintPreview();
                    break;
                case ToolKeyNormalized:
                    if (GetActivePressureChartForm() != null)
                        GetActivePressureChartForm().Chart.PotentialMode = ((StateButtonTool)e.Tool).Checked;
                    break;
                case ToolKeyExportDataMenu:
                    exportToExcel();
                    break;
                case ToolKeyImportDataMenu:
                    openImportDataWizard(null, null);
                    break;

                case "Potential Mode":
                    //PopupControlContainerTool popupContainerTool = (PopupControlContainerTool)sender;
                    //popupContainerTool.Control = new PotentialModePanel(getActivePressureChartForm().Chart);
                    if (GetActivePressureChartForm() != null)
                    {
                        PressureChart chart = GetActivePressureChartForm().Chart;
                        chart.PotentialMode = !chart.PotentialMode;
                    }
                    break;

            }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message + (ex.InnerException == null ? string.Empty : "\n" + ex.InnerException.Message));
            //}
        }

        //private void synchronizeDatabase()
        //{
        //    Synchronizer s = new Synchronizer();
        //    s.StartPosition = FormStartPosition.CenterScreen;
        //    s.ShowInTaskbar = true;
        //    s.Synchronize();
        //}

        private void activateTab(string key)
        {
            ultraTabControl.Tabs[key].Visible = true;
            ultraTabControl.Tabs[key].Selected = true;
        }

        private void exportToExcel()
        {
            SaveFileDialog sf = new SaveFileDialog();
            sf.RestoreDirectory = true;
            sf.Title = "Export Data";
            sf.Filter = "Excel File (*.xls)|*.xls|All files (*.*)|*.*";
            if (sf.ShowDialog() == DialogResult.OK)
            {
                string filePath = sf.FileName;
                pressureDataGrid.ExportToExcel(filePath);
            }
        }

        private void openImportDataWizard(Project project, Well well)
        {
            //ImporterDialog.Show(typeof(FormationPressureData), currentUnitSystem);
            ImporterDialog.Show(typeof(FormationPressureData), currentUnitSystem, project, well);
            ReloadRunSelector();
        }

        internal bool saveView()
        {
            return saveView(false);
        }

        internal bool saveView(bool saveAsNew)
        {
            PressureChartForm pcf = GetActivePressureChartForm();

            if (pcf != null)
            {
                //TODO: very bad design... the View does not always reflect the state of it's chart, need update....
                pcf.Chart.updateAllViewObjects();

                if (FormationPressureFacade.isObjectUnsaved(pcf.Chart.View))
                {
                    if (SaveDialog.ShowSave(pcf.Chart.View, this) == DialogResult.OK)
                    {
                        pcf.Text = pcf.Chart.View.Description;
                        viewList1.RefreshList();
                        wirelineRunSelector.SetMainWirelineRun(pcf.Chart.View.WirelineRun);
                    }
                    else
                        return false;
                }
                else if (saveAsNew)
                {
                    RWeb6.BO.FormationPressure.GraphView.View oldView = pcf.Chart.View;
                    RWeb6.BO.FormationPressure.GraphView.View newView;
                    if (SaveDialog.ShowSaveAs(oldView, this, out newView) == DialogResult.OK)
                    {
                        viewList1.RefreshList();
                        closeTab(ultraTabbedMdiManager.ActiveTab, false);
                        loadViewInTabbedMdi(newView);
                    }
                    else
                        return false;
                }
                else
                {
                    // just save the view if it it not new view and is not specified save as...
                    new FormationPressureFacade().Save(pcf.Chart.View);
                }

                return true;
            }
            else
                return false;
        }


        /// <summary>
        /// Set a tool to all opened pressure view chart.
        /// </summary>
        /// <param name="tool"></param>
        private void setToolToCurrentChart(string tool, bool selected)
        {
            PressureChartForm f = GetActivePressureChartForm();
            if (f != null)
                f.Chart.CurrentTool = selected ? tool : "Pointer";
        }

        private void ultraToolbarsManager_ToolValueChanged(object sender, ToolEventArgs e)
        {
            if (e.Tool.Key == ToolKeyUnitSystem) // Unit system is changed
            {   
                Cursor = Cursors.WaitCursor;
                
                ComboBoxTool tool = (ComboBoxTool)e.Tool;
                
                if (currentUnitSystem.ToString() != tool.SelectedItem.ToString())
                {
                    setUnitSystem(tool.SelectedItem.ToString());
                }

                if (GetActivePressureChartForm() == null)
                {
                    Cursor = Cursors.Default;
                    return;
                }

                pressureChartNavigator.Refresh();
                propertyList.Refresh();
                Cursor = Cursors.Default;
            }

        }

        #endregion

        #region ViewList event handler

        /// <summary>
        /// Load selected view.
        /// </summary>
        /// <param name="v"></param>
        private void viewList1_ViewSelected(RWeb6.BO.FormationPressure.GraphView.View v)
        {
            MdiTab tab = GetMdiTabFromView(v);

            if (tab != null)
            {
                new FormationPressureFacade().RefreshView(v);
                closeTab(tab, false);
            }

            filterFormationPressureData(v);
            loadViewInTabbedMdi(v);
        }

        //added by wahyu
        private void filterFormationPressureData(RWeb6.BO.FormationPressure.GraphView.View v)
        {
            string runStatus = openDialog.SelectedRunStatus;
            if (runStatus == "(No Filter)" || String.IsNullOrEmpty(runStatus))
            {
                foreach (WirelineRun wr in v.WirelineRuns)
                {
                    wr.FormationPressureData.Clear();
                    CollectionLoader cl = new CollectionLoader();
                    wr.FormationPressureData = cl.LoadCollection(typeof(FormationPressureData), "WirelineRun.ID", (object)wr.ID);
                }
            }
            else
            {
                foreach (WirelineRun wr in v.WirelineRuns)
                {
                    Hashtable parameters = new Hashtable();
                    parameters.Add("WirelineRun.ID", (object)wr.ID);
                    parameters.Add("PretestResult", (object)runStatus);
                    wr.FormationPressureData.Clear();
                    CollectionLoader cl = new CollectionLoader();
                    wr.FormationPressureData = cl.LoadCollection(typeof(FormationPressureData), parameters);
                }
            }
        }

        private void viewList1_ViewDeleted(RWeb6.BO.FormationPressure.GraphView.View v)
        {
            // Check whether this is an open view, if so close it
            MdiTab tab = GetMdiTabFromView(v);

            if (tab != null)
            {
                closeTab(tab, false);
            }
        }

        #endregion

        #region XYChart event handler

        private void Chart_CurrentToolChanged(object sender, string oldTool, string newTool)
        {
            updateToolbar();
        }

        #endregion

        #region Utility

        internal void ReloadRunSelector()
        {
            wirelineRunSelector.Reload();
            setSelectedWirelineRuns();
        }

        private void registerEventHandler()
        {
            openDialog.ViewSelected += viewList1_ViewSelected;
            pressureDataGrid.FormationPressureDataDeleting += pressureDataGrid_FormationPressureDataDeleting;
            pressureDataGrid.FormationPressureDataUpdated += pressureDataGrid_FormationPressureDataUpdated;

            wirelineRunSelector.WirelineRunNodeBeforeUncheck += wirelineRunSelector_WirelineRunNodeBeforeUncheck;
            wirelineRunSelector.ProjectsDataChanged += wirelineRunSelector_WellsDataChanged;
            wirelineRunSelector.ImportJob += wirelineRunSelector_ImportJob;
            wirelineRunSelector.WirelineRunPrimaryRun += wirelineRunSelector_PrimaryWirelineRun;
            wirelineRunSelector.WirelineRunSetAsPrimaryRun += wirelineRunSelector_WirelineRunSetAsPrimaryRun;
            wirelineRunSelector.WirelineRunColorChanged += wirelineRunSelector_WirelineRunColorChanged;
            wirelineRunSelector.WellsDataChanged += wirelineRunSelector_WellsDataChanged;
            wirelineRunSelector.SuiteDataChanged += wirelineRunSelector_WellsDataChanged;

            ultraTabbedMdiManager.MouseEnterElement += ultraTabbedMdiManager_MouseEnterElement;
            ultraTabbedMdiManager.MouseLeaveElement += ultraTabbedMdiManager_MouseLeaveElement;
        }

        private void setUnit(WirelineRun wr)
        {
            UnitSetter us = new UnitSetter(currentUnitSystem);
            us.SetUnits(wr);
            foreach (FormationPressureData fpd in wr.FormationPressureData)
            {
                us.SetUnits(fpd);
            }
        }

        private void closeActiveView()
        {
            // TODO: check dirty flag and prompt for save
            PressureChartForm pcf = GetActivePressureChartForm();
            if (pcf != null)
            {
                pcf.Close();
            }
        }

        private void closeAllView()
        {
            //closeActiveView();
            foreach (MdiTabGroup tg in ultraTabbedMdiManager.TabGroups)
            {
                foreach (MdiTab tab in tg.Tabs)
                {
                    closeTab(tab, false);
                }
            }
            // recheck
            if (ultraTabbedMdiManager.TabGroups.Count > 0)
            {
                closeAllView();
            }
        }

        private void openHelpTopics()
        {
            if (System.IO.File.Exists(Helper.HELP_FILE))
            {
                System.Diagnostics.Process.Start(Helper.HELP_FILE);
            }
            else
            {
                MessageBox.Show("Help file not found!");
            }
        }

        private void openProjectDialog()
        {
            wirelineRunSelector.EditProject(null);
        }

        private void openWellDialog()
        {
            wirelineRunSelector.EditWell(null);
        }

        private void setSelectedWirelineRuns()
        {
            if (GetActivePressureChartForm() != null)
            {
                IList runs = GetActivePressureChartForm().Chart.View.WirelineRuns;
                if (runs != null)
                {
                    wirelineRunSelector.WirelineRunNodeBeforeUncheck -= wirelineRunSelector_WirelineRunNodeBeforeUncheck;
                    wirelineRunSelector.SetSelectedWirelineRuns(runs);
                    wirelineRunSelector.WirelineRunNodeBeforeUncheck += wirelineRunSelector_WirelineRunNodeBeforeUncheck;
                }
            }
        }

        private void doPrintPreview()
        {
            Cursor = Cursors.WaitCursor;
            if (GetActivePressureChartForm() != null)
            {
                printPreview.RemoveAllWirelineRuns();
                foreach (WirelineRun wirelineRun in GetActivePressureChartForm().Chart.View.WirelineRuns)
                {
                    printPreview.AddWirelineRun(wirelineRun);
                }
                //string templateFile = System.Windows.Forms.Application.StartupPath + "\\tChart.ten";
                //string chartFile = System.Windows.Forms.Application.StartupPath + "\\tChart.bmp";
                //Steema.TeeChart.Export.TemplateExport template = new Steema.TeeChart.Export.TemplateExport(GetActivePressureChartForm().Chart.Chart.Chart);
                //GetActivePressureChartForm().Chart.Chart.Chart.Export.Template.Save(templateFile);                
                //template.Save(System.Windows.Forms.Application.StartupPath + "\\tChart.ten");


                //GetActivePressureChartForm().Chart.CopyToClipboard();
                GetActivePressureChartForm().CopyToClipboard();


            }
            printPreview.UnitSystem = (currentUnitSystem == null ? UnitSystem.METRIC : currentUnitSystem);
            try { printPreview.ShowDialog(); }
            catch { };
            Cursor = Cursors.Default;
        }

        private void setUnitSystem(string unitSystemName)
        {
            UnitSystem oldUnitSystem = currentUnitSystem;

            // Set current unit system
            switch (unitSystemName)
            {
                case "Metric":
                    currentUnitSystem = UnitSystem.METRIC;
                    break;
                case "Imperial":
                    currentUnitSystem = UnitSystem.IMPERIAL;
                    break;
                case "API":
                    currentUnitSystem = UnitSystem.API;
                    break;
                case "Custom":
                    currentUnitSystem = UnitSystem.CUSTOM;
                    break;
            }

            // Tell everybody unit system is changed            
            PressureChartForm pcm = GetActivePressureChartForm();

            if (pcm != null)
            {
                pcm.Chart.View.SetUnitSystem(currentUnitSystem);
                
            }

            pressureDataGrid.SetUnitSystem(currentUnitSystem);
            wirelineRunSelector.UnitSystem = currentUnitSystem;

            OnUnitSystemChanged(currentUnitSystem, oldUnitSystem);
            
        }

        internal PressureChartForm GetActivePressureChartForm()
        {
            if (ultraTabbedMdiManager.ActiveTab != null)
            {
                if (ultraTabbedMdiManager.ActiveTab.Form.GetType() == typeof(PressureChartForm))
                {
                    return (PressureChartForm)ultraTabbedMdiManager.ActiveTab.Form;
                }
            }
            return null;
        }

        private bool loadLastViewFromSetting()
        {
            try
            {
                if (RWeb.PressureExplorer.Properties.Settings.Default.LastViewGUID == Guid.Empty) return false;

                loadViewInTabbedMdi(RWeb.PressureExplorer.Properties.Settings.Default.LastViewGUID);
            }
            catch  // view is deleted in the database or other condition
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Create new view and load it in tabbed Mdi.
        /// </summary>
        private void newView()
        {
            FormationPressureFacade fpf = new FormationPressureFacade();
            RWeb6.BO.FormationPressure.GraphView.View v = fpf.CreateView();

            //// generate the id for this view immediately so we can distinguish unsaved views!!!!
            //v.ID = Guid.NewGuid();

            v.User = System.Threading.Thread.CurrentPrincipal.Identity;
            v.Description = makeNewViewDescription();
            loadViewInTabbedMdi(v);
        }

        /// <summary>
        /// Open a saved view and load it in tabbed Mdi.
        /// </summary>
        private void openView()
        {
            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                foreach (MdiTab tab in ultraTabbedMdiManager.TabGroups[0].Tabs)
                {
                    if (tab.TextResolved == ((RWeb6.BO.FormationPressure.GraphView.View)openDialog.Tag).Description)
                    {
                        tab.Activate();
                    }
                }
            }

        }

        /// <summary>
        /// Get description for new view (format: View + <sequence number>).
        /// </summary>
        /// <returns></returns>
        private string makeNewViewDescription()
        {
            int i = 1;
            string viewName = string.Empty;
            while (String.IsNullOrEmpty(viewName))
            {
                bool found = false;
                for (int j = 0; j < ultraTabbedMdiManager.TabGroups.Count; j++)
                {
                    for (int k = 0; k < ultraTabbedMdiManager.TabGroups[j].Tabs.Count; k++)
                    {
                        if (isPressureChartForm(ultraTabbedMdiManager.TabGroups[j].Tabs[k].Form))
                        {
                            if (((PressureChartForm)ultraTabbedMdiManager.TabGroups[j].Tabs[k].Form).Chart.View.Description == "View" + i.ToString())
                            {
                                found = true;
                                break;
                            }
                        }
                    }
                    if (found)
                    {
                        break;
                    }
                }
                if (!found)
                {
                    viewName = "View" + i.ToString();
                }
                i++;
            }
            return viewName;
        }

        /// <summary>
        /// Add a tab and load view into it.
        /// </summary>
        /// <param name="v"></param>
        private void loadViewInTabbedMdi(RWeb6.BO.FormationPressure.GraphView.View v)
        {
            // Load view and show it in new tab

            v.SetUnitSystem(currentUnitSystem);
            PressureChartForm pcm = new PressureChartForm();
            pcm.MdiParent = this;
            pcm.Text = v.Description;

            //TODO: change to ChartTool class later
            //pcm.Chart.CurrentToolChanged += new XYChart.CurrentToolChangedEventHandler(Chart_CurrentToolChanged);
            //pcm.Chart.CurrentTool = ChartTool.Empty;
            pcm.Chart.CurrentToolChanged += new XYChart.CurrentToolChangedEventHandler(Chart_CurrentToolChanged);
            pcm.Chart.CurrentTool = "pointer";

            updateToolbar();
            pressureChartNavigator.LoadPressureChart(pcm.Chart);
            pcm.Chart.LoadView(v);
            pcm.Show();

            if (ViewLoaded != null)
                ViewLoaded(v);

            // Make chart being watched by property list
            propertyList.AddSelectionService(pcm.Chart);
        }

        private void loadViewInTabbedMdi(Guid viewID)
        {
            loadViewInTabbedMdi(new FormationPressureFacade().GetViewByID(viewID));
        }

        //TODO: added by wahyu
        //private void loadViewInTabbedMdi(Guid viewID, string property, string value)
        //{
        //    loadViewInTabbedMdi(new FormationPressureFacade().GetViewByID(viewID, property, value));
        //}

        /// <summary>
        /// Check whether a view has been loaded in one of the tabs.
        /// </summary>
        /// <param name="v"></param>
        /// <returns></returns>
        public MdiTab GetMdiTabFromView(RWeb6.BO.FormationPressure.GraphView.View v)
        {
            for (int i = 0; i < ultraTabbedMdiManager.TabGroups.Count; i++)
            {
                for (int j = 0; j < ultraTabbedMdiManager.TabGroups[i].Tabs.Count; j++)
                {
                    if (ultraTabbedMdiManager.TabGroups[i].Tabs[j].Form.GetType() == typeof(PressureChartForm))
                    {
                        if (v.ID == ((PressureChartForm)ultraTabbedMdiManager.TabGroups[i].Tabs[j].Form).Chart.View.ID)
                        {
                            return ultraTabbedMdiManager.TabGroups[i].Tabs[j];
                        }
                    }
                }
            }
            return null;
        }

        public PressureChartForm GetPressureChartFormFromView(RWeb6.BO.FormationPressure.GraphView.View v)
        {
            return GetMdiTabFromView(v).Form as PressureChartForm;
        }

        /// <summary>
        /// Show current unit system in dropdown button.
        /// </summary>
        private void setCurrentUnitSystemOnToolbar()
        {
            ComboBoxTool tool = (ComboBoxTool)ultraToolbarsManager.Tools[ToolKeyUnitSystem];
            tool.SelectedIndex = Settings.Default.LastUnitSystemIndex;
        }

        private void authorizeToolbar()
        {
            UltraToolbar toolbar = ultraToolbarsManager.Toolbars[ToolbarKeyStandard];
            try
            {
                CanSavePressureViews saveViewPermission = new CanSavePressureViews();
                saveViewPermission.Demand();
                ((PopupMenuTool)toolbar.Tools["SaveMenu"]).SharedProps.Enabled = true;
            }
            catch
            {
                ((PopupMenuTool)toolbar.Tools["SaveMenu"]).SharedProps.Enabled = true;
            }
        }

        /// <summary>
        /// Update toolbar buttons' state for current form.
        /// </summary>
        private void updateToolbar()
        {
            PressureChartForm f = GetActivePressureChartForm();
            if (f == null)
            {
                return;
            }
            updateToolbar(f);
        }

        /// <summary>
        /// Update toolbar buttons' states for a form.
        /// </summary>
        /// <param name="form"></param>
        private void updateToolbar(PressureChartForm form)
        {
            updatingToolbar = true;

            UltraToolbar toolbar = ultraToolbarsManager.Toolbars[ToolbarKeyChart];
            string tool = form.Chart.CurrentTool.ToLower();

            ((StateButtonTool)toolbar.Tools[ToolKeyPointer]).Checked = (tool == "pointer");
            ((StateButtonTool)toolbar.Tools[ToolKeyZoom]).Checked = (tool == "zoom");
            ((StateButtonTool)toolbar.Tools[ToolKeyRegressionLine]).Checked = (tool == "regression");
            ((StateButtonTool)toolbar.Tools[ToolKeyGradient]).Checked = (tool == "gradient");
            ((StateButtonTool)toolbar.Tools[ToolKeyText]).Checked = (tool == "text");
            ((StateButtonTool)toolbar.Tools[ToolKeySeriesSelection]).Checked = (tool == "seriesselection");
            ((StateButtonTool)toolbar.Tools["drag"]).Checked = (tool == "drag");
            ((StateButtonTool)toolbar.Tools["Horizontal Line"]).Checked = (tool == "horizontalline");
            ((StateButtonTool)toolbar.Tools[ToolKeyNormalized]).Checked = form.Chart.PotentialMode;

            updatingToolbar = false;
        }

        private bool isPressureChartForm(Form form)
        {
            if (form == null)
            {
                return false;
            }
            return (form.GetType() == typeof(PressureChartForm));
        }

        private void showAndActivateDockPane(string paneKey)
        {
            DockablePaneBase pane = ultraDockManager.PaneFromKey(paneKey);
            if (pane != null)
            {
                pane.Show();
                pane.Activate();
            }
        }

        private void refreshToolbarRunList(RWeb6.BO.FormationPressure.GraphView.View view)
        {
            // Build list of wireline run
            ValueList vl = new ValueList();
            foreach (WirelineRun r in view.WirelineRuns)
            {
                ValueListItem vli = vl.ValueListItems.Add(new ValueListItem(r), makeRunDescription(r));
                if (view.WirelineRun != null && view.WirelineRun.ID == r.ID)
                {
                    vl.SelectedItem = vli;
                }
            }

            // Assign list to ComboBox tool
            ComboBoxTool tool = (ComboBoxTool)ultraToolbarsManager.Tools[ToolKeyWirelineRunList];
            tool.SharedProps.Width = 200;
            tool.ValueList = vl;
            tool.SharedProps.ToolTipText = vl.SelectedItem == null ? "Main run for this view" : ((ValueListItem)vl.SelectedItem).DisplayText;
        }

        private string makeRunDescription(WirelineRun run)
        {
            string desc = run.WirelineSuite.SideTrack.Well.ToString() + ", Suite#" + run.WirelineSuite.ToString() + ", Run#" + run.ToString();
            return desc;
        }

        private void loadSettings()
        {
            try
            {
                ultraDockManager.LoadFromXML(layoutSettingFilePath);
            }
            catch (System.IO.IOException ex)
            {
                // setting file is lost?
                //FW.Logger.Instance().Log(ex.Message, RWeb6.FW.Logger.LogType.LogInfo, this.GetType());
                logger.Error(ex.Message);
            }

            if (loadLastViewFromSetting() == false) //if failed to load last view , create a new view
                newView();

        }

        private void saveSettings()
        {
            try
            {
                pressureDataGrid.SaveLayout();
                ultraDockManager.SaveAsXML(layoutSettingFilePath);
            }
            catch (System.IO.IOException ex)
            {
                logger.Error(ex.Message);
            }

            PressureChartForm pcf = GetActivePressureChartForm();

            Settings.Default.LastViewGUID = pcf != null ? pcf.Chart.View.ID : Guid.Empty;
            Settings.Default.LastUnitSystemIndex = ((ComboBoxTool)ultraToolbarsManager.Tools[ToolKeyUnitSystem]).SelectedIndex;
            Settings.Default.Save();
        }

        private bool enableSaveConfirmation = true;

        /// <summary>
        /// Close tab and indicate weather "Save Confirmation" dialog should be displayed or not
        /// </summary>
        /// <param name="tab"></param>
        /// <param name="enableSaveConfirmation"></param>
        private void closeTab(MdiTab tab, bool enableSaveConfirmation)
        {
            this.enableSaveConfirmation = enableSaveConfirmation;
            tab.Close();
        }

        protected virtual void OnActiveChartFormChanged(PressureChartForm newChartForm)
        {
            if (ActiveChartFormChanged != null)
                ActiveChartFormChanged(newChartForm);
        }

        protected virtual void OnUnitSystemChanged(UnitSystem newUnitSys, UnitSystem oldUnitSys)
        {
            if (UnitSystemChanged != null)
                UnitSystemChanged(this, new UnitChangedEventArgs(newUnitSys, oldUnitSys));
        }

        #endregion

        #region UltraTabControl event handler

        private void ultraTabControl_SelectedTabChanged(object sender, Infragistics.Win.UltraWinTabControl.SelectedTabChangedEventArgs e)
        {

            DockablePaneBase pane = ultraDockManager.PaneFromKey(DockPaneKeyDataArea);
            if (pane != null)
            {
                pane.Text = ultraTabControl.SelectedTab == null ? string.Empty : ultraTabControl.SelectedTab.Text;
            }
        }

        #endregion

        #region UltraDockManager event handler

        private void ultraDockManager_BeforePaneButtonClick(object sender, CancelablePaneButtonEventArgs e)
        {
            if (e.Pane.Key == DockPaneKeyDataArea && e.Button == PaneButton.Close)
            {
                int visibleTab = 0;
                for (int i = 0; i < ultraTabControl.Tabs.Count; i++)
                {
                    if (ultraTabControl.Tabs[i].Visible)
                    {
                        visibleTab++;
                    }
                }
                if (visibleTab > 1)
                {
                    ultraTabControl.Tabs[ultraTabControl.SelectedTab.Index].Visible = false;
                    e.Cancel = true;
                }
            }
        }

        private void ultraDockManager_AfterPaneButtonClick(object sender, PaneButtonEventArgs e)
        {
            //fly in the window immediately after the user click on the pin button
            if (e.Button == PaneButton.Pin && e.Pane is DockableControlPane)
            {
                DockableControlPane p = e.Pane as DockableControlPane;
                if (p.Pinned == false)
                    p.Manager.FlyIn();
            }
        }

        #endregion

        #region About full screen

        // panes closed by switching to full screen
        private List<DockableControlPane> panesToClose = new List<DockableControlPane>();
        private bool fullScreen;
        private bool fullscreenEventHandlerAdded = false;

        /// <summary>
        /// Get or Set the full screen state of this pressure explorer form.
        /// </summary>
        public bool FullScreen
        {
            get { return fullScreen; }
            set
            {
                if (fullScreen != value)
                {
                    fullScreen = value;
                    toggleFullScreen();
                }
            }
        }
        private void toggleFullScreen()
        {
            if (fullScreen)
            {
                panesToClose.Clear();
                foreach (DockableControlPane pane in ultraDockManager.ControlPanes)
                {
                    if (pane.DockedState == DockedState.Docked && pane.Pinned == true)
                    {
                        panesToClose.Add(pane);
                        pane.Unpin();

                        // fly in immediately
                        ultraDockManager.FlyIn();
                    }
                    // do nothing to floating pane.
                }

                //register the event, if the pane's dockstate changed by the user, 
                //remove the pane from the paneToClose collecton
                ultraDockManager.AfterDockChange += removeDockChangedPaneFromPanesToClose;
            }
            else
            {
                foreach (DockableControlPane pane in panesToClose)
                {
                    pane.Pin();
                }

                ultraDockManager.AfterDockChange -= removeDockChangedPaneFromPanesToClose;
            }
        }

        void removeDockChangedPaneFromPanesToClose(object sender, PaneEventArgs e)
        {

            if (!(e.Pane is DockableControlPane))
                return;
            DockableControlPane dockablePan = e.Pane as DockableControlPane;
            panesToClose.Remove(dockablePan);
        }


        #endregion


    }
}
