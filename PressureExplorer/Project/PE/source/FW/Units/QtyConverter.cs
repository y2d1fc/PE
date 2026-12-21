using System;
using System.ComponentModel;

namespace RWeb6.FW.Units
{
    /// <summary>
    /// Represents a converter for QtyBase.
    /// </summary>
    public class QtyConverter : TypeConverter
    {
        #region Constructor

        public QtyConverter()
        {
        }

        #endregion

        #region Overridden methods

        /// <summary>
        /// Convert from QtyBase to a double.
        /// </summary>
        /// <param name="context"></param>
        /// <param name="culture"></param>
        /// <param name="value"></param>
        /// <param name="destinationType"></param>
        /// <returns></returns>
        //TODO: has no ref?
        public override object ConvertTo(ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, Type destinationType)
        {            
            QtyBase q = value as QtyBase;
            if (q != null && destinationType.IsAssignableFrom(typeof(string)))
            {
                return Math.Round(q.GetValue().GetValueOrDefault(), 3).ToString();
            }
            
            return base.ConvertTo(context, culture, value, destinationType);
        }

        /// <summary>
        /// Convert from any type to QtyBase.
        /// </summary>
        /// <param name="context"></param>
        /// <param name="culture"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public override object ConvertFrom(ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value)
        {
            if (context == null)
            {
                return null;
            }

            if (typeof(QtyBase).IsAssignableFrom(context.PropertyDescriptor.PropertyType))
            {
                QtyBase q = (QtyBase) context.PropertyDescriptor.GetValue(context.Instance);
                double val;
                if(double.TryParse(value.ToString(), out val))
                {
                    q.SetValue(val);
                }
                return q;
            }
            return null;
        }

        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
        {
            // Anything goes.. will be validated later in ConvertFrom method
            return true;
        }

        public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
        {
            // Don't want to show implementation of this object to user
            return null;
        }

        
        #endregion
    }
}
