using System.Collections.Generic;
using FW.Persistence.Interface;
using Infragistics.Win.UltraWinToolbars;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using RWeb.Infrastructure.Module.Constants;
using RWeb.Wireline.Interface;
using RWeb6.BO.WellData;
using RWeb6.BO.Wireline;
using RWeb6.FW.Persistence;
using RWeb6.UI.Windows.WellData;
using RWeb6.UI.Windows.Base;
using log4net;
using RWeb.WellData.Interface;
using RWeb.Infrastructure.Interface;
using Microsoft.Practices.CompositeUI;
using Microsoft.Practices.CompositeUI.EventBroker;
using Microsoft.Practices.CompositeUI.SmartParts;
using RWeb6.FW.Administration;
using RWeb.Infrastructure.Interface.Services;
using RWeb6.BO.LogData;



using RWeb.Infrastructure.Security.RWeb6Security;   //ARS-20120515 ex ARS-20120430


namespace RWeb.Wireline.UI
{
    public partial class WirelineRunSelector : UserControl, IBusinessObjectSelector
    {
        #region logger
        private static readonly ILog logger = LogManager.GetLogger(typeof(WirelineRunSelector));
        #endregion

        #region Constants for Treeview

        private const string RootNodeName = "Projects";
        private const string RootNodeTag = "RootNode";

        private const int ImageIndexProject = 0;
        private const int ImageIndexProjectOpened = 1;
        private const int ImageIndexWell = 2;
        private const int ImageIndexSuite = 4;
        private const int ImageIndexDataRun = 6;
        private const int ImageIndexMainRun = 7;
        private const int ImageIndexEmptyDataRun = 8;
        private const int ImageIndexCross = 9;

        private readonly Color EMPTY_WIRELINERUN_NODE_FORECOLOR = Color.Gray;
        private readonly Color WIRELINERUN_NODE_FORECOLOR = Color.Green;
        private const string MAIN_WIRELINERUN_TOOLTIP = "Primary Wireline Run";
        private const string MAIN_LWDRUN_TOOLTIP = "Primary LWD Run"; //YFC 20260408 Add for LWD


        #endregion

        #region Constants for Toolbar

        private const string ToolKeyContextMenu = "ContextMenu";
        private const string ToolKeyAddProject = "Add Project";
        private const string ToolKeyEditProject = "Edit Project";
        private const string ToolKeyDeleteProject = "Delete Project";
        private const string ToolKeyAddWell = "Add Well";
        private const string ToolKeyEditWell = "Edit Well";
        private const string ToolKeyDeleteWell = "Delete Well";
        private const string ToolKeyAddRun = "Add Run";
        private const string ToolKeyEditRun = "Edit Run";
        private const string ToolKeyDeleteRun = "Delete Run";
        private const string ToolKeyAddSuite = "Add Suite";
        private const string ToolKeyEditSuite = "Edit Suite";
        private const string ToolKeyDeleteSuite = "Delete Suite";
        private const string ToolKeyShowEmptyRuns = "ShowEmptyRuns";
        private const string ToolKeyImportProjectData = "Import Project Data";
        private const string ToolKeyImportWellData = "Import Well Data";

        //YFC20260216 == Add Tool key for Tool Data
        //private const string ToolKeyAddToolData = "Add Tool Data";
        private const string ToolKeyEditToolData = "Tool Data";
        //private const string ToolKeyLWDAddRun = "Add LWD Run";
        //private const string ToolKeyLWDEditRun = "Edit LWD Run";
        //private const string ToolKeyLWDDeleteRun = "Delete LWD Run";
        private const string ToolKeyLWDEditToolData = "LWD Tool Data";

       

        private const string ToolKeyViewWellCaption = "View Well...";
        private const string ToolKeyViewSuiteCaption = "View Suite...";
        private const string ToolKeyViewRunCaption = "View Run...";

        private const string sLWD = "LWD";
        private const string sWIRELINE = "Wireline";
        private const string sSUITE = "Suite ";
        private const string sRUN = "Run ";

        #endregion

        #region Events fired by this control

        public delegate void WirelineRunEventHandler(Object sender, WirelineRunEventArgs e);
        public delegate void WirelineRunCancelEventHandler(Object sender, WirelineRunCancelEventArgs e);

        public event WirelineRunEventHandler WirelineRunSelected;
        public event WirelineRunEventHandler WirelineRunUnselected;

        public delegate void LWDRunEventHandler(Object sender, LWDRunEventArgs e); //YFC 20260309 Add Event for LWD

        public event LWDRunEventHandler LWDRunSelected; //YFC 20260309 Add Event for LWD
        public event LWDRunEventHandler LWDRunUnselected; //YFC 20260309 Add Event for LWD

        
        public event WirelineRunCancelEventHandler WirelineRunDeleting;
        public event EventHandler WirelineRunDeleted;

        //public event WirelineRunEventHandler WirelineRunColorChanged;

        public delegate void ImportEvent(IProject project, IWell well);
        public event ImportEvent ImportJob;

        public event WirelineRunCancelEventHandler WirelineRunNodeBeforeUncheck;
        public event EventHandler WellUpdated;
        public event EventHandler ProjectUpdated;

        public event EventHandler<EventArgs<object>> WirelineRunNodeClick;

        public event EventHandler WirelineRunExceuteAdded;

        public event WirelineRunEventHandler WirelineSuiteAfterEdit;
        public event WirelineRunEventHandler WirelineRunAfterEdit;
        public event WirelineRunEventHandler WirelineRunAfterEditExd; //YFC 20140414

        //public event LWDRunEventHandler LWDRunAfterEditExd; //YFC 20260309 == Add LWD Event

        #endregion

        #region Private members

        private readonly WirelineFacade wirelineFacade;
        private readonly WellDataFacade wellDataFacade;
        private IList projects; 
        private readonly IList wirelineRuns = new ArrayList();
        private TreeNodeGuid contextMenuNode;

        private Type level = typeof(WirelineRun);
        private Type level1 = typeof(LWDRun);
        private WirelineRun mainRun;
        private LWDRun mainLWDRun; //YFC 20260309 == Add main Run for LWD
        private TreeNode mainRunNode;
        private readonly Hashtable emptyRunNodeAndItsParent = new Hashtable();
        private TreeNode selectedTreeNode;
        private object objToCheck;
                
        private bool showEmptyRun = true;
        private bool multipleSelection = true;
        private bool addOnly;
        //private bool canWrite = true;

        private UnitSystem unitSystem;
        private IBridgeService bridgeService;
        private WorkItem workItem;
        private bool isCancel;
        //private ISession session;
        //private ITransaction transaction;
        private readonly CommandFactory commandFactory = new CommandFactory();

        private RWeb5SecurityFacade objSecFacade = new RWeb5SecurityFacade(); //ARS-20120515 ex ARS-20120430

        #endregion

        #region Constructor
        public WirelineRunSelector()
        {
            InitializeComponent();
            tvwMain.CheckBoxes = multipleSelection;

            //toolsManager = WorkItem.RootWorkItem.Items.Get("ChartToolBarToolsManager");
            
            

             //ChartToolBarToolsManager toolsManager;
            
            //this. .PlusTreeView += wirelineSelector_PlusTreeView;
            //this.MinusTreeView += wirelineSelector_MinusTreeView;

            //CreatePanelAndButton();

            if (!DesignMode)
            {
                SetWirelineRunPanel();
                unitSystem = UnitSystem.METRIC;
                wirelineFacade = new WirelineFacade();
                wellDataFacade = new WellDataFacade();
                //tvwMain.TreeViewNodeSorter =  TreeViewSortNumericStringComparer.Default; YFC20260217 Remark Sorting Tree
            }
            tvwMain.CollapseAll();

            
        }

        

        //public WirelineRunSelector(string typeTreeView)
        //{
        //    InitializeComponent();

        //    if (typeTreeView == "Minus")
        //        tvwMain.CollapseAll();
        //    else
        //        tvwMain.ExpandAll();
        //}

        //public void PlusTreeView()
        //{
        //    tvwMain.CollapseAll();
        //}

        //public void MinusTreeView()
        //{
        //    tvwMain.ExpandAll();
        //}

        //private void CreatePanelAndButton()
        //{
        //    // =====================================
        //    // 1. BUAT PANEL
        //    // =====================================
        //    Panel panel1 = new Panel();

        //    panel1.Name = "panel1";

        //    panel1.Dock = DockStyle.Fill;

        //    panel1.BorderStyle = BorderStyle.FixedSingle;


        //    // Tambahkan Panel ke Form
        //    this.Controls.Add(panel1);


        //    // =====================================
        //    // 2. BUAT BUTTON
        //    // =====================================
        //    Button btnSave = new Button();

        //    btnSave.Name = "btnSave";

        //    btnSave.Text = "Simpan";

        //    btnSave.Width = 100;

        //    btnSave.Height = 35;


        //    // Posisi paling bawah sebelah kanan
        //    btnSave.Left = panel1.ClientSize.Width - btnSave.Width - 10;

        //    btnSave.Top = panel1.ClientSize.Height - btnSave.Height - 10;


        //    // Tetap di bawah kanan ketika Panel di resize
        //    btnSave.Anchor =
        //        AnchorStyles.Bottom |
        //        AnchorStyles.Right;


        //    // Tambahkan Button ke Panel
        //    panel1.Controls.Add(btnSave);


        //    // Event Click
        //    btnSave.Click += new EventHandler(btnSave_Click);
        //}

        //private void btnSave_Click(object sender, EventArgs e)
        //{
        //    MessageBox.Show("Button diklik");
        //}

        #endregion

        #region Accessor

