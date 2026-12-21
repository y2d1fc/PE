using RWeb6.FW.Persistence;
namespace RWeb6.UI.Windows.Templates
{
    partial class TemplateSelector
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TemplateSelector));
            Infragistics.Win.Appearance appearance6 = new Infragistics.Win.Appearance();
            this.TemplateSelector_Fill_Panel = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.btnCancel = new Infragistics.Win.Misc.UltraButton();
            this.btnOk = new Infragistics.Win.Misc.UltraButton();
            this.txtFileName = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.cmbTemplateTypes = new System.Windows.Forms.ComboBox();
            this.ultraLabel3 = new Infragistics.Win.Misc.UltraLabel();
            this.ultraLabel2 = new Infragistics.Win.Misc.UltraLabel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.buttonListBar1 = new RWeb6.UI.Windows.Templates.ButtonListBar();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.templateBrowser1 = new RWeb6.UI.Windows.Templates.TemplateBrowser();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnup = new System.Windows.Forms.ToolStripButton();
            this.btnDel = new System.Windows.Forms.ToolStripButton();
            this.btnNewFolder = new System.Windows.Forms.ToolStripButton();
            this.toolStripDropDownButton1 = new System.Windows.Forms.ToolStripDropDownButton();
            this.toolThumbnail = new System.Windows.Forms.ToolStripMenuItem();
            this.toolTitles = new System.Windows.Forms.ToolStripMenuItem();
            this.toolIcons = new System.Windows.Forms.ToolStripMenuItem();
            this.toolList = new System.Windows.Forms.ToolStripMenuItem();
            this.toolDetail = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.virtualAddressDropdown1 = new RWeb6.UI.Windows.Templates.VirtualAddressDropdown();
            this.ultraLabel1 = new Infragistics.Win.Misc.UltraLabel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.ultraToolTipManager1 = new Infragistics.Win.UltraWinToolTip.UltraToolTipManager(this.components);
            this.TemplateSelector_Fill_Panel.SuspendLayout();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtFileName)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // TemplateSelector_Fill_Panel
            // 
            this.TemplateSelector_Fill_Panel.Controls.Add(this.panel5);
            this.TemplateSelector_Fill_Panel.Controls.Add(this.panel3);
            this.TemplateSelector_Fill_Panel.Cursor = System.Windows.Forms.Cursors.Default;
            this.TemplateSelector_Fill_Panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TemplateSelector_Fill_Panel.Location = new System.Drawing.Point(0, 0);
            this.TemplateSelector_Fill_Panel.Name = "TemplateSelector_Fill_Panel";
            this.TemplateSelector_Fill_Panel.Size = new System.Drawing.Size(581, 451);
            this.TemplateSelector_Fill_Panel.TabIndex = 0;
            // 
            // panel5
            // 
            this.panel5.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel5.Controls.Add(this.btnCancel);
            this.panel5.Controls.Add(this.btnOk);
            this.panel5.Controls.Add(this.txtFileName);
            this.panel5.Controls.Add(this.cmbTemplateTypes);
            this.panel5.Controls.Add(this.ultraLabel3);
            this.panel5.Controls.Add(this.ultraLabel2);
            this.panel5.Controls.Add(this.panel1);
            this.panel5.Controls.Add(this.templateBrowser1);
            this.panel5.Location = new System.Drawing.Point(0, 37);
            this.panel5.Name = "panel5";
            this.panel5.Padding = new System.Windows.Forms.Padding(10);
            this.panel5.Size = new System.Drawing.Size(581, 414);
            this.panel5.TabIndex = 6;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(488, 383);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(79, 21);
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Text = "Cancel";
            // 
            // btnOk
            // 
            this.btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOk.Location = new System.Drawing.Point(488, 356);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(79, 21);
            this.btnOk.TabIndex = 10;
            this.btnOk.Text = "OK";
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // txtFileName
            // 
            this.txtFileName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFileName.Location = new System.Drawing.Point(240, 356);
            this.txtFileName.Name = "txtFileName";
            this.txtFileName.Size = new System.Drawing.Size(229, 21);
            this.txtFileName.TabIndex = 9;
            // 
            // cmbTemplateTypes
            // 
            this.cmbTemplateTypes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbTemplateTypes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTemplateTypes.FormattingEnabled = true;
            this.cmbTemplateTypes.Location = new System.Drawing.Point(240, 383);
            this.cmbTemplateTypes.Name = "cmbTemplateTypes";
            this.cmbTemplateTypes.Size = new System.Drawing.Size(229, 21);
            this.cmbTemplateTypes.TabIndex = 8;
            // 
            // ultraLabel3
            // 
            this.ultraLabel3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.ultraLabel3.AutoSize = true;
            this.ultraLabel3.Location = new System.Drawing.Point(133, 387);
            this.ultraLabel3.Name = "ultraLabel3";
            this.ultraLabel3.Size = new System.Drawing.Size(98, 14);
            this.ultraLabel3.TabIndex = 7;
            this.ultraLabel3.Text = "Template Of Type:";
            // 
            // ultraLabel2
            // 
            this.ultraLabel2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.ultraLabel2.AutoSize = true;
            this.ultraLabel2.Location = new System.Drawing.Point(133, 361);
            this.ultraLabel2.Name = "ultraLabel2";
            this.ultraLabel2.Size = new System.Drawing.Size(88, 14);
            this.ultraLabel2.TabIndex = 6;
            this.ultraLabel2.Text = "Template Name:";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.buttonListBar1);
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(111, 411);
            this.panel1.TabIndex = 4;
            // 
            // buttonListBar1
            // 
            this.buttonListBar1.AutoScroll = true;
            this.buttonListBar1.ButtonWidth = 104;
            this.buttonListBar1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonListBar1.ImageList = this.imageList1;
            this.buttonListBar1.Location = new System.Drawing.Point(0, 0);
            this.buttonListBar1.Margin = new System.Windows.Forms.Padding(0);
            this.buttonListBar1.Name = "buttonListBar1";
            this.buttonListBar1.Size = new System.Drawing.Size(107, 407);
            this.buttonListBar1.TabIndex = 0;
            this.buttonListBar1.ToolTip = null;
            this.buttonListBar1.SelectionChanged += new RWeb6.UI.Windows.Templates.SelectionChangedEventHandler(this.buttonListBar1_SelectionChanged);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "NewTemplates.gif");
            this.imageList1.Images.SetKeyName(1, "MyTemplates.gif");
            this.imageList1.Images.SetKeyName(2, "SharedTemplates.gif");
            // 
            // templateBrowser1
            // 
            this.templateBrowser1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.templateBrowser1.Location = new System.Drawing.Point(118, 3);
            this.templateBrowser1.Name = "templateBrowser1";
            this.templateBrowser1.SelectedObject = null;
            this.templateBrowser1.Size = new System.Drawing.Size(457, 347);
            this.templateBrowser1.TabIndex = 5;
            this.templateBrowser1.TemplateRecordTypeFilter = null;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Controls.Add(this.toolStrip1);
            this.panel3.Controls.Add(this.virtualAddressDropdown1);
            this.panel3.Controls.Add(this.ultraLabel1);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(581, 31);
            this.panel3.TabIndex = 3;
            // 
            // panel4
            // 
            this.panel4.Location = new System.Drawing.Point(460, 29);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(109, 8);
            this.panel4.TabIndex = 10;
            // 
            // toolStrip1
            // 
            this.toolStrip1.Dock = System.Windows.Forms.DockStyle.None;
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnup,
            this.btnDel,
            this.btnNewFolder,
            this.toolStripDropDownButton1,
            this.toolStripLabel1});
            this.toolStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.Flow;
            this.toolStrip1.Location = new System.Drawing.Point(470, 9);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(0);
            this.toolStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.toolStrip1.Size = new System.Drawing.Size(98, 23);
            this.toolStrip1.TabIndex = 9;
            // 
            // btnup
            // 
            this.btnup.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnup.Image = global::RWeb6.UI.Windows.Templates.Properties.Resources.GoToParentFolderHS;
            this.btnup.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnup.Name = "btnup";
            this.btnup.Size = new System.Drawing.Size(23, 20);
            this.btnup.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // btnDel
            // 
            this.btnDel.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnDel.Image = global::RWeb6.UI.Windows.Templates.Properties.Resources.DeleteHS;
            this.btnDel.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnDel.Name = "btnDel";
            this.btnDel.Size = new System.Drawing.Size(23, 20);
            this.btnDel.Click += new System.EventHandler(this.toolStripButton2_Click);
            // 
            // btnNewFolder
            // 
            this.btnNewFolder.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnNewFolder.Image = global::RWeb6.UI.Windows.Templates.Properties.Resources.NewFolder1;
            this.btnNewFolder.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnNewFolder.Name = "btnNewFolder";
            this.btnNewFolder.Size = new System.Drawing.Size(23, 20);
            this.btnNewFolder.Click += new System.EventHandler(this.toolStripButton3_Click);
            // 
            // toolStripDropDownButton1
            // 
            this.toolStripDropDownButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripDropDownButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolThumbnail,
            this.toolTitles,
            this.toolIcons,
            this.toolList,
            this.toolDetail});
            this.toolStripDropDownButton1.Image = global::RWeb6.UI.Windows.Templates.Properties.Resources.ThumbnailView;
            this.toolStripDropDownButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripDropDownButton1.Name = "toolStripDropDownButton1";
            this.toolStripDropDownButton1.Size = new System.Drawing.Size(29, 20);
            this.toolStripDropDownButton1.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            // 
            // toolThumbnail
            // 
            this.toolThumbnail.Name = "toolThumbnail";
            this.toolThumbnail.Size = new System.Drawing.Size(137, 22);
            this.toolThumbnail.Text = "Thumbnails";
            // 
            // toolTitles
            // 
            this.toolTitles.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolTitles.Name = "toolTitles";
            this.toolTitles.Size = new System.Drawing.Size(137, 22);
            this.toolTitles.Text = "Title";
            // 
            // toolIcons
            // 
            this.toolIcons.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolIcons.Name = "toolIcons";
            this.toolIcons.Size = new System.Drawing.Size(137, 22);
            this.toolIcons.Text = "Icon";
            // 
            // toolList
            // 
            this.toolList.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolList.Name = "toolList";
            this.toolList.Size = new System.Drawing.Size(137, 22);
            this.toolList.Text = "List";
            // 
            // toolDetail
            // 
            this.toolDetail.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolDetail.Name = "toolDetail";
            this.toolDetail.Size = new System.Drawing.Size(137, 22);
            this.toolDetail.Text = "Details";
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(0, 0);
            // 
            // virtualAddressDropdown1
            // 
            this.virtualAddressDropdown1.Location = new System.Drawing.Point(133, 8);
            this.virtualAddressDropdown1.Name = "virtualAddressDropdown1";
            this.virtualAddressDropdown1.Size = new System.Drawing.Size(321, 22);
            this.virtualAddressDropdown1.TabIndex = 0;
            this.virtualAddressDropdown1.SelectedFolderChanged += new System.EventHandler(this.virtualAddressDropdown1_SelectedFolderChanged);
            // 
            // ultraLabel1
            // 
            appearance6.TextHAlignAsString = "Right";
            this.ultraLabel1.Appearance = appearance6;
            this.ultraLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.ultraLabel1.Location = new System.Drawing.Point(51, 9);
            this.ultraLabel1.Name = "ultraLabel1";
            this.ultraLabel1.Size = new System.Drawing.Size(76, 22);
            this.ultraLabel1.TabIndex = 1;
            this.ultraLabel1.Text = "Look in: ";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.panel2.Location = new System.Drawing.Point(233, 143);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(200, 100);
            this.panel2.TabIndex = 3;
            // 
            // ultraToolTipManager1
            // 
            this.ultraToolTipManager1.ContainingControl = this;
            this.ultraToolTipManager1.DisplayStyle = Infragistics.Win.ToolTipDisplayStyle.Office2007;
            this.ultraToolTipManager1.ToolTipTextStyle = Infragistics.Win.ToolTipTextStyle.Raw;
            // 
            // TemplateSelector
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.TemplateSelector_Fill_Panel);
            this.Name = "TemplateSelector";
            this.Size = new System.Drawing.Size(581, 451);
            this.TemplateSelector_Fill_Panel.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtFileName)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel TemplateSelector_Fill_Panel;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private VirtualAddressDropdown virtualAddressDropdown1;
        private Infragistics.Win.Misc.UltraLabel ultraLabel1;
        private TemplateBrowser templateBrowser1;
        private Infragistics.Win.UltraWinToolTip.UltraToolTipManager ultraToolTipManager1;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripDropDownButton toolStripDropDownButton1;
        private System.Windows.Forms.ToolStripMenuItem toolThumbnail;
        private System.Windows.Forms.ToolStripMenuItem toolTitles;
        private System.Windows.Forms.ToolStripMenuItem toolIcons;
        private System.Windows.Forms.ToolStripMenuItem toolList;
        private System.Windows.Forms.ToolStripMenuItem toolDetail;
        private System.Windows.Forms.ComboBox cmbTemplateTypes;
        private Infragistics.Win.Misc.UltraLabel ultraLabel3;
        private Infragistics.Win.Misc.UltraLabel ultraLabel2;
        private Infragistics.Win.UltraWinEditors.UltraTextEditor txtFileName;
        private Infragistics.Win.Misc.UltraButton btnCancel;
        private Infragistics.Win.Misc.UltraButton btnOk;
        private System.Windows.Forms.ImageList imageList1;
        private ButtonListBar buttonListBar1;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripButton btnup;
        private System.Windows.Forms.ToolStripButton btnDel;
        private System.Windows.Forms.ToolStripButton btnNewFolder;
        private System.Windows.Forms.Panel panel4;




    }
}
