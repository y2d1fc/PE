using System;
using System.Collections;
using System.ComponentModel;

namespace RWeb6.BO.Geology
{
    /// <summary>
    /// Represents a converter for FormationTop class.
    /// </summary>
    public class FormationTopConverter : ExpandableObjectConverter
    {
        private static IList formations = new ArrayList();

        #region Constructor

        public FormationTopConverter()
        {
        }

        #endregion

        #region Overridden methods

        public override object ConvertFrom(ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value)
        {
            //if (typeof(QtyBase).IsAssignableFrom(context.PropertyDescriptor.PropertyType))
            //{
            //    QtyBase q = (QtyBase)context.PropertyDescriptor.GetValue(context.Instance);
            //    double val;
            //    if (double.TryParse(value.ToString(), out val))
            //    {
            //        q.SetValue(val);
            //    }
            //    return q;
            //}
            //return null;

            if (!typeof(FormationTop).IsAssignableFrom(context.PropertyDescriptor.PropertyType))
            {
                return null;
            }

            // Get instance of formation top
            FormationTop ft = (FormationTop)context.PropertyDescriptor.GetValue(context.Instance);

            return base.ConvertFrom(context, culture, value);
        }

        public override object ConvertTo(ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, Type destinationType)
        {
            return base.ConvertTo(context, culture, value, destinationType);
        }

        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
        {
            return true;
        }

        public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
        {
            return base.GetProperties(context, value, attributes);
        }

        /// <summary>
        /// Return a collection of FormationTop for lookup.
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
        {

            return base.GetStandardValues(context);
        }

        public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
        {
            return false;
        }

        #endregion

        #region Utility

        private static FormationTop getFormationTop(string formationTopName)
        {
            foreach (FormationTop ft in formations)
            {                
                // How to check??
            }
            return null;
        }

        #endregion
    }
}
