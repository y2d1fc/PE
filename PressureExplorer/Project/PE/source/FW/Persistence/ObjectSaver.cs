using NHibernate;
using RWeb.Infrastructure.Interface;
using RWeb.Infrastructure.Module.Constants;

namespace RWeb6.FW.Persistence
{
    /// <summary>
    /// Save/Update class, inherits PersistenceBase
    /// </summary>
    /// <remarks>
    /// 21 Dec 2005 : Originally created by DI
    /// </remarks>
    public class ObjectSaver : PersistenceBase
    {
        [Action(ActionNames.Save)]
        public void SaveCommand(object caller, object target)
        {

            ActionCatalogArg arg = (ActionCatalogArg)target;
            arg.Result = Save(arg.SessionKey, arg.Target);
        }

        /// <summary>
        /// Persist object to database
        /// </summary>
        /// <param name="session"></param>
        /// <param name="persistenceObject">Object to be persisted</param>
        /// <returns>Persisted class</returns>
        //[Obsolete("Use ObjectSaver.Save(string sessionKey,object persistenceObject)")]
        internal object Save(ISession session, object persistenceObject)
        {
            ITransaction trx = session.BeginTransaction();
            try
            {
                if (session.Contains(persistenceObject))
                {
                    session.SaveOrUpdate(persistenceObject);
                }
                else
                {
                    session.SaveOrUpdateCopy(persistenceObject);
                }

                trx.Commit();
                return persistenceObject;
            }
            catch (HibernateException ex)
            {
                trx.Rollback();
                session.Close();
                throw new PersistenceException("Object: " + persistenceObject + " could not be saved: " + ex.Message, ex);
            }
        }

        public object Save(string sessionKey, object persistenceObject)
        {

            ISession session = getSession(sessionKey);
            try
            {
                return Save(session, persistenceObject);
            }
            catch (PersistenceException)
            {
                //remove from the manager
                closeSession(sessionKey);
                throw;
            }
        }
    }
}
