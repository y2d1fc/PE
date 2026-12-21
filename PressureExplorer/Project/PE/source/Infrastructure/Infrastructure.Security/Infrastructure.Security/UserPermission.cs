using System;
using System.Collections.Generic;
using System.Text;
using RWeb.Infrastructure.Security.Authorization;
using RWeb6.FW.Persistence;
using RWeb.Infrastructure.Security.Authorization.Interface;
using RWeb.Infrastructure.Module;
using RWeb.WellData.Interface;

namespace RWeb.Infrastructure.Security.RWeb6Security
{
  public class UserPermission : BOBaseGuid, IPermission
    {
        #region Fields

        //private Guid? well;
        private IWell well;
        private int readAccess;
        private int writeAccess;
        private int rowCheckSum;
        private RWeb5User user;

        #endregion 

        #region Constructor

        public UserPermission()
        {
        }

        #endregion

        #region Accessor

      [Bridge(Interface.Constants.BridgeNames.Permission)]
    //public Guid? Well
    //{
    //    get { return well; }
    //    set { well = value; }
    //}
    public IWell Well
    {
      get { return well; }
      set { well = value; }
    }

        public RWeb5User User
        {
            get { return user; }
            set { user = value; }
        }

        internal int ReadAccess
        {
            get { return readAccess; }
           set
          {
            readAccess = value;
          }
        }

        internal int WriteAccess
        {
            get { return writeAccess; }
           set
          {
            writeAccess = value;
          }
        }

    internal int RowCheckSum
    {
      get { return rowCheckSum; }
      set { rowCheckSum = value; }
    }

        #endregion

    #region Security Methods
    public bool HasPermissions(int securityMask, bool readOnly)
    {
        if (readOnly)
        {
            return ((readAccess & securityMask) == securityMask);
        }
        else
        {
            return ((writeAccess & securityMask) == securityMask);
        }
    }

    public bool HasPermission(int securityBit, bool readOnly)
    {
        return HasPermissions((int) Math.Pow(2, securityBit) , readOnly);
    }

    #endregion

    #region IPermission Members

    public Guid? WellID
    {
      get
      {
        if (well == null)
        {
          return null;
        }
        return well.ID;
      }
      //set
      //{
      //  throw new Exception("The method or operation is not implemented.");
      //}
    }

    #endregion
  }
}
