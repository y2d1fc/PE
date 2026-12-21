using System;

namespace RWeb.Infrastructure.Interface
{
    /// <summary>
    /// Represents common used unit system in measurement (ex: Metric, Imperial, etc.).
    /// </summary>
    /// <remarks>
    /// 9 Jan 06 : Originally created by DI
    /// 4 Jul 06 : Modified by DI
    /// </remarks>
    [Serializable]
    public class UnitSystem
    {
        #region Constants / Readonly fields

        public static readonly UnitSystem METRIC = new UnitSystem("Metric");
        public static readonly UnitSystem IMPERIAL = new UnitSystem("Imperial");
        public static readonly UnitSystem API = new UnitSystem("API");
        public static readonly UnitSystem CUSTOM = new UnitSystem("Custom");
        public static readonly UnitSystem INTERNAL = new UnitSystem("Internal");
        public static readonly UnitSystem[] UnitSystems = { METRIC, IMPERIAL, API, CUSTOM, INTERNAL }; // added by wahyu

        #endregion

        #region Private members

        private readonly string name;

        public string Name
        {
            get { return name; }            
        }

        public string ID
        {
            get { return string.Concat(name, "Units_Id"); }
        }

        #endregion

        #region Constructor

        private UnitSystem(string name)
        {
            this.name = name;
        }

        #endregion

        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                return false;
            }

            UnitSystem anotherObj = obj as UnitSystem; 
            if(anotherObj == null)
                return false;

            return anotherObj.Name == this.Name;
        }

        public override int GetHashCode()
        {
            return name.GetHashCode();
        }

        public override string ToString()
        {
            return name;
        }
    }
}