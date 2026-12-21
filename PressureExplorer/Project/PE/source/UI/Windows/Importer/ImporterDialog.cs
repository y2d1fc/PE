using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using RWeb6.BO.Importer;
using RWeb6.FW.Units;
using RWeb6.BO.WellData;
using RWeb6.BO.Wireline;
using RWeb6.BO.FormationPressure;
using Infragistics.Win;
using Infragistics.Win.UltraWinGrid;
using System.Collections;
using RWeb6.UI.Windows.Base;
using RWeb6.FW.Persistence;
using RWeb6.BO.Contractors;
using RWeb.WellData.Interface;
using RWeb.Infrastructure.Interface;

namespace RWeb6.UI.Windows.Importer
{
    public partial class ImporterDialog : FormDialogWizard
    {
      private const string SESSION_KEY = "ImporterDialog";

        #region Variables

        private const int MaxStep = 6;
        private int step;
        private DataTable importedData;
        private Type importTarget;
        private int selectedColumn;

        private UnitSystem unitSystem = UnitSystem.METRIC;       // default
        private DataTable importSheet;        
        private ValueListsCollection lists;
        readonly Hashtable unitCells = new Hashtable();
        private bool builtImportSheet;
        private const string NotToImportColumnName = "(Do not import)";
        
        private IProject destProject;
        private IWell destWell;
        private Hashtable displayNameCustomAttributes;

        private readonly QtyHeight rigKbAboveDatum = new QtyHeight();
            
        #endregion

        #region Constructor

        public ImporterDialog()
        {
            InitializeComponent();
            wirelineRunSelector.MultipleSelection = false;
            wirelineRunSelector.UnitSystem = unitSystem;
            step = 1;
            showPanel(panel1);
        }

        #endregion

        #region Accessor

        public Type ImportTarget
        {
            get { return importTarget; }
            set { importTarget = value; }
        }

        #endregion

        #region Event handler

        private void ImporterDialog_Load(object sender, EventArgs e)
        {
            wirelineRunSelector.ShowEmptyRun = true;
            lists = dgvImportSheet.DisplayLayout.ValueLists;
            displayNameCustomAttributes = new Hashtable();
            displayNameCustomAttributes.Clear();
            fillCustomAttributeTable();
        }

