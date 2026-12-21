using System;
using System.Collections;
using System.Text;
using System.Security.Principal;
using RWeb.Infrastructure.Security.Authorization;
using RWeb6.FW.Persistence;

namespace RWeb.Infrastructure.Security.RWeb6Security
{
    /// <summary>
    /// Represents an RWeb user.
    /// </summary>
    public class RWeb5User : BOBaseGuid, IIdentity
    {
        #region Fields

        private DateTime? dateCreated;
        private string userName;
        private string remarks;
        //private string password;Commented, use encryptedPassword
        private int level;
        private string encryptedPassword;
        private int userAccess;
        private int checkSum;
        private string activeDirectoryUsers;
        private string securityType;
        //private int securityAccess;Commented, use userAccess
        private IList permissions;
        private bool isAuthenticated = true; 

        #endregion

        #region Constructor

        /// <summary>
        /// Private constructor, required by NHibernate.
        /// </summary>
        private RWeb5User()
        {
            permissions = new ArrayList();
        }

        /// <summary>
        /// Create New user
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        public RWeb5User(string userName, string password)
            :this()
        {
            //Initial value
            this.dateCreated = DateTime.Now;
            this.userName = userName;
            this.Password = password;

            // get User object and validate
            //RWeb5User user = getUser(userName);
            
            //if (user == null)
            //{
            //    throw new InvalidCredentialException();
            //}

            //// Validate password
            //if (password != user.Password)
            //{
            //    throw new InvalidCredentialException();
            //}

            //if (!user.IsCheckSumValid())
            //{
            //    throw new CorruptedCredentialException();
            //}
            
            // Correct user name and password, assign other attributes to this instance's members
            //this. = user;

            //this.userName = userName;
            //dateCreated = user.dateCreated;
            //remarks = user.remarks;
            //level = user.level;
            //userAccess = user.userAccess;
            //permissions = user.permissions;
            //isAuthenticated = true;
            
        }

        #endregion

        #region Accessors

        public string UserName
        {
            get { return userName; }
            set { userName = value; }
        }

        public DateTime? DateCreated
        {
            get { return dateCreated; }
            set { dateCreated = value; }
        }

        public string Password
        {
            get { return RWeb5Cryptography.Decrypt(encryptedPassword); }
            set { encryptedPassword = RWeb5Cryptography.Encrypt(value); }
        }

        public string Remarks
        {
            get { return remarks; }
            set { remarks = value; }
        }   

        public int Level
        {
            get { return level; }
            set { level = value; }
        }

        public string SecurityType
        {
            get { return securityType; }
            set { securityType = value; }
        }

        internal int UserAccess
        {
            get { return userAccess; }
            set { userAccess = value; }
        }

        public string ADUsers
        {
            get { return activeDirectoryUsers; }
            set { activeDirectoryUsers = value; }
        }

        public int CheckSum
        {
            get { return checkSum; }
            set { checkSum = value; }
        }

        public IList Permissions
        {
          //Should be filled through RWeb5SecurityFacade.GetUserPermissions
          //Can't use NHibernate mapping because it's reported by Conoco they somehow have missing referential integrity
          //between Well_User_Sec and Well_Table, and have some data pointing to invalid wellid.
          //Using NHibernate mapping, this will fail.
            get { return permissions; }
            set { permissions = value; }
        }

        #endregion

        #region Authorization methods

        //internal bool IsAllowed(RWebPermission permission)
        //{
        //    // Well related permission
        //    if (permission is RWebWellPermission)
        //    {
        //        return isWellAccessAllowed((RWebWellPermission) permission);
        //    }

        //    if (permission is RWebPermission)
        //    {
        //        return (permission.PermissionId & userAccess) == permission.PermissionId;
        //    }

        //    // Can only check RWebPermission type
        //    return false;
        //}

        //private bool isWellAccessAllowed(RWebWellPermission wp)
        //{
        //    foreach (UserPermission up in permissions)
        //    {
        //        if (up.Well != null)
        //        {
        //            if (wp.Well.ID == up.Well.ID)
        //            {
        //                if (wp is RWebReadWellPermission)
        //                {
        //                    return (wp.PermissionId & up.ReadAccess) == wp.PermissionId;
        //                }
        //                else if (wp is RWebWriteWellPermission)
        //                {
        //                    return (wp.PermissionId & up.WriteAccess) == wp.PermissionId;
        //                }
        //                else
        //                {
        //                    return false;
        //                }
        //            }
        //        }
        //    }

        //    // Can't find matching well
        //    return false;
        //}

        #endregion

        #region Utility methods

        public bool IsCheckSumValid()
        {
            return RWeb5SecurityFacade.CalculateCheckSum(this) == checkSum;
        }

        public override string ToString()
        {
            return userName;
        }

        #endregion

        #region Security Methods
        public bool HasPermissions(int securityMask)
        {
          return ((UserAccess & securityMask) == securityMask);
        }

        public bool HasPermission(int securityBit)
        {
          return HasPermissions((int) Math.Pow(2, securityBit));
        }

        #endregion

        #region Private methods

        //Commented. Move to RWeb5SecurityFacade
        //TODO: Cleaning
        //private long calculateCheckSum()
        //{
        //    string userSignature = string.Concat(securityType,
        //        DateCreated.HasValue ? DateCreated.Value.ToString("yyyyMMdd") : string.Empty,
        //        UserName,
        //        level.ToString(),
        //        Password,
        //        Remarks,
        //        activeDirectoryUsers == null ? string.Empty : activeDirectoryUsers,
        //        userAccess.ToString()
        //        );
        //    return RWeb5Cryptography.CalculateChecksum(userSignature);
        //}

        //private RWeb5User getUser(string userName)
        //{
        //    ObjectLoader ol = new ObjectLoader();
        //    RWeb5User user = (RWeb5User)ol.Load(typeof(RWeb5User), "UserName", userName);
        //    return user;
        //}

        #endregion

        #region IIdentity Members

        public string AuthenticationType
        {
            get { return "Basic Authentication"; }
        }

        public bool IsAuthenticated
        {
            get { return isAuthenticated; }
        }

        public string Name
        {
            get { return userName; }
        }

        #endregion

    }
}
