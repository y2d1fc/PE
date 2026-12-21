using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using FW.Persistence.Interface;
using Infragistics.Win;
using Infragistics.Win.UltraWinGrid;
using Infragistics.Win.UltraWinToolbars;
using RWeb.FormationPressure.Interface;
using RWeb6.BO.Wireline;
using RWeb6.BO.FormationPressure;
using RWeb6.FormationPressure.Interface;
using RWeb6.FW.Administration;
using RWeb6.FW.Help;
using RWeb6.FW.Persistence;
using RWeb6.UI.Windows.Base;
using BOView = RWeb6.BO.FormationPressure.GraphView.View;
using RWeb.Infrastructure.Security.RWeb6Security;

namespace RWeb6.UI.Windows.FormationPressure
{
    public partial class ViewList : UserControl
    {
      private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        #region Constants for UltraToolbar

        private readonly string layoutSettingsFilePath = RWebSettings.CommonAppDataPath + "ViewList.xml";

        private const string ToolKeyFieldChooser = "Field Chooser";
        private const string ToolKeyRemoveThisColumn = "Remove This Column";
        private const string ToolKeyBestFit = "Best Fit";
        private const string ToolKeySortAscending = "Sort Ascending";
        private const string ToolKeySortDescending = "Sort Descending";
        private const string ToolKeyGroupByBox = "Group By Box";
        private const string ToolKeyDelete = "Delete";

        #endregion

        #region Event raised by this control

        public event EventHandler<ViewEventArgs> ViewSelected;
        public event EventHandler<ViewEventArgs> ViewDeleted;
        public event EventHandler<ViewEventArgs> ViewSaved;
        public event EventHandler<ViewCancelEventArgs> ViewDeleting;

        #endregion

        #region Variables

        private readonly IList<Guid> selectedRuns = new List<Guid>();
        private UltraGridColumn contextMenuColumn;
        private UltraGridRow contextMenuRow;
        private readonly FormationPressureFacade facade;

        #endregion

        #region Constructor

        public ViewList()
        {
            InitializeComponent();

            if (!DesignMode)
            {
                setHelpSystem();
                facade = new FormationPressureFacade();
            }
        }

        #endregion

        #region This user control event handler

        private void ViewList_Load(object sender, EventArgs e)
        {
            if (!DesignMode)
            {
                SplashScreen.SetSplashScreenState("View List");
                if (runList.Items.Count > 0) runList.SelectedIndex = 0;
                RefreshList();
                ultraToolbarsManager.Toolbars[0].Visible = false;
                loadLayout();
            }
        }

        private void runList_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshList();
        }

        #endregion

        #region Public methods

        public void SaveLayout()
        {
            try
            {
                ultraGrid.DisplayLayout.SaveAsXml(layoutSettingsFilePath);
                ultraGrid.DisplayLayout.Bands[0].Columns["LWDRun"].Hidden = true; //Add to hide coloum LWDRun in UltraGrid
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
            }
        }

        public void RefreshList()
        {
            //handled session closing, to force list refresh.
            //known bug for MS Access, Jet Driver and NHibernate 1.0.4.0
            SessionManager.GetInstance().CloseSession(GetSessionKey());

            // Get collection of View
            FormationPressureFacade fpf = new FormationPressureFacade();
            IList views = fpf.GetViewList(GetSessionKey());            

            // Populate datagrid with view
            bindingSource.Clear();
           
            foreach (BOView view in views)
            {
                bool showView = false;
                if (view.WirelineRun != null)
                    showView = runList.SelectedIndex == 0 ? true : selectedRuns.Contains(view.WirelineRun.ID);

                if (showView)
                {
                    bindingSource.Add(view);
                }
            }

            ultraGrid.DisplayLayout.Rows.ExpandAll(true);
            ultraGrid.DisplayLayout.Bands[0].Columns["LWDRun"].Hidden = true; //Add to hide coloum LWDRun in UltraGrid

            // check for permission
            bool saveAllowed = facade.HasSavePermission(GetSessionKey(), new BOView());
            foreach (UltraGridRow row in ultraGrid.Rows)
            {
                row.Activation = saveAllowed ? Activation.AllowEdit : Activation.NoEdit;
            }
        }

