using System;
using System.Collections;
using System.Windows.Forms;
using RWeb6.BO.WellData;

namespace RWeb6.UI.Windows.WellData
{
	/// <summary>
	/// Summary description for WellModule.
	/// </summary>
	public class WellModule : IModule
	{
		private const string ModuleName = "Well Data";
		private const string ModuleItemData = "Data";
		private const string ModuleItemProject = "Project";
		private const string ModuleItemWell = "Well Information";
		private const string ModuleItemSideTrack = "SideTrack";
		private const string ModuleItemLookUp = "Look Up";
		private const string ModuleItemWellClassification = "WellClasification";		
		private WellDataFacade wf = new WellDataFacade();
		private ModuleImage images = new ModuleImage();
		private IList list = null;

		public WellModule()
		{
		}

		public ProjectTree GetProjectTree()
		{
			ProjectTree pt = new ProjectTree();
			pt.Populate();
			return pt;
		}

		#region IModule Members

		public System.Collections.IList GetList(ModuleItem moduleItem)
		{
			switch(moduleItem.Name)
			{
				case ModuleItemProject:
					return wf.GetAllProjects();					
				case ModuleItemWell:
					if(list == null)
					{
						list = wf.GetAllWells();
					}
					return list;					
				case ModuleItemSideTrack:
					return wf.GetAllSideTracks();			
				default:
					return null;
			}			
		}

		public ModuleItems GetModuleItems()
		{
			ModuleItems mis = new ModuleItems();
			mis.Add(new ModuleItem(this, ModuleItemWell, ModuleItemWell, images.GetImage(ModuleImage.ImageWell)));
			//mis.Add(new ModuleItem(this, ModuleItemProject, ModuleItemProject, images.GetImage(ModuleImage.ImageProject)));
			
//			ModuleItem mi = new ModuleItem(ModuleItemData, images.GetImage(ModuleImage.ImageProject));
//			mi.ChildItems.Add(new ModuleItem(ModuleItemProject));
//			mi.ChildItems.Add(new ModuleItem(ModuleItemWell, images.GetImage(ModuleImage.ImageWell)));			
//			mi.ChildItems.Add(new ModuleItem(ModuleItemSideTrack));
//			mis.Add(mi);
//
//			ModuleItem mi2 = new ModuleItem(ModuleItemLookUp);
//			mi2.ChildItems.Add(new ModuleItem(ModuleItemWellClassification));
//			mis.Add(mi2);

			return mis;
		}

		public string Name
		{
			get { return ModuleName; }
		}

		public Form GetEditForm(ModuleItem moduleItem, object id)
		{
			//return new Form1();
			switch(moduleItem.Name)
			{
				case ModuleItemProject:
					Project p = wf.GetProjectByID((Guid) id);
					ProjectForm pfm = new ProjectForm(p);
					return pfm;
				case ModuleItemWell:
					Well w = wf.GetDataByID((Guid) id);
					WellForm wfm = new WellForm(w);
					return wfm;
				default:
					return null;
			}			
		}

		public DataGridColumn[] GetDataGridColumn(ModuleItem moduleItem)
		{
			switch(moduleItem.Name)
			{
				case ModuleItemProject:
					return getProjectDataGridColumn();
				case ModuleItemWell:
					return getWellDataGridColumn();
				default:
					return null;
			}
		}

		#endregion

		private DataGridColumn[] getProjectDataGridColumn()
		{
			DataGridColumn[] columns = new DataGridColumn[4];
			columns[0] = new DataGridColumn("ID", "ID", typeof(Guid), true, false);
			columns[1] = new DataGridColumn("ProjectName", "Project", typeof(string), false, true);
			columns[2] = new DataGridColumn("ProjectOwner", "Project Owner", typeof(string), false, true);
			columns[3] = new DataGridColumn("Project Remark", "Project Remark", typeof(string), false, true);
			return columns;
		}

		private DataGridColumn[] getWellDataGridColumn()
		{
			DataGridColumn[] columns = new DataGridColumn[9];
			columns[0] = new DataGridColumn("ID", "ID", typeof(Guid), true, false);
			columns[1] = new DataGridColumn("Project", "Project", typeof(string), false, true);
			columns[2] = new DataGridColumn("WellName", "Well Name", typeof(string), false, true);
			columns[3] = new DataGridColumn("ContractOperator", "Contract Operator", typeof(string), false, true);
			columns[4] = new DataGridColumn("Field", "Field", typeof(string), false, true);
			columns[5] = new DataGridColumn("Location", "Location", typeof(string), false, true);
			columns[6] = new DataGridColumn("UWI", "UWI", typeof(string), false, true);
			columns[7] = new DataGridColumn("Api", "Api", typeof(string), false, true);
			columns[8] = new DataGridColumn("LicenseNumber", "Permit/License Number", typeof(string), false, true);
			return columns;
		}
	}
}
