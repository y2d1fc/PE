using System;
using System.Data;
using System.Reflection;
using System.Collections;
using System.IO;
using RWeb6.FW.Persistence;
using RWeb6.FW.Units;
using RWeb6.BO.Wireline;
using RWeb6.BO.FormationPressure;
using RWeb6.BO.WellData;
using log4net;
using RWeb6.BO.Contractors;
using RWeb6.FW.Administration;
using RWeb.WellData.Interface;
using RWeb.Infrastructure.Interface;
using RWeb.Infrastructure.Module.Constants;

namespace RWeb6.BO.Importer
{
    /// <summary>
    /// Represents a generic importer for R-WEB.
    /// </summary>
    public class DataImporter
    {
        #region Cache

        private Hashtable wirelineSuites = new Hashtable();
        private Hashtable wirelineRuns = new Hashtable();
        private Hashtable wells = new Hashtable();
        private Hashtable projects = new Hashtable();
        private IList objects = new ArrayList();

        private Hashtable wirelineRunsForImport = new Hashtable(); //YFC 20260519 == Add For Refresh untuk output wirelinerun

        private Hashtable lwdRuns = new Hashtable(); //YFC 20260305 == Add Form lwdRun

        #endregion

        #region Logger

        private static ILog logger = LogManager.GetLogger(typeof(RWeb6.BO.Importer.DataImporter));

        #endregion

        #region Private fields

        private UnitSystem unitSystem;

        //private IWellClassification defaultWellClasification;
        //private ContractorTypeLink defaultContractorTypeLink;
        //private QtyHeight rigKbAboveDatum;

        private static IList listDataSource;

        #endregion


        #region Variables
        private readonly CommandFactory commandFactory = new CommandFactory();
        #endregion


        #region Accessors

        public UnitSystem UnitSystem
        {
            get { return unitSystem; }
            set { unitSystem = value; }
        }

        public Hashtable UpdatedRuns
        {
            //get { return wirelineRuns; } 
            get { return wirelineRunsForImport; } //YFC 20260519 == Add For Refresh untuk output wirelinerun
        }

        #endregion

        #region Constructor

        public DataImporter(string sessionKey)
        {
            if (listDataSource == null)
            {
                listDataSource = new AdministrationFacade().GetDataSources(sessionKey);
            }
        }

        #endregion

        #region Import data    
        
        ///// <summary>
        ///// Import data for selected project
        ///// </summary>
        ///// <param name="sessionKey"></param>
        ///// <param name="data"></param>
        ///// <param name="project"></param>
        //public void Import(string sessionKey,DataTable data, IProject project, IWellClassification defaultWellClasification,QtyHeight rigKbAboveDatum, ContractorTypeLink defaultContractorTypeLink)
        //{
        //    this.defaultWellClasification = defaultWellClasification;
        //    this.defaultContractorTypeLink = defaultContractorTypeLink;
        //    this.rigKbAboveDatum = rigKbAboveDatum;
            
        //    // Build collection of objects to be imported
        //    //ObjectLoader ol = new ObjectLoader();
        //    //IList objects = new ArrayList();
        //    objects.Clear();            

        //    // check permission is done in for loop
        //    for (int i = 0; i < data.Rows.Count; i++)
        //    {
        //        FormationWirelinePressureData obj = new FormationWirelinePressureData();
        //        WirelineRunForImport wirelineRun = getWirelineRun(data, i, project,sessionKey);
        //        obj.WirelineRun = wirelineRun;
        //        populateFormationPressureData(sessionKey, data, i, obj);
        //        objects.Add(obj);

        //        if (!commandFactory.CanExecute(ActionNames.Save, this, sessionKey, obj))
        //        {
        //            commandFactory.Execute(ActionNames.Save, this, sessionKey, obj);
        //        }
        //        if (!commandFactory.CanExecute(ActionNames.Save, this, sessionKey, wirelineRun))
        //        {
        //            commandFactory.Execute(ActionNames.Save, this, sessionKey, wirelineRun);
        //        }
        //    }

        //    //// Persist collection of objects to DB
        //    CollectionSaver cs = new CollectionSaver();
        //    cs.Save(sessionKey, objects);
        //}

        public void Import(string sessionKey, DataTable data, IProject project, WirelineRunForImport run)
        {
            // Build collection of objects to be imported
            objects.Clear();

            // check permission is done in for loop
            for (int i = 0; i < data.Rows.Count; i++)
            {
                FormationWirelinePressureData obj = new FormationWirelinePressureData();

                obj.WirelineRun = run;
                populateFormationPressureData(sessionKey, data, i, obj);
                objects.Add(obj);

                if (!commandFactory.CanExecute(ActionNames.Save, this, sessionKey, obj))
                {
                    commandFactory.Execute(ActionNames.Save, this, sessionKey, obj);
                }
                if (!commandFactory.CanExecute(ActionNames.Save, this, sessionKey, run))
                {
                    commandFactory.Execute(ActionNames.Save, this, sessionKey, run);
                }
            }

            //// Persist collection of objects to DB
            CollectionSaver cs = new CollectionSaver();
            cs.Save(sessionKey, objects);
        }

        ////YFC 20260304 == Add Method Import for LWD Run
        //public void ImportLWD(string sessionKey, DataTable data, IProject project, IWellClassification defaultWellClasification, QtyHeight rigKbAboveDatum)
        //{
        //    this.defaultWellClasification = defaultWellClasification;
        //    this.rigKbAboveDatum = rigKbAboveDatum;

        //    // Build collection of objects to be imported
        //    //ObjectLoader ol = new ObjectLoader();
        //    //IList objects = new ArrayList();
        //    objects.Clear();

        //    // check permission is done in for loop
        //    for (int i = 0; i < data.Rows.Count; i++)
        //    {
        //        // YFC20260428 == Add Untuk Import For LWD
        //        FormationLWDPressureData obj = new FormationLWDPressureData();
        //        LWDRun lwdRun = getLWDRun(data, i, project, sessionKey);
        //        lwdRun.WellID = lwdRun.SideTrack.Well.ID;
        //        obj.LWDRun = lwdRun;
                
