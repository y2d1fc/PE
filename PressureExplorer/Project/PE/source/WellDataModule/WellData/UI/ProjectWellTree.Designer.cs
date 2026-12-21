namespace RWeb6.UI.Windows.WellData
{
    partial class ProjectWellTree
    {
        /// <summary>
        /// The presenter used by this view.
        /// </summary>
        private RWeb6.UI.Windows.WellData.ProjectWellTreePresenter _presenter = null;

        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
          this.components = new System.ComponentModel.Container();
          System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProjectWellTree));
          Infragistics.Win.UltraWinToolbars.UltraToolbar ultraToolbar1 = new Infragistics.Win.UltraWinToolbars.UltraToolbar("Standard");
          Infragistics.Win.UltraWinToolbars.StateButtonTool stateButtonTool1 = new Infragistics.Win.UltraWinToolbars.StateButtonTool("ShowEmptyRuns", "");
          Infragistics.Win.UltraWinToolbars.ButtonTool buttonTool1 = new Infragistics.Win.UltraWinToolbars.ButtonTool("Add Run");
          Infragistics.Win.UltraWinToolbars.ButtonTool buttonTool2 = new Infragistics.Win.UltraWinToolbars.ButtonTool("Add Suite");
          Infragistics.Win.UltraWinToolbars.ButtonTool buttonTool3 = new Infragistics.Win.UltraWinToolbars.ButtonTool("Edit Run");
          Infragistics.Win.UltraWinToolbars.ButtonTool buttonTool4 = new Infragistics.Win.UltraWinToolbars.ButtonTool("Delete Run");
          Infragistics.Win.UltraWinToolbars.ButtonTool buttonTool5 = new Infragistics.Win.UltraWinToolbars.ButtonTool("Edit Suite");
          Infragistics.Win.UltraWinToolbars.ButtonTool buttonTool6 = new Infragistics.Win.UltraWinToolbars.ButtonTool("Delete Suite");
          Infragistics.Win.UltraWinToolbars.StateButtonTool stateButtonTool2 = new Infragistics.Win.UltraWinToolbars.StateButtonTool("ShowEmptyRuns", "");
          Infragistics.Win.UltraWinToolbars.ButtonTool buttonTool7 = new Infragistics.Win.UltraWinToolbars.ButtonTool("Edit Well");
          Infragistics.Win.UltraWinToolbars.ButtonTool buttonTool8 = new Infragistics.Win.UltraWinToolbars.ButtonTool("Edit Project");
          Infragistics.Win.UltraWinToolbars.ButtonTool buttonTool9 = new Infragistics.Win.UltraWinToolbars.ButtonTool("Add Project");
          Infragistics.Win.UltraWinToolbars.ButtonTool buttonTool10 = new Infragistics.Win.UltraWinToolbars.ButtonTool("Delete Project");
          Infragistics.Win.UltraWinToolbars.ButtonTool buttonTool11 = new Infragistics.Win.UltraWinToolbars.ButtonTool("Add Well");
          Infragistics.Win.UltraWinToolbars.ButtonTool buttonTool12 = new Infragistics.Win.UltraWinToolbars.ButtonTool("Delete Well");
          Infragistics.Win.UltraWinToolbars.ButtonTool buttonTool13 = new Infragistics.Win.UltraWinToolbars.ButtonTool("Separator");
          Infragistics.Win.UltraWinToolbars.ButtonTool buttonTool14 = new Infragistics.Win.UltraWinToolbars.ButtonTool("-");
          Infragistics.Win.UltraWinToolbars.ButtonTool buttonTool15 = new Infragistics.Win.UltraWinToolbars.ButtonTool("Import Project Data");
          Infragistics.Win.UltraWinToolbars.ButtonTool buttonTool16 = new Infragistics.Win.UltraWinToolbars.ButtonTool("Import Well Data");
          Infragistics.Win.UltraWinToolbars.ButtonTool buttonTool17 = new Infragistics.Win.UltraWinToolbars.ButtonTool("Set As Primary");
          this.tvwMain = new System.Windows.Forms.TreeView();
          this.imageList = new System.Windows.Forms.ImageList(this.components);
          this.ultraToolbarsManager = new Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(this.components);
          this._WirelineRunSelector_Toolbars_Dock_Area_Left = new Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea();
          this._WirelineRunSelector_Toolbars_Dock_Area_Right = new Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea();
          this._WirelineRunSelector_Toolbars_Dock_Area_Top = new Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea();
          this._WirelineRunSelector_Toolbars_Dock_Area_Bottom = new Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea();
          this.helpProvider = new System.Windows.Forms.HelpProvider();
          ((System.ComponentModel.ISupportInitialize)(this.ultraToolbarsManager)).BeginInit();
          this.SuspendLayout();
          // 
          // tvwMain
          // 
          this.ultraToolbarsManager.SetContextMenuUltra(this.tvwMain, "ContextMenu");
          this.tvwMain.Dock = System.Windows.Forms.DockStyle.Fill;
          this.tvwMain.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
          this.tvwMain.HideSelection = false;
          this.tvwMain.ImageIndex = 0;
          this.tvwMain.ImageList = this.imageList;
          this.tvwMain.Location = new System.Drawing.Point(0, 23);
          this.tvwMain.Name = "tvwMain";
          this.tvwMain.SelectedImageIndex = 1;
          this.tvwMain.ShowNodeToolTips = true;
          this.tvwMain.Size = new System.Drawing.Size(306, 307);
          this.tvwMain.TabIndex = 0;
          this.tvwMain.AfterCollapse += new System.Windows.Forms.TreeViewEventHandler(this.tvwMain_AfterCollapse);
          this.tvwMain.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.tvwMain_NodeMouseClick);
          this.tvwMain.AfterExpand += new System.Windows.Forms.TreeViewEventHandler(this.tvwMain_AfterExpand);
          // 
          // imageList
          // 
          this.imageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList.ImageStream")));
          this.imageList.TransparentColor = System.Drawing.Color.Lime;
          this.imageList.Images.SetKeyName(0, "folder_closed.bmp");
          this.imageList.Images.SetKeyName(1, "folder_opened.bmp");
          this.imageList.Images.SetKeyName(2, "oil_rig_small.bmp");
          this.imageList.Images.SetKeyName(3, "oil_rig_small_selected.bmp");
          this.imageList.Images.SetKeyName(4, "Suite.bmp");
          this.imageList.Images.SetKeyName(5, "SuiteSelected.bmp");
          this.imageList.Images.SetKeyName(6, "DataRun.bmp");
          this.imageList.Images.SetKeyName(7, "DataRunSelected.bmp");
          this.imageList.Images.SetKeyName(8, "GreyDataRun.bmp");
          // 
          // ultraToolbarsManager
          // 
          this.ultraToolbarsManager.DesignerFlags = 1;
          this.ultraToolbarsManager.DockWithinContainer = this;
          this.ultraToolbarsManager.ImageListLarge = this.imageList;
          this.ultraToolbarsManager.ImageListSmall = this.imageList;
          this.ultraToolbarsManager.RuntimeCustomizationOptions = Infragistics.Win.UltraWinToolbars.RuntimeCustomizationOptions.None;
          this.ultraToolbarsManager.ShowFullMenusDelay = 500;
          ultraToolbar1.DockedColumn = 0;
          ultraToolbar1.DockedRow = 0;
          ultraToolbar1.FloatingLocation = new System.Drawing.Point(246, 230);
          ultraToolbar1.FloatingSize = new System.Drawing.Size(100, 44);
          ultraToolbar1.Settings.AllowCustomize = Infragistics.Win.DefaultableBoolean.False;
          ultraToolbar1.Settings.AllowFloating = Infragistics.Win.DefaultableBoolean.False;
          ultraToolbar1.Settings.AllowHiding = Infragistics.Win.DefaultableBoolean.False;
          ultraToolbar1.ShowInToolbarList = false;
          ultraToolbar1.Text = "Standard";
          ultraToolbar1.Tools.AddRange(new Infragistics.Win.UltraWinToolbars.ToolBase[] {
            stateButtonTool1});
          this.ultraToolbarsManager.Toolbars.AddRange(new Infragistics.Win.UltraWinToolbars.UltraToolbar[] {
            ultraToolbar1});
          buttonTool1.SharedProps.Caption = "Add Run";
          buttonTool2.SharedProps.Caption = "Add Suite";
          buttonTool3.SharedProps.Caption = "Edit Run";
          buttonTool4.SharedProps.Caption = "Delete Run";
          buttonTool5.SharedProps.Caption = "Edit Suite";
          buttonTool6.SharedProps.Caption = "Delete Suite";
          stateButtonTool2.SharedProps.Caption = "Show Empty Runs";
          buttonTool7.SharedProps.Caption = "Edit Well";
          buttonTool8.SharedProps.Caption = "Edit Project";
          buttonTool9.SharedProps.Caption = "Add Project";
          buttonTool10.SharedProps.Caption = "Delete Project";
          buttonTool11.SharedProps.Caption = "Add Well";
          buttonTool12.SharedProps.Caption = "Delete Well";
          buttonTool13.SharedProps.Caption = "&-";
          buttonTool14.SharedProps.Caption = "-";
          buttonTool15.SharedProps.Caption = "Import Project Data";
          buttonTool16.SharedProps.Caption = "Import Well Data";
          buttonTool17.SharedProps.Caption = "Set As Primary";
          this.ultraToolbarsManager.Tools.AddRange(new Infragistics.Win.UltraWinToolbars.ToolBase[] {
            buttonTool1,
            buttonTool2,
            buttonTool3,
            buttonTool4,
            buttonTool5,
            buttonTool6,
            stateButtonTool2,
            buttonTool7,
            buttonTool8,
            buttonTool9,
            buttonTool10,
            buttonTool11,
            buttonTool12,
            buttonTool13,
            buttonTool14,
            buttonTool15,
            buttonTool16,
            buttonTool17});
          this.ultraToolbarsManager.Visible = false;
          this.ultraToolbarsManager.BeforeToolDropdown += new Infragistics.Win.UltraWinToolbars.BeforeToolDropdownEventHandler(this.ultraToolbarsManager_BeforeToolDropdown);
          this.ultraToolbarsManager.ToolClick += new Infragistics.Win.UltraWinToolbars.ToolClickEventHandler(this.ultraToolbarsManager_ToolClick);
          // 
          // _WirelineRunSelector_Toolbars_Dock_Area_Left
          // 
          this._WirelineRunSelector_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
          this._WirelineRunSelector_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control;
          this._WirelineRunSelector_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left;
          this._WirelineRunSelector_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText;
          this._WirelineRunSelector_Toolbars_Dock_Area_Left.Location = new System.Drawing.Point(0, 23);
          this._WirelineRunSelector_Toolbars_Dock_Area_Left.Name = "_WirelineRunSelector_Toolbars_Dock_Area_Left";
          this._WirelineRunSelector_Toolbars_Dock_Area_Left.Size = new System.Drawing.Size(0, 307);
          this._WirelineRunSelector_Toolbars_Dock_Area_Left.ToolbarsManager = this.ultraToolbarsManager;
          // 
          // _WirelineRunSelector_Toolbars_Dock_Area_Right
          // 
          this._WirelineRunSelector_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
          this._WirelineRunSelector_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control;
          this._WirelineRunSelector_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right;
          this._WirelineRunSelector_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText;
          this._WirelineRunSelector_Toolbars_Dock_Area_Right.Location = new System.Drawing.Point(306, 23);
          this._WirelineRunSelector_Toolbars_Dock_Area_Right.Name = "_WirelineRunSelector_Toolbars_Dock_Area_Right";
          this._WirelineRunSelector_Toolbars_Dock_Area_Right.Size = new System.Drawing.Size(0, 307);
          this._WirelineRunSelector_Toolbars_Dock_Area_Right.ToolbarsManager = this.ultraToolbarsManager;
          // 
          // _WirelineRunSelector_Toolbars_Dock_Area_Top
          // 
          this._WirelineRunSelector_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
          this._WirelineRunSelector_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control;
          this._WirelineRunSelector_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top;
          this._WirelineRunSelector_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText;
          this._WirelineRunSelector_Toolbars_Dock_Area_Top.Location = new System.Drawing.Point(0, 0);
          this._WirelineRunSelector_Toolbars_Dock_Area_Top.Name = "_WirelineRunSelector_Toolbars_Dock_Area_Top";
          this._WirelineRunSelector_Toolbars_Dock_Area_Top.Size = new System.Drawing.Size(306, 23);
          this._WirelineRunSelector_Toolbars_Dock_Area_Top.ToolbarsManager = this.ultraToolbarsManager;
          // 
          // _WirelineRunSelector_Toolbars_Dock_Area_Bottom
          // 
          this._WirelineRunSelector_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
          this._WirelineRunSelector_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control;
          this._WirelineRunSelector_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom;
          this._WirelineRunSelector_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText;
          this._WirelineRunSelector_Toolbars_Dock_Area_Bottom.Location = new System.Drawing.Point(0, 330);
          this._WirelineRunSelector_Toolbars_Dock_Area_Bottom.Name = "_WirelineRunSelector_Toolbars_Dock_Area_Bottom";
          this._WirelineRunSelector_Toolbars_Dock_Area_Bottom.Size = new System.Drawing.Size(306, 0);
          this._WirelineRunSelector_Toolbars_Dock_Area_Bottom.ToolbarsManager = this.ultraToolbarsManager;
          // 
          // ProjectWellTree
          // 
          this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
          this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
          this.Controls.Add(this.tvwMain);
          this.Controls.Add(this._WirelineRunSelector_Toolbars_Dock_Area_Left);
          this.Controls.Add(this._WirelineRunSelector_Toolbars_Dock_Area_Right);
          this.Controls.Add(this._WirelineRunSelector_Toolbars_Dock_Area_Top);
          this.Controls.Add(this._WirelineRunSelector_Toolbars_Dock_Area_Bottom);
          this.Name = "ProjectWellTree";
          this.Size = new System.Drawing.Size(306, 330);
          this.Title = "Well Navigation";
          this.Load += new System.EventHandler(this.WirelineRunSelector_Load);
          ((System.ComponentModel.ISupportInitialize)(this.ultraToolbarsManager)).EndInit();
          this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ImageList imageList;
        private Infragistics.Win.UltraWinToolbars.UltraToolbarsManager ultraToolbarsManager;
        private Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea _WirelineRunSelector_Toolbars_Dock_Area_Left;
        private Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea _WirelineRunSelector_Toolbars_Dock_Area_Right;
        private Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea _WirelineRunSelector_Toolbars_Dock_Area_Top;
        private Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea _WirelineRunSelector_Toolbars_Dock_Area_Bottom;
        private System.Windows.Forms.HelpProvider helpProvider;
        private System.Windows.Forms.TreeView tvwMain;

    }
}
