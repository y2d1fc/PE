using System;
using System.Collections.Generic;
using System.Text;
using System.Security;
using System.Security.Permissions;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using RWeb.Infrastructure.Security.Authorization.Interface.Services;

namespace RWeb.Infrastructure.Security.Permissions
{
    /// <summary>
    /// Represents an abstraction for all RWeb permissions.
    /// </summary>
    public abstract class RWebPermission : IPermission, IUnrestrictedPermission
    {
        #region Fields

        private int permissionId;
        private bool isUnrestricted;
        private string name;

        #endregion

        #region Constructor

        protected RWebPermission(int permissionId, string name)
        {
            this.permissionId = permissionId;
            this.name = name;
        }

        #endregion

        #region Accessors

        public string Name
        {
            get { return name; }
        }

        public int PermissionId
        {
            get { return permissionId; }
        }

        #endregion

        #region IPermission Members

        public IPermission Copy()
        {
            // serialize this object to memory stream
            MemoryStream ms = new MemoryStream();
            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(ms, this);
            ms.Position = 0;

            // deserialize from memory stream to new object and return
            IPermission clonedObject = (IPermission)bf.Deserialize(ms);
            return clonedObject;
        }

        public virtual void Demand()
        {
            IAuthorizer a = Module.AuthenrizationService;
            //a.Demand(this);

          //DEBUG
            //a.Demand(this.permissionId);
        }

        public IPermission Intersect(IPermission target)
        {
            return null;
        }

        public bool IsSubsetOf(IPermission target)
        {
            return false;
        }

        public IPermission Union(IPermission target)
        {
            return null;
        }

        protected  IAuthorizer GetAuthorizer()
        {
            return Module.AuthenrizationService;
        }

        #endregion

        #region ISecurityEncodable Members

        public void FromXml(SecurityElement e)
        {
            //retrieve the information from SecurityElement, an special Xml document
            //and set the object state (fields/properties) with the values from 
            //the SecurityElement.
            name = e.Attribute("Name");
            string element = e.Attribute("Unrestricted");
            if (null != element)
            {
                this.isUnrestricted = Convert.ToBoolean(element);
            }
            element = e.Attribute("PermissionId");
            if (element != null)
            {
                this.permissionId = Convert.ToInt32(element);
            }
        }

        public SecurityElement ToXml()
        {
            SecurityElement securityElement = new SecurityElement("Permission");
            Type type = this.GetType();

            //add the attribute information to the SecurityElement object. doing reverse of FromXml method.
            securityElement.AddAttribute("Class", type.AssemblyQualifiedName);
            securityElement.AddAttribute("IsUnrestricted", isUnrestricted.ToString());
            securityElement.AddAttribute("Name", name);
            securityElement.AddAttribute("PermissionId", permissionId.ToString());
            return securityElement;
        }

        #endregion

        #region IUnrestrictedPermission Members

        public bool IsUnrestricted()
        {
            return isUnrestricted;
        }

        #endregion
    }
}