        //        populateLWDFormationPressureData(sessionKey, data, i, obj);
        //        objects.Add(obj);

        //        if (!commandFactory.CanExecute(ActionNames.Save, this, sessionKey, obj))
        //        {
        //            commandFactory.Execute(ActionNames.Save, this, sessionKey, obj);
        //        }
        //        if (!commandFactory.CanExecute(ActionNames.Save, this, sessionKey, lwdRun))
        //        {
        //            commandFactory.Execute(ActionNames.Save, this, sessionKey, lwdRun);
        //        }
        //    }

        //    //// Persist collection of objects to DB
        //    CollectionSaver cs = new CollectionSaver();
        //    cs.Save(sessionKey, objects);
        //}


        public void ImportLWD(string sessionKey, DataTable data, IProject project, LWDRun run)
        {
            // Build collection of objects to be imported
            objects.Clear();

            // check permission is done in for loop
            for (int i = 0; i < data.Rows.Count; i++)
            {
                // YFC20260428 == Add Untuk Import For LWD
                FormationLWDPressureData obj = new FormationLWDPressureData();
                obj.LWDRun = run;

                populateLWDFormationPressureData(sessionKey, data, i, obj);
                objects.Add(obj);

                if (!commandFactory.CanExecute(ActionNames.Save, this, sessionKey, obj))
                {
                    commandFactory.Execute(ActionNames.Save, this, sessionKey, obj);
                }
                if (!commandFactory.CanExecute(ActionNames.Save, this, sessionKey, run))
                {
                    commandFactory.Execute(ActionNames.Save, this, sessionKey, run);
                }
            }

            //// Persist collection of objects to DB
            CollectionSaver cs = new CollectionSaver();
            cs.Save(sessionKey, objects);
        }
        

        /// <summary>
        /// Default well's location.
        /// </summary>
        //private string defaultLocation = null;

        /// <summary>
        /// Default Wireline Suite's date.
        /// </summary>
        //private DateTime? defaultWirelineSuiteDate = null;

        //private bool useRigKB = true;

        //private QtyHeight rigRTAboveDatum = null;

        /// <summary>
        /// Import data for selected project
        /// </summary>
        /// <param name="sessionKey"></param>
        /// <param name="data"></param>
        /// <param name="project"></param>
        //public void Import(string sessionKey, 
        //    DataTable data, 
        //    IProject project, 
        //    string wellName, 
        //    IWellClassification defaultWellClasification, 
        //    QtyHeight rigKbAboveDatum, 
        //    ContractorTypeLink defaultContractorTypeLink,
        //    string location,
        //    DateTime? wirelineSuiteDate
        //    )
        //{
        //    this.defaultWellClasification = defaultWellClasification;
        //    this.defaultContractorTypeLink = defaultContractorTypeLink;
        //    this.rigRTAboveDatum = rigKbAboveDatum;

        //    this.defaultLocation = location;
        //    this.defaultWirelineSuiteDate = wirelineSuiteDate;
        //    this.useRigKB = false;

        //    // Build collection of objects to be imported
        //    //ObjectLoader ol = new ObjectLoader();
        //    //IList objects = new ArrayList();
        //    objects.Clear();

        //    // check permission is done in for loop
        //    for (int i = 0; i < data.Rows.Count; i++)
        //    {
        //        FormationWirelinePressureData obj = new FormationWirelinePressureData();
        //        WirelineRunForImport wirelineRun = getWirelineRun(data, i, project, sessionKey, wellName);
        //        obj.WirelineRun = wirelineRun;
        //        populateFormationPressureData(sessionKey, data, i, obj);
        //        objects.Add(obj);

        //        if (!commandFactory.CanExecute(ActionNames.Save, this, sessionKey, obj))
        //        {
        //            commandFactory.Execute(ActionNames.Save, this, sessionKey, obj);
        //        }
        //        if (!commandFactory.CanExecute(ActionNames.Save, this, sessionKey, wirelineRun))
        //        {
        //            commandFactory.Execute(ActionNames.Save, this, sessionKey, wirelineRun);
        //        }
        //    }

        //    //// Persist collection of objects to DB
        //    CollectionSaver cs = new CollectionSaver();
        //    cs.Save(sessionKey, objects);
        //}

        //public void Import(string sessionKey,DataTable data, IWell well, ContractorTypeLink defaultContractorTypeLink)
        //{
        //    this.defaultContractorTypeLink = defaultContractorTypeLink;

        //    // Build collection of objects to be imported
        //    //ObjectLoader ol = new ObjectLoader();
        //    //IList objects = new ArrayList();
        //    objects.Clear();

        //    for (int i = 0; i < data.Rows.Count; i++)
        //    {
        //        FormationWirelinePressureData obj = new FormationWirelinePressureData();
        //        WirelineRunForImport wirelineRun = getWirelineRun(data, i, well,sessionKey);
        //        obj.WirelineRun = wirelineRun;
        //        populateFormationPressureData(sessionKey, data, i, obj);
        //        objects.Add(obj);

        //        if (!commandFactory.CanExecute(ActionNames.Save, this, sessionKey, obj))
        //        {
        //            commandFactory.Execute(ActionNames.Save, this, sessionKey, obj);
        //        }
        //        if (!commandFactory.CanExecute(ActionNames.Save, this, sessionKey, wirelineRun))
        //        {
        //            commandFactory.Execute(ActionNames.Save, this, sessionKey, wirelineRun);
        //        }
        //    }

        //    // Persist collection of objects to DB
        //    CollectionSaver cs = new CollectionSaver();
        //    cs.Save(sessionKey, objects);
        //}


        //public void ImportLWD(string sessionKey, DataTable data, IWell well)
        //{
        //    // Build collection of objects to be imported
        //    //ObjectLoader ol = new ObjectLoader();
        //    //IList objects = new ArrayList();
        //    objects.Clear();

