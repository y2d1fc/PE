using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using RWeb6.FW.Templates;
using Infragistics.Win.UltraWinListView;

namespace RWeb6.UI.Windows.Templates
{
    [ToolboxItem(true)]
    public partial class TemplateSelector : UserControl
    {
        public EventHandler CurrentFolderChanged;
        private DialogMode dialogMode;
        private Template templateToSave;
        private string templateRecordTypeFilter;
        private TemplateFolder currentFolder;
        public static string SessionKey = Guid.NewGuid().ToString();
        public event VirtualFileSystemChangedEventHandler VirtualFileSystemChanged;
        public event EventHandler TemplateSelected;

        #region Constructor

        public TemplateSelector()
        {
            InitializeComponent();
            if (DesignMode)
                return;
                        
            ButtonListBarItem newTemplatesItem = new ButtonListBarItem("New Templates", 0);
            ButtonListBarItem myTemplatesItem = new ButtonListBarItem("My Templates", 1);
            ButtonListBarItem sharedTemplatesItem = new ButtonListBarItem("Shared Templates", 2);
            newTemplatesItem.Tag = TemplateFacade.GetNewTemplatesFolder(SessionKey);
            myTemplatesItem.Tag = TemplateFacade.GetUserTemplatesFoler(SessionKey);
            sharedTemplatesItem.Tag = TemplateFacade.GetSharedTemplatesFolder(SessionKey);

            // remove New Template button for CurveTemplates
            // make this New Template optional!
            //buttonListBar1.Items.Add(newTemplatesItem);
            buttonListBar1.Items.Add(myTemplatesItem);
            buttonListBar1.Items.Add(sharedTemplatesItem);

            templateBrowser1.PropertyChanged += new PropertyChangedEventHandler(templateBrowser1_PropertyChanged);
            templateBrowser1.VirtualFileSystemChanged += new VirtualFileSystemChangedEventHandler(templateBrowser1_VirtualFileSystemChanged);
            this.Load += new EventHandler(TemplateSelector_Load);


            // View of Template Browser 
            this.toolIcons.Tag = UltraListViewStyle.Icons;
            this.toolTitles.Tag = UltraListViewStyle.Tiles;
            this.toolThumbnail.Tag = UltraListViewStyle.Thumbnails;
            this.toolList.Tag = UltraListViewStyle.List;
            this.toolDetail.Tag = UltraListViewStyle.Details;

            this.toolIcons.Click += tool_Click;
            this.toolTitles.Click += tool_Click;
            this.toolThumbnail.Click += tool_Click;
            this.toolList.Click += tool_Click;
            this.toolDetail.Click += tool_Click;

            toolThumbnail.CheckState = CheckState.Checked;
            templateBrowser1.View = (UltraListViewStyle)toolThumbnail.Tag;

            
        }

        #endregion

