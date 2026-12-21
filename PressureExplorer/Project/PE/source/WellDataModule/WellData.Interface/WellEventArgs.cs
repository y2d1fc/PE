using System;

namespace RWeb.WellData.Interface
{
    public class WellEventArgs : EventArgs
    {
        #region Private Fields

        private Guid sideTrackID;
        private Guid wellID;
        private Guid projectID;

        #endregion

        #region Accessors

        public Guid SideTrackID
        {
            get { return sideTrackID; }
            set { sideTrackID = value; }
        }

        public Guid WellID
        {
            get { return wellID; }
            set { wellID = value; }
        }

        public Guid ProjectID
        {
            get { return projectID; }
            set { projectID = value; }
        }

        #endregion
    }
}
