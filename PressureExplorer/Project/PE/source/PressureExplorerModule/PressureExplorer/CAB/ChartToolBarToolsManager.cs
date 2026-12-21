using RWeb.PressureExplorer.UI;
using RWeb6.FormationPressure.UI;
using Infragistics.Win.UltraWinToolbars;
using Microsoft.Practices.CompositeUI;
using System.Drawing;
using RWeb6.FW.Persistence;
using Microsoft.Practices.ObjectBuilder;
using RWeb.PressureExplorer.Interface.Constants;
using System.Windows.Forms;
using RWeb.Infrastructure.Security.Authorization.Interface.Services;
using Microsoft.Practices.CompositeUI.Commands;
using System;
using Microsoft.Practices.CompositeUI.EventBroker;
using RWeb.Infrastructure.Interface;
using RWeb6.BO.FormationPressure;
using RWeb.Infrastructure.Module.Constants;
using RWeb.FormationPressure.Interface;
using FW.Persistence.Interface;
using RWeb6.BO.FormationPressure.GraphView;
using RWeb6.FW.Administration;
using System.IO;
using System.Xml.Serialization;
using System.Collections;
using RWeb.PressureExplorer.Views;


//ARS-20120718 change zoom out function into restore zoom

namespace RWeb.PressureExplorer
{
    /// <summary>
    ///  Manage all the tools on the main toolbar and Menu for the charts
    /// </summary>
    internal class ChartToolBarToolsManager
    {
        public const string TOOL_ID_PREFIX = "pressureChart_";
        // option set
        public const string CHART_TOOL_OPTIONSET_ID = "ChartToolOptionSet";

        // open recent view path
        private static readonly string layoutSettingFilePath = RWebSettings.CommonAppDataPath + "\\RecentView.xml";

        #region private fields

        private readonly WorkItem pressureChartWorkitem;
        private PressureChart chart;

        private PressureChartView chartView; //YFC 20140401

        private bool isToolBarAndMenuInitialized;
        private bool chartToolUpdating;

        // menu and toolbars
        private PopupMenuTool chartMenu;
        private UltraToolbar chartToolBar;

        // tools
        private StateButtonTool pointer;
        private StateButtonTool drag;
        private StateButtonTool gradient;
        private StateButtonTool horizontalLine;

        //==========================================
        //YFC 20140309
        //Original yang di remark, diubah regressionline menjadi popupmenutool
        //==========================================
        private ButtonTool regressionLine;
        //private PopupMenuTool regressionLine;
        //private ButtonTool loadRegressionLine;
        ////==========================================

        private ButtonTool zoneView; //YFC 20140414
        //private ButtonTool minusTree;
        //private ButtonTool plusTree;

        private ButtonTool GradientReferenceDialog; //YFC 20140317

        private StateButtonTool seriesSelection;
        private StateButtonTool text;
        private StateButtonTool zoomIn; //ARS-20120121  rename zoom into zoomIn
        private ButtonTool zoomOut;     //ARS-20120121  rename restoreView into zoomOut
        private StateButtonTool selectiveZoomIn; //ARS-Task99-3  rename resetWindow into selectiveZoomIn
        private ButtonTool copyChart;
        private StateButtonTool normalize;
        private ButtonTool normalizeOptions;
        private StateButtonTool fullScreenMenu;

        //tool on main toolbar
        private ButtonTool newView;
        private ButtonTool openView;
        private PopupMenuTool openRecent;
        private ButtonTool closeView;
        private PopupMenuTool saveViewMenu;
        private ButtonTool saveView;
        private ButtonTool saveViewAs;
        //[CommandHandler("GradientTester")]
        //private ButtonTool gradientTester;
        
        // open recent view button tool on file menu
        private ButtonTool buttonView1;
        private ButtonTool buttonView2;
        private ButtonTool buttonView3;
        private ButtonTool buttonView4;
        private ButtonTool buttonView5;

        // mapping of button and viewID
        private Hashtable recentView;

        //[EventPublication(EventTopicNames.PlusTreeView, PublicationScope.Global)]
        //public event EventHandler PlusTreeView;

        //[EventPublication(EventTopicNames.MinusTreeView, PublicationScope.Global)]
        //public event EventHandler MinusTreeView;



        #endregion

        #region constructor

        [InjectionConstructor]
        public ChartToolBarToolsManager([ServiceDependency]WorkItem pressureChartWorkitem)
        {
            this.pressureChartWorkitem = pressureChartWorkitem;
            InitializeMenuAndToolBar();
        }

        #endregion

        #region properties