        //    for (int i = 0; i < data.Rows.Count; i++)
        //    {
        //        // YFC20260428 == Populate for get data LWDRun
        //        FormationLWDPressureData obj = new FormationLWDPressureData();
        //        LWDRun lwdRun = getLWDRun(data, i, well, sessionKey);
        //        obj.LWDRun = lwdRun;
        //        populateLWDFormationPressureData(sessionKey, data, i, obj);
        //        objects.Add(obj);

        //        if (!commandFactory.CanExecute(ActionNames.Save, this, sessionKey, obj))
        //        {
        //            commandFactory.Execute(ActionNames.Save, this, sessionKey, obj);
        //        }
        //        if (!commandFactory.CanExecute(ActionNames.Save, this, sessionKey, lwdRun))
        //        {
        //            commandFactory.Execute(ActionNames.Save, this, sessionKey, lwdRun);
        //        }
        //    }

        //    // Persist collection of objects to DB
        //    CollectionSaver cs = new CollectionSaver();
        //    cs.Save(sessionKey, objects);
        //}
        
        //public void Import(string sessionKey,DataTable data, WirelineSuite suite)
        //{
        //    // Build collection of objects to be imported
        //    //ObjectLoader ol = new ObjectLoader();
        //    //IList objects = new ArrayList();
        //    objects.Clear();

        //    for (int i = 0; i < data.Rows.Count; i++)
        //    {
        //        FormationWirelinePressureData obj = new FormationWirelinePressureData();
        //        WirelineRunForImport wirelineRun = getWirelineRun(data, i, suite);
        //        obj.WirelineRun = wirelineRun;
        //        populateFormationPressureData(sessionKey, data, i, obj);
        //        objects.Add(obj);

        //        if (!commandFactory.CanExecute(ActionNames.Save, this, sessionKey, obj))
        //        {
        //            commandFactory.Execute(ActionNames.Save, this, sessionKey, obj);
        //        }
        //        if (!commandFactory.CanExecute(ActionNames.Save, this, sessionKey, wirelineRun))
        //        {
        //            commandFactory.Execute(ActionNames.Save, this, sessionKey, wirelineRun);
        //        }
        //    }

        //    // Persist collection of objects to DB
        //    CollectionSaver cs = new CollectionSaver();
        //    cs.Save(sessionKey, objects);
        //}

        //YFC 20260519 == Add For Refresh untuk output wirelinerun
        private WirelineRun convertToWireline(WirelineRunForImport run)
        {
            WirelineRun wirelineRun = new WirelineRun();
            wirelineRun.ID = run.ID;
            wirelineRun.WirelineSuite = run.WirelineSuite ;
            wirelineRun.RunNumber = run.RunNumber ;
            wirelineRun.LogFromDepth = run.LogFromDepth;
            wirelineRun.LogToDepth = run.LogToDepth;
            wirelineRun.RepeatFromDepth = run.RepeatFromDepth;
            wirelineRun.RepeatToDepth = run.RepeatToDepth;
            wirelineRun.Comments = run.Comments;
            wirelineRun.RunDate = run.RunDate;
            wirelineRun.ToolString = run.ToolString;
            wirelineRun.DateTimeOnBottom = run.DateTimeOnBottom;
            wirelineRun.MaxBHT = run.MaxBHT;
            wirelineRun.MaxBHTDepth = run.MaxBHTDepth;
            wirelineRun.IsForHorner = run.IsForHorner;
            wirelineRun.WirelineMud = run.WirelineMud;
            wirelineRun.Sequence = run.Sequence;
            wirelineRun.WirelineTool = run.WirelineTool;
            wirelineRun.RunType = "WIRELINE";

            return wirelineRun;
        }

        //TODO: make this more generic (implementing ICanImport that has a member named Context or Parent??)
        public void Import(string sessionKey, DataTable data, WirelineRunForImport run)
        {
            objects.Clear();

            WirelineSuite suite = run.WirelineSuite;
            string key = string.Concat(suite.SideTrack.Well.WellName, suite.SideTrack.WellType, suite.Suite, run.RunNumber);

            wirelineRuns.Add(key, run);
            WirelineRun runImport = convertToWireline(run); //YFC 20260519 == Add For Refresh untuk output wirelinerun
            wirelineRunsForImport.Add(key, runImport); //YFC 20260519 == Add For Refresh untuk output wirelinerun
            
            for (int i = 0; i < data.Rows.Count; i++)
            {
                FormationWirelinePressureData obj = new FormationWirelinePressureData();
                obj.WirelineRun = run;
                populateFormationPressureData(sessionKey, data, i, obj);
                objects.Add(obj);

                if (!commandFactory.CanExecute(ActionNames.Save, this, sessionKey, obj))
                {
                    commandFactory.Execute(ActionNames.Save, this, sessionKey, obj);
                }
                if (!commandFactory.CanExecute(ActionNames.Save, this, sessionKey, suite))
                {
                    commandFactory.Execute(ActionNames.Save, this, sessionKey, suite);
                }
            }

            // Persist collection of objects to DB
            CollectionSaver cs = new CollectionSaver();
            cs.Save(sessionKey, objects);
        }

        
     
