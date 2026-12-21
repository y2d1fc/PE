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
using Microsoft.Practices.CompositeUI;
using Microsoft.Practices.CompositeUI.EventBroker;
using RWeb.WellData.Interface;
using RWeb6.UI.Windows.FormationPressure;
using RWeb6.FormationPressure.UI;
using RWeb6.UI.Windows.Controls;
using RWeb6.BO.FormationPressure.GraphView;
using RWeb6.FW.Units;
using RWeb.Infrastructure.Interface;
using RWeb.Wireline.Interface;


namespace RWeb.PressureExplorer.UI
{
    internal partial class GradientView : FormDialogOKCancel//, ISessionKeyProvider
    {
        private PressureChart pressureChart;

        private bool isLoading;

        #region Constants

        private const string ListItemSelectAll = " (Select all)";

        #endregion

        #region Variables

        private readonly IList<WirelineRun> selectedRuns = new List<WirelineRun>();
        private readonly IList<WirelineSuite> selectedSuites = new List<WirelineSuite>();
        private readonly IList<IWell> selectedWells = new List<IWell>();
        private readonly IList<IProject> selectedProjects = new List<IProject>();

        //ini GradientView.ChartPressureDataChanged. (FormDialogOKCancel) 
        //EventTopicNames.ChartPressureDataChanged
        [EventPublication(EventTopicNames.GradientViewChanged, PublicationScope.Global)]
        public event EventHandler<EventArgs<PressureChart>> GradientViewDataChanged;

        [EventPublication(Wireline.Interface.Constants.EventTopicNames.MainWirelineRunChanged, PublicationScope.Global)]
        public event EventHandler<WirelineRunEventArgs> MainWirelineRunChanged;

        #endregion

        internal GradientView(PressureChart chart)
        {
            InitializeComponent();
            setListViewProperties();     
            pressureChart = chart;

            //pressureChart
            
            //PressureChart a = new PressureChart 

            this.isLoading = true;
            listProjects();
            listWells(null);
            listRuns();
            this.isLoading = false;

            RefreshList();

            
        }

        internal GradientView() : this(null) { }

        #region properties

        public PressureChart PressureChart
        {
            get { return pressureChart; }
            set
            {
                if (pressureChart == value)
                    return;

                pressureChart = value;
            }
        }
        #endregion

        #region "private procedure"
        private void setListViewProperties()
        {
            listView.Columns[0].Width = 125;
            listView.Columns[1].Width = 125;
            listView.Columns[2].Width = 120;
            listView.Columns[3].Width = 50;
            listView.Columns[4].Width = 60;
            listView.Columns[5].Width = 110;    // user
            listView.Columns[5].TextAlign = HorizontalAlignment.Right;     // user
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
            IList runs = new ArrayList();

            cboRuns.Items.Clear();

            if (project == null && well == null)
            {
                foreach (WirelineRun run in new WirelineFacade().GetAllWirelineRuns(SessionKey))
                {
                    if (new FormationPressureFacade().GetFormationPressureDataByWirelineRun(SessionKey, run).Count > 0)
                    {
                        cboRuns.Items.Add(new ValueListItem(run, "(" + run.WirelineSuite.SideTrack.Well.Project.ProjectName + " - " + run.WirelineSuite.SideTrack.Well.WellName + ") " + "Run " + run));

                        runs.Add(run);
                    }
                }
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
                }
            }
            cboRuns.SortStyle = ValueListSortStyle.Ascending;
            cboRuns.Items.Insert(0, new ValueListItem(ListItemSelectAll));
            cboRuns.SelectedIndex = 0;
        }