        //=================================================================
        //YFC 20140402
        //Add Property ChartView untuk mendapatkan PressureChartView
        //=================================================================
        public PressureChartView ChartView
        {
            get { return chartView; }
            set { chartView = value; }
        }
        //=================================================================

        
        public PressureChart Chart
        {
            get { return chart; }
            set
            {
                UnregisterChartEvents();

                chart = value;
                if (chart == null)
                {
                    IsChartToolBarVisible = false;
                    IsChartMenuVisible = false;
                }
                else
                {
                    RegisterChartEvents();
                    IsChartToolBarVisible = true;
                    IsChartMenuVisible = true;
                    updateToolBar();
                }
            }
        }

        public bool IsChartToolBarVisible
        {
            get { return chartToolBar.Visible; }
            set { chartToolBar.Visible = value; }
        }

        public bool IsChartMenuVisible
        {
            get { return chartMenu.SharedProps.Visible; }
            set { chartMenu.SharedProps.Visible = value; }
        }

        public Hashtable RecentView
        {
            get { return recentView; }
            set { recentView = value; }
        }

        #endregion

        #region public methods

        public void InitializeMenuAndToolBar()
        {
            // if toolbar and menu are created, make them visible
            if (isToolBarAndMenuInitialized)
            {
                AddChartToolBarAndMenu();
                return;
            }

            //< ====== create and initialize Chart Menu and Chart ToolBar =======>
            chartMenu = new PopupMenuTool(TOOL_ID_PREFIX + "chartMenu");
            chartMenu.SharedProps.Caption = "&Chart";

            chartToolBar = new UltraToolbar(getToolID("chartToolBar"));
            chartToolBar.IsMainMenuBar = false;
            chartToolBar.Text = "Chart Tools";
            chartToolBar.DockedRow = 1;

            //</=================================================================>

            // add the chart tool bar and menu to the Extension sites on the Layout view
            AddChartToolBarAndMenu();

            //<====== register the chartToolBar as extension site=====
            pressureChartWorkitem.UIExtensionSites.RegisterSite(UIExtensionSiteNames.PRESSURE_CHART_TOOLBAR, chartToolBar);
            pressureChartWorkitem.UIExtensionSites.RegisterSite(UIExtensionSiteNames.PRESSURE_CHART_TOOLBAR_TOOLS, chartToolBar.Tools);
            // register the chartMenu as extension site 

            // remark: need to get the menu instance from PopupMenuTool.Tools collection!!!
            pressureChartWorkitem.UIExtensionSites.RegisterSite(UIExtensionSiteNames.PRESSURE_CHART_MENU, chartMenu);
            pressureChartWorkitem.UIExtensionSites.RegisterSite(UIExtensionSiteNames.PRESSURE_CHART_MENU_DROPDOWN, chartMenu.Tools);
            //</ ============================================================

            // initialize the tools after menu and toolBar are created
            initializeTools();

            isToolBarAndMenuInitialized = true;
        }

        /// <summary>
        /// Add the chart toolbar and chart menu to the extension site
        /// </summary>
        public void AddChartToolBarAndMenu()
        {
            chartMenu.SharedProps.Visible = true;
            chartToolBar.Visible = true;

            UIExtensionSite toolBarsExtionsionSite = getToolbarsUIExtensionSite();

            if (!toolBarsExtionsionSite.Contains(chartToolBar))
                chartToolBar = toolBarsExtionsionSite.Add(chartToolBar);

            UIExtensionSite menuExtensionSite = pressureChartWorkitem.UIExtensionSites[Infrastructure.Interface.Constants.UIExtensionSiteNames.MenuView];

            if (!menuExtensionSite.Contains(chartMenu))
                chartMenu = menuExtensionSite.Add(chartMenu);
        }

        /// <summary>
        /// Remove the chart toolbar and chart menu form the extension site
        /// </summary>
        public void RemoveChartToolBarAndMenu()
        {
            UIExtensionSite toolBarsExtionsionSite = getToolbarsUIExtensionSite();
            toolBarsExtionsionSite.Remove(chartToolBar);

            UIExtensionSite menuExtensionSite = pressureChartWorkitem.UIExtensionSites[Infrastructure.Interface.Constants.UIExtensionSiteNames.MenuView];
            menuExtensionSite.Remove(chartMenu);
        }

        #endregion

        #region private methods

