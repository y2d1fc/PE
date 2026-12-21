using System;
using RWeb6.FW.Persistence;

namespace RWeb6.FW.Administration
{
    public class DataSource : BOBaseGuid
    {
        #region Fields
        private string name;
        private string comments;
        #endregion

        #region Properties
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
            }
        }

        public string Comments
        {
            get
            {
                return comments;
            }
            set
            {
                comments = value;
            }
        }
        #endregion
    }
}
