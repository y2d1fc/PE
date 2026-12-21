using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using RWeb6.BO.FormationPressure;
using Infragistics.Win.UltraWinGrid;
using Infragistics.Win.UltraWinDataSource;
using System.Reflection;
using RWeb6.UI.Windows.Base;
using RWeb6.FW.Units;
using Infragistics.Win;
using RWeb6.FW.Help;
using Infragistics.Win.UltraWinEditors;
using log4net;
using FW.Persistence.Interface;
using RWeb6.FW.Persistence;
using RWeb.Infrastructure.Interface;
using Infragistics.Win.UltraWinToolbars;

namespace RWeb6.UI.Windows.FormationPressure
{
    public partial class PressureSample : Form
    {
        private UltraToolbarsManager toolbarManager;
        private PopupMenuTool popupMenuGrid;
        private ButtonTool buttonDelete;
        private UltraGridRow selectedRow;
        private string _flagDeleteGrid;
        

        private readonly UltraDataSource hydrocarbonDataSource;
        private static PropertyInfo[] hydrocarbonDataProperties;

        private readonly UltraDataSource gasDataSource;
        private static PropertyInfo[] gasDataProperties;

        private readonly UltraDataSource waterDataSource;
        private static PropertyInfo[] waterDataProperties;

        private const string Hydrocarbon = "HYDROCARBON";
        private const string Gas = "GAS";
        private const string Water = "WATER";

        private static string _sessionKey;
        private static UnitSystem _unitSystem;
        private static FormationPressureData _currentPressureSelected;
        private readonly FormationPressureFacade facade;

        private readonly UltraDropDown sampleTypeHydrocarbon = new UltraDropDown();
        private readonly UltraDropDown sampleTypeGas = new UltraDropDown();
        private readonly UltraDropDown sampleTypeWater = new UltraDropDown();

        private IList sampleAllTypeList;
        private IList sampleTableList;
        private IList sampleHidrocarbonList;
        private IList sampleGasList;
        private IList sampleWaterList;

        protected const int UNIT_ROW_INDEX = 0;

        private bool readOnly;

        public PressureSample()
        {
            InitializeComponent();
        }

        public SampleHydrocarbon CurrentSampleHydrocarbon
        {
            get { return (SampleHydrocarbon)((UltraDataRow)ultraGridHydrocarbon.ActiveRow.ListObject).Tag; }
        }

        public SampleGas CurrentSampleGas
        {
            get { return (SampleGas)((UltraDataRow)ultraGridGas.ActiveRow.ListObject).Tag; }
        }

        public SampleWaterFiltrateMud_Data CurrentSampleWater
        {
            get { return (SampleWaterFiltrateMud_Data)((UltraDataRow)ultraGridWater.ActiveRow.ListObject).Tag; }
        }
        

        internal static DialogResult ShowDialog(FormationPressureData currentPressureSelected, UnitSystem unitSystem, string sessionKey)
        {
            _sessionKey = sessionKey;
            _unitSystem = unitSystem;

            using (PressureSample dialog = new PressureSample(currentPressureSelected))
            {
                return dialog.ShowDialog();
            }
        }

        public bool ReadOnly
        {
            get { return readOnly; }
            set
            {
                readOnly = value;
                setReadOnly();
            }
        }

        private void getComboSampleTypeHeader(FormationPressureFacade facade)
        {
            //sampleTypeList = facade.GetAllSampleType(_sessionKey);
            cboSampleType.Items.Clear();

            DataTable dt = new DataTable();
            dt.Columns.Add("Id", typeof(string));
            dt.Columns.Add("Nama", typeof(string));

            foreach (SampleType k in sampleAllTypeList)
            {
                if (Convert.ToInt32(k.STCodeType) == 0)
                    dt.Rows.Add(k.STDesc, k.STDesc);
            }

            cboSampleType.DataSource = dt;
            cboSampleType.DisplayMember = "Nama";
            cboSampleType.ValueMember = "Id";
        }

        private DataTable getComboSampleTypeDataTable(FormationPressureFacade facade, int stType)
        {
            DataTable dt = new DataTable();
            //sampleTypeList = facade.GetAllSampleType(_sessionKey);
            
            dt.Columns.Add("ID", typeof(Guid));
            //dt.Columns.Add("STCodeType", typeof(string));  
            dt.Columns.Add("Value", typeof(string));

            foreach (SampleType k in sampleAllTypeList)
            {
                if (Convert.ToInt32(k.STCodeType) == stType)
                    dt.Rows.Add(k.ID, k.STDesc);
            }

            return dt;
        }

        private void showDataGrid(IList dataList, int stType)
        {
            UnitSetter unitSetter = new UnitSetter(_unitSystem);

            if (stType == 1)
            {
                foreach (SampleHydrocarbon sh in dataList)
                {
                    unitSetter.SetUnits(sh);
                    addHydrocarbonDataToDataSource(sh, false, null);
                }
            }
            else if (stType == 2)
            {
                foreach (SampleGas sh in dataList)
                {
                    unitSetter.SetUnits(sh);
                    addGasDataToDataSource(sh, false, null);
                }
            }
            else if (stType == 3)
            {
                foreach (SampleWaterFiltrateMud_Data sh in dataList)
                {
                    unitSetter.SetUnits(sh);
                    addWaterDataToDataSource(sh, false, null);
                }
            }
            
        }

        //private IList getHydrocarbonData(string sessionKey, SampleTable st)
        //{ 
        //    IList listHidrocarbon = facade.GetAllHydrocarbonBySample(_sessionKey, st);
        //    foreach (SampleHydrocarbon sh in listHidrocarbon)
        //    {
        //        sh.SampleType = (Guid)sh.SampleTypeDropDown.ID;
        //    }

        //    return listHidrocarbon;
        //}

        //private IList getGasData(string sessionKey, SampleTable st)
        //{
        //    IList listGas = facade.GetAllGasBySample(_sessionKey, st);
        //    foreach (SampleGas sh in listGas)
        //    {
        //        sh.SampleType = (Guid)sh.SampleTypeDropDown.ID;
        //    }

        //    return listGas;
        //}

        //private IList getWaterData(string sessionKey, SampleTable st)
        //{
        //    IList listWater = facade.GetAllWaterBySample(_sessionKey, st);
        //    foreach (SampleWaterFiltrateMud_Data sh in listWater)
        //    {
        //        sh.SampleType = (Guid)sh.SampleTypeDropDown.ID;
        //    }

        //    return listWater;
        //}


        //List<SampleTable> sampleTable = new List<SampleTable>();
        //foreach (SampleTable k in sampleTableList)
        //{
        //    SampleTable st = new SampleTable();
        //    st.ID = k.ID;
        //    st.FormationPressureData = _currentPressureSelected;
        //    st.SampleDate = k.SampleDate;
        //    st.SampleType = k.SampleType;
        //    st.SampleNumber = k.SampleNumber;
        //    st.ChamberSize = k.ChamberSize;
        //    st.ChamberNumber = k.ChamberNumber;
        //    st.ChamberPressurePsig = k.ChamberPressurePsig;
        //    st.Comments = k.Comments;

        //    sampleTable.Add(st);

        //    sampleHidrocarbonList = facade.GetAllHydrocarbonBySample(_sessionKey, st);
        //    sampleGasList = facade.GetAllGasBySample(_sessionKey, st);
        //    sampleWaterList = facade.GetAllWaterBySample(_sessionKey, st);
        //}

        //UnitSetter us = new UnitSetter(_unitSystem);

        //SampleTable st = new SampleTable();
        //st.ID = Guid.NewGuid();
        //st.FormationPressureData = _currentPressureSelected;
        //st.SampleDate = DateTime.Now;
        //st.SampleType = null;
        //st.SampleNumber = null;
        //st.ChamberSize = null;
        //st.ChamberNumber = null;
        //st.ChamberPressurePsig = null;
        //st.Comments = null;
        //sampleTableList.Add(st);

        //us.SetUnits(st);

        ////labelKeySample.Text = st.ID.ToString ();
        ////cboSampleType.SelectedIndex = 0;
        ////dateSample.Text = DateTime.Now.ToString("dd-MMM-yyyy");
        ////txtTankSurfPressure.Text = "0.00";
        ////txtSample.Text = "";
        ////txtChamber.Text = "";
        ////txtChamberSize.Text = "0.00";
        ////txtComment.Text = "";

        //cboSampleType.SelectedValue = st.SampleType;
        //dateSample.Text = Convert.ToDateTime(st.SampleDate).ToString("dd-MMM-yyyy");
        //txtTankSurfPressure.Text = st.ChamberPressurePsig.ToString();
        //txtSample.Text = st.SampleNumber;
        //txtChamber.Text = st.ChamberNumber;
        //txtChamberSize.Text = st.ChamberSize.ToString();
        //txtComment.Text = st.Comments;


