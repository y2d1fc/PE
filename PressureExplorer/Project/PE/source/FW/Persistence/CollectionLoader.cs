using System;
using System.Collections;
using NHibernate;
using NHibernate.Expression;
using System.Collections.Generic;

namespace RWeb6.FW.Persistence
{
    /// <summary>
    /// Class for collection loading, inherits PersistenceBase
    /// </summary>
    /// <remarks>
    /// 21 Dec 2005 : Originally created by DI
    /// </remarks>
    public class CollectionLoader : PersistenceBase
    {
        public enum Operator
        {
            Equals,
            NotEqual,
            GreaterThan,
            GreaterThanEqual,
            LessThan,
            LessThanEqual,
            Like, //Dec 29 2008 By DH
        }

        public enum SortOrder
        {
            Ascending,
            Descending
        }

        internal IList LoadCollection(ISession session, Type objectType)
        {

            return LoadCollection(session, objectType, true);
        }

        public IList LoadCollection(string sessionKey, Type objectType)
        {
            return LoadCollection(sessionKey, objectType, true);
        }

        /// <summary>
        /// Get all objects of a given type
        /// </summary>
        /// <param name="session"></param>
        /// <param name="objectType">Type of object to return</param>
        /// <param name="useTransaction"></param>
        /// <returns>Collection of objects</returns>
        /// 
        internal IList LoadCollection(ISession session, Type objectType, bool useTransaction)
        {
            ITransaction trx = null;

            try
            {
                // get list of projects and return
                if (useTransaction)
                {
                    trx = session.BeginTransaction();
                }

                IList list = session.CreateCriteria(objectType).List();
                //session.Evict(list);
                if (useTransaction)
                {
                    trx.Commit();
                }
                return list;
            }
            catch (HibernateException ex)
            {
                if (useTransaction)
                {
                    trx.Rollback();
                }

                throw new PersistenceException("Collection of objects could not be loaded.", ex);
            }
        }

        public IList LoadCollection(string sessionKey, Type objectType, bool useTransaction)
        {
            ISession session = getSession(sessionKey);

            try
            {
                return LoadCollection(session, objectType, useTransaction);
            }
            catch (PersistenceException)
            {
                closeSession(sessionKey);
                throw;
            }
        }

        /// <summary>
        /// Get all objects of a given type and add one or more names of properties to sort on.
        /// </summary>
        /// <param name="objectType">Type of object to return</param>
        /// <param name="objectType"></param>
        /// <param name="sortProperties"></param>
        /// <param name="session"></param>
        /// <remarks>
        /// Sorting is Ascending order. Construct a specific query/method when the sort order should be different.
        /// </remarks>
        /// <returns></returns>
        internal IList LoadCollection(ISession session, Type objectType, params string[] sortProperties)
        {
            try
            {
                //beginTransaction();
                ICriteria criteria = session.CreateCriteria(objectType);
                if (sortProperties != null)
                {
                    foreach (string sortProperty in sortProperties)
                    {
                        criteria.AddOrder(Order.Asc(sortProperty));
                    }
                }
                //criteria.SetCacheable(true);

                //criteria.SetLockMode(NHibernate.LockMode.Read);
                IList list = criteria.List();
                //System.Windows.Forms.MessageBox.Show("Coll loader: " + list.Count);
                //session.Lock(list, LockMode.None);
                //session.Evict(list);
                //commitTransaction();
                //closeSession();
                return list;
            }
            catch (HibernateException ex)
            {
                //rollBackTransaction();
                throw new PersistenceException("Collection of objects could not be loaded.", ex);
            }
        }

        public IList LoadCollection(string sessionKey, Type objectType, params string[] sortProperties)
        {
            ISession session = getSession(sessionKey);
            try
            {
                return LoadCollection(session, objectType, sortProperties);

                //return LoadCollection(session, objectType, sortProperties[0].ToString(), sortProperties[1].ToString(), null, null, null); 
            }
            catch (PersistenceException)
            {
                closeSession(sessionKey);
                throw;
            }
        }

