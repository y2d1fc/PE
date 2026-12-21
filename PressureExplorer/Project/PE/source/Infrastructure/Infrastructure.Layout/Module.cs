using Microsoft.Practices.CompositeUI;
using Microsoft.Practices.ObjectBuilder;
using RWeb.Infrastructure.Interface.Constants;
using RWeb.Infrastructure.Library.UI;
using Infragistics.Win.UltraWinToolbars;
using RWeb6.UI.Windows.Base;
using Microsoft.Practices.CompositeUI.Commands;
using System;
using Infragistics.Practices.CompositeUI.WinForms;
using Infragistics.Win.UltraWinDock;
using Microsoft.Practices.CompositeUI.WinForms;
using Microsoft.Practices.CompositeUI.EventBroker;
using Microsoft.Practices.CompositeUI.SmartParts;

namespace RWeb.Infrastructure.Layout
{
    public class Module : ModuleInit
    {
        private WorkItem _rootWorkItem;
      ButtonTool menuLeftPane;
      ButtonTool menuRightPane;
      ButtonTool menuBottomPane;

        [InjectionConstructor]
        public Module([ServiceDependency] WorkItem rootWorkItem)
        {
            _rootWorkItem = rootWorkItem;
        }

        public override void Load()
        {
            base.Load();

            // Add View menu
            PopupMenuTool menuView = new PopupMenuTool("menuView");
            menuView.SharedProps.Caption = "&View";
            _rootWorkItem.UIExtensionSites[RWeb.Infrastructure.Interface.Constants.UIExtensionSiteNames.MainMenu].Add<PopupMenuTool>(menuView);
            _rootWorkItem.UIExtensionSites.RegisterSite(RWeb.Infrastructure.Interface.Constants.UIExtensionSiteNames.MenuViewDropDown, menuView.Tools);


            menuLeftPane = new ButtonTool("menuLeftPane");
            menuLeftPane.SharedProps.Caption = "Hide Navigation Pane";

            _rootWorkItem.UIExtensionSites[RWeb.Infrastructure.Interface.Constants.UIExtensionSiteNames.MenuViewDropDown].Add<ButtonTool>(menuLeftPane);
            _rootWorkItem.Commands[RWeb.Infrastructure.Interface.Constants.CommandNames.menuLeftPaneCommand].AddInvoker(menuLeftPane, "ToolClick");
          
            menuRightPane = new ButtonTool("menuRightPane");
            menuRightPane.SharedProps.Caption = "Hide Property Editor";

            _rootWorkItem.UIExtensionSites[RWeb.Infrastructure.Interface.Constants.UIExtensionSiteNames.MenuViewDropDown].Add<ButtonTool>(menuRightPane);
            _rootWorkItem.Commands[RWeb.Infrastructure.Interface.Constants.CommandNames.menuRightPaneCommand].AddInvoker(menuRightPane, "ToolClick");

            menuBottomPane = new ButtonTool("menuBottomPane");
            menuBottomPane.SharedProps.Caption = "Hide Detail Pane";

            _rootWorkItem.UIExtensionSites[RWeb.Infrastructure.Interface.Constants.UIExtensionSiteNames.MenuViewDropDown].Add<ButtonTool>(menuBottomPane);
            _rootWorkItem.Commands[RWeb.Infrastructure.Interface.Constants.CommandNames.menuBottomPaneCommand].AddInvoker(menuBottomPane, "ToolClick");
            
        }

      [CommandHandler(RWeb.Infrastructure.Interface.Constants.CommandNames.menuLeftPaneCommand)]
      public void OnShowLeftPaneCommand(object sender, EventArgs args)
      {
        UltraExplorerBarWorkspace dockWorkspace = (UltraExplorerBarWorkspace)_rootWorkItem.Workspaces[WorkspaceNames.LeftWorkspace];
        string message;
        bool toVisibleState;

        if ((dockWorkspace.Parent as Infragistics.Win.UltraWinDock.DockableWindow).Pane.Pinned)
        {
          toVisibleState = !(dockWorkspace.Parent as Infragistics.Win.UltraWinDock.DockableWindow).Pane.IsVisible;
        }
        else
        {
          toVisibleState = false;
        }

        if (toVisibleState)
        {
          message = "Hide Navigation Pane";
        }
        else
        {
          (dockWorkspace.Parent as Infragistics.Win.UltraWinDock.DockableWindow).Pane.Pinned = true;
          message = "Show Navigation Pane";
        }

        TogglePane(toVisibleState, message, dockWorkspace, menuLeftPane);
      }

