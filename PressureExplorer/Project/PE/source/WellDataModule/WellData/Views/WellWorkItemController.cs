using System;
using System.Collections;
using System.Windows.Forms;
using RWeb.Infrastructure.Interface;
using Microsoft.Practices.CompositeUI;
using Microsoft.Practices.CompositeUI.EventBroker;
using RWeb.WellData.Interface;
using RWeb6.BO.WellData;
using RWeb6.UI.Windows.WellData;
using RWeb6.FW.Units;
using RWeb.Diary.Interface;
using RWeb.Infrastructure.SharedUI.Interface;
using RWeb.Infrastructure.SharedUI.Interface.Services;
using Infragistics.Win.UltraWinGrid;

namespace RWeb.WellData
{
    public class WellWorkItemController : WorkItemController
    {
        #region SCSF Event Publications

        [EventPublication(Interface.Constants.EventTopicNames.StatusUpdate, PublicationScope.Global)]
        public event EventHandler<EventArgs<string>> UpdateStatus;

        [EventPublication(RWeb.WellData.Constants.EventTopicNames.LoadCollection, PublicationScope.Global)]
        public event EventHandler<CollectionEventArgs> OnLoadCollection;

        #endregion

        #region Private Fields

        private ProjectWellTree wellTree = null;
        private bool wellEditorWellCancelAdd = false;
        private bool wellEditorShown = false;
        private INavigationService navigationService = null;

        #endregion

        #region Properties

        [ServiceDependency]
        public INavigationService NavigationService
        {
            set { navigationService = value; }
        }

        #endregion

        #region SCSF Public Methods

        public override void Run()
        {
            base.Run();

            // status
            onUpdateStatus("Loading Wells...");

            wellTree = navigationService.Register<ProjectWellTree>("Well Tree",RWeb6.WellData.Properties.Resources.Well_Small);
            navigationService.Show("Well Tree");

            subscribeWellTreeEvents(wellTree);

        }

        public void ShowView()
        {
            wellTree.Update();
            onUpdateStatus("Ready");
        }

        #endregion

        #region Event Handlers

        private void wellTree_ProjectSelected(object sender, WellEventArgs e)
        {
            showProjectEditor(false, e.ProjectID);
        }        
        
        private void wellTree_WellSelected(object sender, WellEventArgs e)
        {
            showWellEditor(false, e.WellID, Guid.Empty);            
        }

        private void wellTree_SidetrackSelected(object sender, WellEventArgs e)
        {
            showSidetrackEditor(false, e.SideTrackID, Guid.Empty);
        }

        /// <summary>
        /// // Response to "Create New Well" message box if user click Cancel button.
        /// </summary>
        /// <param name="e"></param>
        void wEditor_WellCancelAdd(WellEventArgs e)
        {
            wellEditorWellCancelAdd = true;
            showProjectEditor(false, e.ProjectID);
        }

        /// <summary>
        /// Response when a user click Cancel button when creating a new Well via Well Editor.
        /// </summary>
        /// <param name="e"></param>
        void wEditor_WellCancelAdding(WellEventArgs e)
        {
            showProjectEditor(false, e.ProjectID);            
        }

        private void pEditor_ProjectUpdate(WellEventArgs e)
        {
            wellTree.Reload();

            Project project =  (Project)new WellDataFacade().GetProjectByID(wellTree.SessionKey,e.ProjectID);

            wellTree.SetSelectedNode(project, null);
        }

        private void pEditor_ProjectAddWell(WellEventArgs e)
        {
            IList wells = new WellDataFacade().GetAllWellsByProjectID(wellTree.SessionKey, e.ProjectID);
            if (wells.Count == 0)
            {
                showWellEditor(true, Guid.Empty, e.ProjectID);
            }
            else
            {
                showWellEditor(false, ((Well) wells[0]).ID, Guid.Empty);
            }            
        }

        void wEditor_WellSelectionChanged(WellEventArgs e)
        {
            Well well = (Well)new WellDataFacade().GetWellByID(wellTree.SessionKey, e.WellID);
            wellTree.SetSelectedNode(null, well);
        }

        /// <summary>
        /// The related project node should be selected when creating a new well.
        /// </summary>
        /// <param name="e"></param>
        void wEditor_WellAdding(WellEventArgs e)
        {
            Project project = (Project) new WellDataFacade().GetProjectByID(wellTree.SessionKey, e.ProjectID);
            wellTree.SetSelectedNode(project, null);
        }

