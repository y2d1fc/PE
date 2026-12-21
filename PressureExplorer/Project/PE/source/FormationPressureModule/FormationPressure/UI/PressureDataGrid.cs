using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Reflection;
using System.IO;
using FW.Persistence.Interface;
using RWeb.FormationPressure.Interface;
using RWeb.Infrastructure.Interface;
using RWeb6.FW.Administration;
using RWeb6.FW.Units;
using RWeb6.BO.Wireline;
using RWeb6.BO.FormationPressure;
using Infragistics.Win;
using Infragistics.Win.UltraWinGrid;
using Infragistics.Win.UltraWinToolbars;
using RWeb6.FW.Help;
using Infragistics.Win.UltraWinDataSource;
using Infragistics.Win.UltraWinEditors;
using RWeb6.UI.Windows.Base;
using log4net;
using RWeb.WellData.Interface;
using Infragistics.Win.UltraWinDock;
using RWeb6.FW.Persistence;
using RWeb6.BO.WellData;

namespace RWeb6.UI.Windows.FormationPressure
{
    /// <summary>
    /// Represents data grid view for pressure data.
    /// </summary>
    public partial class PressureDataGrid : UserControl
    {
        private const string sCOMMENTS = "COMMENTS"; // "Comments";
        private const string sFINALSHUTINPRESS = "FINAL SHUT IN PRESS"; // "Final Shut in Press";
        private const string sFORMATION = "FORMATION"; //"Formation";
        private const string sINITIALFORMATIONEMW = "INITIAL FORMATION EMW"; // "Initial Formation EMW";
        private const string sINITIALSHUTINPRESS = "INITIAL SHUT IN PRESS"; //"Initial Shut In Press";
        private const string sMOBILITY = "MOBILITY"; // "Mobility";
        private const string sDEPTHMD = "DEPTH MD"; // "Depth MD";
        private const string sDEPTHTVD = "DEPTH TVD"; // "Depth TVD";
        private const string sPRETESTNUMBER = "PRETEST NUMBER"; // "Pretest Number";
        private const string sSETTIME = "SET TIME"; // "Set Time";
        private const string sPRETESTRESULT = "PRETEST RESULT";


        private const string sHYDROSTATICBEFOREPSIA = "HYDROSTATIC BEFORE PSIA";
        private const string sDRAWDOWNVOLUME = "DRAW DOWN VOLUME";
        private const string sHYDROSTATICAFTERPSIA = "HYDROSTATIC AFTER PSIA";
        private const string s6SECSLOPE = "6 SEC SLOPE"; // "6 Sec Slope";
        private const string sANNUALPRESSUREBEFORE = "ANNUAL PRESSURE BEFORE"; //"Annual Pressure Before";
        private const string sANNUALPRESSUREAFTER = "ANNUAL PRESSURE AFTER"; //"Annual Pressure After"; 
        private const string sCURCULATIONRATE = "CIRCULATION RATE"; //"Circulation Rate";
        private const string sMUDWIGHT = "MUD WEIGHT"; //"Mud Weight";
        private const string sFINALTEMPERATURE = "FINAL TEMPERATURE"; // "Final Temperature";
        private const string sINITIALDRAWDOWNPRESSURE = "INITIAL DRAWDOWN PRESSURE"; //"Initial DrawDown Pressure";
        private const string sNUMBERBESTTEST = "NUMBER BEST TEST"; //"Number Best Test";
        private const string sPRETESTDURATION1 = "PRETEST DURATION 1"; //"Pretest Duration 1"; 
        private const string sPRETESTDURATION2 = "PRETEST DURATION 2"; //"Pretest Duration 2";
        private const string sPRETESTRATE1 = "PRETEST RATE 1"; //"Pretest Rate 1";
        private const string sPRETESTRATE2 = "PRETEST RATE 2"; //"Pretest Rate 2";
        private const string sPRETESTVOL1 = "PRETEST VOL 1"; //"Pretest Vol 1";
        private const string sPRETESTVOL2 = "PRETEST VOL 2"; //"Pretest Vol 2";
        private const string sPROBEORIENTATION = "PROBE ORIENTATION"; //"Probe Orientation";
        private const string sPUMPSTATUS = "PUMP STATUS"; //"Pump Status";
        private const string sQUALITYBITBESTTEST = "QUALITY BIT BEST TEST"; //"Quality Bit Best Test";
        private const string sREPEATDRAWDOWNPRESSURE1 = "REPEAT DRAW DOWN PRESSURE 1"; //"Repeat Draw Down Pressure 1";
        private const string sREPEATDRAWDOWNPRESSURE2 = "REPEAT DRAW DOWN PRESSURE 2"; //"Repeat Draw Down Pressure 2";
        private const string sREPEATFORMATIONEMW1 = "REPEAT FORMATION EMW 1"; //"Repeat Formation EMW 1";
        private const string sREPEATFORMATIONEMW2 = "REPEAT FORMATION EMW 2"; //"Repeat Formation EMW 2";
        private const string sREPEATFORMATIONPRESSURE1 = "REPEAT FORMATION PRESSURE 1"; // "Repeate Formation Pressure 1";
        private const string sREPEATFORMATIONPRESSURE2 = "REPEAT FORMATION PRESSURE 2"; // "Repeate Formation Pressure 2";
        private const string sTESTTYPE = "TEST TYPE"; //"Test Type";
        private const string sTESTTYPEREMARK = "TEST TYPE REMARK"; //"Test Type Remark"; 
        private const string sRESULTREMARK = "RESULT REMARK"; //"Result Remark";
        private const string sTIMESINCEDRILLED = "TIME SINCE DRILLED"; //"Time Since Drilled"; 
        private const string sTOTALTESTTIME = "TOTAL TEST TIME"; //"Total Test Time";
        private const string sWELLDEVIATION = "WELL DEVIATION"; //"Well Deviation"; 

        string _sessionKeyPassing; 


        #region Logging
        private static readonly ILog logger = LogManager.GetLogger(typeof(PressureDataGrid));
        #endregion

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
        private const string ToolKeyFreezeColumnstoLeft = "Freeze Columns to Left";
        private const string ToolKeyUnfreezeColumns = "Unfreeze Columns";
        private const string ToolKeyFreezeThisColumn = "Freeze This Column";
        private const string ToolKeySampe = "Sample";


        #endregion

        #region Event and Delegate

        public delegate void FormationPressureDataDeletingEventHandler(object sender, FormationPressureDataCancelEventArgs e);
        public event FormationPressureDataDeletingEventHandler FormationPressureDataDeleting;

        public delegate void FormationPressureDataEventHandler(object sender, Guid pressureDataID);
        public event FormationPressureDataEventHandler FormationPressureDataUpdated;

        //YFC 20140522
        //Create public event untuk refresh pretest data dan pressure chart saat proses sync, yang nanti didengar di class pretestdatagrid
        public delegate void RefreshPressureDataEventHandler(object sender, Guid pressureDataID);
        public event RefreshPressureDataEventHandler RefreshPressureDataUpdated;

        public event EventHandler RowSelectionChanged;
        #endregion

        #region Private variables

        private bool readOnly;

        private UnitSystem unitSystem = UnitSystem.METRIC;
        private UltraGridColumn contextMenuColumn;
        private UltraGridRow contextMenuRow;
        private static PropertyInfo[] pressureDataProperties;
        private readonly FormationPressureFacade facade;

        private readonly UltraDataSource formationPressureDatasource;
        protected const int UNIT_ROW_INDEX = 0;
        protected int dataRowStartIndex = 1;
        private int columnFreezeIndex = -1;

        private readonly List<Hashtable> modifiedPref = new List<Hashtable>();

        private readonly bool initializing;

        private readonly string layoutSettingsFilePath = RWebSettings.CommonAppDataPath + "PretestDataGrid.xml";

        private readonly UltraDropDown pretestResult = new UltraDropDown();
        private readonly UltraDropDown runSelector = new UltraDropDown();

        /// <summary>
        /// Properties of FormationPressureData that hold information about EMW value
        /// </summary>
        private readonly string[] emwColumns ={ "EmwFsip", "EmwHydrostaticAfterPsia", "EmwHydrostaticAfterPsig", "EmwHydrostaticBeforePsia", "EmwHydrostaticBeforePsig" };

        /// <summary>
        /// Properties of FormationPressureData that will be use as a coordinate in the PressureChart
        /// </summary>
        private readonly string[] chartPoints = { "IsipPsia", "HydrostaticBeforePsia", "HydrostaticAfterPsia", "FsipPsia", "PretestTVDSS", "MinimumPressurePsia" };

        /// <summary>
        /// Properties of FormationPressureData that can't be edited
        /// </summary>
        private readonly string[] readOnlyColumns ={ "Project", "Well", "WirelineSuite" };

        /// <summary>
        /// list of runs in the PressureDataGrid
        /// </summary>
        private readonly ArrayList listRuns = new ArrayList();

        //YFC 20140414
        private static Hashtable dataPressureGlobalList = new Hashtable();
        public static Hashtable DataPressureGlobalList
        {
            get { return dataPressureGlobalList; }
            set { dataPressureGlobalList = value; }
        }

        //YFC 20140522
        private static bool refreshSynchronize = false;
        public static bool RefreshSynchronize
        {
            get { return refreshSynchronize; }
            set { refreshSynchronize = value; }
        }

        //private static string sessionKeyGlobal = "";
        //public static string SessionKeyGlobal
        //{
        //    get { return sessionKeyGlobal; }
        //    set { sessionKeyGlobal = value; }
        //}

        private bool isAddRowVisible = true;

        #endregion

        #region Constructor

        public PressureDataGrid()
        {
            InitializeComponent();

            
            formationPressureDatasource = buildDataSourceWithSchema();
            buildUltraGridFromDatasource(formationPressureDatasource);

            registerEventHandler();

            if (!DesignMode)
            {
                initializing = true;
                setHelpSystem();
                facade = new FormationPressureFacade();
                setReadOnly();
                //addUnitRow(); -> need access, should be called after view created
                formatColumns();
                formatAddNewRow();
                initializing = false;
            }
        }

        

        #endregion

        #region Accessors

        public bool ReadOnly
        {
            get { return readOnly; }
            set
            {
                readOnly = value;
                setReadOnly();
            }
        }

        /// <summary>
        /// FormationPressureData object for current selected row in PressureDataGrid
        /// </summary>
        public FormationPressureData CurrentFormationPressureData
        {
            get { return (FormationPressureData)((UltraDataRow)ultraGrid.ActiveRow.ListObject).Tag; }
        }

