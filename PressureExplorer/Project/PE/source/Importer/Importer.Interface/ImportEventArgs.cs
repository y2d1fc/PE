using System;
using RWeb.WellData.Interface;

namespace RWeb.Importer.Interface
{
    public class ImportEventArgs : EventArgs
    {
        private IWell well;
        private IProject project;
        private Type importDataType;

        public ImportEventArgs(Type importDataType, IWell well, IProject project)
        {
            this.importDataType = importDataType;
            this.well = well;
            this.project = project;
        }

        /// <summary>
        /// The default selected Well which the data will be imported to
        /// </summary>
        public IWell Well
        {
            get { return well; }
            set { well = value; }
        }

        /// <summary>
        /// The default selected project which the data will be imported to
        /// </summary>
        public IProject Project
        {
            get { return project; }
            set { project = value; }
        }

        public Type ImportDataType
        {
            get { return importDataType; }
            set { importDataType = value; }
        }
    }
}
