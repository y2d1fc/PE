using System;
using System.ComponentModel;

namespace RWeb.FormationPressure.Interface
{
    public class FormationPressureDataCancelEventArgs : CancelEventArgs
    {
        private readonly Guid _formationPressureDataID;

        public FormationPressureDataCancelEventArgs(IFormationPressureData formationPressureData)
        {
            this._formationPressureDataID = (formationPressureData == null ? Guid.Empty : formationPressureData.ID);
        }

        public FormationPressureDataCancelEventArgs(Guid formationPressureDataID)
        {
            this._formationPressureDataID = formationPressureDataID;
        }

        public Guid formationPressureDataID
        {
            get { return _formationPressureDataID; }
        }
    }
}
