using System;
using RWeb6.FW.Persistence;
using System.Collections;
using System.Reflection;
using log4net;

namespace RWeb6.FW.Units
{
	/// <summary>
	/// Represents a factory for all unit related classes.
	/// </summary>
	public class UnitFactory
    {
        #region Logging
        private static readonly ILog logger = LogManager.GetLogger(typeof(UnitFactory));

    public static string sessionKey = "UnitSessionKey";
        #endregion

        #region Constructors
        private UnitFactory() { }
		#endregion

		#region Public methods

        public static IList GetUnitPreference(string sessionKey)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(UnitPreference));
        }

    public static IList GetUnitPreference(string sessionKey, UnitCategory category)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(UnitPreference), "UnitCategory", category);
        }

    public static IList GetUnitCategories(string sessionKey)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey,typeof(UnitCategory));
        }

    public static UnitCategory GetUnitCategoryByID(string sessionKey, int id)
        {
            ObjectLoader ol = new ObjectLoader();
            return (UnitCategory)ol.Load(sessionKey, typeof(UnitCategory), id);
        }

    public static IList GetUnits(string sessionKey, UnitCategory category)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(Unit), "UnitCategory", category);
        }

		/// <summary>
		/// Return an instance of Unit.
		/// </summary>
		/// <returns></returns>
		public static Unit CreateUnit()
		{
			return new Unit();
		}

		public static Unit CreateUnit(string unitName)
		{
			try
            {
              ObjectLoader loader = new ObjectLoader();
              Unit unit = loader.Load(sessionKey, typeof(Unit), "UnitName", unitName) as Unit;

              return unit;
				
			}
			catch(RWeb6Exception ex)
			{
				throw new UnitNotFoundException(ex);
			}
		}

		public static Unit CreateUnit(int id)
		{
			try
			{
        ObjectLoader loader = new ObjectLoader();
        Unit unit = loader.Load(sessionKey, typeof(Unit), id) as Unit;

        return unit;

			}
			catch(RWeb6Exception ex)
			{
				throw new UnitNotFoundException(ex);
			}
		}

		public static UnitCategory CreateUnitCategory()
		{
			return new UnitCategory();			
		}

		public static UnitCategory CreateUnitCategory(int categoryID)
		{
      ObjectLoader loader = new ObjectLoader();
      UnitCategory unitCat = loader.Load(sessionKey, typeof(UnitCategory), categoryID) as UnitCategory;

      return unitCat;
		}

		public static UnitConversion CreateUnitConversion()
		{
			return new UnitConversion();
		}

		/*public static UnitConversion CreateUnitConversion(int unitID)
		{
            using (ISession session = SessionManager.GetInstance().CreateNewSession())
            {
               ObjectLoader loader = new ObjectLoader();
               return (UnitConversion)loader.Load(session, typeof(UnitConversion), unitID);
            }
		}*/

    public static UnitPreference CreateUnitPreference(PropertyInfo propertyInfo)
    {
      return CreateUnitPreference(sessionKey, propertyInfo);
    }

    public static UnitPreference CreateUnitPreference(string sessionKey, PropertyInfo propertyInfo)
        {
            //Get custom PropertyInfo base on UnitPreferenceConfigurableAttribute. 
            //No custom configuration, use default value
            PropertyInfo propInfo = getCustomPropertyInfo(propertyInfo) ?? propertyInfo;

            try
            {
                string tableName = DatabaseMapping.GetTableName(propInfo.ReflectedType);
                string fieldName = DatabaseMapping.GetFieldName(propInfo);

                return createUnitPreference(sessionKey, tableName, fieldName);
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message, ex);
                throw;
            }
        }

        
    public static void SaveUnitPreference(string sessionKey, UnitPreference up)
        {
          new ObjectSaver().Save(sessionKey, up);
        }

        public static void SaveUnitPreference(UnitPreference up)
        {
          new ObjectSaver().Save(sessionKey, up);

        }
        /// <summary>
        /// save unit preference
        /// </summary>
        /// <param name="session"></param>
        /// <param name="propertyInfo"></param>

        public static void SaveUnitPreference(string sessionKey, PropertyInfo propertyInfo)
        {
            SaveUnitPreference(sessionKey, CreateUnitPreference(sessionKey, propertyInfo));
        }

    public static void SaveUnitPreference(PropertyInfo propertyInfo)
    {
      SaveUnitPreference(sessionKey, propertyInfo);
    }
		
		#endregion

		#region Private methods

		/// <summary>
		/// Return a UnitPreference based on combination of table name and field name.
		/// </summary>
		/// <param name="session"></param>
		/// <param name="tableName"></param>
		/// <param name="fieldName"></param>
		/// <returns></returns>
        /// 
    private static UnitPreference createUnitPreference(string sessionKey, string tableName, string fieldName) // TODO: move this method to another class?
        {
            try
            {
                ObjectLoader loader = new ObjectLoader();
                return (UnitPreference)loader.Load(sessionKey, typeof(UnitPreference), "TableName", tableName, "FieldName", fieldName);
            }
            catch (RWeb6Exception ex)
            {
                throw new UnitPreferenceNotFoundException(ex);
            }
        }

 
        /// <summary>
        /// Return a PropertyInfo base on setting in UnitPreferenceConfigurableAttribute. The PropertyInfo will be use to create unit preference
        /// </summary>
        private static PropertyInfo getCustomPropertyInfo(PropertyInfo propertyInfo)
        {
            PropertyInfo propInfo = null;

            Type upAttributeType = typeof(UnitPreferenceConfigurableAttribute);
            Object[] upAttributes = propertyInfo.GetCustomAttributes(upAttributeType, false);

            if (upAttributes.Length > 0 && ((UnitPreferenceConfigurableAttribute)upAttributes[0]).ClassType != null)
            {
                propInfo = ((UnitPreferenceConfigurableAttribute)upAttributes[0]).ClassType.GetProperty(((UnitPreferenceConfigurableAttribute)upAttributes[0]).PropertyName);
            }

            return propInfo;
        }

		#endregion
	}
}
