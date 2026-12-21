using System;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using FW.Persistence.Interface;
using log4net;
using RWeb.Infrastructure.Interface;
using RWeb.Infrastructure.Module.Constants;
using RWeb6.FW.Units;
using RWeb6.FW.Persistence;
using RWeb6.BO.WellData;
using RWeb6.BO.Geography;
using RWeb6.UI.Windows.Base;
using RWeb6.FW.Administration;
using Microsoft.Practices.CompositeUI.EventBroker;
using RWeb.WellData.Constants;
using RWeb.WellData.Interface;
using RWeb.Infrastructure.SharedUI.Interface;
using RWeb.Infrastructure.Layout;
using RWeb.Infrastructure.Security.RWeb6Security;
using Infragistics.Win.Misc;
using Infragistics.Win;
using Infragistics.Win.UltraWinEditors;
using RWeb6.UI.Windows.Controls;

namespace RWeb6.UI.Windows.WellData
{
    /// <summary>
    /// Represents a UI to add/edit/delete well.
    /// </summary>
    /// <remarks>
    /// 5 Mar 2008 : Created by wahyu.
    /// </remarks>
  public partial class WellEditUserControl : DockableUserControl, IWellEditUserControl, ISessionKeyProvider
    {
      private static readonly ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        #region Events & delegate

        public delegate void WellCancelEventHandler(Object sender, WellCancelEventArgs e);
        public event WellCancelEventHandler WellDeleting;
        public event EventHandler WellDeleted;

        public delegate void WellEventHandler(WellEventArgs e);
        public event WellEventHandler WellUpdate;
        public event WellEventHandler WellDelete;

        public delegate void WellSelectionChangedHandler(WellEventArgs e);
        public event WellSelectionChangedHandler WellSelectionChanged;

        public delegate void WellAddingEventHandler(WellEventArgs e);
        public event WellAddingEventHandler WellAdding;
        public event WellAddingEventHandler WellCancelAdd;
        public event WellAddingEventHandler WellCancelAdding;

        public delegate void SidetrackEventHandler(WellEventArgs e);
        public event SidetrackEventHandler SidetrackAdd;
        public event SidetrackEventHandler SidetrackSelected;

        public delegate void DiaryEventHandler(WellEventArgs e);
        public event DiaryEventHandler DiaryOpened;

        #endregion

        #region CAB Event Publications

        [EventPublication(EventTopicNames.WellsUpdated, PublicationScope.Global)]
        public event EventHandler<EventArgs> WellsUpdated;

        [EventPublication(EventTopicNames.LoadCollection, PublicationScope.Global)]
        public event EventHandler<CollectionEventArgs> OnLoadCollection;

        [EventPublication(EventTopicNames.DataFocus, PublicationScope.Global)]
        public event EventHandler<DataEventArgs> OnDataFocus;

        [EventPublication(EventTopicNames.DataUpdated, PublicationScope.Global)]
        public event EventHandler<DataEventArgs> OnDataUpdated;

        #endregion        

        #region Logging

        private static readonly ILog logger = LogManager.GetLogger(typeof(WellEdit));

        #endregion

        #region Variables

        private readonly WellDataFacade wellDataFacade;

        private IList countries;
        private IList wellElevations;
        private bool creating;
        private Well currentWell;
        private Project destProject;
        private readonly UnitSystem unitSystem;        

        //To set DataSource
        private readonly AdministrationFacade adminFacade;
        private IList listDataSource;
        private DialogResult dialogResult;

        private readonly WellDataFacade welldataFacade = new WellDataFacade();
        
        //Session Key for this User Control
        private readonly string _sessionKey = Guid.NewGuid().ToString();
        private const string FORM_CAPTION = "{0} Well";
        #endregion

      public Well Well
      {
          get { return currentWell;  }
          set { currentWell = value; }
      }

        #region Constructor

        public WellEditUserControl()
        {
            InitializeComponent();
            wellDataFacade = new WellDataFacade();
            adminFacade = new AdministrationFacade();
            unitSystem = UnitSystem.METRIC;        // Set default unit
            if (!DesignMode)
            {
                wellBindingSource.DataSource = typeof(Well);
            }
        }

        public WellEditUserControl(UnitSystem unitSystem):this()
        {
            this.unitSystem = unitSystem;
        }

