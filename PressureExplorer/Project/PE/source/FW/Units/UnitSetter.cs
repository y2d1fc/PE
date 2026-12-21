using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using RWeb.Infrastructure.Interface;
using RWeb6.FW.Persistence;
using System.Windows.Forms;

namespace RWeb6.FW.Units
{
    /// <summary>
    /// Represents a unit setter for business object.
    /// </summary>
    public class UnitSetter
    {
        #region Private members

        private static Hashtable typePreferences = new Hashtable();//<Type, Hashtable<PropertyInfo,UnitPreference>>

        private static readonly Dictionary<PropertyInfo, UnitPreference> propertyUnitPreference
            = new Dictionary<PropertyInfo, UnitPreference>();  //Cache for UnitPreference

        private Hashtable typeUnits = new Hashtable();//<Type,Hashtable<PropertyInfo,Unit>>, Can't be static
        private readonly UnitSystem unitSystem;

        #endregion


        #region Constructor

        public UnitSetter(UnitSystem unitSystem)
        {
            this.unitSystem = unitSystem;
        }

        #endregion

        #region Public members

        /// <summary>
        /// Set correct unit for all properties of an object which return a QtyBase.
        /// </summary>
        /// <param name="obj"></param>
        public void SetUnits(object obj)
        {
            if (obj == null)
            {
                return;
            }

            int i = 0;
            Hashtable units = getTypeUnits(obj.GetType());
            foreach (PropertyInfo p in units.Keys)
            {
                //if (p.Name == "EmwHydrostaticAfterPsia")
                //    MessageBox.Show(p.Name + ", Count Ke:" + i.ToString());

                if (p.Name == "EmwFsip" || p.Name == "EmwHydrostaticAfterPsia" || p.Name == "EmwHydrostaticAfterPsig" || p.Name == "EmwHydrostaticBeforePsia" || p.Name == "EmwHydrostaticBeforePsig")
                {
                }
                else
                {
                    object val = p.GetValue(obj, null);
                    if (val != null)
                    {
                        QtyBase q = (QtyBase)val;
                        q.Unit = (Unit)units[p];
                    }
                    else // since NHibernate doesn't gracefully instantiate QtyBase class if the value is null, we must do it ourself
                    {
                        val = Activator.CreateInstance(p.PropertyType);
                        ((QtyBase)val).Unit = (Unit)units[p]; //TODO: get unit from unit preference???
                        p.SetValue(obj, val, null);
                    }
                }
                
                
                i += 1;
            }
        }

        public static UnitPreference GetUnitPreference(PropertyInfo propertyInfo)
        {
            if (!propertyUnitPreference.ContainsKey(propertyInfo))
            {
                propertyUnitPreference[propertyInfo] = UnitFactory.CreateUnitPreference(UnitFactory.sessionKey, propertyInfo);
            }
            return propertyUnitPreference[propertyInfo];
        }

        #endregion

        #region Private members

        /// <summary>
        /// Returns all Unit required by a class type.
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private Hashtable getTypeUnits(Type type)
        {
            if (typeUnits[type] == null)
            {
                Hashtable units = new Hashtable();
                Hashtable prefs = getTypePreferences(type);
                foreach (PropertyInfo p in prefs.Keys)
                {
                    UnitPreference up = (UnitPreference)prefs[p];
                    if (up != null)
                    {
                        units.Add(p, up.GetUnit(unitSystem));

                    }
                    /*else
                    {
                        //skip unit preferences since units like Longitude and Latitide does not have unit preference.
                        //uncomment following line to debug unit preferences settings/configuration.
                        //throw new UnitPreferenceNotFoundException(p);
                    }*/
                }
                typeUnits.Add(type, units);
            }
            return (Hashtable)typeUnits[type];
        }

        /// <summary>
        /// Returns all UnitPreference required by a class type.
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private static Hashtable getTypePreferences(Type type)
        {
            if (typePreferences[type] == null)
            {
                Hashtable prefs = new Hashtable();

                foreach (PropertyInfo p in type.GetProperties())
                {
                    if (p != null)
                    {
                        if (typeof(QtyBase).IsAssignableFrom(p.PropertyType))
                        {
                            if (!propertyUnitPreference.ContainsKey(p))
                            {
                                propertyUnitPreference[p] = UnitFactory.CreateUnitPreference(UnitFactory.sessionKey, p);
                            }

                            //IList units = unitPreference.UnitCategory.Units;// init lazy load,TODO??

                            prefs.Add(p, propertyUnitPreference[p]);
                        }
                    }
                }

                typePreferences.Add(type, prefs);

            }//end if
            return (Hashtable)typePreferences[type];
        }

        #endregion
    }
}
