using System;
using System.ComponentModel;
using System.Windows.Forms;
using RWeb.Infrastructure.Interface;
using RWeb.Infrastructure.Interface.Constants;
using RWeb6.UI.Windows.Base;
using RWeb6.BO.Wireline;
using RWeb6.FW.Units;
using RWeb6.BO.Contractors;
using log4net;
using Microsoft.Practices.CompositeUI;
using Microsoft.Practices.CompositeUI.SmartParts;
using RWeb6.Contractors;
using RWeb.Infrastructure.Library.UI;
using RWeb6.FW.Persistence;
using Infragistics.Win.UltraWinGrid;

namespace RWeb.Wireline.UI
{
    public partial class WirelineSuiteForm : FormDialogOKCancel
    {
        #region Logging
        private static readonly ILog logger = LogManager.GetLogger(typeof(WirelineSuiteForm));
        #endregion

        #region Private members

        private readonly WirelineFacade wlFacade = new WirelineFacade();
        private readonly ContractorsFacade cdFacade = new ContractorsFacade();

        private WirelineSuite suite;

        private static WirelineSuiteForm instance;

        private const string FORM_CAPTION = "{0} Logging Suite";
        private const string LABEL_HOLE_SIZE = "Hole Size ({0}):";
        private const string LABEL_DRIL_TOT_DEPTH = "Driller's Total Depth ({0} MDRT):";
        private const string LABEL_LOG_TOT_DEPTHMD = "Logger's Total Depth ({0} MDRT):";
        private const string LABEL_LOG_TOT_DEPTHTVD = "Logger's Total Depth ({0} TVDRT):";
        private const string LABEL_DRIL_SHOE_DEPTH = "Driller's Shoe Depth ({0} MDRT):";
        private const string LABEL_LOG_SHOE_DEPTH = "Logger's Shoe Depth ({0} MDRT):";
        private const string LABEL_SEABED_TEMP = "Seabed Temperature ({0}):";
        private const string LABEL_SURF_TEMP = "Surface Temperature ({0}):";
        private const string LABEL_MAX_BHT_TEMP = "Max BHT Temp ({0}):";
        private const string LABEL_MAX_BHT_TEMP_DEPTH = "Max BHT Temp Depth ({0} TVDRT):";
        private const string LABEL_MAX_DEVIATION_DEPTH = "Max Deviation Depth ({0} MDRT):";
        private WorkItem workItem;

        //Session Key for this Dialog
        private readonly string _sessionKey = Guid.NewGuid().ToString();

        #endregion

        #region Constructor

        private WirelineSuiteForm()
        {
            InitializeComponent();

            ucServiceCompany.DisplayLayout.Override.HeaderAppearance.TextHAlign = Infragistics.Win.HAlign.Center;
            ucServiceCompany.DisplayLayout.Override.DefaultColWidth = 150;
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Show WirelineSuite Form as Modal Dialog
        /// </summary>
        /// <param name="suite"></param>
        /// <param name="unitSystem"></param>
        /// <param name="workItem"></param>
        /// <returns></returns>
        public static DialogResult ShowDialog(WirelineSuite suite, UnitSystem unitSystem, WorkItem workItem)
        {
            if(instance == null)
            {
                instance = new WirelineSuiteForm();
            }

            instance.workItem = workItem;
            instance.suite = (suite.ID.Equals(Guid.Empty))? suite : instance.wlFacade.GetWirelineSuiteByID(instance._sessionKey, suite.ID);
            instance.setUnitSystem(unitSystem);
            instance.setLabel();
          
            DialogResult dialogResult = instance.ShowDialog();
            SessionManager.GetInstance().CloseSession(instance._sessionKey);

            return dialogResult;
        }

        #endregion

        #region Event Handlers

        private void WirelineSuiteForm_Load(object sender, EventArgs e)
        {
            try
            {
                setControlsEditPermission(wlFacade.HasSavePermission(_sessionKey, suite));   
                BindServiceCompany();
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message);
                throw;
            }

            if (suite.ID == Guid.Empty)
            {
                //Set initial value for a new suite
                suite.Date = DateTime.Now;
                suite.DateStart = suite.Date;

                ucServiceCompany.Value = null;
                ucServiceCompany.Text = ucServiceCompany.NullText;
            }
            else
            {
                SetContractorName();
            }

            bindingSourceSuite.DataSource = suite;
        }

        private void SetContractorName()
        {
            if (suite.ContractorTypeLink != null && ucServiceCompany.ActiveRow == null)
            {
                for (int i = 0; i < ucServiceCompany.Rows.Count; i++)
                {
                    if (((ContractorTypeLink)ucServiceCompany.Rows[i].ListObject).ID == suite.ContractorTypeLink.ID)
                    {
                        ucServiceCompany.ActiveRow = ucServiceCompany.Rows[i];
                        break;
                    }
                }
            }
        }

        private void BindServiceCompany()
        {
            ucServiceCompany.Value = null;
            ucServiceCompany.SetDataBinding(cdFacade.GetAllContratorTypeLink(_sessionKey, "Wireline Logging"), "");
            ucServiceCompany.DisplayMember = "Contractor";
            ucServiceCompany.Rows.Band.SortedColumns.Add("Contractor", false);
        }

        private void QtyBaseTextBox_Validating(object sender, CancelEventArgs e)
        {
            Control txtQtyBase = sender as Control;
            FormUtility.ValidateQtyBaseValue(txtQtyBase);
        }

