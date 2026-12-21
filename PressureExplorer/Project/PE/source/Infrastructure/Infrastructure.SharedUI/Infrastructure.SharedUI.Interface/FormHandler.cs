using System;
using System.Collections.Generic;
using System.Windows.Forms;
using RWeb.Infrastructure.Interface;
using RWeb6.FW.AttributeHandler;
using RWeb6.FW.Units;
using Infragistics.Win.UltraWinEditors;
using Infragistics.Win.Misc;
using RWeb6.FW.Persistence;

namespace RWeb.Infrastructure.SharedUI.Interface
{
    public class FormHandler
    {
        #region Fields

        private PropertyScanner pScan = null;
        private List<Control> controlCols = new List<Control>();

        #endregion

        #region Constructor

        public FormHandler(Type type, Control rootControl)
        {
             pScan = new PropertyScanner(type);
            scanControls(rootControl);
        }

        #endregion        

        #region Methods

        public void SetValueToObject(BOBase obj, Control c, string strTag)
        {
            try
            {
                PropertyWrapper pWrap = pScan.GetProperty(strTag);
                if (pWrap == null)
                {
                    throw new Exception("Cannot find property with name: " + strTag + " in type of " + pScan.RootType.Name);
                }
                Object value = GetValueFromControl(c);
                pWrap.SetValue(obj, value);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error when setting value or label: " + c.Name + " . Message: " + ex.Message);
            }
        }

        public object GetValueFromControl(Control c)
        {
            UltraNumericEditor numEdit = c as UltraNumericEditor;
            if (numEdit != null)
            {
                return numEdit.Value;
            }
            throw new Exception("Unidentified control type: " + c.Name);
        }

        public Object GetValue(BOBase obj, string propertyName)
        {
            PropertyWrapper pWrap = pScan.GetProperty(propertyName);
            if (pWrap == null)
            {
                throw new Exception("Property with name " + propertyName + " is not exist or not browsable");
            }
            return pWrap.GetValue(obj);
        }

        public string GetDisplayNameWithUnit(BOBase obj, string propertyName)
        {
            PropertyWrapper pWrap = pScan.GetProperty(propertyName);
            if (pWrap == null)
            {
                throw new Exception("Property with name " + propertyName + " is not exist or not browsable");
            }
            return pWrap.GetDisplayNameWithUnit(obj);
        }

        public void SetUnitSystem(UnitSystem unitSystem)
        {
            foreach (PropertyWrapper pWrap in pScan.GetProperties())
            {
                pWrap.UnitSystem = unitSystem;
            }
        }

        private void scanControls(Control rootControl)
        {            
            IList<Control> temps = new List<Control>();
            foreach (Control c in rootControl.Controls)
            {
                temps.Add(c);
            }

            while (temps.Count > 0)
            {
                Control c = temps[0];
                if (!string.IsNullOrEmpty(c.Tag as string))
                {
                    controlCols.Add(c);
                }
                else
                {
                    foreach (Control ctr in c.Controls)
                    {
                        temps.Add(ctr);
                    }
                }
                temps.Remove(c);
            }            
        }

        public void SetControlValues(BOBase obj)
        {
            foreach (Control c in controlCols)
            {
                try
                {
                    PropertyWrapper pWrap = pScan.GetProperty(c.Tag.ToString().Trim());
                    if (pWrap == null)
                    {
                        throw new Exception("Cannot find property with name: " + c.Tag + " in type of " + pScan.RootType.Name);
                    }
                    UltraLabel label = c as UltraLabel;
                    if (label is UltraLabel)
                    {
                        continue;
                    }
                    
                    Object value = pWrap.GetValue(obj);
                    SetControlValue(c, value);                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error when setting value or label: " + c.Name + " . Message: " + ex.Message);
                }
            }
        }

