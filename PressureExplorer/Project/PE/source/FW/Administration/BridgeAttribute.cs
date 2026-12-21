using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb6.FW.Administration
{
    /// <summary>
    /// Bridge properties to parent object
    /// </summary>
    public class BridgeAttribute : Attribute
    {
        public BridgeAttribute(string propertyName)
        {
            this.PropertyName = propertyName;
        }
        private string propertyName;
        public string PropertyName
        {
            get {  return propertyName; }
            set { propertyName = value; }
        }
    }
}
