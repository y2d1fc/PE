using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;
using System.Data;
using System.Collections;
using RWeb6.FW.Persistence;
using System.ComponentModel;

namespace RWeb6.FW.AttributeHandler
{
    public class ReferenceAttribute : Attribute
    {
        #region Fields

        private MethodInfo mInfo;        
        private Object facadeObject;
        private Type facadeType;
        private string methodName = "";
        private string displayName;
        private string valueName;
        private bool allowOnAdd = true;        
        private bool allowOnEdit = true;                
        private Type type = null;

        #endregion

        #region Constructors

        public ReferenceAttribute()
        {

        }
        
        #endregion        

        #region Properties

        public Type FacadeType
        {
            get { return facadeType; }
            set { facadeType = value; }
        }

        public string MethodName
        {
            get { return methodName; }
            set { methodName = value; }
        }

        public Type Type
        {
            get { return type; }
            set { type = value; }
        }       

        public string DisplayName
        {
            get { return displayName; }
            set { displayName = value; }
        }

        public string ValueName
        {
            get { return valueName; }
            set { valueName = value; }
        }

        public bool AllowOnAdd
        {
            get { return allowOnAdd; }
            set { allowOnAdd = value; }
        }
        public bool AllowOnEdit
        {
            get { return allowOnEdit; }
            set { allowOnEdit = value; }
        }

        public bool IsNullableType(Type type)
        {            
            return (type.IsGenericType && type.GetGenericTypeDefinition().Equals(typeof(Nullable<>)));            
        }

        public Type GetUnderlayingType(Type type)
        {            
            if (!IsNullableType(type))
            {
                return type;
            }
            return new NullableConverter(type).UnderlyingType;            
        }

        #endregion

        #region Methods

        /// <summary>
        /// Use external method or automatically get the collection.
        /// </summary>
        /// <returns></returns>
        public IList GetValue()
        {
            if (facadeType != null && methodName != null)
            {
                //Get collection from a method
                if (facadeObject == null)
                {
                    facadeObject = Activator.CreateInstance(facadeType);
                }
                if (mInfo == null)
                {
                    mInfo = facadeType.GetMethod(methodName);
                }
                return (IList)mInfo.Invoke(facadeObject, null);
            }
            else if (Type != null)
            {
                Type t = GetUnderlayingType(Type);
                if (t.IsEnum)
                {
                    return Enum.GetValues(t);
                }
                else
                {
                  //Automatically load collection using NHibernate
                  string sessionKey = Guid.NewGuid().ToString();
                  CollectionLoader cl = new CollectionLoader();
                  IList result = cl.LoadCollection(sessionKey, t);
                  SessionManager.GetInstance().CloseSession(sessionKey);
                  return result;
                }
            }
            return null;
        }       

        #endregion
    }
}
