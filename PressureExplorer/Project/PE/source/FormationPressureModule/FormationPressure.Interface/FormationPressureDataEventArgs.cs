using System;

namespace RWeb.FormationPressure.Interface
{
    public class FormationPressureDataEventArgs : EventArgs
    {
        private readonly Guid _formationPressureDataID;

        public FormationPressureDataEventArgs(IFormationPressureData formationPressureData)
        {
            this._formationPressureDataID = (formationPressureData == null ? Guid.Empty : formationPressureData.ID);
        }

        public FormationPressureDataEventArgs(Guid formationPressureDataID)
        {
            this._formationPressureDataID = formationPressureDataID;
        }

        public Guid formationPressureDataID
        {
            get { return _formationPressureDataID; }
        }
    }
}