        /// <summary>
        /// create and initialize the UltraToolbar tools for PressureCharts
        /// </summary>
        protected virtual void initializeTools()
        {
            chartToolBar.ToolbarsManager.OptionSets.Add(false, CHART_TOOL_OPTIONSET_ID);

            //bool allowedPressureViewSave = authorizer.HasPermission(ModuleNames.Global, PermissionNames.PressureViewSave);

            // TODO: temporarily set to true.
            // should get value from pressure view save latest security module
            //bool allowedPressureViewSave = true;

            //== create and initialize the Chart Tools ===============>
            pointer = new StateButtonTool(getToolID("Pointer"), CHART_TOOL_OPTIONSET_ID);
            pointer.SharedProps.Caption = "Pointer";

            drag = new StateButtonTool(getToolID("Drag"), CHART_TOOL_OPTIONSET_ID);
            drag.SharedProps.Caption = "Drag";

            gradient = new StateButtonTool(getToolID("Line"), CHART_TOOL_OPTIONSET_ID);
            gradient.SharedProps.Caption = "Gradient";

            horizontalLine = new StateButtonTool(getToolID("HorizontalLine"), CHART_TOOL_OPTIONSET_ID);
            horizontalLine.SharedProps.Caption = "Horizontal Line";

            //===============================================================
            //YFC 20140309
            //Remark karena diubah menjadi popmenu
            //===============================================================
            regressionLine = new ButtonTool(getToolID("Regression"));
            regressionLine.SharedProps.Caption = "Regression Line";
            //===============================================================

            zoneView = new ButtonTool(getToolID("ZoneView")); //YFC 20140414
            zoneView.SharedProps.Caption = "Zone View"; //YFC 20140414

            //minusTree = new ButtonTool (getToolID("MinusTree"));
            //minusTree.SharedProps.Caption = "Minus";
            

            //plusTree = new ButtonTool(getToolID("PlusTree"));
            //plusTree.SharedProps.Caption = "Plus";

 



            GradientReferenceDialog = new ButtonTool(getToolID("GradientReferenceDialog")); //YFC 20140317
            GradientReferenceDialog.SharedProps.Caption = "Select Gradient Reference"; //YFC 20140317
            //gradientView.VisibleResolved = true;

            seriesSelection = new StateButtonTool(getToolID("SeriesSelection"), CHART_TOOL_OPTIONSET_ID);
            seriesSelection.SharedProps.Caption = "Series Selection";

            text = new StateButtonTool(getToolID("Text"), CHART_TOOL_OPTIONSET_ID);
            text.SharedProps.Caption = "Text";

            zoomIn = new StateButtonTool(getToolID("ZoomIn"), CHART_TOOL_OPTIONSET_ID);
            zoomIn.SharedProps.Caption = "Zoom In";

            zoomOut = new ButtonTool(getToolID("ZoomOut"));
            zoomOut.SharedProps.Caption = "Restore View";   //"Restore View";   //ARS-Task39

            ////ARS-Task99-3
            //ARS-20120121
            selectiveZoomIn = new StateButtonTool(getToolID("SelectiveZoomIn"), CHART_TOOL_OPTIONSET_ID);
            selectiveZoomIn.SharedProps.Caption = "Selective Zoom In";
            //selectiveZoomIn.SharedProps.Visible = true;    //ARS-Task99-3

            copyChart = new ButtonTool(getToolID("copyChart"));
            copyChart.SharedProps.Caption = "&Copy Chart to Clipboard";
            copyChart.SharedProps.Shortcut = Shortcut.CtrlC;

            normalize = new StateButtonTool(getToolID("normalize"));
            normalize.SharedProps.Caption = "Normalize";

            normalizeOptions = new ButtonTool(getToolID("normalizeOptions"));
            normalizeOptions.SharedProps.Caption = "Normalize Options";

            fullScreenMenu = new StateButtonTool(getToolID("fullscreen"));
            fullScreenMenu.SharedProps.Caption = "Full Screen";

            // set images
            setToolImage(pointer, "Icons.15.png");
            setToolImage(drag, "Icons.22.png");
            setToolImage(gradient, "Icons.2.png");
            setToolImage(horizontalLine, "Icons.3.png");
            setToolImage(regressionLine, "Icons.5.png");

            setToolImage(GradientReferenceDialog, "Icons.5b.png"); //YFC 20140317

            setToolImage(zoneView, "Icons.5c.png"); //YFC 20140414
            //minusTree.SharedProps.AppearancesSmall.Appearance.Image = Properties.Resources.Minus;
            //plusTree.SharedProps.AppearancesSmall.Appearance.Image = Properties.Resources.Plus;
            //setToolImage(minusTree, "Minus.png");
            //setToolImage(plusTree, "Plus.png");


            setToolImage(seriesSelection, "Icons.4.png");
            setToolImage(text, "Icons.6.png");
            setToolImage(zoomIn, "Icons.0.png");
            setToolImage(copyChart, "Icons.1.png");
            setToolImage(zoomOut, "Icons.7.png");
            setToolImage(selectiveZoomIn, "Icons.0a.png");   //ARS-Task99-3
            setToolImage(normalize, "Icons.20.png");
            setToolImage(normalizeOptions, "Icons.newhand.png");
            setToolImage(fullScreenMenu, "Icons.fullscreen.png");

            //<==== add them to the Toolbar and Menu ====== >
            UIExtensionSite chartToolbarToolsExtensionSite = pressureChartWorkitem.UIExtensionSites[UIExtensionSiteNames.PRESSURE_CHART_TOOLBAR_TOOLS];
            UIExtensionSite chartMenuExtensionSite = pressureChartWorkitem.UIExtensionSites[UIExtensionSiteNames.PRESSURE_CHART_MENU_DROPDOWN];
            UIExtensionSite editMenuTools = pressureChartWorkitem.UIExtensionSites[Infrastructure.Interface.Constants.UIExtensionSiteNames.MenuEditDropDown];

            //add tools to the menu
            chartMenuExtensionSite.Add(pointer);
            chartMenuExtensionSite.Add(drag);
            chartMenuExtensionSite.Add(gradient).InstanceProps.IsFirstInGroup = true;

            //===============================================================
            //YFC 20140309
            //Remark karena diubah menjadi popmenu
            //===============================================================
            chartMenuExtensionSite.Add(regressionLine);
            //===============================================================

            chartMenuExtensionSite.Add(GradientReferenceDialog); //YFC 20140317 

            chartMenuExtensionSite.Add(zoneView); //YFC 20140414 
            //chartMenuExtensionSite.Add(plusTree);
            //chartMenuExtensionSite.Add(minusTree); 

            chartMenuExtensionSite.Add(horizontalLine);
            chartMenuExtensionSite.Add(seriesSelection);
            chartMenuExtensionSite.Add(text);
            chartMenuExtensionSite.Add(zoomIn).InstanceProps.IsFirstInGroup = true;
            chartMenuExtensionSite.Add(zoomOut);
            chartMenuExtensionSite.Add(normalize).InstanceProps.IsFirstInGroup = true;
            chartMenuExtensionSite.Add(normalizeOptions);

            fullScreenMenu = chartMenuExtensionSite.Add(fullScreenMenu);
            fullScreenMenu.InstanceProps.IsFirstInGroup = true;
            pressureChartWorkitem.RootWorkItem.Commands[CommandNames.FullScreen].AddInvoker(fullScreenMenu, "ToolClick");

            // add tools to the tool bar
            chartToolbarToolsExtensionSite.Add(pointer).Checked = true;
            chartToolbarToolsExtensionSite.Add(drag);
            chartToolbarToolsExtensionSite.Add(gradient).InstanceProps.IsFirstInGroup = true;
            chartToolbarToolsExtensionSite.Add(regressionLine);

            chartToolbarToolsExtensionSite.Add(GradientReferenceDialog); //YFC 20140317

            chartToolbarToolsExtensionSite.Add(zoneView); //YFC 20140414  
            //chartToolbarToolsExtensionSite.Add(plusTree);
            //chartToolbarToolsExtensionSite.Add(minusTree);  

            chartToolbarToolsExtensionSite.Add(horizontalLine);
            chartToolbarToolsExtensionSite.Add(seriesSelection);
            chartToolbarToolsExtensionSite.Add(text);
            chartToolbarToolsExtensionSite.Add(normalize).InstanceProps.IsFirstInGroup = true;
            chartToolbarToolsExtensionSite.Add(selectiveZoomIn).InstanceProps.IsFirstInGroup = true;    //ARS-Task99-3
            //chartToolbarToolsExtensionSite.Add(zoomIn).InstanceProps.IsFirstInGroup = true;
            chartToolbarToolsExtensionSite.Add(zoomIn);
            chartToolbarToolsExtensionSite.Add(zoomOut);
            chartToolbarToolsExtensionSite.Add(copyChart).InstanceProps.IsFirstInGroup = true;
            pressureChartWorkitem.Commands[CommandNames.CopyChart].AddInvoker(copyChart, "ToolClick");

            //edit menu
            editMenuTools.Add(copyChart);
            //</==== add them to the Toolbar and Menu ====== >

            // register events
            registerToolEvents();

            //<======  tools on main menu ========== >
            UIExtensionSite fileMenu = pressureChartWorkitem.UIExtensionSites[Infrastructure.Interface.Constants.UIExtensionSiteNames.MenuFileFirstPlaceHolder];
            UIExtensionSite mainToolbar = pressureChartWorkitem.UIExtensionSites[Infrastructure.Interface.Constants.UIExtensionSiteNames.MainToolBarFirstPlaceHolder];

            ////========================================================================
            ////Add YFC 20140309
            ////========================================================================
            //regressionLine = new PopupMenuTool(getToolID("RegressionLine"));
            //loadRegressionLine = new ButtonTool(getToolID("LoadRegressionLine"));

            //regressionLine.SharedProps.Caption = "Regression Line";
            //loadRegressionLine.SharedProps.Caption = "Load &Gradient";

            //loadRegressionLine = fileMenu.Add(loadRegressionLine);
            //loadRegressionLine.SharedProps.Shortcut = Shortcut.CtrlShiftS;

            //mainToolbar.Add(regressionLine);
            ////========================================================================

            saveViewMenu = new PopupMenuTool(getToolID("SaveViewMenu"));
            saveView = new ButtonTool(getToolID("SaveView"));
            saveViewAs = new ButtonTool(getToolID("SaveViewAs"));

            ////YFC Example Buat Command Handler
            //[CommandHandler("GradientTester")]
            //gradientTester = new ButtonTool(getToolID("GradientTester"));
            //gradientTester.SharedProps.Caption = "GradientTester";
            //setToolImage(gradientTester, "Icons.5a.png");
            //gradientTester = fileMenu.Add(gradientTester);
            //mainToolbar.Add(gradientTester);
            //pressureChartWorkitem.Commands["GradientTester"].AddInvoker(gradientTester, "ToolClick");


            saveViewMenu.SharedProps.Caption = "Save View";
            saveView.SharedProps.Caption = "&Save";
            saveViewAs.SharedProps.Caption = "Save &As";

            setToolImage(saveViewMenu, "Icons.11.png");
            setToolImage(saveView, "Icons.11.png");
            setToolImage(saveViewAs, "Icons.8.png");

            saveViewAs = fileMenu.Add(saveViewAs);
            saveViewAs.SharedProps.Shortcut = Shortcut.CtrlShiftS;

            saveView = fileMenu.Add(saveView);
            saveView.InstanceProps.IsFirstInGroup = true;
            saveView.SharedProps.Shortcut = Shortcut.CtrlS;

            mainToolbar.Add(saveViewMenu);

            saveViewMenu.Tools.AddTool(saveView.Key);
            saveViewMenu.Tools.AddTool(saveViewAs.Key);
            saveViewMenu.SharedProps.DisplayStyle = ToolDisplayStyle.ImageOnlyOnToolbars;
            saveViewMenu.DropDownArrowStyle = DropDownArrowStyle.Segmented;

            pressureChartWorkitem.Commands[CommandNames.SaveView].AddInvoker(saveView, "ToolClick");
            pressureChartWorkitem.Commands[CommandNames.SaveView].AddInvoker(saveViewMenu, "ToolClick");
            pressureChartWorkitem.Commands[CommandNames.SaveViewAs].AddInvoker(saveViewAs, "ToolClick");


            newView = new ButtonTool(getToolID("newview"));
            openView = new ButtonTool(getToolID("openview"));
            openRecent = new PopupMenuTool(getToolID("openrecent"));
            closeView = new ButtonTool(getToolID("closeview"));

            newView.SharedProps.Caption = "&New View";
            newView.SharedProps.Shortcut = Shortcut.CtrlN;
            openView.SharedProps.Caption = "&Open View...";
            openView.SharedProps.ToolTipText = "Open View";
            openView.SharedProps.Shortcut = Shortcut.CtrlO;
            openRecent.SharedProps.Caption = "Open &Recent";
            openRecent.SharedProps.ToolTipText = "Open Recent";
            closeView.SharedProps.Caption = "&Close View";
            closeView.SharedProps.Shortcut = Shortcut.CtrlW;

            setToolImage(newView, "Icons.9.png");
            setToolImage(openView, "Icons.10.png");

            fileMenu.Add(closeView);
            fileMenu.Add(openRecent);
            fileMenu.Add(openView);
            fileMenu.Add(newView).InstanceProps.IsFirstInGroup = true;

            mainToolbar.Add(openView);
            mainToolbar.Add(newView);

            pressureChartWorkitem.Commands[CommandNames.NewView].AddInvoker(newView, "ToolClick");
            pressureChartWorkitem.Commands[CommandNames.OpenView].AddInvoker(openView, "ToolClick");
            pressureChartWorkitem.Commands[CommandNames.CloseView].AddInvoker(closeView, "ToolClick");


            // -------------------- start: open recent menu --------------------          
            pressureChartWorkitem.RootWorkItem.UIExtensionSites.RegisterSite(UIExtensionSiteNames.MenuOpenRecentDropDown, ((PopupMenuTool)openRecent).Tools);

            buttonView1 = new ButtonTool("View1");
            pressureChartWorkitem.RootWorkItem.UIExtensionSites[UIExtensionSiteNames.MenuOpenRecentDropDown].Add(buttonView1);
            pressureChartWorkitem.Commands[CommandNames.View1].AddInvoker(buttonView1, "ToolClick");

            buttonView2 = new ButtonTool("View2");
            pressureChartWorkitem.RootWorkItem.UIExtensionSites[UIExtensionSiteNames.MenuOpenRecentDropDown].Add(buttonView2);
            pressureChartWorkitem.Commands[CommandNames.View2].AddInvoker(buttonView2, "ToolClick");

            buttonView3 = new ButtonTool("View3");
            pressureChartWorkitem.RootWorkItem.UIExtensionSites[UIExtensionSiteNames.MenuOpenRecentDropDown].Add(buttonView3);
            pressureChartWorkitem.Commands[CommandNames.View3].AddInvoker(buttonView3, "ToolClick");

            buttonView4 = new ButtonTool("View4");
            pressureChartWorkitem.RootWorkItem.UIExtensionSites[UIExtensionSiteNames.MenuOpenRecentDropDown].Add(buttonView4);
            pressureChartWorkitem.Commands[CommandNames.View4].AddInvoker(buttonView4, "ToolClick");

            buttonView5 = new ButtonTool("View5");
            pressureChartWorkitem.RootWorkItem.UIExtensionSites[UIExtensionSiteNames.MenuOpenRecentDropDown].Add(buttonView5);
            pressureChartWorkitem.Commands[CommandNames.View5].AddInvoker(buttonView5, "ToolClick");

            // this hashtable has the mapping data of button and viewID
            recentView = new Hashtable();

            // manage buttons that are visible and maintain recentView hashtable
            RefreshRecentViewButton();

            // -------------------- end: open recent menu --------------------

            //</======  tools on main menu ========== >
        }

