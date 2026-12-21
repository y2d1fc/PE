using System;
using System.Collections.Generic;
using System.Windows.Forms;
using FW.Persistence.Interface;
using RWeb6.BO.FormationPressure;
using System.Collections;
using RWeb6.BO.Wireline;
using RWeb6.BO.WellData;
using Infragistics.Win;
using RWeb6.UI.Windows.Base;
using RWeb.PressureExplorer.Interface.Constants;
using Microsoft.Practices.CompositeUI.EventBroker;
using RWeb.WellData.Interface;
using RWeb6.UI.Windows.FormationPressure;
using RWeb6.BO.FormationPressure.GraphView;
using RWeb6.BO.LogData;
using RWeb.Infrastructure.Interface;
using RWeb6.UI.Windows.LogDataControlLib;
using RWeb.PressureExplorer;
using RWeb.PressureExplorer.UI;


namespace RWeb6.UI.Windows.PressureExplorer
{
    /// <summary>
    /// Open view dialog.
    /// </summary>
    /// <remarks>
    /// 1 Feb 2008  : Created by wahyu.
    /// 21 Feb 2008 : Modified by wahyu
    /// </remarks>
    public partial class OpenDialog : FormDialogOKCancel, ISessionKeyProvider
    {

        #region Private fields

        private string selectedRunStatus = string.Empty;
        private int sortColumn = -1;
        private bool sortAscending = true;

        #endregion

        #region Constants

        private const string ListItemSelectAll = " (Select all)";

        #endregion


        #region Accessors

        public string SelectedRunStatus
        {
            get { return selectedRunStatus; }
        }
        
        #endregion

        #region Variables

        private readonly IList<WirelineRun> selectedRuns = new List<WirelineRun>();
        private readonly IList<WirelineSuite> selectedSuites = new List<WirelineSuite>();
        private readonly IList<IWell> selectedWells = new List<IWell>();
        private readonly IList<IProject> selectedProjects = new List<IProject>();        

        #endregion

        #region Constructor

        public OpenDialog()
        {
            InitializeComponent();
            
            if (!DesignMode)
            {
                setListViewProperties();                
            }
        }

        #endregion

        #region Event handlers

        [EventPublication(RWeb.LogDataOnPE.Interface.Constants.EventTopicNames.LogDataCurvesFromGridSelected, PublicationScope.Global)]
        public event EventHandler<EventArgs<List<Curve>>> LogDataCurvesFromGridSelected;

        public delegate void ViewSelectedEventHandler(BO.FormationPressure.GraphView.View v);
        public event ViewSelectedEventHandler ViewSelected;

        [EventPublication(EventTopicNames.PressureViewSelected, PublicationScope.Global)]
        public event EventHandler<ViewEventArgs> PressureViewSelected;

        protected virtual void OnPressureViewSelected(ViewEventArgs eventArgs)
        {
            if (PressureViewSelected != null)
            {
                PressureViewSelected(this, eventArgs);
            }
        }

        #endregion

        #region Form event handlers

        private void OpenDialog_Load(object sender, EventArgs e)
        {
            listProjects();
            listWells(null);
            listRuns();

            RefreshList();
            runList.SelectedIndex = 0;
            if (cboStatus.Items.Count > 0) cboStatus.SelectedIndex = 0;

            //listView.View = RWeb6.BO.FormationPressure.GraphView.View.Details;
            listView.FullRowSelect = true;
            listView.ColumnClick += new ColumnClickEventHandler(listView_ColumnClick);

        }

        void listView_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            // Jika kolom yang sama diklik, balik arah sorting
            if (e.Column == sortColumn)
            {
                sortAscending = !sortAscending;
            }
            else
            {
                sortColumn = e.Column;
                sortAscending = true;
            }

            listView.ListViewItemSorter =
                new ListViewItemComparer(e.Column, sortAscending);

            listView.Sort();
        }

        #endregion

        #region Controls event handlers

