using System.Collections;
using NHibernate;

namespace RWeb6.FW.Persistence
{
    /// <summary>
    /// Class for collection deleting, inherits PersistenceBase
    /// </summary>
    /// <remarks>
    /// 3 Mar 2008 : Added by wahyu
    /// </remarks>
    public class CollectionDeleter : PersistenceBase
    {
        /// <summary>
        /// Delete all objects of a given type
        /// </summary>
        internal void DeleteCollection(ISession session, IList persistenceObjects)
        {
            ITransaction trx = session.BeginTransaction();
            
            try
            {
                foreach (object obj in persistenceObjects)
                {
					session.Delete(obj);
                }
                trx.Commit();
            }
            catch (HibernateException ex)
            {
                trx.Rollback();
				throw new PersistenceException("Collection of objects could not be deleted:" + ex.Message + ".", ex);
            }
        }

        /// <summary>
        /// Delete all objects of a given type
        /// </summary>
        public void DeleteCollection(string sessionKey,IList persistenceObjects)
        {
            ISession session = getSession(sessionKey);

            try
            {
                DeleteCollection(session, persistenceObjects);
            }
            catch (PersistenceException)
            {
                closeSession(sessionKey);
                throw;
            }
            
        }
    }
}
