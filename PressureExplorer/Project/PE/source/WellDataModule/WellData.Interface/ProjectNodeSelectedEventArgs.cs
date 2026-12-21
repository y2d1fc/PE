using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb.WellData.Interface
{
    public class ProjectNodeSelectedEventArgs : EventArgs 
    {
        private IProject project;

        public IProject Project
        {
            get { return project; }
            set { project = value; }
        }

        public ProjectNodeSelectedEventArgs()
        {

        }

        public ProjectNodeSelectedEventArgs(IProject project)
        {
            this.project = project;
        }
    }
}
