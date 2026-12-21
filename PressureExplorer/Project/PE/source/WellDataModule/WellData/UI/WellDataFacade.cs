using System;
using System.Collections;
using RWeb6.BO.WellData;

namespace RWeb6.UI.Windows.WellData
{
	/// <summary>
	/// Summary description for WellDataFacade.
	/// </summary>
	public class WellDataFacade
	{
		private static WellDataFacade instance = null;
		private Hashtable wellForms = new Hashtable();
		private Hashtable projectForms = new Hashtable();

		private WellDataFacade()
		{
		}

		public static WellDataFacade Instance()
		{
			if(instance == null)
			{
				instance = new WellDataFacade();
			}
			return instance;
		}

		public System.Windows.Forms.Form CreateForm(object obj)
		{
			if(obj.GetType() == typeof(RWeb6.BO.WellData.Well))
			{
				return CreateWellForm((RWeb6.BO.WellData.Well) obj);
			}
			else if(obj.GetType() == typeof(RWeb6.BO.WellData.Project))
			{
				return CreateProjectForm((RWeb6.BO.WellData.Project) obj);
			}
			else
			{
				return null;
			}
		}

		public WellForm CreateWellForm(RWeb6.BO.WellData.Well well)
		{
			WellForm wf = (WellForm) wellForms[well.ID];
			if(wf == null || wf.IsDisposed)
			{
				wf = new WellForm(well);
				wellForms[well.ID] = wf;
			}
			wf.Text = well.WellName + " [Well]";
			return wf;
		}	
	
		public ProjectForm CreateProjectForm(RWeb6.BO.WellData.Project project)
		{
			ProjectForm pf = (ProjectForm) projectForms[project.ID];
			if(pf == null || pf.IsDisposed)
			{
				pf = new ProjectForm(project);
				projectForms[project.ID] = pf;
			}
			pf.Text = project.ProjectName + " [Project]";
			return pf;
		}
	}
}
