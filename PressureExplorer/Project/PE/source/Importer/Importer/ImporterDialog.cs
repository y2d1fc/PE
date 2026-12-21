using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using FW.Persistence.Interface;
using RWeb.Infrastructure.Interface;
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
using RWeb.Infrastructure.Interface.Services;

namespace RWeb.Importer
{
    public partial class ImporterDialog : FormDialogWizard,ISessionKeyProvider
    {
        #region Variables

        //private const int MaxStep = 6;
        private const int MaxStep = 5;
        private const string CAPTION = "Data Import";
        private int step;
        private DataTable importedData;
        private Type importTarget;
        private Type importLWDTarget; //YFC 20260304 Add Type For Property LWD

        private int totalImportedColumn;
        
        private UnitSystem unitSystem = UnitSystem.METRIC;       // default
        private IBridgeService bridgeService;
        private DataTable importSheet;
        private ValueListsCollection lists;
        readonly Hashtable unitCells = new Hashtable();
        private bool builtImportSheet;

        private IProject destProject;
        private IWell destWell;
        private Hashtable displayNameCustomAttributes;
        private Hashtable updatedRuns;

        private readonly QtyHeight rigKbAboveDatum = new QtyHeight();
        private bool isTreeViewMainEmpty;
        private bool isOptionalDataValidator;
        private int indexRowData = 2;  //default

        private int projectCellIndex = -1;
        private int wellCellIndex = -1;
        private int suiteCellIndex = -1;
        private int runCellIndex = -1;

        /// <summary>
        /// Cache of collection of ContractorTypeLink.
        /// </summary>
        private IList contractorTypeLinks = null;

        /// <summary>
        /// Instance of ContractorsFacade.
        /// </summary>
        private ContractorsFacade contractorFacade = new ContractorsFacade();

        #endregion

        #region Constant

        private const string NotToImportColumnName = "(Do not import)";
        private const string PROJECT = "Project";
        private const string WELL = "Well";
        private const string WIRELINE_SUITE = "WirelineSuite";
        private const string WIRELINE_RUN = "WirelineRun";
        private const string LWD_RUN = "LWDRun";
        private const string SUITE = "Suite";
        private const string RUN = "Run";
        private const string DEPTH_TVDSS = "PretestTVDSS";
        private const string FSIP = "FsipPsia";

        private const string sLWD = "LWD";
        private const string sWIRELINE = "WIRELINE";


        #endregion

        #region Constructor

        //private bool IsInDesignMode()
        //{
        //    return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;
        //}

        public ImporterDialog()
        {
            InitializeComponent();

            //CheckLoaderExceptions();

            wirelineRunSelector.MultipleSelection = false;
            wirelineRunSelector.UnitSystem = unitSystem;
            wirelineRunSelector.AddOnly = true;
            wirelineRunSelector.WirelineRunNodeClick += wirelineRunSelector_WirelineRunNodeClick;
            step = 1;
            showPanel(panel1);

            //if (!IsInDesignMode())
            //{
            //    InitRuntime();
            //}
        }

        //private void InitRuntime()
        //{
        //    wirelineRunSelector.MultipleSelection = false;
        //    wirelineRunSelector.UnitSystem = unitSystem;
        //    wirelineRunSelector.AddOnly = true;
        //    wirelineRunSelector.WirelineRunNodeClick += wirelineRunSelector_WirelineRunNodeClick;
        //    step = 1;
        //    showPanel(panel1);
        //}

        void wirelineRunSelector_WirelineRunNodeClick(object sender, EventArgs<object> e)
        {
            TreeNode node = e.Data as TreeNode;
            if (node.ImageIndex == 9)
            {
                btnNext.Enabled = false;
            }
            else
            {
                btnNext.Enabled = true;
            }
        }

        #endregion

        #region Accessor

        public Type ImportTarget
        {
            get { return importTarget; }
            set { importTarget = value; }
        }

        //Add YFC 20260304 == Add to property LWD
        public Type ImportLWDTarget
        {
            get { return importLWDTarget; }
            set { importLWDTarget = value; }
        }

        internal Hashtable UpdatedRuns
        {
            get { return updatedRuns; }
        }

        #endregion

        #region Service company util

        private bool temporaryServiceCompanyAdded = false;

        private IList getAllServiceCompany()
        {
            if (this.contractorTypeLinks == null)
            {
                this.contractorTypeLinks = this.contractorFacade.GetAllContratorTypeLink(SessionKey, "Wireline Logging");
            }

            if (this.canDoWoodsideImport())
            {
                if (this.serviceCompaniesContains(this.woodsideContractor) == -1)
                {
                    Contractor contractor = new Contractor();
                    contractor.ContractorName = woodsideContractor;

                    ContractorTypeLink ctl = new ContractorTypeLink();
                    ctl.ContractorType = this.contractorFacade.GetContractorType(SessionKey, "Wireline Logging");
                    ctl.Contractor = contractor;

                    this.contractorTypeLinks.Add(ctl);
                    this.temporaryServiceCompanyAdded = true;
                }
            }

            return this.contractorTypeLinks;
        }

        private int serviceCompaniesContains(string contractorName)
        {
            if (this.contractorTypeLinks == null)
            {
                return -1;
            }

            for (int i = 0; i < this.contractorTypeLinks.Count; i++)
            {
                ContractorTypeLink ctl = this.contractorTypeLinks[i] as ContractorTypeLink;
                if (ctl.Contractor.ContractorName.Trim().ToUpper() == contractorName.Trim().ToUpper())
                {
                    return i;
                }
            }

            return -1;
        }

        private void removeTemporaryServiceCompany()
        {
            if (!this.canDoWoodsideImport())
            {
                return;
            }

            if (this.contractorTypeLinks == null)
            {
                return;
            }

            int index = serviceCompaniesContains(this.woodsideContractor);
            if (index == -1)
            {
                return;
            }

            this.contractorTypeLinks.RemoveAt(index);
            this.temporaryServiceCompanyAdded = false;
        }

        private void saveTemporaryServiceCompany()
        {
            int index = serviceCompaniesContains(this.woodsideContractor);
            if (index == -1)
            {
                return;
            }

            ContractorTypeLink ctl = this.contractorTypeLinks[index] as ContractorTypeLink;
            this.contractorFacade.Save(this.SessionKey, ctl.Contractor);
            this.contractorFacade.Save(this.SessionKey, ctl);
        }

        #endregion

        #region Event handler

        private void ImporterDialog_Load(object sender, EventArgs e)
        {
            // // Hanya untuk debug, jangan dipakai permanen
            //try
            //{
            //    Assembly asm = Assembly.GetExecutingAssembly();
            //    Type[] types =  asm.GetTypes();  // di sini akan melempar exception yang sama
            //}
            //catch (ReflectionTypeLoadException ex)
            //{
            //    string allMessages = "";

            //    foreach (Exception le in ex.LoaderExceptions)
            //    {
            //        if (le != null)
            //        {
            //            allMessages += le.Message
            //                           + Environment.NewLine
            //                           + "----------------"
            //                           + Environment.NewLine;
            //        }
            //    }

            //    MessageBox.Show(allMessages, "LoaderExceptions");
            //}

            if (!DesignMode)
            {
                wirelineRunSelector.ShowEmptyRun = true;
                wirelineRunSelector.BridgeService = bridgeService;
                lists = dgvImportSheet.DisplayLayout.ValueLists;
                displayNameCustomAttributes = new Hashtable();
                displayNameCustomAttributes.Clear();
                fillCustomAttributeTable();
            }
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

                //if (step == 3 && (isTreeViewMainEmpty || this.canDoWoodsideImport())) // Also skip 4 if woodside import
                //{
                //    step++;
                //}

                step++;

                showActivePanel();
                manageButtons();
            }
            catch (Exception ex)
            {
                ErrorDialog.ShowErrorDialog(ex);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            try
            {
                if (step == MaxStep && (wirelineRunSelector.SelectedObject is WirelineSuite || wirelineRunSelector.SelectedObject is WirelineRun))
                {
                    step--;
                }

                if (step == 3)
                {
                    builtImportSheet = false;
                }

                step--;

                //if (step == 4 && (isTreeViewMainEmpty || this.canDoWoodsideImport()))
                //{
                //    builtImportSheet = true;
                //    step--;
                //}

                showActivePanel();
                manageButtons();
            }
            catch (Exception ex)
            {
                ErrorDialog.ShowErrorDialog(ex);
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
                DataImporter importer = new DataImporter(SessionKey);
                
                if (!String.IsNullOrEmpty(filePath))
                {
                    string[] data = importer.Preview(filePath);
                    dgvPreview.Rows.Clear();
                    for (int i = 0; i < data.Length; i++)
                    {
                        dgvPreview.Rows.Add((i + 1), data[i]);
                    }
                }

                // Check whether woodside additional info is available
                this.woodsideAdditionalInfoIsAvailable = tryToGetWoodsideWellData(getReader(this.txtFilePath.Text), ref woodsideCompanyNameAtLine1);

                // Prepopulate header, unit, and data row for Woodside import
                if (this.woodsideAdditionalInfoIsAvailable)
                {
                    this.nudHeaderRow.Value = this.woodsideCompanyNameAtLine1 ? 17 : 18;
                    this.nudUnitRow.Value = this.woodsideCompanyNameAtLine1 ? 18 : 19;
                    this.nudDataRow.Value = this.woodsideCompanyNameAtLine1 ? 19 : 20;
                }
            }
        }

        private bool woodsideAdditionalInfoIsAvailable = false;
        private string[] WoodsideColumnMappings = { 
            "Pretest Number", 
            "Depth MD", 
            "Depth TVD", 
            NotToImportColumnName, 
            "HydrostaticBeforePsia", 
            NotToImportColumnName, 
            "HydrostaticAfterPsia", 
            "Mobility", 
            "Gauge Temp", 
            "Draw Down Volume", 
            NotToImportColumnName, 
            NotToImportColumnName, 
            NotToImportColumnName, 
            NotToImportColumnName, 
            NotToImportColumnName, 
            NotToImportColumnName, 
            "Comments" 
        };


        private void panel3_VisibleChanged(object sender, EventArgs e)
        {
            if (panel3.Visible)
            {
                lblWizardStepMsg.Text = "Data matching";
                string filePath = txtFilePath.Text;
                RWeb6.BO.Importer.IDataReader reader = getReader(filePath);
                DataImporter di = new DataImporter(SessionKey);

                importedData = di.Load(reader, chkHeader.Checked ? (int)nudHeaderRow.Value : 0, chkUnit.Checked ? (int)nudUnitRow.Value : 0, (int)nudDataRow.Value);

                if (builtImportSheet == false)
                {
                    buildImportSheet();

                    if (this.woodsideAdditionalInfoIsAvailable) // TODO: do we use correct flag?
                    {
                        // Perform automatic mapping for woodside
                        for (int j = 0; j < WoodsideColumnMappings.Length; j++)
                        {
                            int index = 0;
                            dgvImportSheet.Rows[0].Cells[j + 1].Value = dgvImportSheet.Rows[0].Cells[j + 1].ValueList.GetValue(WoodsideColumnMappings[j], ref index);
                        }
                    }
                    builtImportSheet = true;
                }
                else
                {
                    buildImportSheetLayout();
                }
            }
        }
       