        public void RefreshRecentViewButton()
        {
            // set all button as invisible
            buttonView1.SharedProps.Visible = false;
            buttonView2.SharedProps.Visible = false;
            buttonView3.SharedProps.Visible = false;
            buttonView4.SharedProps.Visible = false;
            buttonView5.SharedProps.Visible = false;

            recentView.Clear();

            // get the open recent 
            RecentViewInfoCollection infoColl = getRecentViewCollection();
            switch (infoColl.Count)
            {
                case 0:
                    break;
                case 1:
                    buttonView1.SharedProps.Caption = "1. " + infoColl.GetRecentViewInfoByOrder(0).WellName + " > Suite " +
                        infoColl.GetRecentViewInfoByOrder(0).SuiteName + " > Run " +
                        infoColl.GetRecentViewInfoByOrder(0).RunName + " - " +
                        infoColl.GetRecentViewInfoByOrder(0).ViewName;
                    buttonView1.SharedProps.Visible = true;
                    recentView.Add("View1", infoColl.GetRecentViewInfoByOrder(0).ViewID);
                    goto case 0;
                case 2:
                    buttonView2.SharedProps.Caption = "2. " + infoColl.GetRecentViewInfoByOrder(1).WellName + " > Suite " +
                        infoColl.GetRecentViewInfoByOrder(1).SuiteName + " > Run " +
                        infoColl.GetRecentViewInfoByOrder(1).RunName + " - " +
                        infoColl.GetRecentViewInfoByOrder(1).ViewName;
                    buttonView2.SharedProps.Visible = true;
                    recentView.Add("View2", infoColl.GetRecentViewInfoByOrder(1).ViewID);
                    goto case 1;
                case 3:
                    buttonView3.SharedProps.Caption = "3. " + infoColl.GetRecentViewInfoByOrder(2).WellName + " > Suite " +
                        infoColl.GetRecentViewInfoByOrder(2).SuiteName + " > Run " +
                        infoColl.GetRecentViewInfoByOrder(2).RunName + " - " +
                        infoColl.GetRecentViewInfoByOrder(2).ViewName;
                    buttonView3.SharedProps.Visible = true;
                    recentView.Add("View3", infoColl.GetRecentViewInfoByOrder(2).ViewID);
                    goto case 2;
                case 4:
                    buttonView4.SharedProps.Caption = "4. " + infoColl.GetRecentViewInfoByOrder(3).WellName + " > Suite " +
                        infoColl.GetRecentViewInfoByOrder(3).SuiteName + " > Run " +
                        infoColl.GetRecentViewInfoByOrder(3).RunName + " - " +
                        infoColl.GetRecentViewInfoByOrder(3).ViewName;
                    buttonView4.SharedProps.Visible = true;
                    recentView.Add("View4", infoColl.GetRecentViewInfoByOrder(3).ViewID);
                    goto case 3;
                case 5:
                    buttonView5.SharedProps.Caption = "5. " + infoColl.GetRecentViewInfoByOrder(4).WellName + " > Suite " +
                        infoColl.GetRecentViewInfoByOrder(4).SuiteName + " > Run " +
                        infoColl.GetRecentViewInfoByOrder(4).RunName + " - " +
                        infoColl.GetRecentViewInfoByOrder(4).ViewName;
                    buttonView5.SharedProps.Visible = true;
                    recentView.Add("View5", infoColl.GetRecentViewInfoByOrder(4).ViewID);
                    goto case 4;
                default:
                    goto case 5;
            }
        }

