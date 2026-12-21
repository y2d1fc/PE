using System;
using System.ComponentModel;
using System.Reflection;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms;
using NHibernate.Util;

namespace RWeb6.FW.Persistence
{
    /// <summary>
    /// Base class for all business classes
    /// </summary>
    /// <remarks>
    /// 7 Dec 2005 : Originally created by DI
    /// </remarks>
    [Serializable]
    public abstract class BOBase : INotifyPropertyChanged, ICloneable //, ICustomTypeDescriptor
    {
        #region Event

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

        #region Utility

        protected void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        protected void LogPropertyChanged(string propertyName, object value)
        {
            //Logger.Instance().Log("Property " + propertyName + " was changed to " + value.ToString(), Logger.LogType.LogDebug, GetType());
        }

        /// <summary>
        /// Silently truncate a String if the value exceed maximum length
        /// </summary>
        /// <param name="text"></param>
        /// <param name="maxLength"></param>
        /// <returns></returns>
        protected static string StringTruncate(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            return StringHelper.Truncate(text, maxLength);
        }

        #endregion

        #region ICustomTypeDescriptor Members

        public AttributeCollection GetAttributes()
        {
            return TypeDescriptor.GetAttributes(this, true);
        }

        public string GetClassName()
        {
            return TypeDescriptor.GetClassName(this, true);
        }

        public string GetComponentName()
        {
            return TypeDescriptor.GetComponentName(this, true);
        }

        public TypeConverter GetConverter()
        {
            return TypeDescriptor.GetConverter(this, true);
        }

        public EventDescriptor GetDefaultEvent()
        {
            return TypeDescriptor.GetDefaultEvent(this, true);
        }

        public PropertyDescriptor GetDefaultProperty()
        {
            return TypeDescriptor.GetDefaultProperty(this, true);
        }

        public object GetEditor(Type editorBaseType)
        {
            return TypeDescriptor.GetEditor(this, editorBaseType, true);
        }

        public EventDescriptorCollection GetEvents(Attribute[] attributes)
        {
            return TypeDescriptor.GetEvents(this, attributes, true);
        }

        public EventDescriptorCollection GetEvents()
        {
            return TypeDescriptor.GetEvents(this, true);
        }

        public virtual PropertyDescriptorCollection GetProperties(Attribute[] attributes)
        {
            return TypeDescriptor.GetProperties(attributes);
        }

        public virtual PropertyDescriptorCollection GetProperties()
        {
            return TypeDescriptor.GetProperties(this);
        }

        public object GetPropertyOwner(PropertyDescriptor pd)
        {
            return this;
        }

        #endregion

        #region ICloneable Members

        protected string[] doNotCloneFields = new string[0];
        //protected string[] doNotCloneLWDFields = new string[0];

        public virtual object Clone()
        {

            //First we create an instance of this specific type.
            object newObject = Activator.CreateInstance(GetType(), true);

            //const BindingFlags flag = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

            ////We get the array of fields for the new type instance.
            //FieldInfo[] fields = this.GetType().GetFields(flag);

            // all fields including the base class's private fieldd!!
            Type ty = GetType();
            List<FieldInfo> fields = new List<FieldInfo>();
            fields.AddRange(ty.GetFields(BindingFlags.Public | BindingFlags.Instance));

            while (ty != null)
            {
                fields.AddRange(ty.GetFields(BindingFlags.NonPublic | BindingFlags.Instance));
                ty = ty.BaseType;
            }


            int i = 0;

            foreach (FieldInfo fi in fields)
            {
                //string a = "";
                //if (i == 33)
                //    a = "Ok";

                //Don't clone event handler
                if (fi.FieldType.BaseType != null && fi.FieldType.BaseType == typeof(MulticastDelegate))
                {
                    i++;
                    continue;
                }

                //We query if the fiels support the ICloneable interface.
                Type ICloneType = fi.FieldType.
                            GetInterface("ICloneable", true);

                //YFC 20260403 == Add Filter untuk LWD
                if (ICloneType != null && (!stringInCollection(doNotCloneFields, fi.Name)) ) // || !stringInCollection(doNotCloneLWDFields, fi.Name)))
                {
                    //Getting the ICloneable interface from the object.

                    ICloneable IClone = (ICloneable)fi.GetValue(this);

                    //We use the clone method to set the new value to the field.
                    if (IClone != null)
                        fields[i].SetValue(newObject, IClone.Clone());
                }
                else
                {
                    // If the field doesn't support the ICloneable 
                    // interface then just set it.

                    //do not copy ID
                    if (fields[i].Name != "id")
                    {
                        // if  the field type implements IList and is not cloneable, create a new List for this field
                        if (typeof(IList).IsAssignableFrom(fi.FieldType))
                            fields[i].SetValue(newObject, new ArrayList((ICollection)fi.GetValue(this)));
                        else
                            fields[i].SetValue(newObject, fi.GetValue(this));
                    }
                }

                //Now we check if the object support the 
                //IEnumerable interface, so if it does
                //we need to enumerate all its items and check if 
                //they support the ICloneable interface.
                bool IsEnumerable = typeof(IEnumerable).IsAssignableFrom(fi.FieldType);

                if (IsEnumerable)
                {
                    //Get the IEnumerable interface from the field.

                    IEnumerable IEnum = (IEnumerable)fi.GetValue(this);

                    //This version support the IList and the 

                    //IDictionary interfaces to iterate on collections.

                    //Type IListType = fi.FieldType.GetInterface
                    //                    ("IList", true);
                    //Type IDicType = fi.FieldType.GetInterface
                    //                    ("IDictionary", true);

                    bool isList = typeof(IList).IsAssignableFrom(fi.FieldType);
                    bool isDictionary = typeof(IDictionary).IsAssignableFrom(fi.FieldType);

                    int j = 0;
                    if (isList)
                    {
                        //Getting the IList interface.

                        IList list = (IList)fields[i].GetValue(newObject);

                        foreach (object obj in IEnum)
                        {
                            //Checking to see if the current item 
                            //support the ICloneable interface.
                            bool isCloneable = typeof(ICloneable).IsAssignableFrom(obj.GetType());

                            if (isCloneable)
                            {
                                //If it does support the ICloneable interface, 
                                //we use it to set the clone of
                                //the object in the list.

                                ICloneable clone = (ICloneable)obj;

                                list[j] = clone.Clone();
                            }

                            //NOTE: If the item in the list is not 
                            //support the ICloneable interface then in the 
                            //cloned list this item will be the same 
                            //item as in the original list
                            //(as long as this type is a reference type).
                            j++;
                        }
                    }
                    else if (isDictionary)
                    {
                        //Getting the dictionary interface.

                        IDictionary dic = (IDictionary)fields[i].
                                            GetValue(newObject);
                        j = 0;

                        foreach (DictionaryEntry de in IEnum)
                        {
                            //Checking to see if the item 

                            //support the ICloneable interface.

                            bool isCloneable = typeof(ICloneable).IsAssignableFrom(de.GetType());

                            if (isCloneable)
                            {
                                ICloneable clone = (ICloneable)de.Value;

                                dic[de.Key] = clone.Clone();
                            }
                            j++;
                        }
                    }
                }
                i++;
            }
            return newObject;
        }

        private bool stringInCollection(string[] collection, string str)
        {
            foreach (string s in collection)
            {
                if (s == str)
                    return true;
            }

            return false;
        }

        #endregion

    }
}