        public WellEditUserControl(IWell well, UnitSystem unitSystem) : this(unitSystem)
        {
            currentWell = well as Well;
            destProject = ((Well) well).Project as Project;
        }

        public WellEditUserControl(bool creating, IProject project, UnitSystem unitSystem)
            : this(unitSystem)
        {
            this.creating = creating;
            destProject = project as Project;
        }

        #endregion

        #region Form event handlers

      private void WellEdit_Load(object sender, EventArgs e)
      {
          setControlsEditPermission(wellDataFacade.HasSavePermission(_sessionKey, currentWell)); 
          listProjects();
          listCountries();
          listWellElevations();
          listPurpose();

          listDataSource = adminFacade.GetDataSources(_sessionKey);
          DataBind();

          cboWellElevation.SelectionChanged += cboWellElevation_SelectedIndexChanged;
          cboCountry.SelectionChanged += cboCountry_SelectedIndexChanged;
      }

      private void setControlsEditPermission(bool canEdit)
      {
          if (!creating && new CommandFactory().CanExecute(ActionNames.Save, this,_sessionKey, new Well()))
          {
              Parent.Text = canEdit ? Parent.Text : String.Format(FORM_CAPTION, "View");
              foreach (Control parentCtl in Controls)
              {
                  if (parentCtl is TableLayoutPanel)
                  {
                      foreach (Control ctl in parentCtl.Controls)
                      {
                          if (ctl is UltraTextEditor)
                          {
                              ((UltraTextEditor)ctl).ReadOnly = !canEdit;
                          }
                          else if (ctl is ComboEditor)
                          {
                              ((ComboEditor)ctl).ReadOnly = !canEdit;
                          }
                      }
                  }
              }

              txtRigKB.ReadOnly = !canEdit;
              txtRigRT.ReadOnly = !canEdit;
              cboWellElevation.ReadOnly = !canEdit;
              btnOK.Enabled = canEdit;
          }
      }

      private void listPurpose()
      {
          cboPurpose.Items.Clear();

          foreach (WellClassification wellClass in wellDataFacade.GetWellClassificationListByType(SessionKey, WellClassificationType.P))
          {
              cboPurpose.Items.Add(wellClass, wellClass.ClassName);
          }
      }
        #endregion

        #region Control event handlers

        private void cboPurpose_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (currentWell == null)
            {
                return;            
            }

            if (cboPurpose.SelectedItem != null)
            {
                currentWell.Purpose = (WellClassification)cboPurpose.SelectedItem.DataValue;
            }
            else
            {
                currentWell.Purpose = null;
            }
        }

        private void cboCountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (currentWell == null)
            {
                return;
            }

