using System;
using System.Collections;
using NHibernate;
using NHibernate.Expression;
using log4net;
using RWeb.Infrastructure.Interface;
using RWeb.Infrastructure.Module.Constants;

namespace RWeb6.FW.Persistence
{
    /// <summary>
    /// Represents an object loader from database.
    /// </summary>
    /// <remarks>
    /// 21 Dec 2005 : Originally created by DI
    /// 10 Dec 2007 : Modified by Fani, Add new method (public object Get(Type objectType, Guid id))
    /// </remarks>
    public class ObjectLoader : PersistenceBase
    {
        #region Logging

        private static readonly ILog logger = LogManager.GetLogger(typeof(ObjectLoader));

        #endregion

        [Action(ActionNames.Load)]
        public void LoadCommand(object caller, object target)
        {
            ActionCatalogArg arg = (ActionCatalogArg)target;

            Guid targetID = ((BOBaseGuid) arg.Target).ID;
            arg.Result = Load(arg.SessionKey, arg.Target.GetType(), targetID);

        }

        /// <summary>
        /// Get a certain type of object. Will thrown an exception if no macthing row exist.
        /// If you are not certain that a matching row exists, use the Get() method instead.
        /// </summary>
        /// <param name="session">ISession</param>
        /// <param name="objectType">Type of object to be loaded</param>
        /// <param name="id">ID of the object</param>
        /// <returns>An instance of object</returns>
        internal object Load(ISession session,Type objectType, Guid id)
        {
            try
            {
                // get object by ID and return
                object persistenceObject = session.Load(objectType, id);
                return persistenceObject;
            }
            catch (HibernateException ex)
            {
                session.Close();
                logger.Error(ex.Message, ex);
                throw new PersistenceException("Object could not be loaded.", ex, objectType);
            }
        }

        public object Load(string sessionKey,Type objectType, Guid id)
        {
            ISession session = getSession(sessionKey);
            try
            {
                return Load(session, objectType, id);
            }
            catch (PersistenceException)
            {
                closeSession(sessionKey);
                throw;
            }
        }

        /// <summary>
        /// Get a certain type of object
        /// </summary>
        /// <param name="session"></param>
        /// <param name="objectType">Type of object to be loaded</param>
        /// <param name="id">ID of the object</param>
        /// <returns>An instance of object</returns>
        internal object Load(ISession session,Type objectType, int id)
        {
            try
            {
                // get object by ID
                object persistenceObject = session.Load(objectType, id);
                return persistenceObject;
            }
            catch (HibernateException ex)
            {
                session.Close();
                logger.Error(ex.Message, ex);
                throw new PersistenceException("Object could not be loaded.", ex, objectType);
            }
        }

        public object Load(string sessionKey,Type objectType, int id)
        {
            ISession session = getSession(sessionKey);

            try
            {
                return Load(session, objectType, id);
            }
            catch (PersistenceException) 
            {
                closeSession(sessionKey);
                throw;
            }
        }

        /// <summary>
        /// Get a certain type of object
        /// </summary>
        /// <param name="session"></param>
        /// <param name="objectType">Type of object to be loaded</param>
        /// <param name="id">ID of the object</param>
        /// <returns>An instance of object</returns>
        internal object Load(ISession session,Type objectType, string id)
        {
            try
            {
                // get object by ID
                object persistenceObject = session.Load(objectType, id);
                return persistenceObject;
            }
            catch (HibernateException ex)
            {
                session.Close();
                logger.Error(ex.Message, ex);
                throw new PersistenceException("Object could not be loaded.", ex, objectType);
            }
        }

        public object Load(string sessionKey, Type objectType, string id)
        {
            ISession session = getSession(sessionKey);
            try
            {
                return Load(session, objectType, id);
            }
            catch (PersistenceException)
            {
                closeSession(sessionKey);
                throw;
            }
        }

        internal object Load(ISession session,Type type, string propertyName, object propertyValue)
        {
            try
            {
                
                // define criteria
                ICriteria criteria = session.CreateCriteria(type);
                criteria.Add(Expression.Eq(propertyName, propertyValue));

                // get result
                IList list = criteria.List();
                object result = null;
                if (list != null && list.Count > 0)
                {
                    result = list[0];
                }
                return result;
            }
            catch (HibernateException ex)
            {
                session.Close();
                logger.Error(ex.Message, ex);
                throw new PersistenceException(ex.Message, ex, type);
            }
        }

        public object Load(string sessionKey,Type type, string propertyName, object propertyValue)
        {
            ISession session = getSession(sessionKey);

            try
            {
                return Load(session, type, propertyName, propertyValue);
            }
            catch (PersistenceException ex)
            {
                closeSession(sessionKey);
                logger.Error(ex.Message, ex);
                throw;
            }
        }

        internal object Load(ISession session,Type type, string propertyName, object propertyValue, string propertyName2, object propertyValue2)
        {
            try
            {
                // define criteria
                ICriteria criteria = session.CreateCriteria(type);
                criteria.Add(Expression.Eq(propertyName, propertyValue));
                criteria.Add(Expression.Eq(propertyName2, propertyValue2));

                // get result
                IList list = criteria.List();

                // try to get the first member of collection and return
                return list == null || list.Count < 1 ? null : list[0];
            }
            catch (HibernateException ex)
            {
                session.Close();
                string logMsg = "Object type " + type + " with criteria " + propertyName + " " + propertyValue + " And " + propertyName2 + " " + propertyValue2 + " cannot be loaded.";
                logger.Error(logMsg, ex);
                throw new PersistenceException("Object could not be loaded.", ex, type);
            }
        }