        //PropertyInfo propInfo1 = typeof(SampleTable).GetProperty("ChamberPressurePsig");
        //QtyPressure valueProp1 = (QtyPressure)propInfo1.GetValue(sampleResult, null);
                
                
        private void getSampleData(FormationPressureFacade facade)
        {
            sampleTableList = facade.GetAllSampleByPressure(_sessionKey, _currentPressureSelected);
            if (sampleTableList.Count > 0)
            {
                UnitSetter us = new UnitSetter(_unitSystem);
                SampleTable sampleResult = sampleTableList[0] as SampleTable;
                us.SetUnits(sampleResult);

                label1.Text = "Tool String:";
                labelKeySample.Text = sampleResult.ID.ToString ();
                if (sampleResult.SampleType == null)
                    cboSampleType.SelectedIndex = 0;
                else
                    cboSampleType.SelectedValue = sampleResult.SampleType;
                dateSample.Text = Convert.ToDateTime(sampleResult.SampleDate).ToString("dd-MMM-yyyy");
                label9.Text = "Tank Surf Pressure (" + sampleResult.ChamberPressurePsig.Unit.ToString() + ") :";  
                txtTankSurfPressure.Text = sampleResult.ChamberPressurePsig.ToString(); 
                txtSample.Text = sampleResult.SampleNumber;
                txtChamber.Text = sampleResult.ChamberNumber;
                label12.Text = "Chamber Size (" + sampleResult.ChamberSize.Unit.ToString() + ") :";
                txtChamberSize.Text = sampleResult.ChamberSize.ToString(); 
                txtComment.Text = sampleResult.Comments;

                sampleHidrocarbonList = facade.GetAllHydrocarbonBySample(_sessionKey, sampleResult);
                if (sampleHidrocarbonList.Count > 0)
                    showDataGrid(sampleHidrocarbonList, 1);

                sampleGasList = facade.GetAllGasBySample(_sessionKey, sampleResult); 
                if (sampleGasList.Count > 0)
                    showDataGrid(sampleGasList, 2);

                sampleWaterList = facade.GetAllWaterBySample(_sessionKey, sampleResult);
                if (sampleWaterList.Count > 0)
                    showDataGrid(sampleWaterList, 3);

            }
            else
            {
                newSample();
            }
        }

        private List<SampleType> getSampleTypeList(int sType)
        {
            DataTable dt = getComboSampleTypeDataTable(facade, sType);
            SampleType sampleType;
            List<SampleType> sampleTypeList = new List<SampleType>();

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    sampleType = new SampleType();
                    sampleType.ID = (Guid)dt.Rows[i]["ID"];
                    sampleType.STCodeType = sType.ToString();
                    sampleType.STDesc = (string)dt.Rows[i]["Value"];
                    sampleTypeList.Add(sampleType);
                }
            }