        private String populateFormationPressureData(string sessionKey,DataTable data, int row, FormationWirelinePressureData obj)
        {
            String result = "";

            //First set up the units
            UnitSetter uSetter = new UnitSetter(unitSystem);  
            uSetter.SetUnits(obj);

            Type type = typeof(FormationWirelinePressureData);
            for (int j = 0; j < data.Columns.Count; j++)
            {
                PropertyInfo pi = type.GetProperty(data.Columns[j].ColumnName);
                if (pi != null)
                {
                    if (pi.CanWrite)
                    {
                        // For now, only handle primitive and QtyBase type
                        //string field = (string)data.Rows[row][j] == null ? string.Empty : (string)data.Rows[row][j];
                        string field = String.IsNullOrEmpty(data.Rows[row][j].ToString()) ? null : (string)data.Rows[row][j];

                        string propertyName; 
                        if (pi.PropertyType == typeof(DateTime) || pi.PropertyType == typeof(Nullable<DateTime>))
                        {
                            propertyName = typeof(DateTime).Name;
                        }
                        else if (typeof(QtyBase).IsAssignableFrom(pi.PropertyType))
                        {
                            propertyName = "double";
                        }
                        else
                        {
                            propertyName = pi.PropertyType.Name;
                        }

                        //define error message
                        string errMessage = "\rError while importing " + data.Columns[j].ColumnName + " data of '" + field + "' at row " + row + ". Expected data type: " + propertyName;
                        
                        if (!String.IsNullOrEmpty(field))
                        {
                            try
                            {
                                //String fields
                                if (pi.PropertyType == typeof(string))
                                {
                                    pi.SetValue(obj, field, null);
                                }
                                //Integer Fields
                                else if (pi.PropertyType == typeof(Int32) || pi.PropertyType == typeof(int?))
                                {
                                    pi.SetValue(obj, Int32.Parse(field), null);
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
                                }
                                //DateTime Fields
                                else if (pi.PropertyType == typeof(DateTime) || pi.PropertyType == typeof(Nullable<DateTime>))
                                {
                                    pi.SetValue(obj, DateTime.Parse(field), null);  
                                }
                                else if (typeof(QtyBase).IsAssignableFrom(pi.PropertyType))
                                {
                                    QtyBase qb = (QtyBase)pi.GetValue(obj, null);
                                    double val = 0;
                                    if (double.TryParse(field, out val))
                                    {
                                        Unit unit = ((DataImportColumn)data.Columns[j]).Unit;
                                        if (unit == null)
                                        {
                                            //load UnitPreference from Cache
                                            UnitPreference up = UnitSetter.GetUnitPreference(pi);//UnitFactory.CreateUnitPreference(sessionKey, pi);
                                            unit = up.GetUnit(unitSystem);
                                        }
                                        qb.Unit = unit;
                                        qb.SetValue(val);
                                    }
                                    else
                                    {
                                        // TryParse return false (fails parsing field to double), raise original exception
                                        val = double.Parse(field, null);
                                    }
                                }
                                else
                                {
                                    result = result + "No conversion possible for type " + pi.PropertyType.Name + "\n; ";
                                    logger.Warn(result);
                                }
                            }
                            catch (UnitPreferenceNotFoundException ex)
                            {
                                result = result + "Unable to set " + pi.Name + " to " + data.Rows[row][j] + "; ";
                                logger.Error(result + errMessage, ex);
                                throw new RWeb6Exception(ex.Message + " " + errMessage, ex.InnerException);
                            }
                            catch (UnitNotFoundException ex)
                            {
                                result = result + "Unable to set " + pi.Name + " to " + data.Rows[row][j] + "; ";
                                logger.Error(result + errMessage, ex);
                                throw new RWeb6Exception(ex.Message + " " + errMessage, ex.InnerException);
                            }
                            catch (ArgumentNullException ex)
                            {
                                result = result + "Unable to set " + pi.Name + " to " + data.Rows[row][j] + "; ";
                                logger.Error(result + errMessage, ex);
                                throw new ArgumentNullException(ex.Message + " " + errMessage, ex.InnerException);
                            }
                            catch (ArgumentOutOfRangeException ex)
                            {
                                result = result + "Unable to set " + pi.Name + " to " + data.Rows[row][j] + "; ";
                                logger.Error(result + errMessage, ex);
                                throw new ArgumentOutOfRangeException(ex.Message + " " + errMessage, ex.InnerException);
                            }
                            catch (ArgumentException ex)
                            {
                                result = result + "Unable to set " + pi.Name + " to " + data.Rows[row][j] + "; ";
                                logger.Error(result + errMessage, ex);
                                throw new ArgumentException(ex.Message + " " + errMessage, ex.InnerException);
                            }
                            catch (FormatException ex)
                            {
                                result = result + "Unable to set " + pi.Name + " to " + data.Rows[row][j] + "; ";
                                logger.Error(result + errMessage, ex);
                                throw new FormatException(ex.Message + " " + errMessage, ex.InnerException);
                            }
                            catch (OverflowException ex)
                            {
                                result = result + "Unable to set " + pi.Name + " to " + data.Rows[row][j] + "; ";
                                logger.Error(result + errMessage, ex);
                                throw new OverflowException(ex.Message + " " + errMessage, ex.InnerException);
                            }
                            catch (Exception ex)
                            {
                                //TODO: Add logging here.
                                result = result + "Unable to set " + pi.Name + " to " + data.Rows[row][j] + "; ";
                                logger.Error(result + errMessage, ex);
                                throw new Exception(ex.Message + " " + result + "\r" + errMessage, ex.InnerException);
                            }
                        }
                    }
                }
            }
            return result;
        }

