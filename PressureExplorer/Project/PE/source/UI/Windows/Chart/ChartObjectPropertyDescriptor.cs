using System;
using System.ComponentModel;
using System.Reflection;

namespace RWeb6.UI.Windows.Chart
{
    public class ChartObjectPropertyDescriptor : PropertyDescriptor
    {
        #region Variables

        private PropertyInfo propertyInfo;
        private object obj;
        private string displayName;
        private string category;
        private string description;

        #endregion

        #region Constructors
        TypeConverter converter;

        public ChartObjectPropertyDescriptor(object obj, PropertyInfo pi)
            : base(pi.Name, null)
        {
            this.obj = obj;
            this.propertyInfo = pi;

            if (typeof(INotifyPropertyChanged).IsAssignableFrom(obj.GetType()))
            {
                INotifyPropertyChanged objNotifyPropertyChanged = (INotifyPropertyChanged)obj;
                objNotifyPropertyChanged.PropertyChanged += propertyVal_PropertyChanged;
            }

        }

        public ChartObjectPropertyDescriptor(object obj, PropertyInfo pi, string displayName, string category, Attribute[] attrs)
            : base(pi.Name, attrs)
        {
            this.obj = obj;
            this.propertyInfo = pi;
            this.displayName = displayName;
            this.category = category;

            if (typeof(INotifyPropertyChanged).IsAssignableFrom(obj.GetType()))
            {
                INotifyPropertyChanged objNotifyPropertyChanged = (INotifyPropertyChanged)obj;
                objNotifyPropertyChanged.PropertyChanged += propertyVal_PropertyChanged;
            }
        }

        public ChartObjectPropertyDescriptor(object obj, PropertyInfo pi, string displayName)
            : this(obj, pi)
        {
            this.displayName = displayName;
        }

        public ChartObjectPropertyDescriptor(object obj, PropertyInfo pi, string displayName, string category)
            : this(obj, pi, displayName)
        {
            this.category = category;
        }

        public ChartObjectPropertyDescriptor(object obj, PropertyInfo pi, string displayName, string category, string description)
            : this(obj, pi, displayName, category)
        {
            this.description = description;
        }

        public ChartObjectPropertyDescriptor(object obj, PropertyInfo pi, string displayName, string category, TypeConverter converter)
            : this(obj, pi, displayName, category)
        {
            this.converter = converter;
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
                return displayName != null ? displayName : propertyInfo.Name;
            }
        }

        public override string Category
        {
            get
            {
                return category != null ? category : string.Empty;
            }
        }

        public override string Description
        {
            get
            {
                return (description != null ? description : base.Description);
            }
        }

        public override TypeConverter Converter
        {
            get
            {
                return converter;
            }
        }
        #endregion

        #region for databinding

        private void propertyVal_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            base.OnValueChanged(sender, e);
        }


        #endregion
    }
}