        public void SetControlValue(Control c, Object value)
        {
            QtyBase qtyValue = value as QtyBase;
            if (qtyValue != null)
            {
                value = qtyValue.Value;
            }

            UltraTextEditor textEdit = c as UltraTextEditor;
            if (textEdit != null)
            {
                if (value != null)
                {
                    textEdit.Text = value.ToString();
                }
                else
                {
                    textEdit.Text = string.Empty;
                }
                return;
            }

            UltraNumericEditor numEdit = c as UltraNumericEditor;
            if (numEdit != null)
            {
                numEdit.Value = value;
                return;
            }

            UltraCurrencyEditor curEdit = c as UltraCurrencyEditor;
            if (curEdit != null)
            {
                curEdit.Value = decimal.Parse(value.ToString());
                return;
            }

            UltraDateTimeEditor dateEdit = c as UltraDateTimeEditor;
            if (dateEdit != null)
            {
                if (value != null)
                {
                    dateEdit.DateTime = (DateTime)value;
                }
                else
                {
                    dateEdit.Value = null;
                }
                return;
            }

            UltraCheckEditor checkEdit = c as UltraCheckEditor;
            if (checkEdit != null)
            {
                checkEdit.Checked = (bool)value;
                return;
            }

            throw new Exception("Cannot handle control: " + c.Name + " with type of: " + c.GetType().Name);
        }

        public void SetLabelTexts(BOBase obj)
        {
            foreach (Control c in controlCols)
            {
                try
                {
                    PropertyWrapper pWrap = pScan.GetProperty(c.Tag.ToString().Trim());
                    if (pWrap == null)
                    {
                        throw new Exception("Cannot find property with name: " + c.Tag + " in type of " + pScan.RootType.Name);
                    }
                    UltraLabel label = c as UltraLabel;
                    if (label != null)
                    {
                        label.Text = pWrap.GetDisplayNameWithUnit(obj).Trim() + " : ";
                    }                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error when setting label: " + c.Name + " . Message: " + ex.Message);
                }
            }
        }

        public void SetValueToObject(BOBase obj)
        {                        
            foreach (Control c in controlCols)
            {
                try
                {
                    PropertyWrapper pWrap = pScan.GetProperty(c.Tag.ToString().Trim());
                    if (pWrap == null)
                    {
                        throw new Exception("Cannot find property with name: " + c.Tag + " in type of " + pScan.RootType.Name);
                    }                    
                    if (c is UltraLabel)
                    {
                        continue;
                    }
                    Object value = getValueFromControl(c);
                    pWrap.SetValue(obj, value);
                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error when setting value or label: " + c.Name + " . Message: " + ex.Message);
                }
            }
        }

        private object getValueFromControl(Control c)
        {
            UltraTextEditor textEdit = c as UltraTextEditor;
            if (textEdit != null)
            {
                return textEdit.Text;
            }

            UltraNumericEditor numEdit = c as UltraNumericEditor;
            if (numEdit != null)
            {
                return numEdit.Value;
            }

            UltraCurrencyEditor curEdit = c as UltraCurrencyEditor;
            if (curEdit != null)
            {
                return curEdit.Value;
            }

            UltraDateTimeEditor dateEdit = c as UltraDateTimeEditor;
            if (dateEdit != null)
            {
                if (dateEdit.DateTime == dateEdit.MinDate)
                {
                    return null;
                }
                return dateEdit.DateTime;
            }

            UltraCheckEditor checkEdit = c as UltraCheckEditor;
            if (checkEdit != null)
            {
                return checkEdit.Checked;
            }

            throw new Exception("Unidentified control type: " + c.Name);
        }

        public void SetControlState(Mode state)
        {
            bool isReadonly = true;
            if (state == Mode.Edit)
            {
                isReadonly = false;
            }            

            foreach (Control c in controlCols)
            {
                if (c is UltraLabel)
                {
                    continue;
                }

                UltraTextEditor textEdit = c as UltraTextEditor;
                if (textEdit != null)
                {
                    textEdit.ReadOnly = isReadonly;
                    continue;
                }

                UltraNumericEditor numEdit = c as UltraNumericEditor;
                if (numEdit != null)
                {
                    numEdit.ReadOnly = isReadonly;
                    continue;
                }

                UltraCurrencyEditor curEdit = c as UltraCurrencyEditor;
                if (curEdit != null)
                {
                    curEdit.ReadOnly = isReadonly;
                    continue;
                }

                ICustomControl customEditor = c as ICustomControl;
                if (customEditor != null)
                {
                    customEditor.ReadOnly = isReadonly;
                    continue;
                }

                UltraCheckEditor checkEdit = c as UltraCheckEditor;
                if (checkEdit != null)
                {
                    checkEdit.Enabled = !isReadonly;
                    continue;
                }
            }            
        }

        #endregion
    }

}
