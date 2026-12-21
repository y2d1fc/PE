using System;
using System.Collections.Generic;
using System.Drawing;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using FW.Persistence.Interface;
using Infragistics.Win;
using Infragistics.Win.UltraWinDataSource;
using Infragistics.Win.UltraWinGrid;
using Infragistics.Win.UltraWinEditors;
using Infragistics.Win.UltraWinToolbars;
using RWeb.Infrastructure.Interface;
using RWeb.Infrastructure.SharedUI.Interface;
using RWeb6.UI.Windows.Base;
using RWeb6.FW.Units;
using RWeb6.FW.Persistence;
using RWeb6.FW.AttributeHandler;
using log4net;

namespace RWeb6.UI.Windows.Controls
{
    public partial class RWebDataGrid : UserControl
    {
        #region Constants for UltraToolbar

        private const string ToolKeyColumnContextMenu = "ColumnContextMenu";
        private const string ToolKeyFieldChooser = "Field Chooser";
        private const string ToolKeyRemoveThisColumn = "Remove This Column";
        private const string ToolKeyBestFit = "Best Fit";
        private const string ToolKeySortAscending = "Sort Ascending";
        private const string ToolKeySortDescending = "Sort Descending";
        private const string ToolKeyGroupByBox = "Group By Box";
        private const string ToolKeyDefaultGrouping = "Default Grouping";
        private const string ToolKeyHideNewRow = "HideNewRow";
        private const string ToolExport = "Export";
        private const string ToolSaveLayout = "Save Layout";
        private const string ToolRevertUnitPreference = "Revert Unit Preferences";

        #endregion

        #region Event and Delegate

        public delegate void ObjectDataDelegate(DataEventArgs obj);

        public event ObjectDataDelegate OnDataCreated;

        public event ObjectDataDelegate OnDataAdding;
        public event ObjectDataDelegate OnDataAdded;

        public event ObjectDataDelegate OnDataUpdating;
        public event ObjectDataDelegate OnDataUpdated;

        public event ObjectDataDelegate OnDataDeleting;
        public event ObjectDataDelegate OnDataDeleted;

        public event ObjectDataDelegate OnDataSelected;

                               
        #endregion

        #region Fields

        private bool readOnly = false;
        private string layoutFilePath = "";
        private UnitSystem currentUnitSystem = UnitSystem.METRIC;
        private IList objectCols = new ArrayList();
        private Type objectType = null;                        
        private PropertyScanner propScan;
        private ObjectSaver objSaver = new ObjectSaver();
        private UltraGridColumn contextMenuColumn;
        private UltraGridRow contextMenuRow;
        private bool isAddRowVisible = true;
        private AllowAddNew addNewRow = AllowAddNew.No;
        private bool initializing = false;
        private static ILog log = LogManager.GetLogger(typeof(RWebDataGrid));
        private bool canEditUnit = true;
        private UltraGridRow unitRow = null;
        private bool isUpdatingUnit = false;

        #endregion

        #region Constructor

        public RWebDataGrid()
        {
            InitializeComponent();
            setEventHandlers();
        }

        #endregion

        #region Properties      

        public Object CurrentObject
        {
            get 
            {
                if (dtgList.Rows.Count < 1)
                {
                    return null;
                }

                if (dtgList.ActiveRow == null)
                {
                    return null;
                }

                UltraGridRow selectedRow = dtgList.ActiveRow;

                if (isUnitRow(selectedRow))
                {
                    return null;
                }

                return getObject(selectedRow);                
            }            
        }
        
        public bool ReadOnly
        {
            get { return readOnly; }
            set 
            {
                if (readOnly == value)
                {
                    return;
                }
                readOnly = value;
                setColumnsReadOnly();
            }
        }

        //public bool CanEditUnit
        //{
        //    get { return canEditUnit; }
        //    set { canEditUnit = value; }
        //}      

        public PropertyScanner PropScanner
        {
            get { return propScan; }
        }

        public string LayoutFilePath
        {
            get { return layoutFilePath; }
            set { layoutFilePath = value; }
        }

        public AllowAddNew AddNewRow
        {
            get { return addNewRow; }
            set { addNewRow = value; }
        }

        public Type ObjectType
        {
            get { return objectType; }
            set 
            {
                objectType = value;    
            }
        }

        #endregion        

        #region Methods           
   
        private void init()
        {
            bool tempReadonly = ReadOnly;
            if (ReadOnly)
            {
                ReadOnly = false;
            }

            initializing = true;   
            clearData();

            if (ObjectType == null)
            {                
                //throw new Exception("ObjectType is NULL");
                return;
            }            
            
            propScan = new PropertyScanner(ObjectType);
            IList<PropertyWrapper> props = propScan.GetProperties();
            
            createColumns(dataSource, propScan.RootType, props);
            dtgList.DataSource = dataSource;
            createDropDownColumns();
            if (propScan.IsAnyQuantityType)
            {
                addUnitRow();
            }            
            SetUnitSystem(currentUnitSystem, props);
            populateData(dataSource, objectCols);

            formatGrid();
            formatAddNewRow();
            loadLayout();
            initializing = false;

            if (objectCols.Count > 0)
            {
                Focus((BOBase)objectCols[0]);
            }

            if (tempReadonly)
            {
                ReadOnly = true;
            }
        }

