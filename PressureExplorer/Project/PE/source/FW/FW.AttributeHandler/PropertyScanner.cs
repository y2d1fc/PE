using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;
using System.Collections;
using System.Collections.Specialized;

namespace RWeb6.FW.AttributeHandler
{
    public class PropertyScanner
    {        
        #region Fields

        private Type rootType = null;
        //private Dictionary<Type, List<PropertyWrapper>> list = new Dictionary<Type, List<PropertyWrapper>>();
        private HybridDictionary list = new HybridDictionary();
        private IList<PropertyWrapper> properties = null;

        #endregion

        #region Constructor

        public PropertyScanner(Type rootType)
        {
            this.rootType = rootType;
            scan(rootType, "");
        }

        #endregion        

        #region Properties

        public Type RootType
        {
            get { return rootType; }
        }

        public bool IsAnyQuantityType
        {
            get
            {
                foreach (PropertyWrapper pWrap in GetProperties())
                {
                    if (pWrap.IsQuantityType)
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        #endregion

        #region Methods

        public PropertyWrapper GetProperty(string key)
        {
            foreach (PropertyWrapper pWrap in GetProperties())
            {
                if (pWrap.Key == key)
                {
                    return pWrap;
                }
            }
            return null;
        }

        public IList<PropertyWrapper> GetProperties()
        {
            if (properties == null)
            {
                properties = new List<PropertyWrapper>();
                IList<PropertyWrapper> cols = new List<PropertyWrapper>((IList<PropertyWrapper>)list[rootType]);
                while (cols.Count > 0)
                {
                    PropertyWrapper pWrap = cols[0];
                    if (pWrap.IsFollow && !pWrap.HasReferenceObject)
                    {
                        foreach (PropertyWrapper p in (IList<PropertyWrapper>)list[pWrap.DataType])
                        {
                            if (p.IsPrimary)
                            {
                                properties.Add(p);
                                continue;
                            }
                            else if (p.IsFollow)
                            {
                                cols.Add(p);
                            }
                        }
                    }
                    else
                    {
                        properties.Add(pWrap);
                    }

                    cols.RemoveAt(0);
                }
            }

            // Return properties
            return properties;
        }

        public IList<PropertyWrapper> GetPrimaryProperties()
        {
            IList<PropertyWrapper> list = new List<PropertyWrapper>();
            foreach (PropertyWrapper pWrap in GetProperties())
            {
                if (pWrap.IsPrimary)
                {
                    list.Add(pWrap);
                }
            }
            return list;
        }
        
        private void scan(Type type,string binding)
        {
            list[type] = new List<PropertyWrapper>();
            foreach (PropertyInfo pInfo in type.GetProperties())
            {
                PropertyWrapper pWrap = new PropertyWrapper(pInfo,binding,type,rootType);                
                // Check if the property is not browsable or an array
                if (!pWrap.IsBrowsable || pWrap.IsArray)
                {
                    continue;
                }
                if (pWrap.IsFollow && !list.Contains(pWrap.DataType))
                {
                    string newBinding = pWrap.Key;
                    if (!String.IsNullOrEmpty(pWrap.Binding))
                    {
                        newBinding = newBinding.Insert(0, pWrap.Binding + PropertyWrapper.BINDING_SYMBOL);
                    }                    
                    scan(pWrap.DataType,newBinding);
                }
                if (String.IsNullOrEmpty(binding) || pWrap.IsPrimary)
                {
                    ((IList<PropertyWrapper>)list[type]).Add(pWrap);
                }
            }            
        }
        
        #endregion

    }
}
