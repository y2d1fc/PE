using System;
using System.ComponentModel;
using System.Windows.Forms;
using FW.Persistence.Interface;
using RWeb.Infrastructure.Interface;
using RWeb6.BO.WellData;
using System.Collections;
using RWeb6.FW.Persistence;
using log4net;
using RWeb6.FW.Administration;
using RWeb6.WellData.Properties;
using Microsoft.Practices.CompositeUI.EventBroker;
using RWeb.WellData.Interface;
using RWeb.Infrastructure.SharedUI.Interface.Services;
using Microsoft.Practices.CompositeUI;
using RWeb.Infrastructure.Layout;
using RWeb6.FW.Units;

namespace RWeb6.UI.Windows.WellData
{
    public partial class ProjectEditUserControl : DockableUserControl, IProjectEditUserControl,ISessionKeyProvider
    {

        #region Constructor

        public ProjectEditUserControl()
        {
            InitializeComponent();
            facade = new WellDataFacade();
            adminFacade = new AdministrationFacade();
        }

        public ProjectEditUserControl(IProject project)
            : this()
        {
            currentProject = project as Project;
        }

        public ProjectEditUserControl(bool creating)
            : this()
        {
            this.creating = creating;
        }

        #endregion

        #region Variables

        private readonly WellDataFacade facade;
        private Project currentProject;
        private bool creating;

        //To set logo
        private readonly AdministrationFacade adminFacade;
        private IList logoList;
        private DialogResult dialogResult;
        private IToolbarExtentionService toolbarService = null;
        private bool isReadOnly = true;

        //Session Key for this Control
        private readonly string _sessionKey = Guid.NewGuid().ToString();

        #endregion

        #region Properties

        public Project Project
        {
            get { return currentProject; }
            set { currentProject = value; }
        }

        public bool IsReadOnly
        {
            get { return isReadOnly; }
            set
            {                
                isReadOnly = value;
                setFormState();
            }
        }

        [ServiceDependency]
        public IToolbarExtentionService ToolbarService
        {
            set { toolbarService = value; }
        }
       
        #endregion

        #region Events & delegate

        public delegate void ProjectCancelEventHandler(Object sender, ProjectCancelEventArgs e);
        
        public event ProjectCancelEventHandler ProjectDeleting;
        public event EventHandler ProjectDeleted;

        public delegate void ProjectEventHandler(WellEventArgs e);
        public event ProjectEventHandler ProjectUpdate;        
        public event ProjectEventHandler ProjectAddWell;

        #endregion

        #region CAB Event Publications

        [EventPublication(RWeb.Infrastructure.Interface.Constants.EventTopicNames.ProjectsUpdated, PublicationScope.Global)]
        public event EventHandler<EventArgs> ProjectsUpdated;

        #endregion

        #region Logger

        private static readonly ILog logger = LogManager.GetLogger(typeof(ProjectEditUserControl));

        #endregion

        #region Control Event handlers

        private void ProjectEditUserControl_Load(object sender, EventArgs e)
        {
            if (creating)
            {
                AddNewProject();
                setAddProjectLayout();
            }
            else
            {
                if (currentProject != null)
                {
                    setControls(currentProject);
                }
                if (Parent != null)
                    Parent.Text = "Edit Project";
            }

            logoList = adminFacade.GetLogos(this.SessionKey);
        }