        //Add YFC 20260304 == Add Import for LWD
        private String populateLWDFormationPressureData(string sessionKey, DataTable data, int row, FormationLWDPressureData obj)
        {
            String result = "";

            //First set up the units
            UnitSetter uSetter = new UnitSetter(unitSystem);
            uSetter.SetUnits(obj);

            Type type = typeof(FormationLWDPressureData);
            for (int j = 0; j < data.Columns.Count; j++)
            {
                PropertyInfo pi = type.GetProperty(data.Columns[j].ColumnName);
                if (pi != null)
                {
                    if (pi.CanWrite)
                    {
                        // For now, only handle primitive and QtyBase type
                        //string field = (string)data.Rows[row][j] == null ? string.Empty : (string)data.Rows[row][j];
                        string field = String.IsNullOrEmpty(data.Rows[row][j].ToString()) ? null : (string)data.Rows[row][j];

                        string propertyName;
                        if (pi.PropertyType == typeof(DateTime) || pi.PropertyType == typeof(Nullable<DateTime>))
                        {
                            propertyName = typeof(DateTime).Name;
                        }
                        else if (typeof(QtyBase).IsAssignableFrom(pi.PropertyType))
                        {
                            propertyName = "double";
                        }
                        else
                        {
                            propertyName = pi.PropertyType.Name;
                        }

                        //define error message
                        string errMessage = "\rError while importing " + data.Columns[j].ColumnName + " data of '" + field + "' at row " + row + ". Expected data type: " + propertyName;

                        if (!String.IsNullOrEmpty(field))
                        {
                            try
                            {
                                //String fields
                                if (pi.PropertyType == typeof(string))
                                {
                                    pi.SetValue(obj, field, null);
                                }
                                //Integer Fields
                                else if (pi.PropertyType == typeof(Int32) || pi.PropertyType == typeof(int?))
                                {
                                    pi.SetValue(obj, Int32.Parse(field), null);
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
                                }
                                //DateTime Fields
                                else if (pi.PropertyType == typeof(DateTime) || pi.PropertyType == typeof(Nullable<DateTime>))
                                {
                                    pi.SetValue(obj, DateTime.Parse(field), null);
                                }
                                else if (typeof(QtyBase).IsAssignableFrom(pi.PropertyType))
                                {
                                    QtyBase qb = (QtyBase)pi.GetValue(obj, null);
                                    double val = 0;
                                    if (double.TryParse(field, out val))
                                    {
                                        Unit unit = ((DataImportColumn)data.Columns[j]).Unit;
                                        if (unit == null)
                                        {
                                            //load UnitPreference from Cache
                                            UnitPreference up = UnitSetter.GetUnitPreference(pi);//UnitFactory.CreateUnitPreference(sessionKey, pi);
                                            unit = up.GetUnit(unitSystem);
                                        }
                                        qb.Unit = unit;
                                        qb.SetValue(val);
                                    }
                                    else
                                    {
                                        // TryParse return false (fails parsing field to double), raise original exception
                                        val = double.Parse(field, null);
                                    }
                                }
                                else
                                {
                                    result = result + "No conversion possible for type " + pi.PropertyType.Name + "\n; ";
                                    logger.Warn(result);
                                }
                            }
                            catch (UnitPreferenceNotFoundException ex)
                            {
                                result = result + "Unable to set " + pi.Name + " to " + data.Rows[row][j] + "; ";
                                logger.Error(result + errMessage, ex);
                                throw new RWeb6Exception(ex.Message + " " + errMessage, ex.InnerException);
                            }
                            catch (UnitNotFoundException ex)
                            {
                                result = result + "Unable to set " + pi.Name + " to " + data.Rows[row][j] + "; ";
                                logger.Error(result + errMessage, ex);
                                throw new RWeb6Exception(ex.Message + " " + errMessage, ex.InnerException);
                            }
                            catch (ArgumentNullException ex)
                            {
                                result = result + "Unable to set " + pi.Name + " to " + data.Rows[row][j] + "; ";
                                logger.Error(result + errMessage, ex);
                                throw new ArgumentNullException(ex.Message + " " + errMessage, ex.InnerException);
                            }
                            catch (ArgumentOutOfRangeException ex)
                            {
                                result = result + "Unable to set " + pi.Name + " to " + data.Rows[row][j] + "; ";
                                logger.Error(result + errMessage, ex);
                                throw new ArgumentOutOfRangeException(ex.Message + " " + errMessage, ex.InnerException);
                            }
                            catch (ArgumentException ex)
                            {
                                result = result + "Unable to set " + pi.Name + " to " + data.Rows[row][j] + "; ";
                                logger.Error(result + errMessage, ex);
                                throw new ArgumentException(ex.Message + " " + errMessage, ex.InnerException);
                            }
                            catch (FormatException ex)
                            {
                                result = result + "Unable to set " + pi.Name + " to " + data.Rows[row][j] + "; ";
                                logger.Error(result + errMessage, ex);
                                throw new FormatException(ex.Message + " " + errMessage, ex.InnerException);
                            }
                            catch (OverflowException ex)
                            {
                                result = result + "Unable to set " + pi.Name + " to " + data.Rows[row][j] + "; ";
                                logger.Error(result + errMessage, ex);
                                throw new OverflowException(ex.Message + " " + errMessage, ex.InnerException);
                            }
                            catch (Exception ex)
                            {
                                //TODO: Add logging here.
                                result = result + "Unable to set " + pi.Name + " to " + data.Rows[row][j] + "; ";
                                logger.Error(result + errMessage, ex);
                                throw new Exception(ex.Message + " " + result + "\r" + errMessage, ex.InnerException);
                            }
                        }
                    }
                }
            }
            return result;
        }

        //private WirelineRunForImport getWirelineRun(DataTable data, int row, IProject p, string sessionKey)
        //{
        //    IWell w = getWell(data, row, p, sessionKey);
        //    ISideTrack st = getMainSideTrack(w,sessionKey);
        //    if (!objects.Contains(p))
        //      objects.Add(p);
        //    if (!objects.Contains(w))
        //      objects.Add(w);
        //    if (!objects.Contains(st))
        //      objects.Add(st);
        //    WirelineSuite ws = getWirelineSuite(data, row, st);
        //    WirelineRunForImport wr = getWirelineRun(data, row, ws);
            
        //    if (!objects.Contains(ws))
        //        objects.Add(ws);
        //    if (!objects.Contains(wr))
        //        objects.Add(wr);

        //    return wr;            
        //}

        ////YFC 20260304 === Get LWD Run by Project
        //private LWDRun getLWDRun(DataTable data, int row, IProject p, string sessionKey)
        //{
        //    IWell w = getWell(data, row, p, sessionKey);
        //    ISideTrack st = getMainSideTrack(w, sessionKey);
        //    if (!objects.Contains(p))
        //        objects.Add(p);
        //    if (!objects.Contains(w))
        //        objects.Add(w);
        //    if (!objects.Contains(st))
        //        objects.Add(st);
        //    LWDRun wr = getLWDRun(data, row, st);

        //    if (!objects.Contains(wr))
        //        objects.Add(wr);

        //    return wr;
        //}