        public List<FormationPressureData> SelectedData
        {
            get
            {
                List<FormationPressureData> data = new List<FormationPressureData>();
                foreach (UltraGridRow row in ultraGrid.Selected.Rows)
                {
                    if (row is UltraGridGroupByRow)
                        continue;

                    FormationPressureData d = getRowData(row);
                    if (d != null)
                        data.Add(d);
                }
                if (ultraGrid.ActiveRow != null && !(ultraGrid.ActiveRow is UltraGridGroupByRow))
                {
                    FormationPressureData d = getRowData(ultraGrid.ActiveRow);
                    if (d != null && !data.Contains(d))
                        data.Add(d);
                }
                return data;
            }
            set
            {
                // prevent immediate repaint
                ultraGrid.BeginUpdate();
                ultraGrid.Selected.Rows.Clear();
                ultraGrid.ActiveRow = null;

                for (int i = 0; i < value.Count; i++)
                {
                    UltraGridRow r = findRow(value[i], ultraGrid.Rows);

                    if (r != null)
                        r.Selected = true;
                }

                // move the selected row to the front
                if (value.Count > 0)
                {
                    UltraGridRow firstRow = findRow(value[0], ultraGrid.Rows);

                    if (firstRow != null)
                        ultraGrid.ActiveRowScrollRegion.ScrollRowIntoView(firstRow);
                }

                ultraGrid.EndUpdate();
            }
        }

        private FormationPressureData getRowData(UltraGridRow row)
        {
            return (FormationPressureData)((UltraDataRow)row.ListObject).Tag;
        }


        #endregion

        #region Public methods

        ////YFC 20140414
        public void SetSelectedRuns(IList wr, IList pressureData, string sessionKey)
        {
            
            
            _sessionKeyPassing = sessionKey;

            // Clear the grid except the unit row
            if (formationPressureDatasource.Rows.Count > 0)
            {
                for (int i = formationPressureDatasource.Rows.Count - 1; i >= 1; i--)
                    formationPressureDatasource.Rows.RemoveAt(i, false);
            }

            //Clear list of available runs
            listRuns.Clear();

            if (ultraGrid.DisplayLayout != null)
                ultraGrid.DisplayLayout.Override.AllowAddNew = AllowAddNew.No;


            if (wr != null && wr.Count != 0)
            {
                // Populate Grid with pretest data in each run
                RWeb6.FormationPressure.UI.PressureChartZones.PressureDataGrid.Clear(); //YFC 20140509
                foreach (WirelineRun run in wr)
                {
                    AddWirelineRun(run, pressureData);
                }
            }
            else
            {
                setTitle();
            }
        }

        //public void AddRun(WirelineRun wr, IList pressureData)
        //{
        //    if (listRuns.Contains(wr))
        //    {
        //        return;
        //    }

        //    // Add to listRun
        //    listRuns.Add(wr);

        //    // Add row to datagrid
        //    if (wr != null)
        //    {
        //        // Populate Grid with pretest data in each run
        //        foreach (WirelineRun run in wr)
        //        {
        //            AddWirelineRun(run, pressureData);
        //        }
        //    }
        //    else
        //    {
        //        setTitle();
        //    }
        //}

        //public void RemoveRun(WirelineRun wr)
        //{
        //    if (!listRuns.Contains(wr))
        //    {
        //        return;
        //    }

        //    // Remove from from listRun and datagrid
        //    listRuns.Remove(wr);

        //    // Remove from datagrid

        //}

        /// <summary>
        /// Populate data grid with pressure data from collection of WirelineRun - previous data will be cleared.
        /// </summary>
        /// <param name="wr"></param>

        public void SetSelectedRuns(IList wr)
        {
            this.SetSelectedRuns(wr, null,null);
        }

        //public void AddToPretestDataGrid(FormationPressureData fpd)
        //{
        //    if (refreshObject)
        //    {
        //        //sloppy clossing session, why here? in a loop? and what's this refreshObject variable do?
        //        //seems this closing session will cause error when deleting the pretest data.
        //        //but without closing session here, after run edit, on the grid, the run name won't get refreshed!
        //        //we'll leave with this for now!
        //        // session is closed to enable suite/run/well/project to refresh when using access database
        //        //SessionManager.GetInstance().CloseSession(GetSessionKey());

        //        // refresh project, well, run and suite object
        //        WellDataFacade wellFacade = new WellDataFacade();
        //        wellFacade.Refresh(GetSessionKey(), fpd.WirelineRun.WirelineSuite.SideTrack.Well.Project);
        //        wellFacade.Refresh(GetSessionKey(), fpd.WirelineRun.WirelineSuite.SideTrack.Well);
        //        WirelineFacade wirelineFacade = new WirelineFacade();
        //        wirelineFacade.Refresh(GetSessionKey(), fpd.WirelineRun);
        //        wirelineFacade.Refresh(GetSessionKey(), fpd.WirelineRun.WirelineSuite);

        //        refreshObject = false;
        //    }

        //    unitSetter.SetUnits(fpd);
        //    addFormationPressureDataToDataSource(fpd, false); 
        //}

        public void AddWirelineRun(WirelineRun wr, IList pressureDataList)
        {
            UnitSetter unitSetter = new UnitSetter(unitSystem);

            // create dummy pressure data for permission checking
            
            FormationPressureData pressureData = new FormationPressureData();
            
            
            
            pressureData.WirelineRun = wr;
            if (wr.RunType == "LWD")
            {
                WirelineFacade wellFacade = new WirelineFacade();
                LWDRun lwdRun = wellFacade.GetLWDRunByID(GetSessionKey(), wr.ID);
                wr.LWDRun = lwdRun;
                pressureData.LWDRun = lwdRun;

                //if (wr.LWDRun != null)
                //    pressureData.LWDRun = wr.LWDRun;
                //else
                //{
                //    WirelineFacade wellFacade = new WirelineFacade();
                //    LWDRun lwdRun = wellFacade.GetLWDRunByID(GetSessionKey(), wr.ID);
                //    pressureData.LWDRun = lwdRun;
                //}
            }
                

            //// YFC20260428 == fill get data for LWDRun
            //if (wr.RunType == "LWD")
            //{
            //    foreach (FormationPressureData fpd in pressureDataList)
            //    {
            //        pressureData.LWDRun = fpd.LWDRun;
            //        break;
            //    }
            //}
            
            
            // check permission
            bool canRead = facade.HasReadPermission(GetSessionKey(), pressureData);
            bool canWrite = canRead ? facade.HasSavePermission(GetSessionKey(), pressureData) : false;

            bool refreshObject = true;
            //bool needToFilter = true;

//#if OPTIMIZE
            //Diupdate session untuk mendapatkan pressure data list yang uptodate dari db
            SessionManager.GetInstance().CloseSession(GetSessionKey());
            string sessionGet = Guid.NewGuid().ToString();
            pressureDataList = facade.GetFormationPressureDataByWirelineRun(sessionGet, wr); //GetSessionKey(), wr);
            SessionManager.GetInstance().CloseSession(sessionGet);
            IList pressureDataListForThisRun = new List<FormationPressureData>();
            pressureDataListForThisRun = pressureDataList;
            
//#else
            ////IList pressureDataList = null;
            //if (DataPressureGlobalList.Count == 0)// (pressureDataList == null)
            //{
            //    needToFilter = false;
            //    pressureDataList = facade.GetFormationPressureDataByWirelineRun(GetSessionKey(), wr);
            //    //DataPressureGlobalList.Add(wr.ID, pressureDataList); 
            //}

            //// Filter pressure data list by selected run
            //IList pressureDataListForThisRun = new List<FormationPressureData>();
            //if (needToFilter)
            //{
            //    IList pressureDataFilterByRun = DataPressureGlobalList[wr.ID]; // pressureDataList;
            //    foreach (FormationPressureData fpd in pressureDataFilterByRun) // pressureDataList)
            //    {
            //        pressureDataListForThisRun.Add(fpd);
            //    }
            //}
            //else
            //{
            //    pressureDataListForThisRun = pressureDataList;
            //}

            // add pressure data to ultra grid

            foreach (FormationPressureData fpd in pressureDataListForThisRun)
            {
                
                if (fpd.WirelineRun.RunType == "LWD")
                {
                    fpd.LWDRun = wr.LWDRun;
                    fpd.WirelineRun.LWDRun = wr.LWDRun;
                }
                
                

                if (refreshObject)
                {
                    //sloppy clossing session, why here? in a loop? and what's this refreshObject variable do?
                    //seems this closing session will cause error when deleting the pretest data.
                    //but without closing session here, after run edit, on the grid, the run name won't get refreshed!
                    //we'll leave with this for now!
                    // session is closed to enable suite/run/well/project to refresh when using access database
                    //SessionManager.GetInstance().CloseSession(GetSessionKey());

                    // refresh project, well, run and suite object
                    WellDataFacade wellFacade = new WellDataFacade();
                    //FOR LWD
                    if (fpd.WirelineRun.RunType == "LWD")
                    {
                        wellFacade.Refresh(GetSessionKey(), fpd.LWDRun.SideTrack.Well.Project);
                        wellFacade.Refresh(GetSessionKey(), fpd.LWDRun.SideTrack.Well);
                    }
                        //FOR WIRELINE
                    else 
                    {
                        wellFacade.Refresh(GetSessionKey(), fpd.WirelineRun.WirelineSuite.SideTrack.Well.Project);
                        wellFacade.Refresh(GetSessionKey(), fpd.WirelineRun.WirelineSuite.SideTrack.Well);
                    }
                    
                    WirelineFacade wirelineFacade = new WirelineFacade();
                    wirelineFacade.Refresh(GetSessionKey(), fpd.WirelineRun);
                    //FOR WIRELINE
                    if (fpd.WirelineRun.RunType != "LWD")
                        wirelineFacade.Refresh(GetSessionKey(), fpd.WirelineRun.WirelineSuite);

                    refreshObject = false;
                }

                //// YFC20260428 == for lwd run fill lwd run from pressuredata lwdrun
                //if (fpd.WirelineRun.RunType == "LWD")
                //{
                //    fpd.LWDRun = pressureData.LWDRun;
                //    //fpd.Project = pressureData.LWDRun.SideTrack.Well.Project;
                //    //fpd.Well = pressureData.LWDRun.SideTrack.Well;
                //    //fpd.WellID = pressureData.LWDRun.SideTrack.Well.ID;
                //}
                    

                
                
                unitSetter.SetUnits(fpd);
                addFormationPressureDataToDataSource(fpd, false);
                RWeb6.FormationPressure.UI.PressureChartZones.PressureDataGrid.Add(fpd); //Add YFC 20140509

                


                //YFC 20140422
                if (refreshSynchronize)
                    OnRefreshPressureDataUpdated(fpd.ID);
 
            }

            refreshSynchronize = false;

            // if selected run is in the well which has write permission, add run in list
            if (canWrite)
            {
                listRuns.Add(wr);
            }

            // when list of runs is empty -> shows 'Click here to add a new pretest data' as the bottom-most row
            // else -> eliminate the bottom row which is used to add new row
            ultraGrid.DisplayLayout.Override.AllowAddNew = listRuns.Count > 0 ? AllowAddNew.FixedAddRowOnBottom : AllowAddNew.No;
            //}

            refreshSortedColumn(isGridInGroupByMode());
            setTitle();


            //ColumnsCollection columnsOriginal = ultraGrid.DisplayLayout.Bands[0].Columns;
            //UltraDataSource gridDataSource = (UltraDataSource)ultraGrid.DataSource;

            //RowsCollection rows = ultraGrid.Rows;
            //object value = rows[0].Cells["PretestNumber"].Text;


            //YFC 20260729 == Add for warna in grid base on Sample Taken, WaterOil etc
            RowsCollection rowsOriginal = ultraGrid.Rows;
            int i = 0;
            foreach (UltraGridRow row in rowsOriginal)
            {
                //if (e.Cell.Column.Key == "GasPoint")
                foreach (UltraGridCell cell in row.Cells)
                {
                    if (cell.Column.Key == "GasPoint")
                    {
                        object value = cell.Value;
                        if (value == null || value == DBNull.Value || String.IsNullOrEmpty(Convert.ToString(value)))
                        {
                            cell.Row.CellAppearance.ForeColor = System.Drawing.Color.Black;
                        }
                        else
                        {
                            bool checkedValue = Convert.ToBoolean(value);

                            if (checkedValue)
                            {
                                cell.Row.CellAppearance.ForeColor = System.Drawing.Color.Red;
                                break;
                            }
                            else
                            {
                                cell.Row.CellAppearance.ForeColor = System.Drawing.Color.Black;
                            }
                        }
                    }

                    if (cell.Column.Key == "OilPoint")
                    {
                        object value = cell.Value;
                        if (value == null || value == DBNull.Value || String.IsNullOrEmpty(Convert.ToString(value)))
                        {
                            cell.Row.CellAppearance.ForeColor = System.Drawing.Color.Black;
                        }
                        else
                        {
                            bool checkedValue = Convert.ToBoolean(value);

                            if (checkedValue)
                            {
                                cell.Row.CellAppearance.ForeColor = System.Drawing.Color.Green;
                                break;
                            }
                            else
                            {
                                cell.Row.CellAppearance.ForeColor = System.Drawing.Color.Black;
                            }
                        }
                    }

                    if (cell.Column.Key == "WaterPoint")
                    {
                        object value = cell.Value;
                        if (value == null || value == DBNull.Value || String.IsNullOrEmpty(Convert.ToString(value)))
                        {
                            cell.Row.CellAppearance.ForeColor = System.Drawing.Color.Black;
                        }
                        else
                        {
                            bool checkedValue = Convert.ToBoolean(value);

                            if (checkedValue)
                            {
                                cell.Row.CellAppearance.ForeColor = System.Drawing.Color.Blue;
                                break;
                            }
                            else
                            {
                                cell.Row.CellAppearance.ForeColor = System.Drawing.Color.Black;
                            }
                        }
                        
                    }

                    if (cell.Column.Key == "OutlierPoint")
                    {
                        object value = cell.Value;
                        if (value == null || value == DBNull.Value || String.IsNullOrEmpty(Convert.ToString(value)))
                        {
                            cell.Row.CellAppearance.ForeColor = System.Drawing.Color.Black;
                        }
                        else
                        {
                            bool checkedValue = Convert.ToBoolean(value);

                            if (checkedValue)
                            {
                                cell.Row.CellAppearance.ForeColor = System.Drawing.Color.DarkRed;
                                break;
                            }
                            else
                            {
                                cell.Row.CellAppearance.ForeColor = System.Drawing.Color.Black;
                            }
                        }
                    }
                }

                if (i > 0)
                {
                    foreach (UltraGridCell cell in row.Cells)
                    {
                        if (cell.Column.Key == "SampleTaken")
                        {
                            object value = cell.Value;
                            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(Convert.ToString(value)))
                            {
                                cell.Row.CellAppearance.BackColor = System.Drawing.Color.White;
                            }
                            else
                            {
                                bool checkedValue = Convert.ToBoolean(value);

                                if (checkedValue)
                                {
                                    cell.Row.CellAppearance.BackColor = System.Drawing.Color.Orange;
                                }
                                else
                                {
                                    cell.Row.CellAppearance.BackColor = System.Drawing.Color.White;
                                }
                            }
                        }
                    }
                }
                i += 1;
                

            }
                

            
        }

        