        private void txtFilePath_EditorButtonClick(object sender, Infragistics.Win.UltraWinEditors.EditorButtonEventArgs e)
        {
            openFileDialog.RestoreDirectory = true;
            openFileDialog.Title = "Select file";
            openFileDialog.Filter = "CSV (Comma delimited) (*.csv)|*.csv|Text (Tab delimited) (*.txt)|*.txt|All files (*.*)|*.*";
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                txtFilePath.Text = openFileDialog.FileName;
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isValid())
                {
                    return;
                }
                step++;
                showActivePanel();
                manageButtons();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            try
            {
                if (step == 6 && (wirelineRunSelector.SelectedObject is WirelineSuite || wirelineRunSelector.SelectedObject is WirelineRun))
                {
                    step--;
                }

                step--;
                showActivePanel();
                manageButtons();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void panel1_VisibleChanged(object sender, EventArgs e)
        {
            if (panel1.Visible)
            {
                lblWizardStepMsg.Text = "Select the source data file for the import process";
            }

        }

        private void panel2_VisibleChanged(object sender, EventArgs e)
        {
            if (panel2.Visible)
            {
                lblWizardStepMsg.Text = "Specify delimiter and positional information of the import data file";
                string filePath = txtFilePath.Text;

                // Update label
                lblPreview.Text = "Preview of file " + filePath;

                // Do preview
                DataImporter importer = new DataImporter(SESSION_KEY);
                
                if (!String.IsNullOrEmpty(filePath))
                {
                    string[] data = importer.Preview(filePath);
                    dgvPreview.Rows.Clear();
                    for (int i = 0; i < data.Length; i++)
                    {
                        dgvPreview.Rows.Add((i + 1), data[i]);
                    }
                }
            }
        }

        private void panel3_VisibleChanged(object sender, EventArgs e)
        {
            if (panel3.Visible)
            {
                lblWizardStepMsg.Text = "Data matching";
                string filePath = txtFilePath.Text;
                BO.Importer.IDataReader reader = getReader(filePath);
                DataImporter di = new DataImporter(SESSION_KEY);

                importedData = di.Load(reader, chkHeader.Checked ? (int)nudHeaderRow.Value : 0, chkUnit.Checked ? (int)nudUnitRow.Value : 0, (int)nudDataRow.Value);

                if (builtImportSheet == false)
                {
                    buildImportSheet();
                    builtImportSheet = true;
                }
                else
                    buildImportSheetLayout();

            }
        }

        private void panel4_VisibleChanged(object sender, EventArgs e)
        {
            if (panel4.Visible)
            {
                updateColumnName();

                // Define level for run selector
                if (importSheet.Columns.Contains("Well"))
                {
                    wirelineRunSelector.Level = typeof(IProject);
                    lblWizardStepMsg.Text = "Select a project";
                }
                else if (importSheet.Columns.Contains("WirelineSuite"))
                {
                    wirelineRunSelector.Level = typeof(IWell);
                    lblWizardStepMsg.Text = "Select a well";
                }
                else if (importSheet.Columns.Contains("WirelineRun"))
                {
                    wirelineRunSelector.Level = typeof(WirelineSuite);
                    lblWizardStepMsg.Text = "Select a suite";
                }
                else
                {
                    wirelineRunSelector.Level = typeof(WirelineRun);
                    lblWizardStepMsg.Text = "Select a run";
                }
                wirelineRunSelector.Reload();

                //wirelineRunSelector.tvwMain.SelectedNode = findNode(wirelineRunSelector.tvwMain.Nodes[0], destProject, destWell);
                //wirelineRunSelector.tvwMain.Focus();
                wirelineRunSelector.SetSelectedNode(destProject, destWell);
            }

        }

        private void panelOptData_VisibleChanged(object sender, EventArgs e)
        {
            if (panelOptData.Visible)
            {
                lblWizardStepMsg.Text = "Enter additional data";

                loadWellPurpose();
                setRigKbUnit();
                loadServiceCompany();
            }
        }

        private void btnFinish_Click(object sender, EventArgs e)
        {
            try
            {
                DataImporter di = new DataImporter(SESSION_KEY);
                di.UnitSystem = unitSystem;

                importedData = getImportSheetData(importSheet);

                object selectedObject = wirelineRunSelector.SelectedObject;
                //if (selectedObject is Project & ((Project)selectedObject).ProjectName == null)
                //{
                //    di.Import(importedData);
                //}
                //else 
                if (selectedObject is IProject)
                {
                    di.Import(SESSION_KEY, importedData, (IProject)selectedObject, (IWellClassification)cboPurpose.SelectedItem, rigKbAboveDatum, (ContractorTypeLink)ucServCompany.SelectedRow.ListObject);
                }
                else if (selectedObject is IWell)
                {
                    di.Import(SESSION_KEY, importedData, (IWell)selectedObject, (ContractorTypeLink)ucServCompany.SelectedRow.ListObject);
                }
                else if (selectedObject is WirelineSuite)
                {
                    di.Import(SESSION_KEY, importedData, (WirelineSuite)selectedObject);
                }
                else if (selectedObject is WirelineRun)
                {
                    di.Import(SESSION_KEY, importedData, (WirelineRun)selectedObject);
                }
                MessageBox.Show("Process completed successfully.");
                DialogResult = DialogResult.OK;
            }
            catch (RWeb6Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fatal error:\n" + ex.Message);
            }
        }

        private void dgvImportSheet_KeyUp(object sender, KeyEventArgs e)
        {
            UltraGrid grid = (UltraGrid)sender;

            FormUtility.UltraGridKeyUpPerformAction(grid, e.KeyCode);
        }

        private void cboPurpose_DropDown(object sender, EventArgs e)
        {
            if (cboPurpose.Items[0] is string)
            {
                cboPurpose.Items.RemoveAt(0);
                cboPurpose.SelectedIndex = 0;
            }
        }

        private void ucServCompany_AfterDropDown(object sender, EventArgs e)
        {
            if (ucServCompany.SelectedRow == null)
            {
                ucServCompany.SelectedRow = ucServCompany.Rows[0];
            }
        }

        #endregion

        #region Static members

        // TODO: add parentselector to argument, all controls implement IParentSelector (or something like that)
        public static void Show(Type importTarget, UnitSystem unitSystem)
        {
            ImporterDialog id = new ImporterDialog();
            id.unitSystem = unitSystem;
            id.ImportTarget = importTarget;
            id.ShowDialog();
        }

        public static void Show(Type importTarget, UnitSystem unitSystem, IWin32Window owner)
        {
            ImporterDialog id = new ImporterDialog();
            id.unitSystem = unitSystem;
            id.ImportTarget = importTarget;
            id.ShowDialog(owner);
        }

        public static void Show(Type importTarget, UnitSystem unitSystem, IProject project, IWell well)
        {
            ImporterDialog id = new ImporterDialog();
            id.unitSystem = unitSystem;
            id.ImportTarget = importTarget;
            id.destProject = project;
            id.destWell = well;
            id.ShowDialog();
        }

        #endregion

        #region Utility

        private void manageButtons()
        {
            btnBack.Enabled = step > 1;
            btnNext.Enabled = step < MaxStep;
            btnFinish.Enabled = step == MaxStep;
        }

        private void setRigKbUnit()
        {
            if (cboRigKbUnit.SelectedItem == null)
            {
                UnitPreference up = UnitFactory.CreateUnitPreference(typeof(IWell).GetProperty("RigKBAboveDatum"));
                cboRigKbUnit.DataSource = up.UnitCategory.Units;
                cboRigKbUnit.SelectedIndex = cboRigKbUnit.FindStringExact(up.GetUnit(unitSystem).UnitName);
                
                IWell selectedWell = wirelineRunSelector.SelectedObject as IWell;
                if (selectedWell != null && selectedWell.RigKBAboveDatum != null)
                {
                    txtRigKb.Text = selectedWell.RigKBAboveDatum.GetValue(up.GetUnit(unitSystem)).ToString();
                    txtRigKb.Enabled = false;
                    cboRigKbUnit.Enabled = false;
                }
                else
                {
                    txtRigKb.Text = string.Empty;
                    txtRigKb.Enabled = true;
                    cboRigKbUnit.Enabled = true;
                }
            }
        }

        private void showActivePanel()
        {
            lblWizardStepMsg.Text = string.Empty;

            switch (step)
            {
                case 1:
                    showPanel(panel1);
                    break;
                case 2:
                    showPanel(panel2);
                    break;
                case 3:
                    showPanel(panel3);
                    break;
                case 4:
                    showPanel(panel4);
                    break;
                case 5:
                    if (wirelineRunSelector.SelectedObject is IProject || wirelineRunSelector.SelectedObject is IWell)
                    {
                        showPanel(panelOptData);
                        break;
                    }
                    step++;
                    goto case 6;
                case 6:
                    showPanel(panel6);
                    break;
            }
        }

        private void showPanel(Control panel)
        {
            foreach (Control c in Controls)
            {
                if (c is Panel)
                {
                    c.Visible = false;
                }
            }

            panel.Visible = true;
        }

        private bool isValid()
        {
            switch (step)
            {
                case 1:
                    return isStepOneValid();
                case 2:
                    return isStepTwoValid();
                case 3:
                    return isStepThreeValid();
                case 4:
                    return isStepFourValid();
                case 5:
                    return isStepFiveValid();
            }
            return true;
        }

        private bool isStepOneValid()
        {
            if (String.IsNullOrEmpty(txtFilePath.Text.Trim()))
            {
                MessageBox.Show("Please enter a file path.");
                txtFilePath.Focus();
                return false;
            }

            if (!System.IO.File.Exists(txtFilePath.Text))
            {
                MessageBox.Show("File doesn't exist.");
                txtFilePath.Focus();
                return false;
            }
            return true;
        }

        private bool isStepTwoValid()
        {
            if (rbtOther.Checked && txtDelimiter.Text.Length == 0)
            {
                MessageBox.Show("Please specify a delimiter.");
                txtDelimiter.Focus();
                return false;
            }

            return true;
        }

        private bool isStepThreeValid()
        {
            try
            {
                updateColumnName(); 
            }
            catch (Exception ex)
            {
                buildImportSheetLayout();
                MessageBox.Show(ex.Message);
                return false;
            }
            selectedColumn = 0;
            selectedColumn += (importSheet.Columns.Contains("WirelineRun") ? 1 : 0);
            selectedColumn += (importSheet.Columns.Contains("WirelineSuite") ? 2 : 0);
            selectedColumn += (importSheet.Columns.Contains("Well") ? 4 : 0);

            if (!(selectedColumn == 0 || selectedColumn == 1 || selectedColumn == 3 || selectedColumn == 7))
            {
                string message = string.Empty;
                if (selectedColumn == 2 || selectedColumn == 6)
                {
                    message = "WirelineRun";
                }
                else if (selectedColumn == 4)
                {
                    message = "WirelineSuite and WirelineRun";
                }
                else if (selectedColumn == 5)
                {
                    message = "WirelineSuite";
                }

                MessageBox.Show("You have not mapped column for " + message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                buildImportSheetLayout();
                return false;
            }
            
            if (!validateUnits())
            {
                buildImportSheetLayout();
                return false;
            }

            if (!allUnitsCompatible())
            {
                buildImportSheetLayout();
                return false;
            }

            if (importSheet.Select("Select = true").Length ==0)
            {
                //buildImportSheetLayout();
                MessageBox.Show("No data to import.","Error",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private bool isStepFourValid()
        {
            if (wirelineRunSelector.SelectedObject == null)
            {
                MessageBox.Show(string.Format("Please {0} !", lblWizardStepMsg.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                wirelineRunSelector.Focus();
                return false;
            }

            return true;
        }

        private bool isStepFiveValid()
        {
            if (!(cboPurpose.SelectedItem is IWellClassification))
            {
                MessageBox.Show("Please Select Well Purpose !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboPurpose.Focus();
                return false;
            }

            double dblRigKb;

            if (double.TryParse(txtRigKb.Text.Trim(), out dblRigKb))
            {
                rigKbAboveDatum.SetValue(dblRigKb, (Unit)cboRigKbUnit.SelectedItem);
            }
            else
            {
                txtRigKb.Text = string.Empty;
                MessageBox.Show("Please Enter Rig KB Above Datum Value !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRigKb.Focus();
                return false;
            }

            if (ucServCompany.SelectedRow == null)
            {
                MessageBox.Show("Please Select Service Company !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ucServCompany.Focus();
                return false;
            }

            return true;
        }

        private BO.Importer.IDataReader getReader(string filePath)
        {
            BO.Importer.IDataReader reader = null;
            if (rbtComma.Checked)
            {
                reader = new CsvReader(filePath);
            }
            else if(rbtTab.Checked)
            {
                reader = new TabDelimitedReader(filePath);
            }
            else if (rbtOther.Checked)
            {
                reader = new CharDelimitedReader(filePath, txtDelimiter.Text[0]);
            }
            return reader;
        }

        private bool validateUnits()
        {
            bool validated = true;
            for (int i = 0; i < importSheet.Columns.Count; i++)
            {
                string property = importSheet.Columns[i].ColumnName;
                Type type = typeof(FormationPressureData);
                PropertyInfo pi = type.GetProperty(property);
                if (pi != null)
                {
                    if (typeof(QtyBase).IsAssignableFrom(pi.PropertyType))
                    {
                        if (((DataImportColumn)importSheet.Columns[i]).Unit == null)
                        {
                            MessageBox.Show("You have not selected unit for " + property);                            
                            dgvImportSheet.Rows[0].Cells[i].Selected = true;
                            dgvImportSheet.Rows[1].Cells[i].Value = string.Empty;
                            //dgvImportSheet.ActiveColScrollRegion.ScrollColIntoView(dgvImportSheet.Rows[0].Cells[i].Column, true);

                            validated = false;
                            break;
                        }
                    }
                }
            }
            return validated;
        }

        private void loadServiceCompany()
        {
            if (ucServCompany.SelectedRow == null)
            {
                ContractorsFacade cdFacade = new ContractorsFacade();

                ucServCompany.DisplayLayout.Override.HeaderAppearance.TextHAlign = HAlign.Center;
                ucServCompany.DisplayLayout.Override.DefaultColWidth = 150;
                ucServCompany.SetDataBinding(cdFacade.GetAllContratorTypeLink(SESSION_KEY), "");
                ucServCompany.DisplayMember = "Contractor";
                ucServCompany.Rows.Band.SortedColumns.Add("ContractorType", false);
                ucServCompany.SetInitialValue(null, "Please Select");
            }
        }

        private void loadWellPurpose()
        {
            if (cboPurpose.SelectedItem == null)
            {
                IList listPurposes = new WellDataFacade().GetWellClassificationListByType(SESSION_KEY, WellClassificationType.P);

                cboPurpose.Items.Clear();

                foreach (IWellClassification wc in listPurposes)
                {
                    cboPurpose.Items.Add(wc);
                }

                if (wirelineRunSelector.SelectedObject is IWell)
                {
                    cboPurpose.SelectedItem = ((IWell)wirelineRunSelector.SelectedObject).Purpose;
                    cboPurpose.Enabled = false;
                }
                else
                {
                    cboPurpose.Items.Insert(0, "Please Select");
                    cboPurpose.SelectedIndex = 0;
                    cboPurpose.Enabled = true;
                }
            }
        }

        #endregion

        #region dgvImportSheet 

        private static DataTable getImportSheetData(DataTable dataTable)
        {
            DataTable importSheetData = dataTable.Copy();

            IList removedColumns = new ArrayList();
            foreach (DataColumn col in importSheetData.Columns)
            {
                if (col.ColumnName.Replace("_", " ").IndexOf("not to import") > 0)
                    removedColumns.Add(col);
            }

            foreach (DataColumn col in removedColumns)
            {
                importSheetData.Columns.Remove(col);
            }

            foreach (DataRow row in importSheetData.Select("Select = false"))
            {
                importSheetData.Rows.Remove(row);
            }
            importSheetData.Columns.RemoveAt(0);    //delete "select" column

            for (int i = 1; i < dataTable.Columns.Count; i++)
            {
                foreach (DataColumn col in importSheetData.Columns)
                {
                    if (col.ColumnName == dataTable.Columns[i].ColumnName)
                        ((DataImportColumn)col).Unit = ((DataImportColumn)dataTable.Columns[i]).Unit;
                }
            }

            return importSheetData;
        }

        private void buildImportSheet()
        {

            //importSheet = createFixedColumn(importedData);
            importSheet = removeUnitFromColumnHeader(createFixedColumn(importedData));
            dgvImportSheet.DataSource = importSheet;

            unitCells.Clear();

            createFixedRows();           
            setFixedRowsColumnStyle();  
            fillColumnFields();         
            mapColumn();
            fillUnits();
            mapUnits();
            setFixedColumnStyle();
            validateDataOnImportSheet();
            setSelectedRowsLabel();

        }

        private void buildImportSheetLayout()
        {
            setFixedRowsColumnStyle();
            fillColumnFields();
            fillUnits();
            validateDataOnImportSheet();
            setUnitCellsAppearance();
        }

        private void createFixedRows()
        {
            foreach (UltraGridRow row in dgvImportSheet.Rows)
            {
                if (row.Fixed)
                    row.Delete(false);
            }

            // build destination column & unit rows 
            DataRow unitRow = importSheet.NewRow();
            DataRow destCol = importSheet.NewRow();
            for (int i = 0; i < importSheet.Columns.Count; i++)
            {
                if (i == 0)
                {
                    unitRow[i] = false;
                    destCol[i] = false;
                }
                else
                {
                    destCol[i] = importSheet.Columns[i].ColumnName;
                    unitRow[i] = ((DataImportColumn)importSheet.Columns[i]).Unit == null ? string.Empty : ((DataImportColumn)importSheet.Columns[i]).Unit.UnitName;                    
                }
            }
            importSheet.Rows.InsertAt(destCol, 0);
            importSheet.Rows.InsertAt(unitRow, 1);

            dgvImportSheet.DisplayLayout.Rows.FixedRows.Add(dgvImportSheet.Rows[0]);
            dgvImportSheet.DisplayLayout.Rows.FixedRows.Add(dgvImportSheet.Rows[1]);
        }

        private void setFixedRowsColumnStyle()
        {
            for (int i = 1; i < dgvImportSheet.DisplayLayout.Bands[0].Columns.Count; i++)
            {
                dgvImportSheet.Rows[0].Cells[i].Column.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.DropDownList;
                dgvImportSheet.Rows[1].Cells[i].Column.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.DropDownList;
            }

            dgvImportSheet.DisplayLayout.Override.SpecialRowSeparator = SpecialRowSeparator.FixedRows;
            dgvImportSheet.DisplayLayout.Override.SpecialRowSeparatorAppearance.BackColor = Color.White;
            dgvImportSheet.DisplayLayout.Override.SpecialRowSeparatorHeight = 2;

        }

        private static DataTable createFixedColumn(DataTable importData)
        {
            DataTable dt = new DataTable();
            DataImportColumn dic = new DataImportColumn("Select", typeof(bool));
            dt.Columns.Add(dic);
            dic.DefaultValue = true;
            foreach (DataColumn col in importData.Columns)
            {
                dic = new DataImportColumn("dt" + col.ColumnName);
                dt.Columns.Add(dic);
                dic.ColumnName = col.ColumnName;
                dic.Caption = col.Caption;
                dic.Unit = ((DataImportColumn)col).Unit;
            }

            for (int i = 0; i < importData.Rows.Count; i++)
            {
                DataRow dr = dt.NewRow();
                dt.Rows.Add(dr);
                for (int j = 0; j < importData.Columns.Count; j++)
                {
                    dt.Rows[i][j + 1] = importData.Rows[i][j];
                }
            }
            return dt;
        }

        private void setFixedColumnStyle()
        {
            //must be set after populating rows

            dgvImportSheet.DisplayLayout.Bands[0].Columns[0].Width = 40;
            dgvImportSheet.DisplayLayout.Bands[0].Columns[0].Style = Infragistics.Win.UltraWinGrid.ColumnStyle.CheckBox;
            dgvImportSheet.DisplayLayout.Bands[0].Columns[0].Header.Fixed = true;

            for (int i = 0; i < 2; i++)
            {
                dgvImportSheet.Rows[i].Cells[0].Activation = Activation.Disabled;
                dgvImportSheet.Rows[i].Cells[0].Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Image;
            }

        }

        private void fillColumnFields()
        {
        
            lists.Clear();

            foreach (UltraGridColumn col in dgvImportSheet.DisplayLayout.Bands[0].Columns)
            {
                UltraGridCell cell = dgvImportSheet.Rows[0].Cells[col]; 
                cell.ValueList = null;

			    ValueList vl = lists.Add("Row1" + col.Key);

                vl.ValueListItems.Add(NotToImportColumnName, NotToImportColumnName);
                foreach (PropertyInfo pi in importTarget.GetProperties())
                {
                    if (!FormUtility.IsPropertyBrowsable(pi))
                        continue;

                    string displayName = FormUtility.GetDisplayName(pi) ?? pi.Name;
                    ValueListItem vli = new ValueListItem(pi.Name, displayName);
                    vl.ValueListItems.Add(vli);
                }
                vl.SortStyle = ValueListSortStyle.Ascending;
                cell.ValueList = vl;
            }
        }

        private void mapColumn()
        {           
            for (int i = 0; i < importSheet.Columns.Count; i++)
            {
                UltraGridCell cell = dgvImportSheet.Rows[0].Cells[i];
                ValueList vl = (ValueList)cell.ValueList;

                object dest;                
                object source = importSheet.Columns[i].Caption;
                
                Hashtable vli = new Hashtable();
                foreach (ValueListItem item in vl.ValueListItems)
                {
                    //vli.Add(item.DataValue.ToString(), item.Tag != null ? item.Tag : null);
                    vli.Add(item.DataValue, item.DisplayText.ToUpper());
                }

                //if (vli.Contains(source.ToString()))      
                if (vli.ContainsValue(source.ToString().ToUpper()))
                {
                    //dest = source.ToString();   
                    dest = getPropertyNameFromAttribute(source.ToString().ToUpper());

                    dest = setExcludedColumn(dest.ToString());
                }
                else
                {
                    switch (source.ToString())
                    {
                        case "Select":
                            dest = false;
                            break;
                        default:
                            dest = NotToImportColumnName;
                            break;
                    }
                }
                
                cell.Value = dest;
            }
        }

        private void fillCustomAttributeTable()
        {
            foreach (PropertyInfo pi in typeof(FormationPressureData).GetProperties())
            {
                object[] attrs = pi.GetCustomAttributes(typeof(DisplayNameAttribute), false);
                if (attrs.Length == 0)
                {
                    displayNameCustomAttributes.Add(pi.Name.ToUpper(), pi.Name);
                }
                else
                {
                    for (int i = 0; i < attrs.Length; i++)
                    {
                        DisplayNameAttribute disp = (DisplayNameAttribute)attrs[0];
                        displayNameCustomAttributes.Add(disp.DisplayName.ToUpper(), pi.Name);
                    }
                }
            }
        }

        private string getPropertyNameFromAttribute(string attributeValue)
        {
            if (displayNameCustomAttributes.ContainsKey(attributeValue))
                return (string)displayNameCustomAttributes[attributeValue];
            
            return string.Empty;
        }

        private string setExcludedColumn(string destColumn)
        {
            if (destColumn == "Project" && destProject != null) 
                return NotToImportColumnName;
            
            return destColumn == "Well" && destWell != null ? NotToImportColumnName : destColumn;
        }

        private void fillUnits()
        {
        
            lists.Clear();

            for (int i = 1; i < importSheet.Columns.Count; i++)
            {
                
                UltraGridCell fieldCell = dgvImportSheet.Rows[0].Cells[i];
                string property = fieldCell.Value.ToString();

                UltraGridCell unitCell = dgvImportSheet.Rows[1].Cells[i];
                unitCell.ValueList = null;

                ValueList unitvl = lists.Add("Row0" + i);

                Type type = typeof(FormationPressureData);
                PropertyInfo pi = type.GetProperty(property);
                if (pi != null)
                {
                    if (typeof(QtyBase).IsAssignableFrom(pi.PropertyType))
                    {
                        UnitPreference up = UnitFactory.CreateUnitPreference(pi);
                        for (int j = 0; j < UnitSystem.UnitSystems.Length; j++)
                        {
                            foreach (Unit unit in up.UnitCategory.Units)
                            {
                                if (unitvl.FindStringExact(unit.UnitName) < 0)
                                {
                                    unitvl.ValueListItems.Add(unit.UnitName);
                                }
                            }
                        }
                    }
                    else
                    {
                        unitCell.Value = string.Empty;
                        unitCell.Activation = Activation.NoEdit;
                    }
                }
                else
                {
                    unitCell.Value = string.Empty;
                    unitCell.Activation = Activation.NoEdit;
                }
                
                unitvl.SortStyle = ValueListSortStyle.Ascending;
                unitCell.ValueList = unitvl;

            }
        }

        private void mapUnits()    
        {
            for (int i = 1; i < importSheet.Columns.Count; i++)
            {

                UltraGridCell unitCell = dgvImportSheet.Rows[1].Cells[i];
                ValueList unitvl = (ValueList)unitCell.ValueList;

                string unit = unitCell.Value.ToString();
                if (unitvl.FindStringExact(unit) >= 0)
                {
                    unitCell.Value = unit;  
                }
                else
                {
                    string property = dgvImportSheet.Rows[0].Cells[i].Value.ToString();
                    Type type = typeof(FormationPressureData);
                    PropertyInfo pi = type.GetProperty(property);
                    if (pi != null)
                    {
                        if (typeof(QtyBase).IsAssignableFrom(pi.PropertyType))
                        {
                            if (!(typeof(QtyPressure).IsAssignableFrom(pi.PropertyType)))
                            {
                                UnitPreference up = UnitFactory.CreateUnitPreference(pi);
                                Unit un = up.GetUnit(unitSystem);
                                unitCell.Value = un.UnitName;
                                ((DataImportColumn)importSheet.Columns[i]).Unit = un;    //assign unit now
                            }
                        }                            
                        else
                        {
                            unitCell.Value = unit;
                        }
                    }
                    else
                    {
                        unitCell.Value = unit;
                    }
                }
            }
        }

        private void dgvImportSheet_InitializeLayout(object sender, InitializeLayoutEventArgs e)
        {
            e.Layout.UseFixedHeaders = true;
            e.Layout.Override.CellClickAction = CellClickAction.EditAndSelectText;
            e.Layout.Override.FixedHeaderIndicator = FixedHeaderIndicator.None;
        }

        private void dgvImportSheet_BeforeCellActivate(object sender, CancelableCellEventArgs e)
        {
            if (e.Cell.Column.Index == 0 && (e.Cell.Row.Index == 0 || e.Cell.Row.Index == 1))
            {
                e.Cancel = true;
            }           
        }
        
        private void dgvImportSheet_AfterCellUpdate(object sender, CellEventArgs e)
        {
            if (e.Cell.Row.Index == 0)     // field row
            {
                ValueListsCollection listsCollection = dgvImportSheet.DisplayLayout.ValueLists;
                listsCollection.Clear();

                UltraGridCell fieldCell = dgvImportSheet.Rows[0].Cells[e.Cell.Column];
                string destCol = fieldCell.Value.ToString();

                UltraGridCell unitCell = dgvImportSheet.Rows[1].Cells[e.Cell.Column];
                string unitValue = unitCell.Value.ToString();

                ValueList unitvl = listsCollection.Add("Row0" + unitCell.Column.Key);
                unitvl.ValueListItems.Clear();

                setUnitCellAppearance(unitCell, unitStatus.Compatible);
                addUnitCellStatus(unitCell, unitStatus.Compatible, true);

                Type type = typeof(FormationPressureData);
                PropertyInfo pi = type.GetProperty(destCol);
                if (pi != null)
                {
                    if (typeof(QtyBase).IsAssignableFrom(pi.PropertyType))
                    {
                        UnitPreference up = UnitFactory.CreateUnitPreference(pi);      
                        foreach (Unit unit in up.UnitCategory.Units)
                        {
                            if (unitvl.FindStringExact(unit.UnitName) < 0)
                            {
                                unitvl.ValueListItems.Add(unit.UnitName);
                            }
                        }

                        Unit u = up.GetUnit(unitSystem);
                        
                        string unitFromImportFile = getUnitFromImportFile(e.Cell.Column.Index - 1);

                        if (!String.IsNullOrEmpty(unitFromImportFile))
                            unitCell.Value = unitFromImportFile;
                        else
                            unitCell.Value = (unitValue.Length > 0 ? unitValue : u.UnitName);


                        if (unitvl.FindStringExact(unitCell.Value.ToString()) < 0 && unitvl.ValueListItems.Count > 0)
                        {
                            setUnitCellAppearance(unitCell, unitStatus.Incompatible);
                            addUnitCellStatus(unitCell, unitStatus.Incompatible, true);
                        }

                        if (unitValue.Length == 0 && builtImportSheet == false)
                        {
                            setUnitCellAppearance(unitCell, unitStatus.Prefered);
                            addUnitCellStatus(unitCell, unitStatus.Prefered, true);
                        }

                        //((DataImportColumn)importSheet.Columns[e.Cell.Column.Index + 1]).Unit = u; // automatic by selecting unit!
                        unitvl.SortStyle = ValueListSortStyle.Ascending;
                        unitCell.ValueList = unitvl;
                        unitCell.Activation = Activation.AllowEdit;
                    }
                    else
                    {
                        unitCell.Value = string.Empty;
                        unitCell.Activation = Activation.NoEdit;
                    }
                }
                else
                {
                    unitCell.Value = string.Empty;
                    unitCell.Activation = Activation.NoEdit;
                }

                validateDataOnImportSheet();
            }
            
            else if (e.Cell.Row.Index == 1)   // unit row
            {                
                UltraGridCell fieldCell = dgvImportSheet.Rows[0].Cells[e.Cell.Column];
                string destCol = fieldCell.Value.ToString();
                string unit = e.Cell.Value.ToString();

                //TODO: try this
                UltraGridCell unitCell = dgvImportSheet.Rows[1].Cells[e.Cell.Column];
                string unitValue = unitCell.Value.ToString();

                setUnitCellAppearance(unitCell, unitStatus.Compatible);
                addUnitCellStatus(unitCell, unitStatus.Compatible, true);

                if (unitCell.ValueList != null)
                {
                    if (unitValue.Length > 0)
                    {
                        if (((ValueList)unitCell.ValueList).FindStringExact(unitCell.Value.ToString()) < 0 && ((ValueList)unitCell.ValueList).ValueListItems.Count > 0)
                        {
                            setUnitCellAppearance(unitCell, unitStatus.Incompatible);
                            addUnitCellStatus(unitCell, unitStatus.Incompatible, true);
                        }
                    }

                    if (unitValue.Length == 0 && builtImportSheet == false)
                    {
                        setUnitCellAppearance(unitCell, unitStatus.Prefered);
                        addUnitCellStatus(unitCell, unitStatus.Prefered, true);
                    }
                }

                //end try
                
                foreach (DataColumn col in importSheet.Columns)
                {
                    if (col.ColumnName == destCol || col.ColumnName == "Column" + e.Cell.Column.Index)
                    {
                        DataImportColumn dataImportColumn = col as DataImportColumn;
                        if (!String.IsNullOrEmpty(unit))
                        {
                            dataImportColumn.Unit = UnitFactory.CreateUnit(unit);
                        }                                               
                        break;
                    }
                }
            }
        }

        private string getUnitFromImportFile(int columnIndex)
        {
            Unit unit = ((DataImportColumn) importedData.Columns[columnIndex]).Unit;
            
            return unit != null ? unit.ToString() : string.Empty;
        }

        private void chkSelectUnselectRows_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dgvImportSheet.Rows.Count; i++)
            {
                if (i == 0 || i == 1)
                {
                    importSheet.Rows[i][0] = false;
                }
                else
                {
                    importSheet.Rows[i][0] = chkSelectUnselectRows.Checked;
                }
            }

            if (!validateDataOnImportSheet())
                MessageBox.Show("Cannot include invalid data for import.");

            setSelectedRowsLabel();
        }

        private void dgvImportSheet_CellChange(object sender, CellEventArgs e)
        {
            if (e.Cell.Row.Index > 1)
                dgvImportSheet.UpdateData();

            if (e.Cell.Row.Index > 1 && e.Cell.Column.Index == 0)
            {
                importSheet.Rows[e.Cell.Row.Index][e.Cell.Column.Index] = (bool)e.Cell.Value;
                if (!validateDataOnImportSheet(e.Cell.Row.Index, true))
                {
                    e.Cell.CancelUpdate();
                    MessageBox.Show("Cannot include invalid data for import.");
                } 
            }
            else if (e.Cell.Row.Index > 1)
                validateDataOnImportSheet(e.Cell.Row.Index, false);

            dgvImportSheet.UpdateData();
            setSelectedRowsLabel();
        }

        private void setSelectedRowsLabel()
        {
            lblSelectedRowsCount.Text = "Selected: " + importSheet.Select("Select = true").Length + "/" + (dgvImportSheet.Rows.Count - 2);
            if (importSheet.Select("Select = true").Length == 0 || importSheet.Select("Select = false").Length > 2)
                chkSelectUnselectRows.Checked = false;
            else if (importSheet.Select("Select = true").Length == dgvImportSheet.Rows.Count - 2)
                chkSelectUnselectRows.Checked = true;
        }

        private bool validateDataOnImportSheet()
        {
            bool result = true;
            for (int i = 2; i < importSheet.Rows.Count; i++)
            {
                FormationPressureData obj = new FormationPressureData();
                if (!tryPopulateFormationPressureData(importSheet, i, obj))
                {
                    result = false;
                }
            }
            return result;
        }

        private bool validateDataOnImportSheet(int rowIndex, bool clickSelectField)
        {
            bool result = true;
            FormationPressureData obj = new FormationPressureData();
            if (!tryPopulateFormationPressureData(importSheet, rowIndex, obj))
            {
                result = false;
            }

            if (!clickSelectField)
            {
                if (result && rowIndex > 1)
                    importSheet.Rows[rowIndex][0] = true;
            }

            return result;
        }

        private bool tryPopulateFormationPressureData(DataTable data, int row, FormationPressureData obj)
        {
            bool result = true;

            //First set up the units
            UnitSetter uSetter = new UnitSetter(unitSystem);
            uSetter.SetUnits(obj);

            Type type = typeof(FormationPressureData);
            for (int j = 1; j < dgvImportSheet.DisplayLayout.Bands[0].Columns.Count; j++)
            {
                setValidCellDataAppearance(row, j);
                dgvImportSheet.Rows[row].Cells[j].Appearance.TextHAlign = HAlign.Left;

                string property = dgvImportSheet.Rows[0].Cells[j].Value == null ? string.Empty : dgvImportSheet.Rows[0].Cells[j].Value.ToString();
                PropertyInfo pi = type.GetProperty(property);
                if (pi != null)
                {
                    if (pi.CanWrite)
                    {
                        // For now, only handle primitive and QtyBase type
                        //string field = dgvImportSheet.Rows[row].Cells[j].Value == null ? string.Empty : dgvImportSheet.Rows[row].Cells[j].Value.ToString();
                        string field = String.IsNullOrEmpty(dgvImportSheet.Rows[row].Cells[j].Value.ToString()) ? null : dgvImportSheet.Rows[row].Cells[j].Value.ToString();

                        string propertyName;
                        if (pi.PropertyType == typeof(DateTime) || pi.PropertyType == typeof(DateTime?))
                        {
                            propertyName = typeof(DateTime).Name;
                        }
                        else propertyName = typeof(QtyBase).IsAssignableFrom(pi.PropertyType) ? "double" : pi.PropertyType.Name;

                        if (!(string.IsNullOrEmpty(field)))
                        {
                            try
                            {
                                //String fields
                                if (pi.PropertyType == typeof(string))
                                {
                                    pi.SetValue(obj, field, null);
                                    dgvImportSheet.Rows[row].Cells[j].Appearance.TextHAlign = HAlign.Left;
                                }
                                //Integer Fields
                                else if (pi.PropertyType == typeof(Int32))
                                {
                                    pi.SetValue(obj, Int32.Parse(field), null);
                                    dgvImportSheet.Rows[row].Cells[j].Appearance.TextHAlign = HAlign.Right;
                                }
                                //Boolean Fields
                                else if (pi.PropertyType == typeof(bool))
                                {
                                    pi.SetValue(obj, bool.Parse(field), null);
                                }
                                //Double Fields
                                else if (pi.PropertyType == typeof(double))
                                {
                                    pi.SetValue(obj, double.Parse(field), null);
                                    dgvImportSheet.Rows[row].Cells[j].Appearance.TextHAlign = HAlign.Right;
                                }
                                //DateTime Fields
                                else if (pi.PropertyType == typeof(DateTime) || pi.PropertyType == typeof(DateTime?))
                                {
                                    pi.SetValue(obj, DateTime.Parse(field), null);
                                }
                                else if (typeof(QtyBase).IsAssignableFrom(pi.PropertyType))
                                {
                                    QtyBase qb = (QtyBase)pi.GetValue(obj, null);
                                    double val;
                                    if (double.TryParse(field, out val))
                                    {
                                        Unit unit = ((DataImportColumn)data.Columns[j]).Unit;
                                        if (unit == null)
                                        {
                                            UnitPreference up = UnitFactory.CreateUnitPreference(pi);
                                            unit = up.GetUnit(unitSystem);
                                        }
                                        qb.Unit = unit;
                                        qb.SetValue(val);

                                        dgvImportSheet.Rows[row].Cells[j].Appearance.TextHAlign = HAlign.Right;
                                    }
                                    else
                                    {
                                        double.Parse(field, null);
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                setInvalidCellDataAppearance(ex.Message, row, j, propertyName);
                                result = false;
                            }
                        }
                    }
                }
            }
            return result;
        }

        private void setInvalidCellDataAppearance(string message, int row, int col, string expectedDataType)
        {
            dgvImportSheet.Rows[row].Cells[col].Appearance.ForeColor = Color.Red;
            dgvImportSheet.Rows[row].Cells[col].Appearance.FontData.Bold = DefaultableBoolean.True;
            dgvImportSheet.Rows[row].Cells[col].ToolTipText = message + "\r" + " Valid data type: " + expectedDataType;
            if (row > 1)
                importSheet.Rows[row][0] = false;
        }

        private void setValidCellDataAppearance(int row, int col)
        {
            dgvImportSheet.Rows[row].Cells[col].Appearance.ForeColor = Color.Black;
            dgvImportSheet.Rows[row].Cells[col].Appearance.FontData.Bold = DefaultableBoolean.False;
            dgvImportSheet.Rows[row].Cells[col].ToolTipText = string.Empty;
        }

        private void updateColumnName()
        {
            for (int j = 1; j < dgvImportSheet.DisplayLayout.Bands[0].Columns.Count; j++)
            {
                if (dgvImportSheet.Rows[0].Cells[j].Value != null)
                {
                    if (dgvImportSheet.Rows[0].Cells[j].Value.ToString() == NotToImportColumnName)
                        importSheet.Columns[j].ColumnName = "_not_to_import_" + j;
                    else
                    {
                        importSheet.Columns[j].ColumnName = dgvImportSheet.Rows[0].Cells[j].Value.ToString();   
                        //importSheet.Columns[j].ColumnName = dgvImportSheet.Rows[0].Cells[j].Tag.ToString();   
                    }
                }
            }
        }

        private static DataTable removeUnitFromColumnHeader(DataTable dataTable)
        {
            for (int i = 0; i < dataTable.Columns.Count; i++)
            {
                string columnHeader = dataTable.Columns[i].Caption;
                string unit = getUnitNameFromColumnHeader(columnHeader);

                dataTable.Columns[i].Caption = columnHeader.Replace("(" + unit, "").Replace(")", "");

            }

            return dataTable;
        }

        private static string getUnitNameFromColumnHeader(string columnHeader)
        {
            if (String.IsNullOrEmpty(columnHeader))
                return string.Empty;

            string unit;
            int startIndex = columnHeader.IndexOf("(");
            if (startIndex > 0)
            {
                int spaceIndex = columnHeader.IndexOf(" ", startIndex);
                int endIndex = columnHeader.IndexOf(")", startIndex);
                unit = columnHeader.Substring(startIndex + 1, spaceIndex > 0 ? spaceIndex - startIndex : endIndex - startIndex - 1);
            }
            else
            {
                unit = string.Empty;
            }
            return unit;
        }

        private static void setUnitCellAppearance(UltraGridCell unitCell, unitStatus status)
        {
            switch (status)
            {
                case unitStatus.Compatible :    
                    unitCell.Appearance.BackColor = Color.WhiteSmoke;
                    unitCell.Appearance.FontData.Italic = DefaultableBoolean.False;
                    unitCell.ToolTipText = "";
                    break;
                case unitStatus.Incompatible :    
                    unitCell.Appearance.BackColor = Color.Pink;
                    unitCell.Appearance.FontData.Italic = DefaultableBoolean.False;
                    unitCell.ToolTipText = "Incompatible unit with selected destination column.";
                    break;
                case unitStatus.Prefered :    
                    unitCell.Appearance.BackColor = Color.LightYellow;
                    //unitCell.Appearance.FontData.Italic = DefaultableBoolean.True;
                    unitCell.ToolTipText = "Preferred unit from current unit system. (Invalid/no unit in import file.)";
                    break;
            }
        }

        private void addUnitCellStatus(UltraGridCell unitCell, unitStatus status, bool add)
        {
            string column = "Column" + unitCell.Column.Index;
      
            if (unitCells.Contains(column))
                unitCells.Remove(column);

            if (add)
            {
                switch (status)
                {
                    case unitStatus.Compatible:
                        unitCells.Add(column, unitStatus.Compatible);
                        break;
                    case unitStatus.Incompatible:
                        unitCells.Add(column, unitStatus.Incompatible);
                        break;
                    case unitStatus.Prefered:
                        unitCells.Add(column, unitStatus.Prefered);
                        break;
                }
            }
        }

        private enum unitStatus
        {
            Compatible = 1,
            Incompatible = 2,
            Prefered = 3
        }

        private bool allUnitsCompatible()
        {
            foreach (DictionaryEntry unitCell in unitCells)
            {
                if ((unitStatus)unitCell.Value == unitStatus.Incompatible)
                {
                    MessageBox.Show("One or more units are not compatible.");
                    return false;
                }
            }
            return true;
        }

        private void setUnitCellsAppearance()
        {
            for (int i = 0; i < dgvImportSheet.DisplayLayout.Bands[0].Columns.Count; i++)
            {
                UltraGridCell cell = dgvImportSheet.Rows[1].Cells[i];
                foreach (DictionaryEntry de in unitCells)
                {
                    if (de.Key.ToString() == "Column" + i)
                    {
                        setUnitCellAppearance(cell, (unitStatus)de.Value);
                    }
                }
            }
        }
 
        #endregion       
    }
}
