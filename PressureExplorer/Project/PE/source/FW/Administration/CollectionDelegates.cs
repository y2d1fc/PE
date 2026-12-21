using System;
using System.Collections;
using System.Collections.Generic;

namespace RWeb6.FW.Administration
{
  public class CollectionDelegates
  {
    public delegate IList GetCollectionDelegate(string sessionKey, object obj);

    public static CollectionDelegates.GetCollectionDelegate GetDelegate(string binding, Type ContextType)
    {
      string key = string.Empty;

      key = binding;

      if (Modules.DelegateCollection == null)
      {
        Modules.DelegateCollection = new Dictionary<string, CollectionDelegates.GetCollectionDelegate>();

        IList<Type> modules = Modules.GetAllModules();

        Dictionary<string, CollectionDelegates.GetCollectionDelegate> delColl;

        Hashtable collDelegates;
        IModuleInfo modInfo;

        foreach (Type modType in modules)
        {
          modInfo = (IModuleInfo)System.Activator.CreateInstance(modType);

          collDelegates = modInfo.GetCollectionDelegates();
          foreach (Type type in collDelegates.Keys)
          {
            delColl = (Dictionary<string, CollectionDelegates.GetCollectionDelegate>)collDelegates[type];

            foreach (KeyValuePair<string, CollectionDelegates.GetCollectionDelegate> del in delColl)
            {
              Modules.DelegateCollection.Add(type.Name + "." + del.Key, del.Value);
            }
          }
        }
      }

      CollectionDelegates.GetCollectionDelegate returnValue;

      Modules.DelegateCollection.TryGetValue(key, out returnValue);

      return returnValue;
    }
     
  }
}
