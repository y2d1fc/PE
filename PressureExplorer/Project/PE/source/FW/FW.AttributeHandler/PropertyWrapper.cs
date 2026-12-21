using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Reflection;
using RWeb6.FW.Units;
using log4net;
using System.Collections;
using System.Data;
using RWeb6.FW.Persistence;
using RWeb.Infrastructure.Interface;

namespace RWeb6.FW.AttributeHandler
{
    public class PropertyWrapper
    {
        #region Constants

        public const char BINDING_SYMBOL = '.';
        public const string VALUE_COLUMN = "Value";

        #endregion

        #region Fields

        private PropertyInfo pInfo;
        private bool isBrowsable = false;
        private bool isReadOnly = false;
        private string displayName = "";
        private string description = "";
        private string category = "";
        private bool isHidden = false;
        private bool isFollow = false;
        private bool isPrimary = false;
        //private Type dataType = null;
        //private Unit unit = null;
        private string binding = "";
        private Type parentType = null;
        private Type rootType = null;
        private UnitSystem unitSystem = null;
        private UnitPreference unitPreference = null;
        private ReferenceAttribute refAttr = null;
        private bool canChangeUnitPreference = true;
        private UnitPreference oldUnitPref = null;
        private static ILog log = LogManager.GetLogger(typeof(PropertyWrapper));
        
        #endregion

        #region Constructor 

        public PropertyWrapper(PropertyInfo pInfo,string binding, Type parentType, Type rootType)
        {
            this.pInfo = pInfo;
            this.binding = binding;
            this.parentType = parentType;
            this.rootType = rootType;
            
            //Browsable
            BrowsableAttribute browsableAttr = GetAttribute<BrowsableAttribute>(pInfo);
            if (browsableAttr != null)
            {
                isBrowsable = browsableAttr.Browsable;
            }
            
            //Read Only
            ReadOnlyAttribute readonlyAttr = GetAttribute<ReadOnlyAttribute>(pInfo);
            if (readonlyAttr != null)
            {
                isReadOnly = readonlyAttr.IsReadOnly;
            }

            //Display Name
            DisplayNameAttribute displayNameAttr = GetAttribute<DisplayNameAttribute>(pInfo);
            if (displayNameAttr != null)
            {
                displayName = displayNameAttr.DisplayName;
            }
            else
            {
                displayName = pInfo.Name;
            }

            //Description
            DescriptionAttribute descAttr = GetAttribute<DescriptionAttribute>(pInfo);
            if (descAttr != null)
            {
                description = descAttr.Description;
            }

            //Category
            CategoryAttribute catAttr = GetAttribute<CategoryAttribute>(pInfo);
            if (catAttr != null)
            {
                category = catAttr.Category;
            }

            //Hidden
            HiddenAttribute hiddenAttr = GetAttribute<HiddenAttribute>(pInfo);
            if (hiddenAttr != null)
            {
                isHidden = true;
            }

            //Follow
            FollowAttribute followAttr = GetAttribute<FollowAttribute>(pInfo);
            if (followAttr != null)
            {
                isFollow = true;
            }

            //Primary
            PrimaryAttribute primaryAttr = GetAttribute<PrimaryAttribute>(pInfo);
            if (primaryAttr != null)
            {
                isPrimary = true;
            }

            //Collection
            this.refAttr = GetAttribute<ReferenceAttribute>(pInfo);

            //UnitPreferenceConfigurable
            UnitPreferenceConfigurableAttribute unitPref = GetAttribute<UnitPreferenceConfigurableAttribute>(pInfo);
            if (unitPref != null)
            {
                this.canChangeUnitPreference = false;
            }
        }

        #endregion

        #region Properties                

        public Type ParentType
        {
            get { return parentType; }
        }

        public bool IsArray
        {
            get { return pInfo.PropertyType.IsArray; }
        }

        public string Binding
        {
            get { return binding; }            
        }                

        /// <summary>
        /// Return PropertyInfo
        /// </summary>
        public PropertyInfo PInfo
        {
            get { return pInfo; }
        }