        // get open recent view collection
        private RecentViewInfoCollection getRecentViewCollection()
        {
            RecentViewInfoCollection result = new RecentViewInfoCollection();
            if (File.Exists(layoutSettingFilePath))
            {
                FileStream ReadFileStream = new FileStream(layoutSettingFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                XmlSerializer serializer = new XmlSerializer(typeof(RecentViewInfoCollection));
                result = (RecentViewInfoCollection)serializer.Deserialize(ReadFileStream);
                ReadFileStream.Close();
            }
            return result;
        }


        private void setToolImage(ToolBase tool, string imageResource)
        {
            tool.SharedProps.AppearancesSmall.Appearance.Image = new Bitmap(GetType(), imageResource);
        }

        private void registerToolEvents()
        {
            pointer.ToolClick += toolClick;
            drag.ToolClick += toolClick;
            gradient.ToolClick += toolClick;
            horizontalLine.ToolClick += toolClick;

            //YFC 20140309
            regressionLine.ToolClick += toolClick;

            GradientReferenceDialog.ToolClick += toolClick; //YFC 20140317

            zoneView.ToolClick += toolClick; //YFC 20140414
            //minusTree.ToolClick += toolClick;
            //plusTree.ToolClick += toolClick;

            seriesSelection.ToolClick += toolClick;
            text.ToolClick += toolClick;
            zoomIn.ToolClick += toolClick;
            copyChart.ToolClick += toolClick;
            zoomOut.ToolClick += toolClick;
            selectiveZoomIn.ToolClick += toolClick; //ARS-Task99-3
            normalize.ToolClick += toolClick;
            normalizeOptions.ToolClick += toolClick;
        }

        /// <summary>
        /// Set a tool to all opened pressure view chart.
        /// </summary>
        private void setToolToCurrentChart(string tool, bool selected)
        {
            if (chart != null && chart.CurrentTool != tool)
            {
                chart.CurrentTool = selected ? tool : "Pointer";

            }
        }

        private static string getToolID(string toolName)
        {
            return TOOL_ID_PREFIX + toolName;
        }

        private static string getChartToolName(string toolControlKey)
        {
            if (toolControlKey.IndexOf(TOOL_ID_PREFIX) == 0)
                return toolControlKey.Remove(0, TOOL_ID_PREFIX.Length);

            throw new RWeb6Exception(string.Format("tool {0} is not a chart tool", toolControlKey));
        }

        private UIExtensionSite getToolbarsUIExtensionSite()
        {
            UIExtensionSite toolBarsExtensionSite = pressureChartWorkitem.RootWorkItem.UIExtensionSites[Infrastructure.Interface.Constants.UIExtensionSiteNames.ToolBarsCollection];
            return toolBarsExtensionSite;
        }

        private void copyChartToClipBoard()
        {
            if (chart != null)
            {
                chart.CopyBitmapToClipboard();
            }
        }

        private void updateToolBar()
        {
            chartToolUpdating = true;

            updateTool(pointer);
            updateTool(drag);
            updateTool(gradient);
            updateTool(horizontalLine);
            updateTool(seriesSelection);
            updateTool(text);
            updateTool(zoomIn);
            normalize.Checked = chart.PotentialMode;

            chartToolUpdating = false;
        }

        private void updateTool(StateButtonTool tool)
        {
            string currentToolName = chart.CurrentTool.ToLower();

            tool.Checked = currentToolName == getChartToolName(tool.Key).ToLower();
        }

        #endregion

        #region  event handling

        protected virtual void UnregisterChartEvents()
        {
            if (chart == null)
                return;

            chart.CurrentToolChanged -= chart_CurrentToolChanged;
            chart.PropertyChanged -= chart_PropertyChanged;
        }

        protected virtual void RegisterChartEvents()
        {
            if (chart == null)
                return;

            chart.CurrentToolChanged += chart_CurrentToolChanged;
            chart.PropertyChanged += chart_PropertyChanged;
        }

        private void chart_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "PotentialMode")
                updateToolBar();
        }

