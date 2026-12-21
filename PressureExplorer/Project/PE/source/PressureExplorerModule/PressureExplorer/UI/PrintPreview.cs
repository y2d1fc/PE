using System;
using System.Collections;
using System.Data;
using System.Drawing;
using System.IO;
using RWeb.Infrastructure.Interface;
using RWeb.PressureExplorer.Views;
using RWeb6.BO.Wireline;
using RWeb6.BO.FormationPressure;
using System.Reflection;
using RWeb6.FW.Units;
using Microsoft.Reporting.WinForms;
using RWeb6.UI.Windows.Base;
using RWeb6.BO.WellData;
using RWeb6.BO.Contractors;
using System.Runtime.InteropServices;
using System.Drawing.Imaging;
using RWeb.Infrastructure.PressureExplorerLayout;

namespace RWeb6.UI.Windows.PressureExplorer
{
    public partial class PrintPreview : FormBase
    {

        public const double HEIGHT_TO_WIDTH_RATIO = 0.64;

        #region Variables

        private readonly DataSet dsPrintPreview;
        private readonly DataTable runTable;
        private readonly DataTable runUnitTable;
        private readonly DataTable wellTable;
        private readonly DataTable wellUnitTable;
        private readonly DataTable mudTable;
        private readonly DataTable mudUnitTable;
        private readonly DataTable contractorTable;
        private readonly DataTable wirelineRunTable;
        private readonly DataTable wirelineToolTable;
        private readonly DataTable wirelineToolUnitTable;
        private readonly DataTable wirelineSuiteTable;
        private readonly DataTable wirelineSuiteUnitTable;
        private readonly DataTable dtImageTable;

        private UnitSystem unitSystem = UnitSystem.METRIC;  // default
        private readonly IList wirelineRunIDs = new ArrayList();
        private Metafile metafile;

        private double leftPadding = 0.0;

        #endregion

        #region Constructor

        public PrintPreview()
        {
            InitializeComponent();
            if (!DesignMode)
            {
                dsPrintPreview = new DataSet();
                runTable = new DataTable();
                runUnitTable = new DataTable();
                wellTable = new DataTable();
                wellUnitTable = new DataTable();
                mudTable = new DataTable();
                mudUnitTable = new DataTable();
                contractorTable = new DataTable();
                wirelineRunTable = new DataTable();
                wirelineToolTable = new DataTable();
                wirelineToolUnitTable = new DataTable();
                wirelineSuiteTable = new DataTable();
                wirelineSuiteUnitTable = new DataTable();
                dtImageTable = new DataTable("ImageTable");

                buildDataTable();
                fillDataSet();
            }
        }

        #endregion

        #region Accessors

        public UnitSystem UnitSystem
        {
            set { unitSystem = value; }
        }

        #endregion

        #region Form event handlers

