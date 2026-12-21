using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using RWeb6.FW.Units;
using RWeb6.FW.AttributeHandler;
using RWeb6.FW.Persistence;

namespace RWeb6.UI.Windows.Controls
{
    public class CustomTypeConverter : TypeConverter
    {
        //private PropertyWrapper pWrap = null;
        //private BOBase obj = null;
        
        //public CustomTypeConverter(PropertyWrapper pWrap, BOBase obj)
        //{
        //    this.pWrap = pWrap;
        //    this.obj = obj;
        //}

        public override object ConvertFrom(ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value)
        {            
            //Object objVal = pWrap.GetValue(obj);
            //if (!pWrap.IsQuantityType)
            //{
            //    return objVal;
            //}
            //QtyBase qtyVal = objVal as QtyBase;
            //if (qtyVal == null)
            //{
            //    return null;
            //}
            //return qtyVal.GetValue();
            return base.ConvertFrom(context, culture, value);
        }

        public override object ConvertTo(ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, Type destinationType)
        {
            //pWrap.SetValue(obj, value);
            //return pWrap.GetValue(obj);
            return ConvertTo(context, culture, value, destinationType);            
        }

        
    }
}
