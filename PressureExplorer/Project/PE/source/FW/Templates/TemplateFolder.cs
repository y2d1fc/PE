using System;
using System.Collections.Generic;
using System.Collections;
using System.Text;
using RWeb6.FW.Persistence;

namespace RWeb6.FW.Templates
{
    [Serializable]
    public class TemplateFolder : BOBaseGuid
    {
        private TemplateFolder parentFolder;
        private IList subFolders; 
        private IList templates;
        private string name;
        private bool isInternalUse;
        private bool isPrivateFolder;
        private Guid user;
        private int sequenceNumber;

        public TemplateFolder()
        {
            doNotCloneFields = new string[] { "id" ,"parentFolder"};
            subFolders = new ArrayList();
            templates = new ArrayList();
        }

        #region properties

        public TemplateFolder ParentFolder
        {
            get { return parentFolder; }
            set { parentFolder = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public bool IsInternalUse
        {
            get { return isInternalUse; }
            set { isInternalUse = value; }
        }

        public bool IsPrivateFolder
        {
            get { return isPrivateFolder; }
            set { isPrivateFolder = value; }
        }

        public Guid User
        {
            get { return user; }
            set { user = value; }
        }

        public int SequenceNumber
        {
            get { return sequenceNumber; }
            set { sequenceNumber = value; }
        }

        public IList SubFolders
        {
            get { return subFolders; }
            set { subFolders = value; }
        }


        public IList Templates
        {
            get { return templates; }
            set { templates = value; }
        }

        #endregion

        public override string ToString()
        {
            return this.Name;
        }

        public override object Clone()
        {
            TemplateFolder clonedFolder=(TemplateFolder) base.Clone();

            foreach (Template t in clonedFolder.Templates)
                t.TemplateFolder = clonedFolder;

            foreach (TemplateFolder subfolder in clonedFolder.SubFolders)
                subfolder.ParentFolder = clonedFolder;

            return clonedFolder;
        }
    }
}
