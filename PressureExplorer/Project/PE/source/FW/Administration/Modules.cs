using System;
using System.Collections.Generic;
using System.Collections;

namespace RWeb6.FW.Administration
{
  public class Modules
  {
     #region Fields
    private static Dictionary<string, CollectionDelegates.GetCollectionDelegate> delegateCollection;
    private static List<Type> modules;
    #endregion

    #region Properties
    public static Dictionary<string, CollectionDelegates.GetCollectionDelegate> DelegateCollection
    {
      get { return delegateCollection; }
      set { delegateCollection = value; }
    }

    public static List<Type> GetAllModules()
    {
      if (modules == null)
      {
        modules = new List<Type>();

        ArrayList list = new ArrayList();
        list.AddRange(AssemblyScanner.Scan(typeof(IModuleInfo), System.Reflection.Assembly.Load("RWeb6.Engineering")));
        list.AddRange(AssemblyScanner.Scan(typeof(IModuleInfo), System.Reflection.Assembly.Load("RWeb6.BO.Geology")));
        //add other assemblies that also implement IModuleInfo

        foreach (Type modType in list)
        {
          modules.Add(modType);
        }
      }
      return modules;
    }
    #endregion
  }
}