        void wEditor_WellUpdate(WellEventArgs e)
        {
            wellTree.Reload();
            if (e.ProjectID != Guid.Empty)
            {
                Project project = (Project)new WellDataFacade().GetProjectByID(wellTree.SessionKey, e.ProjectID);
                wellTree.SetSelectedNode(project, null);
                showProjectEditor(false, e.ProjectID);
            }          
        }

        void wEditor_SidetrackAdd(WellEventArgs e)
        {
            bool hasSidetrack = false;

            WellDataFacade facade = new WellDataFacade();
            Well well = (Well)facade.GetWellByID(wellTree.SessionKey, e.WellID);

            IList sidetracks = facade.GetAllSideTracksByWellID(wellTree.SessionKey, well);
            foreach (SideTrack st in sidetracks)
            {
                if (st.WellType != "Main" && st.IsSideTrack)
                {
                    hasSidetrack = true;
                    break;
                }
            }

            if (!hasSidetrack)
            {
                showSidetrackEditor(true, Guid.Empty, well.GetMainSideTrack().ID);
            }
            else
            {
                showSidetrackEditor(false, ((SideTrack) sidetracks[0]).ID, Guid.Empty);
            }
        }

        void wEditor_SidetrackSelected(WellEventArgs e)
        {
            WellDataFacade facade = new WellDataFacade();

            Well well = (Well)facade.GetWellByID(wellTree.SessionKey, e.WellID);
            foreach (SideTrack st in well.SideTracks)
            {
                if (st.WellType != "Main" && st.IsSideTrack)
                {
                    showSidetrackEditor(false, st.ID, Guid.Empty);
                    break;
                }
            }
        }

        void wEditor_DiaryOpened(WellEventArgs e)
        {
            bindDiary(e.WellID);
        }

        void bindDiary(Guid wellID)
        {
            try
            {
                WellDataFacade facade = new WellDataFacade();
                Well well = (Well)facade.GetWellByID(wellTree.SessionKey, wellID);
                IList diary = facade.GetAllDiaryByWell(wellTree.SessionKey, well);

                UnitSetter us = new UnitSetter(UnitSystem.METRIC);
                foreach (IWellDiary d in diary)
                {
                    us.SetUnits(d);
                }
                
                //OnLoadCollectionEvent(diary);
                RWeb.Infrastructure.SharedUI.DataGridView diaryView = ShowViewInWorkspace<RWeb.Infrastructure.SharedUI.DataGridView>(RWeb.Diary.Interface.Constants.ViewNames.DiaryView, RWeb.WellData.Constants.WorkspaceNames.ContentWorkspace, "Diary");
                diaryView.ObjectType = typeof(RWeb6.BO.Diary.WellDiary);
                diaryView.AddNewRow = AllowAddNew.FixedAddRowOnBottom;
                diaryView.SetDataSource(diary);
            }
            catch (Exception ex)
            {

                MessageBox.Show("Error when getting and binding report to datagrid. Message: " + ex.Message);
            }
        }

        public void bindSidetracks(Well well)
        {
            try
            {
                IList sidetracks = new WellDataFacade().GetAllSideTracksByWellID(wellTree.SessionKey, well);
                IList sts = new ArrayList();
                foreach (SideTrack st in sidetracks)
                {
                    if (st.WellType != "Main" && st.IsSideTrack)
                    {
                        sts.Add(st);
                    }
                }

                UnitSetter us = new UnitSetter(UnitSystem.METRIC);
                foreach (SideTrack st in sts)
                {
                    us.SetUnits(st);
                }

                //OnLoadCollectionEvent(sts);
                RWeb.Infrastructure.SharedUI.DataGridView sidetrackView = ShowViewInWorkspace<RWeb.Infrastructure.SharedUI.DataGridView>(RWeb.WellData.Constants.ViewNames.SIDETRACK_EDIT_VIEW, RWeb.WellData.Constants.WorkspaceNames.ContentWorkspace, "Sidetrack");
                sidetrackView.ObjectType = typeof(RWeb6.BO.WellData.SideTrack);
                sidetrackView.AddNewRow = AllowAddNew.FixedAddRowOnBottom;
                sidetrackView.SetDataSource(sts);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error when getting and binding report to datagrid. Message: " + ex.Message);
            }
        } 

        void sEditor_SidetrackCancelAdd(WellEventArgs e)
        {
            wellTree_WellSelected(new object(), e);
        }

        void sEditor_SidetrackUpdated(WellEventArgs e)
        {
            wellTree.Reload();
            if (e.WellID != Guid.Empty)
            {
                Well well = (Well) new WellDataFacade().GetWellByID(wellTree.SessionKey, e.WellID);
                wellTree.SetSelectedNode(null, well);
                showWellEditor(false, e.WellID, Guid.Empty);
            }
        }