        public IList LoadViewWithWireline(string sessionKey, Type objectType)
        {
            ISession session = getSession(sessionKey);

            try
            {
                string sql =
                "SELECT {v.*} " +
                "FROM WLPView v " +
                "WHERE EXISTS (" +
                " SELECT 1 " +
                " FROM VW_Run_Full w " +
                " WHERE w.WRAuto = v.WRAuto" +
                ")";

                return session.CreateSQLQuery(sql, "v", objectType).List();
            }
            catch (PersistenceException)
            {
                closeSession(sessionKey);
                throw;
            }
        }

        internal IList LoadCollection(ISession session, Type objectType, string propertyName, object propertyValue, params string[] sortProperties)
        {
            try
            {
                ICriteria criteria = session.CreateCriteria(objectType);
                criteria.Add(Expression.Eq(propertyName, propertyValue));
                if (sortProperties != null)
                {
                    foreach (string sortProperty in sortProperties)
                    {
                        criteria.AddOrder(Order.Asc(sortProperty));
                    }
                }
                //criteria.SetCacheable(true);
                IList list = criteria.List();
                //session.Evict(list);criteria.
                return list;
            }
            catch (HibernateException ex)
            {
                throw new PersistenceException("Collection of objects could not be loaded.", ex);
            }
        }

        public IList LoadCollection(string sessionKey, Type objectType, string propertyName, object propertyValue, params string[] sortProperties)
        {
            ISession session = getSession(sessionKey);
            try
            {
                return LoadCollection(session, objectType, propertyName, propertyValue, sortProperties);
            }
            catch (PersistenceException)
            {
                closeSession(sessionKey);
                throw;
            }
        }

        internal IList LoadCollection(ISession session, Type objectType, KeyValuePair<Operator, KeyValuePair<string, object>>[] criteriaCollection, KeyValuePair<SortOrder, string>[] sortProperties)
        {
            try
            {
                ICriteria criteria = session.CreateCriteria(objectType);

                foreach (KeyValuePair<Operator, KeyValuePair<string, object>> c in criteriaCollection)
                {
                    switch (c.Key.ToString())
                    {
                        case "Equals":
                            criteria.Add(Expression.Eq(c.Value.Key, c.Value.Value));
                            break;
                        case "GreaterThan":
                            criteria.Add(Expression.Gt(c.Value.Key, c.Value.Value));
                            break;
                        case "GreaterThanEqual":
                            criteria.Add(Expression.Ge(c.Value.Key, c.Value.Value));
                            break;
                        case "LessThan":
                            criteria.Add(Expression.Lt(c.Value.Key, c.Value.Value));
                            break;
                        case "LessThanEqual":
                            criteria.Add(Expression.Le(c.Value.Key, c.Value.Value));
                            break;
                        case "NotEqual":
                            criteria.Add(Expression.Not(Expression.Eq(c.Value.Key, c.Value.Value)));
                            break;
                        case "Like":
                            //Modified Dec 29 2008 DH
                            criteria.Add(Expression.Like(c.Value.Key, (String)c.Value.Value, MatchMode.Anywhere));
                            break;
                        default:
                            throw new NotImplementedException();
                    }
                }

                if (sortProperties != null)
                {
                    foreach (KeyValuePair<SortOrder, string> sortProperty in sortProperties)
                    {
                        if (sortProperty.Key == SortOrder.Ascending)
                        {
                            criteria.AddOrder(Order.Asc(sortProperty.Value));
                        }
                        else
                        {
                            criteria.AddOrder(Order.Desc(sortProperty.Value));
                        }
                    }
                }
                //criteria.SetCacheable(true);
                IList list = criteria.List();
                //session.Evict(list);criteria.
                return list;
            }
            catch (HibernateException ex)
            {
                throw new PersistenceException("Collection of objects could not be loaded.", ex);
            }
        }



        public IList LoadCollection(string sessionKey, Type objectType, KeyValuePair<Operator, KeyValuePair<string, object>>[] criteriaCollection, KeyValuePair<SortOrder, string>[] sortProperties)
        {
            ISession session = getSession(sessionKey);
            try
            {
                return LoadCollection(session, objectType, criteriaCollection, sortProperties);
            }
            catch (PersistenceException)
            {
                closeSession(sessionKey);
                throw;
            }
        }

