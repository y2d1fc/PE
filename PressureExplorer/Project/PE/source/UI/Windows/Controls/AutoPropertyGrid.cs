using System;
using System.Data;
using System.Windows.Forms;
using RWeb.Infrastructure.Interface;
using RWeb6.FW.AttributeHandler;
using PropertyGridEx;
using RWeb6.FW.Units;
using RWeb6.FW.Persistence;
using log4net;

namespace RWeb6.UI.Windows.Controls
{
    public partial class AutoPropertyGrid : UserControl
    {
        #region Events & Delegates

        public delegate void PropertyValueChanged(PropertyWrapper pWrap, Object objValue);
        public event PropertyValueChanged OnPropertyValuedChanged;

        #endregion

        #region Fields

        private BOBase dataSource = null;
        private UnitSystem unitSystem = null;
        private PropertyScanner propScan = null;
        private ObjectSaver objSaver = new ObjectSaver();
        private bool readOnly = false;
        private static ILog log = LogManager.GetLogger(typeof(AutoPropertyGrid));

        #endregion

        #region Constructor

        public AutoPropertyGrid()
        {
            InitializeComponent();
        }

        #endregion

        #region Properties

        public void SetUnitSystem(UnitSystem unitSystem)
        {
            if (this.unitSystem == unitSystem)
            {
                return;
            }
            this.unitSystem = unitSystem;
            initialize();
        }

        public void SetDataSource(BOBase dataSource)
        {            
            this.dataSource = dataSource;
            initialize();
        }

        public bool ReadOnly
        {
            get { return readOnly; }
            set 
            { 
                readOnly = value;
                setPropertyReadOnly();
            }
        }
       
        #endregion

        #region Methods

        private void setPropertyReadOnly()
        {
            foreach (CustomProperty p in propertyGrid.Item)
            {
                PropertyWrapper pWrap = getProperty(p.Name);
                if(pWrap==null)
                {
                    throw new RWeb6Exception("Cannot find property wrapper with name: " + p.Name);
                }
                if (readOnly || pWrap.IsReadOnly)
                {
                    p.IsReadOnly = true;
                }
                else
                {
                    p.IsReadOnly = false;
                }
            }
            propertyGrid.Refresh();
        }
        