            if (cboCountry.SelectedItem != null)
            {
                currentWell.Country = cboCountry.SelectedItem.DataValue as Country;
            }
            else
            {
                currentWell.Country = null;
            }
        }

        private void cboWellElevation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (currentWell == null)
            {
                return;
            }

            if (cboWellElevation.SelectedItem != null)
            {
                currentWell.WellElevation = ((WellElevation)cboWellElevation.SelectedItem.DataValue);
            }
            else
            {
                currentWell.WellElevation = null;
            }
        }
    
      private void cboProjects_SelectedIndexChanged(object sender, EventArgs e)
      {
          if (cboProjects.SelectedItem != null)
          {
              destProject = cboProjects.SelectedItem.DataValue as Project;
          }
      }      

        private void btnAdd_Click()
        {
            addWell();
            OnWellUpdated(new EventArgs());
            setAddWellLayout();
            Focus();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            dialogResult = DialogResult.None;
            saveWell();

            OnWellUpdate();
            OnWellUpdated(new EventArgs());

            setEditWellLayout();

            dialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (currentWell == null)
            {
                return;
            }
            wellDataFacade.Refresh(SessionKey, currentWell);

            dialogResult = DialogResult.Cancel;

            if (creating)
            {
                OnWellCancelAdding();
                creating = false;
            }

            setEditWellLayout();
        }

        private void QtyBaseTextBox_Validating(object sender, CancelEventArgs e)
        {
            Control txtQtyBase = sender as Control;
            FormUtility.ValidateQtyBaseValue(txtQtyBase);
        }

        private void btnAddSidetrack_Click(object sender, EventArgs e)
        {
            if (currentWell == null)
            {
                throw new RWeb6Exception("No current well.");
            }

            bool hasSidetrack = false;
            IList sideTracks = new WellDataFacade().GetAllSideTracksByWellID(SessionKey, currentWell);
            foreach (SideTrack st in sideTracks)
            {
                if (st.WellType != "Main" && st.IsSideTrack)
                {
                    hasSidetrack = true;
                    break;
                }
            }

            if (!hasSidetrack)
            {
                if (MessageBox.Show("Do you want to add a new sidetrack?", "Empty Data", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    OnSidetrackAdd(currentWell);
                }
                return;
            }

            // show sidetrack editor!!                        
            OnSidetrackSelected(currentWell);

        }

        private void btnDiary_Click(object sender, EventArgs e)
        {
            OnDiaryOpened();
        }

        #endregion

        #region Private methods

        private void saveWell()
        {
          try
          {
            if (currentWell == null)
            {
              return;
            }

            if (_presenter != null)
            {
              _presenter.WorkItem.Services.Get<IWellDataFacade>(true).Save(SessionKey, currentWell);
            }
            else
            {
              wellDataFacade.Save(SessionKey, currentWell);
            }
          }
          catch (PersistenceException ex)
          {
            logger.Error(ex.InnerException.Message);
            MessageBox.Show(string.Format(RWeb6.WellData.Properties.Resources.SaveFailedErrorMessage, "Well", ex.Message), RWeb6.WellData.Properties.Resources.ErrorCaption, MessageBoxButtons.OK, MessageBoxIcon.Error);
          }
        }

        private void listProjects()
        {           
            cboProjects.Items.Clear();
            foreach (Project project in welldataFacade.GetAllProjects(SessionKey))
            {
                cboProjects.Items.Add(project,project.ProjectName);
            }
            
            if (cboProjects.Items.Count<1)
            {
                btnOK.Enabled = false;
            }
     }

        private void listCountries()
        {
            GeographyFacade gf = new GeographyFacade();
            countries = gf.GetAllCountries(SessionKey);
            cboCountry.Items.Clear();

            foreach (Country country in countries)
            {
                cboCountry.Items.Add(country,country.CountryName);
            }
            
            cboCountry.Items.Insert(0, null, "(Please Select)");
            cboCountry.SelectedIndex = 0;
        }

        private void listWellElevations()
        {
            wellElevations = wellDataFacade.GetAllWellElevations(SessionKey);
            cboWellElevation.Items.Clear();

            foreach (IWellElevation item in wellElevations)
            {
                cboWellElevation.Items.Add(item,item.ElevationType);
            }

            cboWellElevation.Items.Insert(0, null, "(Please Select)");
            cboWellElevation.SelectedIndex = 0;
        }

        private void addWell()
        {
            if (cboProjects.Items.Count <1)
            {
                MessageBox.Show(RWeb6.WellData.Properties.Resources.ProjectsEmpty, RWeb6.WellData.Properties.Resources.EmptyDataCaption, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dialogResult = DialogResult.Cancel;
                return;
            }

            currentWell = new Well();
            SetUnitSystem(unitSystem);
            wellBindingSource.DataSource = currentWell;            

            //Set Initial value
            if (destProject != null)
            {
                currentWell.Project = destProject;
                cboProjects.SelectedItem = getItem(cboProjects,destProject); //getRow(cboProjects, destProject);
            }
            else
            {
                currentWell.Project = cboProjects.SelectedItem.DataValue as Project; //getObject<Project>(cboProjects.ActiveRow);
            }

            currentWell.WellName = "New well";

            currentWell.DataSource = (DataSource)listDataSource[0];

            cboPurpose.SelectedIndex = (cboPurpose.Items.Count > 21) ? 21 : 0;//Initial purpose is 'Wildcat'

            currentWell.Status = wellDataFacade.GetWellClassificationByName(SessionKey, "Permitted");//Initial status is 'Permitted'

            //Create default Side Track
            SideTrack sideTrack = new SideTrack();
            sideTrack.Well = currentWell;
            sideTrack.IsSideTrack = false;
            sideTrack.WellType = "Main";
            currentWell.SideTracks.Add(sideTrack);

            setUnitSystem(currentWell);

            setLabel(currentWell);

            creating = true;
            setLabel(currentWell);
        }

      private ValueListItem getItem(UltraComboEditor comboBox, BOBaseGuid obj)
      {
          foreach (ValueListItem item in comboBox.Items)
          {
              if (obj.Equals(item.DataValue))
              {
                  return item;
              }
          }
          return null;
      }

        private void setUnitSystem(IWell well)
        {
            UnitSetter us = new UnitSetter(unitSystem);
            us.SetUnits(well);
        }

        private void setLabel(IWell well)
        {
            if (Parent != null)
            {
                Parent.Text = creating ? String.Format(FORM_CAPTION, "Add") : String.Format(FORM_CAPTION, "Edit");
            }

            lblRigKB.Text = string.Format(RWeb6.WellData.Properties.Resources.LabelRigKB, well.RigKBAboveDatum.Unit.UnitName);
            lblRigRT.Text = string.Format(RWeb6.WellData.Properties.Resources.LabelRigRT, well.RigRTAboveDatum.Unit.UnitName);
        }       

        private void setSelectedWell(Well well)
        {
            SetUnitSystem(unitSystem);
            wellBindingSource.DataSource = well;
            currentWell = well;
            setLabel(well);
        }

        private void setAddWellLayout()
        {            
            btnOK.Enabled = true;
            btnCancel.Enabled = true;            
        }

        private void setEditWellLayout()
        {
            btnOK.Enabled = true;
            btnCancel.Enabled = true;
        }

        /// <summary>
        /// Delete A Well. Return true if a well successfully deleted.
        /// </summary>
        /// <param name="well"></param>
        /// <returns></returns>
        public bool DeleteWell(IWell well)
        {
            if (MessageBox.Show(string.Format(RWeb6.WellData.Properties.Resources.WellDeleteConfirmation, well.WellName), RWeb6.WellData.Properties.Resources.DeleteCaption, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return false;

            try
            {
                if (((BOBaseGuid) well).ID != Guid.Empty)
                {
                    WellCancelEventArgs e = new WellCancelEventArgs(well);

                    if (WellDeleting != null)
                        WellDeleting(this, e);

                    if (e.Cancel == false)
                    {
                        if (_presenter != null)
                        {
                           _presenter.WorkItem.Services.Get<IWellDataFacade>(true).CascadeDelete(SessionKey, well);
                        }
                        else
                        {
                            new WellDataFacade().CascadeDelete(SessionKey, well);
                        }

                        //This event is thrown, but never be catched on PE?
                        if (WellDeleted != null)
                        {
                          WellDeleted(this, new EventArgs());
                        }

                        return true;
                    }
                }
                else
                {
                    creating = false;
                    ParentForm.DialogResult = DialogResult.OK;
                    return true;
                }
                ParentForm.DialogResult = DialogResult.OK;
            }
            catch (PersistenceException ex)
            {
                MessageBox.Show(string.Format(RWeb6.WellData.Properties.Resources.RWeb5DataDeletionFailedErrorMessage, ex.Message), RWeb6.WellData.Properties.Resources.ErrorCaption, MessageBoxButtons.OK, MessageBoxIcon.Error);
                logger.Error(ex.InnerException.Message);
            }
            return false;
        }

        #endregion

        #region Public Methods

        public DialogResult ShowDialog()
        {
            return dialogResult;
        }

        public void SetSelectedWell(IWell well)
        {
            SetUnitSystem(unitSystem);
            currentWell = (Well)well;
            destProject = well.Project as Project;
        }

        public void SetUnitSystem(UnitSystem unitSystem)
        {
            UnitSetter us = new UnitSetter(unitSystem);
            us.SetUnits(currentWell);
        }

        public IWell SelectedWell
        {
            get { return currentWell; }
        }

        internal void AddWell(Project project)
        {
            destProject = project;
            OnWellAdding();
            btnAdd_Click();
        }

        internal void SetSelectedProject(bool createNewWell, Project project)
        {
            if (createNewWell)
            {
                creating = true;
                destProject = project;
            }

            listProjects();
            if(cboProjects.Items.Contains(project))
            {
                cboProjects.SelectedItem = getItem(cboProjects, project);
            }
        }

        public void CancelAddWell()
        {
            btnCancel_Click(new object(), new EventArgs());
        }

        public void Bind(Well well)
        {
            try
            {
                IList sidetracks = new WellDataFacade().GetAllSideTracksByWellID(SessionKey, well);
                IList sts = new ArrayList();
                foreach (SideTrack st in sidetracks)
                {
                    if (st.WellType != "Main" && st.IsSideTrack)
                    {
                        sts.Add(st);
                    }
                }

                UnitSetter us = new UnitSetter(unitSystem);
                foreach (SideTrack st in sts)
                {
                    us.SetUnits(st);
                }

                OnLoadCollectionEvent(sts);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error when getting and binding report to datagrid. Message: " + ex.Message);
            }
        } 

        #endregion

        #region Event Handlers

        protected void OnWellUpdate()
        {
            if (WellUpdate != null)
            {
                WellEventArgs e = new WellEventArgs();
                e.WellID = currentWell.ID;
                e.ProjectID = currentWell.Project.ID;
                WellUpdate(e);
            }
        }

        internal void OnWellDelete(Project project)
        {
            if (WellDelete != null)
            {
                WellEventArgs e = new WellEventArgs();
                e.WellID = currentWell.ID;
                e.ProjectID = project.ID;
                WellDelete(e);
            }
        }

        protected void OnWellSelectionChanged()
        {
            if (WellSelectionChanged != null)
            {
                WellEventArgs e = new WellEventArgs();
                e.WellID = currentWell.ID;

                WellSelectionChanged(e);
            }

            if (!creating)
            {
                SaveWellButton.Enabled = (new CommandFactory()).CanExecute(ActionNames.Save, this,SessionKey, currentWell);
            }
        }

        protected virtual void OnWellUpdated(EventArgs eventArgs)
        {
            if (WellsUpdated != null)
            {
                WellsUpdated(this, eventArgs);
            }
        }

        protected virtual void OnWellAdding()
        {
            if (WellAdding != null)
            {
                WellEventArgs e = new WellEventArgs();
                WellAdding(e);
            }
        }

        protected virtual void OnWellCancelAdd()
        {
            if (WellCancelAdd != null)
            {
                WellEventArgs e = new WellEventArgs();
                e.ProjectID = destProject.ID;
                WellCancelAdd(e);
            }
        }

        protected virtual void OnWellCancelAdding()
        {
            if (WellCancelAdding != null)
            {
                WellEventArgs e = new WellEventArgs();
                e.ProjectID = destProject.ID;
                WellCancelAdding(e);
            }
        }

        private void OnSidetrackAdd(IWell well)
        {
            if (SidetrackAdd != null)
            {
                WellEventArgs e = new WellEventArgs();
                e.WellID = well.ID;
                SidetrackAdd(e);
            }
        }

        private void OnSidetrackSelected(IWell well)
        {
            if (SidetrackSelected != null)
            {
                WellEventArgs e = new WellEventArgs();
                e.WellID = well.ID;
                SidetrackSelected(e);
            }
        }

        protected virtual void OnLoadCollectionEvent(IList sidetracks)
        {
            if (OnLoadCollection != null)
            {
                CollectionEventArgs e = new CollectionEventArgs();
                e.DataType = typeof(SideTrack);
                e.DataSource = sidetracks;
                e.CanEditUnit = true;
                e.UnitSystem = unitSystem;

                OnLoadCollection(this, e);
            }
        }

        protected virtual void OnDataFocusEvent(SideTrack sidetrack)
        {
            if (OnDataFocus != null)
            {
                OnDataFocus(this, new DataEventArgs(sidetrack));
            }
        }

        protected virtual void OnDataUpdatedEvent(SideTrack sidetrack)
        {
            if (OnDataUpdated != null)
            {
                OnDataUpdated(this, new DataEventArgs(sidetrack));
            }
        }

        private void OnDiaryOpened()
        {
            if (DiaryOpened != null)
            {
                WellEventArgs e = new WellEventArgs();
                e.WellID = currentWell.ID;
                DiaryOpened(e);
            }
        }

        #endregion

        #region IWellEditUserControl Members
 
        public UltraButton SaveWellButton
        {
          get 
          {
            return btnOK;
          }
        }

        #endregion

        public void DataBind()
        {
            if (currentWell != null)
            {
                setSelectedWell(currentWell);
            }
            else
            {
                if (creating)
                {
                    addWell();
                }
            }
        }

        #region ISessionKeyProvider Members

        public string SessionKey
        {
            get { return _sessionKey; }
        }

        #endregion
    }
}
