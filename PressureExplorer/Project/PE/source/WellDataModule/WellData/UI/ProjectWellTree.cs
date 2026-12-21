using FW.Persistence.Interface;
using Infragistics.Win.UltraWinToolbars;
using System;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using RWeb.Infrastructure.Interface;
using RWeb6.BO.WellData;
using RWeb6.FW.Persistence;
using RWeb6.UI.Windows.Base;
using log4net;
using RWeb.WellData.Interface;
using RWeb.Infrastructure.Layout;
using RWeb.Infrastructure.SharedUI.Interface;
using Microsoft.Practices.CompositeUI;

namespace RWeb6.UI.Windows.WellData
{
    public partial class ProjectWellTree : DockableUserControl, IBusinessObjectSelector, IProjectWellTree, INavigationSmartPart, ISessionKeyProvider
    {

        #region logger

        private static readonly ILog logger = LogManager.GetLogger(typeof(ProjectWellTree));

        #endregion

        #region Constants for Treeview

        private const string RootNodeName = "Projects";
        private const string RootNodeTag = "RootNode";
        //private const string ProjectNodeTag = "Project";
        //private const string WellNodeTag = "Well";

        private const int ImageIndexProject = 0;
        private const int ImageIndexProjectOpened = 1;
        private const int ImageIndexWell = 2;
        private const int ImageIndexWellSelected = 3;        

        #endregion

        #region Constants for Toolbar

        private const string ToolKeyAddProject = "Add Project";
        private const string ToolKeyEditProject = "Edit Project";
        private const string ToolKeyDeleteProject = "Delete Project";
        private const string ToolKeyAddWell = "Add Well";
        private const string ToolKeyEditWell = "Edit Well";
        private const string ToolKeyDeleteWell = "Delete Well";
        private const string ToolKeyImportProjectData = "Import Project Data";
        private const string ToolKeyImportWellData = "Import Well Data";

        #endregion

        #region Events fired by this control

        public delegate void ProjectEventHandler(object sender, WellEventArgs e);
        public event ProjectEventHandler ProjectSelected;
        public event ProjectEventHandler ProjectCancelAdding;

        public delegate void WellEventHandler(object sender, WellEventArgs e);
        public event WellEventHandler WellSelected;
        public event WellEventHandler SidetrackSelected;

        public delegate void ProjectsEventHandler();
        public event ProjectsEventHandler ProjectsFolderSelected;        

        public event EventHandler WirelineRunDeleted;

        public delegate void ImportEvent(IProject project, IWell well);
        public event ImportEvent ImportJob;

        public event EventHandler WellsDataChanged;
        public event EventHandler ProjectsDataChanged;
        public event EventHandler SuiteDataChanged;        

        #endregion

        #region Private members

        private WellDataFacade wellDataFacade;
        private static IList projects = null;
        private TreeNodeGuid contextMenuNode = null;
        private UnitSystem unitSystem = null;
        private Type level = typeof(IWell);
        private Hashtable emptyRunNodeAndItsParent = new Hashtable();
        private TreeNode selectedTreeNode;

        private bool showEmptyRun = false;
        private bool multipleSelection = false;
        private bool readOnly;

        private IWellTreeHelper wellTreeHelper = null;

        #endregion

        #region Constructor

        public ProjectWellTree()
        {
            InitializeComponent();
            if (!DesignMode)
            {
                unitSystem = UnitSystem.METRIC;
                wellDataFacade = new WellDataFacade();
                setHelpSystem();
                tvwMain.TreeViewNodeSorter = TreeViewSortNumericStringComparer.Default;
            }

        }

        #endregion

        #region Accessor

        [ServiceDependency]
        public IWellTreeHelper WellTreeHelper
        {
            set { wellTreeHelper = value; }
        }


        [Browsable(true)]
        public bool MultipleSelection
        {
            get { return multipleSelection; }
            set
            {
                if (multipleSelection != value)
                {
                    multipleSelection = value;
                }
            }
        }


        [Browsable(true), DefaultValue(false), Category("Behavior")]
        [Description("If readonly is true, the user will not be able to add or delete objects")]
        public bool ReadOnly
        {
            get { return readOnly; }
            set { readOnly = value; }
        }

        public Type Level
        {
            get { return level; }
            set { level = value; }
        }