        private void RefreshList()
        {
            IList runs = new ArrayList();
            foreach (ValueListItem item in cboRuns.Items)
            {
                runs.Add(item.DataValue);
            }

            // Get collection of Gradient
            FormationPressureFacade fpf = new FormationPressureFacade();
            IList views = fpf.GetGradientList(SessionKey);

            // Populate list view with view
            listView.Items.Clear();
            listView.HideSelection = false;
            bool showView = false;
            foreach (RWeb6.BO.FormationPressure.GraphView.Gradient v in views)
            {
                //showView = runList.SelectedIndex == 0 ? true : selectedRuns.Contains(v.WirelineRun);
                if (cboRuns.SelectedIndex == 0 && cboWells.SelectedIndex == 0 && cboProjects.SelectedIndex == 0)
                    showView = true;
                else if (cboRuns.SelectedIndex == 0 && (cboWells.SelectedIndex != 0 || cboProjects.SelectedIndex != 0))
                    showView = runs.Contains(v.View.WirelineRun);
                else if (cboRuns.SelectedIndex != -1)
                    showView = cboRuns.SelectedItem.DataValue as WirelineRun == v.View.WirelineRun;

                if (showView)
                {
                    ListViewItem list;  // = new ListViewItem(new string[] { v.Description, (v.Definitive == true ? "Yes" : ""), v.WirelineRun.WirelineSuite.SideTrack.Well.WellName, v.WirelineSuite, v.WirelineRun.ToString(), v.User.Name, string.Format("{0:dd-MMM-yyyy HH:mm}", v.Created), string.Format("{0:dd-MMM-yyyy HH:mm}", v.Modified) });

                    if (v.View.WirelineRun != null)
                        list = new ListViewItem(new string[] { v.TrendLabel, v.View.Description, v.View.WirelineRun.WirelineSuite.SideTrack.Well.WellName, v.View.WirelineSuite, v.View.WirelineRun.ToString(), v.View.User.Name });
                    else
                        list = new ListViewItem(new string[] { v.TrendLabel, v.View.Description, "N/A", "N/A", "N/A", v.View.User.Name });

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

        #endregion

        #region ISessionKeyProvider Members

        private readonly string _sessionKey =  Guid.NewGuid().ToString();

        public string SessionKey
        {
            get { return _sessionKey; }
        }

        #endregion


        private void loadLines(Gradient gradient)
        {
            pressureChart.ChartLines.Add(gradient);
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (pressureChart.View.WirelineRun != null)
            {
                Gradient g = (Gradient)listView.SelectedItems[0].Tag;

                
                g.View = pressureChart.View;
                g.ID = Guid.NewGuid();
                g.Options = null;
                pressureChart.View.Gradients.Add(g);
                
                UnitSetter us = new UnitSetter(pressureChart.View.UnitSystem);
                us.SetUnits(g);


                foreach (GradientPoint gp in g.GradientPoints)
                {
                    us.SetUnits(gp);

                    
                    string key = gp.PointID.Substring(2, 36).ToString();
                    FormationPressureFacade fpf1 = new FormationPressureFacade();

                    FormationPressureData fpd = fpf1.GetPressureData(SessionKey, key); // (FormationPressureData)views1;
                    WirelineFacade wirelineFacade = new WirelineFacade();
                    WirelineRun run = wirelineFacade.GetWirelineRunByID(SessionKey, fpd.WirelineRun.ID);

                    //if (pressureChart.View.WirelineRun == null)
                    //{
                    //    UnitSystem defaulUnitSystem = run.WirelineSuite.SideTrack.Well.Project.DefaultUnitSystem;

                    //    pressureChart.View.SetUnitSystem(defaulUnitSystem);
                    //    //unitService.UnitSystem = defaulUnitSystem;

                    //    //if (unitService.UnitSystem != defaulUnitSystem)
                    //    //{
                    //    //    pcv.PressureChart.View.SetUnitSystem(defaulUnitSystem);
                    //    //    unitService.UnitSystem = defaulUnitSystem;
                    //    //    OnUnitSystemChanged(new UnitSystemEventArgs(unitService.UnitSystem, pcv));
                    //    //}
                    //}

                    Boolean bAlreadyRun = false;
                    bAlreadyRun = pressureChart.View.WirelineRuns.Contains(run);

                    if (!bAlreadyRun)
                    {
                        us.SetUnits(run);
                        pressureChart.View.AddDataRun(run);
                    }
                }

                loadLines(g);

                
                //pressureChart.updateAllViewObjects();
    

                //PressureChartWorkItemController p = new PressureChartWorkItemController(); //= new PressureChartWorkItemController (;
                //p.OnPressureChartRefresh(new EventArgs<PressureChart>(pressureChart)); 

                //OnGradientViewDataChanged(pressureChart);

                

                DialogResult = DialogResult.OK;


            }
        }

        protected virtual void OnGradientViewDataChanged(PressureChart pc)
        {
            EventArgs<PressureChart> evrgs = new EventArgs<PressureChart>(pc);

            if (GradientViewDataChanged  != null)
                GradientViewDataChanged(this, evrgs);

            if (MainWirelineRunChanged != null)
                MainWirelineRunChanged(this, new WirelineRunEventArgs(evrgs.Data.View.WirelineRun));
        }

        private void cboProjects_ValueChanged(object sender, EventArgs e)
        {
            if (this.isLoading) return;

            if (cboProjects.SelectedItem.DataValue is IProject)
                listWells((IProject)cboProjects.SelectedItem.DataValue);
            else
                listWells(null);
            listRuns();
        }

        private void cboWells_ValueChanged(object sender, EventArgs e)
        {
            if (this.isLoading) return;
            listRuns();
        }

        private void cboRuns_ValueChanged(object sender, EventArgs e)
        {
            if (this.isLoading) return;
            RefreshList();
        }









        

    }
}