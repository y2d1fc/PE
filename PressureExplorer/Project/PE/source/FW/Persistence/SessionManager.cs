using System;
using FW.Persistence.Interface;
using NHibernate;
using System.Collections.Generic;
using Microsoft.Practices.CompositeUI;

namespace RWeb6.FW.Persistence
{
    /// <summary>
    /// NHibernate session manager
    /// </summary>
    [Service(typeof(ISessionManagerService))]
    public class SessionManager : ISessionManagerService, IDisposable
    {
        private static readonly Dictionary<String, ISession> sessions = new Dictionary<string, ISession>();
        private static WorkItem rootWorkItem;

        [ServiceDependency]
        public WorkItem WorkItem
        {
            get { return rootWorkItem; }
            set { rootWorkItem = value; }
        }

        /// <summary>
        /// The instance should get from RootWorkItem.Services
        /// for Non-cab component to use the SessionManagerService
        /// </summary>
        /// <returns></returns>
        public static ISessionManagerService GetInstance()
        {
            return rootWorkItem.Services.Get<ISessionManagerService>();
        }

        //no need
        //public SessionManager()
        //{
        //}

        /// <summary>
        /// get session according to the give key
        /// create new if not fined
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public ISession GetSession(string key)
        {
            if (!sessions.ContainsKey(key) || sessions[key] == null || !sessions[key].IsOpen)
            {
                //sessions[key].Close();
                sessions[key] = CreateNewSession(); //create a new Session
            }
            return sessions[key];
        }

        /// <summary>
        /// close session accroding the given key
        /// </summary>
        /// <param name="key"></param>
        public void CloseSession(string key)
        {
            if (sessions.ContainsKey(key))
            {
                ISession session = sessions[key];
                if (session.IsOpen) //close session if not closed
                    session.Close();

                sessions.Remove(key);
            }
        }

        /// <summary>
        /// create a new session, however, not managed by this manager.
        /// use need close the session after used.
        /// </summary>
        /// <returns></returns>
        public ISession CreateNewSession()
        {
            SessionFactory factory = SessionFactory.Instance();
            ISession session = factory.GetSession();
            session.FlushMode = FlushMode.Commit;
            return session;
        }

        #region System.IDisposable Members

        /// <summary>
        /// A flag to indicate if <c>Dispose()</c> has been called.
        /// </summary>
        private bool _isAlreadyDisposed;

        /// <summary>
        /// Finalizer that ensures the object is correctly disposed of.
        /// </summary>
        ~SessionManager()
        {
            Dispose(false);
        }

        public void Dispose()
        {
            Dispose(true);
            // nothing for Finalizer to do - so tell the GC to ignore it
            GC.SuppressFinalize(this);
        }

        private void Dispose(bool disposing)
        {
            if (_isAlreadyDisposed)
            {
                // don't dispose of multiple times.
                return;
            }

            // free managed resources that are being managed by the session if we
            // know this call came through Dispose()
            if (disposing)
            {
                //close all the session collection
                foreach (KeyValuePair<String, ISession> item in sessions)
                {
                    ISession session = item.Value;
                    if (session.IsOpen)
                        session.Close();
                }
            }

            // free unmanaged resources here

            _isAlreadyDisposed = true;
        }

        #endregion
    }
}