      private void TogglePane(bool ToVisibilityState, string Message, System.Windows.Forms.Control Workspace, ButtonTool button)
      {
        if ((Workspace.Parent as Infragistics.Win.UltraWinDock.DockableWindow).Pane.Pinned == true)
        {
          if (ToVisibilityState)
          {
            (Workspace.Parent as Infragistics.Win.UltraWinDock.DockableWindow).Pane.Show();
            (Workspace.Parent as Infragistics.Win.UltraWinDock.DockableWindow).Pane.Activate();

          }
          else
          {
            (Workspace.Parent as Infragistics.Win.UltraWinDock.DockableWindow).Pane.Close();
          }
          button.SharedProps.Caption = Message;
        }
      }

      [CommandHandler(RWeb.Infrastructure.Interface.Constants.CommandNames.menuRightPaneCommand)]
      public void OnShowRightPaneCommand(object sender, EventArgs args)
      {
        DeckWorkspace deckWorkspace = (DeckWorkspace)_rootWorkItem.Workspaces[WorkspaceNames.RightWorkspace];
        string message;
        bool toVisibleState;

        if ((deckWorkspace.Parent as Infragistics.Win.UltraWinDock.DockableWindow).Pane.Pinned)
        {
          toVisibleState = !(deckWorkspace.Parent as Infragistics.Win.UltraWinDock.DockableWindow).Pane.IsVisible;
        }
        else
        {
          toVisibleState = false;
        }

        if (toVisibleState)
        {
          message = "Hide Property Editor";
        }
        else
        {
          (deckWorkspace.Parent as Infragistics.Win.UltraWinDock.DockableWindow).Pane.Pinned = true;
          message = "Show Property Editor";
        }

        TogglePane(toVisibleState, message, deckWorkspace, menuRightPane);
      }

      [CommandHandler(RWeb.Infrastructure.Interface.Constants.CommandNames.menuBottomPaneCommand)]
      public void OnShowBottomPaneCommand(object sender, EventArgs args)
      {
        DeckWorkspace deckWorkspace = (DeckWorkspace)_rootWorkItem.Workspaces[WorkspaceNames.BottomWorkspace];
        string message;
        bool toVisibleState;
        
        if ((deckWorkspace.Parent as Infragistics.Win.UltraWinDock.DockableWindow).Pane.Pinned)
        {
          toVisibleState = !(deckWorkspace.Parent as Infragistics.Win.UltraWinDock.DockableWindow).Pane.IsVisible;
        }
        else
        {
          toVisibleState = false;
        }

        if (toVisibleState)
        {
          message = "Hide Detail Pane";
        }
        else
        {
          (deckWorkspace.Parent as Infragistics.Win.UltraWinDock.DockableWindow).Pane.Pinned = true;
          message = "Show Detail Editor";
        }

        TogglePane(toVisibleState, message, deckWorkspace, menuBottomPane);
      }

      [EventSubscription(Infrastructure.Interface.Constants.EventTopicNames.PaneClosed, ThreadOption.UserInterface)]
      public void OnPaneClosed(object sender, RWeb.Infrastructure.Interface.PaneEventArgs args)
      {
        switch (args.PaneName)
        {
          case PaneNames.LeftPane:
            TogglePane(false, "Show Navigation Pane", _rootWorkItem.Workspaces[WorkspaceNames.LeftWorkspace] as System.Windows.Forms.Control, menuLeftPane);
            break;
          case PaneNames.RightPane:
            TogglePane(false, "Show Property Editor", _rootWorkItem.Workspaces[WorkspaceNames.RightWorkspace] as System.Windows.Forms.Control, menuRightPane);
            break;
          case PaneNames.BottomPane:
            TogglePane(false, "Show Detail Pane", _rootWorkItem.Workspaces[WorkspaceNames.BottomWorkspace] as System.Windows.Forms.Control, menuBottomPane);
            break;
          default:
            throw new NotImplementedException("Unknown Pane Name: " + args.PaneName);
        }
        
      }

    }
}
