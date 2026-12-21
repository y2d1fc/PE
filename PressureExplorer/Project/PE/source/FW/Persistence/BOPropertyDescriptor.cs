using System;
using System.ComponentModel;
using System.Reflection;

namespace RWeb6.FW.Persistence
{
    /// <summary>
    /// Represents an implementation of PropertyDescriptor for R-WEB business objects.
    /// </summary>
    public class BOPropertyDescriptor : PropertyDescriptor
    {
        #region Variables

        private readonly PropertyInfo propertyInfo;
        private readonly object obj;
        private readonly string displayName;
        private readonly string category;
        private readonly string description;

        #endregion

        #region Constructors

        public BOPropertyDescriptor(object obj, PropertyInfo pi)
            : base(pi.Name, null)
        {
            this.obj = obj;
            propertyInfo = pi;
        }

        public BOPropertyDescriptor(object obj, PropertyInfo pi, string displayName)
            : this(obj, pi)
        {
            this.displayName = displayName;
        }

        public BOPropertyDescriptor(object obj, PropertyInfo pi, string displayName, string category)
            : this(obj, pi, displayName)
        {
            this.category = category;
        }

        public BOPropertyDescriptor(object obj, PropertyInfo pi, string displayName, string category, string description)
            : this(obj, pi, displayName,category)
        {
            this.description = description;
        }

        #endregion

        #region Overidden members

        public override Type ComponentType
        {
            get { return obj.GetType(); }
        }

        public override bool IsReadOnly
        {
            get { return !propertyInfo.CanWrite; }
        }

        public override Type PropertyType
        {
            get { return propertyInfo.PropertyType; }
        }

        public override bool CanResetValue(object component)
        {
            return false;
        }

        public override object GetValue(object component)
        {
            return propertyInfo.GetValue(obj, null);
        }

        public override void ResetValue(object component)
        {
            // Do nothing, we can't reset
        }

        public override void SetValue(object component, object value)
        {
            propertyInfo.SetValue(obj, value, null);
        }

        public override bool ShouldSerializeValue(object component)
        {
            return true;
        }

        public override string DisplayName
        {
            get
            {
                return displayName ?? propertyInfo.Name;
            }
        }

        public override string Category
        {
            get
            {
                return category ?? string.Empty;
            }
        }

        public override string Description
        {
            get
            {
                return (description ?? base.Description);
            }
        }

        #endregion
    }
}
