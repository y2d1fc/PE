using System;
using System.Collections.Generic;
using System.Text;

using RWeb6.FW.Persistence;

namespace RWeb6.BO.Survey
{
    /// <summary>
    /// Represents a survey type.
    /// </summary>
    public class SurveyType : BOBaseGuid
    {
        #region Variables

        private string _name;
        private string _description;
        private bool? _isSinglePoint;

        //TODO: Implement Audit Trail
        //private Guid _createdById;
        //private Guid _modifiedById;
        //private DateTime? _dateCreated;
        //private DateTime? _dateModified;

        #endregion

        #region Constructor

        public SurveyType()
        {
            _name = String.Empty;
            _description = String.Empty;
            _isSinglePoint = new bool?();
        }

        #endregion

        #region Properties

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

        public bool? IsSinglePoint
        {
            get { return _isSinglePoint; }
            set { _isSinglePoint = value; }
        }

        #endregion
    }
}