        private void PrintPreview_Load(object sender, EventArgs e)
        {
            loadData();

            reportViewer1.LocalReport.ExecuteReportInCurrentAppDomain(AppDomain.CurrentDomain.Evidence);
            reportViewer1.LocalReport.AddTrustedCodeModuleInCurrentAppDomain("System.Drawing, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a");
            reportViewer1.LocalReport.AddTrustedCodeModuleInCurrentAppDomain("System.Windows.Forms, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089");
            
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("PrintPreviewDataSet_runTable", runTable));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("PrintPreviewDataSet_wellTable", wellTable));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("PrintPreviewDataSet_mudTable", mudTable));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("PrintPreviewDataSet_contractorTable", contractorTable));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("PrintPreviewDataSet_wirelineRunTable", wirelineRunTable));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("PrintPreviewDataSet_wirelineToolTable", wirelineToolTable));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("PrintPreviewDataSet_wirelineSuiteTable", wirelineSuiteTable));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("PrintPreviewDataSet_runUnitTable", runUnitTable));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("PrintPreviewDataSet_wellUnitTable", wellUnitTable));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("PrintPreviewDataSet_mudUnitTable", mudUnitTable));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("PrintPreviewDataSet_wirelineToolUnitTable", wirelineToolUnitTable));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("PrintPreviewDataSet_wirelineSuiteUnitTable", wirelineSuiteUnitTable));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("dsImage", dtImageTable));
            setReportParameters();
            reportViewer1.LocalReport.Refresh();
            reportViewer1.RefreshReport();
        }

        #endregion

        #region Public methods
        
        public void SetActivePressureChartView(PressureChartView pressureChartView)
        {
          bool wasAlreadyFullScreen = true;

            if (!LayoutModuleController.Instance.FullScreen)
            {
              LayoutModuleController.Instance.FullScreen = true;
              pressureChartView.Invalidate();
              pressureChartView.Refresh();
              wasAlreadyFullScreen = false;
            }

            metafile = ControlPrinter.CreateMetafileImage(pressureChartView);

            if (!wasAlreadyFullScreen)
            {
              LayoutModuleController.Instance.FullScreen = false;
            }
          
            DataColumn imgCol = new DataColumn("logoImage", typeof(byte[]));
            dtImageTable.Columns.Add(imgCol);
            DataColumn imgColX = new DataColumn("LeftPadding", typeof(string));
            dtImageTable.Columns.Add(imgColX);

            DataRow dRow = dtImageTable.NewRow();
            dRow[0] = GetChartImage();
            dtImageTable.Rows.Add(dRow);
            dsPrintPreview.Tables.Add(dtImageTable);

          //we will try to put some padding to centre the image, we no longer stretch the image

            const double REPORT_IMAGE_WIDTH_IN_INCH = 10.1;
            const double REPORT_IMAGE_HEIGHT_IN_INCH = 6.5;

            double imageHeightToWidthRatio = Convert.ToDouble(metafile.Height) / Convert.ToDouble(metafile.Width);

            if (imageHeightToWidthRatio > HEIGHT_TO_WIDTH_RATIO)
            {
              //need to add padding to centre the image

              leftPadding = (REPORT_IMAGE_WIDTH_IN_INCH - (REPORT_IMAGE_HEIGHT_IN_INCH / imageHeightToWidthRatio)) / 2;
            }
            else
            {
              leftPadding = 0;
            }

            //ALWAYS shove it into second column or we will get an error!
            dtImageTable.Rows[0]["LeftPadding"] = leftPadding.ToString() + "in";
        }

      public void DrawWarpedPicture(
   Graphics surface,  // the surface to draw on
   Image img,         // the image to draw
   PointF sourceAxle, // pivot point passing through image.
   PointF destAxle,   // pivot point's position on destination surface
   double degrees,    // degrees through which the image is rotated   clockwise
   double scale,      // size multiplier
   SizeF skew         // the slanting effect size, applies BEFORE
                      //scaling or rotation
   )
{
   // give this array temporary coords that will be 
   //  overwritten in the loop below
 
   // the skewing is done here orthogonally, before 
   // any trigonometry is applied
   PointF[] temp = new PointF[3] { new
   PointF(skew.Width, -skew.Height),
   new PointF((img.Width - 1) + skew.Width, skew.Height),
   new PointF(-skew.Width,(img.Height - 1) - skew.Height) };
   double ang, dist;
   double radians = degrees * (Math.PI / 180);
 
   // convert the images corner points into scaled, rotated, skewed and   translated points
   for (int i = 0; i < 3; i++)
   {
      // measure the angle to the image's corner and then add the      rotation value to it
      ang = GetBearingRadians(sourceAxle, temp[i], out dist) + radians;
      dist *= scale; // scale
      temp[i] = new PointF((Single)((Math.Cos(ang) * dist) + destAxle.X),
      (Single)((Math.Sin(ang) * dist) + destAxle.Y));
   }
   surface.DrawImage(img, temp);
}
 
