using System;
using RWeb6.FW.Persistence;
using System.Collections;
using RWeb.WellData.Interface;
using RWeb.Infrastructure.Interface;
using RWeb.Infrastructure.Module.Constants;
using RWeb.Infrastructure.Security.Authentication.Interface;
using System.Windows.Forms;

using Microsoft.Practices.CompositeUI.EventBroker;  //ARS-20120514 ex ARS-20120430
using PDSISecurity3;    //ARS-20120514 ex ARS-20120430
using RWeb.Infrastructure.Interface.Constants;
using log4net;  //ARS-20120928

namespace RWeb.Infrastructure.Security.RWeb6Security
{
    /// <summary>
    /// Represents a business facade for RWeb5Security.
    /// </summary>
    /// <history>
    ///     23/02/2008 Created
    /// </history>
    public class RWeb5SecurityFacade
    {

        #region logger
        private static readonly ILog logger = LogManager.GetLogger(typeof(RWeb5SecurityFacade));
        #endregion

        //ARS-20120419 ex ARS-20120430
        //to inform other module that must be refreshed regarding security setting changes
        //even we are not sure if security setting was changed or not because cannot be detected
        [EventPublication(EventTopicNames.SecuritySettingScreenClosed, PublicationScope.Global)]
        public event EventHandler SecuritySettingScreenClosed;

        public delegate void RWeb5UserChangedEventHandler (object sender, RWeb5User user);
        public static event RWeb5UserChangedEventHandler RWebUserChanged = delegate { };    //ARS-20120419 ex ARS-20120430



        #region Action Handler

      [Action(ActionNames.AddNewWell)]
      public void AddNewWellCommand(object caller, object target)
        {
            ActionCatalogArg arg = (ActionCatalogArg)target;

            //Can't start transaction here. Module not allowed to have reference to NHibernate library :(
                  
              IWell well = arg.Target as IWell;

              if (well == null)
              {
                string objectType = string.Empty;
                if (arg.Target != null)
                {
                  objectType = " on object " + arg.Target.GetType().Name;
                }
                throw new RWeb6Exception("Invalid permission " + ActionNames.AddNewWell + objectType);
              }

              ObjectSaver os = new ObjectSaver();

              os.Save(arg.SessionKey, well);

              RWeb5User user = (RWeb5User)Principal.CurrentPrincipal.Identity;
              UserPermission newWellPermission = null;

              foreach (UserPermission permission in user.Permissions)
              {
                if (permission.Well == null)
                {
                  newWellPermission = new UserPermission();
                  newWellPermission.User = user;
                  newWellPermission.Well = well;
                  newWellPermission.ReadAccess = permission.ReadAccess;
                  newWellPermission.WriteAccess = permission.WriteAccess;
                  newWellPermission.RowCheckSum = CalculateCheckSum(newWellPermission);
                  Save(arg.SessionKey, newWellPermission);

                }
              }
              arg.Result = well;
            
        }

        #endregion

        #region Public Method

        /// <summary>
        /// Get user data base on username
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public RWeb5User GetUser(string sessionKey, string userName)
        {
            try
            {
                ObjectLoader ol = new ObjectLoader();
                RWeb5User user = (RWeb5User)ol.Load(sessionKey, typeof(RWeb5User), "UserName", userName);
                return user;
            }
            catch (Exception ex)
            {
                logger.Error("Error in GetUser", ex);
                throw ex;
            }
        }

      public IList GetAllUsers(string sessionKey)
      {
          try
          {
              CollectionLoader cl = new CollectionLoader();
              return cl.LoadCollection(sessionKey, typeof(RWeb5User));
          }
          catch (Exception ex)
          {
              logger.Error("Error in GetUser", ex);
              throw ex;
          }
      }

        /// <summary>
        /// Save user Data
        /// </summary>
      public RWeb5User SaveUser(string sessionKey, RWeb5User user)
        {
            //Update the cheksum because the data may be changed
            user.CheckSum = CalculateCheckSum(user);

            ObjectSaver os = new ObjectSaver();
            return (RWeb5User)os.Save(sessionKey, user);

        }

      public void Save(string sessionKey, UserPermission up)
      {
        ObjectSaver os = new ObjectSaver();
        os.Save(sessionKey, up);
      }

      public IList GetAllUserPermissionsByWell(string sessionKey, IWell well)
      {
        CollectionLoader cl = new CollectionLoader();
        return cl.LoadCollection(sessionKey, typeof(UserPermission), "Well", well);
      }


      public IList GetUserPermissions(string sessionKey, RWeb5User user)
      {
          RWebUserChanged(this, user);    //ARS-20120605 ex ARS-20120430

        CollectionLoader cl = new CollectionLoader();
        return cl.LoadCollection(sessionKey, "select UserPermission from UserPermission UserPermission, Well Well where (UserPermission.Well.ID = Well.ID or UserPermission.Well IS NULL) and UserPermission.User = :User",
          "User" , user);
      }

