using System;
using System.Collections.Generic;
using System.Collections;
using System.Reflection;

using RWeb6.FW.Persistence;
using Microsoft.Practices.CompositeUI;
using RWeb.Infrastructure.Interface.Services;
using RWeb.Infrastructure.Interface;


namespace RWeb.Infrastructure.Module
{
    [Service(typeof(IBridgeService))]
    public class BridgeService : IBridgeService
    {
        #region private member
        private Dictionary<Type, Dictionary<string, IBridge>> bridgeDictionary = new Dictionary<Type, Dictionary<string, IBridge>>();

        # endregion

        # region constructor
        public BridgeService()
        {
        }
        #endregion

        #region IBridge Members

        //Registration Methods

        //1. Register a whole assembly
        public void RegisterAssembly(Assembly ass)
        {
            // get all BOBase object.
            IList types = AssemblyScanner.Scan(typeof(BOBase), ass);
            foreach (Type type in types)
            {
                foreach (PropertyInfo propInfo in type.GetProperties())
                {
                    BridgeAttribute[] attr = (BridgeAttribute[])propInfo.GetCustomAttributes(typeof(BridgeAttribute), false);
                    if (attr.Length > 0)
                    {
                        // construct bridge
                        IBridge b = new Bridge(propInfo.PropertyType, type, propInfo.Name, attr[0].PropertyName);
                        AddBridge(b);
                    }
                }
            }
        }

        //2. Add a single Bridge
        public void AddBridge(IBridge bridge)
        {
            //First add this type if it is new
            Type type = bridge.Parent;
            Dictionary<string, IBridge> dictionary = GetDictionary(type);

            //Now add this bridge to ALL the types that it applies to
            foreach (Type t in bridgeDictionary.Keys)
            {
                if (type.IsAssignableFrom(t))  //TODO: Right way round?
                {
                    Dictionary<String, IBridge> addDict = bridgeDictionary[t];
                    if (addDict.ContainsKey(bridge.ParentCollectionName))
                    {
                        throw new RWeb6Exception("Bridge already exists: " + bridge.ToString());
                    }
                    IBridge addBridge = new Bridge(t, bridge.Child, bridge.ForeignKeyName, bridge.ParentCollectionName);
                    addDict.Add(bridge.ParentCollectionName, addBridge);
                }
            }
        }

        //Query Methods

        //3. Get all Bridges for a type
        public IList<IBridge> GetBridges(Type type)
        {
            Dictionary<String, IBridge> dictionary = GetDictionary(type);
            IList<IBridge> bridges = new List<IBridge>();
            foreach (String s in dictionary.Keys)
            {
                bridges.Add(dictionary[s]);
            }
            return bridges;
        }
                
        //4. HasBridges
        public bool HasBridges(Type type)
        {
            Dictionary<String, IBridge> dictionary = GetDictionary(type);
            return dictionary.Count > 0;
        }


        //5. Get a named bridge
        public IBridge GetBridge(Type type, string propertyName)
        {
            Dictionary<string, IBridge> dictionary = GetDictionary(type);
            return dictionary[propertyName];
        }

        #endregion

        #region Private Methods
        private Dictionary<String, IBridge> GetDictionary(Type type)
        {
            //Add this type if not registered
            if (!bridgeDictionary.ContainsKey(type))
            {
                //Make a new dictionary
                Dictionary<String, IBridge> dictionary = new Dictionary<string, IBridge>();

                //Add any existing bridges that apply to the new type
                foreach (Type t in bridgeDictionary.Keys)
                {
                    if (t.IsAssignableFrom(type))//TODO: Right way around?
                    {
                        Dictionary<String, IBridge> addDict = bridgeDictionary[t];
                        foreach (String s in addDict.Keys)
                        {
                            IBridge bridge = addDict[s];
                            IBridge addBridge = new Bridge(type, bridge.Child, bridge.ForeignKeyName, bridge.ParentCollectionName);
                            dictionary.Add(s, addBridge);
                        }
                    }
                }

                //Add it to the master dictionary
                bridgeDictionary[type] = dictionary;
            }

            //Now we can return the dictionary
            return bridgeDictionary[type];
        }
        #endregion
    }

}