private double GetBearingRadians(PointF reference, PointF target, out
   double distance)
{
   double dx = target.X - reference.X;
   double dy = target.Y - reference.Y;
   double result = Math.Atan2(dy, dx);
   distance = Math.Sqrt((dx * dx) + (dy * dy));
   if (result < 0)
   result += (Math.PI * 2); // add the negative number to 360 degrees
 
   // to correct the atan2 value
   return result;
}

        private byte[] GetChartImage() 
        {
            Bitmap bmp = new Bitmap(GetPrintPreview());
            MemoryStream ms = new MemoryStream();
            bmp.Save(ms, ImageFormat.Bmp);
            ms.Position = 0;

            byte[] byteArray = new byte[ms.Length];
            ms.Read(byteArray, 0, Convert.ToInt32(ms.Length));
            ms.Close();
            return byteArray;
        }
        private Image GetPrintPreview()
        {
            Graphics.EnumerateMetafileProc enumerateDelegate = EnumerateMetafile;

            double scalingFactor = 2; //We will scale the original two times to give us better quality.

            Bitmap printPreview = new Bitmap(Convert.ToInt32(metafile.Width * scalingFactor), Convert.ToInt32(metafile.Height * scalingFactor), PixelFormat.Format32bppArgb);
            using (Graphics graphics = Graphics.FromImage(printPreview))
            {
                graphics.Clear(Color.White);
                //graphics.EnumerateMetafile(metafile, new Point(0, 0), enumerateDelegate);
                DrawWarpedPicture(graphics, metafile, new PointF(0.0F, 0.0F), new PointF(0.0F, 0.0F), 0, scalingFactor, new Size(0, 0));
            }

            printPreview.SetResolution(metafile.HorizontalResolution, metafile.VerticalResolution);
            return printPreview;
        }
        private bool EnumerateMetafile(EmfPlusRecordType recordType, int flags, int dataSize, IntPtr data, PlayRecordCallback callbackData)
        {
            byte[] dataArray = null;
            if (data != IntPtr.Zero)
            {
                dataArray = new byte[dataSize];
                Marshal.Copy(data, dataArray, 0, dataSize);
            }

            metafile.PlayRecord(recordType, flags, dataSize, dataArray);

            return true;
        }
        public void AddWirelineRun(Guid WirelineRunID)
        {
            if (!wirelineRunIDs.Contains(WirelineRunID))
            {
                wirelineRunIDs.Add(WirelineRunID);
            }
        }

        public void RemoveAllWirelineRuns()
        {
            wirelineRunIDs.Clear();
        }

        #endregion

        #region Private methods

        private void setReportParameters()
        {
            if (dsPrintPreview.Tables["runTable"].Rows.Count > 0)
            {
                ReportParameter wellName = new ReportParameter("prmWellName", dsPrintPreview.Tables["runTable"].Rows[0]["Well"].ToString());
                reportViewer1.LocalReport.SetParameters(new ReportParameter[] { wellName });
            }
        }

        private void createDataTableColumns(DataTable dataTable, string tableName, Type type)
        {
            dataTable.TableName = tableName;
            dataTable.Columns.Clear();
            foreach (PropertyInfo pi in type.GetProperties())
            {
                if (FormUtility.IsPropertyBrowsable(pi))
                {
                    dataTable.Columns.Add(pi.Name);
                }
            }
        }

        private void buildDataTable()
        {
            // runTable & runUnitTable            
            createDataTableColumns(runTable, "runTable", typeof(FormationPressureData));
            createDataTableColumns(runUnitTable, "runUnitTable", typeof(FormationPressureData));
            runTable.Columns.Add("Well_ContractOperator");
            runTable.Columns.Add("Well_Field");
            runTable.Columns.Add("Well_LicenseNumber");
            runTable.Columns.Add("Well_Latitude");
            runTable.Columns.Add("Well_Longitude");
            runTable.Columns.Add("Well_Easting");
            runTable.Columns.Add("Well_Northing");
            runTable.Columns.Add("Well_PrimaryObjective");
            runTable.Columns.Add("Well_RigKBAboveDatum");
            runTable.Columns.Add("Well_RigKBAboveDatumUnit");
            runTable.Columns.Add("Well_WaterDepth");
            runTable.Columns.Add("Well_WaterDepthUnit");
            runTable.Columns.Add("Well_Location");
            runTable.Columns.Add("Well_Country");
            runTable.Columns.Add("Well_State");
            runTable.Columns.Add("Mud_MudName");
            runTable.Columns.Add("Mud_MudWeight");
            runTable.Columns.Add("Mud_MudWeightUnit");
            runTable.Columns.Add("Mud_MudCheckedDate");
            runTable.Columns.Add("Suite_BitSize");
            runTable.Columns.Add("Suite_BitSizeUnit");
            runTable.Columns.Add("Suite_LoggersDepth");
            runTable.Columns.Add("Suite_LoggersDepthUnit");
            runTable.Columns.Add("Contractor_ContractorName");
            runTable.Columns.Add("Run_RunDate");
            runTable.Columns.Add("Run_DateTimeOnBottom");
            runTable.Columns.Add("Run_IsForHorner");
            runTable.Columns.Add("Run_LogFromDepth");
            runTable.Columns.Add("Run_LogFromDepthUnit");
            runTable.Columns.Add("Run_LogToDepth");
            runTable.Columns.Add("Run_LogToDepthUnit");
            runTable.Columns.Add("Run_MaxBHT");
            runTable.Columns.Add("Run_MaxBHTUnit");
            runTable.Columns.Add("Run_MaxBHTDepth");
            runTable.Columns.Add("Run_MaxBHTDepthUnit");
            runTable.Columns.Add("Run_ToolString");
            runTable.Columns.Add("Tool_ToolType");
            runTable.Columns.Add("Tool_ProbeType");
            runTable.Columns.Add("Tool_ProbeDiameter");
            runTable.Columns.Add("Tool_ProbeDiameterUnit");
            runTable.Columns.Add("Tool_QuartzGaugeType");
            runTable.Columns.Add("Tool_ToolConfiguration");
            runTable.Columns.Add("Suite_Engineers");
            runTable.Columns.Add("Suite_Witnesses");

            // wellTable & wellUnitTable
            createDataTableColumns(wellTable, "wellTable", typeof(Well));
            createDataTableColumns(wellUnitTable, "wellUnitTable", typeof(Well));
            wellTable.Columns.Add("Latitude");
            wellTable.Columns.Add("Longitude");
            wellUnitTable.Columns.Add("Latitude");
            wellUnitTable.Columns.Add("Longitude");

            // mudTable & mudUnitTable
            createDataTableColumns(mudTable, "mudTable", typeof(WirelineMud));
            createDataTableColumns(mudUnitTable, "mudUnitTable", typeof(WirelineMud));

            // contractorTable
            createDataTableColumns(contractorTable, "contractorTable", typeof(Contractor));

            // wirelineRunTable
            createDataTableColumns(wirelineRunTable, "wirelineRunTable", typeof(WirelineRun));
            wirelineRunTable.Columns.Add("LogFromDepthUnit");
            wirelineRunTable.Columns.Add("LogToDepthUnit");
            wirelineRunTable.Columns.Add("MaxBHTUnit");
            wirelineRunTable.Columns.Add("MaxBHTDepthUnit");

            // wirelineToolTable
            createDataTableColumns(wirelineToolTable, "wirelineToolTable", typeof(WirelineTool));
            createDataTableColumns(wirelineToolUnitTable, "wirelineToolUnitTable", typeof(WirelineTool));

            // wirelineSuiteTable & unit table
            createDataTableColumns(wirelineSuiteTable, "wirelineSuiteTable", typeof(WirelineSuite));
            createDataTableColumns(wirelineSuiteUnitTable, "wirelineSuiteUnitTable", typeof(WirelineSuite));
        }

        private void fillDataSet()
        {
            dsPrintPreview.Tables.Clear();
            dsPrintPreview.Tables.Add(runTable);
            dsPrintPreview.Tables.Add(wellTable);
            dsPrintPreview.Tables.Add(mudTable);
            dsPrintPreview.Tables.Add(contractorTable);
            dsPrintPreview.Tables.Add(wirelineRunTable);
            dsPrintPreview.Tables.Add(wirelineToolTable);
            dsPrintPreview.Tables.Add(wirelineSuiteTable);
            dsPrintPreview.Tables.Add(runUnitTable);
            dsPrintPreview.Tables.Add(wellUnitTable);
            dsPrintPreview.Tables.Add(mudUnitTable);
            dsPrintPreview.Tables.Add(wirelineToolUnitTable);
            dsPrintPreview.Tables.Add(wirelineSuiteUnitTable);
            dsPrintPreview.DataSetName = "PrintPreviewDataSet";
        }

        private void loadData()
        {
            clearPreviousData();

            if (wirelineRunIDs.Count == 0)
            {
                return;
            }

            UnitSetter us = new UnitSetter(unitSystem);

            WirelineFacade facade = new WirelineFacade();

            foreach (Guid wirelineRunID in wirelineRunIDs)
            {
                WirelineRun wr = facade.GetWirelineRunByID(SessionKey, wirelineRunID);
                us.SetUnits(wr);

                foreach (FormationPressureData fpd in new FormationPressureFacade().GetFormationPressureDataByWirelineRun(SessionKey, wr))
                {
                    Well wellData = (Well)fpd.WirelineRun.WirelineSuite.SideTrack.Well;

                    us.SetUnits(fpd);
                    us.SetUnits(fpd.WirelineRun);
                    us.SetUnits(wellData);

                    if (fpd.WirelineRun.WirelineMud != null)
                        us.SetUnits(fpd.WirelineRun.WirelineMud);

                    if (fpd.WirelineRun.WirelineSuite != null)
                        us.SetUnits(fpd.WirelineRun.WirelineSuite);

                    if (fpd.WirelineRun.WirelineTool.Count > 0)
                        us.SetUnits(fpd.WirelineRun.GetWirelineTool);

                    DataRow dr = runTable.NewRow();
                    DataRow udr = runUnitTable.NewRow();

                    setNewRowCellValue(dr, udr, fpd);

                    // additional data for grouping needs
                    dr["Well_ContractOperator"] = wellData.ContractOperator;
                    dr["Well_Field"] = wellData.Field;
                    dr["Well_LicenseNumber"] = wellData.LicenceNumber;

                    try
                    {
                        dr["Well_Latitude"] = wellData.GeoLocation.Latitude;
                    }
                    catch
                    {
                        dr["Well_Latitude"] = string.Empty;
                    }

                    try
                    {
                        dr["Well_Longitude"] = wellData.GeoLocation.Longitude;
                    }
                    catch
                    {
                        dr["Well_Longitude"] = string.Empty;
                    }

                    dr["Well_Easting"] = wellData.Easting.ToString();
                    dr["Well_Northing"] = wellData.Northing.ToString();
                    dr["Well_PrimaryObjective"] = wellData.PrimaryObjective;
                    dr["Well_RigKBAboveDatum"] = wellData.RigKBAboveDatum;
                    dr["Well_RigKBAboveDatumUnit"] = wellData.RigKBAboveDatum.Unit.ToString();
                    dr["Well_WaterDepth"] = wellData.WaterDepth;
                    dr["Well_WaterDepthUnit"] = wellData.WaterDepth.Unit.ToString();
                    dr["Well_Location"] = wellData.Location;
                    dr["Well_Country"] = wellData.Country;
                    dr["Well_State"] = wellData.State;

                    if (fpd.WirelineRun.WirelineMud != null)
                    {
                        dr["Mud_MudName"] = fpd.WirelineRun.WirelineMud.MudName;
                        dr["Mud_MudWeight"] = fpd.WirelineRun.WirelineMud.MudWeight;
                        dr["Mud_MudWeightUnit"] = fpd.WirelineRun.WirelineMud.MudWeight.Unit.ToString();
                        dr["Mud_MudCheckedDate"] = fpd.WirelineRun.WirelineMud.MudCheckedDate;
                    }

                    if (fpd.WirelineRun.WirelineSuite != null)
                    {
                        dr["Suite_BitSize"] = fpd.WirelineRun.WirelineSuite.BitSize;
                        dr["Suite_BitSizeUnit"] = fpd.WirelineRun.WirelineSuite.BitSize.Unit.ToString();
                        dr["Suite_LoggersDepth"] = fpd.WirelineRun.WirelineSuite.LoggersDepth;
                        dr["Suite_LoggersDepthUnit"] = fpd.WirelineRun.WirelineSuite.LoggersDepth.Unit.ToString();
                    }
                    if (fpd.WirelineRun.WirelineSuite.ContractorTypeLink != null)
                    {
                        dr["Contractor_ContractorName"] = fpd.WirelineRun.WirelineSuite.ContractorTypeLink.Contractor.ContractorName;
                    }

                    dr["Run_RunDate"] = fpd.WirelineRun.RunDate;
                    dr["Run_DateTimeOnBottom"] = fpd.WirelineRun.DateTimeOnBottom;
                    dr["Run_IsForHorner"] = fpd.WirelineRun.IsForHorner;
                    dr["Run_LogFromDepth"] = fpd.WirelineRun.LogFromDepth;
                    dr["Run_LogFromDepthUnit"] = fpd.WirelineRun.LogFromDepth.Unit;
                    dr["Run_LogToDepth"] = fpd.WirelineRun.LogToDepth;
                    dr["Run_LogToDepthUnit"] = fpd.WirelineRun.LogToDepth.Unit;
                    dr["Run_MaxBHT"] = fpd.WirelineRun.MaxBHT;
                    dr["Run_MaxBHTUnit"] = fpd.WirelineRun.MaxBHT.Unit;
                    dr["Run_MaxBHTDepth"] = fpd.WirelineRun.MaxBHTDepth;
                    dr["Run_MaxBHTDepthUnit"] = fpd.WirelineRun.MaxBHTDepth.Unit;
                    dr["Run_ToolString"] = fpd.WirelineRun.ToolString;

                    if (fpd.WirelineRun.WirelineTool.Count > 0)
                    {
                        dr["Tool_ToolType"] = fpd.WirelineRun.GetWirelineTool.ToolType;
                        dr["Tool_ProbeType"] = fpd.WirelineRun.GetWirelineTool.ProbeType;
                        dr["Tool_ProbeDiameter"] = fpd.WirelineRun.GetWirelineTool.ProbeDiameter;
                        dr["Tool_ProbeDiameterUnit"] = fpd.WirelineRun.GetWirelineTool.ProbeDiameter.Unit.ToString();
                        dr["Tool_QuartzGaugeType"] = fpd.WirelineRun.GetWirelineTool.QuartzGaugeType;
                        dr["Tool_ToolConfiguration"] = fpd.WirelineRun.GetWirelineTool.ToolConfiguration;
                    }

                    dr["Suite_Engineers"] = fpd.WirelineRun.WirelineSuite.Engineers;
                    dr["Suite_Witnesses"] = fpd.WirelineRun.WirelineSuite.Witnesses;

                    runTable.Rows.Add(dr);
                    runUnitTable.Rows.Add(udr);

                    DataRow wdr = wellTable.NewRow();
                    DataRow wudr = wellUnitTable.NewRow();

                    setNewRowCellValue(wdr, wudr, wellData);

                    if (wellData.GeoLocation != null)
                    {
                        wdr["Latitude"] = wellData.GeoLocation.Latitude;
                        wdr["Longitude"] = wellData.GeoLocation.Longitude;

                        wudr["Latitude"] = wellData.GeoLocation.Latitude.Unit;
                        wudr["Longitude"] = wellData.GeoLocation.Longitude.Unit;
                    }

                    wellTable.Rows.Add(wdr);
                    wellUnitTable.Rows.Add(wudr);

                    // mudTable & mudUnitTable
                    if (fpd.WirelineRun.WirelineMud != null)
                    {
                        DataRow mdr = mudTable.NewRow();
                        DataRow mudr = mudUnitTable.NewRow();

                        setNewRowCellValue(mdr, mudr, fpd.WirelineRun.WirelineMud);

                        mudTable.Rows.Add(mdr);
                        mudUnitTable.Rows.Add(mudr);
                    }

                    // contractorTable
                    if (fpd.WirelineRun.WirelineSuite.ContractorTypeLink != null)
                    {
                        DataRow cdr = contractorTable.NewRow();
                        setNewRowCellValue(cdr, null, fpd.WirelineRun.WirelineSuite.ContractorTypeLink.Contractor);
                        contractorTable.Rows.Add(cdr);
                    }

                    // wirelineRunTable
                    DataRow wrdr = wirelineRunTable.NewRow();

                    foreach (PropertyInfo pInfo in typeof(WirelineRun).GetProperties())
                    {
                        if (!FormUtility.IsPropertyBrowsable(pInfo))
                            continue;

                        if (pInfo.Name == "GetWirelineTool")
                            wrdr[pInfo.Name] = fpd.WirelineRun.WirelineTool.Count > 0 ? fpd.WirelineRun.GetWirelineTool.ToString() : string.Empty;
                        else
                            wrdr[pInfo.Name] = pInfo.GetValue(fpd.WirelineRun, null);
                    }

                    wrdr["LogFromDepthUnit"] = fpd.WirelineRun.LogFromDepth.Unit;
                    wrdr["LogToDepthUnit"] = fpd.WirelineRun.LogToDepth.Unit;
                    wrdr["MaxBHTUnit"] = fpd.WirelineRun.MaxBHT.Unit;
                    wrdr["MaxBHTDepthUnit"] = fpd.WirelineRun.MaxBHTDepth.Unit;
                    wirelineRunTable.Rows.Add(wrdr);

                    // wirelineToolTable & wirelineToolUnitTable
                    if (fpd.WirelineRun.WirelineTool.Count > 0)
                    {
                        DataRow wrtdr = wirelineToolTable.NewRow();
                        DataRow wrtudr = wirelineToolUnitTable.NewRow();

                        setNewRowCellValue(wrtdr, wrtudr, fpd.WirelineRun.GetWirelineTool);

                        wirelineToolTable.Rows.Add(wrtdr);
                        wirelineToolUnitTable.Rows.Add(wrtudr);
                    }

                    // wirelineSuiteTable
                    if (fpd.WirelineRun.WirelineSuite != null)
                    {
                        DataRow wrsdr = wirelineSuiteTable.NewRow();
                        DataRow wrsudr = wirelineSuiteUnitTable.NewRow();

                        setNewRowCellValue(wrsdr, wrsudr, fpd.WirelineRun.WirelineSuite);

                        wirelineSuiteTable.Rows.Add(wrsdr);
                        wirelineSuiteUnitTable.Rows.Add(wrsudr);
                    }
                }
            }
        }

        private void setNewRowCellValue<T>(DataRow valueRow, DataRow unitRow, T data)
        {
            foreach (PropertyInfo pInfo in typeof(T).GetProperties())
            {
                if (!FormUtility.IsPropertyBrowsable(pInfo))
                    continue;

                valueRow[pInfo.Name] = pInfo.GetValue(data, null);

                if (unitRow == null)
                    continue;

                if (typeof(QtyBase).IsAssignableFrom(pInfo.PropertyType))
                {
                    QtyBase qb = (QtyBase)pInfo.GetValue(data, null);
                    unitRow[pInfo.Name] = qb.Unit.ToString();
                }
                else
                {
                    unitRow[pInfo.Name] = string.Empty;
                }
            }
        }

        private void clearPreviousData()
        {
            runTable.Rows.Clear();
            wellTable.Rows.Clear();
            mudTable.Rows.Clear();
            contractorTable.Rows.Clear();
            wirelineRunTable.Rows.Clear();
            wirelineToolTable.Rows.Clear();
            wirelineSuiteTable.Rows.Clear();
            runUnitTable.Rows.Clear();
            wellUnitTable.Rows.Clear();
            mudUnitTable.Rows.Clear();
            wirelineToolUnitTable.Rows.Clear();
            wirelineSuiteUnitTable.Rows.Clear();
        }

        #endregion

        #region Session Key Provider

        private readonly string _sessionKey = Guid.NewGuid().ToString();

        public string SessionKey
        {
            get { return _sessionKey; }
        }

        #endregion
    }
}