        protected virtual void OnLogDataFromGridCurvesSelected(EventArgs<List<Curve>> eventArgs)
        {
            if (LogDataCurvesFromGridSelected != null)
            {
                LogDataCurvesFromGridSelected(this, eventArgs);

            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            
            if (listView.SelectedItems.Count == 1)
            {
                selectedRunStatus = cboStatus.Text;
                BO.FormationPressure.GraphView.View v = (BO.FormationPressure.GraphView.View)listView.SelectedItems[0].Tag;


                


                //YFC 20260426 ==
                if (v.WirelineRun.RunType  == "LWD")
                {
                    WirelineFacade wellFacade = new WirelineFacade();
                    LWDRun lwdRun = wellFacade.GetLWDRunByID(SessionKey, v.WirelineRun.ID);
                    v.LWDRun = lwdRun;
                    v.WirelineRun.LWDRun = lwdRun; 
                }
        
                //fire event, by event broker
                OnPressureViewSelected(new ViewEventArgs(v));

                if (ViewSelected != null)
                {
                    ViewSelected(v);
                    Tag = v;
                }
                // set default to (No Filter) so View List can open it properly (no filter)
                selectedRunStatus = "(No Filter)";
                cboStatus.SelectedIndex = 0;

                //IList<ViewCurve>  oldViewCurve = new List<ViewCurve>();
                //foreach (ViewCurve _viewCurve in v.ViewCurve)
                //{
                //    oldViewCurve.Add(_viewCurve);
                //}

                string _newSessionKey = Guid.NewGuid().ToString();

                FormationPressureFacade ffacade = new FormationPressureFacade();
                IList getViewCurve = ffacade.GetAllViewCurveByView(_newSessionKey, v.ID);
                v.ViewCurveList = new List<ViewCurve>(); 
                foreach (ViewCurve _viewCurve in getViewCurve)
                {
                    v.ViewCurveList.Add(_viewCurve);
                }

                //IList viewCurveList = v.ViewCurveList;
                //List<ViewCurve> newViewCurveList = new List<ViewCurve>();

                List<Guid> GroupLogIdList = new List<Guid>();
                Guid GroupLogId = Guid.Empty;
                foreach (ViewCurve viewCurve in v.ViewCurveList)
                {
                    LogDataFacade formationFacade = new LogDataFacade();
                    
                    IList curveList = formationFacade.GetCurveListByID(_newSessionKey, viewCurve.CurveId);
                    //curveList = formationFacade.GetCurveListByID(_newSessionKey, viewCurve.CurveId);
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
                    foreach (ViewCurve viewCurve in v.ViewCurveList)
                    {
                        LogDataFacade formationFacade = new LogDataFacade();
                        IList getCurveList = formationFacade.GetCurveListByID(_newSessionKey, viewCurve.CurveId);
                        foreach (Curve curve in getCurveList)
                        {
                            //Curve curve = viewCurve.Curve;
                            Format format = FormatManager.LoadFormat(curve.XmlDataCurve);
                            if (LoopGroupLogId == format.GroupLogId)
                                curveList.Add(curve);
                        }
                    }

                    v.EventCurveFrom = "LoadViewCurve";
                    OnLogDataFromGridCurvesSelected(new EventArgs<List<Curve>>(curveList));
                    //break;

                }

                //foreach (ViewCurve viewCurve in viewCurveList)
                //{
                //    Curve curve = viewCurve.Curve;
                //    curveList.Add(curve);
                //}

                //v.EventCurveFrom = "LoadViewCurve";
                //OnLogDataFromGridCurvesSelected(new EventArgs<List<Curve>>(curveList));
                //RefreshCurveList();
            }
        }

        private void runList_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshList();
        }

        #endregion

        #region Public methods

        public void AddWirelineRun(WirelineRun run)
        {
            selectedRuns.Add(run);
            if (runList.SelectedIndex != 0)
            {
                RefreshList();
            }
        }

        public void RemoveWirelineRun(WirelineRun run)
        {
            selectedRuns.Remove(run);
            if (runList.SelectedIndex != 0)
            {
                RefreshList();
            }
        }

