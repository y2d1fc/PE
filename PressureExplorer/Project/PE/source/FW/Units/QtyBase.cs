using System;
using System.ComponentModel;
using log4net;
using RWeb6.FW.Persistence;

namespace RWeb6.FW.Units
{
    /// <summary>
    /// Represents a base class for all measurement class (ex: length, temperature, etc.).
    /// </summary>
    [TypeConverter(typeof(QtyConverter)), Serializable]
    public abstract class QtyBase : ICloneable, IFormattable
    {
        #region Logging

        private static ILog logger = LogManager.GetLogger(typeof(QtyBase));
      
        #endregion

        #region Event and delegate

        public delegate void UnitChangedEventHandler(object sender, UnitChangedEventArgs e);
        public event UnitChangedEventHandler UnitChanged;
        public delegate void ValueChangedEventHandler(object sender, ValueChangedEventArgs e);
        public event ValueChangedEventHandler ValueChanged;

        #endregion

        #region Protected members

        protected double? siValue;
        protected UnitPreference unitPreference;

        #endregion

        #region Private members

        //the unit should not be created right now, It shoud be constructed by NHibernate
        private Unit unit;  //= new Unit();

        #endregion

        #region Constructor

        protected QtyBase()
        {
        }

        #endregion

        #region Accessors

        public double? Value
        {
            get 
            { 
                return GetValue(); 
            }
            set 
            { 
                SetValue(value); 
            }
        }

        public virtual double? SIValue
        {
            get { return siValue; }
            set
            {
                if (siValue != value)
                {
                    double? old = siValue;
                    siValue = value;
                    OnValueChanged(old, siValue);
                }
            }
        }

        public UnitPreference UnitPreference
        {
            get { return unitPreference; }
            set { unitPreference = value; }
        }

        public Unit Unit
        {
            get { return unit; }
            set
            {
                if (unit != value)
                {
                    Unit old = unit;
                    unit = value;
                    OnUnitChanged(old, unit);
                }
            }
        }

        #endregion

        #region Get and set value

        /// <summary>
        /// Return value in current unit.
        /// </summary>
        /// <returns></returns>
        public virtual double? GetValue()
        {
            return unit.FromSI(siValue);
        }

        /// <summary>
        /// Return value in a certain unit
        /// </summary>
        /// <param name="unitName"></param>
        /// <returns></returns>
        public virtual double? GetValue(string unitName)
        {
            Unit unit = UnitFactory.CreateUnit(unitName);
            return unit.FromSI(siValue);
        }

        /// <summary>
        /// Return value in certain unit
        /// </summary>
        /// <param name="unit"></param>
        /// <returns></returns>
        public virtual double? GetValue(Unit unit)
        {
            return unit.FromSI(siValue);
        }

        /// <summary>
        /// Set value in certain unit name
        /// </summary>
        /// <param name="value"></param>
        /// <param name="unitName"></param>
        public virtual void SetValue(double? value, string unitName)
        {
            Unit unit = UnitFactory.CreateUnit(unitName);
            SetValue(value, unit);
        }

        /// <summary>
        /// Set value in the current unit system.
        /// </summary>
        /// <param name="value"></param>
        public virtual void SetValue(double? value)
        {
            SetValue(value, unit);
        }

        /// <summary>
        /// Set value in certain unit name.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="unitName"></param>
        public virtual void SetValue(string value, string unitName)
        {
            Unit unit = UnitFactory.CreateUnit(unitName);
            double? val = double.Parse(value);
            SetValue(val, unit);
        }

        /// <summary>
        /// Set value in certain unit.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="unit"></param>
        public virtual void SetValue(double? value, Unit unit)
        {
            if (unit == null)
            {
                throw new RWeb6Exception("Unit cannot be null.");
            }

            double? newSIValue = unit.ToSI(value);
            if (newSIValue != siValue)
            {
                SIValue = newSIValue;
            }
        }

        #endregion

        #region QtyBase arithmetic

        public void Add(QtyBase obj)
        {
            if (obj.Unit.UnitCategory.ID != unit.UnitCategory.ID)
            {
                throw new RWeb6Exception("Cannot perform addition - different unit type.");
            }

            double? old = siValue;
            siValue += obj.SIValue;
            OnValueChanged(old, siValue);
        }

        public void Substract(QtyBase obj)
        {
            if (obj.Unit.UnitCategory.ID != unit.UnitCategory.ID)
            {
                throw new RWeb6Exception("Cannot perform substraction - different unit type.");
            }

            double? old = siValue;
            siValue -= obj.SIValue;
            OnValueChanged(old, siValue);
        }


        #endregion

        #region Operator overload

        public static QtyBase operator +(QtyBase q1, QtyBase q2)
        {
            if (q1.Unit.UnitCategory.ID != q2.Unit.UnitCategory.ID)
            {
                throw new RWeb6Exception("Cannot perform addition - different unit type.");
            }

            q1.SIValue += q2.SIValue;
            return q1;
        }

        public static QtyBase operator -(QtyBase q1, QtyBase q2)
        {
            if (q1.Unit.UnitCategory.ID != q2.Unit.UnitCategory.ID)
            {
                throw new RWeb6Exception("Cannot perform addition - different unit type.");
            }

            q1.SIValue -= q2.SIValue;
            return q1;
        }

        #endregion

        #region ICloneable Members

        /// <summary>
        /// Return a cloned object of this type.
        /// </summary>
        /// <returns></returns>
        public object Clone()
        {
            // All members must be serializable????

            //// serialize this object to memory stream
            //MemoryStream ms = new MemoryStream();
            //BinaryFormatter bf = new BinaryFormatter();
            //bf.Serialize(ms, this);
            //ms.Position = 0;

            //// deserialize from memory stream to new object and return
            //QtyBase clonedObject = (QtyBase) bf.Deserialize(ms);
            //return clonedObject;

            QtyBase newObj = (QtyBase)Activator.CreateInstance(GetType(), true);
            newObj.SIValue = SIValue;

            if (Unit != null)
                newObj.Unit = (Unit)Unit.Clone();
            if (UnitPreference != null)
                newObj.UnitPreference = (UnitPreference)UnitPreference.Clone();

            return newObj;
        }

        #endregion

        #region IFormattable Members

        public string ToString(string format, IFormatProvider formatProvider)
        {
            if (siValue.HasValue)
            {
                //return this.GetValue().ToString(format, formatProvider);
                string stringValue = GetValue().ToString();
                if (formatProvider != null)
                    return string.Format(formatProvider, format, stringValue);

                return ToString();
            }
            return string.Empty;
        }

        #endregion

        #region Event broadcaster

        protected void OnUnitChanged(Unit oldUnit, Unit newUnit)
        {
            if (UnitChanged != null)
            {
                UnitChanged(this, new UnitChangedEventArgs(oldUnit, newUnit));
            }
        }

        protected void OnValueChanged(double? oldValue, double? newValue)
        {
            //Logger.Instance().Log("Value changed from " + oldValue + " to " + newValue + (unit == null ? "" : unit.UnitName), Logger.LogType.LogDebug, GetType());
            logger.Debug("Value changed from " + oldValue + " to " + newValue + (unit == null ? "" : unit.UnitName));
            
            if (ValueChanged != null)
            {
                ValueChanged(this, new ValueChangedEventArgs(oldValue, newValue));
            }
        }

        #endregion

        public override string ToString()
        {
            if (siValue.HasValue)
            {
                return GetValue().Value.ToString("0.00");
            }
            return string.Empty;
        }
    }
}