        internal IList LoadCollection(ISession session, Type objectType, string propertyName, object propertyValue)
        {
            try
            {
                ICriteria criteria = session.CreateCriteria(objectType);
                criteria.Add(Expression.Eq(propertyName, propertyValue));
                //criteria.SetCacheable(true);
                IList list = criteria.List();
                //session.Evict(list);criteria.
                //closeSession();
                return list;
            }
            catch (HibernateException ex)
            {
                throw new PersistenceException("Collection of objects could not be loaded.", ex);
            }
        }

        public IList LoadCollection(string sessionKey, Type objectType, string propertyName1,
            object propertyValue1, string propertyName2, object propertyValue2)
        {
            try
            {
                ISession session = getSession(sessionKey);
                ICriteria criteria = session.CreateCriteria(objectType);
                criteria.Add(Expression.Eq(propertyName1, propertyValue1));
                criteria.Add(Expression.Eq(propertyName2, propertyValue2));
                IList list = criteria.List();
                return list;
            }
            catch (HibernateException ex)
            {
                throw new PersistenceException("Collection of objects could not be loaded.", ex);
            }
        }

        public IList LoadCollection(string sessionKey, Type objectType, string propertyName, object propertyValue)
        {
            ISession session = getSession(sessionKey);
            try
            {
                return LoadCollection(session, objectType, propertyName, propertyValue);
            }
            catch (PersistenceException)
            {
                closeSession(sessionKey);
                throw;
            }

        }

        ////YFC 20260423
        //public IList getCurveListByHoleId(string sessionKey, Type objectType, Guid holeId)
        //{
        //    IList result = null;
        //    if (holeId != null)
        //    {
        //        ISession session = getSession(sessionKey);
        //        ICriteria criteria = session.CreateCriteria(typeof(objectType));
        //        criteria.Add(Expression.Eq("HoleId", holeId));
        //        result = criteria.List();
        //    }
            

        //    return result;

        //}

        internal IList LoadCollection<T>(ISession session)
        {
            return LoadCollection(session, typeof(T), true);
        }

        public IList LoadCollection<T>(string sessionKey)
        {
            return LoadCollection(sessionKey, typeof(T), true);
        }

        internal IList LoadCollection<T>(ISession session, string propName, ArrayList propertyValues, string propName2, object propValue2)
        {
            Type objectType = typeof(T);
            try
            {
                ICriteria criteria = session.CreateCriteria(objectType);
                criteria.Add(Expression.In(propName, propertyValues));
                criteria.Add(Expression.Eq(propName2, propValue2));
                IList list = criteria.List();
                return list;
            }
            catch (HibernateException ex)
            {
                throw new PersistenceException("Collection of objects could not be loaded.", ex);
            }
        }

        public IList LoadCollection<T>(string sessionKey, string propName, ArrayList propertyValues, string propName2, object propValue2)
        {
            ISession session = getSession(sessionKey);

            try
            {
                return LoadCollection<T>(session, propName, propertyValues, propName2, propValue2);
            }
            catch (PersistenceException)
            {
                closeSession(sessionKey);
                throw;
            }
        }

        internal IList LoadCollection<T>(ISession session, string propName, object propValue)
        {
            Type objectType = typeof(T);
            try
            {
                ICriteria criteria = session.CreateCriteria(objectType);
                criteria.Add(Expression.Eq(propName, propValue));
                IList list = criteria.List();
                return list;
            }
            catch (HibernateException ex)
            {
                throw new PersistenceException("Collection of objects could not be loaded.", ex);
            }
        }

        public IList LoadCollection<T>(string sessionKey, string propName, object propValue)
        {
            ISession session = getSession(sessionKey);

            try
            {
                return LoadCollection<T>(session, propName, propValue);
            }
            catch (PersistenceException)
            {
                closeSession(sessionKey);
                throw;
            }
        }

        internal IList LoadCollection(ISession session, string HibernateQuery, string propertyName, object propertyValue)
        {
            return LoadCollection(session, HibernateQuery, new string[] { propertyName }, new object[] { propertyValue });
        }

