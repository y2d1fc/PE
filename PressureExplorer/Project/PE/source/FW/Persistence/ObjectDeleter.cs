using System;
using NHibernate;
using RWeb.Infrastructure.Interface;
using RWeb.Infrastructure.Module.Constants;
using RWeb.Infrastructure.Interface.Services;
using System.Collections.Generic;
using System.Collections;
using Microsoft.Practices.CompositeUI;

namespace RWeb6.FW.Persistence
{
    /// <summary>
    /// Summary description for ObjectDeleter.
    /// </summary>
    public class ObjectDeleter : PersistenceBase
    {
        private static IBridgeService bridgeService;

        public static IBridgeService BridgeService
        {
            get
            {
                return bridgeService;
            }
            set
            {
                bridgeService = value;
            }
        }

        [Action(ActionNames.Delete)]
        public virtual void DeleteCommand(object caller, object target)
        {
            ActionCatalogArg arg = (ActionCatalogArg)target;

            ITransaction trx = (getSession(arg.SessionKey)).BeginTransaction();

            try
            {
                DeleteObject(arg.SessionKey, arg.Target);
                trx.Commit();
            }
            catch (HibernateException ex)
            {
                trx.Rollback();
                closeSession(arg.SessionKey);
                throw new PersistenceException(ex.Message, ex);
            }
            catch (PersistenceException)
            {
                trx.Rollback();
                closeSession(arg.SessionKey);
                throw;
            }
            //on ANY exception MUST rollback, BUT not closing the session!
            catch (Exception)
            {
                trx.Rollback();
                throw;
            }
        }

        public virtual void DeleteObject(string sessionKey, object obj)
        {
            ISession session = getSession(sessionKey);

            //loop through bridges
            if (bridgeService.HasBridges(obj.GetType()))
            {
                IList<IBridge> bridges = bridgeService.GetBridges(obj.GetType());
                foreach (IBridge bridge in bridges)
                {
                    IList results = bridge.GetResults(sessionKey, obj);
                    if (results.Count > 0)
                    {
                        throw new PersistenceException("Referential integrity constraint from: " + obj.GetType().Name + " to: " + bridge.Child.Name);
                    }
                }
            }

            //check for self reference / properties
            IObjectDeletable objDeletable = obj as IObjectDeletable;

            if (objDeletable != null && !objDeletable.CanBeDeleted())
            {
                throw new PersistenceException("Referential integrity constraint detected within object: " + obj.GetType().Name);
            }

            DeleteObject(session, obj);
        }

        [Action(ActionNames.CascadeDelete)]
        public virtual void CascadeDeleteCommand(object caller, object target)
        {
            ActionCatalogArg arg = (ActionCatalogArg)target;
            ITransaction trx = (getSession(arg.SessionKey)).BeginTransaction();

            try
            {
                CascadeDelete(arg.SessionKey, arg.Target);
                trx.Commit();
            }
            catch (HibernateException ex)
            {
                trx.Rollback();
                closeSession(arg.SessionKey);
                throw new PersistenceException(ex.Message, ex);
            }
            catch (PersistenceException)
            {
                trx.Rollback();
                closeSession(arg.SessionKey);
                throw;
            }
            //on ANY exception MUST rollback, BUT not closing the session!
            catch (Exception)
            {
                trx.Rollback();
                throw;
            }
        }

        public virtual void CascadeDelete(string sessionKey, object obj)
        {
            ISession session = getSession(sessionKey);

            //loop through bridges
            if (bridgeService.HasBridges(obj.GetType()))
            {
                IList<IBridge> bridges = bridgeService.GetBridges(obj.GetType());
                foreach (IBridge bridge in bridges)
                {
                    IList results = bridge.GetResults(sessionKey, obj);
                    foreach (object result in results)
                    {
                        CascadeDelete(sessionKey, result);
                    }
                }
            }

            //check for self reference / properties
            IObjectDeletable objDeletable = obj as IObjectDeletable;

            if (objDeletable != null)
            {
                objDeletable.CascadeDelete(sessionKey);
            }

            //System.Diagnostics.Debug.WriteLine("DeleteObject: " + obj.GetType().Name);
            DeleteObject(session, obj);
        }

        private void DeleteObject(ISession session, object obj)
        {
            try
            {
                if (session.Contains(obj))
                {
                    session.Delete(obj);
                }
                else
                {
                    Object objDel = session.SaveOrUpdateCopy(obj);
                    session.Delete(objDel);
                }
            }
            catch (HibernateException ex)
            {
                throw new PersistenceException("Object: " + obj + " could not be deleted:" + ex.Message + ".", ex);
            }
        }

    }
}