      public IList GetUserPermissions(string sessionKey, RWeb5User user, Guid? wellID)
      {
        CollectionLoader cl = new CollectionLoader();
        return cl.LoadCollection(sessionKey, typeof(UserPermission), "User", user, "Well.ID", wellID);
      }

      public IList GetUserPermissions(string sessionKey, RWeb5User user, IWell well)
      {
        if (well == null)
        {
          return GetUserPermissions(sessionKey, user, (Guid?) null);
        }
        return GetUserPermissions(sessionKey, user, well.ID);
      }

      public void Delete(string sessionKey, UserPermission permission)
      {
        ObjectDeleter od = new ObjectDeleter();
        od.DeleteObject(sessionKey,permission);
      }

      public void DeleteUserPermissions(string sessionKey, IList list)
      {
        CollectionDeleter cd = new CollectionDeleter();
        cd.DeleteCollection(sessionKey,list);
      }


        #endregion

        #region Static Method

        /// <summary>
        /// Calculate Check Sum
        /// </summary>
        /// <param name="userInfo"></param>
        /// <returns></returns>
        public static int CalculateCheckSum(RWeb5User userInfo)
        {
            string userSignature = string.Concat(userInfo.SecurityType,
                userInfo.DateCreated.HasValue ? userInfo.DateCreated.Value.ToString("yyyyMMdd") : string.Empty,
                userInfo.UserName,
                userInfo.Level.ToString(),
                userInfo.Password,
                userInfo.Remarks,
                userInfo.ADUsers ?? string.Empty,
                userInfo.UserAccess.ToString()
                );

            return RWeb5Cryptography.CalculateChecksum(userSignature);
        }


      public static int CalculateCheckSum(UserPermission userPermission)
      {
        string userSignature = string.Concat("{", userPermission.Well.ID.ToString().ToUpper(), "}",
            "{", userPermission.User.ID.ToString().ToUpper(), "}",
            userPermission.ReadAccess.ToString(),
            userPermission.WriteAccess.ToString()
            );

        
        return RWeb5Cryptography.CalculateChecksum(userSignature);
      }
        #endregion


        //ARS-20120513 ex ARS-20120430
        [EventSubscription(Infrastructure.Interface.Constants.EventTopicNames.SecuritySettingMenuClick, ThreadOption.UserInterface)]
        public void OnSecuritySettingMenuClick(object sender, EventArgs e)
        {
            clsSecurityFacade objFacade = getRWeb5SecurityFacade("", "");
            objFacade.FormClosed += objFacade_FormClosed;

            objFacade.ShowWellSecurityDialog();

            objFacade.FormClosed -= objFacade_FormClosed;
        }

        void objFacade_FormClosed(ref bool ActionOK, ref bool ActionApply)
        {
            if (ActionOK || ActionApply)
            {
                needRefreshUserPermission = true;
                OnSecuritySettingScreenClosed(this, new EventArgs());
            }
        }

        public void OnSecuritySettingScreenClosed(object sender, EventArgs e)
        {
            if (SecuritySettingScreenClosed != null)
                SecuritySettingScreenClosed(sender, e);
        }

        private clsSecurityFacade getRWeb5SecurityFacade(string wellId, string userId)
        {
            //ARS-20120310 get connection string from RWeb5ConnectionStringProvider
            RWeb5ConnectionStringProvider csp = new RWeb5ConnectionStringProvider();
            RWeb5Authenticator auth = new RWeb5Authenticator();

            //ARS-20120328 - get PE connectionstring and rweb5 connectionstring
            string connectionString = csp.ConnectionString;
            string cs = auth.getRWeb5SqlConnectionstring(connectionString);  //rweb5 connectionstring

            clsSecurityFacade objFacade = new clsSecurityFacade();
            objFacade.Init(cs, wellId, userId);
            return objFacade;
        }

        public static RWeb5User GetCurrentUser()
        {
            return Principal.CurrentPrincipal.Identity as RWeb5User;
        }

        //ARS-20120504 ex ARS-20120430
        public static bool IsMenuAccessible(RWeb5User user, string menuName)
        {
            if (user == null)
                return false;

            bool result;

            switch (menuName)
            {
                case CommandNames.SecuritySetting:
                    result = (user.Level == 1);
                    break;
                default:
                    result = false;
                    break;
            }

            return result;
        }

        bool needRefreshUserPermission = false;
        public bool CanWriteWell(string sessionKey, IWell well)
        {
            RWeb5User user = GetCurrentUser();

            if (needRefreshUserPermission)
            {
                (Principal.CurrentPrincipal as RWeb5User).Permissions = GetUserPermissions(sessionKey, user);    //ARS-20120530 ex ARS-20120430
                user = GetCurrentUser();
                needRefreshUserPermission = false;
            }

            foreach (UserPermission permission in user.Permissions)
            {
                if (permission.Well != null)
                    if (permission.Well.ID == well.ID)
                        if (permission.WriteAccess > 0)
                            return true;
                        else
                            return false;
            }
            return false;    //TODO: change this line to false as default value;
        }

    }
}
