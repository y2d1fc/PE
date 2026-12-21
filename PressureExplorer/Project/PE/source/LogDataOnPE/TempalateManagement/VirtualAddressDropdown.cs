using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using RWeb6.FW.Templates;
using Infragistics.Win.UltraWinEditors;
using Infragistics.Win;
using ImageComboBox;
using RWeb6.FW.Persistence;

namespace RWeb6.UI.Windows.Templates
{
    public partial class VirtualAddressDropdown : UserControl
    {
        private int indent = 0;
        private string _sessionKey = TemplateSelector.SessionKey;

        public event EventHandler SelectedFolderChanged;

        public string SessionKey
        {
            get { return _sessionKey; }            
        }


        public VirtualAddressDropdown()
        {
            InitializeComponent();

        }

        public void RefreshItems()
        {
            imageComboBox1.Items.Clear();
            addItemTree(TemplateFacade.GetNewTemplatesFolder(SessionKey));
            addItemTree(TemplateFacade.GetUserTemplatesFoler(SessionKey));
            addItemTree(TemplateFacade.GetSharedTemplatesFolder(SessionKey));

        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedPath
        {
            get
            {
                if (SelectedFolder != null)
                    return TemplateFacade.BuildPath(SelectedFolder);
                else
                    return null;
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TemplateFolder SelectedFolder
        {
            get { return ((ImageComboBoxItem)this.imageComboBox1.SelectedItem).Item as TemplateFolder; }
            set
            {
                foreach (ImageComboBoxItem item in imageComboBox1.Items)
                {
                    if (item.Item as TemplateFolder == value)
                    {
                        imageComboBox1.SelectedItem  = item;
                        break;
                    }
                }
            }
        }


        private void addItemTree(TemplateFolder folder)
        {
            ImageComboBoxItem item = new ImageComboBoxItem(0, folder.Name, indent);
            //item.ImageIndex = 0;
            item.Item = folder;
            //item.Text = folder.Name;
            item.IndentLevel = indent;
            imageComboBox1.Items.Add(item);

            foreach (TemplateFolder tf in folder.SubFolders)
            {
                indent++;
                addItemTree(tf);
                indent--;
            }
        }
        protected override void OnLoad(EventArgs e)
        {
            if (!DesignMode)
            {
                RefreshItems();
            }
            base.OnLoad(e);

        }

        private void imageComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DesignMode)
                return;

            if (SelectedFolderChanged != null)
                SelectedFolderChanged(this, new EventArgs());
        }
    }
}
