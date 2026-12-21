using System;

namespace RWeb6.FW.Units
{
    /// <summary>
    /// marks that the unit preference of a particular class or property is configurable
    /// </summary>
    [AttributeUsage( AttributeTargets.Class | AttributeTargets.Property,Inherited=true,AllowMultiple=false)]
    public sealed class UnitPreferenceConfigurableAttribute : Attribute
    {
        private string displayName;
        private Type classType;
        private string propertyName;

        #region Constructor
        public UnitPreferenceConfigurableAttribute()
        {
        }

        /// <param name="classType">Type of the class to get the unit preference</param>
        /// <param name="propertyName">Name of the property to get the unit preference</param>
        public UnitPreferenceConfigurableAttribute(Type classType, string propertyName)
        {
            this.classType = classType;
            this.propertyName = propertyName;
        }
        #endregion

        #region Accessor
        /// <summary>
        /// Display Name of the Property
        /// </summary>
        public string DisplayName
        {
            get { return displayName; }
            set { displayName = value; }
        }

        /// <summary>
        ///Class Type
        /// </summary>
        public Type ClassType
        {
            get { return classType; }
        }

        /// <summary>
        /// Property Name
        /// </summary>
        public string PropertyName
        {
            get { return propertyName; }
        }
        #endregion
    }
}
