using System;
using RWeb.WellData.Interface;

namespace RWeb.Wireline.Interface
{
    public class WirelineRunImportEventArgs : EventArgs
    {
        private readonly Guid projectID;
        private readonly Guid wellID;

        public WirelineRunImportEventArgs(IProject project, IWell well)
        {
            this.projectID = (project == null ? Guid.Empty : project.ID);
            this.wellID = (well == null ? Guid.Empty : well.ID);
        }

        public Guid TargetProjectID
        {
            get { return projectID; }
        }

        public Guid TargetWellID
        {
            get { return wellID; }
        }
    }
}