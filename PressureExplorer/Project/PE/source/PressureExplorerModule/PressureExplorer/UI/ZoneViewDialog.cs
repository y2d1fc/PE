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
    public partial class ZoneViewDialog : FormDialogOKCancel
    {
        //private static ZoneViewDialog dlg;
        private PressureChart pressureChart;
        private const string RootNodeName = "Zones";
        private const string RootNodeTag = "RootNode";
        private const string MainNoteTag = "MainNode";
        private const string ChildNodeTag = "ChildTag";

        private const int ImageIndexProject = 0;
        private const int ImageIndexProjectOpened = 1;
        private const int ImageIndexWell = 2;
        private const int ImageIndexSuite = 4;
        private const int ImageIndexDataRun = 6;
        private const int ImageIndexMainRun = 7;
        private const int ImageIndexEmptyDataRun = 8;
        private const int ImageIndexCross = 9;
        private bool CheckedNode = false;

        //protected new PressureChart Chart
        //{
        //    get { return pressureChart; }
        //    set { pressureChart = value; }
        //}


        internal ZoneViewDialog(PressureChart chart, string sessionKey)
        {
            InitializeComponent();
            this._sessionKey = sessionKey;
            this.CheckedNode = true;
            this.pressureChart = chart;

            this.populateTree();

            
            //dlg.Chart = chart;
            //if (dlg == null || !(dlg.Chart.Equals(chart)))
            //{
            //    if (dlg != null) dlg.Dispose();

            //    dlg = new ZoneViewDialog(chart, sessionKey);
            //}
            //else
            //{
            //    dlg.Chart = chart;
            //}


            this.tvZone.NodeMouseClick += new TreeNodeMouseClickEventHandler(tvZone_NodeMouseClick);
            this.tvZone.AfterCheck += new TreeViewEventHandler(tvZone_AfterCheck);
            this.tvZone.BeforeCheck += new TreeViewCancelEventHandler(tvZone_BeforeCheck);
            
        }

        void tvZone_BeforeCheck(object sender, TreeViewCancelEventArgs e)
        {
            string _root = (string)e.Node.Tag;
            e.Cancel = true;
            if (_root == RootNodeTag ) 
            {
                e.Cancel = false;
            }
            
        }

        private void plotZones(string selectedZones)
        {
            PressureDepthSeriesType type = new PressureDepthSeriesType();

            //this.pressureChart.Plotter.DefaultPlottingSeriesType = this.pressureChart.Plotter.DefaultPlottingSeriesType | type;

            type = PressureDepthSeriesType.FISP;
            this.pressureChart.Plotter.PlotZones(type, selectedZones);
            this.pressureChart.Plotter.RemoveSeriesWithoutPoints();

            //if (Chart.Series.Count == 0)
            //    chkFisp.Checked = true;

            //if (chkFisp.Checked)
            //{
            //    type = PressureDepthSeriesType.FISP;
            //    Chart.Plotter.PlotZones(type, selectedZones);
            //}
            
            //if (chkHydrostaticAfter.Checked)
            //{
            //    type = PressureDepthSeriesType.HydrostaticAfter;
            //    Chart.Plotter.PlotZones(type, selectedZones);
            //}
            
            //if (chkHydrostaticBefore.Checked)
            //{
            //    type = PressureDepthSeriesType.HydrostaticBefore ;
            //    Chart.Plotter.PlotZones(type, selectedZones);
            //}
            
            //if (chkIsip.Checked)
            //{
            //    type = PressureDepthSeriesType.ISIP ;
            //    Chart.Plotter.PlotZones(type, selectedZones);
            //}
            
            //if (chkMiniPresPsia.Checked)
            //{
            //    type = PressureDepthSeriesType.MinimumPressurePsia;
            //    Chart.Plotter.PlotZones(type, selectedZones);
            //}
            
            //if (chkOutlier.Checked)
            //{
            //    type = PressureDepthSeriesType.Outlier;
            //    Chart.Plotter.PlotZones(type, selectedZones);
            //}

            //Chart.Plotter.RemoveSeriesWithoutPoints();
            //UpdateSeriesInfo();
        }

        private void plotZones()
        {
            PressureDepthSeriesType type = new PressureDepthSeriesType();

            System.Collections.Hashtable _zoneList = new System.Collections.Hashtable();
            _zoneList = this.pressureChart.View.ZonesList;

            //this.pressureChart.Plotter.DefaultPlottingSeriesType = this.pressureChart.Plotter.DefaultPlottingSeriesType | type;
            type = PressureDepthSeriesType.FISP;
            this.pressureChart.Plotter.Plot(type, _zoneList);
            this.pressureChart.Plotter.RemoveSeriesWithoutPoints();

            //Chart.Plotter.DefaultPlottingSeriesType = Chart.Plotter.DefaultPlottingSeriesType | type;
            
            //if (chkFisp.Checked)
            //{
            //    type = PressureDepthSeriesType.FISP;
            //    Chart.Plotter.Plot(type, _zoneList );
            //}

            //if (chkHydrostaticAfter.Checked)
            //{
            //    type = PressureDepthSeriesType.HydrostaticAfter;
            //    Chart.Plotter.Plot(type, _zoneList);
            //}

            //if (chkHydrostaticBefore.Checked)
            //{
            //    type = PressureDepthSeriesType.HydrostaticBefore;
            //    Chart.Plotter.Plot(type, _zoneList);
            //}

            //if (chkIsip.Checked)
            //{
            //    type = PressureDepthSeriesType.ISIP;
            //    Chart.Plotter.Plot(type, _zoneList);
            //}

            //if (chkMiniPresPsia.Checked)
            //{
            //    type = PressureDepthSeriesType.MinimumPressurePsia;
            //    Chart.Plotter.Plot(type, _zoneList);
            //}

            //if (chkOutlier.Checked)
            //{
            //    type = PressureDepthSeriesType.Outlier;
            //    Chart.Plotter.Plot(type, _zoneList);
            //}

            //Chart.Plotter.RemoveSeriesWithoutPoints();

            //UpdateSeriesInfo();
        }

        void tvZone_AfterCheck(object sender, TreeViewEventArgs e)
        {

            //TreeView checkBoxList = (TreeView)e.Node;
            string selectedZones = (string)e.Node.Text;


            if (selectedZones != null)
            {
                this.pressureChart.View.UserCheckZone = true;

                if (e.Node.Checked == true)
                {
                    this.pressureChart.View.ZonesList[selectedZones] = CheckState.Checked;
                    plotZones(selectedZones);
                }
                else
                {
                    this.pressureChart.View.ZonesList[selectedZones] = CheckState.Unchecked;
                    this.pressureChart.Plotter.EraseZones(this.pressureChart, selectedZones);
                    plotZones();

                    if (this.pressureChart.Series.Count == 0)
                    {
                        //chkFisp.Checked = false;
                        this.pressureChart.View.UserCheckZone = false;
                    }
                }
                //this.pressureChart.Plotter.RemoveSeriesWithoutPoints();
                //UpdateSeriesInfo();
            }

            //if (e.Action == TreeViewAction.ByKeyboard || e.Action == TreeViewAction.ByMouse)
            //{
            //    checkChildNodes(e.Node, e.Node.Checked, true); 
            //    //if (e.Node.Tag is WirelineRun )
            //    //{
            //    //    //OnWirelineRunSelected((TreeNodeGuid)e.Node);
            //    //}
            //    //else
            //    //{
            //    //    checkChildNodes(e.Node, e.Node.Checked, true);                    
            //    //}
            //    checkParentNodes(e.Node);
            //}
        }

        private void checkChildNodes(TreeNode node, bool check, bool withEvent)
        {
            //bool valueChanged = false;
            if (node.Checked != check)
            {
                node.Checked = check;
                //valueChanged = true;
            }

            //if (node.Tag is WirelineRun && withEvent && valueChanged)  // WirelineRun node
            //{
            //    //OnWirelineRunSelected((TreeNodeGuid)node);
            //}

            if (node.Nodes.Count > 0)
            {
                for (int i = 0; i < node.Nodes.Count; i++)
                {
                    checkChildNodes(node.Nodes[i], check, withEvent);
                }
            }
        }

        private static void checkParentNodes(TreeNode node)
        {
            TreeNode parent = node.Parent;
            while (parent != null)
            {
                int checkedCount = 0;
                for (int i = 0; i < parent.Nodes.Count; i++)
                {
                    if (parent.Nodes[i].Checked)
                    {
                        checkedCount++;
                    }
                }

                if (checkedCount == parent.Nodes.Count && !parent.Checked)
                {
                    parent.Checked = true;
                }
                else if (checkedCount < parent.Nodes.Count && parent.Checked)
                {
                    parent.Checked = false;
                }
                parent = parent.Parent;
            }
        }

        void tvZone_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            //TreeView tv = (TreeView)sender;
            

            //tvZone.SelectedNode = e.Node;
            //MessageBox.Show("Check Zone");
        }

        internal ZoneViewDialog() : this(null, null) { }

        public string _sessionKey;

        public string SessionKey
        {
            get { return _sessionKey; }
        }

        private TreeNode createNode(TreeNode parentNode, string nameNode, int indexImage, string rootTag)
        {
            Hashtable zones = this.pressureChart.View.ZonesList;

            TreeNode node = new TreeNode(nameNode);
            node.ImageIndex = indexImage;
            if (rootTag == ChildNodeTag)
                node.Checked = false;
            else
            {
                foreach (DictionaryEntry pair in zones)
                {
                    if ((string)pair.Key == nameNode)
                    {
                        if ((CheckState)pair.Value == CheckState.Unchecked)
                            CheckedNode = false;
                        else
                            CheckedNode = true;

                        break;
                    }
                }
                node.Checked = CheckedNode;
            }
                
            
            node.SelectedImageIndex = indexImage;
            node.Tag = rootTag;

            parentNode.Nodes.Add(node);
            return node;
        }

        

        private void populateTree()
        {
            TreeNode mainNode = new TreeNode(RootNodeName);
            mainNode.ImageIndex = ImageIndexProject;
            mainNode.SelectedImageIndex = ImageIndexProject;
            mainNode.Tag = MainNoteTag; // RootNodeTag;
            tvZone.CheckBoxes = true;
            tvZone.BeginUpdate();
            tvZone.Nodes.Clear();
            tvZone.Nodes.Add(mainNode);
            

            IList<string> zones = new List<string>();
            FormationPressureFacade fpf = new FormationPressureFacade();
            
            IList getPretestData = fpf.GetAllDataPressure(this._sessionKey);
            string zoneName="";
            foreach (FormationPressureData fpd in getPretestData)
            {
                if (fpd.Zones == null)
                    zoneName = "N/A";
                else
                    zoneName = fpd.Zones;

                //if (fpd.Zones != null)
                //{
                if (!zones.Contains(zoneName))
                {
                    zones.Add(zoneName);
                }
                //}
            }

            IList<Guid> runID;
            WirelineFacade wirelineFacade;
            WellDataFacade wellDataFacade;
            IList<string> projectWellName;
            foreach (string zone in zones)
            {
                //Memunculkan Check Box Di TreeView Zones
                TreeNode zoneNode = this.createNode(mainNode, zone, ImageIndexProject, RootNodeTag);
                
            
                runID = new List<Guid>();
                projectWellName = new List<string>(); 
                foreach (FormationPressureData fpd in getPretestData)
                {
                    if (zone == fpd.Zones)
                    {
                        wirelineFacade = new WirelineFacade();
                        WirelineRun wirelineRun = wirelineFacade.GetWirelineRunByID(SessionKey, fpd.WirelineRun.ID);
                        if (wirelineRun != null)
                        {
                            if (!runID.Contains(fpd.WirelineRun.ID))
                            {
                                runID.Add(fpd.WirelineRun.ID);

                                wirelineFacade = new WirelineFacade();

                                //YFC20260513 === Add Filter LWD
                                if (wirelineRun.RunType == "LWD")
                                {
                                    wirelineFacade = new WirelineFacade();
                                    LWDRun lwdRun = wirelineFacade.GetLWDRunByID(this._sessionKey, wirelineRun.ID);
                                    wirelineRun.LWDRun = lwdRun;
                                    

                                    wellDataFacade = new WellDataFacade();
                                    Guid wellID = (Guid)wirelineRun.LWDRun.WellID;
                                    IWell well = wellDataFacade.GetWellByID(this._sessionKey, wellID);

                                    if (well != null)
                                    {
                                        wellDataFacade = new WellDataFacade();
                                        Guid projectID = (Guid)well.Project.ID;
                                        IProject project = wellDataFacade.GetProjectByID(this._sessionKey, projectID);
                                        if (project != null)
                                        {
                                            if (!projectWellName.Contains(project.ProjectName + '-' + well.WellName))
                                            {
                                                projectWellName.Add(project.ProjectName + '-' + well.WellName);
                                                TreeNode wellProjectNode = this.createNode(zoneNode, project.ProjectName + '-' + well.WellName, ImageIndexWell, ChildNodeTag);
                                            }
                                        }

                                    }
                                }

                                else
                                {
                                    WirelineSuite wirelineSuite = wirelineFacade.GetWirelineSuiteByID(this._sessionKey, wirelineRun.WirelineSuite.ID);

                                    if (wirelineSuite != null)
                                    {
                                        wellDataFacade = new WellDataFacade();
                                        Guid wellID = (Guid)wirelineSuite.WellID;
                                        IWell well = wellDataFacade.GetWellByID(this._sessionKey, wellID);

                                        if (well != null)
                                        {
                                            wellDataFacade = new WellDataFacade();
                                            Guid projectID = (Guid)well.Project.ID;
                                            IProject project = wellDataFacade.GetProjectByID(this._sessionKey, projectID);
                                            if (project != null)
                                            {
                                                if (!projectWellName.Contains(project.ProjectName + '-' + well.WellName))
                                                {
                                                    projectWellName.Add(project.ProjectName + '-' + well.WellName);
                                                    TreeNode wellProjectNode = this.createNode(zoneNode, project.ProjectName + '-' + well.WellName, ImageIndexWell, ChildNodeTag);
                                                }
                                            }

                                        }

                                    }
                                }
                                

                            }
                        }
                    }
                }
            }

            //tvZone.ExpandAll();

            tvZone.Nodes[0].Expand();

            //foreach (string zone in zones)
            //{
            //    TreeNode zoneNode = this.createNode(mainNode, zone);
            //    FormationPressureFacade fpf2 = new FormationPressureFacade();
            //    IList getPretestData1 = fpf2.GetAllDataPressure(this._sessionKey);

            //    IList<Guid> wireline = new List<Guid>();
            //    foreach (RWeb6.BO.FormationPressure.FormationPressureData fpd in getPretestData1)
            //    {
            //        if (zone == fpd.Zones)
            //        {
            //            WirelineFacade wirelineFacade = new WirelineFacade();
            //            WirelineRun run = wirelineFacade.GetWirelineRunByID(SessionKey, fpd.WirelineRun.ID);
            //            if (run != null)
            //            {
            //                if (!wireline.Contains(fpd.WirelineRun.ID))
            //                {
            //                    wireline.Add(fpd.WirelineRun.ID);
            //                    TreeNode wirelineNode = this.createNode(zoneNode, "Run" + fpd.WirelineRun.RunNumber);

            //                    wirelineFacade = new WirelineFacade();
            //                    IList suite = wirelineFacade.get .GetAllWirelineSuites(this._sessionKey);

            //                    foreach (WirelineSuite wsuite in suite)
            //                    {
            //                        if (wsuite.ID == run.WirelineSuite.ID)
            //                        {
            //                            TreeNode suiteNode = this.createNode(wirelineNode, "Suite" + wsuite.Suite);

            //                            WellDataFacade wellFacade = new WellDataFacade();
            //                            IList well = wellFacade.GetAllWells(this._sessionKey);
                                        
            //                            foreach (Well wWell in well)
            //                            {
            //                                if (wWell.WellID == wsuite.WellID)
            //                                {
            //                                    TreeNode wellNode = this.createNode(suiteNode, wWell.WellName);
                                                
            //                                    wellFacade = new WellDataFacade();
            //                                    IList project = wellFacade.GetAllProjects(this._sessionKey);

            //                                    foreach (Project wProject in project)
            //                                    {
            //                                        if (wProject.ID == wWell.Project.ID)
            //                                        {
            //                                            TreeNode projectNode = this.createNode(wellNode, wProject.ProjectName);
            //                                            break;
            //                                        }
            //                                    }

            //                                    break;
            //                                }
            //                            }

            //                            break;
            //                        }
            //                    }

            //                }
            //            }       
            //        }
            //    }
                


                
            //}
        }

        private void tvZone_AfterCollapse(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Tag is IProject || e.Node.Tag.ToString() == RootNodeTag)
            {
                e.Node.ImageIndex = ImageIndexProject;
                e.Node.SelectedImageIndex = ImageIndexProject;
            }
        }

        private void tvZone_AfterExpand(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Tag is IProject || e.Node.Tag.ToString() == RootNodeTag)
            {
                e.Node.ImageIndex = ImageIndexProjectOpened;
                e.Node.SelectedImageIndex = ImageIndexProjectOpened;
            }
        }

        
    }
}