        public bool ShowEmptyRun
        {
            get { return showEmptyRun; }
            set
            {
                showEmptyRun = value;
                StateButtonTool showEmptyRunsTool = (StateButtonTool)this.ultraToolbarsManager.Toolbars[0].Tools["ShowEmptyRuns"];
                showEmptyRunsTool.SharedProps.ToolTipText = showEmptyRun ? "Hide Empty Runs" : "Show Empty Runs";

                if (showEmptyRun)
                {
                    //reloadControls();
                }

                setEmptyRunsVisibility();
            }
        }

        public bool ShowToolbar
        {
            get 
            { 
                return ultraToolbarsManager.Visible; 
            }
            set
            {
                ultraToolbarsManager.Visible = value;
            }
        }

        #endregion

        #region Public methods

        /// <summary>
        /// Refresh TreeView.
        /// </summary>
        public void Reload()
        {
            // Get all projects
            WellDataFacade wcf = new WellDataFacade();
            projects = wcf.GetAllProjects(SessionKey);
            ObjectLoader ol = new ObjectLoader();

            // Create authorizer
            //IAuthorizer authorizer = AuthorizerFactory.GetAuthorizer();
//            CanReadWirelineData permission = null;

            // Build tree
            TreeNodeGuid mainNode = new TreeNodeGuid(RootNodeName, Guid.Empty);
            mainNode.ImageIndex = ImageIndexProject;
            mainNode.Tag = RootNodeTag;
            tvwMain.BeginUpdate();
            tvwMain.Nodes.Clear();
            emptyRunNodeAndItsParent.Clear();
            tvwMain.Nodes.Add(mainNode);

            bool doWell = true;
            bool doProject = doWell || level == typeof(Project);

            if (!doProject)
            {
                return;
            }

            foreach (Project p in projects)
            {
                ol.RefreshObject(SessionKey, p);
                TreeNodeGuid projectNode = createNode(mainNode, p.ProjectName, p, ImageIndexProject);


                if (doWell)
                {
                    // add well for this projects
                    foreach (Well w in p.Wells)
                    {
                        // create permission object to the well
                   //     permission = new CanReadWirelineData(w);

                        ol.RefreshObject(SessionKey, w);
                        try
                        {
                            //authorizer.Demand(permission);

                            TreeNodeGuid wellNode = createNode(projectNode, w.WellName, w, ImageIndexWell);

                            // Create sidetrack nodes                            
                            foreach (SideTrack sideTrack in w.SideTracks)
                            {
                                ol.RefreshObject(SessionKey, sideTrack);
                                if (sideTrack.WellType != "Main" && sideTrack.IsSideTrack && sideTrack.ParentHole.WellType == "Main")
                                {
                                    TreeNode tn = findNode(tvwMain.Nodes[0], null, null, sideTrack);
                                    if (tn == null || tn.Tag != sideTrack)
                                    {
                                        TreeNodeGuid sideTrackNode = createNode(wellNode, sideTrack.WellType, sideTrack, ImageIndexWell);
                                        createSideTrackNodes(sideTrack, sideTrackNode);
                                    }
                                }
                            }

                        }
                        catch (Exception ex)
                        {
                            logger.Error(ex.Message, ex);
                        }
                    } // foreach(Well..
                }
            }

            tvwMain.ExpandAll();
            tvwMain.EndUpdate();
        }

        private void createSideTrackNodes(SideTrack sideTrack, TreeNodeGuid node)
        {
            foreach (SideTrack st in sideTrack.SideTracks)
            {
                new ObjectLoader().RefreshObject(SessionKey, st);
                TreeNodeGuid sideTrackNode = createNode(node, st.WellType, st, ImageIndexWell);
                createSideTrackNodes(st, sideTrackNode);
            }
        }

        internal void SetSelectedNode(Project project, IWell well)
        {
            tvwMain.SelectedNode = findNode(tvwMain.Nodes[0], project, well, null);
        }

        public void SetSelectedNode(ISideTrack sideTrack)
        {
            tvwMain.SelectedNode = findNode(tvwMain.Nodes[0], null, null, sideTrack);
        }

        internal void EditProject(Project project)
        {
            ProjectEditUserControl pe = new ProjectEditUserControl(project);
            showProjectDialog(pe);
        }

