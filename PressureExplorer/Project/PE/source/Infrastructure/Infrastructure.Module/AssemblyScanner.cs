using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.IO;
using RWeb6.FW.Persistence;

namespace RWeb.Infrastructure.Module
{
    public class AssemblyScanner
    {
        #region Methods

        public static IList Scan(Type searchType, Assembly targetAssembly)
        {
            Type[] types = null;
            try
            {
                types = targetAssembly.GetTypes();
            }
            catch (System.Reflection.ReflectionTypeLoadException ex)
            {
                types = ex.Types;
            }
            return getObjects(searchType, targetAssembly.GetTypes());
        }

        private static IList getObjects(Type searchType, Type[] fromTypes)
        {
            IList typeList = new ArrayList();
            foreach (Type resType in fromTypes)
            {
                if (resType != null && resType.IsClass && !resType.IsAbstract)
                {
                    if (searchType.IsInterface)
                    {
                        if (resType.GetInterface(searchType.Name) == null)
                        {
                            continue;
                        }
                        //typeList.Add(System.Activator.CreateInstance(resType));
                        typeList.Add(resType);
                    }
                    else
                    {
                        if (resType.FullName == searchType.FullName)
                        {
                            //typeList.Add(System.Activator.CreateInstance(resType));
                            typeList.Add(resType);
                        }
                        else
                        {
                            if (resType.IsSubclassOf(searchType))
                            {
                                //typeList.Add(System.Activator.CreateInstance(resType));
                                typeList.Add(resType);
                            }
                        }
                    }
                }
            }
            return typeList;
        }

        public static object CreateInstance(string assemblyName, string className, string interfaceName)
        {
            Assembly asm = null;

            try
            {
                
                asm = Assembly.LoadFrom(string.Format(AppDomain.CurrentDomain.BaseDirectory+"\\{0}",assemblyName));
            }
            catch (FileNotFoundException ex)
            {
                throw new RWeb6Exception(string.Format("Assembly {0} not found in the Application folder!", assemblyName), ex);
            }
            catch
            {
                throw;
            }

            Type dynamicType = null;

            if (!String.IsNullOrEmpty(className)) dynamicType = asm.GetType(className, false, false);

            if (dynamicType == null)
            {
                Type[] arrType = asm.GetTypes();

                foreach (Type type in arrType)
                {
                    if (type.GetInterface(interfaceName) != null)
                    {
                        dynamicType = type;
                        break;
                    }
                }
            }

            if (dynamicType != null)
                return Activator.CreateInstance(dynamicType);
            else
                throw new RWeb6Exception(string.Format("Assembly {0} does not contain {1} interface!", assemblyName, interfaceName));
        }


        #endregion
    }
}