        /// <summary>
        /// Add pressure data from a Wireline to data grid.
        /// </summary>
        /// <param name="wr"></param>
        public void AddWirelineRun(WirelineRun wr)
        {
            this.AddWirelineRun(wr, null);
        }

        ///<summary>
        ///Remove pressure data of a Wireline from data grid.
        ///</summary>
        ///
        public void RemoveWirelineRun(WirelineRun wr)
        {
            if (listRuns.Contains(wr))
            {
                //remove the formation pressure data row of the wirelinerun
                for (int i = formationPressureDatasource.Rows.Count - 1; i > 0; i--)
                {
                    FormationPressureData data = formationPressureDatasource.Rows[i].Tag as FormationPressureData;
                    if (data != null && data.WirelineRun == wr)
                        formationPressureDatasource.Rows.RemoveAt(i, false);
                }

                listRuns.Remove(wr);

                if (listRuns.Count == 0)
                    ultraGrid.DisplayLayout.Override.AllowAddNew = AllowAddNew.No;

                refreshSortedColumn(isGridInGroupByMode());
                setTitle();
            }
        }

        public void SetUnitSystem(UnitSystem newUnitSystem)
        {
            if (unitSystem == newUnitSystem)
            {
                return;
            }

            unitSystem = newUnitSystem;

            // the unit is in the unit row now..
            // updateUnitOnColumnHeaderCaption();
            UnitSetter us = new UnitSetter(newUnitSystem);
            foreach (UltraDataRow datarow in formationPressureDatasource.Rows)
            {
                if (datarow.Index < dataRowStartIndex)
                    continue;

                // set the unit for the formationPressureData
                us.SetUnits(datarow.Tag);
            }

            UltraGridRow gridUnitRow = getUnitRow();

            // refresh the grid
            foreach (PropertyInfo pInfo in getPressureDataProperties())
            {
                UltraDataRow dataUnitRow = formationPressureDatasource.Rows[UNIT_ROW_INDEX];
                if (isQuantityType(pInfo.PropertyType) && ultraGrid.DisplayLayout.Bands[0].Columns.Exists(pInfo.Name))
                {
                    UnitPreference up = UnitSetter.GetUnitPreference(pInfo);//UnitFactory.CreateUnitPreference(GetSessionKey(), pInfo);
                    Unit currentUnit = up.GetUnit(unitSystem);
                    dataUnitRow.SetCellValue(pInfo.Name, currentUnit.UnitName, true);
                    refreshQuantityColumn(pInfo.Name);

                    // assign the new unit to the cell's tag property
                    gridUnitRow.Cells[pInfo.Name].Tag = currentUnit;
                }
            }
        }

        public void ExportToExcel(string filePath)
        {
            try
            {
                ultraGridExcelExporter.Export(ultraGrid, filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error accessing file. " + ex.Message);
            }
        }

        public void SaveLayout()
        {
            try
            {
                ultraGrid.DisplayLayout.SaveAsXml(layoutSettingsFilePath);
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message);
            }
        }

        //YFC 20140414
        internal void RefreshDataGrid(IList pressureData, string sessionKey)
        {
            SetSelectedRuns((ArrayList)listRuns.Clone(), pressureData, sessionKey );
        }

        internal void RefreshDataGrid()
        {
            RefreshDataGrid(null, null);
        }

        #endregion

        #region UserControl event handler

        private void PressureDataGrid_Load(object sender, EventArgs e)
        {
            if (!DesignMode)
            {
                SplashScreen.SetSplashScreenState("Pretest Data");
            }
        }

        private void runSelector_BeforeDropDown(object sender, CancelEventArgs e)
        {
            runSelector.SetDataBinding(createRunsDataSource(), "");
            runSelector.ValueMember = "Run";
            runSelector.DisplayLayout.Bands[0].SortedColumns.Add("Run", false);
        }

        private void Application_Idle(object sender, EventArgs e)
        {
            loadLayout();
            formatColumns();
            formatAddNewRow();
            setTitle();

            Application.Idle -= Application_Idle;
        }

        #endregion

        #region UltraGrid event handlers

        private void ultraGrid_AfterRowUpdate(object sender, RowEventArgs e)
        {
            //Save new data to the database
            if (CurrentFormationPressureData != null && CurrentFormationPressureData.ID == Guid.Empty)
            {
                facade.Save(GetSessionKey(), CurrentFormationPressureData);
                e.Row.Activate();

                OnFormationPressureDataUpdated();
                setTitle();
            }
        }

        private void ultraGrid_BeforeCellActivate(object sender, CancelableCellEventArgs e)
        {
            //if (Array.IndexOf(emwColumns, e.Cell.Column.Key) >= 0 && !isUnitRow(e.Cell.Row))
            if (Array.IndexOf(emwColumns, e.Cell.Column.Key) >= 0 && !isUnitRow(e.Cell.Row) && !facade.HasSavePermission(GetSessionKey(), CurrentFormationPressureData))
            {
                e.Cell.Activation = Activation.ActivateOnly;
            }

            if (e.Cell.Column.Key == "WirelineRun" && CurrentFormationPressureData != null)
            {
                e.Cell.Activation = CurrentFormationPressureData.ID == Guid.Empty ? Activation.AllowEdit : Activation.ActivateOnly;
            }

            // disable row editing if no write permission
            if (!facade.HasSavePermission(GetSessionKey(), CurrentFormationPressureData) && !isUnitRow(e.Cell.Row))
            {
                e.Cell.Activation = Activation.NoEdit;
            }
        }

