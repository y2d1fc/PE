using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb.Infrastructure.Module
{
    /// <summary>
    /// Bridge properties to parent object
    /// </summary>
    public class BridgeAttribute : Attribute
    {
        # region fields
        private string propertyName;
        # endregion

        # region methods
        public BridgeAttribute(string propertyName)
        {
            this.PropertyName = propertyName;
        }
        public string PropertyName
        {
            get {  return propertyName; }
            set { propertyName = value; }
        }
        # endregion
    }
}