        public void SetSelectedRuns(IList runs)
        {
            selectedRuns.Clear();

            if (runs == null)
                return;

            foreach (WirelineRun run in runs)
            {
                selectedRuns.Add(run.ID);
            }
        }

        public void AddRun(Guid runID)
        {
            if (!selectedRuns.Contains(runID))
            {
                selectedRuns.Add(runID);
            }

            if (runList.SelectedIndex != 0)
            {
                RefreshList();
            }
        }

        public void RemoveRun(Guid runID)
        {
            if (selectedRuns.Contains(runID))
            {
                selectedRuns.Remove(runID);
            }

            if (runList.SelectedIndex != 0)
            {
                RefreshList();
            }
        }

        #endregion

        #region Utility

        private void loadLayout()
        {
            try
            {
                if (File.Exists(layoutSettingsFilePath))
                {
                    ultraGrid.DisplayLayout.LoadFromXml(layoutSettingsFilePath);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
            }
        }

        private void deleteCurrentRow()
        {
            BOView view = (BOView)bindingSource.Current;

            if (OnViewDeleting(view))
            {
                if (MessageBox.Show("Delete " + view.Description + "?", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    facade.Delete(GetSessionKey(), view);
                }
                catch (RWeb5AuthorizationException rex)
                {
                    log.Warn(rex.Message);
                    MessageBox.Show(rex.Message, "Security Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    log.Error(ex.Message);
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                bindingSource.Remove(view);
                OnViewDeleted(view);
            }
        }

        private bool OnViewDeleting(IView view)
        {
            ViewCancelEventArgs cancelEventArgs = new ViewCancelEventArgs(view);

            if(ViewDeleting != null)
            {
                ViewDeleting(this, cancelEventArgs);
            }

            return !(cancelEventArgs.Cancel);
        }

        #endregion

        #region Event broadcaster

        protected void OnViewDeleted(BOView view)
        {
            if (ViewDeleted != null)
            {
                ViewDeleted(this, new ViewEventArgs(view));
            }
        }

        protected void OnViewSelected(Guid viewID)
        {
            if (ViewSelected != null)
            {
                ViewSelected(this, new ViewEventArgs(viewID));
            }
        }

        protected void OnViewSaved(BOView view)
        {
            if (ViewSaved != null)
            {
                ViewSaved(this, new ViewEventArgs(view));
            }
        }

        #endregion

        #region UltraToolbar event handler

        private void ultraToolbarsManager_BeforeToolDropdown(object sender, BeforeToolDropdownEventArgs e)
        {
            // Check selected column or row
            Point clientPoint = ultraGrid.PointToClient(Cursor.Position);
            UIElement ui = ultraGrid.DisplayLayout.UIElement.ElementFromPoint(clientPoint);

            contextMenuColumn = null;
            contextMenuRow = null;
            bool dataRowSelected = false;

            if (ui != null)
            {
                contextMenuColumn = (UltraGridColumn)ui.GetContext(typeof(UltraGridColumn));
                contextMenuRow = (UltraGridRow)ui.GetContext(typeof(UltraGridRow));
                if (contextMenuRow != null)
                {
                    contextMenuRow.Activate();
                    dataRowSelected = contextMenuRow.IsDataRow;
                }
            }

            PopupMenuTool contextMenu = (PopupMenuTool)ultraToolbarsManager.Toolbars["Standard"].Tools["ColumnContextMenu"];
            foreach (ToolBase t in contextMenu.Tools)
            {
                if (t.Key == ToolKeyDelete)
                {
                    t.SharedProps.Enabled = dataRowSelected && facade.HasSavePermission(GetSessionKey(), new BOView());
                }
                else
                {
                    t.SharedProps.Enabled = (t.Key == ToolKeyGroupByBox || t.Key == ToolKeyFieldChooser) ? true : contextMenuColumn != null;
                }
            }
        }

        private void ultraToolbarsManager_ToolClick(object sender, ToolClickEventArgs e)
        {
            switch (e.Tool.Key)
            {
                case ToolKeyFieldChooser:
                    ultraGrid.ShowColumnChooser(true);
                    break;
                case ToolKeyRemoveThisColumn:
                    contextMenuColumn.Hidden = true;
                    break;
                case ToolKeyBestFit:
                    {
                        int width = contextMenuColumn.CalculateAutoResizeWidth(PerformAutoSizeType.AllRowsInBand, true);
                        contextMenuColumn.Width = width;
                    }
                    break;
                case ToolKeySortAscending:
                    contextMenuColumn.SortIndicator = SortIndicator.Ascending;
                    break;
                case ToolKeySortDescending:
                    contextMenuColumn.SortIndicator = SortIndicator.Descending;
                    break;
                case ToolKeyGroupByBox:
                    ultraGrid.DisplayLayout.GroupByBox.Hidden = !ultraGrid.DisplayLayout.GroupByBox.Hidden;
                    break;
                case ToolKeyDelete:
                    deleteCurrentRow();
                    break;
            }
        }

        #endregion

        #region UltraGrid event handler

        private void ultraGrid_KeyUp(object sender, KeyEventArgs e)
        {
            UltraGrid grid = (UltraGrid)sender;

            FormUtility.UltraGridKeyUpPerformAction(grid, e.KeyCode);
        }

        private void ultraGrid_DoubleClickRow(object sender, DoubleClickRowEventArgs e)
        {
            if (e.Row != null && e.Row.IsDataRow && e.Row.ListObject is BOView)
            {
                BOView view = (BOView)e.Row.ListObject;
                //view = facade.GetViewByID(GetSessionKey(), view.ID); //Re-load the view from DB to get the latest state
                //no need get the latest state, event just need pass GUID
                OnViewSelected(view.ID);
            }
        }

        private void ultraGrid_BeforeRowUpdate(object sender, CancelableRowEventArgs e)
        {
            BOView view = e.Row.ListObject as BOView;

            if (view == null)
                return;

            if ((bool)e.Row.Cells["Definitive"].Value)
            {
                foreach (BOView viewItem in bindingSource)
                {
                    if (viewItem.WirelineRun.ID == view.WirelineRun.ID && viewItem.ID != view.ID && viewItem.Definitive)
                    {
                        DialogResult result = MessageBox.Show(this, "Do you want to set this view \"" + view.Description + "\" as the ONLY definitive view for it's Run??",
                             "Definitive View", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                        if (result == DialogResult.Cancel)
                        {
                            e.Cancel = true;
                            view.Definitive = false;
                        }
                        else if (result == DialogResult.OK)
                        {
                          try
                          {
                            viewItem.Definitive = false;
                            facade.Save(GetSessionKey(), viewItem);
                            OnViewSaved(viewItem);
                           }
                          catch(RWeb5AuthorizationException ex)
                          {
                            log.Warn(ex.Message);
                            MessageBox.Show(ex.Message, "Security Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
                          }
                        }

                        break;
                    }
                }
            }

            try
            {
                facade.Save(GetSessionKey(), view);
                OnViewSaved(view);
            }
            catch (RWeb5AuthorizationException ex)
            {
              log.Warn(ex.Message);
              MessageBox.Show(ex.Message, "Security Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ultraGrid_CellDataError(object sender, CellDataErrorEventArgs e)
        {
            if (ultraGrid.ActiveCell.Column.Key == "Description" && ultraGrid.ActiveCell.Text == String.Empty)
            {
                MessageBox.Show("Please enter View description !", "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.RaiseErrorEvent = false;
            }
        }

        #endregion

        #region Context-sensitive help

        private void setHelpSystem()
        {
            Helper helper = new Helper();
            helpProvider = helper.SetHelpSystem(this);
        }

        #endregion

        private string GetSessionKey()
        {
          return "ViewListSessionKey";
        }
    }
}