        protected virtual void OnLoadCollectionEvent(IList diary)
        {
            if (OnLoadCollection != null)
            {
                CollectionEventArgs e = new CollectionEventArgs();
                e.DataType = typeof(SideTrack);
                e.DataSource = diary;
                e.CanEditUnit = true;
                e.UnitSystem = UnitSystem.METRIC;

                OnLoadCollection(this, e);
            }
        }

        #endregion

        #region Private Methods

        private void showProjectEditor(bool rootNodeSelected, Guid projectID)
        {
            
            ProjectEditUserControl pEditor = AddViewToWorkItem<ProjectEditUserControl>(RWeb.WellData.Constants.ViewNames.PROJECT_EDIT_VIEW, Interface.Constants.WorkspaceNames.BottomWorkspace);
            subscribeProjectEditorEvents(pEditor);

            WellDataFacade facade = new WellDataFacade();
            Project project = (Project) facade.GetProjectByID(pEditor.SessionKey, projectID);

            pEditor.SetSelectedProject(project);
            pEditor.SetLayoutForWorkspace(true);
            bool visible = !(new WellDataFacade().GetAllProjects(pEditor.SessionKey).Count > 0 && rootNodeSelected);
            if (visible)
            {
              WorkItem.Workspaces[Interface.Constants.WorkspaceNames.BottomWorkspace].Show(pEditor);
            }            
        }

        private void showWellEditor(bool creatingNewWell, Guid wellID, Guid projectForNewWellID)
        {
            WellEditUserControl wEditor = AddViewToWorkItem<WellEditUserControl>(RWeb.WellData.Constants.ViewNames.WELL_EDIT_VIEW, Interface.Constants.WorkspaceNames.BottomWorkspace);
            subscribeWellEditorEvents(wEditor);
            WellDataFacade facade = new WellDataFacade();
            Well well = (Well) facade.GetWellByID(wEditor.SessionKey, wellID);

            if (creatingNewWell && wellID == Guid.Empty && projectForNewWellID != Guid.Empty)
            {
                Project projectForNewWell = (Project) facade.GetProjectByID(wEditor.SessionKey, projectForNewWellID);
                wEditor.SetSelectedProject(true, projectForNewWell);
            }
            else
            {
                wEditor.SetSelectedWell(well);
            }

            WorkItem.Workspaces[Interface.Constants.WorkspaceNames.BottomWorkspace].Show(wEditor);

            if (wellEditorWellCancelAdd)
            {
              WorkItem.Workspaces[Interface.Constants.WorkspaceNames.BottomWorkspace].Close(wEditor);
                wellEditorShown = false;
                showProjectEditor(false, projectForNewWellID);
                wellEditorWellCancelAdd = false;
                return;
            }            

            
            wellEditorShown = true;
            wEditor.Bind(well);
            wEditor.Focus();

        }

        private void subscribeWellTreeEvents(ProjectWellTree wellTree)
        {
            wellTree.ProjectSelected += new ProjectWellTree.ProjectEventHandler(wellTree_ProjectSelected);
            wellTree.WellSelected += new ProjectWellTree.WellEventHandler(wellTree_WellSelected);
            wellTree.SidetrackSelected += new ProjectWellTree.WellEventHandler(wellTree_SidetrackSelected);    
        }

        private void subscribeProjectEditorEvents(ProjectEditUserControl pEditor)
        {
            pEditor.ProjectAddWell += new ProjectEditUserControl.ProjectEventHandler(pEditor_ProjectAddWell);
            pEditor.ProjectUpdate += new ProjectEditUserControl.ProjectEventHandler(pEditor_ProjectUpdate);
        }

        private void subscribeWellEditorEvents(WellEditUserControl wEditor)
        {
            wEditor.WellUpdate += new WellEditUserControl.WellEventHandler(wEditor_WellUpdate);
            wEditor.WellSelectionChanged += new WellEditUserControl.WellSelectionChangedHandler(wEditor_WellSelectionChanged);
            wEditor.WellAdding += new WellEditUserControl.WellAddingEventHandler(wEditor_WellAdding);
            wEditor.WellCancelAdd += new WellEditUserControl.WellAddingEventHandler(wEditor_WellCancelAdd);
            wEditor.WellCancelAdding += new WellEditUserControl.WellAddingEventHandler(wEditor_WellCancelAdding);
            wEditor.SidetrackAdd += new WellEditUserControl.SidetrackEventHandler(wEditor_SidetrackAdd);
            wEditor.SidetrackSelected += new WellEditUserControl.SidetrackEventHandler(wEditor_SidetrackSelected);
            wEditor.DiaryOpened += new WellEditUserControl.DiaryEventHandler(wEditor_DiaryOpened);
        }        

