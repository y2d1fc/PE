using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using RWeb6.FW.Persistence;

namespace RWeb6.FW.Administration
{
    public class ObjectMap
    {
        public ObjectMap()
        {

        }

        private Dictionary<Type, Dictionary<string, Bridge>> map;
        public Dictionary<Type, Dictionary<string, Bridge>> Map
        {
            get
            {
                if (map == null)
                {
                    map = new Dictionary<Type, Dictionary<string, Bridge>>();
                }
                return map;
            }
        }

        public IList GetResult<T>(string bridgeProperty, T parentObject)
        {
            // Search within the dictionary
            if (Map[typeof(T)].ContainsKey(bridgeProperty))
            {
                CollectionLoader cl = new CollectionLoader();
                return cl.LoadCollection(Map[typeof(T)][bridgeProperty].Child, Map[typeof(T)][bridgeProperty].ForeignKeyName, parentObject);
            }
            else
            { return null; }
        }
    }
}
