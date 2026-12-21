using System;
using System.Windows.Forms;
using Microsoft.Practices.ObjectBuilder;
using RWeb.Infrastructure.Interface.Constants;
using Infragistics.Win.UltraWinToolbars;
using Infragistics.Win.UltraWinStatusBar;
using Microsoft.Practices.CompositeUI.SmartParts;
using Microsoft.Practices.CompositeUI.EventBroker;
using Infragistics.Win.UltraWinDock;
using Infragistics.Practices.CompositeUI.WinForms;

namespace RWeb.Infrastructure.Layout
{
    public partial class ShellLayoutView : UserControl
    {
        [EventPublication(EventTopicNames.SmartPartActivated, PublicationScope.Global)]
        public event EventHandler<WorkspaceEventArgs> SmartPartActivated;

      private System.Drawing.Size formSize, contentSize, bottomSize;
      private int heightMargin;

      internal UltraMdiTabWorkspace ContentWorkspace
      {
        get
        {
          return contentWorkspace;
        }
      }

        private ShellLayoutViewPresenter _presenter;

        /// <summary>
        /// Initializes a new instance of the <see cref="T:ShellLayoutView"/> class.
        /// </summary>
        public ShellLayoutView()
        {
            InitializeComponent();
            leftWorkspace.Name = WorkspaceNames.LeftWorkspace;
            rightWorkspace.Name = WorkspaceNames.RightWorkspace;
            bottomWorkspace.Name = WorkspaceNames.BottomWorkspace;
            contentWorkspace.WorkspaceName = Interface.Constants.WorkspaceNames.ContentWorkspace;

            formSize = this.Size;
            //contentSize = new System.Drawing.Size(contentWorkspace.Size.Width, contentWorkspace.Size.Height);
            //bottomSize = new System.Drawing.Size(bottomWorkspace.Size.Width, bottomWorkspace.Size.Height );

            heightMargin = formSize.Height - contentSize.Height - bottomSize.Height;
        }

        #region properties

        /// <summary>
        /// Sets the presenter.
        /// </summary>
        /// <value>The presenter.</value>
        [CreateNew]
        public ShellLayoutViewPresenter Presenter
        {
            get { return _presenter; }
            set
            {
                _presenter = value;
                _presenter.View = this;
            }
        }

        /// <summary>
        /// Gets the main menu strip.
        /// </summary>
        /// <value>The main menu strip.</value>
        internal UltraToolbar MainMenu
        {
            get
            {
                UltraToolbar mainMenuBar = ultraToolbarsManager1.Toolbars["mainMenuBar"];
                return mainMenuBar;
            }
        }

        /// <summary>
        /// Gets the main status strip.
        /// </summary>
        /// <value>The main status strip.</value>
        internal UltraStatusBar MainStatusBar
        {
            get { return this.mainStatusBar; }
        }

        /// <summary>
        /// Gets the main toolbar strip.
        /// </summary>
        /// <value>The main toolbar strip.</value>
        internal UltraToolbar MainToolbar
        {
            get { return this.ultraToolbarsManager1.Toolbars["mainToolBar"]; }
        }

        internal UltraToolbar ModuleToolbar
        {
            get { return this.ultraToolbarsManager1.Toolbars["moduleToolBar"]; }
        }

        internal ToolbarsCollection ToolBars
        {
            get { return ultraToolbarsManager1.Toolbars; }
        }

        internal IWorkspace MainWorkspace
        {
            get { return this.contentWorkspace; }
        }
        #endregion

        /// <summary>
        /// Close the application.
        /// </summary>
        private void OnFileExit(object sender, EventArgs e)
        {
            _presenter.OnFileExit();
        }

        /// <summary>
        /// Sets the status label.
        /// </summary>
        /// <param name="text">The text.</param>
        public void SetStatusLabel(string text)
        {
            this.mainStatusBar.Panels["LeftStatusText"].Text = text;
            // force the status bar to display new status immediately
            this.mainStatusBar.Update();
          }

      private void ShellLayoutView_SizeChanged(object sender, EventArgs e)
      {
        //this.ultraDockWorkspace1.DockAreas[ContentWorkspaceArea].Size = new System.Drawing.Size(((this.Size.Width / formSize.Width) * contentSize.Width), (int) ((((double)this.Size.Height - (double)heightMargin) / ((double)formSize.Height - (double)heightMargin)) * (double)contentSize.Height));
        //this.ultraDockWorkspace1.DockAreas[BottomWorkspaceArea].Size = new System.Drawing.Size(((this.Size.Width / formSize.Width) * bottomSize.Width), (int) ((((double)this.Size.Height - (double)heightMargin) / ((double)formSize.Height - (double)heightMargin)) * (double)bottomSize.Height));

      }

      private void bottomWorkspace_SmartPartActivated(object sender, WorkspaceEventArgs e)
      {
        Presenter.SetActiveSmartPart(e.SmartPart);
        if (SmartPartActivated != null)
        {
        }
      }

        private void contentWorkspace_SmartPartActivated(object sender, WorkspaceEventArgs e)
      {
        SetupDockPane(sender, ContentWorkspaceArea);
      }

      private void leftWorkspace_SmartPartActivated(object sender, WorkspaceEventArgs e)
      {
        SetupDockPane(sender, LeftWorkspaceArea);
      }

      private void rightWorkspace_SmartPartActivated(object sender, WorkspaceEventArgs e)
      {
        SetupDockPane(sender, RightWorkspaceArea);
      }

      private void SetupDockPane(object sender, string dockAreaName)
      {
        
        if (this.ultraDockWorkspace1.DockAreas[dockAreaName] == null)
        {
         return;
        }

        if (this.ultraDockWorkspace1.DockAreas[dockAreaName].Panes.Count == 0)
        {
          return;
        }

        DockablePaneBase pane = this.ultraDockWorkspace1.DockAreas[dockAreaName].Panes[0];

        IWorkspace ws = sender as IWorkspace;

        if (ws == null )
        {
          pane.Text = string.Empty;
        }
        else
        {
          DockableUserControl activeSmartPart = ws.ActiveSmartPart as DockableUserControl;

          if (activeSmartPart == null )
          {
            if (ws.ActiveSmartPart == null)
            {
              pane.Text = "";
            }
            else
            {
              pane.Text = ws.ActiveSmartPart.ToString();
            }
          }
          else
          {
            pane.Text = activeSmartPart.Title;
          }

        }
      }

    }
}

