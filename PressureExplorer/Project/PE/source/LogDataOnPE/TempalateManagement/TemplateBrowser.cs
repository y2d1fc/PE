using System;
using System.ComponentModel;
using System.Windows.Forms;
using RWeb6.FW.Templates;
using Infragistics.Win.UltraWinListView;
using RWeb6.FW.Persistence;


namespace RWeb6.UI.Windows.Templates
{
    public partial class TemplateBrowser : UserControl, INotifyPropertyChanged
    {
        private TemplateFolder currentFolder;
        // press f2 to enter edit mode
        public const Keys EDIT_MODE_KEY = Keys.F2;
        private bool itemJustSelected = false;
        internal const char CLIPBOARD_DATA_DELIMITER = '|';
        private string templateRecordTypeFilter;
        private TemplateFacade facade = new TemplateFacade();
        private string _sessionKey = TemplateSelector.SessionKey;

        public string SessionKey
        {
            get { return _sessionKey; }
        }

        #region Contructor

        public TemplateBrowser()
        {
            InitializeComponent();
            listViewTemplate.ItemDoubleClick += new ItemDoubleClickEventHandler(listViewTemplate_ItemDoubleClick);
            listViewTemplate.ItemSelectionChanged += new ItemSelectionChangedEventHandler(listViewTemplate_ItemSelectionChanged);
        }

        #endregion

        #region events

        public event VirtualFileSystemChangedEventHandler VirtualFileSystemChanged;
        protected virtual void OnVirtualFileSystemChanged(VirtualFileSystemEventArgument eventArgs)
        {
            if (eventArgs.ChangedType == VirtualFileSystemChangedType.Created ||
                eventArgs.ChangedType == VirtualFileSystemChangedType.Deleted ||
                eventArgs.ChangedType == VirtualFileSystemChangedType.Moved)
                Reload();

            if (VirtualFileSystemChanged != null)
                VirtualFileSystemChanged(this, eventArgs);
        }

        #region INotifyPropertyChanged Members

