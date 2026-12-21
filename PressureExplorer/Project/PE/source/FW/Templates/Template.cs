using System;
using System.Collections.Generic;
using System.Text;
using RWeb6.FW.Persistence;

namespace RWeb6.FW.Templates
{
    [Serializable]
    public class Template : BOBaseGuid
    {
        private string name;
        private TemplateFolder templateFolder;
        private bool isInternalUse;
        private string description;
        private bool isPrivateTemplate;
        private string recordeType;
        private Guid createdByUser;
        private Guid modifiedByUser;
        private DateTime createdDate;
        private DateTime modifiedDate;
        private string exportFormat;
        private string templateFile;
        private string baseType;



        #region properties

        public Template()
        {
            doNotCloneFields = new string[] { "templateFolder" };
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public TemplateFolder TemplateFolder
        {
            get { return templateFolder; }
            set { templateFolder = value; }
        }

        public bool IsInternalUse
        {
            get { return isInternalUse; }
            set { isInternalUse = value; }
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public bool IsPrivateTemplate
        {
            get { return isPrivateTemplate; }
            set { isPrivateTemplate = value; }
        }

        public string RecordeType
        {
            get { return recordeType; }
            set { recordeType = value; }
        }

        public Guid CreatedByUser
        {
            get { return createdByUser; }
            set { createdByUser = value; }
        }

        public Guid ModifiedByUser
        {
            get { return modifiedByUser; }
            set { modifiedByUser = value; }
        }

        public DateTime CreatedDate
        {
            get { return createdDate; }
            set { createdDate = value; }
        }

        public DateTime ModifiedDate
        {
            get { return modifiedDate; }
            set { modifiedDate = value; }
        }


        public string ExportFormat
        {
            get { return exportFormat; }
            set { exportFormat = value; }
        }

        public string TemplateFile
        {
            get { return templateFile; }
            set { templateFile = value; }
        }

        public string BaseType
        {
            get { return baseType; }
            set { baseType = value; }
        }

        public override int GetHashCode()
        {
            return ID.GetHashCode();
        }

        #endregion

    }
}
