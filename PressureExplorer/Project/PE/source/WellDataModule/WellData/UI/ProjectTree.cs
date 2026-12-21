using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Windows.Forms;
using RWeb6.FW;
using RWeb6.BO.WellData;
using Infragistics.Win.UltraWinTree;

namespace RWeb6.UI.Windows.WellData
{
	/// <summary>
	/// Represents collection of projects and wells in a tree.
	/// </summary>
	public class ProjectTree : System.Windows.Forms.UserControl
	{		
		public delegate void ChangeSelectedObject(object sender, ProjectTreeEventArgs e);
		public event ChangeSelectedObject SelectedObjectChanged;
		public delegate void Temp(object sender, EventArgs e);
		public event Temp CanYouSeeMe;
		//public event Temp CanYouSeeMeToo;

		#region Private members

		private const int ImageIndexProject = 2;
		private const int ImageIndexSelectedProject = 2;
		private const int ImageIndexWell = 0;		
		private const int ImageIndexProhibitedWell = 1;

		private System.ComponentModel.IContainer components;		
		private System.Windows.Forms.TreeView tvwWells;
		private System.Windows.Forms.ImageList imageList;
		private System.Windows.Forms.ContextMenu cmnWell;
		private System.Windows.Forms.MenuItem menuItem1;
		private System.Windows.Forms.MenuItem menuItem2;
		private System.Windows.Forms.MenuItem menuItem3;
		private System.Windows.Forms.MenuItem menuItem4;
		private System.Windows.Forms.MenuItem menuItem5;
		private System.Windows.Forms.MenuItem menuItem6;
		private System.Windows.Forms.MenuItem menuItem7;
		private System.Windows.Forms.ImageList imageList1;
		private Infragistics.Win.UltraWinTree.UltraTree ultraTree;
		private IList projects;

		#endregion

		#region Constructor

		public ProjectTree()
		{
			// This call is required by the Windows.Forms Form Designer.
			InitializeComponent();
		}
		
		#endregion

		#region Accessors

		public IList Projects
		{
			get { return projects; }
			set { projects = value; }
		}

		public BOBase SelectedObject
		{
			get 
			{ 
				//Guid id = ((TreeNodeGuid) tvwWells.SelectedNode).ID;
				Guid id = new Guid(ultraTree.ActiveNode.Key);
				return getBusinessObject(id);
			}
		}

		public IList SelectedObjects
		{
			get
			{
				IList selectedObjects = new ArrayList();
				return null;																 
			}
		}
		
		#endregion

		#region Public methods

		public void Populate()
		{
			//buildProjectTree(tvwWells);
			buildProjectTree(ultraTree);
		}

		public override void Refresh()
		{
			// not sure..how to refresh
			base.Refresh();
		}

		#endregion

		#region Protected/Private methods

		/// <summary> 
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if(components != null)
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
		}

		private void buildProjectTree(TreeView tree)
		{
			// get data
			RWeb6.BO.WellData.WellDataFacade wf = new RWeb6.BO.WellData.WellDataFacade();
			projects = wf.GetAllProjects();
			
			// build tree from collection
			foreach(Project p in projects)
			{
				int index = tree.Nodes.Add(new TreeNodeGuid(p.ProjectName));
				TreeNodeGuid projectNode = (TreeNodeGuid) tree.Nodes[index];
				setTreeNodeAttribute(projectNode, p.ID, ImageIndexProject, ImageIndexProject);

				foreach(Well w in p.Wells)
				{
					SideTrack main = w.GetMainSideTrack();					
					index = projectNode.Nodes.Add(new TreeNodeGuid(w.WellName));
					TreeNodeGuid wellNode = (TreeNodeGuid) projectNode.Nodes[index];
					setTreeNodeAttribute(wellNode, w.ID, ImageIndexWell, ImageIndexWell);

					if(w.SideTracks.Count > 1)
					{						
						foreach(SideTrack st in w.SideTracks)
						{
							if(st.IsSideTrack && main.ID == st.ParentHole.ID)
							{
								index = wellNode.Nodes.Add(new TreeNodeGuid(st.WellType));
								TreeNodeGuid sideTrackNode = (TreeNodeGuid) wellNode.Nodes[index];
								setTreeNodeAttribute(sideTrackNode, st.ID, ImageIndexWell, ImageIndexWell);

								// build sidetrack's childs recursively
								buildSideTrackChildNodes(sideTrackNode, st);
							}
						}
					}
				}
			}
		}