        public IList LoadCollection(string sessionKey, string HibernateQuery, string propertyName, object propertyValue)
        {
            return LoadCollection(sessionKey, HibernateQuery, new string[] { propertyName }, new object[] { propertyValue });
        }

        internal IList LoadCollection(ISession session, string HibernateQuery, string[] parameterName, object[] parameterValue)
        {
            try
            {
                IQuery query = session.CreateQuery(HibernateQuery);

                if (parameterName != null & parameterValue != null)
                {
                    for (int i = 0; i < parameterName.GetLength(0); i++)
                    {
                        query.SetParameter(parameterName[i], parameterValue[i]);
                    }
                }

                IList list = query.List();

                //session.Evict(list);criteria.
                //closeSession();
                return list;
            }
            catch (HibernateException ex)
            {
                throw new PersistenceException("Collection of objects could not be loaded.", ex);
            }
        }

        public IList LoadCollection(string sessionKey, string HibernateQuery, string[] parameterName, object[] parameterValue)
        {
            ISession session = getSession(sessionKey);

            try
            {
                return LoadCollection(session, HibernateQuery, parameterName, parameterValue);
            }
            catch (PersistenceException)
            {
                closeSession(sessionKey);
                throw;
            }
        }

        internal IList LoadCollection(ISession session, Type objectType, string HibernateQuery, Dictionary<string, object> parameters)
        {
            int count = parameters.Values.Count;
            string[] keys = new string[count];
            parameters.Keys.CopyTo(keys, 0);

            Object[] values = new Object[count];
            parameters.Values.CopyTo(values, 0);

            return LoadCollection(session, HibernateQuery, keys, values);
        }

        public IList LoadCollection(string sessionKey, Type objectType, string HibernateQuery, Dictionary<string, object> parameters)
        {
            ISession session = getSession(sessionKey);
            return LoadCollection(session, objectType, HibernateQuery, parameters);
        }

        /* private object RWeb6Exception(ISession session, string p)
         {
             throw new Exception("The method or operation is not implemented.");
         }

         private object RWeb6Exception(string sessionKey,string p)
         {
             throw new Exception("The method or operation is not implemented.");
         }*/

        internal IList LoadCollection(ISession session, Type objectType, Hashtable parameters)
        {
            try
            {
                ICriteria criteria = session.CreateCriteria(objectType);
                foreach (DictionaryEntry de in parameters)
                {
                    criteria.Add(Expression.Eq((string)de.Key, de.Value));
                }
                //criteria.SetCacheable(true);
                IList list = criteria.List();
                //session.Evict(list);criteria.
                //closeSession();
                return list;
            }
            catch (HibernateException ex)
            {
                throw new PersistenceException("Collection of objects could not be loaded.", ex);
            }
        }

        public IList LoadCollection(string sessionKey, Type objectType, Hashtable parameters)
        {
            ISession session = getSession(sessionKey);
            try
            {
                return LoadCollection(session, objectType, parameters);
            }
            catch (PersistenceException)
            {
                closeSession(sessionKey);
                throw;
            }
        }


        // load collection of objects that the values of a specific property are between a range of value
        // for loading log curves
        internal IList LoadCollection(ISession session, Type objectType, string lowPropertyName, string highPropertyName, object lowVal, object highVal,
            string equalExpressionPropName, object equalExpressionPropValue)
        {
            ICriteria criteria = session.CreateCriteria(objectType);

            ICriterion criteriaGreaterThan = Expression.Gt(lowPropertyName, highVal);
            ICriterion criteriaLessThan = Expression.Lt(lowPropertyName, lowVal);
            ICriterion criteriaEqual = Expression.Lt(lowPropertyName, lowVal);

            criteria.Add(Expression.Or(criteriaGreaterThan, criteriaLessThan));
            criteria.Add(criteriaEqual);

            IList list = criteria.List();
            return list;
        }

        public IList LoadCollection(string sessionKey, Type objectType, string lowPropertyName, string highPropertyName, object lowVal, object highVal,
            string equalExpressionPropName, object equalExpressionPropValue)
        {
            ISession session = getSession(sessionKey);
            return LoadCollection(session, objectType, lowPropertyName, highPropertyName, lowVal, highVal, equalExpressionPropName, equalExpressionPropValue);
        }

    }

}