        private void panel4_VisibleChanged(object sender, EventArgs e)
        {
            if (panel4.Visible)
            {
                updateColumnName();

                // create a hashtable of well - pressure data
                WellDataFacade wellFacade = new WellDataFacade();
                Hashtable fpd = new Hashtable ();                
                foreach (Well well in wellFacade.GetAllWells(SessionKey))
                {
                    //YFC 20260304 == Add Choice LWD or Wireline Check 
                    if (rbWireline.Checked)
                    {
                        fpd.Add(well, GetPressureDataFromWell(well));
                        
                    }
                    else
                    {
                        fpd.Add(well, GetLWDPressureDataFromWell(well));
                    }
                        
                }

                bool importWell = false;
                wirelineRunSelector.Level = typeof(WirelineRun);
                lblWizardStepMsg.Text = "Select a Run";

                ////YFC 20260304 == Add Choice LWD or Wireline Check 
                //if (rbWireline.Checked)
                //{
                //    wirelineRunSelector.Level = typeof(WirelineRun);
                //    lblWizardStepMsg.Text = "Select a Run";

                //    // set treeview security
                //    // Run = (Do not import)
                //    importWell = false;


                //    //// Define level for run selector
                //    //if (importSheet.Columns.Contains(WELL) || (this.woodsideImport && importSheet.Columns.Contains(WIRELINE_SUITE) && importSheet.Columns.Contains(WIRELINE_RUN)))
                //    //{
                //    //    wirelineRunSelector.Level = typeof(IProject);
                //    //    lblWizardStepMsg.Text = "Select a Project";

                //    //    // set treeview security
                //    //    // Project = (Do not import)                    
                //    //    importWell = true;
                //    //}
                //    //else if (importSheet.Columns.Contains(WIRELINE_SUITE))
                //    //{
                //    //    wirelineRunSelector.Level = typeof(IWell);
                //    //    lblWizardStepMsg.Text = "Select a Well";

                //    //    // set treeview security
                //    //    // Well = (Do not import)
                //    //    importWell = false;
                //    //}
                //    //else if (importSheet.Columns.Contains(WIRELINE_RUN))
                //    //{
                //    //    wirelineRunSelector.Level = typeof(WirelineSuite);
                //    //    lblWizardStepMsg.Text = "Select a Suite";

                //    //    // set treeview security
                //    //    // Suite = (Do not import)
                //    //    importWell = false;
                //    //}
                //    //else
                //    //{
                //    //    wirelineRunSelector.Level = typeof(WirelineRun);
                //    //    lblWizardStepMsg.Text = "Select a Run";

                //    //    // set treeview security
                //    //    // Run = (Do not import)
                //    //    importWell = false;
                //    //}
                //}
                //else
                //{
                //    wirelineRunSelector.Level = typeof(LWDRun);
                //    lblWizardStepMsg.Text = "Select a Run";

                //    // set treeview security
                //    // Run = (Do not import)
                //    importWell = false;

                //    //// Define level for run selector
                //    //if (importSheet.Columns.Contains(WELL) || (this.woodsideImport && importSheet.Columns.Contains(LWD_RUN)))
                //    //{
                //    //    wirelineRunSelector.Level = typeof(IProject);
                //    //    lblWizardStepMsg.Text = "Select a Project";

                //    //    // set treeview security
                //    //    // Project = (Do not import)                    
                //    //    importWell = true;
                //    //}
                //    //else if (importSheet.Columns.Contains(LWD_RUN))
                //    //{
                //    //    wirelineRunSelector.Level = typeof(IWell);
                //    //    lblWizardStepMsg.Text = "Select a Well";

                //    //    // set treeview security
                //    //    // Well = (Do not import)
                //    //    importWell = false;
                //    //}
                //    //else
                //    //{
                //    //    wirelineRunSelector.Level = typeof(LWDRun);
                //    //    lblWizardStepMsg.Text = "Select a Run";

                //    //    // set treeview security
                //    //    // Run = (Do not import)
                //    //    importWell = false;
                //    //}
                //}
                
                //wirelineRunSelector.RefreshRunSelector();
                // set treeview security
                if (!importWell)
                {
                    wirelineRunSelector.setWirelineRunImportSecurity(wirelineRunSelector, fpd);
                }
                wirelineRunSelector.SetSelectedNode(destProject, destWell);
                wirelineRunSelector.IsCancel = false;
                isTreeViewMainEmpty = wirelineRunSelector.IsTreeViewMainEmpty();

                

                // remove woodside's temporary service company
                if (this.temporaryServiceCompanyAdded)
                {
                    this.removeTemporaryServiceCompany();
                }

                if (isTreeViewMainEmpty)
                {
                    step = 5;
                    showActivePanel();
                }
                else
                {
                    wirelineRunSelector.BuildContextMenuHelper();
                }
            }
        }

        #region Woodside specific logic

        private bool woodsideImport = false;

        private bool woodsideCompanyNameAtLine1 = false;
        
        // Information taken from import document

        /// <summary>
        /// Well's name.
        /// </summary>
        private string woodsideWellName = null;

        /// <summary>
        /// Project's name and well's location.
        /// </summary>
        private string woodsideField = null;

        /// <summary>
        /// Ignored.
        /// </summary>
        private string woodsideProbeType = null;

        /// <summary>
        /// Wireline header's date.
        /// </summary>
        private string woodsideRunDate = null;

        /// <summary>
        /// Ignored.
        /// </summary>
        private string woodsideGauge = null;

        /// <summary>
        /// Ignored.
        /// </summary>
        private string woodsideRig = null;

        /// <summary>
        /// Ignored.
        /// </summary>
        private string woodsideGaugeResolution = null;

        /// <summary>
        /// Use "RT" in Wireline header's depth reference and the value in well's rig RT above datum.
        /// </summary>
        private string woodsideRT = null;

        /// <summary>
        /// Look up LU_MasterContractors.ContractorName - create new one if it doesn't exist - and store the ID in Wireline_Header_Table.ContractorTypeLinkID
        /// </summary>
        private string woodsideContractor = null;

        //private string woodsideWirelineSuite = null;
        //private string woodsideWirelineRun = null;

        /// <summary>
        /// Ignored.
        /// </summary>
        private string woodsideToolType = null;

        private bool woodsideWellColumnAdded = false;
        //private bool woodsideWirelineSuiteColumnAdded = false;
        //private bool woodsideWirelineRunColumnAdded = false;

        /// <summary>
        /// Add well information in the column to make the importer behaves like
        /// </summary>
        /// <param name="dt"></param>
        private void addWoodsideAdditionalInfoAsColumns(DataTable dt)
        {
            // Add columns
            if (!dt.Columns.Contains(WELL))
            {
                dt.Columns.Add(WELL);
                this.woodsideWellColumnAdded = true;
            }
            this.wellCellIndex = dt.Columns.IndexOf(WELL);

            //if (!dt.Columns.Contains(WIRELINE_SUITE))
            //{
            //    dt.Columns.Add(WIRELINE_SUITE);
            //    this.woodsideWirelineSuiteColumnAdded = true;
            //}
            //this.suiteCellIndex = dt.Columns.IndexOf(WIRELINE_SUITE);

            //if (!dt.Columns.Contains(WIRELINE_RUN))
            //{
            //    dt.Columns.Add(WIRELINE_RUN);
            //    this.woodsideWirelineRunColumnAdded = true;
            //}
            //this.suiteCellIndex = dt.Columns.IndexOf(WIRELINE_RUN);

            // Populate it with woodside data
            for (int i = 0; i < dt.Rows.Count - 1; i++)
            {
                if (this.woodsideWellColumnAdded)
                {
                    dt.Rows[i][WELL] = this.woodsideWellName;
                }
                
                //dt.Rows[i][WIRELINE_SUITE] = this.woodsideWirelineSuite;
                //dt.Rows[i][WIRELINE_RUN] = this.woodsideWirelineRun;
            }
        }

        private void removeWoodsideAdditionalInfo(DataTable dt)
        {
            //YFC 20260304 == Add Choice Wireline or LWD in the screen
            if (rbWireline.Checked)
            {
                //this.projectCellIndex = -1; // Do we need to do this?
                this.wellCellIndex = -1;
                this.suiteCellIndex = -1;
                this.runCellIndex = -1;

                // Remove it from data table
                dt.Columns.Remove(WELL);
                dt.Columns.Remove(WIRELINE_SUITE);
                dt.Columns.Remove(WIRELINE_RUN);
            }
            else
            {
                //this.projectCellIndex = -1; // Do we need to do this?
                this.wellCellIndex = -1;
                this.runCellIndex = -1;

                // Remove it from data table
                dt.Columns.Remove(WELL);
                dt.Columns.Remove(LWD_RUN);
            }
            
        }

        private bool tryToGetWoodsideWellData(RWeb6.BO.Importer.IDataReader reader, ref bool companyNameAtLine1)
        {
            const string WoodsideCompanyName = "WOODSIDE ENERGY";
            try
            {
                bool canParseCompanyName = false;
                companyNameAtLine1 = false;

                // Try to find company name in cell C1
                if (reader.Read())
                {
                    if (reader[2] != null && reader[2].ToString().ToUpper().Contains(WoodsideCompanyName))
                    {
                        canParseCompanyName = true;
                        companyNameAtLine1 = true;
                    }
                }
                else
                {
                    return false;
                }

                // Failing that, try it in cell C2
                if (!canParseCompanyName)
                {
                    if (reader.Read())
                    {
                        // Check whether it contains company name - WOODSIDE ENERGY
                        if (reader[2] == null || !reader[2].ToString().ToUpper().Contains(WoodsideCompanyName))
                        {
                            return false;
                        }
                    }
                    else
                    {
                        return false;
                    }
                }

                // Check well data - start at line 8
                int additionalInfoLine = companyNameAtLine1 ? 7 : 8;
                while (reader.Line < additionalInfoLine)
                {
                    reader.Read();
                }

                getWoodsideAdditionalInfo(reader, ref this.woodsideWellName, ref this.woodsideToolType);

                reader.Read();
                getWoodsideAdditionalInfo(reader, ref this.woodsideField, ref this.woodsideProbeType);

                reader.Read();
                getWoodsideAdditionalInfo(reader, ref this.woodsideRunDate, ref this.woodsideGauge);

                reader.Read();
                getWoodsideAdditionalInfo(reader, ref this.woodsideRig, ref this.woodsideGaugeResolution); // should we also parse the unit?

                reader.Read();
                this.woodsideRT = reader[4].ToString(); // unit?

                reader.Read();
                this.woodsideContractor = reader[4].ToString();

                reader.Close();

                return true;
            }
            catch
            {
                reader.Close();
                return false;
            }
        }

        private static void getWoodsideAdditionalInfo(RWeb6.BO.Importer.IDataReader reader, ref string val1, ref string val2)
        {
            val1 = reader[4].ToString();
            val2 = reader[13].ToString();
        }

        private bool canDoWoodsideImport()
        {
            if (!this.woodsideImport)
            {
                return false;
            }

            //YFC 20260304 == Add Check Wireline or LWD Pressure 
            if (rbWireline.Checked)
            {
                if (!(this.importSheet.Columns.Contains(WIRELINE_SUITE) && this.importSheet.Columns.Contains(WIRELINE_RUN)))
                {
                    return false;
                }
            }
            else
            {
                if (!(this.importSheet.Columns.Contains(LWD_RUN)))
                {
                    return false;
                }
            }

            return true;
        }

        #endregion