        public void AddWirelineSuite(WirelineSuite suite)
        {
            if (!selectedSuites.Contains(suite))
            {
                selectedSuites.Add(suite);
            }
            if (runList.SelectedIndex != 0)
            {
                RefreshList();
            }
        }

        public void AddWell(IWell well)
        {
            if (!selectedWells.Contains(well))
            {
                selectedWells.Add(well);
            }
            if (runList.SelectedIndex != 0)
            {
                RefreshList();
            }
        }

        public void AddProject(IProject project)
        {
            if (!selectedProjects.Contains(project))
            {
                selectedProjects.Add(project);
            }
            if (runList.SelectedIndex != 0)
            {
                RefreshList();
            }
        }

        #endregion

        #region Private methods

        private void RefreshList()
        {
            IList runs = new ArrayList();
            foreach (ValueListItem item in cboRuns.Items)
            {
                runs.Add(item.DataValue);
            }

            // Get collection of View

            FormationPressureFacade fpf = new FormationPressureFacade();
            IList views = fpf.GetViewList(SessionKey);

            //foreach (BO.FormationPressure.GraphView.View v in views)
            //{
            //    foreach (BO.FormationPressure.GraphView.Gradient g in v.Gradients)
            //    {
                    
            //    }
            //}

            // Populate list view with view
            listView.Items.Clear();
            listView.HideSelection = false;
            bool showView = false;
            foreach (BO.FormationPressure.GraphView.View v in views)
            {
                
                //showView = runList.SelectedIndex == 0 ? true : selectedRuns.Contains(v.WirelineRun);
                if (cboRuns.SelectedIndex == 0 && cboWells.SelectedIndex == 0 && cboProjects.SelectedIndex == 0)
                    showView = true;
                else if (cboRuns.SelectedIndex == 0 && (cboWells.SelectedIndex != 0 || cboProjects.SelectedIndex != 0))
                    showView = runs.Contains(v.WirelineRun);
                else if (cboRuns.SelectedIndex != -1)
                    showView = cboRuns.SelectedItem.DataValue as WirelineRun  == v.WirelineRun;

                //IList extAtt = v.ExtendedAttributes;
                //if (extAtt.Count == 0)
                //    showView = true;
                //else
                //{
                //    ViewAttribute va = extAtt[0] as ViewAttribute;
                //    if (va != null)
                //        showView = (va.GraphType == 0);
                //}

                ////Refresh View Curve List
                //IList listViewCurve = fpf.GetAllViewCurveByView(SessionKey, v);
                //v.ViewCurve = listViewCurve;

                //if (v.ViewCurve != null)
                //{
                //    FormationPressureFacade formationFacade = new FormationPressureFacade();
                //    IList listViewCurve = formationFacade.GetAllViewCurveByView(SessionKey, v);
                //    v.ViewCurve = listViewCurve;
                //}

                if (showView)
                {
                    //ARS-Task18
                    //ARS-20110520 change true/false text
                    //ListViewItem list = new ListViewItem(new string[] { v.Description, v.Definitive.ToString(), v.WirelineRun.WirelineSuite.SideTrack.Well.WellName, v.WirelineSuite, v.WirelineRun.ToString(), v.User.Name, string.Format("{0:dd-MMM-yyyy HH:mm}", v.Created), string.Format("{0:dd-MMM-yyyy HH:mm}", v.Modified) });
                    
                    //original
                    //ListViewItem list = new ListViewItem(new string[] { v.Description, (v.Definitive == true ? "Yes" : ""), v.WirelineRun.WirelineSuite.SideTrack.Well.WellName, v.WirelineSuite, v.WirelineRun.ToString(), v.User.Name, string.Format("{0:dd-MMM-yyyy HH:mm}", v.Created), string.Format("{0:dd-MMM-yyyy HH:mm}", v.Modified) });
                    //list.Tag = v;
                    //listView.Items.Add(list);

                    //ARS-Task48
                    //handling view with no run
                    //when view have no run, then well, suite and run column will be filled with N/A
                    ListViewItem list = null;  // = new ListViewItem(new string[] { v.Description, (v.Definitive == true ? "Yes" : ""), v.WirelineRun.WirelineSuite.SideTrack.Well.WellName, v.WirelineSuite, v.WirelineRun.ToString(), v.User.Name, string.Format("{0:dd-MMM-yyyy HH:mm}", v.Created), string.Format("{0:dd-MMM-yyyy HH:mm}", v.Modified) });

                    //Untuk view hanya ditampilan yang keynya ada table header di lwdrun dan wirelinerun 
                    //YFC20260908
                    if (v.WirelineRun != null)
                    {
                        WirelineFacade wellFacade = new WirelineFacade();
                        if (v.WirelineRun.RunType == "LWD")
                        {
                            LWDRun lwdRun = wellFacade.GetLWDRunByID(SessionKey, v.WirelineRun.ID);
                            if (lwdRun != null)
                                list = new ListViewItem(new string[] { v.Description, (v.Definitive == true ? "Yes" : ""), lwdRun.SideTrack.Well.WellName, string.Empty, v.WirelineRun.ToString(), v.User.Name, string.Format("{0:dd-MMM-yyyy HH:mm}", v.Created), string.Format("{0:dd-MMM-yyyy HH:mm}", v.Modified) });
                        }
                        else if (v.WirelineRun.RunType == "WIRELINE")
                        {
                            WirelineRun wirelineRun = wellFacade.GetWirelineRunByID(SessionKey, v.WirelineRun.ID);
                            if (wirelineRun != null)
                                list = new ListViewItem(new string[] { v.Description, (v.Definitive == true ? "Yes" : ""), v.WirelineRun.WirelineSuite.SideTrack.Well.WellName, v.WirelineSuite, v.WirelineRun.ToString(), v.User.Name, string.Format("{0:dd-MMM-yyyy HH:mm}", v.Created), string.Format("{0:dd-MMM-yyyy HH:mm}", v.Modified) });
                        }

                        list.Tag = v;
                        listView.Items.Add(list);
                    }

                    
                    
                    

                    //if (v.WirelineRun != null)
                    //    //YFC 20260430
                    //    if (v.WirelineRun.RunType  == "LWD")
                    //    {
                    //        WirelineFacade wellFacade = new WirelineFacade();
                    //        LWDRun lwdRun = wellFacade.GetLWDRunByID(SessionKey, v.WirelineRun.ID);
                    //        list = new ListViewItem(new string[] { v.Description, (v.Definitive == true ? "Yes" : ""), lwdRun.SideTrack.Well.WellName, string.Empty, v.WirelineRun.ToString(), v.User.Name, string.Format("{0:dd-MMM-yyyy HH:mm}", v.Created), string.Format("{0:dd-MMM-yyyy HH:mm}", v.Modified) });
                    //    }
                    //    else
                    //        list = new ListViewItem(new string[] { v.Description, (v.Definitive == true ? "Yes" : ""), v.WirelineRun.WirelineSuite.SideTrack.Well.WellName, v.WirelineSuite, v.WirelineRun.ToString(), v.User.Name, string.Format("{0:dd-MMM-yyyy HH:mm}", v.Created), string.Format("{0:dd-MMM-yyyy HH:mm}", v.Modified) });
                    //else
                    //    list = new ListViewItem(new string[] { v.Description, (v.Definitive == true ? "Yes" : ""), "N/A", "N/A", "N/A", v.User.Name, string.Format("{0:dd-MMM-yyyy HH:mm}", v.Created), string.Format("{0:dd-MMM-yyyy HH:mm}", v.Modified) });

                    //list.Tag = v;
                    //if (v.WirelineRun != null)
                    //    listView.Items.Add(list);
                }
            }
            if (listView.Items.Count > 0)
            {
                listView.Items[0].Selected = true;
            }
            btnOK.Enabled = listView.Items.Count > 0 ? true : false;
        }

