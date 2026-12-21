using System;
using System.ComponentModel;

namespace RWeb6.FW.Units
{
    /// <summary>
    /// Represents as a descriptor for all sub classes of QtyBase.
    /// </summary>
    [Serializable()]
    public class QtyTypeDescriptor : TypeDescriptionProvider
    {
        private TypeDescriptionProvider baseProvider;
        //private PropertyDescriptorCollection propCache;

        public QtyTypeDescriptor(Type t)
        {
            baseProvider = TypeDescriptor.GetProvider(t);
        }

        public override ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance)
        {
           // return new QtyTypeDescriptor(
            return null;
        }
    }
}
