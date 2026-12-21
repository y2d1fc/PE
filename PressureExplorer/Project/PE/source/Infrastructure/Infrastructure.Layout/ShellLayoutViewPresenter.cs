using Microsoft.Practices.CompositeUI.EventBroker;
using RWeb.Infrastructure.Interface;
using RWeb.Infrastructure.Interface.Constants;
using Infragistics.Win.UltraWinToolbars;
using Microsoft.Practices.CompositeUI;
using RWeb.Infrastructure.Interface.Services;
using RWeb.Infrastructure.SharedUI.Interface.Services;

namespace RWeb.Infrastructure.Layout
{
    public class ShellLayoutViewPresenter : Presenter<ShellLayoutView>
    {
        private ISmartPartService smartPartService = null;
        private IToolbarExtentionService toolbarService = null;        

        [ServiceDependency]
        public ISmartPartService SmartPartService
        {
            set { smartPartService = value; }
        }

        [ServiceDependency]
        public IToolbarExtentionService ToolbarService
        {
            set { toolbarService = value; }
        }

        public void SetActiveSmartPart(object smartPart)
        {
            smartPartService.ActiveSmartPart = smartPart;
        }

        protected override void OnViewSet()
        {
            // main menu
            WorkItem.UIExtensionSites.RegisterSite(UIExtensionSiteNames.MainMenu, View.MainMenu);

            WorkItem.UIExtensionSites.RegisterSite(UIExtensionSiteNames.MenuFile, View.MainMenu.Tools["File"]);
            WorkItem.UIExtensionSites.RegisterSite(UIExtensionSiteNames.MenuFileDropDown, ((PopupMenuTool)View.MainMenu.Tools["File"]).Tools);

            WorkItem.UIExtensionSites.RegisterSite(UIExtensionSiteNames.MenuEdit, View.MainMenu.Tools["Edit"]);
            WorkItem.UIExtensionSites.RegisterSite(UIExtensionSiteNames.MenuEditDropDown, ((PopupMenuTool)View.MainMenu.Tools["Edit"]).Tools);

            // status bar, toolbar
            WorkItem.UIExtensionSites.RegisterSite(UIExtensionSiteNames.MainStatus, View.MainStatusBar);
            WorkItem.UIExtensionSites.RegisterSite(UIExtensionSiteNames.MainToolbar, View.MainToolbar);
            WorkItem.UIExtensionSites.RegisterSite(UIExtensionSiteNames.ToolBarsCollection, View.ToolBars);
            WorkItem.UIExtensionSites.RegisterSite(UIExtensionSiteNames.ModuleToolbar, View.ModuleToolbar);

            addToolbarButtons();
            View.ContentWorkspace.MdiParent = View.ParentForm;
            WorkItem.Workspaces.Add(View.ContentWorkspace, WorkspaceNames.ContentWorkspace);
        }

        private void addToolbarButtons()
        {
            // New
            ButtonTool tool = new ButtonTool(CommandNames.NEW);
            tool = WorkItem.UIExtensionSites[UIExtensionSiteNames.MainToolbar].Add<ButtonTool>(tool);
            tool.SharedProps.Caption = "New";
            tool.SharedProps.AppearancesSmall.Appearance.Image = Properties.Resources.New;
            WorkItem.RootWorkItem.Commands[CommandNames.NEW].AddInvoker(tool, "ToolClick");
            toolbarService.Add(CommandNames.NEW, tool);

            // Edit
            tool = new ButtonTool(CommandNames.EDIT);
            tool = WorkItem.UIExtensionSites[UIExtensionSiteNames.MainToolbar].Add<ButtonTool>(tool);
            tool.SharedProps.Caption = "Edit";
            tool.SharedProps.AppearancesSmall.Appearance.Image = Properties.Resources.Edit;
            WorkItem.RootWorkItem.Commands[CommandNames.EDIT].AddInvoker(tool, "ToolClick");
            toolbarService.Add(CommandNames.EDIT, tool);

            // Save
            tool = new ButtonTool(CommandNames.SAVE);
            tool = WorkItem.UIExtensionSites[UIExtensionSiteNames.MainToolbar].Add<ButtonTool>(tool);
            tool.SharedProps.Caption = "Save";
            tool.SharedProps.AppearancesSmall.Appearance.Image = Properties.Resources.Save;
            WorkItem.RootWorkItem.Commands[CommandNames.SAVE].AddInvoker(tool, "ToolClick");
            toolbarService.Add(CommandNames.SAVE, tool);

            // Cancel
            tool = new ButtonTool(CommandNames.CANCEL);
            tool = WorkItem.UIExtensionSites[UIExtensionSiteNames.MainToolbar].Add<ButtonTool>(tool);
            tool.SharedProps.Caption = "Cancel";
            tool.SharedProps.AppearancesSmall.Appearance.Image = Properties.Resources.Cancel;
            WorkItem.RootWorkItem.Commands[CommandNames.CANCEL].AddInvoker(tool, "ToolClick");
            toolbarService.Add(CommandNames.CANCEL, tool);

            // Delete
            tool = new ButtonTool(CommandNames.DELETE);
            tool = WorkItem.UIExtensionSites[UIExtensionSiteNames.MainToolbar].Add<ButtonTool>(tool);
            tool.SharedProps.Caption = "Delete";
            tool.SharedProps.AppearancesSmall.Appearance.Image = Properties.Resources.Delete;
            WorkItem.RootWorkItem.Commands[CommandNames.DELETE].AddInvoker(tool, "ToolClick");
            toolbarService.Add(CommandNames.DELETE, tool);

            //Set root workitem
            toolbarService.RootWorkItem = WorkItem.RootWorkItem;
        }  

        /// <summary>
        /// Status update handler. Updates the status strip on the main form.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The e.</param>
        [EventSubscription(EventTopicNames.StatusUpdate, ThreadOption.UserInterface)]
        public void StatusUpdateHandler(object sender, EventArgs<string> e)
        {
            View.SetStatusLabel(e.Data);
        }

        /// <summary>
        /// Called when the user asks to exit the application.
        /// </summary>
        public void OnFileExit()
        {
            View.ParentForm.Close();
        }
    }
}