        private void setListViewProperties()
        {
            listView.Columns[0].Width = 125;
            listView.Columns[1].Width = 60;
            listView.Columns[2].Width = 120;
            listView.Columns[3].Width = 50;
            listView.Columns[4].Width = 60;
            listView.Columns[5].Width = 80;    // user
            listView.Columns[6].Width = 110;
            listView.Columns[7].Width = 110;
            listView.Columns[5].TextAlign = HorizontalAlignment.Right;     // user
            listView.Columns[6].TextAlign = HorizontalAlignment.Right;     // date created
            listView.Columns[7].TextAlign = HorizontalAlignment.Right;     // date modified
        }

        private void listProjects()
        {
            IList projects = new WellDataFacade().GetAllProjects(SessionKey);            

            cboProjects.Items.Clear();            
            foreach (IProject project in projects)
            {
                cboProjects.Items.Add(project);
            }
            cboProjects.SortStyle = ValueListSortStyle.Ascending;
            cboProjects.Items.Insert(0, new ValueListItem(ListItemSelectAll));
            cboProjects.SelectedIndex = 0;
        }

        private void cboProjects_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboProjects.SelectedItem.DataValue is IProject)
                listWells((IProject)cboProjects.SelectedItem.DataValue);
            else
                listWells(null);
            listRuns();
        }

        private void cboWells_SelectedIndexChanged(object sender, EventArgs e)
        {
            listRuns();
        }

        private void cboRuns_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listWells(IProject project)
        {
            IList wells = project == null ? new WellDataFacade().GetAllWells(SessionKey) : new WellDataFacade().GetAllWellsByProject(SessionKey, project);

            cboWells.Items.Clear();            
            foreach (IWell well in wells)
            {
                cboWells.Items.Add(new ValueListItem(well, "(" + well.Project.ProjectName + ") " + well.WellName));
            }
            cboWells.SortStyle = ValueListSortStyle.Ascending;
            cboWells.Items.Insert(0, new ValueListItem(ListItemSelectAll));
            cboWells.SelectedIndex = 0;
        }

        private void listRuns()
        {
            IProject project = cboProjects.SelectedItem.DataValue is IProject ? (IProject)cboProjects.SelectedItem.DataValue : null;
            IWell well = cboWells.SelectedItem.DataValue is IWell ? (IWell)cboWells.SelectedItem.DataValue : null;

            IList wells = new ArrayList();
            IList sideTracks = new ArrayList();
            //IList suites = new ArrayList();
            IList runs = new ArrayList();                       

            cboRuns.Items.Clear();            

            if (project == null && well == null)
            {
                foreach (WirelineRun run in new WirelineFacade().GetAllWirelineRuns(SessionKey))
                {
                    if (new FormationPressureFacade().GetFormationPressureDataByWirelineRun(SessionKey, run).Count > 0)
                    {
                        // YFC20260430
                        if (run.RunType  == "LWD")
                        {
                            WirelineFacade wellFacade = new WirelineFacade();
                            LWDRun lwdRun = wellFacade.GetLWDRunByID(SessionKey, run.ID);
                            cboRuns.Items.Add(new ValueListItem(run, "(" + lwdRun.SideTrack.Well.Project.ProjectName + " - " + lwdRun.SideTrack.Well.WellName + ") " + "Run " + run));
                        }
                        else
                            cboRuns.Items.Add(new ValueListItem(run, "(" + run.WirelineSuite.SideTrack.Well.Project.ProjectName + " - " + run.WirelineSuite.SideTrack.Well.WellName + ") " + "Run " + run));

                        runs.Add(run);
                    }

                    //if (run.WirelineSuite == null)
                    //{
                    //    //YFC 20260424 == Add LWD Run For Combo
                    //    WirelineFacade wirelineFacade = new WirelineFacade();
                    //    LWDRun lwdrun = wirelineFacade.GetLWDRunByID(SessionKey, run.ID);
                    //    if (new FormationPressureFacade().GetFormationPressureDataByLWDRun(SessionKey, lwdrun).Count > 0)
                    //    {
                    //        cboRuns.Items.Add(new ValueListItem(run, "(" + lwdrun.SideTrack.Well.Project.ProjectName + " - " + "Run " + run));

                    //        runs.Add(run);
                    //    }
                    //}
                    //else
                    //{
                    //    if (new FormationPressureFacade().GetFormationPressureDataByWirelineRun(SessionKey, run).Count > 0)
                    //    {
                    //        cboRuns.Items.Add(new ValueListItem(run, "(" + run.WirelineSuite.SideTrack.Well.Project.ProjectName + " - " + run.WirelineSuite.SideTrack.Well.WellName + ") " + "Run " + run));

                    //        runs.Add(run);
                    //    }
                    //}
                                            
                }

                ////Add YFC 20260511 == Add form lwd combo for run
                //foreach (LWDRun run in new WirelineFacade().GetAllLWDRuns(SessionKey))
                //{
                //    WirelineRun wirelineRun = new WirelineRun();
                //    wirelineRun.ID = run.ID;
                //    wirelineRun.RunNumber = Convert.ToString(run.RunNo);
                //    wirelineRun.ToolString = run.ToolStringDesc;

                //    if (new FormationPressureFacade().GetFormationPressureDataByWirelineRun(SessionKey, wirelineRun).Count > 0)
                //    {
                //        cboRuns.Items.Add(new ValueListItem(run, "(" + run.SideTrack.Well.Project.ProjectName + " - " + run.SideTrack.Well.WellName + ") " + "Run " + run));

                //        runs.Add(run);
                //    }
                //}
            }
                
            else 
            {
                if (project != null)
                {
                    wells = new WellDataFacade().GetAllWellsByProject(SessionKey, project);
                    foreach (IWell w in wells)
                    {
                        IList sideTrackData = new WellDataFacade().GetAllSideTracksByWellID(SessionKey, w);
                        foreach (ISideTrack st in sideTrackData)
                            sideTracks.Add(st);
                    }
                }
                else if (well != null)
                {
                    sideTracks = new WellDataFacade().GetAllSideTracksByWellID(SessionKey, well);
                }
                    
                foreach (ISideTrack sideTrack in sideTracks)
                {
                    IList suiteData = new WirelineFacade().GetAllWirelineSuitesBySideTrack(SessionKey, sideTrack);
                    foreach (WirelineSuite suite in suiteData)
                    {
                        //suites.Add(suite);
                        IList runData = new WirelineFacade().GetAllWirelineRunsByWirelineSuite(SessionKey, suite);
                        foreach (WirelineRun run in runData)
                        {
                            if (new FormationPressureFacade().GetFormationPressureDataByWirelineRun(SessionKey, run).Count > 0)
                            {
                                cboRuns.Items.Add(new ValueListItem(run, "(" + run.WirelineSuite.SideTrack.Well.Project.ProjectName + " - " + run.WirelineSuite.SideTrack.Well.WellName + ") " + "Run " + run));

                                runs.Add(run);
                            }
                        }
                    }

                    ////YFC20260504 ===
                    //if (suiteData.Count == 0)
                    //{
                    //    IList runData = new WirelineFacade().GetAllLWDRunBySideTrack(SessionKey, sideTrack);
                    //    foreach (LWDRun lwdRun in runData)
                    //    {
                    //        cboRuns.Items.Add(new ValueListItem(lwdRun, "(" + lwdRun.SideTrack.Well.Project.ProjectName + " - " + lwdRun.SideTrack.Well.WellName + ") " + "Run " + lwdRun));

                    //        runs.Add(lwdRun);
                    //    }
                    //}
                    //else
                    //{
                    //    foreach (WirelineSuite suite in suiteData)
                    //    {
                    //        //suites.Add(suite);
                    //        IList runData = new WirelineFacade().GetAllWirelineRunsByWirelineSuite(SessionKey, suite);
                    //        foreach (WirelineRun run in runData)
                    //        {
                    //            if (new FormationPressureFacade().GetFormationPressureDataByWirelineRun(SessionKey, run).Count > 0)
                    //            {
                    //                cboRuns.Items.Add(new ValueListItem(run, "(" + run.WirelineSuite.SideTrack.Well.Project.ProjectName + " - " + run.WirelineSuite.SideTrack.Well.WellName + ") " + "Run " + run));

                    //                runs.Add(run);
                    //            }
                    //        }
                    //    }
                    //}

                    IList runLWDData = new WirelineFacade().GetAllLWDRunBySideTrack(SessionKey, sideTrack);
                    foreach (LWDRun lwdRun in runLWDData)
                    {
                        WirelineRun wirelineRun = new WirelineRun();
                        wirelineRun.ID = lwdRun.ID;
                        wirelineRun.RunNumber = Convert.ToString(lwdRun.RunNo);
                        wirelineRun.ToolString = lwdRun.ToolStringDesc;
                        cboRuns.Items.Add(new ValueListItem(wirelineRun, "(" + lwdRun.SideTrack.Well.Project.ProjectName + " - " + lwdRun.SideTrack.Well.WellName + ") " + "Run " + wirelineRun));

                        runs.Add(wirelineRun);
                    }
                    


                    //IList lwdData = new WirelineFacade().GetAllLWDRunBySideTrack(SessionKey, sideTrack);
                    //foreach (LWDRun lwd in lwdData)
                    //{
                    //    if (new FormationPressureFacade().GetFormationPressureDataByLWDRun(SessionKey, lwd).Count > 0)
                    //    {
                    //        WirelineRun run = new WirelineRun();
                    //        run.ID = lwd.ID;
                    //        run.RunNumber = Convert.ToString(lwd.RunNo);
                    //        run.Comments = lwd.Comments;
                    //        run.ToolString = lwd.ToolStringDesc;
                    //        run.RunType = "LWD";

                    //        cboRuns.Items.Add(new ValueListItem(run, "(" + lwd.SideTrack.Well.Project.ProjectName + " - " + lwd.SideTrack.Well.WellName + ") " + "Run " + run));

                    //        runs.Add(run);
                    //    }
                        
                    //}
                }                
            }
            cboRuns.SortStyle = ValueListSortStyle.Ascending;
            cboRuns.Items.Insert(0, new ValueListItem(ListItemSelectAll));
            cboRuns.SelectedIndex = 0;

            ucboRuns.DataSource = runs;
            ucboRuns.DataMember = "";
            ucboRuns.ValueMember = "RunNumber";
            ucboRuns.DisplayMember = "RunNumber";
            
        }

        /*private void listViews()
        {
            
        }*/

        #endregion        

        private void cboProjects_ValueChanged(object sender, EventArgs e)
        {
            if (cboProjects.SelectedItem.DataValue is IProject)
                listWells((IProject)cboProjects.SelectedItem.DataValue);
            else
                listWells(null);
            listRuns();
        }

        private void cboWells_ValueChanged(object sender, EventArgs e)
        {
            listRuns();
        }

        private void cboRuns_ValueChanged(object sender, EventArgs e)
        {
            RefreshList();
        }

        private void ucboRuns_InitializeLayout(object sender, Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.Text.Length == 0)
            {
                RefreshList();
            }
            else
            {
                FormationPressureFacade fpf = new FormationPressureFacade();
                IList views = fpf.GetViewList(SessionKey);

                // Populate list view with view
                listView.Items.Clear();
                listView.HideSelection = false;
                foreach (BO.FormationPressure.GraphView.View v in views)
                {
                    if (v.Description.ToUpper().Contains(txtSearch.Text.ToUpper()))
                    {
                        ListViewItem list = new ListViewItem(new string[] { v.Description, v.Definitive.ToString(), v.WirelineRun.WirelineSuite.SideTrack.Well.WellName, v.WirelineSuite, v.WirelineRun.ToString(), v.User.Name, string.Format("{0:dd-MMM-yyyy HH:mm}", v.Created), string.Format("{0:dd-MMM-yyyy HH:mm}", v.Modified) });
                        list.Tag = v;
                        listView.Items.Add(list);
                    }
                }
                if (listView.Items.Count > 0)
                {
                    listView.Items[0].Selected = true;
                }
                btnOK.Enabled = listView.Items.Count > 0 ? true : false;
            }
        }


        #region ISessionKeyProvider Members

        private readonly string _sessionKey = Guid.NewGuid().ToString();

        public string SessionKey
        {
            get { return _sessionKey; }
        }

        #endregion
    }



    
}
