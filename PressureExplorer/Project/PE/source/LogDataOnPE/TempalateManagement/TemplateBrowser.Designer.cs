using RWeb6.FW.Persistence;

namespace RWeb6.UI.Windows.Templates
{
    partial class TemplateBrowser
    {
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

            SessionManager.GetInstance().CloseSession(SessionKey);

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
            Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn ultraListViewSubItemColumn1 = new Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn("Type");
            Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn ultraListViewSubItemColumn2 = new Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn("ExportType");
            Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn ultraListViewSubItemColumn3 = new Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn("Modified");
            Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn ultraListViewSubItemColumn4 = new Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn("Created");
            Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn ultraListViewSubItemColumn5 = new Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn("Read Only");
            Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn ultraListViewSubItemColumn6 = new Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn("Description");
            this.listViewTemplate = new Infragistics.Win.UltraWinListView.UltraListView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.NewFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.Cut = new System.Windows.Forms.ToolStripMenuItem();
            this.Copy = new System.Windows.Forms.ToolStripMenuItem();
            this.Paste = new System.Windows.Forms.ToolStripMenuItem();
            this.Delete = new System.Windows.Forms.ToolStripMenuItem();
            this.Rename = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.listViewTemplate)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // listViewTemplate
            // 
            this.listViewTemplate.ContextMenuStrip = this.contextMenuStrip1;
            this.listViewTemplate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewTemplate.ItemSettings.HotTracking = true;
            this.listViewTemplate.Location = new System.Drawing.Point(0, 0);
            this.listViewTemplate.MainColumn.Key = "Name";
            this.listViewTemplate.Name = "listViewTemplate";
            this.listViewTemplate.Size = new System.Drawing.Size(445, 271);
            ultraListViewSubItemColumn1.Key = "Type";
            ultraListViewSubItemColumn2.Key = "ExportType";
            ultraListViewSubItemColumn3.Key = "Modified";
            ultraListViewSubItemColumn4.Key = "Created";
            ultraListViewSubItemColumn5.Key = "Read Only";
            ultraListViewSubItemColumn6.Key = "Description";
            this.listViewTemplate.SubItemColumns.AddRange(new Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn[] {
            ultraListViewSubItemColumn1,
            ultraListViewSubItemColumn2,
            ultraListViewSubItemColumn3,
            ultraListViewSubItemColumn4,
            ultraListViewSubItemColumn5,
            ultraListViewSubItemColumn6});
            this.listViewTemplate.TabIndex = 0;
            this.listViewTemplate.Text = "ultraListView1";
            this.listViewTemplate.ViewSettingsDetails.FullRowSelect = true;
            this.listViewTemplate.MouseClick += new System.Windows.Forms.MouseEventHandler(this.listViewTemplate_MouseClick);
            this.listViewTemplate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listViewTemplate_KeyDown);
            this.listViewTemplate.ItemExitingEditMode += new Infragistics.Win.UltraWinListView.ItemExitingEditModeEventHandler(this.listViewTemplate_ItemExitingEditMode);
            this.listViewTemplate.ItemEnteredEditMode += new Infragistics.Win.UltraWinListView.ItemEnteredEditModeEventHandler(this.listViewTemplate_ItemEnteredEditMode);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.NewFolder,
            this.Cut,
            this.Copy,
            this.Paste,
            this.Delete,
            this.Rename});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(153, 158);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // NewFolder
            // 
            this.NewFolder.Name = "NewFolder";
            this.NewFolder.Size = new System.Drawing.Size(152, 22);
            this.NewFolder.Text = "New Folder";
            this.NewFolder.Click += new System.EventHandler(this.NewFolder_Click);
            // 
            // Cut
            // 
            this.Cut.Name = "Cut";
            this.Cut.Size = new System.Drawing.Size(152, 22);
            this.Cut.Text = "Cut";
            this.Cut.Click += new System.EventHandler(this.Cut_Click);
            // 
            // Copy
            // 
            this.Copy.Name = "Copy";
            this.Copy.Size = new System.Drawing.Size(152, 22);
            this.Copy.Text = "Copy";
            this.Copy.Click += new System.EventHandler(this.Copy_Click);
            // 
            // Paste
            // 
            this.Paste.Name = "Paste";
            this.Paste.Size = new System.Drawing.Size(152, 22);
            this.Paste.Text = "Paste";
            this.Paste.Click += new System.EventHandler(this.Paste_Click);
            // 
            // Delete
            // 
            this.Delete.Name = "Delete";
            this.Delete.Size = new System.Drawing.Size(152, 22);
            this.Delete.Text = "Delete";
            this.Delete.Click += new System.EventHandler(this.Delete_Click);
            // 
            // Rename
            // 
            this.Rename.Name = "Rename";
            this.Rename.Size = new System.Drawing.Size(152, 22);
            this.Rename.Text = "Rename";
            this.Rename.Click += new System.EventHandler(this.Rename_Click);
            // 
            // TemplateBrowser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.listViewTemplate);
            this.Name = "TemplateBrowser";
            this.Size = new System.Drawing.Size(445, 271);
            ((System.ComponentModel.ISupportInitialize)(this.listViewTemplate)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Infragistics.Win.UltraWinListView.UltraListView listViewTemplate;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem Copy;
        private System.Windows.Forms.ToolStripMenuItem Paste;
        private System.Windows.Forms.ToolStripMenuItem NewFolder;
        private System.Windows.Forms.ToolStripMenuItem Cut;
        private System.Windows.Forms.ToolStripMenuItem Delete;
        private System.Windows.Forms.ToolStripMenuItem Rename;
    }
}
