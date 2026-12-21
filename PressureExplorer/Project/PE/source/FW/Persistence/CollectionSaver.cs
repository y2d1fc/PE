using System.Collections;
using NHibernate;

namespace RWeb6.FW.Persistence
{
    public class CollectionSaver : PersistenceBase
    {
        internal IList Save(ISession session, IList persistenceObjects)
        {
            ITransaction trx = session.BeginTransaction();

            try
            {
                // persist all objects in the collection and return
                foreach (object obj in persistenceObjects)
                {
                    session.SaveOrUpdate(obj);
                }
                trx.Commit();
                return persistenceObjects;

            }
            catch (HibernateException ex)
            {
                trx.Rollback();
                throw new PersistenceException("Collection of objects could not be saved:" + ex.Message + ".", ex);
            }
        }

        /// <summary>
        /// Persist collection of objects to database
        /// </summary>
        /// <param name="sessionKey"></param>
        /// <param name="persistenceObjects">Collection of objects to be persisted</param>
        /// <returns>Persisted collection of objects</returns>
        public IList Save(string sessionKey, IList persistenceObjects)
        {
            ISession session = getSession(sessionKey);

            try
            {
                return Save(session, persistenceObjects);
            }
            catch (PersistenceException)
            {
                closeSession(sessionKey);
                throw;
            }
        }
    }
}
