namespace RWeb6.FormationPressure.UI
{
    partial class PressureChartNavigator
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PressureChartNavigator));
            Infragistics.Win.UltraWinToolbars.UltraToolbar ultraToolbar1 = new Infragistics.Win.UltraWinToolbars.UltraToolbar("Standard");
            Infragistics.Win.UltraWinToolbars.PopupMenuTool popupMenuTool1 = new Infragistics.Win.UltraWinToolbars.PopupMenuTool("ContextMenu");
            Infragistics.Win.UltraWinToolbars.PopupMenuTool popupMenuTool2 = new Infragistics.Win.UltraWinToolbars.PopupMenuTool("ContextMenu");
            this.treeView = new System.Windows.Forms.TreeView();
            this.imageListSmall = new System.Windows.Forms.ImageList(this.components);
            this.ultraToolbarsManager = new Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(this.components);
            this._PressureChartNavigator_Toolbars_Dock_Area_Left = new Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea();
            this._PressureChartNavigator_Toolbars_Dock_Area_Right = new Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea();
            this._PressureChartNavigator_Toolbars_Dock_Area_Top = new Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea();
            this._PressureChartNavigator_Toolbars_Dock_Area_Bottom = new Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea();
            this.helpProvider = new System.Windows.Forms.HelpProvider();
            ((System.ComponentModel.ISupportInitialize)(this.ultraToolbarsManager)).BeginInit();
            this.SuspendLayout();
            // 
            // treeView
            // 
            this.ultraToolbarsManager.SetContextMenuUltra(this.treeView, "ContextMenu");
            this.treeView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeView.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.treeView.HideSelection = false;
            this.treeView.ImageIndex = 0;
            this.treeView.ImageList = this.imageListSmall;
            this.treeView.Location = new System.Drawing.Point(0, 23);
            this.treeView.Name = "treeView";
            this.treeView.SelectedImageIndex = 0;
            this.treeView.Size = new System.Drawing.Size(150, 127);
            this.treeView.TabIndex = 0;
            this.treeView.NodeMouseDoubleClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.treeView_NodeMouseDoubleClick);
            this.treeView.BeforeExpand += new System.Windows.Forms.TreeViewCancelEventHandler(this.treeView_BeforeExpand);
            this.treeView.BeforeCollapse += new System.Windows.Forms.TreeViewCancelEventHandler(this.treeView_BeforeCollapse);
            this.treeView.KeyUp += new System.Windows.Forms.KeyEventHandler(this.treeView_KeyUp);
            this.treeView.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.treeView_NodeMouseClick);
            // 
            // imageListSmall
            // 
            this.imageListSmall.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageListSmall.ImageStream")));
            this.imageListSmall.TransparentColor = System.Drawing.Color.Lime;
            this.imageListSmall.Images.SetKeyName(0, "icon_chart.bmp");
            this.imageListSmall.Images.SetKeyName(1, "icon_gradient.bmp");
            this.imageListSmall.Images.SetKeyName(2, "icon_text.bmp");
            this.imageListSmall.Images.SetKeyName(3, "folder_closed.bmp");
            this.imageListSmall.Images.SetKeyName(4, "folder_opened.bmp");
            this.imageListSmall.Images.SetKeyName(5, "HLLine.png");
            // 
            // ultraToolbarsManager
            // 
            this.ultraToolbarsManager.DesignerFlags = 1;
            this.ultraToolbarsManager.DockWithinContainer = this;
            this.ultraToolbarsManager.ShowFullMenusDelay = 500;
            ultraToolbar1.DockedColumn = 0;
            ultraToolbar1.DockedRow = 0;
            ultraToolbar1.NonInheritedTools.AddRange(new Infragistics.Win.UltraWinToolbars.ToolBase[] {
            popupMenuTool1});
            ultraToolbar1.Text = "Standard";
            this.ultraToolbarsManager.Toolbars.AddRange(new Infragistics.Win.UltraWinToolbars.UltraToolbar[] {
            ultraToolbar1});
            popupMenuTool2.SharedProps.Caption = "ContextMenu";
            this.ultraToolbarsManager.Tools.AddRange(new Infragistics.Win.UltraWinToolbars.ToolBase[] {
            popupMenuTool2});
            this.ultraToolbarsManager.BeforeToolDropdown += new Infragistics.Win.UltraWinToolbars.BeforeToolDropdownEventHandler(this.ultraToolbarsManager_BeforeToolDropdown);
            // 
            // _PressureChartNavigator_Toolbars_Dock_Area_Left
            // 
            this._PressureChartNavigator_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this._PressureChartNavigator_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control;
            this._PressureChartNavigator_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left;
            this._PressureChartNavigator_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText;
            this._PressureChartNavigator_Toolbars_Dock_Area_Left.Location = new System.Drawing.Point(0, 23);
            this._PressureChartNavigator_Toolbars_Dock_Area_Left.Name = "_PressureChartNavigator_Toolbars_Dock_Area_Left";
            this._PressureChartNavigator_Toolbars_Dock_Area_Left.Size = new System.Drawing.Size(0, 127);
            this._PressureChartNavigator_Toolbars_Dock_Area_Left.ToolbarsManager = this.ultraToolbarsManager;
            // 
            // _PressureChartNavigator_Toolbars_Dock_Area_Right
            // 
            this._PressureChartNavigator_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this._PressureChartNavigator_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control;
            this._PressureChartNavigator_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right;
            this._PressureChartNavigator_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText;
            this._PressureChartNavigator_Toolbars_Dock_Area_Right.Location = new System.Drawing.Point(150, 23);
            this._PressureChartNavigator_Toolbars_Dock_Area_Right.Name = "_PressureChartNavigator_Toolbars_Dock_Area_Right";
            this._PressureChartNavigator_Toolbars_Dock_Area_Right.Size = new System.Drawing.Size(0, 127);
            this._PressureChartNavigator_Toolbars_Dock_Area_Right.ToolbarsManager = this.ultraToolbarsManager;
            // 
            // _PressureChartNavigator_Toolbars_Dock_Area_Top
            // 
            this._PressureChartNavigator_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this._PressureChartNavigator_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control;
            this._PressureChartNavigator_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top;
            this._PressureChartNavigator_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText;
            this._PressureChartNavigator_Toolbars_Dock_Area_Top.Location = new System.Drawing.Point(0, 0);
            this._PressureChartNavigator_Toolbars_Dock_Area_Top.Name = "_PressureChartNavigator_Toolbars_Dock_Area_Top";
            this._PressureChartNavigator_Toolbars_Dock_Area_Top.Size = new System.Drawing.Size(150, 23);
            this._PressureChartNavigator_Toolbars_Dock_Area_Top.ToolbarsManager = this.ultraToolbarsManager;
            // 
            // _PressureChartNavigator_Toolbars_Dock_Area_Bottom
            // 
            this._PressureChartNavigator_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this._PressureChartNavigator_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control;
            this._PressureChartNavigator_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom;
            this._PressureChartNavigator_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText;
            this._PressureChartNavigator_Toolbars_Dock_Area_Bottom.Location = new System.Drawing.Point(0, 150);
            this._PressureChartNavigator_Toolbars_Dock_Area_Bottom.Name = "_PressureChartNavigator_Toolbars_Dock_Area_Bottom";
            this._PressureChartNavigator_Toolbars_Dock_Area_Bottom.Size = new System.Drawing.Size(150, 0);
            this._PressureChartNavigator_Toolbars_Dock_Area_Bottom.ToolbarsManager = this.ultraToolbarsManager;
            // 
            // PressureChartNavigator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.treeView);
            this.Controls.Add(this._PressureChartNavigator_Toolbars_Dock_Area_Left);
            this.Controls.Add(this._PressureChartNavigator_Toolbars_Dock_Area_Right);
            this.Controls.Add(this._PressureChartNavigator_Toolbars_Dock_Area_Top);
            this.Controls.Add(this._PressureChartNavigator_Toolbars_Dock_Area_Bottom);
            this.Name = "PressureChartNavigator";
            this.Load += new System.EventHandler(this.PressureChartNavigator_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ultraToolbarsManager)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TreeView treeView;
        private System.Windows.Forms.ImageList imageListSmall;
        private Infragistics.Win.UltraWinToolbars.UltraToolbarsManager ultraToolbarsManager;
        private Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea _PressureChartNavigator_Toolbars_Dock_Area_Left;
        private Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea _PressureChartNavigator_Toolbars_Dock_Area_Right;
        private Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea _PressureChartNavigator_Toolbars_Dock_Area_Top;
        private Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea _PressureChartNavigator_Toolbars_Dock_Area_Bottom;
        private System.Windows.Forms.HelpProvider helpProvider;
    }
}