        private void initialize()
        {
            //Clear all properties currently being shown in property grid.
            propertyGrid.ShowCustomProperties = true;
            propertyGrid.Item.Clear();

            if (dataSource == null)
            {                
                return;
            }

            if(unitSystem == null)
            {
                return;
            }

            try
            {                
                //Scan browsable properties in datasource.
                propScan = new PropertyScanner(dataSource.GetType());

                //Populate properties which will be shown in property grid
                foreach (PropertyWrapper pWrap in propScan.GetProperties())
                {
                    // Set current unit system.
                    pWrap.UnitSystem = unitSystem;

                    // Cretate custom property to be displayed in property grid
                    CustomProperty cProp = new CustomProperty();                                        
                    cProp.Name = getDisplayName(pWrap);
                    cProp.Category = pWrap.Category;
                    cProp.Description = pWrap.Description;
                    cProp.IsReadOnly = pWrap.IsReadOnly;                                        
                    if (pWrap.IsQuantityType)
                    {
                        cProp.DefaultType = typeof(double?);                        
                    }
                    else
                    {
                        cProp.DefaultType = pWrap.DataType;
                    }

                    if (pWrap.HasReferenceObject)
                    {
                        DataTable dTable = pWrap.GetReferenceValue();
                        if (dTable.Rows.Count > 1)
                        {                            
                            string displayColumn = dTable.Columns[0].ColumnName;
                            string valueColumn = PropertyWrapper.VALUE_COLUMN;                         
                            
                            cProp.DefaultType = null;
                            cProp.DisplayMember = displayColumn;
                            cProp.ValueMember = valueColumn;
                            cProp.Datasource = dTable;                            
                            
                            object value = getValue(pWrap);
                            foreach (DataRow item in dTable.Rows)
                            {
                                if (item[cProp.ValueMember] == value)
                                {
                                    cProp.Value = item[cProp.DisplayMember]; //Should set the value with the display name !!
                                    continue;
                                }                        
                            }                            
                        }
                    }
                    else
                    {
                        //Set the displayed value
                        cProp.Value = getValue(pWrap);
                    }

                    // Add to property grid.
                    propertyGrid.Item.Add(cProp);                    
                }
                // Show custom properties in property grid.
                propertyGrid.Refresh();
                log.Info("Set auto property grid with object type of " + dataSource.GetType().Name);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error when binding BOBase object to property grid. Message: " + ex.Message , "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }        

        private object getValue(PropertyWrapper pWrap)
        {
            try
            {
                Object objVal = pWrap.GetValue(dataSource);
                if (objVal == null)
                {
                    if (pWrap.UnderlayingType == typeof(DateTime))
                    {
                        return DateTime.MinValue;
                    }
                    //else
                    return String.Empty;
                }
                if (!pWrap.IsQuantityType)
                {
                    return objVal;
                }
                QtyBase qtyVal = objVal as QtyBase;
                if (qtyVal == null)
                {
                    return String.Empty;
                }                
                return qtyVal.GetValue().GetValueOrDefault();
            }
            catch (Exception ex)
            {
                return ex.Message;
            }            
        }
        
        private string getDisplayName(PropertyWrapper pWrap)
        {
            // This is the default display name
            string displayName = pWrap.DisplayName;

            // Check if this property is not a quantity type
            if (!pWrap.IsQuantityType)
            {
                return displayName;
            }
            
            // Get unit name from unit preference for this property
            string unitName = "";
            if (pWrap.Unit != null)
            {
                unitName = pWrap.Unit.UnitName;
            }

            // Check if the property has value
            Object value = pWrap.GetValue(dataSource);
            if (value != null)
            {
                // Get unit name from the value
                QtyBase qtyValue = (QtyBase)value;
                unitName = qtyValue.Unit.UnitName;
            }

            // Return name & unit
            return displayName + " (" + unitName + ")";
        }

        private PropertyWrapper getProperty(string displayName)
        {
            foreach (PropertyWrapper pWrap in propScan.GetProperties())
            {
                if (getDisplayName(pWrap) == displayName)
                {
                    return pWrap;
                }
            }
            return null;
        }

        private void PropertyValueChangedEvent(PropertyWrapper pWrap, Object objValue)
        {
            if (OnPropertyValuedChanged != null)
            {
                OnPropertyValuedChanged(pWrap, objValue);
            }
        }

        #endregion

        #region Handlers
        
        private void AutoPropertyGrid_Load(object sender, EventArgs e)
        {
            propertyGrid.PropertyValueChanged += new PropertyValueChangedEventHandler(propertyValueChanged);
        }

        private void propertyValueChanged(object s, PropertyValueChangedEventArgs e)
        {            
            PropertyWrapper pWrap = getProperty(e.ChangedItem.Label);
            if (pWrap == null)
            {
                throw new Exception("Cannot find property wrapper with display name & unit: " + e.ChangedItem.Label);
            }

            Object objValue = null;
            string _sessionKey = Guid.NewGuid().ToString();

            try
            {
              // Get changed value                
              objValue = getPropertyValue(e);

              //Set value the proper property.            
              pWrap.SetValue(dataSource, objValue);

              
              //Persist to database
              objSaver.Save(_sessionKey, dataSource);

              //Raise an property changed event
              PropertyValueChangedEvent(pWrap, objValue);
            }
            catch (Exception ex)
            {
              string message = "Error while updating property: " + pWrap.DisplayName + " with value: " + objValue + " data type: " + objValue.GetType().Name + ". Error Message: " + ex.Message;
              log.Error(message);
              MessageBox.Show(message, "Update Error");
            }
            finally
            {
              SessionManager.GetInstance().CloseSession(_sessionKey);

            }
        }

        // Get value from property in property grid
        private Object getPropertyValue(PropertyValueChangedEventArgs e)
        {            
            CustomProperty.CustomPropertyDescriptor cpd = e.ChangedItem.PropertyDescriptor as CustomProperty.CustomPropertyDescriptor;
            if (cpd == null)
            {
                return e.ChangedItem.Value;
            }

            CustomProperty cp = cpd.CustomProperty as CustomProperty;
            if (cp == null)
            {
                return e.ChangedItem.Value;
            }

            if (cp.Datasource == null && cp.Choices == null)
            {
                return e.ChangedItem.Value;
            }

            return cp.SelectedValue;
        }

        #endregion                   
    }
}