        private void ucServiceCompany_AfterDropDown(object sender, EventArgs e)
        {
            SetContractorName();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            bindingSourceSuite.EndEdit();

            if (validateSuiteNumber() && validateServiceCompany())
            {
              DialogResult = DialogResult.None;
              wlFacade.Save(_sessionKey, suite);
              DialogResult = DialogResult.OK;
            }
            else
            {
                DialogResult = DialogResult.None;
            }
        }

        #endregion

        #region Private Methods

        private void setLabel()
        {
            Text = suite.ID == Guid.Empty ? String.Format(FORM_CAPTION, "Add New") : String.Format(FORM_CAPTION, "Edit Existing");

            lblHoleSize.Text = string.Format(LABEL_HOLE_SIZE, suite.BitSize.Unit.UnitName);
            lblDrilTotDepth.Text = string.Format(LABEL_DRIL_TOT_DEPTH, suite.DrillersDepth.Unit.UnitName);
            lblLogTotDepthMD.Text = string.Format(LABEL_LOG_TOT_DEPTHMD, suite.LoggersDepth.Unit.UnitName);
            lblLogTotDepthTVD.Text = string.Format(LABEL_LOG_TOT_DEPTHTVD, suite.LoggersTVDepth.Unit.UnitName);
            lblDrilShoeDepth.Text = string.Format(LABEL_DRIL_SHOE_DEPTH, suite.DrillersShoeDepth.Unit.UnitName);
            lblLogShoeDepth.Text = string.Format(LABEL_LOG_SHOE_DEPTH, suite.LoggersShoeDepth.Unit.UnitName);
            lblSeaTemp.Text = string.Format(LABEL_SEABED_TEMP, suite.SeaBedTemperature.Unit.UnitName);
            lblSurfTemp.Text = string.Format(LABEL_SURF_TEMP, suite.SurfaceTemperature.Unit.UnitName);
            lblMaxBht.Text = string.Format(LABEL_MAX_BHT_TEMP, suite.MaxBHTTemperature.Unit.UnitName);
            lblMaxBHTTempDepth.Text = string.Format(LABEL_MAX_BHT_TEMP_DEPTH, suite.MaxBHTDepth.Unit.UnitName);
            lblMaxDevDepth.Text = string.Format(LABEL_MAX_DEVIATION_DEPTH, suite.DeviationDepth.Unit.UnitName);
        }

        private void setUnitSystem(UnitSystem unitSystem)
        {
            UnitSetter us = new UnitSetter(unitSystem);
            us.SetUnits(suite);
        }

        private bool validateSuiteNumber()
        {
            if (String.IsNullOrEmpty(txtSuiteNo.Text.Trim()))
            {
                MessageBox.Show(String.Format(Resource.FieldEmptyWarning, "Suite Number"), Resource.DataEntryErrorCaption, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSuiteNo.Focus();
                return false;
            }

            return true;
        }

        private bool validateServiceCompany()
        {
            if (ucServiceCompany.ActiveRow == null && suite.ContractorTypeLink == null)
            {
                MessageBox.Show("Please Select Service Company !", Resource.DataEntryErrorCaption, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ucServiceCompany.Focus();
                return false;
            }

            suite.ContractorTypeLink = (ucServiceCompany.ActiveRow != null) ? (ContractorTypeLink)ucServiceCompany.ActiveRow.ListObject : suite.ContractorTypeLink;
            return true;
        }

        private void setControlsEditPermission(bool canEdit)
        {
            Text = canEdit ? Text : String.Format(FORM_CAPTION, "View");

            foreach (Control parentCtl in Controls)
            {
                if (parentCtl is GroupBox)
                {
                    foreach (Control ctl in parentCtl.Controls)
                    {
                        if (ctl is TextBox)
                        {
                            ((TextBox) ctl).ReadOnly = !canEdit;
                        }
                        else if (ctl is UltraCombo)
                        {
                            ((UltraCombo) ctl).ReadOnly = !canEdit;
                        }
                        else if (ctl is DateTimePicker)
                        {
                            ctl.Enabled = canEdit;
                        }
                    }
                }
            }

            btnServiceCompany.Visible = canEdit;
            btnOK.Enabled = canEdit;
        }

        #endregion

        private void btnServiceCompany_Click(object sender, EventArgs e)
        {
            ContractorView contractorView = ShowViewInWorkspace<ContractorView>(WorkspaceNames.ModalWindows, SetSmartPartInfo("Contractors", 751, 451));
            if (contractorView.DialogResult == DialogResult.OK)
            {
                SessionManager.GetInstance().CloseSession(_sessionKey);
                BindServiceCompany();
                if (contractorView.CurrentContractorTypeLink != null)
                    suite.ContractorTypeLink = contractorView.CurrentContractorTypeLink;
                
                SetContractorName();
            }
        }

        protected virtual TView ShowViewInWorkspace<TView>(string workspaceName, ISmartPartInfo smartPartInfo)
        {
            TView view = workItem.SmartParts.AddNew<TView>();
            workItem.Workspaces[workspaceName].Show(view, smartPartInfo);
            return view;
        }

        private ISmartPartInfo SetSmartPartInfo(string title, int width, int height)
        {
            WindowSmartPartInfo si = new WindowSmartPartInfo();
            si.MaximizeBox = false;
            si.MinimizeBox = false;
            si.Keys[WindowWorkspaceSetting.FormBorderStyle] = FormBorderStyle.FixedDialog;
            si.Keys[WindowWorkspaceSetting.ShowIcon] = false;
            si.Keys[WindowWorkspaceSetting.AutoSizeMode] = AutoSizeMode.GrowOnly;
            si.Modal = true;
            si.Title = title;
            si.Width = width;
            si.Height = height;

            return si;
        }
    }
}