		private void buildSideTrackChildNodes(TreeNodeGuid sideTrackNode, SideTrack sideTrack)
		{
			if(sideTrack.SideTracks == null)
			{
				return;
			}
			foreach(SideTrack st in sideTrack.SideTracks)
			{
				int index = sideTrackNode.Nodes.Add(new TreeNodeGuid(st.WellType));
				TreeNodeGuid childNode = (TreeNodeGuid) sideTrackNode.Nodes[index];
				setTreeNodeAttribute(childNode, st.ID, ImageIndexWell, ImageIndexWell);
				buildSideTrackChildNodes(childNode, st);
			}			
		}

		private void setTreeNodeAttribute(TreeNodeGuid node, Guid id, int imageIndex, int selectedImageIndex)
		{
			node.ID = id;
			node.ImageIndex = imageIndex;
			node.SelectedImageIndex = selectedImageIndex;				
		}

		private void buildProjectTree(UltraTree tree)
		{
			RWeb6.BO.WellData.WellDataFacade wf = new RWeb6.BO.WellData.WellDataFacade();
			projects = wf.GetAllProjects();
			
			// build tree from collection
			foreach(Project p in projects)
			{				
				UltraTreeNode projectNode = tree.Nodes.Add(p.ID.ToString(), p.ProjectName);
				projectNode.LeftImages.Add(imageList.Images[2]);

				foreach(Well w in p.Wells)
				{
					SideTrack main = w.GetMainSideTrack();					
					UltraTreeNode wellNode = projectNode.Nodes.Add(w.ID.ToString(), w.WellName);
					wellNode.LeftImages.Add(imageList.Images[0]);

					if(w.SideTracks.Count > 1)
					{						
						foreach(SideTrack st in w.SideTracks)
						{
							if(st.IsSideTrack && main.ID == st.ParentHole.ID)
							{
								UltraTreeNode sideTrackNode = wellNode.Nodes.Add(st.ID.ToString(), st.WellType);
								sideTrackNode.LeftImages.Add(imageList.Images[0]);

								// build sidetrack's childs recursively
								buildSideTrackChildNodes(sideTrackNode, st);
							}
						}
					}
				}
			}			
		}

		private void buildSideTrackChildNodes(UltraTreeNode sideTrackNode, SideTrack sideTrack)
		{
			if(sideTrack.SideTracks == null)
			{
				return;
			}
			foreach(SideTrack st in sideTrack.SideTracks)
			{
				UltraTreeNode childNode = sideTrackNode.Nodes.Add(st.ID.ToString(), st.WellType);
				childNode.LeftImages.Add(imageList.Images[0]);
				buildSideTrackChildNodes(childNode, st);
			}			
		}

		private void tvwWells_AfterSelect(object sender, System.Windows.Forms.TreeViewEventArgs e)
		{
			if(SelectedObjectChanged == null)
			{
				return;
			}
			SelectedObjectChanged(this, new ProjectTreeEventArgs(this.SelectedObject));
			CanYouSeeMe(null, null);
		}

		private BOBase getBusinessObject(Guid id)
		{
			foreach(Project p in projects)
			{
				if(p.ID == id)
				{
					return p;
				}
				foreach(Well w in p.Wells)
				{
					if(w.ID == id)
					{
						return w;
					}
					foreach(SideTrack st in w.SideTracks)
					{
						if(st.ID == id)
						{
							return st;
						}
					}
				}
			}
			return null;
		}

		#endregion