        private void subscribeSidetrackEditorEvents(SideTrackEditor sEditor)
        {
            sEditor.SidetrackCancelAdd += new SideTrackEditor.SidetrackEventHandler(sEditor_SidetrackCancelAdd);
            sEditor.SidetrackUpdated += new SideTrackEditor.SidetrackEventHandler(sEditor_SidetrackUpdated);
        }

        private void showSidetrackEditor(bool creatingNewSidetrack, Guid sidetrackID, Guid parentHoleForNewSidetrackID)
        {
            SideTrackEditor sEditor = AddViewToWorkItem<SideTrackEditor>(RWeb.WellData.Constants.ViewNames.SIDETRACK_EDIT_VIEW, Interface.Constants.WorkspaceNames.BottomWorkspace);
            subscribeSidetrackEditorEvents(sEditor);

            WellDataFacade facade = new WellDataFacade();
            SideTrack sideTrack = (SideTrack) facade.GetSideTrackByID(sEditor.SessionKey, sidetrackID);

            if (creatingNewSidetrack && sidetrackID == Guid.Empty && parentHoleForNewSidetrackID != Guid.Empty)
            {
                SideTrack parentHoleForNewSidetrack = (SideTrack) facade.GetSideTrackByID(sEditor.SessionKey, parentHoleForNewSidetrackID);
                sEditor.SetSideTrack(true, null, parentHoleForNewSidetrack);
            }
            else
            {
                sEditor.SetSideTrack(false, sideTrack, null);
            }

            WorkItem.Workspaces[Interface.Constants.WorkspaceNames.BottomWorkspace].Show(sEditor);
        }

        private void showRWebDataGrid(Well well)
        {
        }

        private IList getSidetracks(IWell well)
        {
            IList st = new ArrayList();

            IList sideTracks = new WellDataFacade().GetAllSideTracksByWellID(wellTree.SessionKey, well);
            foreach (SideTrack sideTrack in sideTracks)
            {
                if (sideTrack.WellType != "Main" && sideTrack.IsSideTrack)
                {
                    st.Add(sideTrack);
                }
            }
            return st;
        }

        private void onUpdateStatus(string status)
        {
            if (UpdateStatus != null)
                UpdateStatus(this, new EventArgs<string>(status));
        }

        #endregion

        #region SCSF Event Subscriptions

        [EventSubscription(RWeb.WellData.Constants.EventTopicNames.DataSelected, ThreadOption.UserInterface)]
        public void OnDataSelected(object sender, RWeb.Infrastructure.SharedUI.Interface.DataEventArgs eventArgs)
        {
            SideTrack st = eventArgs.DataObject as SideTrack;
            if (st != null)
            {
                if (wellEditorShown == false)
                {
                    showSidetrackEditor(false, st.ID, Guid.Empty);
                }
                wellEditorShown = false;
            }

            //TODO: aris: if the first row in the auto datagrid is record (not unit row), the OnDataSelected event seems not working.
            //IWellDiary diary = eventArgs.DataObject as IWellDiary;
            //if (diary != null)
            //{
            //    DiaryView DiaryView = AddViewToWorkItem<DiaryView>(Infrastructure.Interface.Constants.WorkspaceNames.BottomWorkspace);
            //    DiaryView.Diary = diary;
            //    WorkItem.Workspaces[Interface.Constants.WorkspaceNames.BottomWorkspace].Show(DiaryView);
            //}
        }

        [EventSubscription(RWeb.WellData.Constants.EventTopicNames.DiarySaving, ThreadOption.UserInterface)]
        public void OnDiarySaving(object sender, DiaryEventArgs eventArgs)
        {
            if (eventArgs.Diary == null)
            {
                return;
            }

            try
            {

                new WellDataFacade().Save(wellTree.SessionKey, eventArgs.Diary);
            }
            catch (Exception ex)
            {
                // TODO: Add log here
                MessageBox.Show(ex.Message);
            }
            finally
            {
                bindDiary(((Well) wellTree.SelectedObject).ID);
            }
        }

        [EventSubscription(RWeb.WellData.Constants.EventTopicNames.DiaryDeleting, ThreadOption.UserInterface)]
        public void OnDiaryDeleting(object sender, DiaryEventArgs eventArgs)
        {
            //Well well = eventArgs.Diary.Well as Well;

            try
            {

                new WellDataFacade().Delete(wellTree.SessionKey, eventArgs.Diary);
            }
            /*catch
            {
                throw;
            }*/
            finally
            {
                bindDiary(((Well) wellTree.SelectedObject).ID);
            }
        }

        #endregion
    }
}