        protected virtual void chart_CurrentToolChanged(object sender, string oldTool, string newTool)
        {
            updateToolBar();
        }

        private void toolClick(object sender, ToolClickEventArgs e)
        {

            string toolKey = ((ToolBase)sender).Key;

            if (chartToolUpdating)
                return;

            if (toolKey == pointer.Key)
                setToolToCurrentChart("Pointer", pointer.Checked);
            else if (toolKey == drag.Key)
                setToolToCurrentChart("drag", drag.Checked);
            else if (toolKey == zoomIn.Key)
                setToolToCurrentChart("ZoomIn", zoomIn.Checked);
            else if (toolKey == zoomOut.Key)
                setToolToCurrentChart("ZoomOut", true);
            else if (toolKey == selectiveZoomIn.Key)        //ARS-Task99-3
                setToolToCurrentChart("SelectiveZoomIn", selectiveZoomIn.Checked);
            else if (toolKey == gradient.Key)
                setToolToCurrentChart("Line", gradient.Checked);
            else if (toolKey == horizontalLine.Key)
                setToolToCurrentChart("HorizontalLine", horizontalLine.Checked);

                //YFC 20140309
            else if (toolKey == regressionLine.Key)
                setToolToCurrentChart("Regression", true);

            else if (toolKey == GradientReferenceDialog.Key) //YFC 20140317
                showGradientReferenceDialog(); //YFC 20140317

            else if (toolKey == zoneView.Key) //YFC 20140414
                showZoneViewDialog(); //YFC 20140414

            else if (toolKey == seriesSelection.Key)
                setToolToCurrentChart("SeriesSelection", seriesSelection.Checked);
            else if (toolKey == text.Key)
                setToolToCurrentChart("Text", text.Checked);
            else if (toolKey == copyChart.Key)
                copyChartToClipBoard();
            else if (toolKey == normalize.Key)
                chart.PotentialMode = normalize.Checked;
            else if (toolKey == normalizeOptions.Key)
                showPotentionOptionDialog();
            //else if (toolKey == plusTree.Key)
            //    plusViewTree();
            //else if (toolKey == minusTree.Key)
            //    minusViewTree();
        }