        /// <summary>
        /// Unit of this property info
        /// </summary>
        public Unit Unit
        {
            get 
            {
                if (UnitPreference == null)
                {
                    return null;
                }
                if (UnitSystem.Name == UnitSystem.API.Name)
                {
                    return UnitPreference.ApiUnit;
                }
                else if (UnitSystem.Name == UnitSystem.CUSTOM.Name)
                {
                    return UnitPreference.CustomUnit;
                }
                else if (UnitSystem.Name == UnitSystem.IMPERIAL.Name)
                {
                    return UnitPreference.ImperialUnit;
                }
                else if (UnitSystem.Name == UnitSystem.INTERNAL.Name)
                {
                    return UnitPreference.InternalUnit;
                }
                else if (UnitSystem.Name == UnitSystem.METRIC.Name)
                {
                    return UnitPreference.MetricUnit;
                }
                throw new UnitNotFoundException();        
            }
            set 
            {                 
                if (UnitPreference == null || !CanChangeUnitPreference)
                {
                    return;
                }
                if (UnitSystem.Name == UnitSystem.API.Name)
                {
                    UnitPreference.ApiUnit = value;
                }
                else if (UnitSystem.Name == UnitSystem.CUSTOM.Name)
                {
                    UnitPreference.CustomUnit = value;
                }
                else if (UnitSystem.Name == UnitSystem.IMPERIAL.Name)
                {
                    UnitPreference.ImperialUnit = value;
                }
                else if (UnitSystem.Name == UnitSystem.INTERNAL.Name)
                {
                    UnitPreference.InternalUnit = value;
                }
                else if (UnitSystem.Name == UnitSystem.METRIC.Name)
                {
                    UnitPreference.MetricUnit = value;
                }
            }
        }

        public bool CanChangeUnitPreference
        {
            get { return canChangeUnitPreference; }
        }

        public UnitSystem UnitSystem
        {
            get { return unitSystem; }
            set { unitSystem = value; }
        }

        /// <summary>
        /// Return name of property as a key
        /// </summary>
        public string Key
        {
            get { return pInfo.Name; }
        }

        /// <summary>
        /// Is property is browsable
        /// </summary>
        public bool IsBrowsable
        {
            get { return isBrowsable; }
        }

        /// <summary>
        /// Is the property readonly
        /// </summary>
        public bool IsReadOnly
        {
            get 
            {
                // If the property is not the first/second level properties of root type then set IsReadOnly = true.
                // It means that user cannot change the value of this or binding property.
                if (binding.Split(BINDING_SYMBOL).Length > 1)
                {
                    isReadOnly = true;
                }
                return isReadOnly;             
            }
        }

        /// <summary>
        /// Get display name of property based on it's DisplayNameAttribute.
        /// </summary>
        /// <param name="pInfo"></param>
        /// <returns></returns>
        public string DisplayName
        {
            get { return displayName; }
        }

        /// <summary>
        /// Return description of property
        /// </summary>
        public string Description
        {
            get { return description; }
        }

        /// <summary>
        /// Return category of this property info
        /// </summary>
        public string Category
        {
            get { return category; }
        }

        /// <summary>
        /// Return if the property has HiddenAttribute
        /// </summary>
        public bool IsHidden
        {
            get { return isHidden; }
        }

        /// <summary>
        /// Return if the property has FollowAttribute
        /// </summary>
        public bool IsFollow
        {
            get { return isFollow; }
        }

        /// <summary>
        /// Return if the property has PrimaryAttribute
        /// </summary>
        public bool IsPrimary
        {
            get { return isPrimary; }
        }       

        /// <summary>
        /// Get type of property.
        /// </summary>
        /// <param name="pInfo"></param>
        /// <returns></returns>
        public Type DataType
        {
            get
            {                
                return pInfo.PropertyType;
            }
        }
        
