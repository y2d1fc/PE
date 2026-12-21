using System;
using System.Collections;
using System.Reflection;
using NHibernate.Mapping;
using NHibernate.Cfg;

namespace RWeb6.FW.Persistence
{
  /// <summary>
  /// Represents mappings from classes to database tables.
  /// </summary>
  public class DatabaseMapping
  {
    #region Private members

    private static readonly Hashtable allTypes;
    private static readonly Hashtable allFields;
    //private Type type;
    private string tableName = string.Empty;

    #endregion

    #region Constructors

    static DatabaseMapping()
    {
      // get collection of class mapping from NHibernate config
      SessionFactory sf = SessionFactory.Instance();
      Configuration cfg = sf.Configuration;
      System.Collections.ICollection classMappings = cfg.ClassMappings;

      // iterate through collection and put it in hashtable
      allTypes = new Hashtable();
      foreach (PersistentClass pc in classMappings)
      {
        allTypes.Add(pc.Name, pc);
      }

      allFields = new Hashtable();
    }

    //		public DatabaseMapping(Type classType)
    //		{
    //			this.type = classType;
    //		}

    #endregion

    #region Accessors

    //		public string TableName
    //		{
    //			get 
    //			{ 
    //				if(tableName == string.Empty)
    //				{
    //					tableName = GetTableName(type);
    //				}
    //				return tableName; 
    //			} 
    //		}

    public static Hashtable AllTypes
    {
      get { return allTypes; }
    }

    #endregion

    #region Public methods

    /// <summary>
    /// Returns table field name where a property of a class map to.
    /// </summary>
    /// <param name="propertyInfo"></param>
    /// <returns></returns>
    //		public string GetFieldName(PropertyInfo propertyInfo)
    //		{
    //			return GetFieldName(type, propertyInfo);			
    //		}

    /// <summary>
    /// Return table name for a class.
    /// </summary>
    /// <param name="classType"></param>
    /// <returns></returns>
    public static string GetTableName(Type classType)
    {
      PersistentClass pc = (PersistentClass)allTypes[classType.ToString()];
      if (pc == null)
      {
        //can't throw exception, latitude and longitude have no unit prefs
        //throw new PersistenceException("Unable to find mapping for type " + classType.Name);
        return null;
      }

      return pc.RootTable.Name;
    }

    /// <summary>
    /// Return field name for a property of class.
    /// </summary>
    /// <param name="propertyInfo"></param>
    /// <returns></returns>
    public static string GetFieldName(PropertyInfo propertyInfo)
    {
      if (propertyInfo == null)
      {
        //can't throw exception, latitude and longitude have no unit prefs
        //throw new PersistenceException("Property cannot be null.");
        return null;
      }

      Hashtable fields = getFields(propertyInfo.ReflectedType);
      if (fields == null)
      {
        //can't throw exception, latitude and longitude have no unit prefs
        //throw new PersistenceException("Unable to find mapping for property " + propertyInfo.Name);
        return null;
      }

      Property p = (Property)fields[propertyInfo.Name];
      return getFieldName(p.ColumnCollection);
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Return collection of field for a class type.
    /// </summary>
    /// <param name="classType"></param>
    /// <returns></returns>
    private static Hashtable getFields(Type classType)
    {
      if (allFields[classType.Name] == null)
      {
        PersistentClass pc = (PersistentClass)allTypes[classType.ToString()];
        if (pc == null)
        {
          return null;
        }
        Hashtable fields = new Hashtable();
        foreach (Property p in pc.PropertyCollection)
        {
          fields.Add(p.Name, p);
        }
        allFields.Add(classType.Name, fields);
      }
      return (Hashtable)allFields[classType.Name];
    }

    /// <summary>
    /// Return the first column name from collection.
    /// </summary>
    /// <param name="columnCollection"></param>
    /// <returns></returns>
    private static string getFieldName(ICollection columnCollection)
    {
      string ret = string.Empty;
      foreach (Column c in columnCollection)
      {
        ret = c.Name;
        break;
      }
      return ret;
    }

    #endregion
  }
}