        //private WirelineRunForImport getWirelineRun(DataTable data, int row, IProject p, string sessionKey, string wellName)
        //{
        //    IWell w = getWell(wellName, row, p, sessionKey);
        //    ISideTrack st = getMainSideTrack(w, sessionKey);
        //    if (!objects.Contains(p))
        //        objects.Add(p);
        //    if (!objects.Contains(w))
        //        objects.Add(w);
        //    if (!objects.Contains(st))
        //        objects.Add(st);
        //    WirelineSuite ws = getWirelineSuite(data, row, st);
        //    WirelineRunForImport wr = getWirelineRun(data, row, ws);

        //    if (!objects.Contains(ws))
        //        objects.Add(ws);
        //    if (!objects.Contains(wr))
        //        objects.Add(wr);

        //    return wr;
        //}

        //private IWell getWell(DataTable data, int row, IProject p, string sessionKey)
        //{
        //    string wellName = getWellName(data, row);
        //    return this.getWell(wellName, row, p, sessionKey);
        //    //if (wells.ContainsKey(wellName))
        //    //{
        //    //    return (IWell)wells[wellName];
        //    //}

        //    //// try find it in project
        //    //foreach (IWell w in p.Wells)
        //    //{
        //    //    if (w.WellName.Trim().ToUpper() == wellName.Trim().ToUpper())
        //    //    {
        //    //        wells.Add(wellName, w);
        //    //        return w;
        //    //    }
        //    //}

        //    //// can't find it anywhere, create new one
        //    //Well well = new Well();

        //    ////Set Initial Value
        //    //well.Project = (IProject)p;
        //    //well.WellName = wellName;
        //    //well.DataSource = (DataSource)listDataSource[0];
        //    //well.Purpose = defaultWellClasification;
        //    //well.RigKBAboveDatum = rigKbAboveDatum;

        //    //UnitSetter uSetter = new UnitSetter(unitSystem);
        //    //uSetter.SetUnits(well);

        //    //WellDataFacade wdf = new WellDataFacade();
        //    //wdf.Save(sessionKey, well);
        //    //wells.Add(wellName, well);
        //    //return well;

        //}

        //private IWell getWell(string wellName, int row, IProject p, string sessionKey)
        //{
        //    //string wellName = getWellName(data, row);
        //    if (wells.ContainsKey(wellName))
        //    {
        //        return (IWell)wells[wellName];
        //    }

        //    // try find it in project
        //    foreach (IWell w in p.Wells)
        //    {
        //        if (w.WellName.Trim().ToUpper() == wellName.Trim().ToUpper())
        //        {
        //            wells.Add(wellName, w);
        //            return w;
        //        }
        //    }

        //    // can't find it anywhere, create new one
        //    Well well = new Well();

        //    //Set Initial Value
        //    well.Project = (IProject)p;
        //    well.WellName = wellName;
        //    well.DataSource = (DataSource)listDataSource[0];
        //    well.Purpose = defaultWellClasification;

        //    if (this.useRigKB)
        //    {
        //        well.RigKBAboveDatum = rigKbAboveDatum;
        //    }
        //    else
        //    {
        //        well.RigRTAboveDatum = rigRTAboveDatum;
        //    }

        //    if (!string.IsNullOrEmpty(this.defaultLocation))
        //    {
        //        well.Location = this.defaultLocation;
        //    }

        //    UnitSetter uSetter = new UnitSetter(unitSystem);
        //    uSetter.SetUnits(well);

        //    WellDataFacade wdf = new WellDataFacade();
        //    wdf.Save(sessionKey, well);
        //    wells.Add(wellName, well);
        //    return well;

        //}

        //private WirelineRunForImport getWirelineRun(DataTable data, int row, IWell w,string sessionKey)
        //{
        //    ISideTrack st = getMainSideTrack(w,sessionKey);
        //    WirelineSuite wirelineSuite = getWirelineSuite(data, row, st);
        //    WirelineRunForImport wirelineRun = getWirelineRun(data, row, wirelineSuite);
            
        //    if (!objects.Contains(w))
        //        objects.Add(w);
        //    if (!objects.Contains(st))
        //        objects.Add(st);
        //    if (!objects.Contains(wirelineSuite))
        //        objects.Add(wirelineSuite);
        //    if (!objects.Contains(wirelineRun))
        //        objects.Add(wirelineRun);

        //    return wirelineRun;
        //}

        //YFC 20260304 == Add Get LWD Run base on Sitetrack
        private LWDRun getLWDRun(DataTable data, int row, IWell w, string sessionKey)
        {
            ISideTrack st = getMainSideTrack(w, sessionKey);
            LWDRun lwdRun = getLWDRun(data, row, st);

            if (!objects.Contains(w))
                objects.Add(w);
            if (!objects.Contains(st))
                objects.Add(st);
            if (!objects.Contains(lwdRun ))
                objects.Add(lwdRun );

            return lwdRun;
        }

        

        private WirelineRunForImport getWirelineRun(DataTable data, int row, WirelineSuite s)
        {
            string runNumber = getRunNumber(data, row);

            // Check from cache
            string key = string.Concat(s.SideTrack.Well.WellName, s.SideTrack.WellType, s.Suite, runNumber);
            if (wirelineRuns.ContainsKey(key))
            {
                return (WirelineRunForImport) wirelineRuns[key];
            }

            // Find it in existing suite
            foreach (WirelineRunForImport wr in s.WirelineRuns)
            {
                if (wr.RunNumber.Trim().ToUpper() == runNumber.Trim().ToUpper())
                {
                    wirelineRuns.Add(key, wr);
                    return wr;
                }
            }

            // Can't find any, create new one and add to cache
            WirelineRunForImport run = createWirelineRun(s, runNumber);
            wirelineRuns.Add(key, run);
            
            if (!objects.Contains(s))
                objects.Add(s);
            if (!objects.Contains(run))
                objects.Add(run);

            return run;
        }