        private void createDropDownColumns()
        {
            foreach (PropertyWrapper pWrap in propScan.GetProperties())
            {
                //Add dropdown controls to certain columns. Check if the property has reference to an object or collection of objects
                if (pWrap.HasReferenceObject)
                {
                    //Add drop down to column
                    UltraGridColumn column = dtgList.DisplayLayout.Bands[0].Columns[pWrap.DisplayName];
                    DefaultEditorOwnerSettings editorSettings = new DefaultEditorOwnerSettings();
                    UltraDropDown dropDown = new UltraDropDown();
                    
                    dropDown.Tag = pWrap;
                    Controls.Add(dropDown);
                    editorSettings.ValueList = dropDown;
                    column.Editor = new EditorWithCombo(new DefaultEditorOwner(editorSettings));
                    column.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.OnCellActivate;

                    // Get data source for drop down                                 
                    DataTable items = pWrap.GetReferenceValue();
                    if (items.Rows.Count > 1)
                    {
                        string displayColumn = items.Columns[0].ColumnName;
                        string valueColumn = PropertyWrapper.VALUE_COLUMN;

                        dropDown.SetDataBinding(items, String.Empty);
                        dropDown.DisplayMember = displayColumn;
                        dropDown.ValueMember = valueColumn;
                        dropDown.DisplayLayout.Bands[0].SortedColumns.Add(displayColumn, false);
                        dropDown.DisplayLayout.Bands[0].Columns[displayColumn].PerformAutoResize(PerformAutoSizeType.AllRowsInBand, true);
                        dropDown.DisplayLayout.Bands[0].Columns[valueColumn].Hidden = true;
                    }
                }
            }
        }

        public void SetDataSource(IList objects)
        {
            if (objects == null)
            {
                objectCols = new ArrayList();
            }
            else
            {
                objectCols = objects;
            }
            if (objectCols.Count > 0)
            {
                ObjectType = objectCols[0].GetType();
            }
            init();
        }