        /// <summary>
        /// Check if the property is QtyBase type
        /// </summary> 
        public bool IsQuantityType
        {
            get
            {
                if (typeof(QtyBase).IsAssignableFrom(pInfo.PropertyType))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public bool IsComplexType
        {
            get
            {
                if (IsQuantityType || typeof(BOBase).IsAssignableFrom(pInfo.PropertyType))
                {
                    return true;
                }
                return false;
            }
        }

        public bool IsNullableType
        {
            get
            {
                return (DataType.IsGenericType && DataType.GetGenericTypeDefinition().Equals(typeof(Nullable<>)));
            }
        }

        public Type UnderlayingType
        {
            get 
            {
                if (!IsNullableType)
                {
                    return DataType;
                }
                return new NullableConverter(DataType).UnderlyingType;                
            }
        }

        public bool HasReferenceObject
        {
            get
            {
                if (refAttr == null)
                {
                    return false;
                }
                return true;
            }
        }
        
        public UnitPreference UnitPreference
        {
            get
            {
                if (!IsQuantityType)
                {
                    return null;
                }

                if (unitPreference == null)
                {
                  string sessionKey = Guid.NewGuid().ToString();
                  unitPreference = UnitFactory.CreateUnitPreference(UnitFactory.sessionKey, this.pInfo);

                  oldUnitPref = new UnitPreference();
                  oldUnitPref.ApiUnit = unitPreference.ApiUnit;
                  oldUnitPref.MetricUnit = unitPreference.MetricUnit;
                  oldUnitPref.ImperialUnit = unitPreference.ImperialUnit;
                  oldUnitPref.CustomUnit = unitPreference.CustomUnit;
                  oldUnitPref.InternalUnit = unitPreference.InternalUnit;

                }
                return unitPreference;
            }
        }

        public bool IsUnitPreferenceChanged
        {
            get 
            {
                if (unitPreference == null || oldUnitPref == null)
                {
                    return false;
                }
                if (unitPreference.ApiUnit != oldUnitPref.ApiUnit)
                {
                    return true;
                }
                if (unitPreference.MetricUnit != oldUnitPref.MetricUnit)
                {
                    return true;
                }
                if (unitPreference.ImperialUnit != oldUnitPref.ImperialUnit)
                {
                    return true;
                }
                if (unitPreference.CustomUnit != oldUnitPref.CustomUnit)
                {
                    return true;
                }
                if (unitPreference.InternalUnit != oldUnitPref.InternalUnit)
                {
                    return true;
                }
                return false;
            }
        }

        public UnitPreference OldUnitPreference
        {
            get { return oldUnitPref; }
        }

        #endregion

        #region Attribute methods

        /// <summary>
        /// Get specified attribute of a property
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="pInfo"></param>
        /// <returns></returns>
        public static T GetAttribute<T>(PropertyInfo pInfo) where T : Attribute
        {
            T[] attr = (T[])pInfo.GetCustomAttributes(typeof(T), false);
            if (attr.Length < 1)
            {
                return null;
            }
            return attr[0];
        }

        #endregion

        #region Methods

        public string GetDisplayNameWithUnit(Object obj)
        {
            // This is the default display name
            string displayName = this.DisplayName;

            // Check if this property is not a quantity type
            if (!this.IsQuantityType)
            {
                return displayName;
            }

            // Get unit name from unit preference for this property
            string unitName = "";
            if (this.Unit != null)
            {
                unitName = this.Unit.UnitName;
            }

            if (obj != null)
            {
                // Check if the property has value
                Object value = this.GetValue(obj);
                if (value != null)
                {
                    // Get unit name from the value
                    QtyBase qtyValue = (QtyBase)value;
                    unitName = qtyValue.Unit.UnitName;
                }
            }
            // Return name & unit
            return displayName + " (" + unitName + ")";
        }

        /// <summary>
        /// Get value of a property in an object.
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public object GetValue(object obj)
        {                          
            //Check binding and get proper object for this property info
            Object newObj = obj;                
            if (!String.IsNullOrEmpty(binding))
            {                    
                foreach (string strBind in binding.Split(BINDING_SYMBOL))
                {
                    PropertyInfo pi = newObj.GetType().GetProperty(strBind);
                    if (pi == null)
                    {
                        throw new RWeb6.FW.Persistence.RWeb6Exception("Cannot find property " + strBind + " in object type of " + obj.GetType().Name);
                    }
                    newObj = pi.GetValue(newObj, null);
                    if (newObj == null)
                    {
                        break;
                    }
                }
            }

            //Return value
            if (newObj == null)
            {
                return null;
            }

            Object objValue = pInfo.GetValue(newObj, null);
            //if (IsQuantityType && objValue != null)
            //{
            //    ((QtyBase)objValue).Unit = Unit;
            //}

            return objValue;                                   
        }
       
        public object GetNonNullableValue(Object obj)
        {
            Object objValue = GetValue(obj);

            //Check if the value is NULL
            if (objValue == null)
            {
                return objValue;
            }
            
            //Check if this property is not a nullable type.
            if (!IsNullableType)
            {
                return objValue;
            }

            //Convert to it's underlaying type (non nullable type).
            NullableConverter nc = new NullableConverter(objValue.GetType());
            return nc.ConvertTo(objValue, nc.UnderlyingType);
        }

        /// <summary>
        /// This method will return DataTable type object contains collection of reference data for this property info/wrapper.
        /// 
        /// </summary>
        /// <returns></returns>
        public DataTable GetReferenceValue()
        {
            try
            {
                IList items = null;
                DataTable dTable = new DataTable(this.DisplayName);                

                if (!HasReferenceObject)
                {
                    return null;
                }

                if (!String.IsNullOrEmpty(refAttr.MethodName))
                {
                    if (refAttr.FacadeType == null)
                    {
                        refAttr.FacadeType = this.rootType;
                    }
                }
                else if (refAttr.Type == null)
                {
                    refAttr.Type = this.DataType;
                }

                //Get the collection.
                items = refAttr.GetValue();

                if (items==null || items.Count < 1)
                {
                    return dTable;
                }

                Type t = items[0].GetType();
                if (typeof(BOBase).IsAssignableFrom(t))
                {
                    PropertyScanner pScan = new PropertyScanner(t);
                    PropertyWrapper pName = null, pValue = null;
                    string displayName;
                    IList<PropertyWrapper> primaryProperties = pScan.GetPrimaryProperties();

                    if (primaryProperties.Count < 1)
                    {
                        throw new RWeb6Exception("Please spesify one or more property in " + t.Name + " as primary properties");
                    }

                    // Get the property to be displayed
                    if (!string.IsNullOrEmpty(refAttr.DisplayName))
                    {
                        displayName = refAttr.DisplayName;
                    }
                    else
                    {
                        displayName = dTable.Columns[0].ColumnName;
                    }

                    pName = pScan.GetProperty(displayName);
                    if (pName == null)
                    {
                        throw new Exception("Cannot find property: " + (refAttr.DisplayName ?? this.Key) + " in class type: " + t.Name);
                    }
                    if(!pName.IsPrimary)
                    {
                        throw new Exception("Property: " + pName.DisplayName + " is not a primary property");
                    }

                    dTable.Columns.Add(pName.DisplayName, pName.DataType);
                    foreach (PropertyWrapper pWrap in primaryProperties)
                    {
                        if (pName.DisplayName != pWrap.DisplayName)
                        {
                            dTable.Columns.Add(pWrap.DisplayName, pWrap.DataType);
                        }
                    }
                    
                    //Add one column to store the value with type of t.
                    dTable.Columns.Add(VALUE_COLUMN, t);
                    
                    if (!string.IsNullOrEmpty(refAttr.ValueName))
                    {
                        // Get the property as a value
                        pValue = pScan.GetProperty(refAttr.ValueName);
                        if (pValue == null)
                        {
                            throw new Exception("Cannot find property: " + refAttr.ValueName + " in class type: " + t.Name);
                        }
                    }

                    foreach (object obj in items)
                    {
                        DataRow dRow = dTable.NewRow();
                        foreach (PropertyWrapper pWrap in primaryProperties)
                        {
                            dRow[pWrap.DisplayName] = pWrap.GetValue(obj);
                        }
                        if (pValue != null)
                        {
                            //The value is retrieved from property
                            dRow[VALUE_COLUMN] = pValue.GetValue(obj);
                        }
                        else
                        {
                            //The value is the object itself
                            dRow[VALUE_COLUMN] = obj;
                        }
                        dTable.Rows.Add(dRow);
                    }
                }
                else if (typeof(KeyValuePair<object, object>).IsAssignableFrom(t))
                {
                    //Create custom columns to store the display and value with type of t.
                    KeyValuePair<object, object> m = (KeyValuePair<object, object>)items[0];
                    dTable.Columns.Add(this.DisplayName, m.Key.GetType());
                    dTable.Columns.Add(VALUE_COLUMN, m.Value.GetType());

                    foreach (KeyValuePair<object, object> obj in items)
                    {
                        DataRow dRow = dTable.NewRow();
                        dRow[this.DisplayName] = obj.Key;
                        dRow[VALUE_COLUMN] = obj.Value;
                        dTable.Rows.Add(dRow);
                    }
                }
                else
                {
                    //Create custom columns to store the display and value with type of t.
                    dTable.Columns.Add(this.DisplayName, t);
                    dTable.Columns.Add(VALUE_COLUMN, t);

                    foreach (object obj in items)
                    {
                        DataRow dRow = dTable.NewRow();
                        dRow[this.DisplayName] = obj;
                        dRow[VALUE_COLUMN] = obj;
                        dTable.Rows.Add(dRow);
                    }
                }
                //return dTable;
                return mergeColumns(dTable);
            }
            catch (Exception ex)
            {
                log.Error("Error when getting collection. Property: " + this.Key + " in Type: " + ParentType.Name + ". Message: " + ex.Message);
            }
            return null;
        }

        /// <summary>
        /// This method will merge multiple displayed columns in table with single displayed column.
        /// </summary>
        /// <param name="dTable"></param>
        /// <returns></returns>
        private DataTable mergeColumns(DataTable dTable)
        {
            if (dTable == null || dTable.Columns.Count < 3)
            {
                return dTable;
            }

            //Merged multiple displayed columns into single column
            string displayColumn = dTable.Columns[0].ColumnName;
            string valueColumn = VALUE_COLUMN;
            DataTable newTable = new DataTable(dTable.TableName);
            newTable.Columns.Add(displayColumn, typeof(string));
            newTable.Columns.Add(valueColumn, dTable.Columns[valueColumn].DataType);
            string separator = ", ";
            foreach (DataRow item in dTable.Rows)
            {
                DataRow row = newTable.NewRow();
                for (int i = 0; i < dTable.Columns.Count - 1; i++)
                {
                    row[displayColumn] += item[i].ToString() + separator;
                }

                while (row[displayColumn] != null && row[displayColumn].ToString().EndsWith(separator))
                {
                    row[displayColumn] = row[displayColumn].ToString().Substring(0, row[displayColumn].ToString().Length - separator.Length);
                }

                row[valueColumn] = item[valueColumn];
                newTable.Rows.Add(row);
            }
            return newTable;
        }


        private bool isNull(object value)
        {
            if (value == null)
            {
                return true;
            }

            if (value == DBNull.Value)
            {
                return true;
            }

            if (value.Equals(DateTime.MinValue))
            {
                return true;
            }

            return false;
        }

        public void SetValue(RWeb6.FW.Persistence.BOBase obj, object value)
        {
            if (!pInfo.CanWrite)
            {
                return;
            }

            if (IsReadOnly)
            {
                throw new Exception("Not allowable to update non this property");
            }

            PropertyInfo pi = PInfo;
            Object newObj = obj;
            Object newValue = null;

            if (!isNull(value))
            {
                newValue = value;
            }

            // Check if this property is type of quantity base.
            if (IsQuantityType)
            {
                QtyBase qtyObj = (QtyBase)pi.GetValue(newObj, null);

                // Check if the quantity type value is NULL.
                if (qtyObj == null)
                {
                    if (unitSystem == null)
                    {
                        throw new Exception("Unit System is NULL");
                    }

                    // Create a new quantity type object and set to this property.
                    qtyObj = (QtyBase)Activator.CreateInstance(pi.PropertyType);
                    pi.SetValue(newObj, qtyObj, null);
                    UnitSetter us = new UnitSetter(UnitSystem);
                    us.SetUnits(newObj);
                }

                // Set value to quantity type value
                string val = "0";
                if (newValue != null)
                {
                    val = newValue.ToString();
                }
                try
                {
                    qtyObj.SetValue(Double.Parse(val));
                }
                catch (InvalidCastException)
                {
                    log.Error("Error on setting property: " + pi.Name + " with value: " + val); 
                }                
                return;
            }

            //Check binding and get proper object for this property info                                    
            if (!String.IsNullOrEmpty(binding))
            {
                Object tempObj = newObj;
                foreach (string strBind in binding.Split(BINDING_SYMBOL))
                {
                    newObj = tempObj;
                    pi = tempObj.GetType().GetProperty(strBind);
                    if (pi == null)
                    {
                        throw new RWeb6.FW.Persistence.RWeb6Exception("Cannot find property " + strBind + " in object type of " + tempObj.GetType().Name);
                    }

                    tempObj = pi.GetValue(newObj, null);
                    if (tempObj == null)
                    {
                        //throw new Exception("Value of property : " + pi.Name + " is NULL");
                        // TODO: Handle this
                        return;
                    }
                }
                newObj = tempObj;
            }

            pi = pInfo;
            // Check if the value is in different type with the property
            if (newValue != null && pi.PropertyType.IsAssignableFrom(newValue.GetType()))
            {
                try
                {
                    //Try to convert the value
                    if (pi.PropertyType.IsEnum)
                    {                        
                        newValue = Enum.Parse(pi.PropertyType, newValue.ToString());
                    }
                    else
                    {
                      try
                      {
                        newValue = Convert.ChangeType(newValue, pi.PropertyType);
                      }
                      catch
                      {
                        //do nothing, maybe conversion not needed?
                      }
                    }
                    // Set value of the property
                    pi.SetValue(newObj, newValue, null);            

                }
                catch (Exception ex)
                {
                    throw new Exception("Cannot set the property " + pi.Name + " type of " + pi.PropertyType.Name + " with value type of " + newValue.GetType().Name,ex);                
                    //TODO: Handle this
                    //return;
                }
            }

        }

        public void SaveUnitPreference()
        {
            if (UnitPreference == null & !IsUnitPreferenceChanged)
            {
                return;
            }

            UnitFactory.SaveUnitPreference(UnitFactory.sessionKey, UnitPreference);

            oldUnitPref.ApiUnit = unitPreference.ApiUnit;
            oldUnitPref.MetricUnit = unitPreference.MetricUnit;
            oldUnitPref.ImperialUnit = unitPreference.ImperialUnit;
            oldUnitPref.CustomUnit = unitPreference.CustomUnit;
            oldUnitPref.InternalUnit = unitPreference.InternalUnit;

        }

        private PropertyInfo getProperty(string binding)
        {
            if (String.IsNullOrEmpty(binding))
            {
                return this.pInfo;
            }

            PropertyInfo pi = null;
            Type t = rootType;
            foreach (string strBind in binding.Split(BINDING_SYMBOL))
            {
                pi = t.GetProperty(strBind);
                if (pi == null)
                {
                    throw new RWeb6.FW.Persistence.RWeb6Exception("Cannot find property " + strBind + " in type of " + t.Name);
                }
                t = pInfo.PropertyType;
            }
            return pi;
        }

        public void RevertUnitPreferences()
        {
            if (UnitPreference == null & !IsUnitPreferenceChanged)
            {
                return;
            }

            unitPreference.ApiUnit = oldUnitPref.ApiUnit;
            unitPreference.MetricUnit = oldUnitPref.MetricUnit;
            unitPreference.ImperialUnit = oldUnitPref.ImperialUnit;
            unitPreference.CustomUnit = oldUnitPref.CustomUnit;
            unitPreference.InternalUnit = oldUnitPref.InternalUnit;
        }
       
        #endregion        
    }
}