        private void txtProjectName_Validating(object sender, CancelEventArgs e)
        {
            if (String.IsNullOrEmpty(txtProjectName.Text.Trim()) && !btnCancel.ContainsFocus && creating)
            {
                MessageBox.Show(string.Format(RWeb6.WellData.Properties.Resources.FieldEmptyWarning, "Project name"), RWeb6.WellData.Properties.Resources.DataEntryErrorCaption, MessageBoxButtons.OK, MessageBoxIcon.Error);
                e.Cancel = true;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (currentProject != null || creating)
                saveProject();

            OnProjectUpdate();
            OnProjectsUpdated(new EventArgs());

            setEditProjectLayout();
            dialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (currentProject != null)
            {
                facade.Refresh(this.SessionKey, currentProject);
            }

            dialogResult = DialogResult.Cancel;
            
            setControls(currentProject);
        }

        #endregion

        #region Private methods

        private void saveProject()
        {
            if (creating)
            {
                currentProject = new Project();
                setDefaultLogo(currentProject);
            }

            recordChanges(currentProject);

            try
            {
              ParentForm.DialogResult = DialogResult.None;
                facade.Save(_sessionKey, currentProject);
                ParentForm.DialogResult = DialogResult.OK;
            }
            catch (PersistenceException ex)
            {
                logger.Error(System.Threading.Thread.CurrentPrincipal.Identity.Name + " cannot create \"" + currentProject.ProjectName + "\" selectedProject.", ex);
                MessageBox.Show(string.Format(Resources.SaveFailedErrorMessage, "Project", ex.Message), Resources.ErrorCaption, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                creating = false;
            }
        }

        //TODO: Delete this method, because there is no delete button anymore
        private void deleteProject()
        {
            if (currentProject != null)
            {
                DeleteProject(currentProject);
            }
        }

        //TODO:There is no field to set a logo in the UI. The logo must be set because logo is required field.
        private void setDefaultLogo(Project project)
        {
            if (logoList == null || logoList.Count == 0)
                return;

            Logo objLogo = logoList[0] as Logo;

            if (objLogo != null)
            {
                project.Logo = objLogo;
            }
        }

        #endregion

        #region Public methods

        public bool DeleteProject(IProject project)
        {
            if (MessageBox.Show(string.Format(RWeb6.WellData.Properties.Resources.ProjectDeleteConfirmation, project.ProjectName), RWeb6.WellData.Properties.Resources.DeleteCaption, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return false;
            }

            ProjectCancelEventArgs e = new ProjectCancelEventArgs(project as Project);
            
            if (ProjectDeleting != null)
                ProjectDeleting(this, e);

            try
            {
                if (!e.Cancel)
                {
                  ParentForm.DialogResult = DialogResult.None;
                    facade.Delete(this.SessionKey, project);
                    currentProject = null; //Succesfully deleted. Set current selectedProject to null

                    OnProjectDeleted();

                    ParentForm.DialogResult = DialogResult.OK;
                    return true;
                }
            }
            catch (PersistenceException ex)
            {
                MessageBox.Show(string.Format(Resources.RWeb5DataDeletionFailedErrorMessage, ex.Message), Resources.ErrorCaption, MessageBoxButtons.OK, MessageBoxIcon.Error);
                logger.Error(ex.InnerException.Message);
            }
            return false;
        }

        public DialogResult ShowDialog()
        {
            return dialogResult;
        }

        public void SetLayoutForWorkspace(bool show)
        {
            if (show)
            {
                //gboProjects.Visible = false;
                //gboProjectDetails.Left = gboProjects.Left;
                //btnCancel.Left = gboProjectDetails.Width - btnCancel.Width + gboProjectDetails.Left;
                int delta = btnCancel.Left - btnOK.Left + btnOK.Width;
                btnOK.Left = btnCancel.Left - btnOK.Width - delta;
            }
        }

        internal void SetSelectedProject(Project project)
        {
            currentProject = project;
        }

        public void CancelAddProject()
        {
            setEditProjectLayout();
        }

        #endregion

        #region Utility

        public void DataBind()
        {
            UnitSetter us = new UnitSetter(UnitSystem);
            us.SetUnits(currentProject);
            //TODO: Display current project
            setControls(currentProject);
            _presenter.ToolbarService.State = Mode.Display;
            IsReadOnly = true;            
        }

        public void New()
        {
            currentProject = null;
            AddNewProject();
            setAddProjectLayout();
        }

        public void Save()
        {
            btnOK_Click(btnOK, null);
        }

        public void Cancel()
        {
            btnCancel_Click(btnCancel, null);
        }

        public void Delete()
        {
            deleteProject();

            OnProjectUpdate();
            OnProjectsUpdated(new EventArgs());
        }

        public void VisibleButtons(bool visible)
        {
            btnCancel.Visible = visible;
            btnOK.Visible = visible;
        }

        public void AddNewProject()
        {
            clearTextBox();
            txtProjectName.Text = "New Project";
            txtProjectName.Focus();
            btnOK.Enabled = true;
            creating = true;

            if (Parent != null)
                Parent.Text = "Add Project";
        }

        private void setFormState()
        {
            txtProjectName.ReadOnly = isReadOnly;
            radMetric.Enabled = !isReadOnly;
            radAPI.Enabled = !isReadOnly;
            radCustom.Enabled = !isReadOnly;
            radImperial.Enabled = !isReadOnly;
            txtProjectOwner.ReadOnly = isReadOnly;
            txtProjectAccount.ReadOnly = isReadOnly;
            txtProjectRemarks.ReadOnly = isReadOnly;
        }        

        private void clearTextBox()
        {
            radMetric.Checked = true;
            txtProjectName.Text = string.Empty;
            txtProjectOwner.Text = string.Empty;
            txtProjectAccount.Text = string.Empty;
            txtProjectRemarks.Text = string.Empty;
        }

        private void recordChanges(Project project)
        {
            project.ProjectName = txtProjectName.Text.Trim();
            if (radMetric.Checked)
                project.ProjectUnitsID = radMetric.Tag.ToString();
            else if (radImperial.Checked)
                project.ProjectUnitsID = radImperial.Tag.ToString();
            else if (radAPI.Checked)
                project.ProjectUnitsID = radAPI.Tag.ToString();
            else if (radCustom.Checked)
                project.ProjectUnitsID = radCustom.Tag.ToString();

            project.ProjectOwner = txtProjectOwner.Text;
            project.AccountCode = txtProjectAccount.Text;
            project.ProjectRemarks = txtProjectRemarks.Text;
        }

        private void setControls(Project project)
        {
            if (project != null)
            {
                txtProjectName.Text = project.ProjectName;
                
                switch (project.ProjectUnitsID)
                {
                    case "ImperialUnits_Id":
                        radImperial.Checked = true;
                        break;
                    case "MetricUnits_Id":
                        radMetric.Checked = true;
                        break;
                    case "APIUnits_Id":
                        radAPI.Checked = true;
                        break;
                    case "CustomUnits_Id":
                        radCustom.Checked = true;
                        break;
                }

                txtProjectOwner.Text = project.ProjectOwner;
                txtProjectAccount.Text = project.AccountCode;
                txtProjectRemarks.Text = project.ProjectRemarks;
            }

            creating = false;
        }

        private void setAddProjectLayout()
        {
            btnOK.Enabled = true;
            btnCancel.Enabled = true;
        }

        private void setEditProjectLayout()
        {
            btnOK.Enabled = true;
            btnCancel.Enabled = true;
        }

        #endregion

        #region Event Handlers               

        protected void OnProjectUpdate()
        {
            if (ProjectUpdate != null)
            {
                WellEventArgs e = new WellEventArgs();
                e.ProjectID = currentProject.ID;
                ProjectUpdate(e);
            }
        }

        protected void OnProjectAddWell()
        {
            if (ProjectAddWell != null)
            {
                WellEventArgs e = new WellEventArgs();
                e.ProjectID = currentProject.ID;
                ProjectAddWell(e);
            }
        }

        protected virtual void OnProjectsUpdated(EventArgs eventArgs)
        {
            if (ProjectsUpdated != null)
            {
                ProjectsUpdated(this, eventArgs);
            }
        }

        protected void OnProjectDeleted()
        {
            if (ProjectDeleted != null)
            {
                ProjectDeleted(this, new EventArgs());
            }
        }

        #endregion                      
    
        #region ISessionKeyProvider Members

        public string SessionKey
        {
            get { return this._sessionKey; }
        }

        #endregion
    }
}