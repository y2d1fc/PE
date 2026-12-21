using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;

namespace RWeb6.FW.Administration
{
    public class RWebBridge
    {
        # region Fields
        private Type child = null;
        private Type parent = null;
        private string foreignKey = string.Empty;
        private string bridgeProperty = null;
        # endregion 

        # region Constructor
        public RWebBridge()
        {
        }

        public RWebBridge(Type target,Type dependent,string foreignkey,string property)
        {
            this.Child= target;
            this.Parent = dependent;
            this.ForeignKey = foreignkey;
            this.BridgeProperty = property;
        }   
        # endregion

        # region Properties
        public Type Child
        {
            get { return child; }
            set { child = value; }
        }
        public Type Parent
        {
            get { return parent; }
            set { parent = value; }
        }
        public string BridgeProperty
        {
            get { return bridgeProperty; }
            set { bridgeProperty = value; }
        }
        public string ForeignKey
        {
            get { return foreignKey; }
            set { foreignKey = value; }
        }
        # endregion 
    }
}