        protected virtual void OnPropertyChange(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

        #endregion

        #region public methods

        public bool DeleteSelectedObject()
        {
            if (this.SelectedObject == null)
                return false;
            else if (this.SelectedObject is Template)
                return DeleteTemplate(this.SelectedObject as Template);
            else if (this.SelectedObject is TemplateFolder)
                return DeleteFolder(this.SelectedObject as TemplateFolder);
            else
                return false;
        }

        public void RenameSelectedObject()
        {
            UltraListViewItem selectedItem = GetFirstSelectedItem();
            if (selectedItem != null && !selectedItem.IsInEditMode)
                selectedItem.BeginEdit();
        }

        public void CopyOrCutSelectedObject(bool cut)
        {
            if (SelectedObject == null)
                return;

            string objectType = null;
            string id = null;
            string action = cut ? "cut" : "copy";
            if (SelectedObject is TemplateFolder)
            {
                id = ((TemplateFolder)SelectedObject).ID.ToString();
                objectType = "folder";
            }
            else if (SelectedObject is Template)
            {
                id = ((Template)SelectedObject).ID.ToString();
                objectType = "template";
            }

            string clipboardData = string.Format("{0}|{1}|{2}", action, objectType, id);
            Clipboard.SetData(DataFormats.StringFormat, clipboardData);
        }

        public void PasteToCurrentFolder()
        {
            string[] clipboardData = Clipboard.GetData(DataFormats.StringFormat).ToString().Split('|');
            bool cut = clipboardData[0] == "cut";
            bool success = false;

            if (clipboardData[1] == "template")
            {
                Template t = TemplateFacade.GetTemplate(SessionKey,new Guid(clipboardData[2]));
                if (t == null) return;

                if (cut)
                {
                    TemplateFolder oldParent = t.TemplateFolder;
                    oldParent.Templates.Remove(t);
                    t.TemplateFolder = CurrentFolder;
                    CurrentFolder.Templates.Add(t);

                    TemplateFacade.Save(SessionKey,oldParent);
                    TemplateFacade.Save(SessionKey,CurrentFolder);
                }
                else
                {
                    Template templateCloned = (Template)t.Clone();
                    success = AddTemplate(templateCloned);
                }
            }
            else if (clipboardData[1] == "folder")
            {
                TemplateFolder folder = TemplateFacade.GetFolder(SessionKey,new Guid(clipboardData[2]));
                if (folder == null) return;

                if (cut)
                {
                    TemplateFolder oldParent = folder.ParentFolder;
                    oldParent.SubFolders.Remove(folder);
                    folder.ParentFolder = CurrentFolder;
                    CurrentFolder.SubFolders.Add(folder);

                    TemplateFacade.Save(SessionKey,oldParent);
                    TemplateFacade.Save(SessionKey,CurrentFolder);
                }
                else
                {
                    TemplateFolder folderCloned = (TemplateFolder)folder.Clone();
                    AddTemplateFolder(folderCloned);
                }

            }
        }

        #endregion

        #region properties
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public TemplateFolder CurrentFolder
        {
            get { return currentFolder; }
            set
            {
                currentFolder = value;
                Reload();
                OnPropertyChange("CurrentFolder");
            }
        }

        private object selectedObject;
        public object SelectedObject
        {
            get
            {
                if (listViewTemplate.SelectedItems.Count > 0)
                    return listViewTemplate.SelectedItems[0].Tag;
                else
                    return null;
            }
            set
            {
                foreach (UltraListViewItem item in listViewTemplate.Items)
                {
                    if (item.Tag == value)
                    {
                        listViewTemplate.SelectedItems.Clear();
                        listViewTemplate.SelectedItems.Add(item);
                        break;
                    }
                }
            }
        }

        [DefaultValue(UltraListViewStyle.Icons)]
        public UltraListViewStyle View
        {
            get { return listViewTemplate.View; }
            set { listViewTemplate.View = value; }
        }

        public string TemplateRecordTypeFilter
        {
            get { return templateRecordTypeFilter; }
            set { templateRecordTypeFilter = value; }
        }

        #endregion

        #region populate listview

        private void listViewTemplate_ItemSelectionChanged(object sender, ItemSelectionChangedEventArgs e)
        {
            //toggle just selected flag
            itemJustSelected = !itemJustSelected;

            if (e.SelectedItems.Count > 0)
            {
                selectedObject = e.SelectedItems[0].Tag;
                OnPropertyChange("SelectedObject");
            }
            else if (selectedObject != null)
            {
                selectedObject = null;
                OnPropertyChange("SelectedObject");
            }
        }

        private void listViewTemplate_ItemDoubleClick(object sender, ItemDoubleClickEventArgs e)
        {
            // open the selected folder
            if (e.Item.Tag is TemplateFolder)
                CurrentFolder = (TemplateFolder)e.Item.Tag;
        }

        public virtual void Reload()
        {
            endEdit();

            listViewTemplate.Items.Clear();

            // template folder
            foreach (TemplateFolder folder in currentFolder.SubFolders)
            {

                UltraListViewItem folderItem = new UltraListViewItem(folder.ID.ToString(), buidSubItem());
                folderItem.Value = folder.Name;
                folderItem.Tag = folder;
                folderItem.Appearance.Image = Properties.Resources.folder.ToBitmap();

                //TODO: tooltips
                listViewTemplate.Items.Add(folderItem);

                //subitems
                folderItem.SubItems["Type"].Value = "Folder";
                folderItem.SubItems["ExportType"].Value = string.Empty;
                folderItem.SubItems["Modified"].Value = string.Empty;
                folderItem.SubItems["Created"].Value = string.Empty;
                // TODO, how to know if the folder is readonly??
                folderItem.SubItems["Read Only"].Value = "NO";
                folderItem.SubItems["Description"].Value = string.Empty;
            }

            // templates
            foreach (Template template in currentFolder.Templates)
            {
                UltraListViewItem templateItem = new UltraListViewItem(template.Name, buidSubItem());
                templateItem.Value = template.Name;
                templateItem.Tag = template;
                templateItem.Appearance.Image = Properties.Resources.log.ToBitmap();

                //TODO: tooltips
                listViewTemplate.Items.Add(templateItem);

                //subitems
                templateItem.SubItems["Type"].Value = template.BaseType;
                templateItem.SubItems["ExportType"].Value = template.ExportFormat;
                templateItem.SubItems["Modified"].Value = template.ModifiedDate;
                templateItem.SubItems["Created"].Value = string.Empty;
                templateItem.SubItems["Read Only"].Value = "NO";
                templateItem.SubItems["Description"].Value = template.Description;

                // gray out the filtered templates 
                if (!string.IsNullOrEmpty(this.TemplateRecordTypeFilter) &&
                    template.RecordeType != TemplateRecordTypeFilter)
                    templateItem.Enabled = false;
                else
                    templateItem.Enabled = true;
            }
        }

        private UltraListViewSubItem[] buidSubItem()
        {
            //UltraListViewSubItem userSub = new UltraListViewSubItem();
            //userSub.Column = listViewTemplate.SubItemColumns["
            UltraListViewSubItem templateType = new UltraListViewSubItem();
            UltraListViewSubItem createdDate = new UltraListViewSubItem();
            UltraListViewSubItem exportType = new UltraListViewSubItem();
            UltraListViewSubItem modifiedDate = new UltraListViewSubItem();
            UltraListViewSubItem isReadOnly = new UltraListViewSubItem();
            UltraListViewSubItem description = new UltraListViewSubItem();

            return new UltraListViewSubItem[] { templateType, exportType, modifiedDate, createdDate, isReadOnly, description };
        }


        #endregion

        #region editing

        private void listViewTemplate_ItemEnteredEditMode(object sender, ItemEnteredEditModeEventArgs e)
        {

        }

        private void listViewTemplate_ItemExitingEditMode(object sender, ItemExitingEditModeEventArgs e)
        {
            e.ApplyChanges = true;
            try
            {
                string oldPath = null;
                string newPath = null;

                if (e.Item.Tag is Template)
                {
                    Template t = (Template)e.Item.Tag;
                    oldPath = TemplateFacade.BuildPath(t);

                    t.Name = e.Editor.Value.ToString();
                    TemplateFacade.Save(SessionKey,t);

                    newPath = TemplateFacade.BuildPath(t);
                }
                else if (e.Item.Tag is TemplateFolder)
                {
                    TemplateFolder tf = (TemplateFolder)e.Item.Tag;
                    oldPath = TemplateFacade.BuildPath(tf);

                    tf.Name = e.Editor.Value.ToString();
                    TemplateFacade.Save(SessionKey,tf);
                    newPath = TemplateFacade.BuildPath(tf);
                }

                e.Cancel = false;

                // fire event
                VirtualFileSystemEventArgument eventArgs = new VirtualFileSystemEventArgument(VirtualFileSystemChangedType.Renamed);
                eventArgs.OldPath = oldPath;
                eventArgs.NewPath = newPath;
                OnVirtualFileSystemChanged(eventArgs);
            }
            catch (PersistenceException)
            {
                e.Cancel = true;
                e.Item.EndEdit(true);

                MessageBox.Show(this,
                    "Edit failed, probably an item with the name you specified already exists!", "edit failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void listViewTemplate_KeyDown(object sender, KeyEventArgs e)
        {
            // exit if nothing selected
            if (listViewTemplate.SelectedItems.Count == 0)
                return;

            UltraListViewItem selectedItem = listViewTemplate.SelectedItems[0];
            if (e.KeyCode == EDIT_MODE_KEY && selectedItem != null)
            {
                // bool flag=  selectedItem.BeginEdit();

            }
        }

        private void listViewTemplate_MouseClick(object sender, MouseEventArgs e)
        {
            if (!itemJustSelected && e.Button == MouseButtons.Left)
            {
                UltraListViewItem selectedItem = GetFirstSelectedItem();
                if (selectedItem != null)
                {
                    UltraListViewItemTextAreaUIElementBase textUIElement = GetTextUIElement(selectedItem);

                    // enter edit mode if the use click the textUIElement of the selected item
                    if (textUIElement != null && textUIElement.Rect.Contains(e.Location))
                        RenameSelectedObject();
                    else if (selectedItem.IsInEditMode) // exit edit mode if the use click area outside the text region
                        selectedItem.EndEdit(false);
                }
            }

            itemJustSelected = false;

        }


        private void endEdit()
        {
            UltraListViewItem item = GetFirstSelectedItem();
            if (item != null && item.IsInEditMode)
                item.EndEdit(true);
        }
        #endregion

        #region utilities

        /// <summary>
        /// get the UI element for the text in the ListViewItem
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        protected UltraListViewItemTextAreaUIElementBase GetTextUIElement(UltraListViewItem item)
        {
            return getTextUIElement(item.UIElement);
        }

        /// <summary>
        /// try to find the text UI element recursively
        /// </summary>
        /// <param name="topUIElement"></param>
        /// <returns></returns>
        private UltraListViewItemTextAreaUIElementBase getTextUIElement(Infragistics.Win.UIElement topUIElement)
        {
            if (topUIElement is UltraListViewItemTextAreaUIElementBase)
                return (UltraListViewItemTextAreaUIElementBase)topUIElement;

            UltraListViewItemTextAreaUIElementBase textUIElement = null;
            foreach (Infragistics.Win.UIElement childElement in topUIElement.ChildElements)
            {
                textUIElement = getTextUIElement(childElement);
                if (textUIElement != null)
                    return textUIElement;
            }

            return null;
        }

        protected UltraListViewItem GetFirstSelectedItem()
        {
            if (listViewTemplate.SelectedItems.Count == 0)
                return null;
            else
                return listViewTemplate.SelectedItems[0];
        }


        #region about delete template, templatefolders

        protected bool DeleteFolder(TemplateFolder tf)
        {
            return DeleteFolder(tf, true);
        }

        protected virtual bool DeleteFolder(TemplateFolder tf, bool prompt)
        {
            DialogResult result = DialogResult.Yes;
            if (prompt)
            {
                result = MessageBox.Show(this, string.Format("Are you sure you want to delete template folder \"{0}\" ?",
                    tf.Name), "Conform Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);
            }
            if (result == DialogResult.No)
                return false;

            try
            {
                string oldPath = TemplateFacade.BuildPath(tf);
                facade.Delete(SessionKey,tf);
                
                //fire event
                VirtualFileSystemEventArgument e =
                    new VirtualFileSystemEventArgument(VirtualFileSystemChangedType.Deleted);

                e.OldPath = oldPath;
                OnVirtualFileSystemChanged(e);
                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(this.FindForm(), string.Format("failed to delete folder {0}! \n{1}", tf.Name, ex.Message), "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        protected bool DeleteTemplate(Template t)
        {
            return DeleteTemplate(t, true);
        }

        protected virtual bool DeleteTemplate(Template t, bool prompt)
        {

            if (prompt)
            {
                DialogResult result = MessageBox.Show(this, string.Format("Are you sure you want to delete template \"{0}\" ?", t.Name),
                    "Conform Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

                if (result == DialogResult.No)
                    return false;
            }


            try
            {
                string oldPath = TemplateFacade.BuildPath(t);
                facade.Delete(SessionKey,t);
                VirtualFileSystemEventArgument e = new VirtualFileSystemEventArgument(VirtualFileSystemChangedType.Deleted);
                e.OldPath = oldPath;
                OnVirtualFileSystemChanged(e);
                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(this.FindForm(), string.Format("failed to delete template {0}! \n{1}", t.Name, ex.Message), "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        internal bool AddTemplate(Template t)
        {
            bool sucess;
            try
            {
                foreach (Template template in CurrentFolder.Templates)
                {
                    if (template.Name == t.Name)
                    {
                        string newTemplateName = getDuplicatedObjectName(t.Name);
                        string prompt = "A template with the same name you specified already exist, the new template will be renamed to \"" + newTemplateName + "\". ";
                        MessageBox.Show(null, prompt, "New Template Renamed", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        t.Name = newTemplateName;
                    }
                }

                t.TemplateFolder = CurrentFolder;
                CurrentFolder.Templates.Add(t);
                TemplateFacade.Save(SessionKey,t);
                //TemplateFacade.Save(CurrentFolder);

                VirtualFileSystemEventArgument e = new VirtualFileSystemEventArgument(VirtualFileSystemChangedType.Created);
                e.NewPath = TemplateFacade.BuildPath(t);
                OnVirtualFileSystemChanged(e);

                sucess = true;
            }
            catch (Exception ex)
            {
                //TODO: messagebox??
                MessageBox.Show(string.Format("unable to save new template:\n{0}", ex.Message));
                sucess = false;
            }

            return sucess;
        }

        protected string getDuplicatedObjectName(string name)
        {
            return string.Format("(new) {0}",name);
        }

        public bool AddNewTemplateFolder()
        {
           return AddNewTemplateFolder("New Folder");
        }
        public bool AddNewTemplateFolder(string folderName)
        {

            TemplateFolder newTf = new TemplateFolder();
            newTf.Name = "New Folder";
            newTf.IsInternalUse = false;
            bool success = AddTemplateFolder(newTf);
            if (success)
            {
                this.SelectedObject = newTf;
            }
            else
            {
                MessageBox.Show("Folder can not be created, subfolder has a maximum level of 4",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            RenameSelectedObject();

            return success;

        }

        public bool AddTemplateFolder(TemplateFolder tf)
        {
            // indent level in VirtualAddressDropDown is max 4
            if (getFolderLevel(this.CurrentFolder, 1) < 5)
            {
                foreach (TemplateFolder templateFolder in CurrentFolder.SubFolders)
                {
                    if (templateFolder.Name == tf.Name)
                    {
                        string newTemplateFolderName = getDuplicatedObjectName(tf.Name);
                        string prompt = "A folder with the same name you specified already exist, the new folder will be renamed to \"" + newTemplateFolderName + "\". ";
                        MessageBox.Show(null, prompt, "New Template Renamed",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        tf.Name = newTemplateFolderName;
                    }
                }

                tf.ParentFolder = CurrentFolder;
                CurrentFolder.SubFolders.Add(tf);

                TemplateFacade.Save(SessionKey, tf);

                VirtualFileSystemEventArgument e = new VirtualFileSystemEventArgument(VirtualFileSystemChangedType.Created);
                e.NewPath = TemplateFacade.BuildPath(tf);
                OnVirtualFileSystemChanged(e);


                return true;
            }
            return false;
        }


        // get folder depth level
        private int getFolderLevel(TemplateFolder currentFolder, int level)
        {
            if (currentFolder == null)
            {
                return level;
            }

            TemplateFolder folder = currentFolder;
            while (folder.ParentFolder != null)
            {
                folder = folder.ParentFolder;
                level++;
            }
            return level;
        }

        #endregion


        #endregion

        #region Evenhandlers for context menu items

        private void Copy_Click(object sender, EventArgs e)
        {
            CopyOrCutSelectedObject(false);
        }

        private void Paste_Click(object sender, EventArgs e)
        {
            PasteToCurrentFolder();
        }

        private void NewFolder_Click(object sender, EventArgs e)
        {
            AddNewTemplateFolder("New Folder");
        }

        private void Rename_Click(object sender, EventArgs e)
        {
            RenameSelectedObject();
        }

        private void Cut_Click(object sender, EventArgs e)
        {
            CopyOrCutSelectedObject(true);
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            DeleteSelectedObject();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

            // set controll visibility
            UltraListViewItem item = GetFirstSelectedItem();
            if (item == null)
            {
                contextMenuStrip1.Items["Cut"].Visible = false;
                contextMenuStrip1.Items["Copy"].Visible = false;
                contextMenuStrip1.Items["Delete"].Visible = false;
                contextMenuStrip1.Items["Rename"].Visible = false;
            }
            else
            {
                contextMenuStrip1.Items["Cut"].Visible = true;
                contextMenuStrip1.Items["Copy"].Visible = true;
                contextMenuStrip1.Items["Delete"].Visible = true;
                contextMenuStrip1.Items["Rename"].Visible = true;
            }

            contextMenuStrip1.Items["Paste"].Visible = false;
            string clipboardData = Clipboard.GetData(DataFormats.StringFormat) as string;
            if (clipboardData != null)
            {
                string[] clipboardDataSplitted = clipboardData.Split('|');

                if (clipboardDataSplitted.Length == 3 &&
                    (clipboardDataSplitted[0] == "copy" || clipboardDataSplitted[0] == "cut") &&
                   (clipboardDataSplitted[1] == "template" || clipboardDataSplitted[1] == "folder"))
                {
                    contextMenuStrip1.Items["Paste"].Visible = true;
                }
            }

        }

        #endregion

    }
}