        //Add YFC 20260729 Add Method For Check box hanya salah satu saja antara OilPont, Water Point, GasPoint atau Oulier Point
        private void checkGrid(int index, string key1, string key2, string key3)
        {
            UltraGridRow row = ultraGrid.Rows[index];
            foreach (UltraGridCell cell in row.Cells)
            {
                if (cell.Column.Key == key1)
                {
                    cell.Value = false ;
                }

                if (cell.Column.Key == key2)
                {
                    cell.Value = false;
                }

                if (cell.Column.Key == key3)
                {
                    cell.Value = false;
                }
            }
        }

        private void ultraGrid_AfterCellUpdate(object sender, CellEventArgs e)
        {
            if (initializing)
                return;

            int i = e.Cell.Row.Index;
            //UltraDataRow dataRow1 = (UltraDataRow)e.Cell.Row.ListObject;
            //FormationPressureData pressureData = (FormationPressureData)dataRow1.Tag;

            //if (e.Cell.Column.Key == "SampleTaken")
            //{
            //    object value = e.Cell.Value;
            //    if (value != null || value != DBNull.Value || !String.IsNullOrEmpty(Convert.ToString(value)))
            //    {
            //        bool checkedValue = Convert.ToBoolean(value);
            //        if (!checkedValue)
            //        {
            //            IList sampleList = facade.GetAllSampleByPressure(GetSessionKey(), pressureData);
            //            if (sampleList.Count > 0)
            //            {
            //                MessageBox.Show("Please delete sample !", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //                return;
            //            }
            //        }
            //    }
            //}

            //the unit row
            if (isUnitRow(e.Cell.Row))
            {
                Unit oldUnit = e.Cell.Tag as Unit;

                Unit newUnit = e.Cell.ValueList.GetValue(e.Cell.ValueList.SelectedItemIndex) as Unit;
                e.Cell.Tag = newUnit;
                PropertyInfo proInfo = typeof(FormationPressureData).GetProperty(e.Cell.Column.Key);
                foreach (UltraDataRow row in formationPressureDatasource.Rows)
                {
                    FormationPressureData data = row.Tag as FormationPressureData;
                    if (data != null)
                    {
                        QtyBase cellQuantityValue = (QtyBase)proInfo.GetValue(data, null);
                        cellQuantityValue.Unit = newUnit;
                    }
                }

                //refresh the value of all rows
                refreshQuantityColumn(e.Cell.Column.Key);

                //For EMW columns don't record unit preference changed
                if (Array.IndexOf(emwColumns, e.Cell.Column.Key) < 0)
                {
                    // change the unit preference
                    PropertyInfo dataProperty = (getDataPropertyInfoFromKey(e.Cell.Column.Key));
                    UnitPreference dataUnitPreference = UnitFactory.CreateUnitPreference(dataProperty);

                    if (unitSystem == UnitSystem.METRIC)
                        dataUnitPreference.MetricUnit = newUnit;
                    else if (unitSystem == UnitSystem.IMPERIAL)
                        dataUnitPreference.ImperialUnit = newUnit;
                    else if (unitSystem == UnitSystem.API)
                        dataUnitPreference.ApiUnit = newUnit;
                    else if (unitSystem == UnitSystem.INTERNAL)
                        dataUnitPreference.InternalUnit = newUnit;
                    else if (unitSystem == UnitSystem.CUSTOM)
                        dataUnitPreference.CustomUnit = newUnit;

                    // a hash table that stores the data of 
                    Hashtable changedPref = new Hashtable();
                    changedPref["initial_unit"] = oldUnit;
                    changedPref["old_unit"] = oldUnit;
                    changedPref["new_unit"] = newUnit;
                    changedPref["pref"] = dataUnitPreference;
                    changedPref["property"] = dataProperty;
                    changedPref["unit_system"] = unitSystem;

                    bool foundExistPref = false;
                    foreach (Hashtable ht in modifiedPref)
                    {
                        // don't add the same pref twice to the list
                        if (ht["property"] == changedPref["property"] && ht["unit_system"] == changedPref["unit_system"])
                        {
                            // use set the changed unit back to the initial unit
                            if (ht["initial_unit"] == changedPref["new_unit"])
                                modifiedPref.Remove(ht);
                            else
                            {
                                // property, pref, unit system from these two hashtables are the same
                                ht["old_unit"] = changedPref["old_unit"];
                                ht["new_unit"] = changedPref["new_unit"];
                            }
                            foundExistPref = true;
                            break;
                        }
                    }
                    // record the the unit preference changed by the user for later
                    if (!foundExistPref)
                        modifiedPref.Add(changedPref);
                }
            }
            else if (isQuantityColumn(e.Cell.Column.Key))
            {
                if (!(e.Cell.Value is DBNull))
                {
                    //Display nice round number
                    UltraDataRow dataRow = (UltraDataRow)e.Cell.Row.ListObject;
                    dataRow.SetCellValue(e.Cell.Column.Key, String.Format("{0:0.00}", Convert.ToDouble(e.Cell.Value)), false);
                }

                updateEmwColumns(e.Cell);
            }
            else
            {
                updateReadOnlyColumns(e.Cell);
            }
            

            if (e.Cell.Column.Key == "SampleTaken")
            {
                object value = e.Cell.Value;
                if (value == null || value == DBNull.Value || String.IsNullOrEmpty(Convert.ToString(value)))
                {
                    e.Cell.Row.CellAppearance.BackColor = System.Drawing.Color.White;
                }
                else
                {
                    bool checkedValue = Convert.ToBoolean(value);

                    if (checkedValue)
                    {
                        e.Cell.Row.CellAppearance.BackColor = System.Drawing.Color.Orange;
                    }
                    else
                    {
                        e.Cell.Row.CellAppearance.BackColor = System.Drawing.Color.White;
                    }
                }

                //bool isChecked = Convert.ToBoolean(e.Cell.Value);
                //if (isChecked)
                //    e.Cell.Row.CellAppearance.BackColor = System.Drawing.Color.Orange;
                //else
                //    e.Cell.Row.CellAppearance.BackColor = System.Drawing.Color.White;
            }
            

            //Add YFC 20260729 Add Method For Warna OilPoint, WaterPoint etc
            if (e.Cell.Column.Key == "GasPoint")
            {
                bool isChecked = Convert.ToBoolean(e.Cell.Value);
                if (isChecked)
                {
                    checkGrid(e.Cell.Row.Index, "OilPoint", "WaterPoint", "OutlierPoint");
                    e.Cell.Row.CellAppearance.ForeColor = System.Drawing.Color.Red;
                }
                
                else
                    e.Cell.Row.CellAppearance.ForeColor = System.Drawing.Color.Black;

                
                
            }
            else if (e.Cell.Column.Key == "OilPoint")
            {
                bool isChecked = Convert.ToBoolean(e.Cell.Value);
                if (isChecked)
                {
                    checkGrid(e.Cell.Row.Index, "GasPoint", "WaterPoint", "OutlierPoint");
                    e.Cell.Row.CellAppearance.ForeColor = System.Drawing.Color.Green;
                }
                    
                else
                    e.Cell.Row.CellAppearance.ForeColor = System.Drawing.Color.Black;

                
            }

            else if (e.Cell.Column.Key == "WaterPoint")
            {
                bool isChecked = Convert.ToBoolean(e.Cell.Value);
                if (isChecked)
                {
                    checkGrid(e.Cell.Row.Index, "GasPoint", "OilPoint", "OutlierPoint");
                    e.Cell.Row.CellAppearance.ForeColor = System.Drawing.Color.Blue;
                }
                else
                    e.Cell.Row.CellAppearance.ForeColor = System.Drawing.Color.Black;

                
            }

            else if (e.Cell.Column.Key == "OutlierPoint")
            {
                bool isChecked = Convert.ToBoolean(e.Cell.Value);
                if (isChecked)
                {
                    e.Cell.Row.CellAppearance.ForeColor = System.Drawing.Color.DarkRed;
                    checkGrid(e.Cell.Row.Index, "GasPoint", "OilPoint", "WaterPoint");
                }
                else
                    e.Cell.Row.CellAppearance.ForeColor = System.Drawing.Color.Black;

                
            }
            
            //ultraGrid.Refresh(); 
        }

