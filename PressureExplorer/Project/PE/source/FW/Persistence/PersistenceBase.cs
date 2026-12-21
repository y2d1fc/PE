using System;
using FW.Persistence.Interface;
using NHibernate;

namespace RWeb6.FW.Persistence
{
    /// <summary>
    /// Parent class for all NHibernate related classes
    /// </summary>
    /// <remarks>
    /// 21 Dec 2005 : Originally created by DI
    /// </remarks>
    public abstract class PersistenceBase
    {
        public ISession getSession(string sessionKey)
        {
          SessionManager sessionMgr = SessionManager.GetInstance() as SessionManager;
            return sessionMgr.GetSession(sessionKey);
        }

        public void closeSession(string sessionKey)
        {
            ISessionManagerService sessionMgr = SessionManager.GetInstance();
            sessionMgr.CloseSession(sessionKey);
        }
    }
}
