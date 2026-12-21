using System;
using System.Collections.Generic;
using System.Text;
using RWeb6.FW.Units;
using RWeb6.FW.Persistence;
using System.ComponentModel;

namespace RWeb6.BO.LogData
{
    /// <summary>
    /// Represents a curve type (Drilling, Mudlog, Wireline, etc.).
    /// </summary>
    public class CurveType : BOBaseGuid
    {
        private string name;
        private string type;
        private UnitCategory unitType;
        private string description;

        [DisplayName("Description"), Browsable(true)]
        public string Description
        {
            get { return description; }
            set { description = value; }
        }
        [DisplayName("UnitType"), Browsable(true)]
        public UnitCategory UnitType
        {
            get { return unitType; }
            set { unitType = value; }
        }
        [DisplayName("Type"), Browsable(true)]
        public string Type
        {
            get { return type; }
            set { type = value; }
        }
        [DisplayName("Name"), Browsable(true)]
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
    }
}
