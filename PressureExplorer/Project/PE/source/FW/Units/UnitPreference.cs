using System;
using RWeb.Infrastructure.Interface;
using RWeb6.FW.Persistence;

namespace RWeb6.FW.Units
{
    /// <summary>
    /// Represents unit preference uses by a numeric attribute.
    /// </summary>
    [Serializable]
    public class UnitPreference : BOBase
    {
        #region Private members


        private string tableName;
        private string fieldName;
        private Unit internalUnit;
        private Unit metricUnit;
        private Unit imperialUnit;
        private Unit apiUnit;
        private Unit customUnit;
        private UnitCategory unitCategory;
        //private int unitCategoryID;
        private bool hasNoUnits;

        #endregion

        #region Accessors

        public string TableName
        {
            get { return tableName; }
            set { tableName = value; }
        }

        public string FieldName
        {
            get { return fieldName; }
            set { fieldName = value; }
        }

        public Unit InternalUnit
        {
            get { return internalUnit; }
            set { internalUnit = value; }
        }

        public Unit MetricUnit
        {
            get { return metricUnit; }
            set { metricUnit = value; }
        }

        public Unit ImperialUnit
        {
            get { return imperialUnit; }
            set { imperialUnit = value; }
        }

        public Unit ApiUnit
        {
            get { return apiUnit; }
            set { apiUnit = value; }
        }

        public Unit CustomUnit
        {
            get { return customUnit; }
            set { customUnit = value; }
        }

        public UnitCategory UnitCategory
        {
            get
            {
                /*
                using (ISession session = SessionManager.GetInstance().CreateNewSession())
                {
                    if (unitCategory == null)
                        unitCategory = UnitFactory.GetUnitCategoryByID(session, unitCategoryID);
                    return unitCategory;
                }*/
                return unitCategory;
            }
            set { unitCategory = value; }
        }

        /*public int UnitCategoryID
        {
            get { return unitCategoryID; }
            set { unitCategoryID = value; }
        }*/

        public bool HasNoUnits
        {
            get { return hasNoUnits; }
            set { hasNoUnits = value; }
        }

        #endregion

        #region Public Methods

        public override bool Equals(Object obj)
        {
            if (this == obj)
            {
                return true;
            }
            if (obj == null)
            {
                return false;
            }
            if (obj.GetType() != typeof(UnitPreference))
            {
                return false;
            }
            UnitPreference unitPreference = (UnitPreference)obj;
            if (!tableName.Equals(unitPreference.TableName))
            {
                return false;
            }
            if (!fieldName.Equals(unitPreference.FieldName))
            {
                return false;
            }
            return true;
        }

        public override int GetHashCode()
        {
            string tableFieldName = string.Concat(tableName, fieldName);
            return tableFieldName.GetHashCode();
        }

        /// <summary>
        /// Returns the correct Unit for a UnitSystem.
        /// </summary>
        /// <param name="unitSystem"></param>
        /// <returns></returns>
        public Unit GetUnit(UnitSystem unitSystem)
        {
            if (unitSystem.Name == UnitSystem.IMPERIAL.Name)
            {
                return imperialUnit;
            }
            else if (unitSystem.Name == UnitSystem.METRIC.Name)
            {
                return metricUnit;
            }
            else if (unitSystem.Name == UnitSystem.API.Name)
            {
                return apiUnit;
            }
            else if (unitSystem.Name == UnitSystem.CUSTOM.Name)
            {
                return customUnit;
            }
            else if (unitSystem.Name == UnitSystem.INTERNAL.Name)
            {
                return internalUnit;
            }
            else
            {
                throw new UnitNotFoundException();
            }

        }

        /// <summary>
        /// Set default Unit for corresponding Unit System
        /// </summary>
        /// <param name="unitSystem"></param>
        /// <param name="unit"></param>
        public void SetUnit(Unit unit, UnitSystem unitSystem)
        {
            if (unitSystem == UnitSystem.IMPERIAL)
            {
                imperialUnit = unit;
            }
            else if (unitSystem == UnitSystem.METRIC)
            {
                metricUnit = unit;
            }
            else if (unitSystem == UnitSystem.API)
            {
                apiUnit = unit;
            }
            else if (unitSystem == UnitSystem.CUSTOM)
            {
                customUnit = unit;
            }
            else if (unitSystem == UnitSystem.INTERNAL)
            {
                internalUnit = unit;
            }
            else
            {
                throw new UnitNotFoundException();
            }
        }

        #endregion
    }
}