        #region properties

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TemplateFolder CurrentFolder
        {
            get { return currentFolder; }
            set
            {
                updateCurrentFolder(true, value);
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Template CurrentTemplate
        {
            get { return templateBrowser1.SelectedObject as Template; }
        }

        public IButtonControl CancelButton
        {
            get { return this.btnCancel; }
        }

        public IButtonControl OKButton
        {
            get { return this.btnOk; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DialogMode DialogMode
        {
            get { return dialogMode; }
            set
            {
                dialogMode = value;

                if (dialogMode == DialogMode.OpenTemplate)
                {
                    btnOk.Text = "Open";
                }
                else if (dialogMode == DialogMode.SaveTemplate)
                {
                    btnOk.Text = "Save";
                }
            }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Template TemplateToSave
        {
            get { return templateToSave; }
            set
            {
                if (dialogMode != DialogMode.SaveTemplate)
                    throw new NotSupportedException("TemplateToSave property are available in SaveTemplate mode only");
                templateToSave = value;
            }
        }

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string TemplateRecordTypeFilter
        {
            get { return templateRecordTypeFilter; }
            set
            {
                templateRecordTypeFilter = value;
                templateBrowser1.TemplateRecordTypeFilter = value;

                // initialize template types combo box 
                if (templateRecordTypeFilter != null)
                    cmbTemplateTypes.DataSource = TemplateTypes.KnownTemplateTypes[value];

            }
        }

        #endregion

        #region Event handlers for CurrentFolder changed

        private void virtualAddressDropdown1_SelectedFolderChanged(object sender, EventArgs e)
        {

            if (virtualAddressDropdown1.SelectedFolder == null)
                return;

            updateTemplateBrowser(virtualAddressDropdown1.SelectedFolder);
            updateCurrentFolder(false, virtualAddressDropdown1.SelectedFolder);
            changeButtonListBarSelection(virtualAddressDropdown1.SelectedFolder);
        }

        private void changeButtonListBarSelection(TemplateFolder selectedFolder)
        {
            if (getRootFolderName(virtualAddressDropdown1.SelectedFolder) == "Shared Templates")
            {
                buttonListBar1.Items[1].Selected = true;
            }
            else
            {
                buttonListBar1.Items[0].Selected = true;
            }
            virtualAddressDropdown1.SelectedFolder = selectedFolder;
        }


        private string getRootFolderName(TemplateFolder folder)
        {
            if (folder == null)
            {
                return null;
            }

            TemplateFolder currentFolder = folder;
            while (currentFolder.ParentFolder != null)
            {
                currentFolder = currentFolder.ParentFolder;
            }
            return currentFolder.Name;
        }

        private void templateBrowser1_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "CurrentFolder")
            {
                updateVirtualAddressDropdown(templateBrowser1.CurrentFolder);
                updateCurrentFolder(false, templateBrowser1.CurrentFolder);
            }
            else if (e.PropertyName == "SelectedObject")
            {
                updateControlAvailability();
            }

        }

        private void updateTemplateBrowser(TemplateFolder folder)
        {
            templateBrowser1.PropertyChanged -= templateBrowser1_PropertyChanged;
            templateBrowser1.CurrentFolder = folder;
            templateBrowser1.PropertyChanged += templateBrowser1_PropertyChanged;
        }

        private void updateVirtualAddressDropdown(TemplateFolder folder)
        {
            virtualAddressDropdown1.SelectedFolderChanged -= virtualAddressDropdown1_SelectedFolderChanged;
            virtualAddressDropdown1.SelectedFolder = folder;
            virtualAddressDropdown1.SelectedFolderChanged += virtualAddressDropdown1_SelectedFolderChanged;
        }

        private void updateCurrentFolder(bool notifyContainee, TemplateFolder currentFolder)
        {
            if (notifyContainee)
            {
                templateBrowser1.CurrentFolder = currentFolder;
                virtualAddressDropdown1.SelectedFolder = currentFolder;
            }

            this.currentFolder = currentFolder;
            OnCurrentFolderChanged();
        }

        protected virtual void OnCurrentFolderChanged()
        {
            updateControlAvailability();

            if (CurrentFolderChanged != null)
                CurrentFolderChanged(this, new EventArgs());
        }

        private void updateControlAvailability()
        {
            if (currentFolder.ParentFolder == null)
                btnup.Enabled = false;
            else
                btnup.Enabled = true;

            if (templateBrowser1.SelectedObject == null)
                btnDel.Enabled = false;
            else
                btnDel.Enabled = true;

        }

        #endregion

        #region event handling


        private void TemplateSelector_Load(object sender, EventArgs e)
        {
            if (DesignMode)
                return;

            buttonListBar1.Items[0].Selected = true;
        }

        private void buttonListBar1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.Item != null)
                CurrentFolder = (TemplateFolder)e.Item.Tag;
        }


        private void tool_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menuItem = (ToolStripMenuItem)sender;
            foreach (ToolStripMenuItem c in toolStripDropDownButton1.DropDownItems)
                c.CheckState = CheckState.Unchecked;

            menuItem.CheckState = CheckState.Checked;
            templateBrowser1.View = (UltraListViewStyle)menuItem.Tag;
        }

        private void templateBrowser1_VirtualFileSystemChanged(object sender, VirtualFileSystemEventArgument e)
        {
            virtualAddressDropdown1.RefreshItems();
            this.OnVirtualFileSystemChanged(e);
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (dialogMode == DialogMode.OpenTemplate)
            {
                if (CurrentTemplate != null)
                {
                    Form f = FindForm();
                    f.DialogResult = DialogResult.OK;
                    OnTemplateSelected();
                }
                else if (templateBrowser1.SelectedObject is TemplateFolder)
                    this.CurrentFolder = templateBrowser1.SelectedObject as TemplateFolder;
            }
            else if (dialogMode == DialogMode.SaveTemplate)
            {
                if (string.IsNullOrEmpty(txtFileName.Text))
                {
                    MessageBox.Show("please input template file name!");
                    return;
                }

                TemplateToSave.Name = txtFileName.Text;
                bool sucess = templateBrowser1.AddTemplate(TemplateToSave);
                if (sucess)
                {
                    Form f = FindForm();
                    f.DialogResult = DialogResult.OK;

                    //TODO: is the form accessable after it is disposed??
                    FindForm().Close();
                }
            }
        }

        #endregion

        #region private utilities

        protected virtual void OnVirtualFileSystemChanged(VirtualFileSystemEventArgument e)
        {
            if (VirtualFileSystemChanged != null)
                VirtualFileSystemChanged(this, e);
        }

        protected virtual void OnTemplateSelected()
        {
            if (TemplateSelected != null)
                TemplateSelected(this, new EventArgs());
        }
        #endregion

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            templateBrowser1.AddNewTemplateFolder();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            templateBrowser1.DeleteSelectedObject();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {

            if (CurrentFolder.ParentFolder != null)
                CurrentFolder = CurrentFolder.ParentFolder;
        }

        //private void btnNewFolder_Click(object sender, EventArgs e)
        //{
        //    templateBrowser1.AddNewTemplateFolder();
        //}


        //private void btnUp_Click(object sender, EventArgs e)
        //{
        //    if (CurrentFolder.ParentFolder != null)
        //        CurrentFolder = CurrentFolder.ParentFolder;
        //}


        //private void btnDelete_Click(object sender, EventArgs e)
        //{
        //    templateBrowser1.DeleteSelectedObject();
        //}


    }

    #region Enum
    public enum DialogMode
    {
        SaveTemplate,
        OpenTemplate
    }
    #endregion

}