        private void panelOptData_VisibleChanged(object sender, EventArgs e)
        {
            // TODO: show scanned data from woodside here?
            if (panelOptData.Visible)
            {
                lblWizardStepMsg.Text = "Enter additional data";

                loadWellPurpose();
                setRigKbUnit();
                loadServiceCompany();

                isOptionalDataValidator = false;
                //YFC 20260304 == Add Choice Check Wireline or LWD in the screen
                if (rbWireline.Checked)
                    SetRunNumberHelper();
                else
                    SetLWDRunNumberHelper(); 

                txtHelperProjectName.Enabled = true;
                txtHelperWellName.Enabled = true;
                txtHelperSuiteNumber.Enabled = true;
                txtHelperRunNumber.Enabled = true;
                if (isTreeViewMainEmpty)
                {
                    SetOptionalDataImportSheet();
                }
                else
                {
                    SetOptionalDataTreeView();
                }

                
                //re-validate the datasheet importer
                if (isOptionalDataValidator)
                {
                    //YFC 20260304 == Add Choice Check Wireline or LWD in the screen
                    if (rbWireline.Checked)
                    {
                        switch (dgvImportSheet.DisplayLayout.Bands[0].Columns[projectCellIndex].Header.Caption) // OR woodside well presence
                        {
                            case WELL:
                                SetWellValidator(1);
                                SetWirelineSuiteValidator(2);
                                SetWirelineRunValidator(3);
                                break;
                            case SUITE:
                                SetWirelineSuiteValidator(1);
                                SetWirelineRunValidator(2);
                                break;
                            default:
                                SetWirelineRunValidator(1);
                                break;
                        }
                    }
                    else
                    {
                        switch (dgvImportSheet.DisplayLayout.Bands[0].Columns[projectCellIndex].Header.Caption) // OR woodside well presence
                        {
                            case WELL:
                                SetWellValidator(1);
                                SetLWDRunValidator(2);
                                break;
                            default:
                                SetLWDRunValidator(1);
                                break;
                        }
                    }
                }

                this.manageWoodsideInfo();
            }
        }

        private void SetWellValidator(int indexCell)
        {
             txtHelperWellName.Text = string.Empty;
             if (dgvImportSheet.Rows[0].Cells[indexCell].Value.ToString() == WELL)
             {
                 txtHelperWellName.Text = dgvImportSheet.Rows[indexRowData].Cells[indexCell].Value.ToString();
                 txtHelperWellName.Enabled = false;
             }

             if (txtHelperWellName.Text == string.Empty)
             {
                 txtHelperWellName.Text = this.canDoWoodsideImport() ? this.woodsideWellName : "New Well";
                 txtHelperWellName.Enabled = true;
             }

             if (wirelineRunSelector.SelectedObject is IWell)
             {
                 txtHelperWellName.Text = wirelineRunSelector.SelectedObject.ToString();
                 txtHelperWellName.Enabled = false;
             }
        }

        private void SetWirelineSuiteValidator(int indexCell)
        {
            txtHelperSuiteNumber.Text = string.Empty;
            if (dgvImportSheet.Rows[0].Cells[indexCell].Value.ToString() == WIRELINE_SUITE)
            {
                txtHelperSuiteNumber.Text = dgvImportSheet.Rows[indexRowData].Cells[indexCell].Value.ToString();
                txtHelperSuiteNumber.Enabled = false;
            }
            
            if (txtHelperSuiteNumber.Text == string.Empty)
                txtHelperSuiteNumber.Enabled = true;
        }

         private void SetWirelineRunValidator(int indexCell)
         {
             txtHelperRunNumber.Text = string.Empty;
             if (dgvImportSheet.Rows[0].Cells[indexCell].Value.ToString() == WIRELINE_RUN)
             {
                 txtHelperRunNumber.Text = dgvImportSheet.Rows[indexRowData].Cells[indexCell].Value.ToString();
                 txtHelperRunNumber.Enabled = false;
             }
             
             if (txtHelperRunNumber.Text == string.Empty)
                 txtHelperRunNumber.Enabled = true;
         }

        //YFC 20260304 == Add Validator for LWD
        private void SetLWDRunValidator(int indexCell)
        {
            txtHelperRunNumber.Text = string.Empty;
            if (dgvImportSheet.Rows[0].Cells[indexCell].Value.ToString() == LWD_RUN)
            {
                txtHelperRunNumber.Text = dgvImportSheet.Rows[indexRowData].Cells[indexCell].Value.ToString();
                txtHelperRunNumber.Enabled = false;
            }

            if (txtHelperRunNumber.Text == string.Empty)
                txtHelperRunNumber.Enabled = true;
        }

        private WirelineRunForImport convertToWirelineRunForImport(WirelineRun runSource )
        {
            WirelineRunForImport run = new WirelineRunForImport();
            run.ID = runSource.ID;
            run.RunNumber = runSource.RunNumber;
            run.WirelineSuite = runSource.WirelineSuite;
            run.Comments = runSource.Comments;
            run.DateTimeOnBottom = runSource.DateTimeOnBottom;
            run.IsForHorner = runSource.IsForHorner;
            run.LogFromDepth = runSource.LogFromDepth;
            run.LogToDepth = runSource.LogFromDepth;
            run.MaxBHT = runSource.MaxBHT;
            run.MaxBHTDepth = runSource.MaxBHTDepth;
            run.RepeatFromDepth = runSource.RepeatFromDepth;
            run.RepeatToDepth = runSource.RepeatToDepth;
            run.RunDate = runSource.RunDate;
            run.Sequence = runSource.Sequence;
            run.ToolString = runSource.ToolString;
            run.LWDRun = runSource.LWDRun;
            run.WirelineMud = run.WirelineMud;
            run.WirelineTool = run.WirelineTool;

            return run;

        }