        public void EditWell(Well well)
        {
            WellEditUserControl we = new WellEditUserControl(well, UnitSystem);
            showWellDialog(we);
        }

        #endregion

        #region This control event handler

        private void WirelineRunSelector_Load(object sender, EventArgs e)
        {
            if (!DesignMode)
            {
                SplashScreen.SetSplashScreenState("Wireline Run Selector");
                Reload();
                expandAllNodes();

            }
        }

        #endregion

        #region Treeview event handler

        private void tvwMain_AfterExpand(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Tag is Project || e.Node.Tag.ToString() == RootNodeTag)
            {
                e.Node.ImageIndex = ImageIndexProjectOpened;
                e.Node.SelectedImageIndex = ImageIndexProjectOpened;
            }
        }

        private void tvwMain_AfterCollapse(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Tag is Project || e.Node.Tag.ToString() == RootNodeTag)
            {
                e.Node.ImageIndex = ImageIndexProject;
                e.Node.SelectedImageIndex = ImageIndexProject;
            }
        }

        private void tvwMain_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                // selecte the node by right click on it, 
                // otherwise the context menu will show on the clicked node but it is not selected!!!
                tvwMain.SelectedNode = e.Node;
            }
            else if (e.Button == MouseButtons.Left)
            {
                if (isProjectNode(e.Node))
                {
                    BOBaseGuid project = getProject(e.Node as TreeNodeGuid);
                    wellTreeHelper.ActiveProject = project.ID;
                    wellTreeHelper.ActiveWell = Guid.Empty;
                    wellTreeHelper.ActiveSidetrack = Guid.Empty;

                    WellEventArgs w = new WellEventArgs();
                    w.ProjectID = ((IProject) project).ID;
                    w.WellID = Guid.Empty;                    
                    w.SideTrackID = Guid.Empty;

                    _presenter.OnProjectSelected(w);
                }
                else if (isWellNode(e.Node))
                {
                    Well well = getWell(e.Node as TreeNodeGuid);
                    wellTreeHelper.ActiveProject = ((BOBaseGuid)well.Project).ID;
                    wellTreeHelper.ActiveWell = well.ID;
                    wellTreeHelper.ActiveSidetrack = well.GetMainSideTrack().ID;

                    WellEventArgs w = new WellEventArgs();
                    w.WellID = well.ID;
                    w.ProjectID = well.Project.ID;
                    w.SideTrackID = well.GetMainSideTrack().ID;

                    _presenter.OnWellSelected(w);
                }
                else if (isSideTrackNode(e.Node))
                {
                    SideTrack sideTrack = getSideTrack(e.Node as TreeNodeGuid);
                    wellTreeHelper.ActiveProject = ((BOBaseGuid)sideTrack.Well.Project).ID;
                    wellTreeHelper.ActiveWell = ((BOBaseGuid) sideTrack.Well).ID;
                    wellTreeHelper.ActiveSidetrack = sideTrack.ID;

                    WellEventArgs w = new WellEventArgs();
                    w.WellID = sideTrack.Well.ID;
                    w.ProjectID = sideTrack.Well.Project.ID;
                    w.SideTrackID = sideTrack.ID;

                    _presenter.OnSidetrackSelected(w);
                }
                else
                {
                    OnProjectsFolderSelected();
                }
            }
        }

        #endregion

        #region WellEdit & ProjectEdit event handler

        private void Well_WellDeleting(object sender, WellCancelEventArgs e)
        {
        }

        private void Project_ProjectDeleting(object sender, ProjectCancelEventArgs e)
        {
        }

        private void Well_WellDeleted(object sender, EventArgs e)
        {
            OnWirelineRunDeleted();
        }

        #endregion

        #region Utility

        private TreeNode findNode(TreeNode treeNode, Project project, IWell well, ISideTrack sideTrack)
        {
            foreach (TreeNode tn in treeNode.Nodes)
            {
                if (tn.Tag  as Project == project && well == null)
                {
                    selectedTreeNode = tn;
                }
                if (tn.Tag == well)
                {
                    selectedTreeNode = tn;
                }
                if (tn.Tag == sideTrack)
                {
                    selectedTreeNode = tn;
                }
                findNode(tn, project, well, sideTrack);
            }
            return selectedTreeNode;
        }

        private TreeNodeGuid createNode(TreeNodeGuid parentNode, string text, BOBaseGuid tag, int imageIndex)
        {
            TreeNodeGuid node = new TreeNodeGuid(text, tag.ID);
            parentNode.Nodes.Add(node);
            node.Tag = tag;
            node.ImageIndex = imageIndex;
            node.SelectedImageIndex = imageIndex;

            return node;
        }

        /*private bool checkBussinessObjectEmpty(BOBaseGuid businessObj)
        {

            SideTrack sideTrack = businessObj as SideTrack;
            if (sideTrack != null)
            {                
                return sideTrack.WirelineSuites.Count == 0;
            }

            Project prj = businessObj as Project;
            if (prj != null)
            {                
                return prj.Wells.Count == 0;
            }

            Well well = businessObj as Well;
            if (well != null)
            {                
                return well.SideTracks.Count == 0;
            }

            return false;
        }*/

        public void expandAllNodes()
        {
            tvwMain.ExpandAll();
        }

        /*/// <summary>
        /// Check node recursively
        /// </summary>
        /// <param name="node"></param>
        private void checkChildNodes(TreeNode node, bool check, bool withEvent)
        {
            if (node.Checked != check)
            {
                node.Checked = check;
            }

            if (node.Nodes.Count > 0)
            {
                for (int i = 0; i < node.Nodes.Count; i++)
                {
                    checkChildNodes(node.Nodes[i], check, withEvent);
                }
            }
        }

        private TreeNodeGuid findChildNode(TreeNodeGuid node, Guid id)
        {
            if (node == null)
            {
                return null;
            }

            for (int i = 0; i < node.Nodes.Count; i++)
            {
                if (((TreeNodeGuid)node.Nodes[i]).ID == id)
                {
                    return (TreeNodeGuid)node.Nodes[i];
                }
            }
            return null;
        }*/

        /*private void checkAllNodes()
        {
            checkChildNodes(tvwMain.Nodes[0], true, false);
        }

        private void uncheckAllNodes()
        {
            checkChildNodes(tvwMain.Nodes[0], false, false);
        }

        private void checkParentNodes(TreeNode node)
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
        }*/

        private void setEmptyRunsVisibility()
        {
            tvwMain.BeginUpdate();
            foreach (TreeNodeGuid n in emptyRunNodeAndItsParent.Keys)
            {
                if (!ShowEmptyRun)
                {
                    if (n.Parent != null)
                        n.Remove();
                }
                else
                {
                    if (n.Parent == null)
                        ((TreeNodeGuid)emptyRunNodeAndItsParent[n]).Nodes.Add(n);
                }

            }
            tvwMain.EndUpdate();
        }

        #endregion

        #region IBusinessObjectSelector Members

        public BOBase SelectedObject
        {
            get
            {

                if (tvwMain.SelectedNode == null)
                {
                    return null;
                }

                WellDataFacade wdf = new WellDataFacade();

                Guid id = ((TreeNodeGuid)tvwMain.SelectedNode).ID;

                if (level == typeof(Project))
                {
                    if (!(tvwMain.SelectedNode.Tag is Project))
                    {
                        return null;
                    }
                    return wdf.GetProjectByID(SessionKey, id) as BOBase;
                }
                else if (level == typeof(IWell))
                {
                    if (!(tvwMain.SelectedNode.Tag is IWell))
                    {
                        return null;
                    }
                    return wdf.GetWellByID(SessionKey, id) as BOBase;
                }
                else if (level == typeof(ISideTrack))
                {
                    if (!(tvwMain.SelectedNode.Tag is ISideTrack))
                    {
                        return null;
                    }
                    return wdf.GetSideTrackByID(SessionKey, id) as BOBase;
                }

                return null;
            }
        }

        public void Init()
        {
            if (tvwMain.Nodes.Count == 0)
            {
                Reload();
            }
        }

        #endregion

        #region UltraToolbars event handler

        private void ultraToolbarsManager_BeforeToolDropdown(object sender, Infragistics.Win.UltraWinToolbars.BeforeToolDropdownEventArgs e)
        {
            if (ReadOnly)
            {
                e.Cancel = true;
                return;
            }

            if (!(isProjectNode(tvwMain.SelectedNode) || isWellNode(tvwMain.SelectedNode) || isRootNode(tvwMain.SelectedNode)))
            {
                e.Cancel = true;
                return;
            }

            contextMenuNode = (TreeNodeGuid)tvwMain.SelectedNode;
            manageContextMenu();
        }

        private void manageContextMenu()
        {
            PopupMenuTool contextMenu = (PopupMenuTool)ultraToolbarsManager.Tools["ContextMenu"];
            contextMenu.Tools.Clear();

            contextMenu.SharedProps.Enabled = false;
                
        }

        private void ultraToolbarsManager_ToolClick(object sender, Infragistics.Win.UltraWinToolbars.ToolClickEventArgs e)
        {
            switch (e.Tool.Key)
            {
                case ToolKeyAddProject:
                    addProject();
                    break;
                case ToolKeyEditProject:
                    Project project = getProject(contextMenuNode);
                    EditProject(project);
                    break;
                case ToolKeyDeleteProject:
                    deleteProject();
                    break;
                case ToolKeyImportProjectData:
                    importDataToProject();
                    break;
                case ToolKeyAddWell:
                    addWell();
                    break;
                case ToolKeyEditWell:
                    Well well = getWell(contextMenuNode);
                    EditWell(well);
                    break;
                case ToolKeyDeleteWell:
                    deleteWell();
                    break;
                //case ToolKeyImportWellData:
                //    importDataToWell();
                //    break;        
            }

        }
        
        #endregion

        #region Event broadcaster

        protected void OnWirelineRunSelected(TreeNodeGuid node)
        {

        }

        protected void OnWirelineRunNodeBeforeUncheck(TreeViewCancelEventArgs e)
        {

        }

        private void OnProjectsDataChanged()
        {
            if (ProjectsDataChanged != null)
                ProjectsDataChanged(this, new EventArgs());
        }

        protected void OnWellsDataChanged()
        {
            if (WellsDataChanged != null)
                WellsDataChanged(this, new EventArgs());
        }

        protected void OnSuiteDataChanged()
        {
            if (SuiteDataChanged != null)
                SuiteDataChanged(this, new EventArgs());
        }

        private void OnWirelineRunDeleted()
        {
            if (WirelineRunDeleted != null)
                WirelineRunDeleted(this, new EventArgs());
        }

        #endregion

        #region Context-sensitive help

        private void setHelpSystem()
        {

        }

        #endregion

        #region Add, edit, delete projects & wells

        private void addProject()
        {
            ProjectEditUserControl pe = new ProjectEditUserControl(true);
            showProjectDialog(pe);
            //OnProjectsFolderSelected();
        }

        private void deleteProject()
        {
            Project p = getProject(contextMenuNode);

            if (p == null)
                return;

            using (ProjectEditUserControl pe = new ProjectEditUserControl())
            {
                pe.ProjectDeleting += Project_ProjectDeleting;
                pe.ProjectDeleted += Well_WellDeleted;
                if (pe.DeleteProject(p))
                {
                    //reloadControls();
                    Reload();
                }
                pe.ProjectDeleting -= Project_ProjectDeleting;
                pe.ProjectDeleted -= Well_WellDeleted;
            }
        }

        private void showProjectDialog(ProjectEditUserControl projectEditUserControl)
        {
            projectEditUserControl.ProjectDeleting += Project_ProjectDeleting;
            projectEditUserControl.ProjectDeleted += Well_WellDeleted;

            if (projectEditUserControl.ShowDialog() == DialogResult.OK)
                OnProjectsDataChanged();
            new ProjectEdit(projectEditUserControl).ShowDialog();

            //reloadControls();
            Reload();

            projectEditUserControl.ProjectDeleting -= Project_ProjectDeleting;
            projectEditUserControl.ProjectDeleted -= Well_WellDeleted;
            projectEditUserControl.Dispose();
        }

        private Project getProject(TreeNodeGuid node)
        {
            Project project = null;
            if (isProjectNode(node))
            {
                project = wellDataFacade.GetProjectByID(SessionKey, node.ID) as Project;
            }
            return project;
        }

        private bool isProjectNode(TreeNode node)
        {
            if (node != null)
                return node.Tag is Project;

            return false;
        }

        private void importDataToProject()
        {
            if (ImportJob != null)
                ImportJob(getProject(contextMenuNode), null);
        }

        private void addWell()
        {
            Project project = null;

            if (contextMenuNode.Tag is Project)
                project = getProject(contextMenuNode);
            else if (contextMenuNode.Tag is IWell)
                project = ((Well)contextMenuNode.Tag).Project as Project;

            WellEditUserControl we = new WellEditUserControl(true, project, UnitSystem);
            showWellDialog(we);
        }

        private void deleteWell()
        {
            IWell well = getWell(contextMenuNode);

            if (well == null)
                return;

            //Why are we deleting a well by instantiating well edit user control??????
            using (WellEditUserControl we = new WellEditUserControl(UnitSystem))
            {
                we.WellDeleting += Well_WellDeleting;
                we.WellDeleted += Well_WellDeleted;
                if (we.DeleteWell(well))
                {
                    //reloadControls();
                    Reload();
                }
                we.WellDeleting -= Well_WellDeleting;
                we.WellDeleted -= Well_WellDeleted;
            }
        }

        private void showWellDialog(WellEditUserControl wellEditUserControl)
        {
            wellEditUserControl.WellDeleting += Well_WellDeleting;
            wellEditUserControl.WellDeleted += Well_WellDeleted;

            if (wellEditUserControl.ShowDialog() == DialogResult.OK)
                OnWellsDataChanged();
            new WellEdit(wellEditUserControl).ShowDialog();

            //reloadControls();
            Reload();

            wellEditUserControl.WellDeleting -= Well_WellDeleting;
            wellEditUserControl.WellDeleted -= Well_WellDeleted;
            wellEditUserControl.Dispose();
        }

        private Well getWell(TreeNodeGuid node)
        {
            Well well = null;
            if (isWellNode(node))
            {
                well = wellDataFacade.GetWellByID(SessionKey, node.ID) as Well;
            }
            return well;
        }

        private SideTrack getSideTrack(TreeNodeGuid node)
        {
            SideTrack sideTrack = null;
            if (isSideTrackNode(node))
            {
                sideTrack = wellDataFacade.GetSideTrackByID(SessionKey, node.ID) as SideTrack;
            }
            return sideTrack;
        }

        private bool isWellNode(TreeNode node)
        {
            if (node != null)
                return node.Tag is IWell;
            return false;
        }

        private bool isSideTrackNode(TreeNode node)
        {
            if (node != null)
                return node.Tag is ISideTrack;
            return false;
        }

        private void importDataToWell()
        {
            //if (ImportJob != null)
            //    ImportJob(getWell(contextMenuNode).Project, getWell(contextMenuNode));
        }

        private bool isRootNode(TreeNode node)
        {
            if (node != null)
                return node.Tag.ToString() == RootNodeTag;
            return false;
        }

        #endregion

        #region Event Handlers

        internal void OnProjectSelected(IProject project)
        {
            if (ProjectSelected != null)
            {
                WellEventArgs e = new WellEventArgs();
                e.ProjectID = project.ID;
                ProjectSelected(project, e);
            }
        }

        protected void OnWellSelected(IWell well)
        {
            if (WellSelected != null)
            {
                WellEventArgs e = new WellEventArgs();
                e.WellID = well.ID;
                WellSelected(well, e);
            }
        }

        protected void OnSidetrackSelected(ISideTrack sideTrack)
        {
            if (SidetrackSelected != null)
            {
                WellEventArgs e = new WellEventArgs();
                e.SideTrackID = sideTrack.ID;
                SidetrackSelected(sideTrack, e);
            }
        }

        protected void OnProjectsFolderSelected()
        {
            if (ProjectsFolderSelected != null)
            {
                ProjectsFolderSelected();
            }
        }

        protected void OnProjectCancelAdding()
        {
            if (ProjectCancelAdding != null)
            {
                WellEventArgs e = new WellEventArgs();
                ProjectCancelAdding(new object(), e);
            }
        }

        #endregion


        #region ILeftSmartPart Members

        public void Activate()
        {
            //TODO: Refresh this smartpart.
        }

        #endregion

        public string SessionKey
        {
            get { return _presenter.SessionKey; }
        }
    }
}