        //YFC 20260405 == Add Method LWD
        private LWDRun getLWDRun(DataTable data, int row, ISideTrack st)
        {
            string runNumber = getLWDRunNumber(data, row);

            // Check from cache
            string key = string.Concat(st.Well.WellName, st.WellType, runNumber);
            if (lwdRuns.ContainsKey(key))
            {
                return (LWDRun)lwdRuns[key];
            }

            LWDRun lwdRun = createLWDRun(st, Convert.ToInt32(runNumber));
            lwdRuns.Add(key, lwdRun);
            return lwdRun;
        }

        //private WirelineSuite getWirelineSuite(DataTable data, int row, ISideTrack st)
        //{
        //    string suiteNumber = getSuiteNumber(data, row);

        //    // Check from cache
        //    string key = string.Concat(st.Well.WellName, st.WellType, suiteNumber);
        //    if (wirelineSuites.ContainsKey(key))
        //    {
        //        return (WirelineSuite)wirelineSuites[key];
        //    }

        //    // Find it in sidetrack
        //    // no need to find wireline suites in database since new suite should be always created
        //    //foreach (WirelineSuite ws in st.WirelineSuites)
        //    //{
        //    //    if (ws.Suite.Trim().ToUpper() == suiteNumber.Trim().ToUpper())
        //    //    {
        //    //        wirelineSuites.Add(key, ws);
        //    //        return ws;
        //    //    }
        //    //}

        //    WirelineSuite suite = createWirelineSuite(st, suiteNumber);
        //    wirelineSuites.Add(key, suite);
        //    return suite;
        //}

        //private WirelineSuite createWirelineSuite(ISideTrack st, string suiteNumber)
        //{
        //    WirelineSuite ws = new WirelineSuite(st);
        //    ws.Suite = suiteNumber;

        //    //Set Initial Value for ContratorTypeLink
        //    ws.ContractorTypeLink = defaultContractorTypeLink;

        //    //if (this.defaultWirelineSuiteDate.HasValue)
        //    //{
        //    //    ws.Date = this.defaultWirelineSuiteDate;
        //    //}
        //    return ws;
        //}

        //YFC 20260304 == Add Create LWD Run
        private LWDRun createLWDRun(ISideTrack st, int runNumber)
        {
            LWDRun run = new LWDRun(st);
            run.RunNo = runNumber;

            return run;
        }

        private WirelineRunForImport createWirelineRun(WirelineSuite ws, string runNumber)
        {
            WirelineRunForImport wr = new WirelineRunForImport();
            wr.WirelineSuite = ws;
            wr.RunNumber = runNumber;
            return wr;
        }

        private string getWellName(DataTable data, int row)
        {
            return data.Rows[row][data.Columns["Well"].Ordinal].ToString();
        }

        private string getProjectName(DataTable data, int row)
        {
            return data.Rows[row][data.Columns["Project"].Ordinal].ToString();
        }

        private string getSuiteNumber(DataTable data, int row)
        {
            return data.Rows[row][data.Columns["WirelineSuite"].Ordinal].ToString();
        }

        private string getRunNumber(DataTable data, int row)
        {
            return data.Rows[row][data.Columns["WirelineRun"].Ordinal].ToString();
        }

        //YFC 20260304 == Add Get Number For LWDRun
        private string getLWDRunNumber(DataTable data, int row)
        {
            return data.Rows[row][data.Columns["LWDRun"].Ordinal].ToString();
        }

        private ISideTrack getMainSideTrack(IWell w,string sessionKey)
        {
            foreach (ISideTrack st in w.SideTracks)
            {
                if (!st.IsSideTrack)
                {
                    return st;
                }
            }

            ISideTrack sideTrack = new SideTrack();
            sideTrack.Well = w;
            sideTrack.IsSideTrack = false;
            sideTrack.WellType = "Main";
            w.SideTracks.Add(sideTrack);

            WellDataFacade wdf = new WellDataFacade();
            wdf.Save(sessionKey, sideTrack);

            return sideTrack;
        }

        #endregion

        #region Load data from a reader

        public DataTable Load(IDataReader reader, int headerRow, int unitRow, int dataRow)
        {
            if (headerRow == unitRow || unitRow == dataRow)
            {
                throw new ImporterException("Row for header, unit, and row cannot be shared.");
            }

            if (headerRow > dataRow || unitRow > dataRow)
            {
                throw new ImporterException("Row for data cannot be smaller than header and/or unit.");
            }
            
            // Read line by line and construct DataTable
            DataTable dt = new DataTable();
            object[] units = null;
            while (reader.Read())
            {
                if (reader.Line == headerRow)
                {
                    populateDataTableColumns(dt, reader);
                    if (reader.Line > unitRow)
                    {
                        assignUnitToColumns(dt, units);
                    }
                }
                else if (reader.Line == unitRow)
                {
                    units = new object[reader.FieldCount];
                    reader.GetValues(units);
                    if (dt.Columns.Count > 0)
                    {
                        assignUnitToColumns(dt, units);
                    }
                }
                else if (reader.Line >= dataRow)
                {
                    if (headerRow <= 0 && reader.FieldCount > 0 && dt.Columns.Count == 0) // No header defined
                    {
                        populateDataTableColumns(dt, reader.FieldCount);
                        if (units != null)
                        {
                            assignUnitToColumns(dt, units);
                        }
                    }
                    insertData(dt, reader);
                }
            }

            return dt;
        }

        private void populateDataTableColumns(DataTable dt, IDataReader reader)
        {
            // Iterate through array and create columns
            for (int i = 0; i < reader.FieldCount; i++)
            {
                addDataTableColumn(dt, i, reader[i].ToString());
            }
        }

        private void populateDataTableColumns(DataTable dt, int columns)
        {
            for (int i = 0; i < columns; i++)
            {
                addDataTableColumn(dt, i, makeDefaultColumnName(i));
            }
        }

        private void addDataTableColumn(DataTable dt, int colIndex, string caption)
        {
            DataImportColumn c = new DataImportColumn(makeDefaultColumnName(colIndex));
            c.Caption = caption;
            dt.Columns.Add(c);
        }

        private string makeDefaultColumnName(int colIndex)
        {
            return "Column" + (colIndex + 1).ToString();
        }