		#region Component Designer generated code
		/// <summary> 
		/// Required method for Designer support - do not modify 
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.Resources.ResourceManager resources = new System.Resources.ResourceManager(typeof(ProjectTree));
			this.tvwWells = new System.Windows.Forms.TreeView();
			this.imageList = new System.Windows.Forms.ImageList(this.components);
			this.cmnWell = new System.Windows.Forms.ContextMenu();
			this.menuItem1 = new System.Windows.Forms.MenuItem();
			this.menuItem2 = new System.Windows.Forms.MenuItem();
			this.menuItem3 = new System.Windows.Forms.MenuItem();
			this.menuItem4 = new System.Windows.Forms.MenuItem();
			this.menuItem5 = new System.Windows.Forms.MenuItem();
			this.menuItem6 = new System.Windows.Forms.MenuItem();
			this.menuItem7 = new System.Windows.Forms.MenuItem();
			this.imageList1 = new System.Windows.Forms.ImageList(this.components);
			this.ultraTree = new Infragistics.Win.UltraWinTree.UltraTree();
			((System.ComponentModel.ISupportInitialize)(this.ultraTree)).BeginInit();
			this.SuspendLayout();
			// 
			// tvwWells
			// 
			this.tvwWells.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tvwWells.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((System.Byte)(0)));
			this.tvwWells.ImageList = this.imageList;
			this.tvwWells.Location = new System.Drawing.Point(0, 0);
			this.tvwWells.Name = "tvwWells";
			this.tvwWells.Size = new System.Drawing.Size(296, 310);
			this.tvwWells.TabIndex = 0;
			this.tvwWells.MouseDown += new System.Windows.Forms.MouseEventHandler(this.tvwWells_MouseDown);
			this.tvwWells.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.tvwWells_AfterSelect);
			// 
			// imageList
			// 
			this.imageList.ImageSize = new System.Drawing.Size(16, 16);
			this.imageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList.ImageStream")));
			this.imageList.TransparentColor = System.Drawing.Color.Transparent;
			// 
			// cmnWell
			// 
			this.cmnWell.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
																					this.menuItem1,
																					this.menuItem2,
																					this.menuItem3,
																					this.menuItem4,
																					this.menuItem5,
																					this.menuItem6,
																					this.menuItem7});
			// 
			// menuItem1
			// 
			this.menuItem1.Index = 0;
			this.menuItem1.Text = "&Open";
			// 
			// menuItem2
			// 
			this.menuItem2.Index = 1;
			this.menuItem2.Text = "-";
			// 
			// menuItem3
			// 
			this.menuItem3.Index = 2;
			this.menuItem3.Text = "Cu&t";
			// 
			// menuItem4
			// 
			this.menuItem4.Index = 3;
			this.menuItem4.Text = "Cop&y";
			// 
			// menuItem5
			// 
			this.menuItem5.Index = 4;
			this.menuItem5.Text = "&Paste";
			// 
			// menuItem6
			// 
			this.menuItem6.Index = 5;
			this.menuItem6.Text = "&Delete";
			// 
			// menuItem7
			// 
			this.menuItem7.Index = 6;
			this.menuItem7.Text = "Rena&me";
			// 
			// imageList1
			// 
			this.imageList1.ImageSize = new System.Drawing.Size(16, 16);
			this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
			this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
			// 
			// ultraTree
			// 
			this.ultraTree.Dock = System.Windows.Forms.DockStyle.Fill;
			this.ultraTree.Location = new System.Drawing.Point(0, 0);
			this.ultraTree.Name = "ultraTree";
			this.ultraTree.Size = new System.Drawing.Size(296, 310);
			this.ultraTree.TabIndex = 1;
			this.ultraTree.AfterSelect += new Infragistics.Win.UltraWinTree.AfterNodeSelectEventHandler(this.ultraTree_AfterSelect);
			// 
			// ProjectTree
			// 
			this.Controls.Add(this.ultraTree);
			this.Controls.Add(this.tvwWells);
			this.Name = "ProjectTree";
			this.Size = new System.Drawing.Size(296, 310);
			((System.ComponentModel.ISupportInitialize)(this.ultraTree)).EndInit();
			this.ResumeLayout(false);

		}
		#endregion

		private void tvwWells_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
		{
		
		}

		private void ultraTree_AfterSelect(object sender, Infragistics.Win.UltraWinTree.SelectEventArgs e)
		{
			if(SelectedObjectChanged == null)
			{
				return;
			}
			SelectedObjectChanged(this, new ProjectTreeEventArgs(this.SelectedObject));			
		}
	}
}