        public void Focus(BOBase obj)
        {
            try
            {
                UltraGridRow row = getGridRow(obj);
                if (row == null)
                {
                    MessageBox.Show("Cannot find object in rows to set as active row");
                }
                dtgList.ActiveRow = row;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error when focusing a new data to collection. Message: " + ex.Message, "Error on focus", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private UltraGridRow getGridRow(BOBase obj)
        {
            foreach (UltraGridRow row in dtgList.Rows)
            {
                UltraDataRow dataRow = row.ListObject as UltraDataRow;
                if (dataRow != null && dataRow.Tag == obj)
                {
                    return row;
                }
            }
            return null;
        }

        public void Refresh(BOBase obj)
        {
            try
            {
                UltraGridRow row = getGridRow(obj);
                if (row == null)
                {
                    MessageBox.Show("Cannot find object in rows to set as active row");
                }
                setDataRow(row, obj);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error when refreshing a new data to collection. Message: " + ex.Message, "Error on Refresh", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void setEventHandlers()
        {
            dataSource.RowAdded += new RowAddedEventHandler(dataSource_RowAdded);
            dataSource.RowDeleting += new RowDeletingEventHandler(dataSource_RowDeleting);
            dataSource.RowDeleted += new RowDeletedEventHandler(dataSource_RowDeleted);

            dtgList.AfterCellUpdate += new CellEventHandler(dtgList_AfterCellUpdate);
            dtgList.AfterRowUpdate += new RowEventHandler(dtgList_AfterRowUpdate);

       
            dtgList.BeforeRowActivate += new RowEventHandler(dtgList_BeforeRowActivate);
        }

        private void addUnitRow()
        {            
            //insert an empty row to position 0
            //NOTE: the first row is always unit row.

            //addingUnitRow = false;
            dataSource.Rows.Insert(0);
            unitRow = dtgList.Rows[0];            

            dtgList.DisplayLayout.Rows.FixedRows.Add(unitRow); // Set as fixed row.
            unitRow.Appearance.BackColor = Color.LightGray;
            foreach (PropertyWrapper pWrap in propScan.GetProperties())
            {
                if (dtgList.DisplayLayout.Bands[0].Columns.Exists(pWrap.DisplayName))
                {
                    UltraGridCell unitCell = getUnitCell(pWrap.DisplayName);

                    if (!pWrap.IsQuantityType)
                    {
                        //Disable all cell that not related to QtyBase
                        unitCell.CellDisplayStyle = CellDisplayStyle.PlainText;
                        unitCell.Activation = Activation.NoEdit;
                    }
                    else
                    {
                        UnitPreference up = pWrap.UnitPreference;
                        Unit currentUnit = up.GetUnit(currentUnitSystem);

                        ValueList unitValueList = dtgList.DisplayLayout.ValueLists.Add("unit_value_list_" + pWrap.Key);

                        foreach (Unit unit in up.UnitCategory.Units)
                        {
                            unitValueList.ValueListItems.Add(unit);
                        }

                        if (readOnly || !canEditUnit)
                        {
                            unitCell.Activation = Activation.NoEdit;                                                        
                        }
                        else
                        {
                            unitCell.ValueList = unitValueList;
                            unitCell.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.DropDownList;
                        }
                        
                        unitValueList.SortStyle = ValueListSortStyle.Ascending;
                        //unitValueList.SelectedIndex = unitValueList.ValueListItems.IndexOf(currentUnit.UnitName);

                        //TODO: user change unit system??
                        unitCell.Value = currentUnit.UnitName;

                        // attach the unit to the cell....
                        unitCell.Tag = currentUnit;
                    }
                }
            }
            //dtgList.Rows.FixedRows.Add(unitRow);
        }

        private UltraGridCell getUnitCell(string key)
        {
            //UltraGridRow unitRow = getUnitRow();
            if (unitRow == null)
            {
                return null;
            }
            UltraGridColumn column = dtgList.DisplayLayout.Bands[0].Columns[key];
            return unitRow.Cells[column];
        }

        private void saveChangedPreference()
        {
            string prompt = "You are going to save the following unit preferences.\n\n" + buildChangedPrefList();
            DialogResult dlgResult = MessageBox.Show(prompt, "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

            if (dlgResult == DialogResult.OK)
            {
                foreach (PropertyWrapper pWrap in propScan.GetProperties())
                {
                    pWrap.SaveUnitPreference();
                }    
            }

            MessageBox.Show("Unit preference has been updated.", "Update Unit Preference", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private string buildChangedPrefList()
        {
            const string INDENT = "\n     -";
            const string UNIT_SECTION_FORMATTING_STR = "\t(\"{0}\" to \"{1}\")";

            string metricList = string.Empty;
            string imperialList = string.Empty;
            string apiList = string.Empty;
            string customList = string.Empty;

            StringBuilder changePrefStrBuilder = new StringBuilder();

            foreach (PropertyWrapper pWrap in propScan.GetProperties())
            {
                if (!pWrap.IsUnitPreferenceChanged)
                {
                    continue;
                }
                if (pWrap.UnitPreference.ApiUnit != pWrap.OldUnitPreference.ApiUnit)
                {
                    apiList += INDENT + pWrap.DisplayName + string.Format(UNIT_SECTION_FORMATTING_STR, pWrap.OldUnitPreference.ApiUnit.UnitName, pWrap.UnitPreference.ApiUnit.UnitName);
                }
                if (pWrap.UnitPreference.MetricUnit != pWrap.OldUnitPreference.MetricUnit)
                {
                    apiList += INDENT + pWrap.DisplayName + string.Format(UNIT_SECTION_FORMATTING_STR, pWrap.OldUnitPreference.MetricUnit.UnitName, pWrap.UnitPreference.MetricUnit.UnitName);
                }
                if (pWrap.UnitPreference.ImperialUnit != pWrap.OldUnitPreference.ImperialUnit)
                {
                    apiList += INDENT + pWrap.DisplayName + string.Format(UNIT_SECTION_FORMATTING_STR, pWrap.OldUnitPreference.ImperialUnit.UnitName, pWrap.UnitPreference.ImperialUnit.UnitName);
                }
                if (pWrap.UnitPreference.CustomUnit != pWrap.OldUnitPreference.CustomUnit)
                {
                    apiList += INDENT + pWrap.DisplayName + string.Format(UNIT_SECTION_FORMATTING_STR, pWrap.OldUnitPreference.CustomUnit.UnitName, pWrap.UnitPreference.CustomUnit.UnitName);
                }
                if (pWrap.UnitPreference.InternalUnit != pWrap.OldUnitPreference.InternalUnit)
                {
                    apiList += INDENT + pWrap.DisplayName + string.Format(UNIT_SECTION_FORMATTING_STR, pWrap.OldUnitPreference.InternalUnit.UnitName, pWrap.UnitPreference.InternalUnit.UnitName);
                }
            }

            if (!string.IsNullOrEmpty(metricList))
                changePrefStrBuilder.Append("\n\nMetric System: ").Append(metricList);
            if (!string.IsNullOrEmpty(imperialList))
                changePrefStrBuilder.Append("\n\nImperial System: ").Append(imperialList);
            if (!string.IsNullOrEmpty(apiList))
                changePrefStrBuilder.Append("\n\nAPI System: ").Append(apiList);
            if (!string.IsNullOrEmpty(customList))
                changePrefStrBuilder.Append("\n\nCustom unit System: ").Append(customList);

            changePrefStrBuilder.Remove(0, "\n\n".Length);

            return changePrefStrBuilder.ToString();
        }

        public void SetUnitSystem(UnitSystem unitSystem)
        {
            this.currentUnitSystem = unitSystem;
            if (propScan == null)
            {
                return;
            }
            SetUnitSystem(unitSystem, propScan.GetProperties());
        }        

        private void SetUnitSystem(UnitSystem unitSystem, IList<PropertyWrapper> props)
        {            
            this.currentUnitSystem = unitSystem;

            if (unitRow == null)
            {
                return;
            }

            if (dataSource.Rows.Count < 1)
            {
                return;
            }

            isUpdatingUnit = true;

            if (objectCols != null)
            {
                // Update unit in objects
                UnitSetter us = new UnitSetter(currentUnitSystem);
                for (int i = 0; i < objectCols.Count; i++)
                {
                    us.SetUnits(objectCols[i]);
                }
            }

            UltraDataRow unitDataRow = unitRow.ListObject as UltraDataRow; //dataSource.Rows[0];
            foreach (PropertyWrapper pWrap in props)
            {
                if (!pWrap.IsQuantityType || pWrap.UnitPreference == null)
                {
                    continue;
                }
                pWrap.UnitSystem = unitSystem;
                unitDataRow.SetCellValue(pWrap.DisplayName, pWrap.Unit.UnitName,false);
                unitRow.Cells[pWrap.DisplayName].Tag = pWrap.Unit;                
            }

            int idx = 0;
            if (unitRow != null)
            {
                idx = 1;
            }

            for (int i = idx; i < dataSource.Rows.Count;i++ )
            {
                UltraDataRow row = dataSource.Rows[i];
                BOBase obj = getObject(row);
                foreach (PropertyWrapper pWrap in props)
                {
                    if (!pWrap.IsQuantityType)
                    {
                        continue;
                    }
                    QtyBase value = pWrap.GetValue(obj) as QtyBase;
                    if(value!=null)
                    {
                        row[pWrap.DisplayName] = value.GetValue();
                    }
                }
            }

            isUpdatingUnit = false;            
        }

        private BOBase getObject(UltraGridRow gridRow)
        {
            return getObject(gridRow.ListObject as UltraDataRow);
        }

        private BOBase getObject(UltraDataRow dataRow)
        {
            if (dataRow == null)
            {
                return null;
            }
            return dataRow.Tag as BOBase;
        }

        private bool isNewObject(BOBase obj)
        {
            // Check if object is type of BOBaseGuid
            BOBaseGuid guidObj = obj as BOBaseGuid;
            if (guidObj != null)
            {
                if (guidObj.ID == Guid.Empty)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }

            // Check if object is type of BOBaseID
            BOBaseID intObj = obj as BOBaseID;
            if (intObj != null)
            {
                if (intObj.ID == 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }

            // Unrecognize object type
            throw new Exception(obj.GetType().Name + " is neither type of BOBaseGuid nor BOBaseID");
        }       

        private void formatAddNewRow()
        {
            //dtgList.DisplayLayout.Override.AllowAddNew = AllowAddNew.FixedAddRowOnBottom;
            if (readOnly)
            {
                dtgList.DisplayLayout.Override.AllowAddNew = AllowAddNew.No;
            }
            else
            {
                dtgList.DisplayLayout.Override.AllowAddNew = addNewRow; // AllowAddNew.No; // TODO: This feature is unavailable for RWeb6 Express
            }
            dtgList.DisplayLayout.Override.TemplateAddRowPrompt = "Click here to add a new data...";
            dtgList.DisplayLayout.Override.TemplateAddRowPromptAppearance.ForeColor = Color.Maroon;
            dtgList.DisplayLayout.Override.TemplateAddRowPromptAppearance.FontData.Bold = DefaultableBoolean.True;            
        }
       
        private void formatGrid()
        {
            foreach (PropertyWrapper pWrap in propScan.GetProperties())
            {
                UltraGridColumn column = dtgList.DisplayLayout.Bands[0].Columns[pWrap.DisplayName];
                if(pWrap.IsQuantityType)
                {
                    column.SortComparer = UltraGridSortNumericStringComparer.Default;
                }

                //Add date time editor to columns with DateTime DataType
                if (pWrap.DataType == typeof(DateTime) || pWrap.DataType == typeof(DateTime?))
                {
                    column.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.DateTime;
                    column.Width = 120;                    
                }                
            }
        }

        private void createColumns(UltraDataSource dtSource, Type rootType, IList<PropertyWrapper> props)
        {            
            // Create column structure
            foreach (PropertyWrapper pWrap in props)
            {                
                // Create column
                UltraDataColumn col = dtSource.Band.Columns.Add(pWrap.DisplayName);
                col.Tag = pWrap;

                if (pWrap.IsQuantityType)
                {
                    col.DataType = typeof(String);
                }
                else
                {
                    col.DataType = pWrap.DataType;
                }

                if (readOnly || pWrap.IsReadOnly) // || pWrap.ParentType != rootType)
                {
                    col.ReadOnly = Infragistics.Win.DefaultableBoolean.True;
                }
                else
                {
                    col.ReadOnly = Infragistics.Win.DefaultableBoolean.False;
                }
                
                if (pWrap.IsHidden)
                { 
                    //TODO: Invisible this column
                }                             
            }
        }

        private void setColumnsReadOnly()
        {
            if (dataSource.Band != null && dataSource.Band.Columns.Count < 1)
            {
                return;
            }

            foreach (UltraDataColumn col in dataSource.Band.Columns)
            {
                PropertyWrapper pWrap = col.Tag as PropertyWrapper;
                if (pWrap == null)
                {
                    throw new RWeb6Exception("Column " + col.Key + " is not bound by property wrapper.");
                }
                if (readOnly || pWrap.IsReadOnly)
                {
                    col.ReadOnly = Infragistics.Win.DefaultableBoolean.True;
                }
                else
                {
                    col.ReadOnly = Infragistics.Win.DefaultableBoolean.False;
                }                
            }            
        }

        private void populateData(UltraDataSource dtSource, IList objects)
        {
                //if object in objects collection is not bobaseguid will throw an exception
                //foreach (BOBaseGuid obj in objects)
                //{
                //    UltraDataRow row = dtSource.Rows.Add();
                //    setDataRow(row, obj);
                //}
                foreach (object obj in objects)
                {
                    UltraDataRow row = dtSource.Rows.Add();
                    // check wether obj is a bobaseguid or bobaseid
                    BOBaseGuid bobaseguid = obj as BOBaseGuid;
                    if (bobaseguid != null)
                    {
                        setDataRow(row, bobaseguid);
                    }
                    else
                    {
                        BOBaseID bobaseid = obj as BOBaseID;
                        if (bobaseid != null)
                        {
                            setDataRow(row, bobaseid);
                        }
                    }
              }
        }

        private void setDataRow(UltraDataRow row, BOBase obj)
        {
            foreach (UltraDataColumn column in row.Band.Columns)
            {
                PropertyWrapper pWrap = column.Tag as PropertyWrapper;
                Object objValue = pWrap.GetValue(obj);
                //if (pWrap.IsComplexType && objValue != null)
                //{
                //    if (pWrap.IsQuantityType)
                //    {
                //        objValue = ((QtyBase)objValue).GetValue();
                //    }
                //    else
                //    {
                //        objValue = objValue.ToString();
                //    }
                //}
                if (pWrap.IsQuantityType && objValue != null)
                {
                    objValue = ((QtyBase)objValue).GetValue();
                }
                row[pWrap.DisplayName] = objValue;
            }            
            row.Tag = obj;
        }

        private void setDataRow(UltraGridRow gridRow, BOBase obj)
        {
            UltraDataRow row = gridRow.ListObject as UltraDataRow;
            if (row == null)
            {
                throw new Exception("Grid row is not bound by datarow");
            }
            setDataRow(row, obj);
        }   

        private bool isGridInGroupByMode()
        {
            return dtgList.Rows.Count > 0 && dtgList.Rows[0].IsGroupByRow;
        }        

        private static bool isUnitRow(UltraGridRow gridRow)
        {
            UltraDataRow unitRow = gridRow.ListObject as UltraDataRow;
            if (unitRow == null)
            {
                return false;
            }

            if (unitRow.Tag != null)
            {
                return false;
            }

            return true;
        }

        private void clearData()
        {                                 
            if (dataSource.Rows.Count > 0)
            {
                dataSource.Rows.Clear();
            }

            if (dataSource.Band.Columns.Count > 0)
            {
                dataSource.Band.Columns.Clear();
            }

            if (dtgList.DisplayLayout.ValueLists != null)
            {
                dtgList.DisplayLayout.ValueLists.Clear();
            }                   
        }       

        private UltraGridColumn getColumnFromPoint(Point p)
        {
            UIElement ui = dtgList.DisplayLayout.UIElement.ElementFromPoint(p);
            UltraGridColumn c = null;
            if (ui != null)
            {
                c = (UltraGridColumn)ui.GetContext(typeof(UltraGridColumn));
            }
            return c;
        }

        private UltraGridRow getRowFromPoint(Point p)
        {
            UIElement ui = dtgList.DisplayLayout.UIElement.ElementFromPoint(p);
            UltraGridRow r = null;
            if (ui != null)
            {
                r = (UltraGridRow)ui.GetContext(typeof(UltraGridRow));
            }
            return r;
        }

        private void deleteRow()
        {
            if (dtgList.ActiveRow != null && dtgList.ActiveRow.ListIndex != -1)
            {
                dataSource.Rows.RemoveAt(dtgList.ActiveRow.ListIndex, true);
            }
        }

        private void exportToExcell()
        {
            SaveFileDialog sf = new SaveFileDialog();
            sf.RestoreDirectory = true;
            sf.Title = "Export Data";
            sf.Filter = "Excel File (*.xls)|*.xls|All files (*.*)|*.*";
            if (sf.ShowDialog() == DialogResult.OK)
            {
                string filePath = sf.FileName;
                ultraGridExcelExporter.Export(dtgList, filePath);
            }
        }

        #endregion

        #region Event Handlers

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            loadLayout();
        }

        private void loadLayout()
        {
            try
            {
                if (!string.IsNullOrEmpty(layoutFilePath) && File.Exists(layoutFilePath))
                {
                    dtgList.DisplayLayout.LoadFromXml(layoutFilePath);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.Message, ex);
            }
        }

        public void SaveLayout()
        {
            try
            {
                if (string.IsNullOrEmpty(layoutFilePath))
                {
                    throw new Exception("Layout file path is empty");
                }

                dtgList.DisplayLayout.SaveAsXml(layoutFilePath);
                MessageBox.Show("Layout has been saved", "Save Layout", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                log.Error(ex.Message, ex);
            }
        }

        private bool flag = false;
        private void ultraToolbarsManager_BeforeToolDropdown(object sender, BeforeToolDropdownEventArgs e)
        {
            if (initializing || flag)
            {
                return;
            }

            Point clientPoint = dtgList.PointToClient(Cursor.Position);
            contextMenuColumn = getColumnFromPoint(clientPoint);
            contextMenuRow = getRowFromPoint(clientPoint);

            bool dataRowSelected = dtgList.ActiveRow != null && dtgList.ActiveRow.ListIndex != -1 && contextMenuRow != null && contextMenuRow.IsDataRow && !isUnitRow(contextMenuRow);
            bool unitRowSelected = contextMenuRow != null && isUnitRow(contextMenuRow);
            // Disable column related context menu if there is no column selected
            PopupMenuTool contextMenu = (PopupMenuTool)ultraToolbarsManager.Toolbars["DataGridContextMenu"].Tools["ColumnContextMenu"];
            foreach (ToolBase t in contextMenu.Tools)
            {
                // set the tools' availability 
                if (t.Key != ToolKeyColumnContextMenu) // except ColumnContextMenu
                {
                    switch (t.Key)
                    {
                        case "Delete":
                            t.SharedProps.Enabled = dataRowSelected;
                            break;
                        case ToolKeySortDescending:
                            ((StateButtonTool)t).Checked = contextMenuColumn != null && contextMenuColumn.SortIndicator == SortIndicator.Descending;
                            goto case ToolKeyBestFit;
                        case ToolKeySortAscending:
                            ((StateButtonTool)t).Checked = contextMenuColumn != null && contextMenuColumn.SortIndicator == SortIndicator.Ascending;
                            goto case ToolKeyBestFit;
                        case ToolKeyRemoveThisColumn:
                        case ToolKeyBestFit:
                            t.SharedProps.Enabled = (contextMenuColumn != null);
                            break;
                        case "SavePreference":                            
                            t.SharedProps.Enabled = isUnitPreferenceChanged();                            
                            break;
                        case ToolRevertUnitPreference:
                            t.SharedProps.Enabled = isUnitPreferenceChanged();                                                        
                            break;
                        case "Hide_Unit_Row":
                            flag = true;
                            if (isGridInGroupByMode() || unitRow == null)
                            {
                                t.SharedProps.Enabled = false;
                            }
                            else
                            {
                                t.SharedProps.Enabled = true;
                            }
                            if (unitRow != null && unitRow.Hidden == true)
                            {
                                ((StateButtonTool)t).Checked = true;
                            }
                            else
                            {
                                ((StateButtonTool)t).Checked = false;
                            }
                            flag = false;
                            break;
                        case ToolKeyHideNewRow:
                            t.SharedProps.Enabled = !isGridInGroupByMode();// && listRuns.Count > 0;
                            ultraToolbarsManager.Tools[ToolKeyHideNewRow].SharedProps.Caption = dtgList.DisplayLayout.Override.AllowAddNew == AllowAddNew.No ? "Show Add New Row" : "Hide Add New Row";
                            break;
                        case ToolKeyGroupByBox:
                            if (((StateButtonTool)t).Checked == false)
                                ((StateButtonTool)t).Checked = !dtgList.DisplayLayout.GroupByBox.Hidden;
                            break;
                        case ToolKeyDefaultGrouping:
                            //if (((StateButtonTool)t).Checked == false)
                            //    ((StateButtonTool)t).Checked = isDefaultGroupingMode();
                            break;
                        case ToolExport:
                            if (dtgList.Rows.Count > 1)
                            {
                                t.SharedProps.Enabled = true;
                            }
                            else
                            {
                                t.SharedProps.Enabled = false;
                            }
                            break;
                        case ToolSaveLayout:
                            if (string.IsNullOrEmpty(layoutFilePath))
                            {
                                t.SharedProps.Enabled = false;
                            }
                            else
                            {
                                t.SharedProps.Enabled = true;
                            }
                            break;
                    }
                }
            }            
        }

        private bool isUnitPreferenceChanged()
        {
            foreach (PropertyWrapper pWrap in propScan.GetProperties())
            {
                if (pWrap.IsQuantityType && pWrap.IsUnitPreferenceChanged)
                {
                    return true;
                }
            }
            return false;
        }

        private void ultraToolbarsManager_ToolClick(object sender, Infragistics.Win.UltraWinToolbars.ToolClickEventArgs e)
        {
            if (initializing || flag)
            {
                return;
            }

            switch (e.Tool.Key)
            {
                case ToolKeyFieldChooser:
                    GridFieldChooserDialog.ShowDialog(dtgList);
                    SaveLayout();
                    break;
                case ToolKeyRemoveThisColumn:
                    contextMenuColumn.Hidden = true;
                    break;
                case ToolKeyBestFit:
                    contextMenuColumn.PerformAutoResize(PerformAutoSizeType.AllRowsInBand, true);
                    break;
                case ToolKeySortAscending:
                    if (((StateButtonTool)e.Tool).Checked)
                        contextMenuColumn.SortIndicator = SortIndicator.Ascending;
                    break;
                case ToolKeySortDescending:
                    if (((StateButtonTool)e.Tool).Checked)
                        contextMenuColumn.SortIndicator = SortIndicator.Descending;
                    break;
                case ToolKeyGroupByBox:
                    dtgList.DisplayLayout.GroupByBox.Hidden = !((StateButtonTool)e.Tool).Checked;
                    if (isGridInGroupByMode() && dtgList.DisplayLayout.GroupByBox.Hidden && !((StateButtonTool)ultraToolbarsManager.Tools[ToolKeyDefaultGrouping]).Checked)
                    {
                        dtgList.DisplayLayout.Bands[0].ClearGroupByColumns();
                    }
                    break;
                case "Delete":
                    if (dtgList.Rows.Count < 2)
                    {
                        return;
                    }
                    deleteRow();
                    break;
                case ToolKeyDefaultGrouping:
                    {
                        //// TODO: set default grouping (Project -> Well -> Suite)
                        //UltraGridBand fpdBand = dtgList.DisplayLayout.Bands[0];
                        //if (((StateButtonTool)e.Tool).Checked)
                        //{
                        //    if (isDefaultGroupingMode()) return; //Do nothing if already in default grouping mode

                        //    fpdBand.SortedColumns.Clear();

                        //    // default grouping
                        //    for (int i = 0; i < readOnlyColumns.Length; i++)
                        //        fpdBand.SortedColumns.Add(readOnlyColumns[i], false, true);
                        //}
                        //else
                        //{
                        //    fpdBand.ClearGroupByColumns();
                        //}
                    }
                    break;
                case "Hide_Unit_Row":
                    flag = true;
                    if (unitRow != null)
                    {
                        unitRow.Hidden = !unitRow.Hidden;                        
                    }
                    
                    //dtgList.Rows[0].Hidden = !dtgList.Rows[0].Hidden;
                    //e.Tool.SharedProps.Caption = dtgList.Rows[0].Hidden ? "Show Unit Row" : "Hide Unit Row";
                    flag = false;
                    break;
                case ToolKeyHideNewRow:
                    if (dtgList.DisplayLayout.Override.AllowAddNew == AllowAddNew.No)
                    {
                        isAddRowVisible = true;
                    }
                    if (isAddRowVisible)
                    {
                        dtgList.DisplayLayout.Override.AllowAddNew = AllowAddNew.FixedAddRowOnBottom;
                    }
                    else
                    {
                        dtgList.DisplayLayout.Override.AllowAddNew = AllowAddNew.No;
                    }

                    break;
                case "SavePreference":
                    saveChangedPreference();                    
                    break;
                case ToolRevertUnitPreference:
                    revertUnitPreference();
                    break;
                case ToolExport:
                    exportToExcell();
                    break;
                case ToolSaveLayout:
                    SaveLayout();
                    break;
            }
        }

        private void revertUnitPreference()
        {
            foreach (PropertyWrapper pWrap in propScan.GetProperties())
            {
                if (pWrap.IsQuantityType && pWrap.IsUnitPreferenceChanged)
                {
                    pWrap.RevertUnitPreferences();
                }
            }
            SetUnitSystem(currentUnitSystem);
        }

        private void dataSource_RowAdded(object sender, RowAddedEventArgs e)
        {
            if (initializing)
            {
                return;
            }

            // Create new object
            //BOBaseGuid obj = (BOBaseGuid)Activator.CreateInstance(propScan.RootType);
            //change to use BOBase so will work on BOBaseGuid and BOBaseID
            BOBase obj = (BOBase)Activator.CreateInstance(propScan.RootType);
            
            // Raise creating event
            dataCreatedEvent(obj);

            // Show data in grid
            setDataRow(e.Row, obj);
        }

        private void dtgList_AfterRowUpdate(object sender, RowEventArgs e)
        {
            if (initializing)
            {
                return;
            }

            if (unitRow != null && e.Row == unitRow && !isUpdatingUnit)            
            {
                //TODO: Unit row changed
                return;
            }

            BOBase obj = getObject(e.Row);
            if (obj == null)
            {
                throw new Exception("Data row does not have reference to a BOBase object");
            }            

            bool isNew = isNewObject(obj);

            // Raise adding/updating event
            if (isNew)
            {
                dataAddingEvent(obj);
            }
            else
            {
                dataUpdatingEvent(obj);
            }

            string _sessionKey = Guid.NewGuid().ToString();
            // Save object
            objSaver.Save(_sessionKey, obj);
            SessionManager.GetInstance().CloseSession(_sessionKey);

            // Raise added/updated event
            if (isNew)
            {
                dataAddedEvent(obj);
            }
            else
            {
                dataUpdatedEvent(obj);
            }
        }

        private void dataSource_RowDeleting(object sender, RowDeletingEventArgs e)
        {
            BOBase obj = getObject(e.Row);
            if (obj == null)
            {
                e.Cancel = true;
                throw new Exception("Data row does not have reference to a BOBase object");
            }

            if (isNewObject(obj))
            {
                e.Cancel = true;
                return;
            }

            // Raise deleting object
            DataEventArgs args = dataDeletingEvent(obj);
            if (args.Cancel)
            {
                MessageBox.Show(((args.ErrorMessage == string.Empty) ? "Unable to delete data. Referential intergrity constraint detected. Operation cancelled." : args.ErrorMessage), "Delete Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                e.Cancel = true;
                return;
            }

            // Delete object
            if (obj as IDeleteable == null)
            {
                MessageBox.Show("Unable to delete data. '" + obj.GetType().Name + "' does not implement RWeb6.FW.Persistence.IDeletable", "Delete Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                (obj as IDeleteable).Delete();
                MessageBox.Show("Data has been deleted", "Delete Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to delete data. Message: " + ex.Message, "Delete Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                e.Cancel = true;
                return;
            }
        }    

        private void dataSource_RowDeleted(object sender, RowDeletedEventArgs e)
        {
            if (initializing)
            {
                return;
            }

            BOBase obj = getObject(e.Row);
            if (obj == null)
            {
                throw new Exception("Data row does not have reference to a BOBase object");
            }
        }

        private void dtgList_AfterCellUpdate(object sender, CellEventArgs e)
        {
            if (initializing)
            {
                return;
            }

            // Check if Unit row changed
            //if (e.Cell.Row.Index == 0 && e.Cell.ValueList.ItemCount > 0 && e.Cell.ValueList.SelectedItemIndex > -1 && !isUpdatingUnit)
            if (unitRow != null && e.Cell.Row == unitRow && !isUpdatingUnit)
            {
                Unit selectedUnit = e.Cell.ValueList.GetValue(e.Cell.ValueList.SelectedItemIndex) as Unit;
                UltraDataColumn dataColumn = dataSource.Band.Columns[e.Cell.Column.Key];
                PropertyWrapper pWrap = dataColumn.Tag as PropertyWrapper;

                if (!pWrap.IsQuantityType || pWrap.UnitPreference == null || !pWrap.CanChangeUnitPreference)
                {
                    return;
                }

                if (pWrap.Unit.UnitName == selectedUnit.UnitName)
                {
                    return;
                }

                UnitSetter us = new UnitSetter(currentUnitSystem);
                for (int i = 0; i < objectCols.Count; i++)
                {
                    us.SetUnits(objectCols[i]);
                }

                // Update unit preference                
                pWrap.Unit = selectedUnit;

                // Update all values in this column based on the new unit.
                for (int i = 1; i < dataSource.Rows.Count; i++)
                {
                    UltraDataRow row = dataSource.Rows[i];
                    QtyBase value = pWrap.GetValue(row.Tag) as QtyBase;
                    if (value != null)
                    {
                        value.Unit = selectedUnit;
                        row[pWrap.DisplayName] = value.GetValue();
                    }
                }
            }
            else
            {                
                Object value = e.Cell.Value;
                PropertyWrapper pWrap = dataSource.Band.Columns[e.Cell.Column.Key].Tag as PropertyWrapper;
                BOBase obj = getObject(e.Cell.Row);
                if (!pWrap.IsReadOnly)
                {
                    pWrap.SetValue(obj, value);
                }                
            }
        }

        void dtgList_BeforeRowActivate(object sender, RowEventArgs e)
        {
            if (initializing)
            {
                return;
            }

            if (dtgList.Rows.Count < 1)
            {
                return;
            }

            if (isUnitRow(e.Row))
            {
                return;
            }

            BOBase obj = getObject(e.Row);
            if (obj == null)
            {
                //throw new Exception("BOBase object is null for the selected row");
                return;
            }

            dataSelectedEvent(obj);
        }

        #endregion

        #region Event Methods       

        private void dataCreatedEvent(BOBase obj)
        {
            if (OnDataCreated != null)
            {
                OnDataCreated(new DataEventArgs(obj));
            }
        }

        private void dataAddingEvent(BOBase obj)
        {
            if (OnDataAdding != null)
            {
                OnDataAdding(new DataEventArgs(obj));
            }
        }

        private void dataAddedEvent(BOBase obj)
        {
            if (OnDataAdded != null)
            {
                OnDataAdded(new DataEventArgs(obj));
            }
        }

        private void dataUpdatingEvent(BOBase obj)
        {
            if (OnDataUpdating != null)
            {
                OnDataUpdating(new DataEventArgs(obj));
            }
        }

        private void dataUpdatedEvent(BOBase obj)
        {
            if (OnDataUpdated != null)
            {
                OnDataUpdated(new DataEventArgs(obj));
            }
        }

        private DataEventArgs dataDeletingEvent(BOBase obj)
        {
            DataEventArgs args = new DataEventArgs(obj);
            if (OnDataDeleting != null)
            {
                OnDataDeleting(args);
            }
            return args;
        }        

        private void dataDeletedEvent(BOBase obj)
        {
            if (OnDataDeleted != null)
            {
                OnDataDeleted(new DataEventArgs(obj));
            }
        }

        private void dataSelectedEvent(BOBase obj)
        {
            if (OnDataSelected != null)
            {
                OnDataSelected(new DataEventArgs(obj));
            }
        }        

        #endregion

    }
}