        private void assignUnitToColumns(DataTable dt, object[] units)
        {
            // Cannot process if header is null or contains nothing
            if (units == null || units.Length == 0)
            {
                return;
            }

            // Assign unit to each column if available
            for (int i = 0; i < units.Length; i++)
            {
                if (units[i] != null && !String.IsNullOrEmpty(units[i].ToString().Trim()))
                {
                    units[i] = correctUnit(units[i].ToString().Trim());

                    try
                    {
                        if (i < dt.Columns.Count)
                        {
                            Unit u = UnitFactory.CreateUnit(units[i].ToString());
                            ((DataImportColumn)dt.Columns[i]).Unit = u;
                        }
                    }
                    catch (UnitNotFoundException ex)
                    {
                        throw new ImporterException("Unit " + units[i].ToString() + " cannot be found.", ex);
                    }
                }
            }
        }

        private string correctUnit(string unit)
        {
            if (unit == "C")
                return "degC";
            else if (unit == "F")
                return "degF";
            else
                return unit;
        }

        private void insertData(DataTable dt, IDataReader reader)
        {
            DataRow row = dt.NewRow();
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                if (i < reader.FieldCount)
                {
                    row[i] = reader[i] ?? string.Empty;
                }
            }
            dt.Rows.Add(row);
        }

        #endregion

        #region Preview data

        public string[] Preview(string filePath)
        {
            string[] data = new string[100];
            StreamReader sr = new StreamReader(filePath);
            int i = 0;
            string line = sr.ReadLine();
            while (line != null && i < 100)
            {
                data[i++] = line.Replace('\t', '|');
                line = sr.ReadLine();
            }
            sr.Close();
            sr.Dispose();
            return data;
        }

        #endregion

        #region Import new projects

        /// <summary>
        /// Import data for new project.
        /// </summary>
        /// <remarks>
        /// Added by wahyu
        /// </remarks>
        /// <param name="data"></param>
        //public void Import(string sessionKey, DataTable data)
        //{
        //    // Build collection of objects to be imported
        //    ObjectLoader ol = new ObjectLoader();
        //    IList objects = new ArrayList();

        //    for (int i = 0; i < data.Rows.Count; i++)
        //    {
        //        FormationWirelinePressureData obj = new FormationWirelinePressureData();
        //        IProject project = getProject(sessionKey, data, i);
        //        WirelineRunForImport wirelineRun = getWirelineRun(data, i, project,sessionKey);              
        //        obj.WirelineRun = wirelineRun;
        //        populateFormationPressureData(sessionKey, data, i, obj);
        //        objects.Add(obj);
        //    }

        //    // Persist collection of objects to DB
        //    CollectionSaver cs = new CollectionSaver();
        //    cs.Save(sessionKey, objects);
        //}

        //Add YFC 20260304 == Add Import for LWD
        public void ImportLWD(string sessionKey, DataTable data, LWDRun run)
        {
            objects.Clear();

            ISideTrack sideTrack = run.SideTrack;
            string key = string.Concat(sideTrack.Well.WellName, sideTrack .WellType, run.RunNo);

            lwdRuns.Add(key, run);

            for (int i = 0; i < data.Rows.Count; i++)
            {
                // YFC20260428 == Populate for get data LWDRun
                FormationLWDPressureData obj = new FormationLWDPressureData();
                obj.LWDRun = run;
                populateLWDFormationPressureData(sessionKey, data, i, obj);
                objects.Add(obj);

                if (!commandFactory.CanExecute(ActionNames.Save, this, sessionKey, obj))
                {
                    commandFactory.Execute(ActionNames.Save, this, sessionKey, obj);
                }
                if (!commandFactory.CanExecute(ActionNames.Save, this, sessionKey, run))
                {
                    commandFactory.Execute(ActionNames.Save, this, sessionKey, run);
                }
            }

            // Persist collection of objects to DB
            CollectionSaver cs = new CollectionSaver();
            cs.Save(sessionKey, objects);
        }

        //TODO: wahyu, add project if not exists
        private IProject getProject(string sessionKey, DataTable data, int row)
        {
            string projectName = getProjectName(data, row);
            if (projects.ContainsKey(projectName))
            {
                return (IProject)projects[projectName];
            }

            // try find it in project
            foreach (IProject p in projects)
            {
                if (p.ProjectName.Trim().ToUpper() == projectName.Trim().ToUpper())
                {
                    projects.Add(projectName, p);
                    return p;
                }
            }

            // can't find it anywhere, create new one
            IProject project = new Project();
            project.ProjectName = projectName;
            project.ProjectOwner = projectName;
            project.AccountCode = projectName;

            // save to db
            ObjectSaver os = new ObjectSaver();
            project = (IProject)os.Save(sessionKey, project);
            
            projects.Add(projectName, project);
            return project;
        }

        //added by wahyu for new project imports
        //private WirelineRun getWirelineRun(DataTable data, int row)
        //{
        //    Well w = getWell(data, row);        
        //    SideTrack st = getMainSideTrack(w); 
        //    WirelineSuite ws = getWirelineSuite(data, row, st); 
        //    WirelineRun wr = getWirelineRun(data, row, ws); 
        //    return wr;
        //}

        //private Well getWell(DataTable data, int row)
        //{
        //    string wellName = getWellName(data, row);
        //    if (wells.ContainsKey(wellName))
        //    {
        //        return (Well)wells[wellName];
        //    }

        //    // try find it in project --> no project, but new!
        //    //foreach (Well w in p.Wells)
        //    //{
        //    //    if (w.WellName.Trim().ToUpper() == wellName.Trim().ToUpper())
        //    //    {
        //    //        wells.Add(wellName, w);
        //    //        return w;
        //    //    }
        //    //}

        //    // can't find it anywhere (new project), create new one
        //    Well well = new Well();
        //    //well.Project = p;
        //    well.Project = getProject(data, row);
        //    well.WellName = wellName;
        //    wells.Add(wellName, well);
        //    return well;
        //}

        #endregion
    }
}