        public object Load(string sessionKey,Type type, string propertyName, object propertyValue, string propertyName2, object propertyValue2)
        {
            ISession session = getSession(sessionKey);

            try
            {
                return Load(session, type, propertyName, propertyValue, propertyName2, propertyValue2);
            }
            catch (PersistenceException)
            {
                closeSession(sessionKey);
                throw;
            }
        }

        public object Load(ISession session, Type type, string propertyName, object propertyValue, string propertyName2, object propertyValue2, string propertyName3, object propertyValue3)
        {
            try
            {
                // define criteria
                ICriteria criteria = session.CreateCriteria(type);
                criteria.Add(Expression.Eq(propertyName, propertyValue));
                criteria.Add(Expression.Eq(propertyName2, propertyValue2));
                criteria.Add(Expression.Eq(propertyName3, propertyValue3));

                // get result
                IList list = criteria.List();

                // try to get the first member of collection and return
                if (list == null || list.Count < 1)
                {
                    return null;
                }
                return list[0];
            }
            catch (HibernateException ex)
            {
                session.Close();
                logger.Error(ex.Message, ex);
                throw new PersistenceException("Object could not be loaded.", ex, type);
            }
        }
        public object Load(string sessionKey, Type type, string propertyName, object propertyValue, string propertyName2, object propertyValue2, string propertyName3, object propertyValue3)
        {
            ISession session = getSession(sessionKey);

            try
            {
                return Load(session, type, propertyName, propertyValue, propertyName2, propertyValue2, propertyName3, propertyValue3);

            }
            catch (PersistenceException)
            {
                closeSession(sessionKey);
                throw;
            }
        }
        /// <summary>
        /// Get a certain type of object. Will returns null if there is no matching row
        /// If you are certain that a matching row exists, use the Load() method instead.
        /// </summary>
        /// <param name="session"></param>
        /// <param name="id">ID of the object</param>
        /// <returns>An instance of object</returns>
        /// <remarks>
        /// 10 Dec 2007 : Added by Fani
        /// </remarks>
        internal T Get<T>(ISession session,Guid id)
        {
            try
            {
                // get object by ID and return
                T persistenceObject = (T)session.Get(typeof(T), id);
				// TODO: Should check for security. Obselete security checker has been removed. It was previouslly in this line.

                return persistenceObject;
            }
            catch (HibernateException ex)
            {
                session.Close();
                logger.Error(ex.Message, ex);
                throw new PersistenceException("Object could not be loaded.", ex);
            }
        }

        public T Get<T>(string sessionKey,Guid id)
        {
            ISession session = getSession(sessionKey);

            try
            {
                return Get<T>(session, id);
            }
            catch (PersistenceException)
            {
                closeSession(sessionKey);
                throw;
            }
        }

      internal T Get<T>(ISession session, string id)
        {
            try
            {
                // get object by ID and return
                T persistenceObject = (T)session.Get(typeof(T), id);
                return persistenceObject;
            }
            catch (HibernateException ex)
            {
                session.Close();
                logger.Error(ex.Message, ex);
                throw new PersistenceException("Object could not be loaded.", ex);
            }
        }

        public T Get<T>(string sessionKey,string id)
        {
            ISession session = getSession(sessionKey);
            try
            {
                return Get<T>(session, id);
            }
            catch (PersistenceException)
            {
                closeSession(sessionKey);
                throw;
            }
        }

        internal void RefreshObject(ISession session,BOBase obj)
        {
            if (obj == null)
                return;
            try
            {
                session.Refresh(obj);
            }
            catch (HibernateException hex)
            {
                session.Close();
                logger.Error(hex.Message, hex);
                throw new PersistenceException("Object could not be Refreshed:" + hex.Message + ".", hex);
            }

            //NHibernateUtil.Initialize(obj);
            //session.Reconnect(
            //			openSession();
            //			beginTransaction();
            //			session.Refresh(obj);
            //			commitTransaction();			
        }

        public void RefreshObject(string sessionKey,BOBase obj)
        {
            ISession session = getSession(sessionKey);
            try
            {
                RefreshObject(session, obj);
            }
            catch (PersistenceException)
            {
                closeSession(sessionKey);
                throw;
            }
        }

        internal object ExecuteScalar(ISession session, string HibernateQuery, string[] propertyName, object[] propertyValue)
        {
            try
            {
                 IQuery query = session.CreateQuery(HibernateQuery);

                //IList results = session.Find(HibernateQuery, propertyValue[0], catMeta.IdentifierType); 

                if (propertyName != null & propertyValue != null)
                {
                    for (int i = 0; i < propertyName.GetLength(0); i++)
                    {
                        query.SetParameter(propertyName[i], propertyValue[i]);
                    }
                }

                //TODO: No security check require here?
                return query.UniqueResult();
            }
            catch (HibernateException ex)
            {
                session.Close();
                throw new PersistenceException("Collection of objects could not be loaded.", ex);
            }
        }

        public object ExecuteScalar(string sessionKey, string HibernateQuery, string[] propertyName, object[] propertyValue)
        {
            ISession session = getSession(sessionKey);
            try
            {
                return ExecuteScalar(session, HibernateQuery, propertyName, propertyValue);
            }
            catch (PersistenceException)
            {
                closeSession(sessionKey);
                throw;
            }
        }

      public void Initialize(object obj)
      {
        NHibernateUtil.Initialize(obj);
      }
    }
}