        ////Add YFC 20260911 == Add Event Plus View Tree
        //private void plusViewTree()
        //{
        //    OnPlusTreeView();
        //    //RWeb.Wireline.UI.WirelineRunSelector wirelineSelector = new RWeb.Wireline.UI.WirelineRunSelector("Plus");
        //    //MessageBox.Show("Plus Method");
        //}

        ////Add YFC 20260911 == Add Event Minus View Tree
        //private void minusViewTree()
        //{
        //    OnMinusTreeView();
        //    //RWeb.Wireline.UI.WirelineRunSelector wirelineSelector = new RWeb.Wireline.UI.WirelineRunSelector("Minus");
        //    //MessageBox.Show("Minus Method");
        //}

        //protected virtual void OnPlusTreeView()
        //{
        //    if (PlusTreeView != null)
        //    {
        //        PlusTreeView(this, EventArgs.Empty);
        //    }
        //}

        //protected virtual void OnMinusTreeView()
        //{
        //    if (MinusTreeView != null)
        //    {
        //        MinusTreeView(this, EventArgs.Empty);
        //    }
        //}

        //YFC 20140317 
        //Add Method Gradient View
        private void showGradientReferenceDialog()
        {
            if (chart != null)
            {
                if (chart.View.DataRuns.Count > 0)
                {
                    object[] runs = null; //YFC 20140403
                    using (GradientReferenceDialog gv = new GradientReferenceDialog(chart, chartView.SessionKey))
                    {
                        gv.ShowDialog();
                        runs = gv.SelectedWirelineRuns; //YFC 20140403
                    }
                    this.OnWirelineRunsAdded(runs);
                }
                else
                {
                    MessageBox.Show("Please select a run first.", "Warning", MessageBoxButtons.OK);
                }
            }
        }

        //YFC 20140414 
        //Add Method Zone View
        private void showZoneViewDialog()
        {
            if (chart != null)
            {
                if (chart.View.DataRuns.Count > 0)
                {
                    using (ZoneViewDialog gv = new ZoneViewDialog(chart, chartView.SessionKey))
                    {
                        gv.ShowDialog();
                    }
                }
                else
                {
                    MessageBox.Show("Please select a run first.", "Warning", MessageBoxButtons.OK);
                }
                
            }
        }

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


        private void showPotentionOptionDialog()
        {
            if (chart != null)
            {
                using (PotentialModeDialog pm = new PotentialModeDialog(chart))
                {
                    pm.ShowDialog();
                }
            }
        }

        [EventSubscription(EventTopicNames.FullScreenChanged, ThreadOption.UserInterface)]
        public void OnFullScreenChanged(object sender, EventArgs<Boolean> e)
        {
            pressureChartWorkitem.RootWorkItem.Commands[CommandNames.FullScreen].Status = CommandStatus.Disabled;
            fullScreenMenu.Checked = e.Data;
            pressureChartWorkitem.RootWorkItem.Commands[CommandNames.FullScreen].Status = CommandStatus.Enabled;
        }
        #endregion
    }
}