        private void ultraGrid_BeforeCellUpdate(object sender, BeforeCellUpdateEventArgs e)
        {
            

            //the unit row
            if (isUnitRow(e.Cell.Row))
                return;

            try
            {
                // Get property type
                PropertyInfo pi = typeof(FormationPressureData).GetProperty(e.Cell.Column.Key);
                UltraDataRow dataRow = (UltraDataRow)e.Cell.Row.ListObject;
                FormationPressureData pressureData = (FormationPressureData)dataRow.Tag;

                if (e.Cell.Column.Key == "SampleTaken")
                {
                    object value = e.Cell.Value;
                    if (value != null || value != DBNull.Value || !String.IsNullOrEmpty(Convert.ToString(value)))
                    {
                        bool checkedValue = Convert.ToBoolean(value);
                        if (checkedValue)
                        {
                            IList sampleList = facade.GetAllSampleByPressure(GetSessionKey(), pressureData);
                            if (sampleList.Count > 0)
                            {
                                MessageBox.Show("Result samples exist for this Pressure data point. " + Environment.NewLine + "If you want to uncheck this record, first go to Samples and delete the Sample Data.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                e.Cancel = true;
                                return;
                            }
                        }
                    }
                }


                if (isQuantityType(pi.PropertyType))
                {
                    double result;
                    QtyBase q = (QtyBase)pi.GetValue(pressureData, null);

                    if (double.TryParse(e.NewValue.ToString(), out result))
                    {
                        q.SetValue(result);
                    }
                    else if (String.IsNullOrEmpty(e.NewValue.ToString()))
                    {
                        q.SetValue(null);
                    }
                }
                else
                {
                    pi.SetValue(pressureData, (e.NewValue is DBNull) ? null : e.NewValue, null);
                }

                //Don't save the cell value, if the pressureData is a new data.
                if (pressureData.ID != Guid.Empty)
                {
                    facade.Save(GetSessionKey(), pressureData); 

                    //Only broadcast FormationPressureDataUpdated event if the data is related to the point in the chart
                    if (Array.IndexOf(chartPoints, e.Cell.Column.Key) >= 0 || e.Cell.Column.Key == "OutlierPoint")
                    {
                        OnFormationPressureDataUpdated();
                    }

                    //YFC 20140509 Jika ada perubahan di pretest data maka zone legend di update
                    RWeb6.FormationPressure.UI.PressureChartZones.ChangePretestData = true; 
                }
            }
            catch (Exception ex)
            {
                ErrorDialog.ShowErrorDialog(ex, logger);
                e.Cancel = true;
            }
        }

        private void ultraGrid_KeyUp(object sender, KeyEventArgs e)
        {
            UltraGrid grid = sender as UltraGrid;

           FormUtility.UltraGridKeyUpPerformAction(grid, e.KeyCode);
        }

        private static void ultraGrid_InitializeGroupByRow(object sender, InitializeGroupByRowEventArgs e)
        {
            if (!(e.Row.Rows[0].IsGroupByRow) && isUnitRow(e.Row.Rows[0]))
            {
                e.Row.Hidden = true;
            }
        }

        private void ultraGrid_InitializeRowsCollection(object sender, Infragistics.Win.UltraWinGrid.InitializeRowsCollectionEventArgs e)
        {
            //After the rows ungrouped, the FixedRows collection in ultragrid will be empty. re-add the unit row
            //to ultragrid FixedRows collection so the the unit row will always on top of the grid
            if (!isGridInGroupByMode() && ultraGrid.Rows.FixedRows.Count == 0)
            {
                ultraGrid.Rows.FixedRows.Add(getUnitRow());
            }

            for (int i = 0; i < e.Rows.Count; i++)
            { 

            }
            
        }

        private void ultraGrid_BeforeExitEditMode(object sender, Infragistics.Win.UltraWinGrid.BeforeExitEditModeEventArgs e)
        {
            string cellText = ultraGrid.ActiveCell.Text;

            if (String.IsNullOrEmpty(cellText) || e.CancellingEditOperation || e.ForceExit || isUnitRow(ultraGrid.ActiveRow))
                return;

            

            PropertyInfo propInfo = typeof(FormationPressureData).GetProperty(ultraGrid.ActiveCell.Column.Key);

            string errorMessage = String.Empty;

            double dblResult;
            int intResult;

            //Validate field that only accept numeric value
            if ((isQuantityType(propInfo.PropertyType) || propInfo.PropertyType == typeof(double?)) && !double.TryParse(cellText, out dblResult))
            {
                errorMessage = "numeric value";
            }
            else if (propInfo.PropertyType == typeof(int?) && !int.TryParse(cellText, out intResult))
            {
                errorMessage = "integer number";
            }

            if (!String.IsNullOrEmpty(errorMessage))
            {
                MessageBox.Show(String.Format("Please input {0}!", errorMessage), "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;

                //Revert to previous value
                ultraGrid.ActiveCell.EditorResolved.Value = ultraGrid.ActiveCell.Value is DBNull ? null : ultraGrid.ActiveCell.Value;
            }
        }

        #endregion

        #region UltraToolbar event handler

        private T ConvertRowToClass<T>(UltraGridRow row) where T : new()
        {
            T obj = new T();

            PropertyInfo[] properties = typeof(T).GetProperties();

            foreach (PropertyInfo property in properties)
            {
                if (!property.CanWrite)
                    continue;

                if (!row.Cells.Exists(property.Name))
                    continue;

                object value = row.Cells[property.Name].Value;

                if (value == null || value == DBNull.Value)
                    continue;

                try
                {
                    property.SetValue(
                        obj,
                        Convert.ChangeType(value, property.PropertyType),
                        null
                    );
                }
                catch
                {
                    // abaikan jika tipe tidak dapat dikonversi
                }
            }

            return obj;
        }

        /// <summary>
        /// Show context menu only if user right clicking on column header.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ultraToolbarsManager_BeforeToolDropdown(object sender, BeforeToolDropdownEventArgs e)
        {
            Point clientPoint = ultraGrid.PointToClient(Cursor.Position);
            contextMenuColumn = getColumnFromPoint(clientPoint);
            contextMenuRow = getRowFromPoint(clientPoint);
            bool flagEnableSample = false;

            bool dataRowSelected = ultraGrid.ActiveRow != null && ultraGrid.ActiveRow.ListIndex != -1 && contextMenuRow != null && contextMenuRow.IsDataRow && !isUnitRow(contextMenuRow);

            if (ultraGrid.ActiveRow != null)
            {
                UltraGridRow selectedGrid = ultraGrid.ActiveRow;
                FormationPressureData data = ConvertRowToClass<FormationPressureData>(selectedGrid);
                if (data.SampleTaken)
                    flagEnableSample = true;
            }

            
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
                            t.SharedProps.Enabled = dataRowSelected && facade.HasDeletePermission(GetSessionKey(), CurrentFormationPressureData);    // && HasWritePermission
                            break;
                        case ToolKeySortDescending:
                            ((StateButtonTool)t).Checked = contextMenuColumn != null && contextMenuColumn.SortIndicator == SortIndicator.Descending;
                            goto case ToolKeyBestFit;
                        case ToolKeySortAscending:
                            ((StateButtonTool)t).Checked = contextMenuColumn != null && contextMenuColumn.SortIndicator == SortIndicator.Ascending;
                            goto case ToolKeyBestFit;
                        case ToolKeyRemoveThisColumn:
                            t.SharedProps.Enabled = (contextMenuColumn != null && !contextMenuColumn.Header.Fixed);
                            break;
                        case ToolKeyBestFit:
                            t.SharedProps.Enabled = (contextMenuColumn != null);
                            break;
                        case "SavePreference":
                            t.SharedProps.Visible = unitRowSelected;
                            t.SharedProps.Enabled = modifiedPref.Count > 0;
                            break;
                        case "Hide_Unit_Row":
                            t.SharedProps.Enabled = !isGridInGroupByMode();
                            break;
                        case ToolKeyHideNewRow:
                            t.SharedProps.Enabled = !isGridInGroupByMode() && listRuns.Count > 0;
                            ultraToolbarsManager.Tools[ToolKeyHideNewRow].SharedProps.Caption = ultraGrid.DisplayLayout.Override.AllowAddNew == AllowAddNew.No ? "Show Add New Row" : "Hide Add New Row";
                            break;
                        case ToolKeyGroupByBox:
                            if (((StateButtonTool)t).Checked == false)
                                ((StateButtonTool)t).Checked = !ultraGrid.DisplayLayout.GroupByBox.Hidden;
                            break;
                        case ToolKeyDefaultGrouping:
                            if (((StateButtonTool)t).Checked == false)
                                ((StateButtonTool)t).Checked = isDefaultGroupingMode();
                            break;
                        case ToolKeyFreezeColumnstoLeft:
                            if (contextMenuColumn != null)
                            {
                                t.SharedProps.Enabled = !contextMenuColumn.Header.Fixed && contextMenuColumn.Index > columnFreezeIndex && formationPressureDatasource.Rows.Count > 0;
                                t.InstanceProps.Caption = contextMenuColumn.Index == 0 ? ToolKeyFreezeThisColumn : ToolKeyFreezeColumnstoLeft;
                            }
                            break;
                        case ToolKeyUnfreezeColumns:
                            if (contextMenuColumn != null)
                            {
                                t.SharedProps.Enabled = columnFreezeIndex > -1 && formationPressureDatasource.Rows.Count > 0;
                            }
                            break;
                        case ToolKeySampe :
                            t.SharedProps.Enabled = dataRowSelected && flagEnableSample;    // && HasWritePermission
                            break;
                    }
                }
            }
        }

        /// <summary>
        /// Context menu event handler.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ultraToolbarsManager_ToolClick(object sender, ToolClickEventArgs e)
        {
            switch (e.Tool.Key)
            {
                case ToolKeyFieldChooser:
                    GridFieldChooserDialog.ShowDialog(ultraGrid);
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
                    ultraGrid.DisplayLayout.GroupByBox.Hidden = !((StateButtonTool)e.Tool).Checked;
                    if (isGridInGroupByMode() && ultraGrid.DisplayLayout.GroupByBox.Hidden && !((StateButtonTool)ultraToolbarsManager.Tools[ToolKeyDefaultGrouping]).Checked)
                    {
                        ultraGrid.DisplayLayout.Bands[0].ClearGroupByColumns();
                    }
                    break;
                case "Delete":
                    deleteRow();
                    break;
                case ToolKeyDefaultGrouping:
                    {
                        //// TODO: set default grouping (Project -> Well -> Suite)
                        UltraGridBand fpdBand = ultraGrid.DisplayLayout.Bands[0];
                        if (((StateButtonTool)e.Tool).Checked)
                        {
                            if (isDefaultGroupingMode()) return; //Do nothing if already in default grouping mode

                            fpdBand.SortedColumns.Clear();

                            // default grouping
                            for (int i = 0; i < readOnlyColumns.Length; i++)
                                fpdBand.SortedColumns.Add(readOnlyColumns[i], false, true);
                        }
                        else
                        {
                            fpdBand.ClearGroupByColumns();
                        }
                    }
                    break;
                case "Hide_Unit_Row":
                    ultraGrid.Rows[0].Hidden = !ultraGrid.Rows[0].Hidden;
                    e.Tool.SharedProps.Caption = ultraGrid.Rows[0].Hidden ? "Show Unit Row" : "Hide Unit Row";
                    break;
                case ToolKeyHideNewRow:
                    isAddRowVisible = ultraGrid.DisplayLayout.Override.AllowAddNew == AllowAddNew.No;
                    ultraGrid.DisplayLayout.Override.AllowAddNew = isAddRowVisible ? AllowAddNew.FixedAddRowOnBottom : AllowAddNew.No;
                    break;
                case "SavePreference":
                    SaveChangedPreference();
                    break;
                case ToolKeyFreezeColumnstoLeft:
                    if (columnFreezeIndex <= contextMenuColumn.Index)
                    {
                        columnFreezeIndex = contextMenuColumn.Index;
                        for (int i = columnFreezeIndex; i >= 0; i--)
                        {
                            if (!ultraGrid.DisplayLayout.Bands[0].Columns[i].Header.Fixed)
                                ultraGrid.DisplayLayout.Bands[0].Columns[i].Header.Fixed = true;
                        }
                    }
                    break;
                case ToolKeyUnfreezeColumns:
                    for (int i = columnFreezeIndex; i >= 0; i--)
                    {
                        ultraGrid.DisplayLayout.Bands[0].Columns[i].Header.Fixed = false;
                    }
                    columnFreezeIndex = -1;
                    break;
                case ToolKeySampe :
                    PressureSample.ShowDialog(CurrentFormationPressureData, unitSystem, GetSessionKey());
                    break;
            }
        }

        internal protected void SaveChangedPreference()
        {
            if (modifiedPref.Count > 0)
            {
                string prompt = "You are going to save the following unit preferences.\n\n" + buildChangedPrefList();
                DialogResult dlgResult = MessageBox.Show(prompt, "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

                if (dlgResult == DialogResult.OK)
                {
                    // TODO: user can select what unit pref from the list to save??
                    foreach (Hashtable ht in modifiedPref)
                    {
                        UnitFactory.SaveUnitPreference((PropertyInfo)ht["property"]);
                    }
                    
                    modifiedPref.Clear();
                }

            }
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

            foreach (Hashtable ht in modifiedPref)
            {
                UnitSystem us = ht["unit_system"] as UnitSystem;
                PropertyInfo prop = (PropertyInfo)ht["property"];
                Unit newUnit = (Unit)ht["new_unit"];
                Unit initialUnit = (Unit)ht["initial_unit"];

                string propertyDisplayName = FormUtility.GetDisplayName(prop) ?? prop.Name;

                string changeUnitListItem = INDENT + propertyDisplayName +
                    string.Format(UNIT_SECTION_FORMATTING_STR, initialUnit.UnitName, newUnit.UnitName);

                if (us == UnitSystem.METRIC)
                    metricList += changeUnitListItem;
                else if (us == UnitSystem.IMPERIAL)
                    imperialList += changeUnitListItem;
                else if (us == UnitSystem.API)
                    apiList += changeUnitListItem;
                else if (us == UnitSystem.CUSTOM)
                    customList += changeUnitListItem;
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

        #endregion

        #region UltraDataSource event handler

        private void formationPressureDatasource_RowAdded(object sender, RowAddedEventArgs e)
        {
            if (listRuns.Count == 0)
            {
                MessageBox.Show("Please select some Runs before adding a new Pretest Data !", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                formationPressureDatasource.Rows.Remove(e.Row);
                return;
            }

            FormationPressureData newData = new FormationPressureData();
            UnitSetter us = new UnitSetter(unitSystem);
            us.SetUnits(newData);
            newData.WirelineRun = listRuns[listRuns.Count - 1] as WirelineRun;

            addFormationPressureDataToDataSource(newData, false, e.Row);
        }

        private void formationPressureDatasource_RowDeleting(object sender, RowDeletingEventArgs e)
        {
            if (CurrentFormationPressureData != null && CurrentFormationPressureData.ID != Guid.Empty)
            {
                if (MessageBox.Show("Delete Pretest Number " + CurrentFormationPressureData.PretestNumber + "?", "Delete Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    OnFormationPressureDataDeleting(e);
                else
                    e.Cancel = true;
            }
            else
            {
                //Don't delete the unit row
                if (getUnitRow().ListObject.Equals(e.Row))
                    e.Cancel = true;
            }

        }

        private void formationPressureDatasource_RowDeleted(object sender, RowDeletedEventArgs e)
        {
            ultraGrid.Refresh();

            FormationPressureData data = e.Row.Tag as FormationPressureData;
            
            if (data != null && data.ID != Guid.Empty)
            {
                facade.Delete(GetSessionKey(), data);
            }

            setTitle();
        }

        #endregion

        #region Utility

        private UltraGridRow findRow(FormationPressureData data, RowsCollection rows)
        {
            UltraGridRow gridRow = null;

            foreach (UltraGridRow row in rows)
            {
                if (row is UltraGridGroupByRow)
                {
                    gridRow = findRow(data, ((UltraGridGroupByRow)row).Rows);

                    if (gridRow != null)
                        return gridRow;

                    continue;
                }

                UltraDataRow datarow = row.ListObject as UltraDataRow;

                if (datarow == null)
                    continue;

                if (data == datarow.Tag as FormationPressureData)
                    return row;
            }

            // not found
            return gridRow;
        }

        private void registerEventHandler()
        {
            //Event handler when FormationPressureData deleted
            formationPressureDatasource.RowDeleting += formationPressureDatasource_RowDeleting;
            formationPressureDatasource.RowDeleted += formationPressureDatasource_RowDeleted;

            //Event handler when new FormationPressureData added
            formationPressureDatasource.RowAdded += formationPressureDatasource_RowAdded;
            ultraGrid.AfterRowUpdate += ultraGrid_AfterRowUpdate;
            runSelector.BeforeDropDown += runSelector_BeforeDropDown;

            //Event handler when column grouping occurs
            ultraGrid.InitializeGroupByRow += ultraGrid_InitializeGroupByRow;
            ultraGrid.InitializeRowsCollection += ultraGrid_InitializeRowsCollection;

            //Event handler for field validation
            ultraGrid.BeforeExitEditMode += ultraGrid_BeforeExitEditMode;
           

            Application.Idle += Application_Idle;
        }


        private UltraGridColumn getColumnFromPoint(Point p)
        {
            UIElement ui = ultraGrid.DisplayLayout.UIElement.ElementFromPoint(p);
            UltraGridColumn c = null;
            if (ui != null)
            {
                c = (UltraGridColumn)ui.GetContext(typeof(UltraGridColumn));
            }
            return c;
        }

        private UltraGridRow getRowFromPoint(Point p)
        {
            UIElement ui = ultraGrid.DisplayLayout.UIElement.ElementFromPoint(p);
            UltraGridRow r = null;
            if (ui != null)
            {
                r = (UltraGridRow)ui.GetContext(typeof(UltraGridRow));
            }
            return r;
        }

        private void setReadOnly()
        {
            ultraGrid.DisplayLayout.Bands[0].Override.AllowUpdate = readOnly ? DefaultableBoolean.False : DefaultableBoolean.True;
        }

        private void deleteRow()
        {
            if (ultraGrid.ActiveRow != null && ultraGrid.ActiveRow.ListIndex != -1)
                formationPressureDatasource.Rows.RemoveAt(ultraGrid.ActiveRow.ListIndex, true);
        }

        private void formatColumns()
        {
            for (int i = 0; i < readOnlyColumns.Length; i++)
            {
                if (ultraGrid.DisplayLayout.Bands[0].Columns.Exists(readOnlyColumns[i]))
                {
                    ultraGrid.DisplayLayout.Bands[0].Columns[readOnlyColumns[i]].CellActivation = Activation.NoEdit;
                }
            }

            //Add date time editor to columns with DateTime DataType
            foreach (PropertyInfo pi in getPressureDataProperties())
            {
                if (!ultraGrid.DisplayLayout.Bands[0].Columns.Exists(pi.Name))
                    continue;

                UltraGridColumn gridColumn = ultraGrid.DisplayLayout.Bands[0].Columns[pi.Name];

                if (pi.PropertyType == typeof(DateTime?))
                {
                    gridColumn.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.DateTime;
                    gridColumn.Width = 120;
                    continue;
                }

                if (isQuantityType(pi.PropertyType))
                {
                    gridColumn.SortComparer = UltraGridSortNumericStringComparer.Default;
                    gridColumn.CellAppearance.TextHAlign = HAlign.Right;
                }
            }

            IList results = new ArrayList();
            results.Add("Aborted");
            results.Add("Dry");
            results.Add("Not Valid");
            results.Add("Seal Failure");
            results.Add("Super Charged");
            results.Add("Tight");
            results.Add("Valid");

            pretestResult.DataSource = results;
            DefaultEditorOwnerSettings resultEditorSettings = new DefaultEditorOwnerSettings();
            resultEditorSettings.ValueList = pretestResult;
            EmbeddableEditorBase resultEditor = new EditorWithCombo(new DefaultEditorOwner(resultEditorSettings));
            ultraGrid.DisplayLayout.Bands[0].Columns["PretestResult"].Editor = resultEditor;
            ultraGrid.DisplayLayout.Bands[0].Columns["PretestResult"].Width = 50;
            ultraGrid.DisplayLayout.Bands[0].Columns["PretestResult"].Style = Infragistics.Win.UltraWinGrid.ColumnStyle.DropDownList;
            ultraGrid.DisplayLayout.Bands[0].Columns["PretestResult"].Width = 100;

            ultraGrid.DisplayLayout.Override.WrapHeaderText = DefaultableBoolean.True;
        }

        private void formatAddNewRow()
        {
            ultraGrid.DisplayLayout.Override.TemplateAddRowPrompt = "Click here to add a new Pretest Data...";
            ultraGrid.DisplayLayout.Override.TemplateAddRowPromptAppearance.ForeColor = Color.Maroon;
            ultraGrid.DisplayLayout.Override.TemplateAddRowPromptAppearance.FontData.Bold = DefaultableBoolean.True;

            Controls.Add(runSelector);
            DefaultEditorOwnerSettings editorSettings = new DefaultEditorOwnerSettings();
            editorSettings.ValueList = runSelector;

            EmbeddableEditorBase editor = new EditorWithCombo(new DefaultEditorOwner(editorSettings));
            ultraGrid.DisplayLayout.Bands[0].Columns["WirelineRun"].Editor = editor;
            ultraGrid.DisplayLayout.Bands[0].Columns["WirelineRun"].ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.OnCellActivate;
        }

        private DataTable createRunsDataSource()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Run", typeof(WirelineRun));
            dt.Columns.Add("Suite", typeof(WirelineSuite));
            dt.Columns.Add("Well", typeof(IWell));
            dt.Columns.Add("Project", typeof(IProject));

            foreach (WirelineRun run in listRuns)
            {
                //YFC 20260507 ==
                if (run.RunType == "LWD")
                    dt.Rows.Add(run, null, run.LWDRun.SideTrack.Well, run.LWDRun.SideTrack.Well.Project);
                else
                    dt.Rows.Add(run, run.WirelineSuite, run.WirelineSuite.SideTrack.Well, run.WirelineSuite.SideTrack.Well.Project);
            }

            return dt;
        }

        private void updateEmwColumns(UltraGridCell cell)
        {
            UltraDataRow dataRow = (UltraDataRow)cell.Row.ListObject;

            switch (cell.Column.Key)
            {
                case "PretestTVDSS":
                    PropertyInfo propInfo;
                    for (int i = 0; i < emwColumns.Length; i++)
                    {
                        string columnName = emwColumns[i];
                        propInfo = typeof(FormationPressureData).GetProperty(columnName);
                        QtyMassPerVolume emwProp = (QtyMassPerVolume)propInfo.GetValue(CurrentFormationPressureData, null);
                        dataRow.SetCellValue(columnName, emwProp.ToString(), false);
                    }
                    break;
                case "FsipPsia":
                    dataRow.SetCellValue(emwColumns[0], CurrentFormationPressureData.EmwFsip.ToString(), false);
                    break;
                case "HydrostaticAfterPsia":
                    dataRow.SetCellValue(emwColumns[1], CurrentFormationPressureData.EmwHydrostaticAfterPsia.ToString(), false);
                    break;
                case "HydrostaticAfterPsig":
                    dataRow.SetCellValue(emwColumns[2], CurrentFormationPressureData.EmwHydrostaticAfterPsig.ToString(), false);
                    break;
                case "HydrostaticBeforePsia":
                    dataRow.SetCellValue(emwColumns[3], CurrentFormationPressureData.EmwHydrostaticBeforePsia.ToString(), false);
                    break;
                case "HydrostaticBeforePsig":
                    dataRow.SetCellValue(emwColumns[4], CurrentFormationPressureData.EmwHydrostaticBeforePsig.ToString(), false);
                    break;
                default:
                    break;
            }
        }

        private void updateReadOnlyColumns(UltraGridCell ultraGridCell)
        {
            if (ultraGridCell.Column.Key == "WirelineRun")
            {
                ((UltraDataRow)ultraGridCell.Row.ListObject).SetCellValue("WirelineSuite", CurrentFormationPressureData.WirelineSuite, false);
                ((UltraDataRow)ultraGridCell.Row.ListObject).SetCellValue("Well", CurrentFormationPressureData.Well, false);
                ((UltraDataRow)ultraGridCell.Row.ListObject).SetCellValue("Project", CurrentFormationPressureData.Project, false);
            }
        }

        private bool isGridInGroupByMode()
        {
            return ultraGrid.Rows.Count > 0 && ultraGrid.Rows[0].IsGroupByRow;
        }

        private void refreshSortedColumn(bool regroupBy)
        {
            ultraGrid.DisplayLayout.Bands[0].SortedColumns.RefreshSort(regroupBy);
        }

        //private int Compare(object x, object y)
        //{
        //    UltraGridColumn col1 = (UltraGridColumn)x;
        //    UltraGridColumn col2 = (UltraGridColumn)y;

        //    return string.Compare(
        //        col1.Header.Caption,
        //        col2.Header.Caption
        //    );
        //}

        //private ColumnsCollection SortColumnsAscending(
        //ColumnsCollection columns)
        //{
        //    ArrayList list = new ArrayList();

        //    // Copy columns ke ArrayList
        //    foreach (UltraGridColumn col in columns)
        //    {
        //        list.Add(col);
        //    }

        //    // Sorting
        //    list.Sort(new ColumnComparer());

        //    // Set ulang posisi kolom
        //    for (int i = 0; i < list.Count; i++)
        //    {
        //        UltraGridColumn col = (UltraGridColumn)list[i];
        //        col.Header.VisiblePosition = i;
        //    }

        //    // Return collection yang sudah terurut
        //    return columns;
        //}

        private void loadLayout()
        {
            try
            {
                if (File.Exists(layoutSettingsFilePath))
                {
                    ultraGrid.DisplayLayout.LoadFromXml(layoutSettingsFilePath);

                    //Don't display add new row if no available runs in the pressuredatagrid
                    if (listRuns.Count == 0)
                        ultraGrid.DisplayLayout.Override.AllowAddNew = AllowAddNew.No;

                    ColumnsCollection columns = ultraGrid.DisplayLayout.Bands[0].Columns;

                    // Set ulang kolom behaviour (bold, italic and normal)
                    for (int i = 0; i < columns.Count; i++)
                    {
                        UltraGridColumn col = (UltraGridColumn)columns[i];
                        if (col.Header.Caption.ToUpper() == sCOMMENTS || col.Header.Caption.ToUpper() == sFINALSHUTINPRESS || col.Header.Caption.ToUpper() == sFORMATION || col.Header.Caption.ToUpper() == sINITIALFORMATIONEMW || col.Header.Caption.ToUpper() == sINITIALSHUTINPRESS || col.Header.Caption.ToUpper() == sMOBILITY || col.Header.Caption.ToUpper() == sDEPTHMD || col.Header.Caption.ToUpper() == sDEPTHTVD || col.Header.Caption.ToUpper() == sPRETESTNUMBER || col.Header.Caption.ToUpper() == sSETTIME)
                        {
                            col.Header.Appearance.FontData.Bold = Infragistics.Win.DefaultableBoolean.True;
                        }
                        else if (col.Header.Caption.ToUpper() == s6SECSLOPE || col.Header.Caption.ToUpper() == sANNUALPRESSUREBEFORE || col.Header.Caption.ToUpper() == sANNUALPRESSUREAFTER || col.Header.Caption.ToUpper() == sCURCULATIONRATE || col.Header.Caption.ToUpper() == sMUDWIGHT || col.Header.Caption.ToUpper() == sFINALTEMPERATURE || col.Header.Caption.ToUpper() == sINITIALDRAWDOWNPRESSURE || col.Header.Caption.ToUpper() == sNUMBERBESTTEST || col.Header.Caption.ToUpper() == sPRETESTDURATION1 || col.Header.Caption.ToUpper() == sPRETESTDURATION2
                            || col.Header.Caption.ToUpper() == sPRETESTRATE1 || col.Header.Caption.ToUpper() == sPRETESTRATE2 || col.Header.Caption.ToUpper() == sPRETESTVOL1 || col.Header.Caption.ToUpper() == sPRETESTVOL2 || col.Header.Caption.ToUpper() == sPROBEORIENTATION || col.Header.Caption.ToUpper() == sPUMPSTATUS || col.Header.Caption.ToUpper() == sQUALITYBITBESTTEST || col.Header.Caption.ToUpper() == sREPEATDRAWDOWNPRESSURE1 || col.Header.Caption.ToUpper() == sREPEATDRAWDOWNPRESSURE2 || col.Header.Caption.ToUpper() == sREPEATFORMATIONEMW1
                            || col.Header.Caption.ToUpper() == sREPEATFORMATIONEMW2 || col.Header.Caption.ToUpper() == sREPEATFORMATIONPRESSURE1 || col.Header.Caption.ToUpper() == sREPEATFORMATIONPRESSURE2 || col.Header.Caption.ToUpper() == sTESTTYPE || col.Header.Caption.ToUpper() == sTESTTYPEREMARK || col.Header.Caption.ToUpper() == sRESULTREMARK || col.Header.Caption.ToUpper() == sTIMESINCEDRILLED || col.Header.Caption.ToUpper() == sTOTALTESTTIME || col.Header.Caption.ToUpper() == sWELLDEVIATION)
                        {
                            col.Header.Appearance.FontData.Italic = Infragistics.Win.DefaultableBoolean.True;
                        }
                    }

                    //ColumnsCollection sortingColumns = SortColumnsAscending(columns);

                    //for (int i = 0; i < sortingColumns.Count; i++)
                    //{
                    //    if (sortingColumns[i].Header.Fixed)
                    //    {
                    //        columnFreezeIndex = i;
                    //    }
                    //    else
                    //    {
                    //        break;
                    //    }
                    //}

                    for (int i = 0; i < columns.Count; i++)
                    {
                        if (columns[i].Header.Fixed)
                        {
                            columnFreezeIndex = i;
                        }
                        else
                        {
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message);
            }
        }

        private bool isDefaultGroupingMode()
        {
            if (isGridInGroupByMode())
            {
                ColumnsCollection columns = ultraGrid.DisplayLayout.Bands[0].Columns;

                int j = 0;

                for (int i = 0; i < readOnlyColumns.Length; i++)
                {
                    if (columns[readOnlyColumns[0]].IsGroupByColumn)
                        j++;
                }

                return j == readOnlyColumns.Length;
            }
            return false;
        }

        #endregion

        #region This control events

        protected void OnFormationPressureDataDeleting(RowDeletingEventArgs e)
        {
            if (FormationPressureDataDeleting != null)
            {
                FormationPressureDataCancelEventArgs cancelEventArgs = new FormationPressureDataCancelEventArgs(CurrentFormationPressureData);
                FormationPressureDataDeleting(this, cancelEventArgs);
                if (e != null)
                {
                    e.Cancel = cancelEventArgs.Cancel;
                }
            }
        }

        private void OnFormationPressureDataUpdated()
        {
            if (FormationPressureDataUpdated != null && CurrentFormationPressureData.ID != Guid.Empty)
            {
                FormationPressureDataUpdated(this, CurrentFormationPressureData.ID);
            }
        }

        private void OnRefreshPressureDataUpdated(Guid pressureDataID)
        {
            if (RefreshPressureDataUpdated != null && pressureDataID != Guid.Empty)
            {
                RefreshPressureDataUpdated(this, pressureDataID);
            }
        }

        #endregion

        #region Context-sensitive help

        private void setHelpSystem()
        {
            Helper helper = new Helper();
            helpProvider = helper.SetHelpSystem(this);
        }

        #endregion

        #region about unit row

        private static string[] propertyOrder =
        {
            "PretestNumber",
            "PretestMD",
            "PretestTVDSS",
            "FormationTop",
            "FsipPsia",
            "Mobility",
            "PretestResult",
            "FinalTemperature",
            "WellDeviation",
            "Comments",
            "HydrostaticBeforePsia",
            "DrawDownVolume",
            "HydrostaticAfterPsia",
            "AnnualPressureBefore",
            "TestType",
            "SixSecSlope",
            "PumpStatus",
            "CirculationRate",
            "QualityBitBestTest",
            "ProbeOrientation",
            "AnnualPressureAfter"
        };

        static int GetOrder(string[] order, string propertyName)
        {
            for (int i = 0; i < order.Length; i++)
            {
                if (order[i] == propertyName)
                    return i;
            }

            // Jika property tidak ada di array,
            // letakkan di paling bawah
            return Int32.MaxValue;
        }


        /// <summary>
        /// build a data source and replace the quantity column type to string type
        /// </summary>
        /// <returns></returns>
        private static UltraDataSource buildDataSourceWithSchema()
        {
            UltraDataSource ds = new UltraDataSource();
            
            PropertyInfo[] prop = getPressureDataProperties();
            //Array.Sort(prop, delegate(PropertyInfo x, PropertyInfo y)
            //{
            //    return string.Compare(x.Name, y.Name);
            //});

            Array.Sort(prop, delegate(PropertyInfo x, PropertyInfo y)
            {
                return GetOrder(propertyOrder, x.Name).CompareTo(GetOrder(propertyOrder, y.Name));
            });
            

            //foreach (PropertyInfo pInfo in getPressureDataProperties())
            foreach (PropertyInfo pInfo in prop)
            {
                // Exclude non browsable property
                if (!FormUtility.IsPropertyBrowsable(pInfo))
                    continue;

                // quantity type 
                if (typeof(QtyBase).IsAssignableFrom(pInfo.PropertyType))
                {
                    // can not convert the unit row string to quantity type, just use string for the column type
                    ds.Band.Columns.Add(pInfo.Name, typeof(string));
                }
                else
                {
                    ds.Band.Columns.Add(pInfo.Name, pInfo.PropertyType);
                }
            }

            return ds;
        }

        private void buildUltraGridFromDatasource(UltraDataSource dataSource)
        {
            // bind the grid to the datasource
            ultraGrid.DataSource = dataSource;

            int countRow = 0;
            foreach (UltraGridColumn col in ultraGrid.DisplayLayout.Bands[0].Columns)
            {
                PropertyInfo pInfo = getDataPropertyInfoFromKey(col.Key);
                string displayName = FormUtility.GetDisplayName(pInfo);
                if (displayName != null)
                    col.Header.Caption = displayName;

                if (countRow > 19) 
                    col.Hidden = true ;

                countRow +=1;
            }
        }

        //called after view created
        public void addUnitRow()
        {
            ultraGrid.AfterCellUpdate -= ultraGrid_AfterCellUpdate;

            //insert an empty row to position 0
            //NOTE: the first row is always unit row, so never convert this to formation pressure data
            //formationPressureDataColBindingSource.Insert(0, new FormationPressureData());
            formationPressureDatasource.Rows.Insert(0);

            UltraGridRow unitRow = ultraGrid.Rows[0];
            unitRow.Appearance.BackColor = Color.Yellow;
            foreach (PropertyInfo pi in getPressureDataProperties())
            {
                if (ultraGrid.DisplayLayout.Bands[0].Columns.Exists(pi.Name))
                {
                    UltraGridColumn column = ultraGrid.DisplayLayout.Bands[0].Columns[pi.Name];
                    UltraGridCell unitCell = unitRow.Cells[column];

                    if (!isQuantityType(pi.PropertyType))
                    {
                        //Disable all cell that not related to QtyBase
                        unitCell.CellDisplayStyle = CellDisplayStyle.PlainText;
                        unitCell.Activation = Activation.NoEdit;
                    }
                    else
                    {
                        const string strPrefix = "unit_value_list_";

                        ValueList unitValueList = !ultraGrid.DisplayLayout.ValueLists.Exists(strPrefix + pi.Name) ? ultraGrid.DisplayLayout.ValueLists.Add(strPrefix + pi.Name) : ultraGrid.DisplayLayout.ValueLists[strPrefix + pi.Name];
                        unitValueList.SortStyle = ValueListSortStyle.Ascending;

                        UnitPreference up = UnitSetter.GetUnitPreference(pi);//UnitFactory.CreateUnitPreference(GetSessionKey(), pi);
                        Unit currentUnit = up.GetUnit(unitSystem);

                        if (unitValueList.ValueListItems.Count == 0)
                        {
                            foreach (Unit unit in up.UnitCategory.Units)
                                unitValueList.ValueListItems.Add(unit);
                        }

                        unitCell.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.DropDownList;
                        unitCell.ValueList = unitValueList;

                        //TODO: user change unit system??
                        unitCell.Value = currentUnit.UnitName;

                        // attach the unit to the cell....
                        unitCell.Tag = currentUnit;
                    }
                }
            }

            if (!ultraGrid.Rows.FixedRows.Contains(unitRow))
            {
                ultraGrid.Rows.FixedRows.Add(unitRow);
            }

            ultraGrid.AfterCellUpdate += ultraGrid_AfterCellUpdate;
        }

        private void addFormationPressureDataToDataSource(FormationPressureData pressureData, bool raiseAddEvent)
        {
            addFormationPressureDataToDataSource(pressureData, raiseAddEvent, null);
        }

        private void addFormationPressureDataToDataSource(FormationPressureData pressureData, bool raiseAddEvent, UltraDataRow dataRow)
        {
            UltraDataRow newRow = dataRow ?? formationPressureDatasource.Rows.Add(raiseAddEvent);

            //string field = string.Empty;
            try
            {
                foreach (PropertyInfo pInfo in getPressureDataProperties())
                {
                    //field = pInfo.Name;
                    if (ultraGrid.DisplayLayout.Bands[0].Columns.Exists(pInfo.Name))
                    {
                        //if (pInfo.Name == "Project")
                        //{
                        //    MessageBox.Show(pInfo.Name);
                        //}
                        if (isQuantityType(pInfo.PropertyType))
                        {
                            // convert to string
                            QtyBase quantity = (QtyBase)pInfo.GetValue(pressureData, null);
                            quantity.Unit = getPropertyUnitFromColumn(pInfo.Name);
                            newRow[pInfo.Name] = quantity.ToString();
                        }
                        else
                        {
                            //YFC 20260506 ==
                            if (pressureData.WirelineRun.RunType == "LWD")
                                if (pressureData.LWDRun == null)
                                {
                                    WirelineFacade wellFacade = new WirelineFacade();
                                    LWDRun lwdRun = wellFacade.GetLWDRunByID(GetSessionKey(), pressureData.WirelineRun.ID);
                                    pressureData.LWDRun = lwdRun;
                                    pressureData.WirelineRun.LWDRun = lwdRun;
                                }

                            //if (pInfo.Name == "PretestResult")
                            //    MessageBox.Show(pInfo.GetValue(pressureData, null).ToString());

                            newRow[pInfo.Name] = pInfo.GetValue(pressureData, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(field);
                ErrorDialog.ShowErrorDialog(ex);
            }

            newRow.Tag = pressureData;
        }

        private static PropertyInfo[] getPressureDataProperties()
        {
            if (pressureDataProperties == null)
            {
                BindingFlags propertyFilterFlags = BindingFlags.DeclaredOnly | BindingFlags.Public | BindingFlags.Instance;
                pressureDataProperties = typeof(FormationPressureData).GetProperties(propertyFilterFlags);
            }
            return pressureDataProperties;
        }

        private static bool isQuantityType(Type type)
        {
            return typeof(QtyBase).IsAssignableFrom(type);
        }

        private static bool isUnitRow(UltraGridRow gridRow)
        {
            UltraDataRow unitRow = gridRow.ListObject as UltraDataRow;

            if (unitRow == null)
            {
                return false;
            }

            return unitRow.Index == UNIT_ROW_INDEX;
        }

        private Unit getPropertyUnitFromColumn(string colKey)
        {
            if (isQuantityColumn(colKey))
            {
                UltraGridCell unitCell = !isGridInGroupByMode() ? ultraGrid.Rows[0].Cells[colKey] : getUnitRow().Cells[colKey];
                return unitCell.Tag as Unit;
            }

            return null;
        }

        private void refreshQuantityColumn(string colKey)
        {
            if (isQuantityColumn(colKey))
            {
                PropertyInfo pInfo = typeof(FormationPressureData).GetProperty(colKey);
                foreach (UltraDataRow row in formationPressureDatasource.Rows)
                {
                    if (row.Index < dataRowStartIndex)
                        continue;

                    FormationPressureData fpd = row.Tag as FormationPressureData;

                    row[pInfo.Name] = pInfo.GetValue(fpd, null).ToString();
                }
            }
        }

        private static bool isQuantityColumn(string colKey)
        {
            PropertyInfo pInfo = typeof(FormationPressureData).GetProperty(colKey);

            return (pInfo != null && isQuantityType(pInfo.PropertyType));
        }

        private static PropertyInfo getDataPropertyInfoFromKey(string propertyName)
        {
            return typeof(FormationPressureData).GetProperty(propertyName);
        }

        private UltraGridRow getUnitRow()
        {
            UltraGridRow[] arrGridRow = ultraGrid.Rows.GetAllNonGroupByRows();

            for (int i = 0; i < arrGridRow.Length; i++)
            {
                UltraGridRow row = arrGridRow[i];

                if (isUnitRow(row))
                    return row;
            }

            return null;
        }

        private void setTitle()
        {
            DockableWindow dockWIndow = Parent.Parent as DockableWindow;

            if (dockWIndow == null)
                return;

            DockableControlPane pane = dockWIndow.Pane;
            const string mainTitle = "Pretest Data";
            int dataRowsCount = formationPressureDatasource.Rows.Count - 1;

            if (dataRowsCount > 1)
                pane.Text = string.Format(mainTitle + " ({0} rows)", dataRowsCount);
            else pane.Text = dataRowsCount == 1 ? string.Format(mainTitle + " ({0} row)", dataRowsCount) : mainTitle;

            pane.TextTab = mainTitle;
        }

        #endregion

        private void ultraGrid_AfterSelectChange(object sender, AfterSelectChangeEventArgs e)
        {
            //e.Type == typeof(UltraGridRow) &&
            if (RowSelectionChanged != null)
                RowSelectionChanged(this, new EventArgs());
        }

        private void ultraGrid_AfterRowActivate(object sender, EventArgs e)
        {
            if (RowSelectionChanged != null)
                RowSelectionChanged(this, new EventArgs());
        }

        private string GetSessionKey()
        {
            //if (_sessionKeyPassing != null)
            //    return _sessionKeyPassing;
            //else
            //{

                ISessionKeyProvider provider = Parent as ISessionKeyProvider;

                if (provider == null)
                    throw new RWeb6Exception("PressureDataGrid's Parent should be ISessionKeyProvider");

                return provider.SessionKey;
            //}
        }

        private void ultraGrid_InitializeLayout(object sender, InitializeLayoutEventArgs e)
        {
            e.Layout.ScrollStyle = ScrollStyle.Immediate;
            e.Layout.UseFixedHeaders = true;
            e.Layout.Bands[0].Override.FixedHeaderIndicator = FixedHeaderIndicator.None;
            e.Layout.Override.FixedCellAppearance.BackColor = Color.LightYellow;
            e.Layout.ViewStyleBand = ViewStyleBand.OutlookGroupBy;

           
        }
    }
}


