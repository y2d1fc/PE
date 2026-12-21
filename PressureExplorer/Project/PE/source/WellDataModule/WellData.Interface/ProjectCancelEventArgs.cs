using System;
using System.ComponentModel;

namespace RWeb.WellData.Interface
{
    public class ProjectCancelEventArgs : CancelEventArgs
    {
        private readonly Guid projectID;

        public ProjectCancelEventArgs(IProject project)
        {
            this.projectID = (project == null ? Guid.Empty : project.ID);
        }

        public Guid ProjectID
        {
            get { return projectID; }
        }
    }
}