        private void btnFinish_Click(object sender, EventArgs e)
        {
            try
            {
                //WirelineRun run = wirelineRunSelector.SelectedWirelineRuns[0];
                WirelineRun runSource = wirelineRunSelector.SelectedWirelineRuns[0];
                WirelineRunForImport run = convertToWirelineRunForImport(runSource);

                DataImporter di = new DataImporter(SessionKey);
                di.UnitSystem = unitSystem;

                importedData = getImportSheetData(importSheet);
                object selectedObject = null;
                if (rbWireline.Checked)
                {
                    selectedObject = runSource.WirelineSuite.SideTrack.Well.Project;
                    di.Import(SessionKey, importedData, (IProject)selectedObject, run);
                }
                else
                {
                    selectedObject = runSource.LWDRun.SideTrack.Well.Project;
                    di.ImportLWD(SessionKey, importedData, (IProject)selectedObject, run.LWDRun); 
                }

                updatedRuns = di.UpdatedRuns;

                MessageBox.Show("Process completed successfully.", CAPTION, MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;

                //if (this.canDoWoodsideImport())
                //{
                //    //// Check whether we need to add new project or well
                //    //// TODO: To minimize query, is it possible to use wireline selector to check??
                //    //WellDataFacade facade = new WellDataFacade();
                //    //IList projects = facade.GetAllProjects(this.SessionKey);

                //    //Project selectedProject = null;
                //    //foreach (Project p in projects)
                //    //{
                //    //    if (p.ProjectName.ToUpper() == this.woodsideField.ToUpper())
                //    //    {
                //    //        selectedProject = p;
                //    //        break;
                //    //    }
                //    //}

                //    Project selectedProject = null;
                //    if (runSource.RunType == "LWD")
                //        selectedProject = (Project)runSource.LWDRun.SideTrack.Well.Project;
                //    else
                //        selectedProject = (Project)runSource.WirelineSuite.SideTrack.Well.Project;

                    
                //    if (selectedProject == null)
                //    {
                //        // Create a project and set it as selected object
                //        selectedProject = this.addNewProjectHelper();
                //        this.wirelineRunSelector.addWirelineRunSelectorHelperNoRefresh(selectedProject);
                //    }

                //    if (this.temporaryServiceCompanyAdded)
                //    {
                //        this.saveTemporaryServiceCompany();
                //        this.temporaryServiceCompanyAdded = false;
                //    }

                //    DateTime temp;
                //    DateTime? wirelineHeaderDate = null;
                //    if (DateTime.TryParse(this.woodsideRunDate, out temp))
                //    {
                //        wirelineHeaderDate = temp;
                //    }

                //    di.Import(
                //        SessionKey,
                //        importedData,
                //        selectedProject,
                //        this.woodsideWellName,
                //        (IWellClassification)cboHelperWellPurpose.SelectedItem,
                //        rigKbAboveDatum,
                //        (ContractorTypeLink)cboHelperServiceCompany.SelectedRow.ListObject,
                //        this.woodsideField,
                //        wirelineHeaderDate
                //        );
                //}
                //else if (wirelineRunSelector.SelectedObject == null)
                //{
                //    if (rbWireline.Checked)
                //        SaveWirelineRunSelectorHelper();
                //    else
                //        SaveLWDRunSelectorHelper();
                //}

                //if (!this.canDoWoodsideImport()) // Special case
                //{
                //    //object selectedObject = wirelineRunSelector.SelectedObject;
                //    object selectedObject = null;
                //    //if (run.RunType == "LWD")
                //    //    selectedObject = run.WirelineSuite.SideTrack.Well.Project;
                //    //else
                //    //    selectedObject = run.LWDRun.SideTrack.Well.Project;

                //    if (rbWireline.Checked)
                //    {
                //        selectedObject = runSource.WirelineSuite.SideTrack.Well.Project;

                //        if (selectedObject is IProject)
                //        {
                //            //di.Import(SessionKey, importedData, (IProject)selectedObject, (IWellClassification)cboHelperWellPurpose.SelectedItem, rigKbAboveDatum, (ContractorTypeLink)cboHelperServiceCompany.SelectedRow.ListObject);
                //            di.Import(SessionKey, importedData, (IProject)selectedObject, run); 
                //        }
                //        else if (selectedObject is IWell)
                //        {
                //            di.Import(SessionKey, importedData, (IWell)selectedObject, (ContractorTypeLink)cboHelperServiceCompany.SelectedRow.ListObject);
                //        }
                //        else if (selectedObject is WirelineSuite)
                //        {
                //            di.Import(SessionKey, importedData, (WirelineSuite)selectedObject);
                //        }
                //        else if (selectedObject is WirelineRun)
                //        {
                //            di.Import(SessionKey, importedData, (WirelineRunForImport)selectedObject);
                //        }
                //    }
                //    else
                //    {
                //        selectedObject = runSource.LWDRun.SideTrack.Well.Project;
                //        if (selectedObject is IProject)
                //        {
                //            //di.ImportLWD(SessionKey, importedData, (IProject)selectedObject, (IWellClassification)cboHelperWellPurpose.SelectedItem, rigKbAboveDatum);
                //            di.ImportLWD(SessionKey, importedData, (IProject)selectedObject, run.LWDRun); 
                //        }
                //        else if (selectedObject is IWell)
                //        {
                //            di.ImportLWD(SessionKey, importedData, (IWell)selectedObject);
                //        }
                //        else if (selectedObject is LWDRun)
                //        {
                //            di.ImportLWD(SessionKey, importedData, (LWDRun)selectedObject);
                //        }
                //    }
                    
                //}
                //updatedRuns = di.UpdatedRuns;

                //MessageBox.Show("Process completed successfully.", CAPTION, MessageBoxButtons.OK, MessageBoxIcon.Information);
                //DialogResult = DialogResult.OK;
            }
            catch (PersistenceException ex)
            {
                ErrorDialog.ShowErrorDialog(ex);
                DialogResult = DialogResult.Cancel;
            }
            catch (RWeb6Exception ex)
            {
                ErrorDialog.ShowErrorDialog(ex);
                DialogResult = DialogResult.Cancel;
            }
            catch (SecurityException)
            {
                DialogResult = DialogResult.Cancel;
                throw;
            }
            catch (Exception ex)
            {
                ErrorDialog.ShowErrorDialog(ex);
                DialogResult = DialogResult.Cancel;
            }
        }

        private void dgvImportSheet_KeyUp(object sender, KeyEventArgs e)
        {
            UltraGrid grid = (UltraGrid)sender;

            FormUtility.UltraGridKeyUpPerformAction(grid, e.KeyCode);
        }

        #endregion

        #region Static members

        //YFC 20260304 Add Type for Import LWD
        public DialogResult Show(Type importTarget, Type importLWDTarget, UnitSystem unitSystem, IProject project, IWell well, IBridgeService bridgeService)
        {
            this.unitSystem = unitSystem;
            this.bridgeService = bridgeService;
            ImportTarget = importTarget;
            ImportLWDTarget = importLWDTarget;
            destProject = project;
            destWell = well;
            return ShowDialog();
        }

        //public DialogResult Show(Type importTarget, UnitSystem unitSystem, IProject project, IWell well,IBridgeService bridgeService)
        //{
        //    this.unitSystem = unitSystem;
        //    this.bridgeService = bridgeService;
        //    ImportTarget = importTarget;
        //    destProject = project;
        //    destWell = well;
        //    return ShowDialog();
        //}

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
            if (cboHelperWellRigKbUnit.SelectedItem == null)
            {
                UnitPreference up = UnitSetter.GetUnitPreference(typeof(Well).GetProperty("RigKBAboveDatum"));//UnitFactory.CreateUnitPreference(SessionKey, typeof(Well).GetProperty("RigKBAboveDatum"));
                cboHelperWellRigKbUnit.DataSource = up.UnitCategory.Units;
                cboHelperWellRigKbUnit.SelectedIndex = cboHelperWellRigKbUnit.FindStringExact(up.GetUnit(unitSystem).UnitName);

                txtHelperWellRigKb.Text = string.Empty;
                txtHelperWellRigKb.Enabled = true;
                cboHelperWellRigKbUnit.Enabled = true;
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
                    showPanel(panelFinish);
                    break;    
                //case 5:
                //    if (wirelineRunSelector.SelectedObject is IProject || wirelineRunSelector.SelectedObject is IWell || wirelineRunSelector.SelectedObject == null)
                //    {
                //        showPanel(panelOptData);
                //        break;
                //    }
                //    step++;
                //    goto case 6;
                //case 6:
                //    showPanel(panelFinish);
                //    break;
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
                MessageBox.Show("Please enter a file path.", CAPTION, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtFilePath.Focus();
                return false;
            }

            if (!System.IO.File.Exists(txtFilePath.Text))
            {
                MessageBox.Show("File doesn't exist.", CAPTION, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtFilePath.Focus();
                return false;
            }
            return true;
        }

        private bool isStepTwoValid()
        {
            if (rbtOther.Checked && txtDelimiter.Text.Length == 0)
            {
                MessageBox.Show("Please specify a delimiter.", CAPTION, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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
            catch (DuplicateNameException dex)
            {
                buildImportSheetLayout();
                MessageBox.Show(dex.Message, "Duplicate Column", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            catch (Exception ex)
            {
                buildImportSheetLayout();
                ErrorDialog.ShowErrorDialog(ex);
                return false;
            }

            bool isDepthTVDSSColumnSelected = importSheet.Columns.Contains(DEPTH_TVDSS);
            bool isFSIPColumnSelected = importSheet.Columns.Contains(FSIP);

            string message = string.Empty;
            if (!isDepthTVDSSColumnSelected)
            {
                message = "Depth TVD";
            }
            else if (!isFSIPColumnSelected)
            {
                message = "FSIP";
            }

            if (!string.IsNullOrEmpty(message))
            {
                MessageBox.Show("You have not mapped column for " + message, CAPTION, MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            if (importSheet.Select("Select = true").Length == 0 || totalImportedColumn == 0)
            {
                buildImportSheetLayout();
                MessageBox.Show("No data to import.", CAPTION, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Check for woodside import
            this.woodsideImport = false;
            //if (!isProjectColumnSelected && !isWellColumnSelected && this.woodsideAdditionalInfoIsAvailable) // If user map project or well, just use usual import
            if (this.woodsideAdditionalInfoIsAvailable) // If user map project or well, just use usual import
            {
                //RWeb6.BO.Importer.IDataReader reader = getReader(this.txtFilePath.Text);
                this.woodsideImport = true; // tryToGetWoodsideWellData(reader, ref woodsideCompanyNameAtLine1);
            }

            return true;
        }

            ////YFC 20260304 == Add Choice Wireline or LWD in the screen
            //if (rbWireline.Checked)
            //{
            //    //bool isRunColumnSelected = importSheet.Columns.Contains(WIRELINE_RUN);
            //    //bool isSuiteColumnSelected = importSheet.Columns.Contains(WIRELINE_SUITE);
            //    //bool isWellColumnSelected = importSheet.Columns.Contains(WELL);
            //    //bool isProjectColumnSelected = importSheet.Columns.Contains(PROJECT);
            //    bool isDepthTVDSSColumnSelected = importSheet.Columns.Contains(DEPTH_TVDSS);
            //    bool isFSIPColumnSelected = importSheet.Columns.Contains(FSIP);

                
            //    string message = string.Empty;
            //    if (!isDepthTVDSSColumnSelected)
            //    {
            //        message = "Depth TVD";
            //    }
            //    else if (!isFSIPColumnSelected)
            //    {
            //        message = "FSIP";
            //    }

            //    if (!string.IsNullOrEmpty(message))
            //    {
            //        MessageBox.Show("You have not mapped column for " + message, CAPTION, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //        buildImportSheetLayout();
            //        return false;
            //    }
                

            //    //if (isProjectColumnSelected || isWellColumnSelected || isSuiteColumnSelected || isRunColumnSelected || isDepthTVDSSColumnSelected || isFSIPColumnSelected)
            //    //{
            //    //    string message = string.Empty;

            //    //    if (isProjectColumnSelected)
            //    //    {
            //    //        if (!isWellColumnSelected && !isSuiteColumnSelected && !isRunColumnSelected && !isDepthTVDSSColumnSelected && !isFSIPColumnSelected)
            //    //        {
            //    //            message = "Well, Wireline Suite, Wireline Run, Depth TVD and FSIP";
            //    //        }
            //    //        else if (!isWellColumnSelected && !isSuiteColumnSelected && !isRunColumnSelected && !isDepthTVDSSColumnSelected)
            //    //        {
            //    //            message = "Well, Wireline Suite, Wireline Run and  Depth TVD";
            //    //        }
            //    //        else if (!isWellColumnSelected && !isSuiteColumnSelected && !isRunColumnSelected)
            //    //        {
            //    //            message = "Well, Wireline Suite and Wireline Run";
            //    //        }
            //    //        else if (!isWellColumnSelected && !isSuiteColumnSelected)
            //    //        {
            //    //            message = "Well and Wireline Suite";
            //    //        }
            //    //        else if (!isWellColumnSelected && !isRunColumnSelected)
            //    //        {
            //    //            message = "Well and Wireline Run";
            //    //        }
            //    //        else if (!isSuiteColumnSelected && !isRunColumnSelected)
            //    //        {
            //    //            message = "Wireline Suite and Wireline Run";
            //    //        }
            //    //        else if (isWellColumnSelected && isRunColumnSelected && !isSuiteColumnSelected)
            //    //        {
            //    //            message = "Wireline Suite";
            //    //        }
            //    //        else if (isWellColumnSelected && !isRunColumnSelected)
            //    //        {
            //    //            message = "Wireline Run";
            //    //        }
            //    //        else if (!isWellColumnSelected)
            //    //        {
            //    //            message = WELL;
            //    //        }
            //    //        else if (!isDepthTVDSSColumnSelected)
            //    //        {
            //    //            message = "Depth TVD";
            //    //        }
            //    //        else if (!isFSIPColumnSelected)
            //    //        {
            //    //            message = "FSIP";
            //    //        }
            //    //    }
            //    //    else if (isWellColumnSelected)
            //    //    {
            //    //        if (!isSuiteColumnSelected && !isRunColumnSelected && isDepthTVDSSColumnSelected && isFSIPColumnSelected)
            //    //        {
            //    //            message = "Wireline Suite, Wireline Run, Depth TVD and FSIP";
            //    //        }
            //    //        else if (!isSuiteColumnSelected && !isRunColumnSelected && isDepthTVDSSColumnSelected)
            //    //        {
            //    //            message = "Wireline Suite, Wireline Run and Depth TVD";
            //    //        }
            //    //        else if (!isSuiteColumnSelected && !isRunColumnSelected)
            //    //        {
            //    //            message = "Wireline Suite and Wireline Run";
            //    //        }
            //    //        else if (isSuiteColumnSelected && !isRunColumnSelected)
            //    //        {
            //    //            message = "Wireline Run";
            //    //        }
            //    //        else if (!isSuiteColumnSelected)
            //    //        {
            //    //            message = "Wireline Suite";
            //    //        }
            //    //        else if (!isDepthTVDSSColumnSelected)
            //    //        {
            //    //            message = "Depth TVD";
            //    //        }
            //    //        else if (!isFSIPColumnSelected)
            //    //        {
            //    //            message = "FSIP";
            //    //        }
            //    //    }
            //    //    else if (!isWellColumnSelected)
            //    //    {
            //    //        message = WELL;
            //    //    }
            //    //    else if (!isRunColumnSelected)
            //    //    {
            //    //        message = "Wireline Run";
            //    //    }
            //    //    else if (!isDepthTVDSSColumnSelected)
            //    //    {
            //    //        message = "Depth TVD";
            //    //    }
            //    //    else if (!isFSIPColumnSelected)
            //    //    {
            //    //        message = "FSIP";
            //    //    }

            //    //    if (!string.IsNullOrEmpty(message))
            //    //    {
            //    //        MessageBox.Show("You have not mapped column for " + message, CAPTION, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    //        buildImportSheetLayout();
            //    //        return false;
            //    //    }
            //    //}

            //    if (!validateUnits())
            //    {
            //        buildImportSheetLayout();
            //        return false;
            //    }

            //    if (!allUnitsCompatible())
            //    {
            //        buildImportSheetLayout();
            //        return false;
            //    }

            //    if (importSheet.Select("Select = true").Length == 0 || totalImportedColumn == 0)
            //    {
            //        buildImportSheetLayout();
            //        MessageBox.Show("No data to import.", CAPTION, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //        return false;
            //    }

            //    // Check for woodside import
            //    this.woodsideImport = false;
            //    //if (!isProjectColumnSelected && !isWellColumnSelected && this.woodsideAdditionalInfoIsAvailable) // If user map project or well, just use usual import
            //    if (this.woodsideAdditionalInfoIsAvailable) // If user map project or well, just use usual import
            //    {
            //        //RWeb6.BO.Importer.IDataReader reader = getReader(this.txtFilePath.Text);
            //        this.woodsideImport = true; // tryToGetWoodsideWellData(reader, ref woodsideCompanyNameAtLine1);
            //    }
            //}
            //else
            //{
            //    //bool isRunColumnSelected = importSheet.Columns.Contains(LWD_RUN);
            //    //bool isWellColumnSelected = importSheet.Columns.Contains(WELL);
            //    //bool isProjectColumnSelected = importSheet.Columns.Contains(PROJECT);
            //    bool isDepthTVDSSColumnSelected = importSheet.Columns.Contains(DEPTH_TVDSS);
            //    bool isFSIPColumnSelected = importSheet.Columns.Contains(FSIP);

                
            //    string message = string.Empty;
            //    if (!isDepthTVDSSColumnSelected)
            //    {
            //        message = "Depth TVD";
            //    }
            //    else if (!isFSIPColumnSelected)
            //    {
            //        message = "FSIP";
            //    }

            //    if (!string.IsNullOrEmpty(message))
            //    {
            //        MessageBox.Show("You have not mapped column for " + message, CAPTION, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //        buildImportSheetLayout();
            //        return false;
            //    }
                

            //    //if (isProjectColumnSelected || isWellColumnSelected || isRunColumnSelected || isDepthTVDSSColumnSelected || isFSIPColumnSelected)
            //    //{
            //    //    string message = string.Empty;

            //    //    if (isProjectColumnSelected)
            //    //    {
            //    //        if (!isWellColumnSelected && !isRunColumnSelected && !isDepthTVDSSColumnSelected && !isFSIPColumnSelected)
            //    //        {
            //    //            message = "Well, LWD Run, Depth TVD and FSIP";
            //    //        }
            //    //        else if (!isWellColumnSelected && !isRunColumnSelected && !isDepthTVDSSColumnSelected)
            //    //        {
            //    //            message = "Well, LWD Run and Depth TVD";
            //    //        }
            //    //        else if (!isWellColumnSelected && !isRunColumnSelected)
            //    //        {
            //    //            message = "Well and LWD Run";
            //    //        }
            //    //        else if (isWellColumnSelected && !isRunColumnSelected)
            //    //        {
            //    //            message = "LWD Run";
            //    //        }
            //    //        else if (!isWellColumnSelected)
            //    //        {
            //    //            message = WELL;
            //    //        }
            //    //        else if (!isDepthTVDSSColumnSelected)
            //    //        {
            //    //            message = "Depth TVD";
            //    //        }
            //    //        else if (!isFSIPColumnSelected)
            //    //        {
            //    //            message = "FSIP";
            //    //        }
            //    //    }
            //    //    else if (isWellColumnSelected)
            //    //    {
            //    //        if (!isRunColumnSelected && !isDepthTVDSSColumnSelected && !isFSIPColumnSelected)
            //    //        {
            //    //            message = "LWD Run, Depth TVD and FSIP";
            //    //        }
            //    //        else if (!isRunColumnSelected && !isDepthTVDSSColumnSelected)
            //    //        {
            //    //            message = "LWD Run and Depth TVD";
            //    //        }
            //    //        else if (!isRunColumnSelected )
            //    //        {
            //    //            message = "LWD Run";
            //    //        }
            //    //        else if (!isDepthTVDSSColumnSelected)
            //    //        {
            //    //            message = "Depth TVD";
            //    //        }
            //    //        else if (!isFSIPColumnSelected)
            //    //        {
            //    //            message = "FSIP";
            //    //        }
            //    //    }
            //    //    else if (!isWellColumnSelected)
            //    //    {
            //    //        message = WELL;
            //    //    }
            //    //    else if (!isRunColumnSelected)
            //    //    {
            //    //        message = "LWD Run";
            //    //    }
            //    //    else if (!isDepthTVDSSColumnSelected)
            //    //    {
            //    //        message = "Depth TVD";
            //    //    }
            //    //    else if (!isFSIPColumnSelected)
            //    //    {
            //    //        message = "FSIP";
            //    //    }

            //    //    if (!string.IsNullOrEmpty(message))
            //    //    {
            //    //        MessageBox.Show("You have not mapped column for " + message, CAPTION, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    //        buildImportSheetLayout();
            //    //        return false;
            //    //    }
            //    //}

            //    if (!validateUnits())
            //    {
            //        buildImportSheetLayout();
            //        return false;
            //    }

            //    if (!allUnitsCompatible())
            //    {
            //        buildImportSheetLayout();
            //        return false;
            //    }

            //    if (importSheet.Select("Select = true").Length == 0 || totalImportedColumn == 0)
            //    {
            //        buildImportSheetLayout();
            //        MessageBox.Show("No data to import.", CAPTION, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //        return false;
            //    }

            //    // Check for woodside import
            //    this.woodsideImport = false;
            //    //if (!isProjectColumnSelected && !isWellColumnSelected && this.woodsideAdditionalInfoIsAvailable) // If user map project or well, just use usual import
            //    if (this.woodsideAdditionalInfoIsAvailable) // If user map project or well, just use usual import
            //    {
            //        //RWeb6.BO.Importer.IDataReader reader = getReader(this.txtFilePath.Text);
            //        this.woodsideImport = true; // tryToGetWoodsideWellData(reader, ref woodsideCompanyNameAtLine1);
            //    }
            //}
            

            

        //    return true;
        //}

        private bool isStepFourValid()
        {
            // TODO: in woodside case, we check whether there is well data available, if so change level of wireline selector
            // to project and show message "Please select project where well 'bla' will be created"

            if (wirelineRunSelector.SelectedWirelineRuns.Length  == 0)
            {
                MessageBox.Show(string.Format("Please select a run !", lblWizardStepMsg.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                wirelineRunSelector.Focus();
                return false;
            }

            WirelineRun runSelected = wirelineRunSelector.SelectedWirelineRuns[0]; 
            ////if (wirelineRunSelector.SelectedObject == null)
            //if (runSelected == null)
            //{
            //    MessageBox.Show(string.Format("Please {0} !", lblWizardStepMsg.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    wirelineRunSelector.Focus();
            //    return false;
            //}

            if (rbWireline.Checked)
            {
                if (runSelected.RunType == sLWD )
                {
                    MessageBox.Show(string.Format("The run is not listed under the Run Type you choose previously !", lblWizardStepMsg.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    wirelineRunSelector.Focus();
                    return false;
                }
            }

            if (rbLWD.Checked)
            {
                if (runSelected.RunType == sWIRELINE )
                {
                    MessageBox.Show(string.Format("The run is not listed under the Run Type you choose previously !", lblWizardStepMsg.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    wirelineRunSelector.Focus();
                    return false;
                }
            }
                return true;
            
        }

        private bool isStepFiveValid()
        {
            //Project
            if (String.IsNullOrEmpty(txtHelperProjectName.Text.Trim()))
            {
                MessageBox.Show("Please Enter Project Name !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            //Well
            if (String.IsNullOrEmpty(txtHelperWellName.Text.Trim()))
            {
                MessageBox.Show("Please Enter Well Name !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!(cboHelperWellPurpose.SelectedItem is IWellClassification))
            {
                MessageBox.Show("Please Select Well Purpose !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboHelperWellPurpose.Focus();
                return false;
            }

            double dblRigKb;
            if (double.TryParse(txtHelperWellRigKb.Text.Trim(), out dblRigKb))
            {
                rigKbAboveDatum.SetValue(dblRigKb, (Unit)cboHelperWellRigKbUnit.SelectedItem);
            }
            else
            {
                txtHelperWellRigKb.Text = string.Empty;
                MessageBox.Show("Please Enter Rig KB Above Datum Value !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHelperWellRigKb.Focus();
                return false;
            }

            if (rbWireline.Checked)
            {
                //Suite
                if (String.IsNullOrEmpty(txtHelperSuiteNumber.Text.Trim()))
                {
                    MessageBox.Show("Please Enter Suite Number !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (cboHelperServiceCompany.SelectedRow == null)
                {
                    MessageBox.Show("Please Select Service Company !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboHelperServiceCompany.Focus();
                    return false;
                }
            }
            

            

            //Run
            if (String.IsNullOrEmpty(txtHelperRunNumber.Text.Trim()))
            {
                MessageBox.Show("Please Enter Run Number !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private RWeb6.BO.Importer.IDataReader getReader(string filePath)
        {
            try
            {
                RWeb6.BO.Importer.IDataReader reader = null;
                if (rbtComma.Checked)
                {
                    reader = new CsvReader(filePath);
                }
                else if (rbtTab.Checked)
                {
                    reader = new TabDelimitedReader(filePath);
                }
                else if (rbtOther.Checked)
                {
                    reader = new CharDelimitedReader(filePath, txtDelimiter.Text[0]);
                }
                return reader;
            }
            catch (System.IO.IOException ex)
            {
                throw new Exception("File is open. Please close it before attempting the import again.", ex);
            }
        }

        private bool validateUnits()
        {
            bool validated = true;
            for (int i = 0; i < importSheet.Columns.Count; i++)
            {
                //YFC 20260304 == Add Choice Wireline or LWD in the screen
                string property = importSheet.Columns[i].ColumnName;
                if (rbWireline.Checked)
                {
                    Type type = typeof(FormationWirelinePressureData);
                    PropertyInfo pi = type.GetProperty(property);
                    if (pi != null)
                    {
                        if (typeof(QtyBase).IsAssignableFrom(pi.PropertyType))
                        {
                            if (((DataImportColumn)importSheet.Columns[i]).Unit == null)
                            {
                                MessageBox.Show("You have not selected unit for " + property, CAPTION, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                dgvImportSheet.Rows[0].Cells[i].Selected = true;
                                dgvImportSheet.Rows[1].Cells[i].Value = string.Empty;
                                validated = false;
                                break;
                            }
                        }
                    }
                }
                else
                {
                    Type type = typeof(FormationLWDPressureData);
                    PropertyInfo pi = type.GetProperty(property);
                    if (pi != null)
                    {
                        if (typeof(QtyBase).IsAssignableFrom(pi.PropertyType))
                        {
                            if (((DataImportColumn)importSheet.Columns[i]).Unit == null)
                            {
                                MessageBox.Show("You have not selected unit for " + property, CAPTION, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                dgvImportSheet.Rows[0].Cells[i].Selected = true;
                                dgvImportSheet.Rows[1].Cells[i].Value = string.Empty;
                                validated = false;
                                break;
                            }
                        }
                    }
                }
            }
            return validated;
        }

        private void loadServiceCompany()
        {
            if (cboHelperServiceCompany.SelectedRow == null)
            {
                refreshServiceCompany();
            }
        }

        private void refreshServiceCompany()
        {
            ContractorsFacade cdFacade = new ContractorsFacade();

            cboHelperServiceCompany.DisplayLayout.Override.HeaderAppearance.TextHAlign = HAlign.Center;
            cboHelperServiceCompany.DisplayLayout.Override.DefaultColWidth = 150;
            //cboHelperServiceCompany.SetDataBinding(cdFacade.GetAllContratorTypeLink(SessionKey, "Wireline Logging"), "");
            cboHelperServiceCompany.SetDataBinding(this.getAllServiceCompany(), "");
            cboHelperServiceCompany.DisplayMember = "Contractor";
            cboHelperServiceCompany.Rows.Band.SortedColumns.Add("ContractorType", false);
            cboHelperServiceCompany.SetInitialValue(null, "Please Select");

            foreach (UltraGridColumn column in cboHelperServiceCompany.DisplayLayout.Bands[0].Columns)
            {
                if (column.Key != "Contractor" && column.Key != "ContractorType")
                {
                    column.Hidden = true;
                }
            }
        }

        private void loadWellPurpose()
        {
            if (cboHelperWellPurpose.SelectedItem == null)
            {
                IList listPurposes = new WellDataFacade().GetWellClassificationListByType(SessionKey, WellClassificationType.P);

                cboHelperWellPurpose.Items.Clear();

                foreach (IWellClassification wc in listPurposes)
                {
                    cboHelperWellPurpose.Items.Add(wc);
                }

                cboHelperWellPurpose.Items.Insert(0, "Please Select");
                cboHelperWellPurpose.SelectedIndex = 0;
                cboHelperWellPurpose.Enabled = true;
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
            importSheet = removeUnitFromColumnHeader(createFixedColumn(importedData));

            for (int i = 0; i < importSheet.Rows.Count; i++ )
            {
                int removeImportSheetRow = 0;
                for (int j = 1; j < importSheet.DefaultView.Table.Rows[i].ItemArray.Length; j++ )
                {
                    if (importSheet.DefaultView.Table.Rows[i].ItemArray[j].ToString() == string.Empty)
                    {
                        removeImportSheetRow++;
                    }
                }

                if (removeImportSheetRow == importSheet.Columns.Count - 1)
                {
                    importSheet.Rows.RemoveAt(i);
                }
            }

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

                //YFC Update get property base option in the screen Wireline or LWD
                if (rbWireline.Checked)
                {
                    foreach (PropertyInfo pi in importTarget.GetProperties())
                    {
                        if (!FormUtility.IsPropertyBrowsable(pi))
                            continue;

                        string displayName = FormUtility.GetDisplayName(pi) ?? pi.Name;
                        if (displayName != PROJECT && displayName != WELL && displayName != SUITE && displayName != RUN) //YFC20260506 = Exclude for project, well, suite and run
                        {
                            ValueListItem vli = new ValueListItem(pi.Name, displayName);
                            vl.ValueListItems.Add(vli);
                        }
                    }
                }
                else
                {
                    foreach (PropertyInfo pi in importLWDTarget.GetProperties())
                    {
                        if (!FormUtility.IsPropertyBrowsable(pi))
                            continue;

                        string displayName = FormUtility.GetDisplayName(pi) ?? pi.Name;
                        if (displayName != PROJECT && displayName != WELL && displayName != RUN) //YFC20260506 = Exclude for project, well and run
                        {
                            ValueListItem vli = new ValueListItem(pi.Name, displayName);
                            vl.ValueListItems.Add(vli);
                        }
                        
                    }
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
            //YFC 20260304 == Add Choice Wireline or LWD in the screen
            if (rbWireline.Checked)
            {
                foreach (PropertyInfo pi in typeof(FormationWirelinePressureData).GetProperties())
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
            else
            {
                foreach (PropertyInfo pi in typeof(FormationLWDPressureData).GetProperties())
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
            
        }

        private string getPropertyNameFromAttribute(string attributeValue)
        {
            if (displayNameCustomAttributes.ContainsKey(attributeValue))
                return (string)displayNameCustomAttributes[attributeValue];

            return string.Empty;
        }

        private string setExcludedColumn(string destColumn)
        {
            if (destColumn == PROJECT && destProject != null)
                return NotToImportColumnName;

            return destColumn == WELL && destWell != null ? NotToImportColumnName : destColumn;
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

                //Add YFC20260304 == Add Choice Wireline or LWD in the screen
                if (rbWireline.Checked)
                {
                    Type type = typeof(FormationWirelinePressureData);
                    PropertyInfo pi = type.GetProperty(property);
                    if (pi != null)
                    {
                        if (typeof(QtyBase).IsAssignableFrom(pi.PropertyType))
                        {
                            UnitPreference up = UnitSetter.GetUnitPreference(pi);//UnitFactory.CreateUnitPreference(SessionKey, pi);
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
                }
                else
                {
                    Type type = typeof(FormationLWDPressureData);
                    PropertyInfo pi = type.GetProperty(property);
                    if (pi != null)
                    {
                        if (typeof(QtyBase).IsAssignableFrom(pi.PropertyType))
                        {
                            UnitPreference up = UnitSetter.GetUnitPreference(pi);//UnitFactory.CreateUnitPreference(SessionKey, pi);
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
                    //Add YFC 20260304 == Add Choice Wireline or LWD in the screen
                    if (rbWireline.Checked)
                    {
                        Type type = typeof(FormationWirelinePressureData);
                        PropertyInfo pi = type.GetProperty(property);
                        if (pi != null)
                        {
                            if (typeof(QtyBase).IsAssignableFrom(pi.PropertyType))
                            {
                                if (!(typeof(QtyPressure).IsAssignableFrom(pi.PropertyType)))
                                {
                                    UnitPreference up = UnitSetter.GetUnitPreference(pi);//UnitFactory.CreateUnitPreference(SessionKey, pi);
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
                    else
                    {
                        Type type = typeof(FormationLWDPressureData);
                        PropertyInfo pi = type.GetProperty(property);
                        if (pi != null)
                        {
                            if (typeof(QtyBase).IsAssignableFrom(pi.PropertyType))
                            {
                                if (!(typeof(QtyPressure).IsAssignableFrom(pi.PropertyType)))
                                {
                                    UnitPreference up = UnitSetter.GetUnitPreference(pi);//UnitFactory.CreateUnitPreference(SessionKey, pi);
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
            if (e.Cell.Row.Index == 0) // field row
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

                //YFC 202060304 == Add Choice Wireline or LWD in the screen
                if (rbWireline.Checked)
                {
                    Type type = typeof(FormationWirelinePressureData);
                    PropertyInfo pi = type.GetProperty(destCol);
                    if (pi != null)
                    {
                        if (typeof(QtyBase).IsAssignableFrom(pi.PropertyType))
                        {
                            UnitPreference up = UnitSetter.GetUnitPreference(pi);// UnitFactory.CreateUnitPreference(SessionKey, pi);      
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
                }
                else
                {
                    Type type = typeof(FormationLWDPressureData);
                    PropertyInfo pi = type.GetProperty(destCol);
                    if (pi != null)
                    {
                        if (typeof(QtyBase).IsAssignableFrom(pi.PropertyType))
                        {
                            UnitPreference up = UnitSetter.GetUnitPreference(pi);// UnitFactory.CreateUnitPreference(SessionKey, pi);      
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
                }
                

                validateDataOnImportSheet();
            }

            else if (e.Cell.Row.Index == 1) // unit row
            {
                UltraGridCell fieldCell = dgvImportSheet.Rows[0].Cells[e.Cell.Column];
                string destCol = fieldCell.Value.ToString();
                string unit = e.Cell.Value.ToString();
                unit = correctUnit(unit);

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
                        DataImportColumn dataImportColumn = (DataImportColumn)col;

                        if (!String.IsNullOrEmpty(unit))
                        {
                            dataImportColumn.Unit = UnitFactory.CreateUnit(unit);
                        }
                        break;
                    }
                }
            }
        }

        private string correctUnit(string unit)
        {
            switch (unit)
            {
                case "C":
                    return "degC";
                case "F":
                    return "degF";
                default:
                    return unit;
            }
        }

        private string getUnitFromImportFile(int columnIndex)
        {
            Unit unit = ((DataImportColumn)importedData.Columns[columnIndex]).Unit;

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
                MessageBox.Show("Can not include invalid data for import.", CAPTION, MessageBoxButtons.OK, MessageBoxIcon.Warning);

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
                    MessageBox.Show("Cannot include invalid data for import.", CAPTION, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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
                //YFC 20260304 == Add Choice Wireline or LWD in the screen
                if (rbWireline.Checked)
                {
                    FormationWirelinePressureData obj = new FormationWirelinePressureData();
                    if (!tryPopulateFormationPressureData(importSheet, i, obj))
                    {
                        result = false;
                    }
                }
                else
                {
                    FormationLWDPressureData obj = new FormationLWDPressureData();
                    if (!tryPopulateFormationLWDPressureData(importSheet, i, obj))
                    {
                        result = false;
                    }
                }
            }
            return result;
        }

        private bool validateDataOnImportSheet(int rowIndex, bool clickSelectField)
        {
            bool result = true;
            //YFC 20260304 == Add Choice Wireline or LWD in the screen
            if (rbWireline.Checked)
            {
                FormationWirelinePressureData obj = new FormationWirelinePressureData();
                if (!tryPopulateFormationPressureData(importSheet, rowIndex, obj))
                {
                    result = false;
                }
            }
            else
            {
                FormationLWDPressureData obj = new FormationLWDPressureData();
                if (!tryPopulateFormationLWDPressureData(importSheet, rowIndex, obj))
                {
                    result = false;
                }
            }

            if (!clickSelectField)
            {
                if (result && rowIndex > 1)
                    importSheet.Rows[rowIndex][0] = true;
            }

            return result;
        }

        private bool tryPopulateFormationPressureData(DataTable data, int row, FormationWirelinePressureData obj)
        {
            bool result = true;

            //First set up the units
            UnitSetter uSetter = new UnitSetter(unitSystem);
            uSetter.SetUnits(obj);

            Type type = typeof(FormationWirelinePressureData);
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
                                            UnitPreference up = UnitSetter.GetUnitPreference(pi);//UnitFactory.CreateUnitPreference(SessionKey, pi);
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

        //YFC 2026 == Add Choice Wireline or LWD in the screen
        private bool tryPopulateFormationLWDPressureData(DataTable data, int row, FormationLWDPressureData obj)
        {
            bool result = true;

            //First set up the units
            UnitSetter uSetter = new UnitSetter(unitSystem);
            uSetter.SetUnits(obj);

            Type type = typeof(FormationLWDPressureData);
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
                                            UnitPreference up = UnitSetter.GetUnitPreference(pi);//UnitFactory.CreateUnitPreference(SessionKey, pi);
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
            totalImportedColumn = 0;

            //YFC 20260304 == Add Choice Check Wireline or LWD in the screen
            if (rbWireline.Checked)
            {
                for (int j = 1; j < dgvImportSheet.DisplayLayout.Bands[0].Columns.Count; j++)
                {
                    if (dgvImportSheet.Rows[0].Cells[j].Value != null)
                    {
                        //importSheet.Columns[j].ColumnName = dgvImportSheet.Rows[0].Cells[j].Value.ToString();
                        //totalImportedColumn++;

                        if (dgvImportSheet.Rows[0].Cells[j].Value.ToString() == PROJECT)
                        {
                            projectCellIndex = j;
                        }

                        if (dgvImportSheet.Rows[0].Cells[j].Value.ToString() == WELL)
                        {
                            wellCellIndex = j;
                        }

                        if (dgvImportSheet.Rows[0].Cells[j].Value.ToString() == WIRELINE_SUITE)
                        {
                            suiteCellIndex = j;
                        }

                        if (dgvImportSheet.Rows[0].Cells[j].Value.ToString() == WIRELINE_RUN)
                        {
                            runCellIndex = j;
                        }


                        if (dgvImportSheet.Rows[0].Cells[j].Value.ToString() == NotToImportColumnName)
                        {
                            importSheet.Columns[j].ColumnName = "_not_to_import_" + j;
                        }
                        else
                        {
                            importSheet.Columns[j].ColumnName = dgvImportSheet.Rows[0].Cells[j].Value.ToString();
                            totalImportedColumn++;
                        }
                    }
                }
            }
            else
            {
                for (int j = 1; j < dgvImportSheet.DisplayLayout.Bands[0].Columns.Count; j++)
                {
                    if (dgvImportSheet.Rows[0].Cells[j].Value != null)
                    {
                        //importSheet.Columns[j].ColumnName = dgvImportSheet.Rows[0].Cells[j].Value.ToString();
                        //totalImportedColumn++;

                        if (dgvImportSheet.Rows[0].Cells[j].Value.ToString() == PROJECT)
                        {
                            projectCellIndex = j;
                        }

                        if (dgvImportSheet.Rows[0].Cells[j].Value.ToString() == WELL)
                        {
                            wellCellIndex = j;
                        }

                        if (dgvImportSheet.Rows[0].Cells[j].Value.ToString() == LWD_RUN)
                        {
                            runCellIndex = j;
                        }

                        if (dgvImportSheet.Rows[0].Cells[j].Value.ToString() == NotToImportColumnName)
                        {
                            importSheet.Columns[j].ColumnName = "_not_to_import_" + j;
                        }
                        else
                        {
                            importSheet.Columns[j].ColumnName = dgvImportSheet.Rows[0].Cells[j].Value.ToString();
                            totalImportedColumn++;
                        }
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
                case unitStatus.Compatible:
                    unitCell.Appearance.BackColor = Color.WhiteSmoke;
                    unitCell.Appearance.FontData.Italic = DefaultableBoolean.False;
                    unitCell.ToolTipText = "";
                    break;
                case unitStatus.Incompatible:
                    unitCell.Appearance.BackColor = Color.Pink;
                    unitCell.Appearance.FontData.Italic = DefaultableBoolean.False;
                    unitCell.ToolTipText = "Incompatible unit with selected destination column.";
                    break;
                case unitStatus.Prefered:
                    unitCell.Appearance.BackColor = Color.LightYellow;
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
                    MessageBox.Show("One or more units are not compatible.", CAPTION, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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
    
        #region ISessionKeyProvider Members

        private readonly string _sessionKey = Guid.NewGuid().ToString();

        public string SessionKey
        {
            get { return _sessionKey; }
        }

        #endregion

        private void cboHelperServiceCompany_AfterDropDown(object sender, EventArgs e)
        {
            if (cboHelperServiceCompany.SelectedRow == null)
            {
                cboHelperServiceCompany.SelectedRow = cboHelperServiceCompany.Rows[0];
            }
        }

        private void cboHelperWellPurpose_DropDown(object sender, EventArgs e)
        {
            if (cboHelperWellPurpose.Items[0] is string)
            {
                cboHelperWellPurpose.Items.RemoveAt(0);
                cboHelperWellPurpose.SelectedIndex = 0;
            }
        }
        
        private void SaveWirelineRunSelectorHelper()
        {
            if (wirelineRunSelector.Level == typeof(IProject))
            {
                wirelineRunSelector.addWirelineRunSelectorHelper(addNewProjectHelper());
            }
            else if (wirelineRunSelector.Level == typeof(IWell))
            {
                wirelineRunSelector.addWirelineRunSelectorHelper(addNewProjectHelper(), addNewWellHelper());
            }
            else if (wirelineRunSelector.Level == typeof(WirelineSuite))
            {
                wirelineRunSelector.addWirelineRunSelectorHelper(addNewProjectHelper(), addNewWellHelper(), addNewSuiteHelper());
            }
            else 
            {
                wirelineRunSelector.addWirelineRunSelectorHelper(addNewProjectHelper(), addNewWellHelper(), addNewSuiteHelper(), addNewRunHelper());
            }
        }

        private void SaveLWDRunSelectorHelper()
        {
            if (wirelineRunSelector.Level == typeof(IProject))
            {
                wirelineRunSelector.addWirelineRunSelectorHelper(addNewProjectHelper());
            }
            else if (wirelineRunSelector.Level == typeof(IWell))
            {
                wirelineRunSelector.addWirelineRunSelectorHelper(addNewProjectHelper(), addNewWellHelper());
            }
            else
            {
                wirelineRunSelector.addLWDRunSelectorHelper(addNewProjectHelper(), addNewWellHelper(), addNewLWDRunHelper());
            }
        }

        private Project addNewProjectHelper()
        {
            Project newProject = new Project();
            newProject.ProjectName = txtHelperProjectName.Text.Trim();
            if (radHelperMetric.Checked)
                newProject.ProjectUnitsID = radHelperMetric.Tag.ToString();
            else if (radHelperImperial.Checked)
                newProject.ProjectUnitsID = radHelperImperial.Tag.ToString();
            else if (radHelperAPI.Checked)
                newProject.ProjectUnitsID = radHelperAPI.Tag.ToString();
            else if (radHelperCustom.Checked)
                newProject.ProjectUnitsID = radHelperCustom.Tag.ToString();

            return newProject;
        }

        private Well addNewWellHelper()
        {
            Well newWell = new Well();
            newWell.WellName = txtHelperWellName.Text.Trim();
            newWell.RigKBAboveDatum = rigKbAboveDatum;
            newWell.Purpose = (WellClassification)cboHelperWellPurpose.SelectedItem;
            return newWell;
        }

        private WirelineSuite addNewSuiteHelper()
        {
            WirelineSuite newSuite = new WirelineSuite();
            newSuite.Suite = txtHelperSuiteNumber.Text.Trim();
            newSuite.ContractorTypeLink = (ContractorTypeLink)cboHelperServiceCompany.ActiveRow.ListObject;
            return newSuite;
        }

        private WirelineRun addNewRunHelper()
        {
            WirelineRun newRun = new WirelineRun();
            newRun.RunNumber = txtHelperRunNumber.Text.Trim();
            return newRun;
        }

        private LWDRun addNewLWDRunHelper()
        {
            LWDRun newRun = new LWDRun();
            if (txtHelperRunNumber.Text != "")
                newRun.RunNo = Convert.ToInt32 ( txtHelperRunNumber.Text.Trim());

            return newRun;
        }

        private void SetProjectNameHelper()
        {
          if (projectCellIndex != -1)
          {
            txtHelperProjectName.Text = dgvImportSheet.Rows[indexRowData].Cells[projectCellIndex].Value.ToString();
          }

        }

        private void SetWellNameHelper()
        {
            if (wirelineRunSelector.Level != typeof(IWell))
                SetProjectNameHelper();

              if (wellCellIndex != -1)
              {
                txtHelperWellName.Text = dgvImportSheet.Rows[indexRowData].Cells[wellCellIndex].Value.ToString();
              }
        }

        private void SetSuiteNumberHelper()
        {
            if (wirelineRunSelector.Level != typeof(WirelineSuite))
                SetWellNameHelper();

              if (suiteCellIndex != -1)
              {
                txtHelperSuiteNumber.Text = dgvImportSheet.Rows[indexRowData].Cells[suiteCellIndex].Value.ToString();
              }
        }

        private void SetRunNumberHelper()
        {
            if (dgvImportSheet.Rows[0].Cells[runCellIndex].Value.ToString() != WIRELINE_RUN && dgvImportSheet.DisplayLayout.Bands[0].Columns[runCellIndex].Header.Caption != RUN)
            {
                isOptionalDataValidator = true;
                return;
            }
            

            if (wirelineRunSelector.Level != typeof(WirelineRun))
                SetSuiteNumberHelper();

            txtHelperRunNumber.Text = dgvImportSheet.Rows[indexRowData].Cells[runCellIndex].Value.ToString();
        }

        //YFC 20260304 == Add Method to LWD Run Number Helper
        private void SetLWDRunNumberHelper()
        {
            if (dgvImportSheet.Rows[0].Cells[runCellIndex].Value.ToString() != LWD_RUN && dgvImportSheet.DisplayLayout.Bands[0].Columns[runCellIndex].Header.Caption != RUN)
            {
                isOptionalDataValidator = true;
                return;
            }


            if (wirelineRunSelector.Level != typeof(LWDRun))
                SetWellNameHelper();

            txtHelperRunNumber.Text = dgvImportSheet.Rows[indexRowData].Cells[runCellIndex].Value.ToString();
        }

        private void manageWoodsideInfo()
        {
            if (!this.canDoWoodsideImport())
            {
                return;
            }

            this.txtHelperProjectName.Text = this.woodsideField;
            this.txtHelperWellName.Text = this.woodsideWellName;
            this.lblHelperRigKb.Text = "RT Above Datum";
            this.txtHelperWellRigKb.Text = FindDigitInString(this.woodsideRT);
            this.txtHelperSuiteNumber.Text = dgvImportSheet.Rows[indexRowData].Cells[suiteCellIndex].Value.ToString();

            if (!string.IsNullOrEmpty(this.woodsideContractor))
            {
                if (!selectServiceCompany(this.cboHelperServiceCompany, this.woodsideContractor)) // Service company not in the dropdown
                {
                    UltraGridRow newRow = this.cboHelperServiceCompany.Rows.Band.AddNew();
                    //this.cboHelperServiceCompany.Rows.Band.add
                    //newRow.Cells[0]. = this.woodsideContractor;
                    newRow.Cells[1].Value = Guid.NewGuid();
                }
                setServiceCompany();
            }

            // Check if well exist and well purpose populated
            // If so, make it selected in dropdown and disable it
            Well selectedWell = null;
            WellDataFacade wf = new WellDataFacade();
            IList wells = wf.GetAllWells(this.SessionKey);
            foreach (Well w in wells)
            {
                if (w.WellName.Trim().ToUpper() == this.woodsideWellName.Trim().ToUpper())
                {
                    selectedWell = w;
                    break;
                }
            }

            if (selectedWell != null && selectedWell.Purpose != null)
            {
                int index = -1;
                index = this.cboHelperWellPurpose.FindString(((WellClassification)selectedWell.Purpose).ClassName);
                if (index != -1)
                {
                    this.cboHelperWellPurpose.SelectedIndex = index;
                    this.cboHelperWellPurpose.Enabled = false; // Make sure user doesn't change that
                }
            }

            // Check if project exist
            IList projects = wf.GetAllProjects(this.SessionKey);
            Project selectedProject = null;
            foreach (Project p in projects)
            {
                if (p.ProjectName.Trim().ToUpper() == this.woodsideField.Trim().ToUpper())
                {
                    selectedProject = p;
                    break;
                }
            }

            if (selectedProject != null)
            {
                this.radHelperAPI.Enabled = false;
                this.radHelperCustom.Enabled = false;
                this.radHelperImperial.Enabled = false;
                this.radHelperMetric.Enabled = false;

                if (selectedProject.DefaultUnitSystem.Name == UnitSystem.API.Name)
                {
                    this.radHelperAPI.Checked = true;
                }
                else if (selectedProject.DefaultUnitSystem.Name == UnitSystem.CUSTOM.Name)
                {
                    this.radHelperCustom.Checked = true;
                }
                else if (selectedProject.DefaultUnitSystem.Name == UnitSystem.IMPERIAL.Name)
                {
                    this.radHelperImperial.Checked = true;
                }
                else if (selectedProject.DefaultUnitSystem.Name == UnitSystem.METRIC.Name)
                {
                    this.radHelperMetric.Checked = true;
                }
            }
        }

        /// <summary>
        /// Make service company specified in the woodside's csv selected in dropdown list.
        /// </summary>
        private void setServiceCompany()
        {
            if (!selectServiceCompany(this.cboHelperServiceCompany, this.woodsideContractor))
            {
                ContractorsFacade cf = new ContractorsFacade();

                Contractor contractor = new Contractor();
                contractor.ContractorName = woodsideContractor;
                cf.Save(SessionKey, contractor);

                ContractorTypeLink ctl = new ContractorTypeLink();
                ctl.ContractorType = cf.GetContractorType(SessionKey, "Wireline Logging");
                ctl.Contractor = contractor;

                cf.Save(SessionKey, ctl);

                // Add newly added contractor to list and make it selected
                this.refreshServiceCompany();
                selectServiceCompany(this.cboHelperServiceCompany, this.woodsideContractor);
            }
        }

        private static bool selectServiceCompany(UltraCombo dropDown, string selectedText)
        {
            foreach (UltraGridRow row in dropDown.Rows)
            {
                if (((ContractorTypeLink)row.ListObject).Contractor.ContractorName.Trim().ToUpper() == selectedText.Trim().ToUpper())
                {
                    row.Selected = true;
                    return true;
                }
            }

            return false;
        }

        protected static string FindDigitInString(string str)
        {
            string strResult = string.Empty;
            bool decimalAppended = false;
            for (int i = 0; i < str.Length; i++)
            {
                if (Convert.ToInt32(str[i]) >= 0x32 && Convert.ToInt32(str[i]) <= 0x39)
                {
                    strResult += str[i];
                }
                else if (str[i] == '.' && !decimalAppended)
                {
                    strResult += str[i];
                    decimalAppended = true;
                }
            }
            return strResult;
        }

        private FormationWirelinePressureData GetPressureDataFromWell(IWell well)
        {
            try
            {
                WirelineSuite suite = new WirelineSuite((ISideTrack)well.SideTracks[0]);
                WirelineRunForImport run = new WirelineRunForImport(suite);
                FormationWirelinePressureData pressureData = new FormationWirelinePressureData();
                pressureData.WirelineRun = run;

                return pressureData;
            }
            catch
            {
                return null;
            }
        }

        
        //YFC 20260304 == Add method for get pressure data to LWD
        private FormationLWDPressureData GetLWDPressureDataFromWell(IWell well)
        {
            try
            {
                LWDRun run = new LWDRun((ISideTrack)well.SideTracks[0]);
                FormationLWDPressureData pressureData = new FormationLWDPressureData();
                pressureData.LWDRun = run;      
                
                return pressureData;
            }
            catch
            {
                return null;
            }
        }



        private void SetOptionalDataSuite(WirelineSuite wirelineSuite)
        {
            foreach (UltraGridRow row in cboHelperServiceCompany.Rows)
            {
                if (row.Cells[0].Value.ToString() != wirelineSuite.ContractorTypeLink.Contractor.ContractorName)
                    continue;

                cboHelperServiceCompany.SelectedRow = row;
                cboHelperServiceCompany.Enabled = false;
                break;
            }
        }

        private void SetOptionalDataWell(IWell selectedWell)
        {
            // TODO: assign woodside data here
            cboHelperWellPurpose.SelectedItem = selectedWell.Purpose;
            cboHelperWellPurpose.Enabled = false;

            if (selectedWell != null)
            {
                UnitPreference up = UnitSetter.GetUnitPreference(typeof(Well).GetProperty("RigKBAboveDatum"));
                cboHelperWellRigKbUnit.DataSource = up.UnitCategory.Units;
                cboHelperWellRigKbUnit.SelectedIndex = cboHelperWellRigKbUnit.FindStringExact(up.GetUnit(unitSystem).UnitName);

                txtHelperWellRigKb.Text = selectedWell.RigKBAboveDatum.GetValue(up.GetUnit(unitSystem)).ToString();

                txtHelperWellRigKb.Enabled = false;

                if (selectedWell.RigKBAboveDatum != null)
                    cboHelperWellRigKbUnit.Enabled = false;
            }
        }

        private void SetOptionalDataTreeView()
        {
            txtHelperProjectName.Enabled = false;
            txtHelperWellName.Enabled = false;
            txtHelperSuiteNumber.Enabled = false;
            txtHelperRunNumber.Enabled = false;

            cboHelperWellPurpose.Enabled = true;
            txtHelperWellRigKb.Enabled = true;
            cboHelperWellRigKbUnit.Enabled = true;
            cboHelperServiceCompany.Enabled = true;

            //YFC20260604 == Remark Selected Object di ganti dengan selected Runs
            object selectedObject = wirelineRunSelector.SelectedObject; 
            WirelineRun wirelineRun = wirelineRunSelector.SelectedWirelineRuns[0];

            //YFC 20260304 == Add Choice Wireline or LWD in the screen
            if (rbWireline.Checked)
            {
                if (selectedObject is IProject)
                {
                    //YFC20260604 == Remark Selected Object di ganti dengan selected Runs
                    //IProject project = (IProject)selectedObject;

                    //YFC20260604 == update get project berdasarkan wireline aktif
                    IProject project = wirelineRun.WirelineSuite.SideTrack.Well.Project;

                    txtHelperProjectName.Text = project.ProjectName;
                    txtHelperProjectName.Enabled = false;
                    SetProjectUnitSystem(project.DefaultUnitSystem);

                    foreach (IWell well in project.Wells)
                    {
                        if (this.woodsideImport)
                        {
                            if (this.woodsideWellName.ToUpper() != well.WellName.ToUpper()) continue;
                        }
                        else
                        {
                            if (dgvImportSheet.Rows[indexRowData].Cells[wellCellIndex].Value.ToString() != well.WellName) continue;
                        }
                        SetOptionalDataWell(well);
                        break;
                    }
                }
                else if (selectedObject is IWell)
                {
                    //IWell well = (IWell)selectedObject;
                    IWell well = wirelineRun.WirelineSuite.SideTrack.Well;

                    txtHelperProjectName.Text = well.Project.ProjectName;
                    txtHelperWellName.Text = well.WellName;

                    //Set Well Purpose + Rig KB above Datum + Unit
                    SetOptionalDataWell(well);
                    SetProjectUnitSystem(well.Project.DefaultUnitSystem);
                }
                else if (selectedObject is WirelineSuite)
                {
                    //WirelineSuite suite = (WirelineSuite)selectedObject;
                    WirelineSuite suite = wirelineRun.WirelineSuite;

                    if (suite != null)
                    {
                        txtHelperProjectName.Text = suite.SideTrack.Well.Project.ProjectName;
                        txtHelperWellName.Text = suite.SideTrack.Well.WellName;
                        txtHelperSuiteNumber.Text = suite.Suite;

                        //Set Well Purpose + Rig KB above Datum + Unit + Service Company
                        SetOptionalDataWell(suite.SideTrack.Well);
                        SetOptionalDataSuite(suite);
                        SetProjectUnitSystem(suite.SideTrack.Well.Project.DefaultUnitSystem);
                    }
                    
                }
                else if (selectedObject is WirelineRun)
                {
                    //WirelineRun run =  (WirelineRun)selectedObject;
                    WirelineRun run = wirelineRun;
                    
                    txtHelperProjectName.Text = run.WirelineSuite.SideTrack.Well.Project.ProjectName;
                    txtHelperWellName.Text = run.WirelineSuite.SideTrack.Well.WellName;
                    txtHelperSuiteNumber.Text = run.WirelineSuite.Suite;
                    txtHelperRunNumber.Text = run.RunNumber.ToString(); //selectedObject.ToString();

                    //Set Well Purpose + Rig KB above Datum + Unit + Service Company
                    SetOptionalDataWell(run.WirelineSuite.SideTrack.Well);
                    SetOptionalDataSuite(run.WirelineSuite);
                    SetProjectUnitSystem(run.WirelineSuite.SideTrack.Well.Project.DefaultUnitSystem);
                    
                }
            }
            else
            {
                cboHelperServiceCompany.Enabled = false;
                if (selectedObject is IProject)
                {
                    //IProject project = (IProject)selectedObject;
                    IProject project = wirelineRun.LWDRun.SideTrack.Well.Project;
                    
                    txtHelperProjectName.Text = project.ProjectName;
                    txtHelperProjectName.Enabled = false;
                    SetProjectUnitSystem(project.DefaultUnitSystem);

                    foreach (IWell well in project.Wells)
                    {
                        if (this.woodsideImport)
                        {
                            if (this.woodsideWellName.ToUpper() != well.WellName.ToUpper()) continue;
                        }
                        else
                        {
                            if (dgvImportSheet.Rows[indexRowData].Cells[wellCellIndex].Value.ToString() != well.WellName) continue;
                        }
                        SetOptionalDataWell(well);
                        break;
                    }
                }
                else if (selectedObject is IWell)
                {
                    //IWell well = (IWell)selectedObject;
                    IWell well = wirelineRun.LWDRun.SideTrack.Well;
                    
                    txtHelperProjectName.Text = well.Project.ProjectName;
                    txtHelperWellName.Text = well.WellName;

                    //Set Well Purpose + Rig KB above Datum + Unit
                    SetOptionalDataWell(well);
                    SetProjectUnitSystem(well.Project.DefaultUnitSystem);
                }
                else if (selectedObject is LWDRun)
                {
                    //LWDRun run = (LWDRun)selectedObject;
                    //txtHelperProjectName.Text = run.SideTrack.Well.Project.ProjectName;
                    //txtHelperWellName.Text = run.SideTrack.Well.WellName;
                    //txtHelperSuiteNumber.Text = "";
                    //txtHelperRunNumber.Text = run.RunNo.ToString(); //selectedObject.ToString();

                    ////Set Well Purpose + Rig KB above Datum + Unit + Service Company
                    //SetOptionalDataWell(run.SideTrack.Well);
                    //SetProjectUnitSystem(run.SideTrack.Well.Project.DefaultUnitSystem);

                    WirelineRun run = wirelineRun;
                    txtHelperProjectName.Text = run.LWDRun.SideTrack.Well.Project.ProjectName;
                    txtHelperWellName.Text = run.LWDRun.SideTrack.Well.WellName;
                    txtHelperSuiteNumber.Text = "";
                    txtHelperRunNumber.Text = run.RunNumber.ToString(); //selectedObject.ToString();

                    //Set Well Purpose + Rig KB above Datum + Unit + Service Company
                    SetOptionalDataWell(run.LWDRun.SideTrack.Well);
                    SetProjectUnitSystem(run.LWDRun.SideTrack.Well.Project.DefaultUnitSystem);
                }
            }
            
        }

        private void SetOptionalDataImportSheet()
        {
            //YFC 20260304  == Add Choice Wireline or LWD in the screen
            if (rbWireline.Checked)
            {
                if (dgvImportSheet.Rows[0].Cells[projectCellIndex].Value.ToString() == PROJECT && dgvImportSheet.DisplayLayout.Bands[0].Columns[projectCellIndex].Header.Caption == PROJECT)
                    txtHelperProjectName.Enabled = false;

                if (dgvImportSheet.Rows[0].Cells[wellCellIndex].Value.ToString() == WELL && dgvImportSheet.DisplayLayout.Bands[0].Columns[wellCellIndex].Header.Caption == WELL)
                    txtHelperWellName.Enabled = false;

                if (dgvImportSheet.Rows[0].Cells[suiteCellIndex].Value.ToString() == WIRELINE_SUITE && dgvImportSheet.DisplayLayout.Bands[0].Columns[suiteCellIndex].Header.Caption == SUITE)
                    txtHelperSuiteNumber.Enabled = false;

                if (dgvImportSheet.Rows[0].Cells[runCellIndex].Value.ToString() == WIRELINE_RUN && dgvImportSheet.DisplayLayout.Bands[0].Columns[runCellIndex].Header.Caption == RUN)
                {
                    txtHelperRunNumber.Enabled = false;
                }
            }
            else
            {
                if (dgvImportSheet.Rows[0].Cells[projectCellIndex].Value.ToString() == PROJECT && dgvImportSheet.DisplayLayout.Bands[0].Columns[projectCellIndex].Header.Caption == PROJECT)
                    txtHelperProjectName.Enabled = false;

                if (dgvImportSheet.Rows[0].Cells[wellCellIndex].Value.ToString() == WELL && dgvImportSheet.DisplayLayout.Bands[0].Columns[wellCellIndex].Header.Caption == WELL)
                    txtHelperWellName.Enabled = false;

                if (dgvImportSheet.Rows[0].Cells[runCellIndex].Value.ToString() == LWD_RUN && dgvImportSheet.DisplayLayout.Bands[0].Columns[runCellIndex].Header.Caption == RUN)
                {
                    txtHelperRunNumber.Enabled = false;
                }
            }

            
        }

        private void SetProjectUnitSystem(UnitSystem projectDefaultUnitSystem)
        {
            switch (projectDefaultUnitSystem.Name)
            {
                case "API":
                    radHelperAPI.Checked = true;
                    break;
                case "Custom":
                    radHelperCustom.Checked = true;
                    break;
                case "Imperial":
                    radHelperImperial.Checked = true;
                    break;
                default:
                    radHelperMetric.Checked = true;
                    break;
            }
            if (!txtHelperProjectName.Enabled)
            {
                radHelperAPI.Enabled = false;
                radHelperCustom.Enabled = false;
                radHelperImperial.Enabled = false;
                radHelperMetric.Enabled = false;
            }
        }

        private void rbWireline_CheckedChanged(object sender, EventArgs e)
        {
            displayNameCustomAttributes = new Hashtable();
            displayNameCustomAttributes.Clear();
            fillCustomAttributeTable();
        }

        private void rbLWD_CheckedChanged(object sender, EventArgs e)
        {
            displayNameCustomAttributes = new Hashtable();
            displayNameCustomAttributes.Clear();
            fillCustomAttributeTable();
        }
    }
}
