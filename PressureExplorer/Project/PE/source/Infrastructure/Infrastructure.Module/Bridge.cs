using System;
using System.Collections;
using RWeb6.FW.Persistence;
using RWeb.Infrastructure.Interface;

namespace RWeb.Infrastructure.Module
{
    public class Bridge:IBridge
    {
        # region Fields
      private Type parent = null;
      private Type child = null;
      private string foreignKeyName = string.Empty;
      private string parentCollectionName =string.Empty;
      # endregion

        # region Constructor
        public Bridge()
        {
        }
        public Bridge(Type parent, Type child, string foreignkey, string parentCollectionName)
        {
            this.Child = child;
            this.Parent = parent;
            this.ForeignKeyName = foreignkey;
            this.ParentCollectionName = parentCollectionName;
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
        public string ParentCollectionName
        {
            get { return parentCollectionName; }
            set { parentCollectionName = value; }
        }
        public string ForeignKeyName
        {
            get { return foreignKeyName; }
            set { foreignKeyName = value; }
        }
        # endregion

        #region IBridge Members

        public IList GetResults(string sessionKey,object parentObject)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, Child, ForeignKeyName, parentObject);
        }

       #endregion
    }
}