        public IBridgeService BridgeService
        {
            set
            {
                bridgeService = value;
            }
        }
        public WorkItem WorkItem
        {
            get { return workItem; }
            set
            {
                workItem = value;
            }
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
                    tvwMain.CheckBoxes = multipleSelection;
                }
            }
        }
        public TreeNodeGuid ContextMenuNode
        {
            get { return contextMenuNode; }
            set { contextMenuNode = value; }
        }
        public UnitSystem UnitSystem
        {
            get { return unitSystem; }
            set { unitSystem = value; }
        }

        public WirelineRun[] SelectedWirelineRuns
        {
            get
            {
                // TODO: handle for checkboxes tree
                WirelineRun[] selected;
                if (!MultipleSelection)
                {
                    if (tvwMain.SelectedNode == null)
                    {
                        selected = new WirelineRun[0];
                    }
                    else
                    {
                        if (tvwMain.SelectedNode.Tag is WirelineRun)
                        {
                            selected = new WirelineRun[1];
                            selected[0] = wirelineFacade.GetWirelineRunByID(getSessionKey(), ((TreeNodeGuid)tvwMain.SelectedNode).ID);
                        }
                        else
                        {
                            selected = new WirelineRun[0];
                        }
                    }
                }
                else
                {
                    wirelineRuns.Clear();
                    GetSelectedWirelineRun(tvwMain.Nodes[0]);
                    selected = new WirelineRun[wirelineRuns.Count];
                    for (int i = 0; i < wirelineRuns.Count; i++)
                    {
                        selected[i] = (WirelineRun)wirelineRuns[i];
                    }

                }
                return selected;
            }
        }

        

        [Browsable(true), DefaultValue(false), Category("Behavior")]
        [Description("If addonly is true, the user will only able to add objects")]
        public bool AddOnly
        {
            get { return addOnly; }
            set { addOnly = value; }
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
                if (showEmptyRun != value)
                {
                    showEmptyRun = value;

                    if (showEmptyRun)
                    {
                        ReloadControls();
                    }

                    setEmptyRunsVisibility();
                }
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

        public object ObjToCheck
        {
            get { return objToCheck; }
            set { objToCheck = value; }
        }

        #endregion

        #region Public methods

        public static void SortNodes(TreeNodeCollection nodes,Comparison<TreeNode> comparison)
        {
            // Salin manual ke List<TreeNode>
            List<TreeNode> list = new List<TreeNode>();
            foreach (TreeNode node in nodes)
            {
                list.Add(node);
            }

            // Sort pakai Comparison<TreeNode>
            list.Sort(comparison);

            // Masukkan kembali ke TreeNodeCollection
            nodes.Clear();
            foreach (TreeNode node in list)
            {
                nodes.Add(node);
            }
        }


        private  void SortByTagProperty(TreeNode parent)
        {
            if (parent == null || parent.Nodes.Count == 0)
                return;

            tvwMain.BeginUpdate ();

            SortNodes(parent.Nodes, delegate(TreeNode a, TreeNode b){return string.Compare(a.Text,b.Text,StringComparison.CurrentCultureIgnoreCase);});

            tvwMain.EndUpdate();
        }

        private WirelineRun includeWirelineRun(LWDRun lwd)
        {
            WirelineRun wr = new WirelineRun();
            wr.ID = lwd.ID;
            wr.RunNumber = Convert.ToString(lwd.RunNo);
            wr.Comments = lwd.Comments;
            wr.ToolString = lwd.ToolStringDesc;
            wr.RunType = sLWD;
            wr.LWDRun = lwd;

            return wr;
        }


        public TreeView Tree
        {
            get
            {
                return tvwMain;
            }
        }

        /// <summary>
        /// Refresh TreeView.
        /// </summary>
        public void Reload()
        {
            //handled session closing, to force tree refresh.
            //known bug for MS Access, Jet Driver and NHibernate 1.0.4.0
            SessionManager.GetInstance().CloseSession(getSessionKey());
            
            // Get all projects
            WellDataFacade wcf = new WellDataFacade();
            projects = wcf.GetAllProjects(getSessionKey());
            ObjectLoader ol = new ObjectLoader();

            // Build tree
            TreeNodeGuid mainNode = new TreeNodeGuid(RootNodeName, Guid.Empty);
            mainNode.ImageIndex = ImageIndexProject;
            mainNode.Tag = RootNodeTag;
            tvwMain.BeginUpdate();
            tvwMain.Nodes.Clear();
            emptyRunNodeAndItsParent.Clear();
            tvwMain.Nodes.Add(mainNode);

            //bool doLWDRun = level1 == typeof(LWDRun);
            bool doWirelineRun = level == typeof(WirelineRun);
            bool doWirelineSuite = doWirelineRun || level == typeof(WirelineSuite);
            bool doWell = doWirelineSuite || level == typeof(IWell);
            bool doProject = doWell || level == typeof(IProject);

            if (!doProject)
            {
                return;
            }


            BOBaseGuid objectNote = null;
            TreeNodeGuid wirelineNote = null;
            TreeNodeGuid lwdNote = null;
            //TreeNodeGuid sidetracksNote = null;
            foreach (IProject p in projects)
            {
                ol.RefreshObject(getSessionKey(), p as BOBase);
                TreeNodeGuid projectNode = createNode(mainNode, p.ProjectName, p as BOBaseGuid, ImageIndexProject);
                

                foreach (IWell w in p.Wells)
                {
                    ol.RefreshObject(getSessionKey(), w as BOBase);
                    TreeNodeGuid wellNode = createNode(projectNode, w.WellName, w as BOBaseGuid, ImageIndexWell);
                    TreeNodeGuid wellBeforeNode = wellNode;

                    objectNote = new BOBaseGuid();
                    objectNote.ID = Guid.NewGuid ();
                    //YFC20260217 == Add for Wireline and LWD Tree
                    wirelineNote = createNode(wellNode, sWIRELINE, objectNote, ImageIndexWell);
                    lwdNote = createNode(wellNode, sLWD, objectNote, ImageIndexWell);
                    
                    Guid sitetrackParentId = Guid.Empty;
                    //int loop = 0;
                    foreach (ISideTrack st in w.SideTracks)
                    {
                        ol.RefreshObject(getSessionKey(), st as BOBase);
                        if (st.IsSideTrack == false)
                        {
                            sitetrackParentId = (Guid)st.ID;
                            foreach (WirelineSuite ws in wirelineFacade.GetAllWirelineSuitesBySideTrack(getSessionKey(), st))
                            {
                                ol.RefreshObject(getSessionKey(), ws);
                                //TreeNodeGuid suiteNode = createNode(wellNode, "Suite " + ws.Suite, ws, ImageIndexSuite);
                                TreeNodeGuid suiteNode = createNode(wirelineNote, sSUITE  + ws.Suite, ws, ImageIndexSuite);
                                foreach (WirelineRun wr in ws.WirelineRuns)
                                {
                                    ol.RefreshObject(getSessionKey(), wr);
                                    TreeNodeGuid runWirelineNode = createNode(suiteNode, sRUN  + wr.RunNumber, wr, ImageIndexDataRun);
                               }
                            }
                            SortByTagProperty(wirelineNote);

                            //YFC20260217 dd for LWD Tree
                            foreach (LWDRun lwd in wirelineFacade.GetAllLWDRunBySideTrack(getSessionKey(), st))
                            {
                                
                                WirelineRun wr = new WirelineRun();
                                wr = includeWirelineRun(lwd);
                            
                                ol.RefreshObject(getSessionKey(), wr);
                                TreeNodeGuid runLWDNode = createNode(lwdNote, sRUN  + wr.RunNumber, wr, ImageIndexDataRun);
                            }
                            SortByTagProperty(lwdNote);
                            
                        }
                        else
                        {
                            if (sitetrackParentId == st.ParentHole.ID)
                            {
                                TreeNodeGuid wellChildNode = createNode(wellNode, st.WellType, st as BOBaseGuid, ImageIndexWell);
                                wirelineNote = createNode(wellChildNode, sWIRELINE, objectNote, ImageIndexWell);
                                lwdNote = createNode(wellChildNode, sLWD, objectNote, ImageIndexWell);

                                SortByTagProperty(wellChildNode);
                                foreach (WirelineSuite ws in wirelineFacade.GetAllWirelineSuitesBySideTrack(getSessionKey(), st))
                                {
                                    ol.RefreshObject(getSessionKey(), ws);
                                    TreeNodeGuid suiteNode = createNode(wirelineNote, sSUITE  + ws.Suite, ws, ImageIndexSuite);
                                    foreach (WirelineRun wr in ws.WirelineRuns)
                                    {
                                        ol.RefreshObject(getSessionKey(), wr);
                                        TreeNodeGuid runWirelineNode = createNode(suiteNode, sRUN  + wr.RunNumber, wr, ImageIndexDataRun);
                                    }
                                }
                                SortByTagProperty(wirelineNote);

                                //YFC20260217 dd for LWD Tree
                                foreach (LWDRun lwd in wirelineFacade.GetAllLWDRunBySideTrack(getSessionKey(), st))
                                {
                                    WirelineRun wr = new WirelineRun();
                                    wr = includeWirelineRun(lwd);
                           
                                    ol.RefreshObject(getSessionKey(), wr);
                                    TreeNodeGuid runLWDNode = createNode(lwdNote, sRUN  + wr.RunNumber, wr, ImageIndexDataRun);
                                }
                                SortByTagProperty(lwdNote);

                                wellBeforeNode = wellChildNode;
                            }
                            else
                            {
                                objectNote = new BOBaseGuid();
                                objectNote.ID = Guid.NewGuid();

                                TreeNodeGuid wellChildNode = createNode(wellBeforeNode, st.WellType, st as BOBaseGuid, ImageIndexWell);
                                wirelineNote = createNode(wellChildNode, sWIRELINE, objectNote, ImageIndexWell);
                                lwdNote = createNode(wellChildNode, sLWD, objectNote, ImageIndexWell);

                                SortByTagProperty(wellChildNode);
                                foreach (WirelineSuite ws in wirelineFacade.GetAllWirelineSuitesBySideTrack(getSessionKey(), st))
                                {
                                    ol.RefreshObject(getSessionKey(), ws);
                                    TreeNodeGuid suiteNode = createNode(wirelineNote, sSUITE  + ws.Suite, ws, ImageIndexSuite);
                                    foreach (WirelineRun wr in ws.WirelineRuns)
                                    {
                                        ol.RefreshObject(getSessionKey(), wr);
                                        TreeNodeGuid runWirelineNode = createNode(suiteNode, sRUN  + wr.RunNumber, wr, ImageIndexDataRun);
                                    }
                                }
                                SortByTagProperty(wirelineNote);

                                //YFC20260217 dd for LWD Tree
                                foreach (LWDRun lwd in wirelineFacade.GetAllLWDRunBySideTrack(getSessionKey(), st))
                                {
                                    WirelineRun wr = new WirelineRun();
                                    wr = includeWirelineRun(lwd);
                       
                                    ol.RefreshObject(getSessionKey(), wr);
                                    TreeNodeGuid runLWDNode = createNode(lwdNote, sRUN  + wr.RunNumber, wr, ImageIndexDataRun);
                                }
                                SortByTagProperty(lwdNote);
                            }
                        }

                        SortByTagProperty(wellNode);
                    }

                    if (wirelineNote.Nodes.Count == 0)
                        wirelineNote.Remove();
                    
                    if (lwdNote.Nodes.Count == 0)
                        lwdNote.Remove();
                }
                
                SortByTagProperty(lwdNote);
            }

            //YFC 20140217
            expandProjectNodes();

            tvwMain.EndUpdate();


            //MessageBox.Show("Jumlah Root Node : " + tvwMain.Nodes.Count.ToString());

            //_tree = tvwMain;
        }

        public void SetSelectedRuns(IList<Guid> selectedWirelineRuns)
        {
            WirelineRun[] wr = null;
            if (selectedWirelineRuns.Count > 0)
            {
                wr = new WirelineRun[selectedWirelineRuns.Count];
                for(int i = 0; i < selectedWirelineRuns.Count; i++)
                {
                    Guid runID = selectedWirelineRuns[i];
                    wr[i] = wirelineFacade.GetWirelineRunByID(getSessionKey(), runID);
                }
            }

            SetSelectedWirelineRuns(wr);
        }

        private bool canWriteWell(IWell well)
        {
            return objSecFacade.CanWriteWell(getSessionKey(), well);
        }

        public void SetSelectedWirelineRuns(WirelineRun[] selectedWirelineRuns)
        {
            tvwMain.BeforeCheck -= tvwMain_BeforeCheck;

            uncheckAllNodes();
            if (selectedWirelineRuns != null)
            {
                for (int i = 0; i < selectedWirelineRuns.Length; i++)
                {
                    checkWirelineRunNode(selectedWirelineRuns[i]);
                }
            }

            tvwMain.BeforeCheck += tvwMain_BeforeCheck;
        }

        private static void expandParentNodes(TreeNode node)
        {
            while (node.Parent != null)
            {
                if (!node.Parent.IsExpanded)
                {
                    node.Parent.Expand();
                }
                node = node.Parent;
            }
        }


        //YFC 20140403
        //Refresh data di treeview run and pretest data
        public void SelectWirelineRun(WirelineRun run)
        {
            tvwMain.BeforeCheck -= tvwMain_BeforeCheck;
            TreeNodeGuid node = this.checkWirelineRunNode(run);

            if (node != null)
            {
                TreeNode tn = node;
                expandParentNodes(tn);
            }
            
            tvwMain.BeforeCheck += tvwMain_BeforeCheck;

            if (node != null)
            {
                this.OnWirelineRunSelected(node);
            }

        }

        //YFC 20140403
        private TreeNodeGuid checkWirelineRunNode(WirelineRun run)
        {
            TreeNodeGuid node = findNode(run);
            if (node != null)
            {
                node.Checked = true;
                checkParentNodes(node);
            }

            return node;
        }

        public void SetMainRun(WirelineRun wirelineRun)
        {
            // reset the color of the last main run
            TreeNodeGuid mainRunNode;

            if (mainRun != null)
            {
                mainRunNode = findNode(mainRun);
                if (mainRunNode != null)
                {
                    mainRunNode.ImageIndex = ImageIndexDataRun;
                    mainRunNode.SelectedImageIndex = ImageIndexDataRun;
                    mainRunNode.ToolTipText = string.Empty;
                    Font regularFont = new Font(mainRunNode.TreeView.Font, FontStyle.Regular);
                    mainRunNode.NodeFont = regularFont;
                }
            }
            mainRun = wirelineRun;

            if (wirelineRun == null)
            {
                return;
            }

            TreeNode node = findNode(wirelineRun);
            if (node == null)
            {
                return;
            }

            if (!node.Checked)
            {
                node.Checked = true;
            }
            Font boldFont = new Font(node.TreeView.Font, FontStyle.Bold);
            node.NodeFont = boldFont;
            node.ToolTipText = MAIN_WIRELINERUN_TOOLTIP;

            node.ImageIndex = ImageIndexMainRun;
            node.SelectedImageIndex = ImageIndexMainRun;
        }


        //YFC 20260407 Add Set main for LWD
        public void SetLWDMainRun(LWDRun lwdRun)
        {
            // reset the color of the last main run
            TreeNodeGuid mainRunNode;

            if (mainRun != null)
            {
                mainRunNode = findNode(mainRun);
                if (mainRunNode != null)
                {
                    mainRunNode.ImageIndex = ImageIndexDataRun;
                    mainRunNode.SelectedImageIndex = ImageIndexDataRun;
                    mainRunNode.ToolTipText = string.Empty;
                    Font regularFont = new Font(mainRunNode.TreeView.Font, FontStyle.Regular);
                    mainRunNode.NodeFont = regularFont;
                }
            }
            mainLWDRun = lwdRun;

            if (lwdRun == null)
            {
                return;
            }

            TreeNode node = findNode(lwdRun);
            if (node == null)
            {
                return;
            }

            if (!node.Checked)
            {
                node.Checked = true;
            }
            Font boldFont = new Font(node.TreeView.Font, FontStyle.Bold);
            node.NodeFont = boldFont;
            node.ToolTipText = MAIN_WIRELINERUN_TOOLTIP;

            node.ImageIndex = ImageIndexMainRun;
            node.SelectedImageIndex = ImageIndexMainRun;
        }


        public void UnsetMainWirelineRun()
        {
            TreeNode node = findMainRunNode(tvwMain.Nodes[0], mainRun);
            if (node != null)
            {
                node.ImageIndex = ImageIndexDataRun;
                node.SelectedImageIndex = ImageIndexDataRun;
                if (node.NodeFont != null) node.NodeFont = new Font(node.NodeFont, FontStyle.Regular);
                node.ToolTipText = string.Empty;
            }
        }

        public void GetSelectedWirelineRun(TreeNode treeNode)
        {
            foreach (TreeNode tn in treeNode.Nodes)
            {
                if (tn.Tag is WirelineRun && tn.Checked)
                {
                    wirelineRuns.Add(tn.Tag);
                }
                GetSelectedWirelineRun(tn);
            }
        }

        public void SetSelectedNode(IProject project, IWell well)
        {
            tvwMain.SelectedNode = findNode(tvwMain.Nodes[0], project, well);

            if (tvwMain.SelectedNode == null && tvwMain.Nodes.Count > 0)
                tvwMain.SelectedNode = tvwMain.Nodes[0];

            tvwMain.Focus();
        }

        public void EditProject(IProject project)
        {
            ProjectEditUserControl pe = new ProjectEditUserControl(project);
            showProjectDialog(pe);
        }

        public void EditWell(IWell well)
        {
            WellEditUserControl we = new WellEditUserControl(well, UnitSystem);
            showWellDialog(we);
        }

        #endregion

        #region Well node color 

        //ARS-20120517 ex ARS-20120430
        //just to differentiate well color between accessible and inaccessible one
        private void applyWellNodeColor()
        {
            foreach (TreeNode nd in tvwMain.Nodes)
            {
                checkNode(nd);
            }
        }

        private void checkNode(TreeNode nd, bool canRead)
        {
            if (nd.Nodes.Count > 0)
            {
                foreach (TreeNode tnd in nd.Nodes)
                {
                    IWell well = tnd.Tag as RWeb6.BO.WellData.Well;
                    if (well != null)
                    {
                        bool state = canWriteWell(well);
                        if (!state)
                            tnd.ForeColor = Color.Gray;
                        else
                            tnd.ForeColor = Color.Black;
                    }
                    else
                    {
                        checkNode(tnd, true);   //default, user can read all well
                    }
                }
            }
            string sTag = nd.Tag.ToString();
        }

        private void checkNode(TreeNode nd)
        {
            checkNode(nd, true);
        }

        #endregion

        #region This control event handler

        private void WirelineRunSelector_Load(object sender, EventArgs e)
        {
            if (!DesignMode)
            {
                SplashScreen.SetSplashScreenState("Wireline Run Selector");
                Reload();
                //expandAllNodes();

                //Add YFC 20140217
                //Expand Hanya Wellnya Saja
                expandProjectNodes();

                applyWellNodeColor();

                RWeb.Infrastructure.Security.RWeb6Security.RWeb5LicensingFacade.Instance.StartLicenseChecking();
            }
        }

        #endregion

        #region Treeview event handler

        private void tvwMain_BeforeCheck(object sender, TreeViewCancelEventArgs e)
        {
            if (e.Node.Tag is WirelineRun && e.Node.Checked)
            {
                OnWirelineRunNodeBeforeUncheck(e);
            }
        }

        private void tvwMain_AfterCheck(object sender, TreeViewEventArgs e)
        {
            if (e.Action == TreeViewAction.ByKeyboard || e.Action == TreeViewAction.ByMouse)
            {
                if (e.Node.Tag is WirelineRun)
                {
                    OnWirelineRunSelected((TreeNodeGuid)e.Node);
                }
                else
                {
                    checkChildNodes(e.Node, e.Node.Checked, true);                    
                }
                checkParentNodes(e.Node);
            }
        }

        private void tvwMain_AfterExpand(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Tag is IProject || e.Node.Tag.ToString() == RootNodeTag)
            {
                e.Node.ImageIndex = ImageIndexProjectOpened;
                e.Node.SelectedImageIndex = ImageIndexProjectOpened;
            }
        }

        private void tvwMain_AfterCollapse(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Tag is IProject || e.Node.Tag.ToString() == RootNodeTag)
            {
                e.Node.ImageIndex = ImageIndexProject;
                e.Node.SelectedImageIndex = ImageIndexProject;
            }
        }

        private void tvwMain_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Node.Tag is WirelineRun && e.Button == MouseButtons.Left)
            {
                e.Node.Checked = !e.Node.Checked;
                OnWirelineRunSelected((TreeNodeGuid)e.Node);
            }
        }

        private void tvwMain_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            tvwMain.SelectedNode = e.Node;
            BuildContextMenuHelper();

            if (!typeof(IProject).IsAssignableFrom(tvwMain.SelectedNode.Tag.GetType()))
            {                
                //canWrite = wirelineFacade.HasSavePermission(getSessionKeyProvider().SessionKey, tvwMain.SelectedNode.Tag);

                if (WirelineRunNodeClick != null)
                {
                    WirelineRunNodeClick(this, new EventArgs<object>(tvwMain.SelectedNode));
                }
            }
        }

        #endregion

        #region WellEdit & ProjectEdit event handler

        private void Well_WellDeleting(WellCancelEventArgs e)
        {
            IList wr = (e.WellID != Guid.Empty) ? new WirelineFacade().GetAllWirelineRunsByWellID(getSessionKey(), e.WellID) : new ArrayList();
            e.Cancel = !OnWirelineRunsDeleting(wr);
        }

        private void Project_ProjectDeleting(ProjectCancelEventArgs e)
        {
            IList wr = (e.ProjectID != Guid.Empty) ? new WirelineFacade().GetAllWirelineRunsByProjectID(getSessionKey(), e.ProjectID) : new ArrayList();
            e.Cancel = !OnWirelineRunsDeleting(wr);
        }

        #endregion

        #region Utility

        private TreeNode findNode(TreeNode treeNode, IProject project, IWell well)
        {
            foreach (TreeNode tn in treeNode.Nodes)
            {
                if (tn.Tag as BOBaseGuid == (BOBaseGuid)project && well == null)
                {
                    selectedTreeNode = tn;
                }
                if (tn.Tag as BOBaseGuid == (BOBaseGuid)well)
                {
                    selectedTreeNode = tn;
                }
                findNode(tn, project, well);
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
            //node.IsDataEmpty = isDataEmpty;

            // hide it if it's empty wireline run
            if (tag is WirelineRun)
            {
                if (checkBussinessObjectEmpty(tag))
                {
                    emptyRunNodeAndItsParent.Add(node, parentNode);
                    node.ForeColor = EMPTY_WIRELINERUN_NODE_FORECOLOR;
                    node.ImageIndex = ImageIndexEmptyDataRun;
                    setEmptyRunsVisibility();
                }
                else
                    node.ForeColor = WIRELINERUN_NODE_FORECOLOR;
            }

            return node;
        }

        private TreeNodeGuid createNode(TreeNodeGuid parentNode, string text, BOBaseGuid tag, int imageIndex, string pSessionKey)
        {
            TreeNodeGuid node = new TreeNodeGuid(text, tag.ID);
            parentNode.Nodes.Add(node);
            node.Tag = tag;
            node.ImageIndex = imageIndex;
            node.SelectedImageIndex = imageIndex;
            //node.IsDataEmpty = isDataEmpty;

            // hide it if it's empty wireline run
            if (tag is WirelineRun)
            {
                if (checkBussinessObjectEmpty(tag, pSessionKey))
                {
                    emptyRunNodeAndItsParent.Add(node, parentNode);
                    node.ForeColor = EMPTY_WIRELINERUN_NODE_FORECOLOR;
                    node.ImageIndex = ImageIndexEmptyDataRun;
                    setEmptyRunsVisibility();
                }
                else
                    node.ForeColor = WIRELINERUN_NODE_FORECOLOR;
            }

            return node;
        }

        private bool checkBussinessObjectEmpty(BOBaseGuid businessObj, string pSessionKey)
        {
            WirelineRun wlr = businessObj as WirelineRun;
            if (wlr != null)
            {
                return true; // bridgeService.GetBridge(wlr.GetType(), RWeb.Infrastructure.Interface.Constants.BridgeNames.FormationPressureData).GetResults(pSessionKey, wlr).Count == 0;
            }

            WirelineSuite ws = businessObj as WirelineSuite;
            if (ws != null)
            {
                return ws.WirelineRuns.Count == 0;
            }

            ISideTrack sideTrack = businessObj as ISideTrack;
            if (sideTrack != null)
            {
                return wirelineFacade.GetAllWirelineSuitesBySideTrack(pSessionKey, sideTrack).Count == 0;
            }

            IProject prj = businessObj as IProject;
            if (prj != null)
            {
                return prj.Wells.Count == 0;
            }

            IWell well = businessObj as IWell;
            if (well != null)
            {
                return well.SideTracks.Count == 0;
            }

            return false;
        }

        private bool checkBussinessObjectEmpty(BOBaseGuid businessObj)
        {
            WirelineRun wlr = businessObj as WirelineRun;
            if (wlr != null)
            {
                return bridgeService.GetBridge(wlr.GetType(), RWeb.Infrastructure.Interface.Constants.BridgeNames.FormationPressureData).GetResults(getSessionKey(), wlr).Count == 0;
            }

            WirelineSuite ws = businessObj as WirelineSuite;
            if (ws != null)
            {
                return ws.WirelineRuns.Count == 0;
            }

            ISideTrack sideTrack = businessObj as ISideTrack;
            if (sideTrack != null)
            {
                return wirelineFacade.GetAllWirelineSuitesBySideTrack(getSessionKey(), sideTrack).Count == 0;
            }

            IProject prj = businessObj as IProject;
            if (prj != null)
            {
                return prj.Wells.Count == 0;
            }

            IWell well = businessObj as IWell;
            if (well != null)
            {
                return well.SideTracks.Count == 0;
            }

            return false;
        }

        public void expandAllNodes()
        {
            tvwMain.ExpandAll();
        }

        
        //Add YFC 20140217
        public void expandProjectNodes()
        {
            tvwMain.Nodes[0].Expand();
        }


        /// <summary>
        /// Check node recursively
        /// </summary>
        private void checkChildNodes(TreeNode node, bool check, bool withEvent)
        {
            bool valueChanged = false;
            if (node.Checked != check)
            {
                node.Checked = check;
                valueChanged = true;
            }

            if (node.Tag is WirelineRun && withEvent && valueChanged)  // WirelineRun node
            {
                OnWirelineRunSelected((TreeNodeGuid)node);                
            }

            if (node.Nodes.Count > 0)
            {
                for (int i = 0; i < node.Nodes.Count; i++)
                {
                    checkChildNodes(node.Nodes[i], check, withEvent);
                }
            }
        }

        private TreeNodeGuid findNode(LWDRun run)
        {
            return findChildNode(findNode(run.SideTrack.Well), run.ID);
        }

        private TreeNodeGuid findNode(WirelineRun run)
        {
            //YFC 20260428 == if from LWD Sidetrack from LWDRun 
            if (run.RunType == sLWD)
            {
                string sessionKey = getSessionKey();
                WirelineFacade wirelineFacade = new WirelineFacade();
                LWDRun lwdrun = wirelineFacade.GetLWDRunByID(sessionKey, run.ID);

                return findChildNode(findNode(lwdrun.SideTrack.Well), run.ID, Guid.Empty, sLWD);
            }
            else
                return findChildNode(findNode(run.WirelineSuite), run.ID);
        }

        private TreeNodeGuid findNode(TreeNodeGuid runType)
        {
            return findChildNode(findNode(runType), runType.ID);
        }

        

        private TreeNodeGuid findNode(WirelineSuite suite)
        {
            return findChildNode(findNode(suite.SideTrack.Well), suite.ID, Guid.Empty, sWIRELINE);
        }

        private TreeNodeGuid findNode(IWell well)
        {
            return findChildNode(findNode(well.Project), ((BOBaseGuid)well).ID);
        }

        private TreeNodeGuid findNode(IProject project)
        {
            return findChildNode((TreeNodeGuid)tvwMain.Nodes[0], ((BOBaseGuid)project).ID);
        }

        private static TreeNodeGuid findChildNode(TreeNodeGuid node, Guid id)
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
        }

        //YFC 20260511
        private static TreeNodeGuid findChildNode(TreeNodeGuid node, Guid id, Guid idParamNote, string runType)
        {
            if (node == null)
            {
                return null;
            }

            for (int i = 0; i < node.Nodes.Count; i++)
            {
                if (runType == "")
                {
                    if (((TreeNodeGuid)node.Nodes[i]).ID == id)
                    {
                        return (TreeNodeGuid)node.Nodes[i];
                    }
                }
                else
                {
                    string name = ((TreeNodeGuid)node.Nodes[i]).Text;
                    Guid idNode = ((TreeNodeGuid)node.Nodes[i]).ID;
                    if (name == runType)
                    {
                        TreeNodeGuid treeNode = findChildNode((TreeNodeGuid)node.Nodes[i], id);
                        if (treeNode != null)
                            return treeNode;
                    }
                    else if (name != sLWD  && name != sWIRELINE)
                    {
                        TreeNodeGuid treeNode = findChildNode((TreeNodeGuid)node.Nodes[i], id, idNode, runType);
                        if (treeNode != null)
                            return treeNode;
                    }
                }
            }

            return null;   
        }

        private void uncheckAllNodes()
        {
            if (tvwMain.Nodes.Count > 0)
            {
                checkChildNodes(tvwMain.Nodes[0], false, false);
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

        private TreeNode findMainRunNode(TreeNode treeNode, WirelineRun wirelineRun)
        {
            foreach (TreeNode tn in treeNode.Nodes)
            {
                if (tn.Tag as WirelineRun == wirelineRun)
                {
                    mainRunNode = tn;
                }
                findMainRunNode(tn, wirelineRun);
            }
            return mainRunNode;
        }

        //YFC 20260309 == Add Find LWD Run Node
        private TreeNode findMainLWDRunNode(TreeNode treeNode, LWDRun lwdRun)
        {
            foreach (TreeNode tn in treeNode.Nodes)
            {
                if (tn.Tag as LWDRun == lwdRun)
                {
                    mainRunNode = tn;
                }
                findMainLWDRunNode(tn, lwdRun);
            }
            return mainRunNode;
        }

        private string getSessionKey()
        {
            //For CAB module
            ISessionKeyProvider provider = Parent as ISessionKeyProvider;

            if (provider != null)
            {
                return provider.SessionKey;
            }

            //For non CAB Module (eg. in Importer Dialog)
            provider = ParentForm as ISessionKeyProvider;

            if (provider != null)
            {
                return provider.SessionKey;
            }

            throw new RWeb6Exception("WirelineRunSelector's Parent should be ISessionKeyProvider.");
        }

        //ARS-20120518 ex ARS-20120430
        private IWell getWellFromTreeNode(TreeNode node)
        {
            IWell well = null;

            if (node.Tag is Well)
                well = node.Tag as Well;

            if (node.Tag is WirelineSuite)
            {
                well = node.Parent.Tag as Well;
            }

            if (node.Tag is WirelineRun)
            {
                well = node.Parent.Parent.Tag as Well;
            }

            return well;
        }

        private bool isRWeb5SecurityIntegration = true; //ARS-20120518 ex ARS-20120430

        private void setContextMenuPermissions(ToolsCollectionBase contextMenuTools)
        {
            if (contextMenuNode == null)
            {
                return;
            }
                
            bool canRead = commandFactory.CanExecute(ActionNames.Load, this, getSessionKey(), contextMenuNode.Tag);
            bool canSave = commandFactory.CanExecute(ActionNames.Save, this, getSessionKey(), contextMenuNode.Tag);

            foreach (ToolBase tool in contextMenuTools)
            {
                tool.SharedProps.Enabled = (canSave|| canRead);

                switch (tool.Key)
                {
                    case ToolKeyAddWell:
                        if (!isRWeb5SecurityIntegration)
                            tool.SharedProps.Enabled = commandFactory.CanExecute(ActionNames.AddNewWell, this, getSessionKey(), new Well());
                        else
                            tool.SharedProps.Enabled = canSave; //ARS-20120518 ex ARS-20120430
                        break;
                    case ToolKeyEditWell:
                      if (!canSave)
                        tool.InstanceProps.Caption = ToolKeyViewWellCaption;
                      break;
                    case ToolKeyDeleteWell:
                      if (contextMenuNode.Tag is Well)
                      {
                          if (!isRWeb5SecurityIntegration)
                             tool.SharedProps.Enabled = commandFactory.CanExecute(ActionNames.Delete, this, getSessionKey(), (Well)contextMenuNode.Tag);
                          else
                             tool.SharedProps.Enabled = canSave; //ARS-20120518 ex ARS-20120430
                      }
                      else
                      {
                        tool.SharedProps.Enabled = false;
                      }
                        break;
                    case ToolKeyAddSuite:
                        if (contextMenuNode.Tag is Well && ((Well)contextMenuNode.Tag).SideTracks.Count > 0)
                        {
                            WirelineSuite suite = new WirelineSuite((ISideTrack)((Well)contextMenuNode.Tag).SideTracks[0]);
                            tool.SharedProps.Enabled = wirelineFacade.HasSavePermission(getSessionKey(), suite);
                        }
                        else
                            tool.SharedProps.Enabled = canSave;
                        break;
                    case ToolKeyEditSuite:
                        if (!canSave)
                            tool.InstanceProps.Caption = ToolKeyViewSuiteCaption;
                        break;
                    case ToolKeyEditRun:
                        if (!canSave)
                            tool.InstanceProps.Caption = ToolKeyViewRunCaption;
                        break;
                    case ToolKeyImportProjectData:  //ARS-20120518 ex ARS-20120430
                    case ToolKeyImportWellData: //ARS-20120518 ex ARS-20120430
                    case ToolKeyDeleteSuite:
                    case ToolKeyAddRun:
                    //case ToolKeyAddToolData: //YFC-20260216 add for Tool Data
                    case ToolKeyEditToolData: //YFC-20260216 edit for Tool Data
                    case ToolKeyLWDEditToolData: //YFC-20260216 edit for Tool Data
                    case ToolKeyDeleteRun:
                        tool.SharedProps.Enabled = canSave;
                        break;
                }
            }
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
                WirelineFacade wf = new WirelineFacade();

                Guid id = ((TreeNodeGuid)tvwMain.SelectedNode).ID;

                if (level == typeof(IProject))
                {
                    if (!(tvwMain.SelectedNode.Tag is IProject))
                    {
                        return null;
                    }
                    return wdf.GetProjectByID(getSessionKey(), id) as BOBase;
                }
                if (level == typeof(IWell))
                {
                    if (!(tvwMain.SelectedNode.Tag is IWell))
                    {
                        return null;
                    }
                    return wdf.GetWellByID(getSessionKey(), id) as BOBase;
                }
                if (level == typeof(WirelineSuite))
                {
                    if (!(tvwMain.SelectedNode.Tag is WirelineSuite))
                    {
                        return null;
                    }
                    return wf.GetWirelineSuiteByID(getSessionKey(), id);
                }
                if (level == typeof(WirelineRun))
                {
                    if (!(tvwMain.SelectedNode.Tag is WirelineRun))
                    {
                        return null;
                    }
                    return wf.GetWirelineRunByID(getSessionKey(), id);
                }

                return null;
            }
        }

        public bool IsCancel
        {
            get { return isCancel; }
            set { isCancel = value; }
        }

        //public bool CanWrite
        //{
        //    //set { canWrite =  }
        //    get { return canWrite; }
        //}

        public void Init()
        {
            if (tvwMain.Nodes.Count == 0)
            {
                RefreshRunSelector();
            }
        }

        #endregion

        #region UltraToolbars event handler

        private void ultraToolbarsManager_BeforeToolDropdown(object sender, BeforeToolDropdownEventArgs e)
        {
            if (!(isWirelineSuiteNode(tvwMain.SelectedNode) || isWirelineRunNode(tvwMain.SelectedNode) || isLWDRunNode(tvwMain.SelectedNode) || isProjectNode(tvwMain.SelectedNode)
                  || isWellNode(tvwMain.SelectedNode) || isRootNode(tvwMain.SelectedNode)))
            {
                e.Cancel = true;
                return;
            }
            contextMenuNode = (TreeNodeGuid)tvwMain.SelectedNode;
            manageContextMenu();
        }

        private void manageContextMenu()
        {
            PopupMenuTool contextMenu = (PopupMenuTool)ultraToolbarsManager.Tools[ToolKeyContextMenu];
            contextMenu.Tools.Clear();

            if (isWirelineRunNode(contextMenuNode))
            {
                //contextMenu.Tools.AddToolRange(new string[] { ToolKeyEditRun, ToolKeyDeleteRun, ToolKeyAddRun }); Awal ===
                //contextMenu.Tools.AddToolRange(new string[] { ToolKeyEditRun, ToolKeyDeleteRun, ToolKeyAddRun, ToolKeyEditToolData }); Add Tool Data
                contextMenu.Tools.AddToolRange(new string[] { ToolKeyEditToolData });
                //contextMenu.Tools[ToolKeyEditRun].InstanceProps.IsFirstInGroup = true;
                //contextMenu.Tools[ToolKeyAddRun].InstanceProps.IsFirstInGroup = true;
                contextMenu.Tools[ToolKeyEditToolData].InstanceProps.IsFirstInGroup = true;

                ShowContextMenuHelper(!addOnly, addOnly, ToolKeyAddSuite, ToolKeyAddRun);
            }
            else if (isLWDRunNode(contextMenuNode))
            {
                contextMenu.Tools.AddToolRange(new string[] { ToolKeyLWDEditToolData });
                contextMenu.Tools[ToolKeyLWDEditToolData].InstanceProps.IsFirstInGroup = true;

                ShowContextMenuHelper(!addOnly, addOnly, ToolKeyAddSuite, ToolKeyAddRun);
            }
            else if (isWirelineSuiteNode(contextMenuNode))
            {
                //contextMenu.Tools.AddToolRange(new string[] { ToolKeyEditSuite, ToolKeyDeleteSuite, ToolKeyAddSuite, ToolKeyAddRun });

                ////Grouping
                //contextMenu.Tools[ToolKeyEditSuite].InstanceProps.IsFirstInGroup = true;
                //contextMenu.Tools[ToolKeyAddSuite].InstanceProps.IsFirstInGroup = true;
                //contextMenu.Tools[ToolKeyAddRun].InstanceProps.IsFirstInGroup = true;

                //ShowContextMenuHelper(addOnly, addOnly, ToolKeyAddSuite, ToolKeyAddRun);
            }
            else if (isRootNode(contextMenuNode))
            {
                //contextMenu.Tools.AddToolRange(new string[]{ToolKeyAddProject});

                //ShowContextMenuHelper(addOnly, !addOnly, ToolKeyAddProject, ToolKeyAddWell);
            }
            else if (isProjectNode(contextMenuNode))
            {
                ////contextMenu.Tools.AddToolRange(new string[]{ToolKeyEditProject, ToolKeyDeleteProject, ToolKeyAddProject, ToolKeyAddWell, ToolKeyImportProjectData});
                ////contextMenu.Tools[ToolKeyAddWell].InstanceProps.IsFirstInGroup = true;
                ////contextMenu.Tools[ToolKeyAddProject].InstanceProps.IsFirstInGroup = true;
                ////contextMenu.Tools[ToolKeyImportProjectData].InstanceProps.IsFirstInGroup = true;
                //contextMenu.Tools.AddToolRange(new string[] { ToolKeyImportProjectData });
                //contextMenu.Tools[ToolKeyImportProjectData].InstanceProps.Caption = "Import data to \"" + ((IProject)contextMenuNode.Tag).ProjectName + "\"...";

                //ShowContextMenuHelper(addOnly, addOnly, ToolKeyAddProject, ToolKeyAddWell);
            }
            else if (isWellNode(contextMenuNode))
            {
                ////contextMenu.Tools.AddToolRange(new string[] { ToolKeyEditWell, ToolKeyDeleteWell, ToolKeyAddWell, ToolKeyAddSuite, ToolKeyImportWellData });

                ////contextMenu.Tools[ToolKeyAddWell].InstanceProps.IsFirstInGroup = true;
                ////contextMenu.Tools[ToolKeyImportWellData].InstanceProps.IsFirstInGroup = true;
                //contextMenu.Tools.AddToolRange(new string[] { ToolKeyImportWellData });
                //contextMenu.Tools[ToolKeyImportWellData].InstanceProps.Caption = "Import data to \"" + ((IWell)contextMenuNode.Tag).WellName + "\"...";

                //ShowContextMenuHelper(addOnly, addOnly, ToolKeyAddWell, ToolKeyAddSuite);
            }

            if (addOnly)
            {
                string[] excludedToolsMenuKey = new string[] { ToolKeyViewRunCaption, ToolKeyEditRun, ToolKeyDeleteRun, ToolKeyViewSuiteCaption, ToolKeyEditSuite, ToolKeyDeleteSuite, ToolKeyEditProject, ToolKeyDeleteProject, ToolKeyImportProjectData, ToolKeyViewWellCaption, ToolKeyEditWell, ToolKeyDeleteWell, ToolKeyImportWellData };

                for (int i = 0; i < excludedToolsMenuKey.Length; i++)
                {
                    if (contextMenu.Tools.Exists(excludedToolsMenuKey[i]))
                    {
                        contextMenu.Tools.Remove(contextMenu.Tools[excludedToolsMenuKey[i]]);
                    }
                }

                if (level == typeof(IProject) && contextMenu.Tools.Exists(ToolKeyAddWell))
                {
                    contextMenu.Tools.Remove(contextMenu.Tools[ToolKeyAddWell]);
                    btnAddWellSuiteRun.Enabled = !addOnly;
                }
                else if (level == typeof(IWell) && contextMenu.Tools.Exists(ToolKeyAddSuite))
                {
                    contextMenu.Tools.Remove(contextMenu.Tools[ToolKeyAddSuite]);
                    btnAddWellSuiteRun.Enabled = !addOnly;
                }
                else if (level == typeof(WirelineSuite) && contextMenu.Tools.Exists(ToolKeyAddRun))
                {
                    contextMenu.Tools.Remove(contextMenu.Tools[ToolKeyAddRun]);
                    btnAddWellSuiteRun.Enabled = !addOnly;
                }
            }

            setContextMenuPermissions(contextMenu.Tools);
        }

        private void ultraToolbarsManager_ToolClick(object sender, ToolClickEventArgs e)
        {
            switch (e.Tool.Key)
            {
                case ToolKeyAddProject:
                    addProject();
                    break;
                case ToolKeyEditProject:
                    IProject project = getProject(contextMenuNode);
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
                    IWell well = getWell(contextMenuNode);
                    EditWell(well);
                    break;
                case ToolKeyDeleteWell:
                    deleteWell();
                    break;
                case ToolKeyImportWellData:
                    importDataToWell();
                    break;
                case ToolKeyAddRun:
                    addWirelineRun();
                    break;
                //case ToolKeyAddToolData: //YFC20260216 Add Tool Data
                //    addToolData(); //YFC20260216 Add Tool Data
                //    break;
                case ToolKeyEditToolData: //YFC20260216 Edit Tool Data
                    editToolData(); //YFC20260216 Edit Tool Data
                    break;
                case ToolKeyEditRun:
                    editWirelineRun();
                    break;
                case ToolKeyDeleteRun:
                    deleteWirelineRun();
                    break;
                case ToolKeyShowEmptyRuns:
                    ShowEmptyRun = !ShowEmptyRun;
                    break;
                case ToolKeyAddSuite:
                    addWirelineSuite();
                    break;
                case ToolKeyEditSuite:
                    editWirelineSuite();
                    break;
                case ToolKeyDeleteSuite:
                    deleteWirelineSuite();
                    break;


                case ToolKeyLWDEditToolData: //YFC20260216 Add LWD Tool Data
                    //editLWDToolData();
                    break;
            }
        }

        private void editWirelineSuite()
        {
            WirelineSuite suite = getWirelineSuite(contextMenuNode);

            if (WirelineSuiteForm.ShowDialog(suite, UnitSystem,WorkItem) == DialogResult.OK)
            {
                SessionManager.GetInstance().CloseSession(getSessionKey());
                //Reload();

                wirelineFacade.Refresh(getSessionKey(), suite);
                contextMenuNode.Text = "Suite " + suite.Suite;                

                // if suite has run which is checked, then notifies RunSelectorView to change pressure chart's label n legend
                //if (WirelineSuiteAfterEdit != null && suiteHasCheckedRun(contextMenuNode))
                if (WirelineSuiteAfterEdit != null)
                {
                    WirelineSuiteAfterEdit(this, new WirelineRunEventArgs(suite));
                }
            }
        }


        // check if suite has run child which is checked
        private bool suiteHasCheckedRun(TreeNode suiteNode)
        {
            foreach (TreeNode runNode in suiteNode.Nodes)
            {
                if (runNode.Checked)
                {
                    return true;
                }
            }
            return false;
        }


        private void addWirelineSuite()
        {
            WirelineSuite newSuite = new WirelineSuite();

            if (isWellNode(contextMenuNode))
            {
                IWell parentWell = getWell(contextMenuNode);
                newSuite.SideTrack = parentWell.SideTracks[0] as ISideTrack;
            }
            else if (isWirelineSuiteNode(contextMenuNode))
            {
                WirelineSuite siblingSuite = getWirelineSuite(contextMenuNode);
                newSuite.SideTrack = siblingSuite.SideTrack;
            }

            if (WirelineSuiteForm.ShowDialog(newSuite, unitSystem,WorkItem) == DialogResult.OK)
            {
                ReloadControls();
                tvwMain.SelectedNode = findNode(newSuite);
                IsCancel = !addOnly;
            }
            else
            {
                IsCancel = addOnly;
            }
            BuildContextMenuHelper();
        }

        private void addWirelineRun()
        {
            WirelineRun run = new WirelineRun(getWirelineSuite(contextMenuNode));
            WirelineRunForm runForm = new WirelineRunForm(run, UnitSystem);

            if (runForm.ShowDialog() == DialogResult.OK)
            {
                //raise event
                if (WirelineRunExceuteAdded != null)
                {
                    WirelineRunExceuteAdded(this, new WirelineRunEventArgs(run));
                }
                ReloadControls();
                tvwMain.SelectedNode = findNode(run);
                IsCancel = !addOnly;
            }
            else
            {
                IsCancel = addOnly;
            }
            
            runForm.Dispose();
            BuildContextMenuHelper();

            

        }

        ////YFC20260219 Edit Wireline Tool Data
        //private void editLWDToolData()
        //{
        //    LWDTool tool = null;
        //    LWDRun run = getLWDRun(contextMenuNode);
        //    IList tools = new WirelineFacade().GetAllLWDToolByLWDRun(getSessionKey(), run);
        //    if (tools.Count > 0)
        //        tool = (LWDTool)tools[0];
        //    else
        //        tool = new LWDTool();

        //    LWDToolDataForm toolDataForm = new LWDToolDataForm(tool, run, UnitSystem);
        //    if (toolDataForm.ShowDialog() == DialogResult.OK)
        //    {
        //        SessionManager.GetInstance().CloseSession(getSessionKey());
        //        wirelineFacade.Refresh(getSessionKey(), tool);
        //    }
        //}

        //YFC20260219 Edit Wireline Tool DataF
        private void editToolData()
        {
            WirelineTool tool = null;
            WirelineRun run = getWirelineRun(contextMenuNode);

            if (run.RunType == sLWD)
            {
                LWDTool lwdTool = null;
                LWDRun lwdRun = getLWDRun(contextMenuNode);
                IList tools = new WirelineFacade().GetAllLWDToolByLWDRun(getSessionKey(), lwdRun);
                if (tools.Count > 0)
                    lwdTool = (LWDTool)tools[0];
                else
                    lwdTool = new LWDTool();

                LWDToolDataForm toolDataForm = new LWDToolDataForm(lwdTool, lwdRun, UnitSystem);
                if (toolDataForm.ShowDialog() == DialogResult.OK)
                {
                    SessionManager.GetInstance().CloseSession(getSessionKey());
                    wirelineFacade.Refresh(getSessionKey(), lwdTool);
                }
            }
            else
            {
                IList tools = new WirelineFacade().GetAllWirelineToolByWirelineRun(getSessionKey(), run);
                if (tools.Count > 0)
                    tool = (WirelineTool)tools[0];
                else
                    tool = new WirelineTool();

                ToolDataForm toolDataForm = new ToolDataForm(tool, run, UnitSystem);
                if (toolDataForm.ShowDialog() == DialogResult.OK)
                {
                    SessionManager.GetInstance().CloseSession(getSessionKey());
                    wirelineFacade.Refresh(getSessionKey(), tool);
                }
            }
            
            
            //using (ToolDataForm toolForm = new ToolDataForm(tool, run, UnitSystem))
            //{
            //    if (toolForm.ShowDialog() == DialogResult.OK)
            //    {
            //        SessionManager.GetInstance().CloseSession(getSessionKey());

            //        wirelineFacade.Refresh(getSessionKey(), tool);
            //        //contextMenuNode.Text = "Tool " + tool.ToolType;

            //        ////if (WirelineRunAfterEdit != null && contextMenuNode.Checked)
            //        //if (WirelineRunAfterEdit != null)
            //        //{
            //        //    WirelineRunAfterEdit(this, new WirelineRunEventArgs(run));
            //        //}
            //    }
            //}
        }

        ////YFC20260219 Add Wireline Tool Data
        //private void addToolData()
        //{
        //    WirelineTool tool = new WirelineTool();
        //    WirelineRun run = getWirelineRun(contextMenuNode);
        //    ToolDataForm toolDataForm = new ToolDataForm(tool, run, UnitSystem);
        //    if (toolDataForm.ShowDialog() == DialogResult.OK)
        //    {
        //        ////raise event
        //        //if (WirelineRunExceuteAdded != null)
        //        //{
        //        //    WirelineRunExceuteAdded(this, new WirelineRunEventArgs(run));
        //        //}
        //        ReloadControls();
        //        //tvwMain.SelectedNode = findNode(lwd);
        //        IsCancel = !addOnly;
        //    }
        //    else
        //    {
        //        IsCancel = addOnly;
        //    }

        //    toolDataForm.Dispose();
        //    BuildContextMenuHelper();





        //}

        private void editWirelineRun()
        {
            WirelineRun run = getWirelineRun(contextMenuNode);

            using(WirelineRunForm runForm = new WirelineRunForm(run, UnitSystem))
            {
                if(runForm.ShowDialog() == DialogResult.OK)
                {
                    SessionManager.GetInstance().CloseSession(getSessionKey());

                    wirelineFacade.Refresh(getSessionKey(), run);
                    contextMenuNode.Text = sRUN  + run.RunNumber;
                    
                    //if (WirelineRunAfterEdit != null && contextMenuNode.Checked)
                    if (WirelineRunAfterEdit != null)
                    {                        
                        WirelineRunAfterEdit(this, new WirelineRunEventArgs(run));
                    }
                }
            }
        }

        private WirelineSuite getWirelineSuite(TreeNodeGuid node)
        {
            TreeNodeGuid suiteNode = null;
            if (isWirelineSuiteNode(node))
            {
                suiteNode = node;
            }
            else if (isWirelineRunNode(node))
            {
                suiteNode = (TreeNodeGuid)node.Parent;
            }
            WirelineSuite ws = null;
            if (suiteNode != null)
            {
                ws = wirelineFacade.GetWirelineSuiteByID(getSessionKey(), suiteNode.ID);
            }
            return ws;
        }

        private WirelineRun getWirelineRun(TreeNodeGuid node)
        {
            WirelineRun wr = null;
            if (isWirelineRunNode(node))
            {
                wr = wirelineFacade.GetWirelineRunByID(getSessionKey(), node.ID);
            }
            return wr;
        }

        private LWDRun getLWDRun(TreeNodeGuid node)
        {
            LWDRun wr = null;
            if (isWirelineRunNode(node))
            {
                wr = wirelineFacade.GetLWDRunByID(getSessionKey(), node.ID);
            }
            return wr;
        }

        //YFC20260219 Add Wireline Tool Data
        private WirelineTool getWirelineTool(TreeNodeGuid node)
        {
            WirelineTool wt = null;
            if (isWirelineRunNode(node))
            {
                wt = wirelineFacade.GetWirelineToolByID(getSessionKey(), node.ID);
            }
            return wt;
        }

        private static bool isWirelineRunNode(TreeNode node)
        {
            return node != null && node.Tag is WirelineRun;
        }

        private static bool isLWDRunNode(TreeNode node)
        {
            return node != null && node.Tag is LWDRun;
        }

        private static bool isWirelineSuiteNode(TreeNode node)
        {
            return node != null && node.Tag is WirelineSuite;
        }

        ////YFC20260219 Add Wireline Tool Data
        //private static bool isWirelineToolNode(TreeNode node)
        //{
        //    return node != null && node.Tag is WirelineTool;
        //}

        #endregion

        #region Event broadcaster

        protected void OnWirelineRunSelected(TreeNodeGuid node)
        {
            try
            {
                
                WirelineRun wr = node.Tag as WirelineRun;

                WirelineRunEventArgs e = new WirelineRunEventArgs(wr);
                if (WirelineRunSelected != null && node.Checked)
                {

                    WirelineRunSelected(this, e);
                    // modify chart label and legend,in case change happened
                    WirelineRunAfterEditExd(this, e);
                }
                else if (WirelineRunUnselected != null && !node.Checked)
                {
                    if (node == findMainRunNode(tvwMain.Nodes[0], mainRun)) UnsetMainWirelineRun();

                    WirelineRunUnselected(this, e);
                    // modify chart label and legend,in case change happened
                    WirelineRunAfterEditExd(this, new WirelineRunEventArgs(mainRun));
                }
            }
            catch (Exception ex)
            {
                //ARS-20120224
                logger.Error("Error in OnWirelineRunSelected", ex);
                throw ex;
            }

        }

        protected void OnLWDRunSelected(TreeNodeGuid node)
        {
            try
            {

                LWDRun wr = node.Tag as LWDRun;

                LWDRunEventArgs e = new LWDRunEventArgs(wr as ILWDRun );
                if (LWDRunSelected != null && node.Checked)
                {
                    LWDRunSelected(this, e);
                    // modify chart label and legend,in case change happened
                    //LWDRunAfterEditExd(this, e);
                }
                else if (LWDRunUnselected != null && !node.Checked)
                {
                    //if (node == findMainLWDRunNode(tvwMain.Nodes[0], mainLWDRun)) UnsetMainWirelineRun();

                    LWDRunUnselected(this, e);
                    // modify chart label and legend,in case change happened
                    //LWDRunAfterEditExd(this, new LWDRunEventArgs(mainLWDRun));
                }
            }
            catch (Exception ex)
            {
                //ARS-20120224
                logger.Error("Error in OnWirelineRunSelected", ex);
                throw ex;
            }

        }

        protected void OnWirelineRunNodeBeforeUncheck(TreeViewCancelEventArgs e)
        {
            if (WirelineRunNodeBeforeUncheck != null)
            {
                WirelineRunCancelEventArgs eventArgs = new WirelineRunCancelEventArgs((WirelineRun)e.Node.Tag);
                WirelineRunNodeBeforeUncheck(this, eventArgs);

                e.Cancel = eventArgs.Cancel;
            }
        }

   
        private bool OnWirelineRunsDeleting(IList runs)
        {
            bool isSuccess = true;
            
            //Broadcast run deleting process
            foreach (WirelineRun run in runs)
            {
                //WirelineRunCancelEventArgs e = new WirelineRunCancelEventArgs(run, session, runs.Count);
                WirelineRunCancelEventArgs e = new WirelineRunCancelEventArgs(run, getSessionKey(), runs.Count);

                if (WirelineRunDeleting != null)
                {
                    WirelineRunDeleting(this, e);

                    if (e.Cancel)
                    {
                        OnErrorDeleting(string.Empty, string.Empty);
                        isSuccess = !e.Cancel;
                        break;
                    }
                }
            }

            //Delete run color setting, when run succesfully deleted
            if (isSuccess)
            {
                //foreach (WirelineRun run in runs)
                //    SeriesColor.DeleteRunColor(run.ID);
            }

            return isSuccess;
        }

        private void OnWirelineRunDeleted()
        {
            if (WirelineRunDeleted != null)
                WirelineRunDeleted(this, new EventArgs());
        }

        #endregion

        #region Add, edit, delete projects & wells

        public void ReloadControls()
        {
            WirelineRun[] wr = SelectedWirelineRuns;
            RefreshRunSelector();
            SetSelectedWirelineRuns(wr);
            SetMainRun(mainRun);

            ////YFC 20260409 == set awal unutk mainLWDRun untuk LWD
            //LWDRun[] lwd = SelectedWirelineRuns;
            //mainLWDRun = lwd;
        }

        /// <summary>
        /// reload Control without expand closed node.
        /// </summary>
        public void RefreshRunSelector()
        {
            //find all Collapsed tree Nodes 
            List<Guid> collapsedNodes = findcollapsedNodes((TreeNodeGuid)tvwMain.Nodes[0]);

            Reload();
            CollapseNodes((TreeNodeGuid)tvwMain.Nodes[0], collapsedNodes);

            applyWellNodeColor();
        }

        public void TreeViewCollapsed()
        {
            tvwMain.CollapseAll();
            foreach (TreeNode node in tvwMain.Nodes)
            {
                node.Expand();
            }
        }

        private static List<Guid> findcollapsedNodes(TreeNodeGuid rootNode)
        {
            List<Guid> collapsedNodes = new List<Guid>();

            if (rootNode.Nodes.Count > 0)
            {
                foreach (TreeNode node in rootNode.Nodes)
                {
                    collapsedNodes.AddRange(findcollapsedNodes((TreeNodeGuid)node));
                }

                if (!rootNode.IsExpanded)
                {
                    collapsedNodes.Add(rootNode.ID);
                }
            }

            return collapsedNodes;
        }

        private static void CollapseNodes(TreeNodeGuid rootNode, List<Guid> nodes)  //ARS-20120323 rename it
        {
            if (rootNode.Nodes.Count > 0)
            {
                if (nodes.Contains(rootNode.ID))
                {
                    rootNode.Collapse(true);
                }

                foreach (TreeNode node in rootNode.Nodes)
                {
                    CollapseNodes((TreeNodeGuid)node, nodes);
                }
            }
        }

        private void addProject()
        {
            ProjectEditUserControl pe = new ProjectEditUserControl(true);
            showProjectDialog(pe);
            BuildContextMenuHelper();
        }

        private void showProjectDialog(ProjectEditUserControl projectEditUserControl)
        {
            using (ProjectEdit projectEditForm = new ProjectEdit(projectEditUserControl))
            {
                if (projectEditForm.ShowDialog() == DialogResult.OK)
                {
                    if (ProjectUpdated != null)
                        ProjectUpdated(this, new EventArgs());

                    ReloadControls();
                    tvwMain.SelectedNode = findNode(projectEditUserControl.Project);
                    IsCancel = !addOnly;
                }
                else
                {
                    IsCancel = addOnly;
                }
            }
        }

        private IProject getProject(TreeNodeGuid node)
        {
            IProject project = null;
            if (isProjectNode(node))
            {
                project = wellDataFacade.GetProjectByID(getSessionKey(), node.ID);
            }
            return project;
        }

        private static bool isProjectNode(TreeNode node)
        {
            return node != null && node.Tag is IProject;
        }

        private void importDataToProject()
        {
            if (ImportJob != null)
                ImportJob(getProject(contextMenuNode), null);
        }

        private void addWell()
        {
            IProject project = null;

            if (contextMenuNode.Tag is IProject)
                project = getProject(contextMenuNode);
            else if (contextMenuNode.Tag is IWell)
                project = ((IWell)contextMenuNode.Tag).Project;

            WellEditUserControl we = new WellEditUserControl(true, project, UnitSystem);
            showWellDialog(we);
            BuildContextMenuHelper();
        }

        private void OnErrorDeleting(string errorMessageShow, string errorMessageLogger)
        {
            ReloadControls(); 

            if (errorMessageShow != string.Empty && errorMessageLogger != string.Empty)
            {
                //MessageBox.Show(string.Format(Resource.RWeb5DataDeletionFailedErrorMessage, errorMessageShow), Resource.ErrorCaption, MessageBoxButtons.OK, MessageBoxIcon.Error);
                MessageBox.Show(string.Format(Resource.RWebEnterpriseDataDeletionFailedErrorMessage, errorMessageShow), Resource.ErrorCaption, MessageBoxButtons.OK, MessageBoxIcon.Error); //ARS-20111121
                logger.Error(errorMessageLogger);

                if (ParentForm != null)
                    ParentForm.DialogResult = DialogResult.None;
            }
        }

        private void deleteProject()
        {
            IProject project = getProject(contextMenuNode);

            if (project == null)
                return;

            if (project.Wells.Count > 0)
            {
                MessageBox.Show("Cannot delete project " + project.ProjectName + ", it contains well(s). Please remove all well(s) before delete project", "Delete Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (MessageBox.Show(string.Format("Are you sure you want to delete Project \"{0}\" ?", project.ProjectName), "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            ProjectCancelEventArgs e = new ProjectCancelEventArgs(project);
            Project_ProjectDeleting(e);
            try
            {
                if (!e.Cancel)
                {
                  wellDataFacade.Delete(getSessionKey(), project);  
                  ReloadControls();
                }
            }
            catch (PersistenceException ex)
            {
                MessageBox.Show(string.Format(Resource.RWeb5DataDeletionFailedErrorMessage, ex.Message), Resource.ErrorCaption, MessageBoxButtons.OK, MessageBoxIcon.Error);
                logger.Error(ex.InnerException.Message);
            }
        }

        private void deleteWell()
        {
            IWell well = getWell(contextMenuNode);
            if (well == null)
                return;

            if (MessageBox.Show(string.Format("Are you sure you want to delete Well \"{0}\" ?", well.WellName), "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            WellCancelEventArgs e = new WellCancelEventArgs(well);
            
            //No need to raise this event here, we will cascade delete ourselves
            Well_WellDeleting(e);
            
            
            if (e.Cancel == false)
            {
                //raise cab event here
                WellEventArgs args = new WellEventArgs();
                args.WellID = e.WellID;

                OnWellExecuteDelete(args);
                OnWirelineRunDeleted();
                ReloadControls();
            }
            else
            {
                return;
            }
        }



        private void deleteWirelineSuite()
        {
            WirelineSuite suite = contextMenuNode.Tag as WirelineSuite;

            if (suite == null)
                return;

            DialogResult result = MessageBox.Show(string.Format("Are you sure you want to delete Suite \"{0}\" ?", suite.Suite), "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            deleteWirelineSuite(suite);
        }

        private void deleteWirelineSuite(WirelineSuite suite)
        {
            //ARS-20120120 
            IList runs = new WirelineFacade().GetAllWirelineRunsByWirelineSuite(getSessionKey(), suite);

            if (OnWirelineRunsDeleting(runs))
            {
                OnSuiteExecuteDelete(suite);
                OnWirelineRunDeleted();
                ReloadControls();
            }
        }


        private void deleteWirelineRun()
        {
            WirelineRun wr = getWirelineRun(contextMenuNode);
            
            if (wr == null)
                return;

            if (MessageBox.Show("Are you sure you want to delete Run \"" + wr.RunNumber + "\" ?", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            deleteWirelineRun(wr);  //ARS-20120120, all code below this line was moved to deleteWirelineRun(Wirelinerun wr)
        }


        private void deleteWirelineRun(WirelineRun wr)
        {
            //ARS-20120120
            WirelineRunCancelEventArgs e = new WirelineRunCancelEventArgs(wr, getSessionKey(), 1);

            if (WirelineRunDeleting != null)
            {
                WirelineRunDeleting(this, e);
            }

            if (e.Cancel)
            {
                OnErrorDeleting(string.Empty, string.Empty);
                return;
            }

            OnRunExecuteDelete(wr);
            OnWirelineRunDeleted();
        }


        private void OnWellExecuteDelete(WellEventArgs eventArgs)
        {
            string sessionKey = getSessionKey();
            IWell well = wellDataFacade.GetWellByID(sessionKey, eventArgs.WellID);
            LogDataFacade logDataFacade = new LogDataFacade();

            try
            {
                //ARS-20120121
                foreach (SideTrack st in well.SideTracks)
                {
                    IList curves = logDataFacade.GetCurveList(sessionKey, st);

                    foreach (Curve curve in curves)
                    {
                        logDataFacade.Delete(sessionKey, curve);
                    }

                    st.CascadeDelete(sessionKey);
                }
                //end of ARS-20120121

              //Cascade delete all here!
              wellDataFacade.CascadeDelete(getSessionKey(), well);
            }
            catch (PersistenceException ex)
            {
                OnErrorDeleting(ex.Message, ex.InnerException.Message);
            }
        }

        private void OnSuiteExecuteDelete(WirelineSuite suite)
        {
            try
            {
              wirelineFacade.CascadeDelete(getSessionKey(), suite);
            }
            catch (PersistenceException ex)
            {
                OnErrorDeleting(ex.Message, ex.InnerException.Message);
            }
        }

        private void OnRunExecuteDelete(WirelineRun run)
        {
            try
            {
              wirelineFacade.CascadeDelete(getSessionKey(), run);   
              contextMenuNode.Remove();
            }
            catch (PersistenceException ex)
            {
                OnErrorDeleting(ex.Message, ex.InnerException.Message);
            }
        }

        private void showWellDialog(WellEditUserControl wellEditUserControl)
        {
            using (WellEdit wellEditForm = new WellEdit(wellEditUserControl))
            {
                if (wellEditForm.ShowDialog() == DialogResult.OK)
                {
                    if (WellUpdated != null)
                        WellUpdated(this, new EventArgs());

                    ReloadControls();
                    tvwMain.SelectedNode = findNode(wellEditUserControl.Well);
                    IsCancel = !addOnly;


                }
                else
                {
                    IsCancel = addOnly;
                }
            }
        }
       
        private IWell getWell(TreeNodeGuid node)
        {
            IWell well = null;
            if (isWellNode(node))
            {
                well = wellDataFacade.GetWellByID(getSessionKey(), node.ID);
            }
            return well;
        }

        private static bool isWellNode(TreeNode node)
        {
            if (node != null)
                return node.Tag is IWell;

            return false;
        }

        private void importDataToWell()
        {
            if (ImportJob != null)
                ImportJob(getWell(contextMenuNode).Project, getWell(contextMenuNode));
        }

        private static bool isRootNode(TreeNode node)
        {
            if (node != null)
                return node.Tag.ToString() == RootNodeTag;

            return false;
        }

        #endregion

        #region ContextMenuHelper

        public void BuildContextMenuHelper()
        {
            if (!addOnly) return;
            ShowContextMenuHelper();
            btnAddProjectWellSuite.Visible  = false; //YFC 20260605 Add For Remark Button Add Suite
            btnAddWellSuiteRun.Visible = false;  //YFC 20260605 Add For Remark Button Add Run
        }

        private void ShowContextMenuHelper()
        {
            SetHelperPanel(addOnly);
            contextMenuNode = (TreeNodeGuid)tvwMain.SelectedNode;
            manageContextMenu();
        }

        private void ShowContextMenuHelper(bool isEnableProjectWellSuite, bool isEnableWellSuiteRun, string strProjectWellSuite, string strWellSuiteRun)
        {
            if (!buttonHelperPanel.Visible)
                return;

            btnAddProjectWellSuite.Text = strProjectWellSuite;
            btnAddWellSuiteRun.Text = strWellSuiteRun;

            //Check buttons permissions
            switch (btnAddProjectWellSuite.Text)
            {
                case ToolKeyAddProject:
                    btnAddWellSuiteRun.Enabled = commandFactory.CanExecute(ActionNames.AddNewWell, this, getSessionKey(), new Well());
                    if (isRootNode(contextMenuNode))
                        btnAddWellSuiteRun.Enabled = isEnableWellSuiteRun;
                    break;
                case ToolKeyAddWell:
                    btnAddProjectWellSuite.Enabled = isEnableProjectWellSuite && commandFactory.CanExecute(ActionNames.AddNewWell, this, getSessionKey(), new Well());
                    btnAddWellSuiteRun.Enabled = isEnableWellSuiteRun && wirelineFacade.HasSavePermission(getSessionKey(), new WirelineSuite((ISideTrack)((Well)contextMenuNode.Tag).SideTracks[0]));
                    break;
                case ToolKeyAddSuite:
                    bool canSave = wirelineFacade.HasSavePermission(getSessionKey(), contextMenuNode.Tag);
                    btnAddProjectWellSuite.Enabled = isEnableProjectWellSuite && canSave;
                    btnAddWellSuiteRun.Enabled = isEnableWellSuiteRun && canSave;
                    if (isWirelineRunNode(contextMenuNode))
                        btnAddProjectWellSuite.Enabled = isEnableProjectWellSuite;
                    break;
                default:
                    btnAddProjectWellSuite.Enabled = isEnableProjectWellSuite;
                    btnAddWellSuiteRun.Enabled = isEnableWellSuiteRun;
                    break;
            }
        }

        private void btnAddProjectWellSuite_Click(object sender, EventArgs e)
        {
            AddProjectWellSuiteRun(btnAddProjectWellSuite.Text);
        }

        private void btnAddWellSuiteRun_Click(object sender, EventArgs e)
        {
            AddProjectWellSuiteRun(btnAddWellSuiteRun.Text);
        }

        private void AddProjectWellSuiteRun(string projectWellSuiteRun)
        {
            switch (projectWellSuiteRun)
            {
                case ToolKeyAddWell:
                    {
                        addWell();
                        break;
                    }
                case ToolKeyAddSuite:
                    {
                        addWirelineSuite();
                        break;
                    }
                case ToolKeyAddRun:
                    {
                        addWirelineRun();
                        break;
                    }
                default:
                    {
                        addProject();
                        break;
                    }
            }
            tvwMain.Focus();
        }

        private void SetWirelineRunPanel()
        {
            treeViewPanel.Dock = addOnly ? DockStyle.Top : DockStyle.Fill;
            SetHelperPanel(addOnly);
        }

        private void SetHelperPanel(bool isVisible)
        {
            buttonHelperPanel.Visible = isVisible;
        }

        #endregion

        #region WirelineRun Selector Import Helper

        public bool IsTreeViewMainEmpty()
        {
            if (tvwMain.Nodes[0].Nodes.Count == 0)
                return true;
            return false;
        }

        public void addWirelineRunSelectorHelper(Project newProject)
        {
            AdministrationFacade adminFacade = new AdministrationFacade();
            IList logoList = adminFacade.GetLogos(getSessionKey());

            if (logoList == null || logoList.Count == 0)
                return;

            Logo objLogo = logoList[0] as Logo;

            if (objLogo != null)
            {
                newProject.Logo = objLogo;
            }

            wellDataFacade.Save(getSessionKey(), newProject);
            ReloadControls();
            tvwMain.SelectedNode = findNode(newProject);
        }

        public void addWirelineRunSelectorHelperNoRefresh(Project newProject)
        {
            AdministrationFacade adminFacade = new AdministrationFacade();
            IList logoList = adminFacade.GetLogos(getSessionKey());

            if (logoList == null || logoList.Count == 0)
                return;

            Logo objLogo = logoList[0] as Logo;

            if (objLogo != null)
            {
                newProject.Logo = objLogo;
            }

            wellDataFacade.Save(getSessionKey(), newProject);
        }

        public void addWirelineRunSelectorHelper(Project newProject, Well newWell)
        {
            addWirelineRunSelectorHelper(newProject);

            newWell.Project = newProject;
            IList listDataSource = new AdministrationFacade().GetDataSources(getSessionKey());
            newWell.DataSource = (DataSource)listDataSource[0];
            wellDataFacade.Save(getSessionKey(), newWell);

            SideTrack sideTrack = new SideTrack();
            sideTrack.Well = newWell;
            sideTrack.IsSideTrack = false;
            sideTrack.WellType = "Main";
            newWell.SideTracks.Add(sideTrack);
            wellDataFacade.Save(getSessionKey(), sideTrack);

            ReloadControls();
            tvwMain.SelectedNode = findNode(newWell);
        }

        public void addWirelineRunSelectorHelper(Project newProject, Well newWell, WirelineSuite newWirelineSuite)
        {
            addWirelineRunSelectorHelper(newProject, newWell);

            newWirelineSuite.SideTrack = newWell.SideTracks[0] as ISideTrack;
            wirelineFacade.Save(getSessionKey(), newWirelineSuite);

            ReloadControls();
            tvwMain.SelectedNode = findNode(newWirelineSuite);
        }

        //YFC 20260304 == Add For LWD Run
        public void addLWDRunSelectorHelper(Project newProject, Well newWell, LWDRun newLWDRun)
        {
            addWirelineRunSelectorHelper(newProject, newWell);

            newLWDRun.SideTrack = newWell.SideTracks[0] as ISideTrack;
            wirelineFacade.Save(getSessionKey(), newLWDRun);

            ReloadControls();
            tvwMain.SelectedNode = findNode(newLWDRun);
        }

        public void addWirelineRunSelectorHelper(Project newProject, Well newWell, WirelineSuite newWirelineSuite, WirelineRun newWirelineRun)
        {
            addWirelineRunSelectorHelper(newProject, newWell, newWirelineSuite);
            newWirelineRun.WirelineSuite = newWirelineSuite;
            wirelineFacade.Save(getSessionKey(), newWirelineRun);

            ReloadControls();
            tvwMain.SelectedNode = findNode(newWirelineRun);
        }

        #endregion                

        #region WirelineRun Selector import security

        public void setWirelineRunImportSecurity(WirelineRunSelector wirelineRunSelector, Hashtable objToCheck)
        {                       
            // Well = (Do not import)
            // '(Do not import)' is chosen for 'Well' column, which means data will be entried into existing well
            // and treeview will show both project and well.

            // disabling nodes with no write permissions to be chosen
            foreach (TreeNode projectNode in wirelineRunSelector.tvwMain.Nodes[0].Nodes)
            {
                foreach (TreeNode wellNode in projectNode.Nodes)
                {
                    if ((!wirelineFacade.HasSavePermission(getSessionKey(), objToCheck[wellNode.Tag])) &&
                        (objToCheck[wellNode.Tag] != null))
                    {
                        setReadOnlyNode(wellNode, "You don't have write permission");
                    }
                }
            }
        }

        // change node image and set tool tip text of the bottom-most node
        public void setReadOnlyNode(TreeNode node, string toolTipText)
        {
            // find child node,
            if (node.Nodes.Count > 0)
            {
                foreach (TreeNode child in node.Nodes)
                {
                    setReadOnlyNode(child, toolTipText);
                }
            }
            else
            {
                // Set the treeview image
                node.ImageIndex = ImageIndexCross;
                node.SelectedImageIndex = ImageIndexCross;
                node.ToolTipText = toolTipText;
            }
        }


        public bool IsProjectReadOnly(TreeNode projectNode)
        {
            foreach (TreeNode wellNode in projectNode.Nodes)
            {
                // if _a_well_ in the project has write permission, then the project can be written
                if (!wirelineFacade.HasSavePermission(getSessionKey(), wellNode.Tag))
                {
                    return false;
                }                
            }
            return true;
        }



        #endregion
    }
}
