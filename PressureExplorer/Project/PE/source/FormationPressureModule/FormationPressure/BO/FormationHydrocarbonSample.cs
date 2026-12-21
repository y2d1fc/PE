using System;
using System.Collections.Generic;
using System.Text;
using RWeb6.FW.Persistence;

namespace RWeb6.BO.FormationPressure
{
    class FormationHydrocarbonSample:BOBaseGuid
    {
        #region Private Members
        private FormationPressureSample formationPressureSample;
        #endregion

        #region Accessors
        public FormationPressureSample FormationPressureSample
        {
            get { return formationPressureSample; }
            set { formationPressureSample = value; }
        }
        #endregion
    }
}
