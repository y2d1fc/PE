using System;
using System.Collections;
using RWeb6.FW.Persistence;

namespace RWeb6.FW.Administration
{
  public class AdministrationFacade
  {
    public Admin GetAdminData(string sessionKey, Guid SiteID)
    {
      ObjectLoader ol = new ObjectLoader();
      Admin admin = (Admin)ol.Load(sessionKey, typeof(Admin), SiteID);

      // populate cost
      return admin;
    }

      public IList GetAdminData(string sessionKey)
      {
          CollectionLoader cl = new CollectionLoader();
          return cl.LoadCollection(sessionKey, typeof(Admin), false);
      }

      public IList GetLogos(string sessionKey)
      {
          CollectionLoader cl = new CollectionLoader();
          return cl.LoadCollection(sessionKey, typeof(Logo), false);
      }

      public IList GetDataSources(string sessionKey)
      {
          CollectionLoader cl = new CollectionLoader();
          return cl.LoadCollection(sessionKey, typeof(DataSource), false);
      }

    public void Save(string sessionKey, object _object)
    {
      ObjectSaver os = new ObjectSaver();
      os.Save(sessionKey, _object);
    }
  }
}