            return sampleTypeList;
        }



        //DataTable dt = (DataTable)ultraGridHydrocarbon.DataSource;
        //if (dt != null)
        //{
        //    dt.Rows.Clear();
        //}

        ////sampleHidrocarbonList.Clear();
        ////ultraGridHydrocarbon.DataSource = sampleHidrocarbonList;
        //ultraGridHydrocarbon.Refresh();

        //if (sampleHidrocarbonList.Count > 0)
        //{
        //    SampleHydrocarbon sh = new SampleHydrocarbon();
        //    sh.SampleTable = st;
        //    sh.SampleTypeDropDown = getMasterSampleTypeList(1)[0];
        //    //sh.SampleType = (Guid)getMasterSampleTypeList(1)[0].ID;
        //    sh.SampleNo = null;
        //    sh.Volume = null;
        //    sh.PP = null;
        //    sh.API = null;
        //    sh.GOR = 0;
        //    sh.Colour = null;
        //    sh.Fluor = null;
        //    sh.CGR = 0;
        //    sh.Comments = null;
        //    sampleHidrocarbonList.Add(sh);
        //    showDataGrid(sampleHidrocarbonList, 1);
        //}
        //else
        //{
        //    //sampleHidrocarbonList = null;
        //    IList data = (IList)ultraGridHydrocarbon.DataSource;
        //    data.Clear();
        //    ultraGridHydrocarbon.DataSource = data;
        //    ultraGridHydrocarbon.Refresh();
        //}



        //sampleGasList.Clear();
        //ultraGridGas.DataSource = sampleGasList;
        //ultraGridGas.Refresh();

        //if (sampleGasList.Count > 0)
        //{
        //    SampleGas sg = new SampleGas();
        //    sg.SampleTable = st;
        //    sg.SampleTypeDropDown = getMasterSampleTypeList(2)[0];
        //    //sg.SampleType = (Guid)getMasterSampleTypeList(2)[0].ID;
        //    sg.SampleNo = null;
        //    sg.Volume = null;
        //    sg.Density = null;
        //    sg.C1 = null;
        //    sg.C2 = null;
        //    sg.C3 = null;
        //    sg.iC4 = null;
        //    sg.nC4 = null;
        //    sg.iC5 = null;
        //    sg.nC5 = null;
        //    sg.C6 = null;
        //    sg.CO2 = null;
        //    sg.H2S = null;
        //    sg.Comments = null;
        //    sampleGasList.Add(sg);
        //    showDataGrid(sampleGasList, 2);
        //}
        //else
        //{
        //    IList data = (IList)ultraGridGas.DataSource;
        //    data.Clear();
        //    ultraGridGas.DataSource = data;
        //    ultraGridGas.Refresh();
        //}


        //sampleWaterList.Clear();
        //ultraGridWater.DataSource = sampleWaterList;
        //ultraGridWater.Refresh();

        //if (sampleWaterList.Count > 0)
        //{
        //    SampleWaterFiltrateMud_Data sw = new SampleWaterFiltrateMud_Data();
        //    sw.SampleTable = st;
        //    sw.SampleTypeDropDown = getMasterSampleTypeList(2)[0];
        //    //sw.SampleType = (Guid)getMasterSampleTypeList(2)[0].ID;
        //    sw.SampleNo = null;
        //    sw.Volume = null;
        //    sw.Density = null;
        //    sw.Colour = null;
        //    sw.Fluor = null;
        //    sw.NO3 = null;
        //    sw.PH = 0;
        //    sw.CL = null;
        //    sw.K = null;
        //    sw.RW = null;
        //    sw.RWTemp = null;
        //    sw.Comments = null;
        //    sampleWaterList.Add(sw);
        //    showDataGrid(sampleWaterList, 3);
        //}
        //else
        //{
        //    IList data = (IList)ultraGridWater.DataSource;
        //    data.Clear();
        //    ultraGridWater.DataSource = data;
        //    ultraGridWater.Refresh();
        //}

        private void newSample()
        {
            SampleTable st = new SampleTable();
            st.ID = Guid.NewGuid();
            st.FormationPressureData = _currentPressureSelected;
            st.SampleDate = DateTime.Now;
            st.SampleType = null;
            st.SampleNumber = null;
            st.ChamberSize = null;
            st.ChamberNumber = null;
            st.ChamberPressurePsig = null;
            st.Comments = null;
            sampleTableList.Add(st);

            facade.Save(_sessionKey, st);

            loadSampleTableForm(st);
        }

       
        private void CreateToolbarManager()
        {
            toolbarManager = new UltraToolbarsManager();
            toolbarManager.RuntimeCustomizationOptions = RuntimeCustomizationOptions.None;
        }

        private void CreateContextMenu()
        {
            _flagDeleteGrid = string.Empty;
            popupMenuGrid = new PopupMenuTool("popupMenuGrid");
            popupMenuGrid.SharedProps.Caption = "Grid Menu";
            buttonDelete = new ButtonTool("buttonDelete");
            buttonDelete.SharedProps.Caption = "Delete Row";

            toolbarManager.Tools.Add(popupMenuGrid);
            toolbarManager.Tools.Add(buttonDelete);

            popupMenuGrid.Tools.Add(buttonDelete);

            buttonDelete.ToolClick += new ToolClickEventHandler(buttonDelete_ToolClick);
        }


        void buttonDelete_ToolClick(object sender, ToolClickEventArgs e)
        {
            if (selectedRow == null)
                return;

            if (selectedRow != null)
            {
                int index = selectedRow.Index- 1;
                if (_flagDeleteGrid == Hydrocarbon)
                {
                    SampleHydrocarbon sh = (SampleHydrocarbon)sampleHidrocarbonList[index];
                    facade.Delete(_sessionKey, sh);

                    UltraDataRow dataRow = selectedRow.ListObject as UltraDataRow;
                    hydrocarbonDataSource.Rows.Remove(dataRow);
                }
                else if (_flagDeleteGrid == Hydrocarbon)
                {
                    SampleGas sh = (SampleGas)sampleGasList[index];
                    facade.Delete(_sessionKey, sh);

                    UltraDataRow dataRow = selectedRow.ListObject as UltraDataRow;
                    gasDataSource.Rows.Remove(dataRow);
                }
                else if (_flagDeleteGrid == Water)
                {
                    SampleWaterFiltrateMud_Data sh = (SampleWaterFiltrateMud_Data)sampleWaterList[index];
                    facade.Delete(_sessionKey, sh);

                    UltraDataRow dataRow = selectedRow.ListObject as UltraDataRow;
                    waterDataSource.Rows.Remove(dataRow);
                }
            }

            selectedRow = null;
        }

        


        

        private PressureSample(FormationPressureData currentPressureSelected)
        {
            InitializeComponent();

            CreateToolbarManager();
            CreateContextMenu();

            ultraGridHydrocarbon.MouseDown += new MouseEventHandler(ultraGridHydrocarbon_MouseDown);
            ultraGridGas.MouseDown += new MouseEventHandler(ultraGridGas_MouseDown);
            ultraGridWater.MouseDown += new MouseEventHandler(ultraGridWater_MouseDown);

            _currentPressureSelected = currentPressureSelected;
            readOnly = false;

            if (currentPressureSelected.RunType == "LWD")
            {
                lblToolstring.Text = currentPressureSelected.LWDRun.ToolStringDesc.ToString();
                lblSuite.Text = "";
                lblRun.Text = currentPressureSelected.LWDRun.RunNo.ToString(); 
            }
            else
            {
                lblToolstring.Text = currentPressureSelected.WirelineRun.ToolString.ToString();
                lblSuite.Text = currentPressureSelected.WirelineRun.WirelineSuite.Suite.ToString();
                lblRun.Text = currentPressureSelected.WirelineRun.RunNumber.ToString(); 
            }

            label4.Text = "Sample Depth (" + currentPressureSelected.PretestMD.Unit.ToString() + ") ";
            lblSampleDepth.Text = Convert.ToString ( currentPressureSelected.PretestMD);
            label5.Text = "Temperature (" + currentPressureSelected.GaugeTemperature.Unit.ToString() + ") ";
            lblTemperature.Text = Convert.ToString (currentPressureSelected.GaugeTemperature);
            label6.Text = "Shut In Pressure (" + currentPressureSelected.FsipPsia.Unit.ToString() + ") ";
            lblSuteinPressure.Text = Convert.ToString (currentPressureSelected.FsipPsia);



            groupBox2.Controls.Add(ultraGridHydrocarbon);
            ultraGridHydrocarbon.Location = new Point(10, 20);
            ultraGridHydrocarbon.Size = new Size(groupBox2.Width - 20 , groupBox2.Height - 30);
            ultraGridHydrocarbon.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted;
            ultraGridHydrocarbon.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted;
            ultraGridHydrocarbon.DisplayLayout.Override.CellAppearance.BorderColor = label4.BackColor;

            groupBox3.Controls.Add(ultraGridGas);
            ultraGridGas.Location = new Point(10, 20);
            ultraGridGas.Size = new Size(groupBox3.Width - 20, groupBox3.Height - 30);
            ultraGridGas.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted;
            ultraGridGas.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted;
            ultraGridGas.DisplayLayout.Override.CellAppearance.BorderColor = label4.BackColor;

            groupBox4.Controls.Add(ultraGridWater);
            ultraGridWater.Location = new Point(10, 20);
            ultraGridWater.Size = new Size(groupBox4.Width - 20, groupBox4.Height - 30);
            ultraGridWater.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted;
            ultraGridWater.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted;
            ultraGridWater.DisplayLayout.Override.CellAppearance.BorderColor = label4.BackColor;


            hydrocarbonDataSource = buildDataSourceWithSchema(Hydrocarbon);
            buildUltraGridFromDatasource(hydrocarbonDataSource, Hydrocarbon);

            gasDataSource = buildDataSourceWithSchema(Gas);
            buildUltraGridFromDatasource(gasDataSource, Gas);

            waterDataSource = buildDataSourceWithSchema(Water);
            buildUltraGridFromDatasource(waterDataSource, Water);

            registerEventHandler();

            

            if (!DesignMode)
            {
                //initializing = true;
                facade = new FormationPressureFacade();
                
                sampleAllTypeList = facade.GetAllSampleType(_sessionKey);
                
                setReadOnly();
                addUnitRow(ultraGridHydrocarbon , hydrocarbonDataSource, getHydrocarbonDataProperties()); //-> need access, should be called after view created
                setUnitSystem(_unitSystem, hydrocarbonDataSource, ultraGridHydrocarbon, getHydrocarbonDataProperties(), Hydrocarbon);

                addUnitRow(ultraGridGas, gasDataSource, getGasDataProperties()); //-> need access, should be called after view created
                setUnitSystem(_unitSystem, gasDataSource, ultraGridGas, getGasDataProperties(), Gas);

                addUnitRow(ultraGridWater, waterDataSource, getWaterDataProperties()); //-> need access, should be called after view created
                setUnitSystem(_unitSystem, waterDataSource, ultraGridWater, getWaterDataProperties(), Water);

                formatColumns();
                //formatAddNewRow(ultraGridHydrocarbon, "Click here to add a new Hydrocarbon..." );
                //formatAddNewRow(ultraGridGas, "Click here to add a new Gas...");
                //formatAddNewRow(ultraGridWater, "Click here to add a new Water/Filtrate/Mud Data...");

                getComboSampleTypeHeader(facade);
                getSampleData(facade);

                //initializing = false;
            }
        }

        void ultraGridHydrocarbon_MouseDown(object sender, MouseEventArgs e)
        {
            _flagDeleteGrid = Hydrocarbon;
            if (e.Button != MouseButtons.Right)
                return;

            UIElement element = ultraGridHydrocarbon.DisplayLayout.UIElement.ElementFromPoint(e.Location);
            UltraGridRow row = element.GetContext(typeof(UltraGridRow)) as UltraGridRow;

            if (row == null)
                return;

            selectedRow = row;

            row.Activate();
            row.Selected = true;

            Point screenPoint = ultraGridHydrocarbon.PointToScreen(e.Location);
            toolbarManager.ShowPopup("popupMenuGrid", ultraGridHydrocarbon, screenPoint);
        }

        void ultraGridGas_MouseDown(object sender, MouseEventArgs e)
        {
            _flagDeleteGrid = Gas;
            if (e.Button != MouseButtons.Right)
                return;

            UIElement element = ultraGridGas.DisplayLayout.UIElement.ElementFromPoint(e.Location);
            UltraGridRow row = element.GetContext(typeof(UltraGridRow)) as UltraGridRow;

            if (row == null)
                return;

            selectedRow = row;

            row.Activate();
            row.Selected = true;

            Point screenPoint = ultraGridGas.PointToScreen(e.Location);
            toolbarManager.ShowPopup("popupMenuGrid", ultraGridGas, screenPoint);
        }

        void ultraGridWater_MouseDown(object sender, MouseEventArgs e)
        {
            _flagDeleteGrid = Water;
            if (e.Button != MouseButtons.Right)
                return;

            UIElement element = ultraGridWater.DisplayLayout.UIElement.ElementFromPoint(e.Location);
            UltraGridRow row = element.GetContext(typeof(UltraGridRow)) as UltraGridRow;

            if (row == null)
                return;

            selectedRow = row;

            row.Activate();
            row.Selected = true;

            Point screenPoint = ultraGridWater.PointToScreen(e.Location);
            toolbarManager.ShowPopup("popupMenuGrid", ultraGridWater, screenPoint);
        }

        
        private void setUnitSystem(UnitSystem newUnitSystem, UltraDataSource dataSource, UltraGrid ultraGrid, PropertyInfo[] getDataProperties, string pOption)
        {
            if (_unitSystem == newUnitSystem)
            {
                return;
            }

            _unitSystem = newUnitSystem;

            // the unit is in the unit row now..
            // updateUnitOnColumnHeaderCaption();
            UnitSetter us = new UnitSetter(newUnitSystem);
            foreach (UltraDataRow datarow in dataSource.Rows)
            {
                if (datarow.Index < 1)
                    continue;

                // set the unit for the formationPressureData
                us.SetUnits(datarow.Tag);
            }

            UltraGridRow gridUnitRow = getUnitRow(ultraGrid);

            // refresh the grid
            foreach (PropertyInfo pInfo in getDataProperties)
            {
                UltraDataRow dataUnitRow = dataSource.Rows[0];
                if (isQuantityType(pInfo.PropertyType) && ultraGrid.DisplayLayout.Bands[0].Columns.Exists(pInfo.Name))
                {
                    UnitPreference up = UnitSetter.GetUnitPreference(pInfo);//UnitFactory.CreateUnitPreference(GetSessionKey(), pInfo);
                    Unit currentUnit = up.GetUnit(_unitSystem);
                    dataUnitRow.SetCellValue(pInfo.Name, currentUnit.UnitName, true);
                    refreshQuantityColumn(pInfo.Name, pOption, dataSource);

                    // assign the new unit to the cell's tag property
                    gridUnitRow.Cells[pInfo.Name].Tag = currentUnit;
                }
            }
        }

        private void refreshQuantityColumn(string colKey, string pOption, UltraDataSource dataSource)
        {
            if (pOption == Hydrocarbon)
            {
                if (isQuantityColumn(colKey, Hydrocarbon))
                {
                    PropertyInfo pInfo = typeof(SampleHydrocarbon).GetProperty(colKey);
                    foreach (UltraDataRow row in dataSource.Rows)
                    {
                        if (row.Index < 1)
                            continue;

                        SampleHydrocarbon fpd = row.Tag as SampleHydrocarbon;

                        row[pInfo.Name] = pInfo.GetValue(fpd, null).ToString();
                    }

                }
            }

            else if (pOption == Gas)
            {
                if (isQuantityColumn(colKey, Gas))
                {
                    PropertyInfo pInfo = typeof(SampleGas).GetProperty(colKey);
                    foreach (UltraDataRow row in dataSource.Rows)
                    {
                        if (row.Index < 1)
                            continue;

                        SampleGas fpd = row.Tag as SampleGas;

                        row[pInfo.Name] = pInfo.GetValue(fpd, null).ToString();
                    }

                }
            }

            else if (pOption == Water)
            {
                if (isQuantityColumn(colKey, Water))
                {
                    PropertyInfo pInfo = typeof(SampleWaterFiltrateMud_Data).GetProperty(colKey);
                    foreach (UltraDataRow row in dataSource.Rows)
                    {
                        if (row.Index < 1)
                            continue;

                        SampleWaterFiltrateMud_Data fpd = row.Tag as SampleWaterFiltrateMud_Data;

                        row[pInfo.Name] = pInfo.GetValue(fpd, null).ToString();
                    }

                }
            }

            
        }

        private void addUnitRow(UltraGrid ultraGrid, UltraDataSource dataSource, PropertyInfo[] getDataProperties)
        {
            //ultraGridHydrocarbon.AfterCellUpdate -= ultraGridHydrocarbon_AfterCellUpdate;

            //insert an empty row to position 0
            //NOTE: the first row is always unit row, so never convert this to formation pressure data
            //formationPressureDataColBindingSource.Insert(0, new FormationPressureData());
            dataSource.Rows.Insert(0);

            UltraGridRow unitRow = ultraGrid.Rows[0];
            unitRow.Appearance.BackColor = Color.Yellow;
            foreach (PropertyInfo pi in getDataProperties)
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
                        Unit currentUnit = up.GetUnit(_unitSystem);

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

            //ultraGridHydrocarbon.AfterCellUpdate += ultraGridHydrocarbon_AfterCellUpdate;
        }

        private void setReadOnly()
        {
            ultraGridHydrocarbon.DisplayLayout.Bands[0].Override.AllowUpdate = readOnly ? DefaultableBoolean.False : DefaultableBoolean.True;
            ultraGridGas.DisplayLayout.Bands[0].Override.AllowUpdate = readOnly ? DefaultableBoolean.False : DefaultableBoolean.True;
            ultraGridWater.DisplayLayout.Bands[0].Override.AllowUpdate = readOnly ? DefaultableBoolean.False : DefaultableBoolean.True;

        }

        private static string[] propertyHydrocarbonOrder =
        {
            "SampleType",
            "SampleNo",
            "Volume",
            "PP",
            "API",
            "GOR",
            "Colour",
            "Fluor",
            "CGR",
            "Comments"
        };

        private static string[] propertyGasOrder =
        {
            "SampleType",
            "SampleNo",
            "Volume",
            "Density",
            "C1",
            "C2",
            "C3",
            "iC4",
            "nC4",
            "iC5",
            "nC5",
            "C6",
            "CO2",
            "H2S",
            "Comments"
        };

        private static string[] propertyWaterOrder =
        {
            "SampleType",
            "SampleNo",
            "Volume",
            "Density",
            "Colour",
            "Fluor",
            "NO3",
            "PH",
            "CL",
            "K",
            "Tracer",
            "RW",
            "RWTemp",
            "Comments"
        };


        private static bool isQuantityType(Type type)
        {
            return typeof(QtyBase).IsAssignableFrom(type);
        }


        private void settingComboSampleTypeGrid(UltraGrid ultraGrid, UltraDropDown udSampleType, string pOption)
        {
            DataTable dt = new DataTable();
            int sampleCodeType = 0;
            if (pOption == Hydrocarbon)
                sampleCodeType = 1;
            else if (pOption == Gas)
                sampleCodeType = 2;
            else if (pOption == Water)
                sampleCodeType = 3;

            dt = getComboSampleTypeDataTable(facade, sampleCodeType);
            udSampleType.DataSource = dt; // stHydrocarbonResults;
            udSampleType.ValueMember = "ID";
            udSampleType.DisplayMember = "Value";
            udSampleType.DisplayLayout.Bands[0].Columns["ID"].Hidden = true;
            //udSampleType.DisplayLayout.Bands[0].Columns["STCodeType"].Hidden = false;
            udSampleType.DisplayLayout.Bands[0].Columns["Value"].Hidden = false;


            //ultraGrid.DisplayLayout.Bands[0].Columns["SampleTypeId"].ValueList = udSampleType;

            DefaultEditorOwnerSettings stResultsEditorSettings = new DefaultEditorOwnerSettings();
            stResultsEditorSettings.ValueList = udSampleType;
            EmbeddableEditorBase sampleTypeEditor = new EditorWithCombo(new DefaultEditorOwner(stResultsEditorSettings));
            ultraGrid.DisplayLayout.Bands[0].Columns["SampleType"].Editor = sampleTypeEditor;
            ultraGrid.DisplayLayout.Bands[0].Columns["SampleType"].Width = 50;
            ultraGrid.DisplayLayout.Bands[0].Columns["SampleType"].Style = Infragistics.Win.UltraWinGrid.ColumnStyle.DropDownList;
            ultraGrid.DisplayLayout.Bands[0].Columns["SampleType"].Width = 100;
            ultraGrid.DisplayLayout.Override.WrapHeaderText = DefaultableBoolean.True;

        }

        private void formatColoumsGrid(UltraGrid ultraGrid, PropertyInfo[] dataProperties)
        {
            foreach (PropertyInfo pi in dataProperties)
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

        }

        private void formatColumns()
        {
            //for (int i = 0; i < readOnlyColumns.Length; i++)
            //{
            //    if (ultraGrid.DisplayLayout.Bands[0].Columns.Exists(readOnlyColumns[i]))
            //    {
            //        ultraGrid.DisplayLayout.Bands[0].Columns[readOnlyColumns[i]].CellActivation = Activation.NoEdit;
            //    }
            //}

            formatColoumsGrid(ultraGridHydrocarbon, getHydrocarbonDataProperties());
            settingComboSampleTypeGrid(ultraGridHydrocarbon, sampleTypeHydrocarbon, Hydrocarbon);
            formatAddNewRow(ultraGridHydrocarbon, "Click here to add a new Hydrocarbon...");

            

            formatColoumsGrid(ultraGridGas, getGasDataProperties());
            settingComboSampleTypeGrid(ultraGridGas, sampleTypeGas, Gas);
            formatAddNewRow(ultraGridGas, "Click here to add a new Gas...");

            formatColoumsGrid(ultraGridWater, getWaterDataProperties());
            settingComboSampleTypeGrid(ultraGridWater, sampleTypeWater, Water);
            formatAddNewRow(ultraGridWater, "Click here to add a new Water/Filtrate/Mud Data...");

        }

        //private string GetSessionKey()
        //{
        //    ISessionKeyProvider provider = Parent as ISessionKeyProvider;

        //    if (provider == null)
        //        throw new RWeb6Exception("SampleGrid's Parent should be ISessionKeyProvider");

        //    return provider.SessionKey;
            
        //}

        //private DataTable crateSampleTypeHydrocarbon()
        //{
        //    DataTable dt = new DataTable();
        //    FormationPressureFacade fpFacade = new FormationPressureFacade();
        //    IList sampleTypeList = fpFacade.GetAllSampleType(GetSessionKey());
                

        //}
        //private DataTable createRunsDataSource()
        //{
        //    DataTable dt = new DataTable();
        //    dt.Columns.Add("Run", typeof(WirelineRun));
        //    dt.Columns.Add("Suite", typeof(WirelineSuite));
        //    dt.Columns.Add("Well", typeof(IWell));
        //    dt.Columns.Add("Project", typeof(IProject));

        //    foreach (WirelineRun run in listRuns)
        //    {
        //        //YFC 20260507 ==
        //        if (run.RunType == "LWD")
        //            dt.Rows.Add(run, null, run.LWDRun.SideTrack.Well, run.LWDRun.SideTrack.Well.Project);
        //        else
        //            dt.Rows.Add(run, run.WirelineSuite, run.WirelineSuite.SideTrack.Well, run.WirelineSuite.SideTrack.Well.Project);
        //    }

        //    return dt;
        //}

        //private void runSelector_BeforeDropDown(object sender, CancelEventArgs e)
        //{
        //    runSelector.SetDataBinding(createRunsDataSource(), "");
        //    runSelector.ValueMember = "Run";
        //    runSelector.DisplayLayout.Bands[0].SortedColumns.Add("Run", false);
        //}

        private void formatAddNewRow(UltraGrid ultraGrid, string caption)
        {
            ultraGrid.DisplayLayout.Override.TemplateAddRowPrompt = caption;
            ultraGrid.DisplayLayout.Override.TemplateAddRowPromptAppearance.ForeColor = Color.Maroon;
            ultraGrid.DisplayLayout.Override.TemplateAddRowPromptAppearance.FontData.Bold = DefaultableBoolean.True;
            ultraGrid.DisplayLayout.Override.AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.FixedAddRowOnBottom;
            

            ultraGrid.Refresh();

            //Controls.Add(runSelector);
            //DefaultEditorOwnerSettings editorSettings = new DefaultEditorOwnerSettings();
            //editorSettings.ValueList = runSelector;

            //EmbeddableEditorBase editor = new EditorWithCombo(new DefaultEditorOwner(editorSettings));
            //ultraGrid.DisplayLayout.Bands[0].Columns["WirelineRun"].Editor = editor;
            //ultraGrid.DisplayLayout.Bands[0].Columns["WirelineRun"].ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.OnCellActivate;
        }

        private void registerEventHandler()
        {
            ////Event handler when FormationPressureData deleted
            hydrocarbonDataSource.RowDeleting += hydrocarbonDataSource_RowDeleting;
            hydrocarbonDataSource.RowDeleted += hydrocarbonDataSource_RowDeleted;

            gasDataSource.RowDeleting += gasDataSource_RowDeleting;
            gasDataSource.RowDeleted += gasDataSource_RowDeleted;

            waterDataSource.RowDeleting += waterDataSource_RowDeleting;
            waterDataSource.RowDeleted += waterDataSource_RowDeleted;

            ////Event handler when new FormationPressureData added
            hydrocarbonDataSource.RowAdded += hydrocarbonDataSource_RowAdded;
            ultraGridHydrocarbon.AfterRowUpdate += ultraGridHydrocarbon_AfterRowUpdate;
            ultraGridHydrocarbon.BeforeCellUpdate += new BeforeCellUpdateEventHandler(ultraGridHydrocarbon_BeforeCellUpdate);

            gasDataSource.RowAdded += gasDataSource_RowAdded;
            ultraGridGas.AfterRowUpdate += ultraGridGas_AfterRowUpdate;
            ultraGridGas.BeforeCellUpdate += new BeforeCellUpdateEventHandler(ultraGridGas_BeforeCellUpdate);

            waterDataSource.RowAdded += waterDataSource_RowAdded;
            ultraGridWater.AfterRowUpdate += ultraGridWater_AfterRowUpdate;
            ultraGridWater.BeforeCellUpdate += new BeforeCellUpdateEventHandler(ultraGridWater_BeforeCellUpdate);

            //runSelector.BeforeDropDown += runSelector_BeforeDropDown;

            ////Event handler when column grouping occurs
            ultraGridHydrocarbon.InitializeGroupByRow += ultraGridHydrocarbon_InitializeGroupByRow;
            ultraGridHydrocarbon.InitializeRowsCollection += ultraGridHydrocarbon_InitializeRowsCollection;

            ultraGridGas.InitializeGroupByRow += ultraGridGas_InitializeGroupByRow;
            ultraGridGas.InitializeRowsCollection += ultraGridGas_InitializeRowsCollection;

            ultraGridWater.InitializeGroupByRow += ultraGridWater_InitializeGroupByRow;
            ultraGridWater.InitializeRowsCollection += ultraGridWater_InitializeRowsCollection;

            //ultraGridGas.AfterCellUpdate += new CellEventHandler(ultraGridGas_AfterCellUpdate);

            ////Event handler for field validation
            //ultraGrid.BeforeExitEditMode += ultraGrid_BeforeExitEditMode;


            Application.Idle += Application_Idle;
        }

        void ultraGridWater_BeforeCellUpdate(object sender, BeforeCellUpdateEventArgs e)
        {
            //the unit row
            if (isUnitRow(e.Cell.Row))
                return;

            try
            {
                // Get property type
                PropertyInfo pi = typeof(SampleWaterFiltrateMud_Data).GetProperty(e.Cell.Column.Key);
                UltraDataRow dataRow = (UltraDataRow)e.Cell.Row.ListObject;
                SampleWaterFiltrateMud_Data pressureData = (SampleWaterFiltrateMud_Data)dataRow.Tag;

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
                    //if (pi.Name != "SampleType")
                    pi.SetValue(pressureData, (e.NewValue is DBNull) ? null : e.NewValue, null);


                }

                //Don't save the cell value, if the pressureData is a new data.
                if (pressureData.ID != Guid.Empty)
                {
                    facade.Save(_sessionKey, pressureData);
                }
            }
            catch (Exception ex)
            {
                //ErrorDialog.ShowErrorDialog(ex, logger);
                ErrorDialog.ShowErrorDialog(ex);
                e.Cancel = true;
            }
        }

        void ultraGridHydrocarbon_BeforeCellUpdate(object sender, BeforeCellUpdateEventArgs e)
        {
            //the unit row
            if (isUnitRow(e.Cell.Row))
                return;

            try
            {
                // Get property type
                PropertyInfo pi = typeof(SampleHydrocarbon).GetProperty(e.Cell.Column.Key);
                UltraDataRow dataRow = (UltraDataRow)e.Cell.Row.ListObject;
                SampleHydrocarbon pressureData = (SampleHydrocarbon)dataRow.Tag;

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
                    //if (pi.Name != "SampleType")
                    pi.SetValue(pressureData, (e.NewValue is DBNull) ? null : e.NewValue, null);
                    
                        
                }

                //Don't save the cell value, if the pressureData is a new data.
                if (pressureData.ID != Guid.Empty)
                {
                    facade.Save(_sessionKey, pressureData);
                }
            }
            catch (Exception ex)
            {
                //ErrorDialog.ShowErrorDialog(ex, logger);
                ErrorDialog.ShowErrorDialog(ex);
                e.Cancel = true;
            }
        }


        void ultraGridGas_BeforeCellUpdate(object sender, BeforeCellUpdateEventArgs e)
        {
            //the unit row
            if (isUnitRow(e.Cell.Row))
                return;

            try
            {
                // Get property type
                PropertyInfo pi = typeof(SampleGas).GetProperty(e.Cell.Column.Key);
                UltraDataRow dataRow = (UltraDataRow)e.Cell.Row.ListObject;
                SampleGas pressureData = (SampleGas)dataRow.Tag;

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
                    //if (pi.Name != "SampleType")
                    pi.SetValue(pressureData, (e.NewValue is DBNull) ? null : e.NewValue, null);
                }

                //Don't save the cell value, if the pressureData is a new data.
                if (pressureData.ID != Guid.Empty)
                {
                    facade.Save(_sessionKey, pressureData);
                }
            }
            catch (Exception ex)
            {
                //ErrorDialog.ShowErrorDialog(ex, logger);
                ErrorDialog.ShowErrorDialog(ex);
                e.Cancel = true;
            }
        }

        //void ultraGridGas_AfterCellUpdate(object sender, CellEventArgs e)
        //{
        //    if (e.Cell.Column.Key == "SampleType")
        //    {
        //        object value = e.Cell.Value;

        //        if (value != null && value != DBNull.Value)
        //        {
        //            Guid id = (Guid)value;

        //            // Ambil object JK berdasarkan ID
        //            SampleType jk = GetSampleType(id);

        //            UltraDataRow row = (UltraDataRow)e.Cell.Row.ListObject;

        //            row["SampleType"] = jk;
        //        }
        //    }
        //}

        //private SampleType GetSampleType(Guid id)
        //{
        //    for (int i = 0; i < sampleTypeList.Count; i++)
        //    {
        //        SampleType st = (SampleType)sampleTypeList[i];
        //        if (st.ID == id)
        //            return st;
        //    }

        //    return null;
        //}
        

        private void Application_Idle(object sender, EventArgs e)
        {
            //loadLayout();
            formatColumns();
            
            //setTitle();

            Application.Idle -= Application_Idle;
        }

        private void hydrocarbonDataSource_RowDeleting(object sender, RowDeletingEventArgs e)
        {
            if (CurrentSampleHydrocarbon != null && CurrentSampleHydrocarbon.ID != Guid.Empty)
            {
                if (MessageBox.Show("Delete Hydrocarbon " + CurrentSampleHydrocarbon.SampleNo + "?", "Delete Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    MessageBox.Show("Delete");
                else
                    e.Cancel = true;
            }
            else
            {
                //Don't delete the unit row
                if (getUnitRow(ultraGridHydrocarbon).ListObject.Equals(e.Row))
                    e.Cancel = true;
            }

        }

        private void gasDataSource_RowDeleting(object sender, RowDeletingEventArgs e)
        {
            if (CurrentSampleGas != null && CurrentSampleGas.ID != Guid.Empty)
            {
                if (MessageBox.Show("Delete Gas " + CurrentSampleGas.SampleNo + "?", "Delete Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    MessageBox.Show("Delete");
                else
                    e.Cancel = true;
            }
            else
            {
                //Don't delete the unit row
                if (getUnitRow(ultraGridGas).ListObject.Equals(e.Row))
                    e.Cancel = true;
            }

        }

        private void waterDataSource_RowDeleting(object sender, RowDeletingEventArgs e)
        {
            if (CurrentSampleWater != null && CurrentSampleWater.ID != Guid.Empty)
            {
                if (MessageBox.Show("Delete Gas " + CurrentSampleWater.SampleNo + "?", "Delete Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    MessageBox.Show("Delete");
                else
                    e.Cancel = true;
            }
            else
            {
                //Don't delete the unit row
                if (getUnitRow(ultraGridWater).ListObject.Equals(e.Row))
                    e.Cancel = true;
            }

        }


        private void hydrocarbonDataSource_RowDeleted(object sender, RowDeletedEventArgs e)
        {
            ultraGridHydrocarbon.Refresh();

            SampleHydrocarbon data = e.Row.Tag as SampleHydrocarbon;

            if (data != null && data.ID != Guid.Empty)
            {
                facade.Delete(_sessionKey, data);
            }

            //setTitle();
        }

        private void gasDataSource_RowDeleted(object sender, RowDeletedEventArgs e)
        {
            ultraGridGas.Refresh();

            SampleGas data = e.Row.Tag as SampleGas;

            if (data != null && data.ID != Guid.Empty)
            {
                facade.Delete(_sessionKey, data);
            }

            //setTitle();
        }

        private void waterDataSource_RowDeleted(object sender, RowDeletedEventArgs e)
        {
            ultraGridWater.Refresh();

            SampleWaterFiltrateMud_Data data = e.Row.Tag as SampleWaterFiltrateMud_Data;

            if (data != null && data.ID != Guid.Empty)
            {
                facade.Delete(_sessionKey, data);
            }

            //setTitle();
        }

        private SampleTable getCurrentSampleTable(Guid key)
        {
            SampleTable result = new SampleTable();
            foreach (SampleTable st in sampleTableList)
            {
                if (st.ID == key)
                {
                    result = st;
                    break;
                }
            }

            return result;
        }

        private void hydrocarbonDataSource_RowAdded(object sender, RowAddedEventArgs e)
        {
            //if (_currentPressureSelected.Count == 0)
            //{
            //    MessageBox.Show("Please select some Runs before adding a new Hydrocarbon !", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    hydrocarbonDataSource.Rows.Remove(e.Row);
            //    return;
            //}

            //DataTable dt = getComboSampleTypeGrid(facade, 1);
            ////Guid sampleTypeId = Guid.Empty;
            ////string sampleTypeName = string.Empty;
            //SampleType sampleType;
            //List<SampleType> sampleTypeList = new List<SampleType>();

            //if (dt.Rows.Count > 0)
            //{
            //    for (int i = 0; i < dt.Rows.Count; i++)
            //    {
            //        sampleType = new SampleType();
            //        sampleType.ID = (Guid)dt.Rows[i]["Id"];
            //        sampleType.STCodeType = "1";
            //        sampleType.STDesc = (string)dt.Rows[i]["Nama"];
            //        sampleTypeList.Add(sampleType); 
            //    }
            //}
                

            SampleHydrocarbon newData = new SampleHydrocarbon();
            newData.ID = Guid.NewGuid();
            UnitSetter us = new UnitSetter(_unitSystem);
            us.SetUnits(newData);
            string keySample = labelKeySample.Text;
            Guid key = new Guid(keySample);
            newData.SampleTable =  getCurrentSampleTable(key);
            newData.SampleTypeDropDown = getSampleTypeList(1)[0];
            newData.SampleType = (Guid)getSampleTypeList(1)[0].ID;
            
            addHydrocarbonDataToDataSource(newData, false, e.Row);
        }

        

        private void gasDataSource_RowAdded(object sender, RowAddedEventArgs e)
        {
            //if (_currentPressureSelected.Count == 0)
            //{
            //    MessageBox.Show("Please select some Runs before adding a new Hydrocarbon !", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    hydrocarbonDataSource.Rows.Remove(e.Row);
            //    return;
            //}

           
            SampleGas newData = new SampleGas();
            UnitSetter us = new UnitSetter(_unitSystem);
            us.SetUnits(newData);
            string keySample = labelKeySample.Text;
            Guid key = new Guid(keySample);
            newData.SampleTable = getCurrentSampleTable(key);
            newData.SampleTypeDropDown = getSampleTypeList(2)[0];
            newData.SampleType = (Guid)getSampleTypeList(2)[0].ID;

            addGasDataToDataSource(newData, false, e.Row);
        }

        private void waterDataSource_RowAdded(object sender, RowAddedEventArgs e)
        {
            //if (_currentPressureSelected.Count == 0)
            //{
            //    MessageBox.Show("Please select some Runs before adding a new Hydrocarbon !", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    hydrocarbonDataSource.Rows.Remove(e.Row);
            //    return;
            //}

            SampleWaterFiltrateMud_Data newData = new SampleWaterFiltrateMud_Data();
            UnitSetter us = new UnitSetter(_unitSystem);
            us.SetUnits(newData);
            string keySample = labelKeySample.Text;
            Guid key = new Guid(keySample);
            newData.SampleTable = getCurrentSampleTable(key);
            newData.SampleTypeDropDown = getSampleTypeList(3)[0];
            newData.SampleType = (Guid)getSampleTypeList(3)[0].ID;

            addWaterDataToDataSource(newData, false, e.Row);
        }

        private void ultraGridHydrocarbon_AfterRowUpdate(object sender, RowEventArgs e)
        {
            //Save new data to the database
            if (CurrentSampleHydrocarbon != null && CurrentSampleHydrocarbon.ID == Guid.Empty)
            {
                facade.Save(_sessionKey, CurrentSampleHydrocarbon);
                e.Row.Activate();

                //OnFormationPressureDataUpdated();
                //setTitle();
            }
        }

        private void ultraGridGas_AfterRowUpdate(object sender, RowEventArgs e)
        {
            //Save new data to the database
            if (CurrentSampleGas != null && CurrentSampleGas.ID == Guid.Empty)
            {
                facade.Save(_sessionKey, CurrentSampleGas);
                e.Row.Activate();

                //OnFormationPressureDataUpdated();
                //setTitle();
            }
        }

        private void ultraGridWater_AfterRowUpdate(object sender, RowEventArgs e)
        {
            //Save new data to the database
            if (CurrentSampleWater != null && CurrentSampleWater.ID == Guid.Empty)
            {
                facade.Save(_sessionKey, CurrentSampleWater);
                e.Row.Activate();

                //OnFormationPressureDataUpdated();
                //setTitle();
            }
        }

        private static void ultraGridHydrocarbon_InitializeGroupByRow(object sender, InitializeGroupByRowEventArgs e)
        {
            if (!(e.Row.Rows[0].IsGroupByRow) && isUnitRow(e.Row.Rows[0]))
            {
                e.Row.Hidden = true;
            }
        }

        private static void ultraGridGas_InitializeGroupByRow(object sender, InitializeGroupByRowEventArgs e)
        {
            if (!(e.Row.Rows[0].IsGroupByRow) && isUnitRow(e.Row.Rows[0]))
            {
                e.Row.Hidden = true;
            }
        }

        private static void ultraGridWater_InitializeGroupByRow(object sender, InitializeGroupByRowEventArgs e)
        {
            if (!(e.Row.Rows[0].IsGroupByRow) && isUnitRow(e.Row.Rows[0]))
            {
                e.Row.Hidden = true;
            }
        }

        private void ultraGridHydrocarbon_InitializeRowsCollection(object sender, Infragistics.Win.UltraWinGrid.InitializeRowsCollectionEventArgs e)
        {
            //After the rows ungrouped, the FixedRows collection in ultragrid will be empty. re-add the unit row
            //to ultragrid FixedRows collection so the the unit row will always on top of the grid
            if (!isGridInGroupByMode(ultraGridHydrocarbon ) && ultraGridHydrocarbon.Rows.FixedRows.Count == 0)
            {
                ultraGridHydrocarbon.Rows.FixedRows.Add(getUnitRow(ultraGridHydrocarbon ));
            }
        }

        private void ultraGridGas_InitializeRowsCollection(object sender, Infragistics.Win.UltraWinGrid.InitializeRowsCollectionEventArgs e)
        {
            //After the rows ungrouped, the FixedRows collection in ultragrid will be empty. re-add the unit row
            //to ultragrid FixedRows collection so the the unit row will always on top of the grid
            if (!isGridInGroupByMode(ultraGridGas) && ultraGridGas.Rows.FixedRows.Count == 0)
            {
                ultraGridGas.Rows.FixedRows.Add(getUnitRow(ultraGridGas));
            }
        }

        private void ultraGridWater_InitializeRowsCollection(object sender, Infragistics.Win.UltraWinGrid.InitializeRowsCollectionEventArgs e)
        {
            //After the rows ungrouped, the FixedRows collection in ultragrid will be empty. re-add the unit row
            //to ultragrid FixedRows collection so the the unit row will always on top of the grid
            if (!isGridInGroupByMode(ultraGridWater) && ultraGridWater.Rows.FixedRows.Count == 0)
            {
                ultraGridWater.Rows.FixedRows.Add(getUnitRow(ultraGridWater));
            }
        }


        private void addHydrocarbonDataToDataSource(SampleHydrocarbon hydrocarbonData, bool raiseAddEvent, UltraDataRow dataRow)
        {
            UltraDataRow newRow = dataRow ?? hydrocarbonDataSource.Rows.Add(raiseAddEvent);

            bool saveAllowed = facade.HasSavePermission(_sessionKey, hydrocarbonData);

            //string field = string.Empty;
            try
            {
                foreach (PropertyInfo pInfo in getHydrocarbonDataProperties())
                {
                    //field = pInfo.Name;
                    if (ultraGridHydrocarbon.DisplayLayout.Bands[0].Columns.Exists(pInfo.Name))
                    {
                        if (isQuantityType(pInfo.PropertyType))
                        {
                            // convert to string
                            QtyBase quantity = (QtyBase)pInfo.GetValue(hydrocarbonData, null);
                            if (quantity != null)
                            {
                                quantity.Unit = getPropertyUnitFromColumn(ultraGridHydrocarbon, pInfo.Name, Hydrocarbon);
                                newRow[pInfo.Name] = quantity.ToString();
                            }
                            else
                                newRow[pInfo.Name] = null;
                        }
                        else
                        {
                            newRow[pInfo.Name] = pInfo.GetValue(hydrocarbonData, null);
                            //if (pInfo.Name == "SampleType")
                            //{
                            //    PropertyInfo prop = typeof(SampleHydrocarbon).GetProperty(pInfo.Name);
                            //    newRow[pInfo.Name] = prop.GetValue(hydrocarbonData, null);
                            //}
                            //else
                            //    newRow[pInfo.Name] = pInfo.GetValue(hydrocarbonData, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(field);
                ErrorDialog.ShowErrorDialog(ex);
            }

            newRow.Tag = hydrocarbonData;
        }

        private void addGasDataToDataSource(SampleGas gasData, bool raiseAddEvent, UltraDataRow dataRow)
        {
            UltraDataRow newRow = dataRow ?? gasDataSource.Rows.Add(raiseAddEvent);

            bool saveAllowed = facade.HasSavePermission(_sessionKey, gasData);
            
            //string field = string.Empty;
            try
            {
                foreach (PropertyInfo pInfo in getGasDataProperties())
                {
                    //field = pInfo.Name;
                    if (ultraGridGas.DisplayLayout.Bands[0].Columns.Exists(pInfo.Name))
                    {
                        if (isQuantityType(pInfo.PropertyType))
                        {
                            // convert to string
                            QtyBase quantity = (QtyBase)pInfo.GetValue(gasData, null);
                            if (quantity != null)
                            {
                                quantity.Unit = getPropertyUnitFromColumn(ultraGridGas, pInfo.Name, Gas);
                                newRow[pInfo.Name] = quantity.ToString();
                            }
                            else
                                newRow[pInfo.Name] = null;
                            
                        }
                        else
                        {
                            newRow[pInfo.Name] = pInfo.GetValue(gasData, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(field);
                ErrorDialog.ShowErrorDialog(ex);
            }

            newRow.Tag = gasData;
        }

        private void addWaterDataToDataSource(SampleWaterFiltrateMud_Data waterData, bool raiseAddEvent, UltraDataRow dataRow)
        {
            UltraDataRow newRow = dataRow ?? waterDataSource.Rows.Add(raiseAddEvent);

            //string field = string.Empty;
            try
            {
                foreach (PropertyInfo pInfo in getWaterDataProperties())
                {
                    //field = pInfo.Name;
                    if (ultraGridWater.DisplayLayout.Bands[0].Columns.Exists(pInfo.Name))
                    {
                        if (isQuantityType(pInfo.PropertyType))
                        {
                            // convert to string
                            QtyBase quantity = (QtyBase)pInfo.GetValue(waterData, null);
                            if (quantity != null)
                            {
                                quantity.Unit = getPropertyUnitFromColumn(ultraGridWater, pInfo.Name, Water);
                                newRow[pInfo.Name] = quantity.ToString();
                            }
                            else
                                newRow[pInfo.Name] = null;
                        }
                        else
                        {
                            newRow[pInfo.Name] = pInfo.GetValue(waterData, null);

                            //if (pInfo.Name == "SampleType")
                            //{
                            //    PropertyInfo prop = typeof(SampleWaterFiltrateMud_Data).GetProperty(pInfo.Name);
                            //    newRow[pInfo.Name] = prop.GetValue(waterData, null);
                            //}
                                
                            //else
                            //    newRow[pInfo.Name] = pInfo.GetValue(waterData, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(field);
                ErrorDialog.ShowErrorDialog(ex);
            }

            newRow.Tag = waterData;
        }

        private Unit getPropertyUnitFromColumn(UltraGrid ultraGrid, string colKey, string pOption)
        {
            if (isQuantityColumn(colKey, pOption))
            {
                UltraGridCell unitCell = !isGridInGroupByMode(ultraGrid) ? ultraGrid.Rows[0].Cells[colKey] : getUnitRow(ultraGrid).Cells[colKey];
                return unitCell.Tag as Unit;
            }

            return null;
        }

        private static bool isQuantityColumn(string colKey, string pOption)
        {
            if (pOption == Hydrocarbon)
            {
                PropertyInfo pInfo = typeof(SampleHydrocarbon).GetProperty(colKey);

                return (pInfo != null && isQuantityType(pInfo.PropertyType));
            }

            else if (pOption == Gas)
            {
                PropertyInfo pInfo = typeof(SampleGas).GetProperty(colKey);

                return (pInfo != null && isQuantityType(pInfo.PropertyType));
            }

            else if (pOption == Water)
            {
                PropertyInfo pInfo = typeof(SampleWaterFiltrateMud_Data).GetProperty(colKey);

                return (pInfo != null && isQuantityType(pInfo.PropertyType));
            }

            return false;
        }

        private UltraGridRow getUnitRow(UltraGrid ultraGrid)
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

        private static bool isUnitRow(UltraGridRow gridRow)
        {
            UltraDataRow unitRow = gridRow.ListObject as UltraDataRow;

            if (unitRow == null)
            {
                return false;
            }

            return unitRow.Index == UNIT_ROW_INDEX;
        }

        private bool isGridInGroupByMode(UltraGrid ultraGrid)
        {
            return ultraGrid.Rows.Count > 0 && ultraGrid.Rows[0].IsGroupByRow;
        }

        private static UltraDataSource buildDataSourceWithSchema(string pOption)
        {
            UltraDataSource ds = new UltraDataSource();

            PropertyInfo[] prop = null;
            if (pOption == Hydrocarbon)
            {
                prop = getHydrocarbonDataProperties();
                Array.Sort(prop, delegate(PropertyInfo x, PropertyInfo y)
                {
                    return GetOrder(propertyHydrocarbonOrder, x.Name).CompareTo(GetOrder(propertyHydrocarbonOrder, y.Name));
                });
            }
            else if (pOption == Gas)
            {
                prop = getGasDataProperties();
                Array.Sort(prop, delegate(PropertyInfo x, PropertyInfo y)
                {
                    return GetOrder(propertyGasOrder, x.Name).CompareTo(GetOrder(propertyGasOrder, y.Name));
                });
            }

            else if (pOption == Water)
            {
                prop = getWaterDataProperties();
                Array.Sort(prop, delegate(PropertyInfo x, PropertyInfo y)
                {
                    return GetOrder(propertyWaterOrder, x.Name).CompareTo(GetOrder(propertyWaterOrder, y.Name));
                });
            }
            
            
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

        private static PropertyInfo[] getHydrocarbonDataProperties()
        {
            if (hydrocarbonDataProperties == null)
            {
                BindingFlags propertyFilterFlags = BindingFlags.DeclaredOnly | BindingFlags.Public | BindingFlags.Instance;
                hydrocarbonDataProperties = typeof(SampleHydrocarbon).GetProperties(propertyFilterFlags);
            }
            return hydrocarbonDataProperties;
        }

        private static PropertyInfo[] getGasDataProperties()
        {
            if (gasDataProperties == null)
            {
                BindingFlags propertyFilterFlags = BindingFlags.DeclaredOnly | BindingFlags.Public | BindingFlags.Instance;
                gasDataProperties = typeof(SampleGas).GetProperties(propertyFilterFlags);
            }
            return gasDataProperties;
        }

        private static PropertyInfo[] getWaterDataProperties()
        {
            if (waterDataProperties == null)
            {
                BindingFlags propertyFilterFlags = BindingFlags.DeclaredOnly | BindingFlags.Public | BindingFlags.Instance;
                waterDataProperties = typeof(SampleWaterFiltrateMud_Data).GetProperties(propertyFilterFlags);
            }
            return waterDataProperties;
        }

        private void showGridByCol(UltraGridColumn pCol, string pOption)
        {
            PropertyInfo pInfo = null;
            if (pOption == Hydrocarbon)
                 pInfo = getHydrocarbonDataPropertyInfoFromKey (pCol.Key);
            else if (pOption == Gas)
                pInfo = getGasDataPropertyInfoFromKey (pCol.Key);
            else if (pOption == Water)
                pInfo = getWaterDataPropertyInfoFromKey(pCol.Key);
                
            string displayName = FormUtility.GetDisplayName(pInfo);
            if (displayName != null)
                pCol.Header.Caption = displayName;
        }

        private void buildUltraGridFromDatasource(UltraDataSource dataSource, string pOption)
        {
            if (pOption == Hydrocarbon)
            {
                // bind the grid to the datasource
                ultraGridHydrocarbon.DataSource = dataSource;

                int countRow = 0;
                foreach (UltraGridColumn col in ultraGridHydrocarbon.DisplayLayout.Bands[0].Columns)
                {
                    showGridByCol(col, pOption);

                    countRow += 1;
                }
            }
            else if (pOption == Gas)
            {
                // bind the grid to the datasource
                ultraGridGas.DataSource = dataSource;

                int countRow = 0;
                foreach (UltraGridColumn col in ultraGridGas.DisplayLayout.Bands[0].Columns)
                {
                    showGridByCol(col, pOption);

                    countRow += 1;
                }
            }
            else if (pOption == Water)
            {
                // bind the grid to the datasource
                ultraGridWater.DataSource = dataSource;

                int countRow = 0;
                foreach (UltraGridColumn col in ultraGridWater.DisplayLayout.Bands[0].Columns)
                {
                    showGridByCol(col, pOption);

                    countRow += 1;
                }
            }
            
        }

        private static PropertyInfo getHydrocarbonDataPropertyInfoFromKey(string propertyName)
        {
            return typeof(SampleHydrocarbon).GetProperty(propertyName);
        }

        private static PropertyInfo getGasDataPropertyInfoFromKey(string propertyName)
        {
            return typeof(SampleGas).GetProperty(propertyName);
        }

        private static PropertyInfo getWaterDataPropertyInfoFromKey(string propertyName)
        {
            return typeof(SampleWaterFiltrateMud_Data).GetProperty(propertyName);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private QtyVolume getVolume(SampleTable st, string propertyName, double value)
        {
            PropertyInfo propInfo = typeof(SampleTable).GetProperty(propertyName);
            QtyVolume valueProp = (QtyVolume)propInfo.GetValue(st, null);
            valueProp.Value = value;
            return valueProp;
        }

        private QtyPressure getPressure(SampleTable st, string propertyName, double value)
        {
            PropertyInfo propInfo = typeof(SampleTable).GetProperty(propertyName);
            QtyPressure valueProp = (QtyPressure)propInfo.GetValue(st, null);
            valueProp.Value = value;
            return valueProp;
        }

        private void saveHeader()
        {
            string keySample = labelKeySample.Text;
            Guid key = new Guid(keySample);
            SampleTable st = getCurrentSampleTable(key);
            st.SampleDate = Convert.ToDateTime(dateSample.Text);
            st.SampleType = cboSampleType.SelectedValue.ToString();
            st.SampleNumber = txtSample.Text;
            if (txtChamberSize.Text != "")
                st.ChamberSize = getVolume(st, "ChamberSize", Convert.ToDouble(txtChamberSize.Text));

            st.ChamberNumber = txtChamber.Text;
            if (txtTankSurfPressure.Text != "")
                st.ChamberPressurePsig = getPressure(st, "ChamberPressurePsig", Convert.ToDouble(txtTankSurfPressure.Text));

            st.Comments = txtComment.Text;

            facade.Save(_sessionKey, st);
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            saveHeader();
            this.Close();
   
        }

        private void btnAddSample_Click(object sender, EventArgs e)
        {
            newSample();
        }

        public SampleTable GetNext(IList data, SampleTable current)
        {
            int index = data.IndexOf(current);

            if (index >= 0 && index < data.Count - 1)
                return (SampleTable)  data[index + 1];

            return null;
        }

        public SampleTable GetPrevious(IList data, SampleTable current)
        {
            int index = data.IndexOf(current);

            if (index > 0)
                return (SampleTable) data[index - 1];

            return null;
        }

        private void clearGrid(UltraDataSource uds)
        {
            if (uds.Rows.Count > 0)
            {
                uds.Rows.Clear();
            }
        }

        private void clearAllGrid(UltraGrid ug, string pOption)
        {
            UltraDataSource data = ug.DataSource as UltraDataSource;
            clearGrid(data);
            ug.Refresh();

            if (pOption == Hydrocarbon)
            {
                addUnitRow(ug, data, getHydrocarbonDataProperties()); //-> need access, should be called after view created
                setUnitSystem(_unitSystem, data, ug, getHydrocarbonDataProperties(), pOption);
            }
            else if (pOption == Gas)
            {
                addUnitRow(ug, data, getGasDataProperties()); //-> need access, should be called after view created
                setUnitSystem(_unitSystem, data, ug, getGasDataProperties(), pOption);
            }
            else if (pOption == Water)
            {
                addUnitRow(ug, data, getWaterDataProperties()); //-> need access, should be called after view created
                setUnitSystem(_unitSystem, data, ug, getWaterDataProperties(), pOption);
            }
            
        }

        //UltraDataSource dataHydrocarbon = ultraGridHydrocarbon.DataSource as UltraDataSource;
        //clearGrid(dataHydrocarbon);
        //ultraGridHydrocarbon.Refresh();

        //addUnitRow(ultraGridHydrocarbon, dataHydrocarbon, getHydrocarbonDataProperties()); //-> need access, should be called after view created
        //setUnitSystem(_unitSystem, dataHydrocarbon, ultraGridHydrocarbon, getHydrocarbonDataProperties(), Hydrocarbon);


        //UltraDataSource dataGas = ultraGridGas.DataSource as UltraDataSource;
        //clearGrid(dataGas);
        //ultraGridGas.Refresh();

        //addUnitRow(ultraGridGas, dataGas, getGasDataProperties()); //-> need access, should be called after view created
        //setUnitSystem(_unitSystem, dataGas, ultraGridGas, getGasDataProperties(), Gas);

        //UltraDataSource dataWater = ultraGridWater.DataSource as UltraDataSource;
        //clearGrid(dataWater);
        //ultraGridWater.Refresh();

        //addUnitRow(ultraGridWater, dataWater, getWaterDataProperties()); //-> need access, should be called after view created
        //setUnitSystem(_unitSystem, dataWater, ultraGridWater, getWaterDataProperties(), Water);

        private void loadSampleTableForm(SampleTable st)
        {
            if (st != null)
            {
                UnitSetter us = new UnitSetter(_unitSystem);
                us.SetUnits(st);

                labelKeySample.Text = st.ID.ToString();
                if (st.SampleType != null)
                    cboSampleType.SelectedValue = st.SampleType;
                else
                    cboSampleType.SelectedIndex = 0;

                dateSample.Text = Convert.ToDateTime(st.SampleDate).ToString("dd-MMM-yyyy");
                txtTankSurfPressure.Text = st.ChamberPressurePsig.ToString();
                txtSample.Text = st.SampleNumber;
                txtChamber.Text = st.ChamberNumber;
                txtChamberSize.Text = st.ChamberSize.ToString();
                txtComment.Text = st.Comments;

                clearAllGrid(ultraGridHydrocarbon, Hydrocarbon);

                sampleHidrocarbonList = facade.GetAllHydrocarbonBySample(_sessionKey, st);
                if (sampleHidrocarbonList.Count > 0)
                    showDataGrid(sampleHidrocarbonList, 1);

                clearAllGrid(ultraGridGas, Gas);


                sampleGasList = facade.GetAllGasBySample(_sessionKey, st);
                if (sampleGasList.Count > 0)
                    showDataGrid(sampleGasList, 2);

                clearAllGrid(ultraGridWater, Water);


                sampleWaterList = facade.GetAllWaterBySample(_sessionKey, st);
                if (sampleWaterList.Count > 0)
                    showDataGrid(sampleWaterList, 3);
            }
            
        }

        private void btnBegin_Click(object sender, EventArgs e)
        {
            saveHeader();

            SampleTable data = (SampleTable)sampleTableList[0];
            loadSampleTableForm(data);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            saveHeader();

            string keySample = labelKeySample.Text;
            Guid key = new Guid (keySample);
            SampleTable st = getCurrentSampleTable(key);

            SampleTable data = GetNext(sampleTableList, st);
            loadSampleTableForm(data);

        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            saveHeader();

            string keySample = labelKeySample.Text;
            Guid key = new Guid(keySample);
            SampleTable st = getCurrentSampleTable(key);

            SampleTable data = GetPrevious(sampleTableList, st);
            loadSampleTableForm(data);
        }

        private void btnEnd_Click(object sender, EventArgs e)
        {
            saveHeader();

            SampleTable data = (SampleTable)sampleTableList[sampleTableList.Count - 1];
            loadSampleTableForm(data);
        }

        private void btnDeleteSample_Click(object sender, EventArgs e)
        {
            string keySample = labelKeySample.Text;
            Guid key = new Guid(keySample);
            SampleTable st = getCurrentSampleTable(key);

            sampleHidrocarbonList = facade.GetAllHydrocarbonBySample(_sessionKey, st);
            foreach (SampleHydrocarbon sh in sampleHidrocarbonList)
            {
                facade.Delete(_sessionKey, sh);
            }
            
            sampleGasList = facade.GetAllGasBySample(_sessionKey, st);
            foreach (SampleGas sg in sampleGasList)
            {
                facade.Delete(_sessionKey, sg);
            }

            sampleWaterList = facade.GetAllWaterBySample(_sessionKey, st);
            foreach (SampleWaterFiltrateMud_Data sw in sampleWaterList)
            {
                facade.Delete(_sessionKey, sw);
            }

            sampleTableList.Remove(st); 
            facade.Delete(_sessionKey, st);

            if (sampleTableList.Count > 0)
            {
                SampleTable data = (SampleTable)sampleTableList[0];
                loadSampleTableForm(data);
            }
            //else
            //    newSample();


            MessageBox.Show(string.Format("Sample # "+ txtSample.Text +" Deleted."), "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        





    }
}