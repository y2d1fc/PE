using System;
using System.ComponentModel;
using System.Windows.Forms;
using RWeb.Infrastructure.Interface;
using RWeb6.BO.Wireline;

using RWeb6.FW.Units;
using RWeb6.UI.Windows.Base;

namespace RWeb.Wireline.UI
{
    public partial class WirelineRunForm : FormDialogOKCancel
    {
        #region Private members

        private readonly WirelineFacade facade = new WirelineFacade();
        private readonly WirelineRun wirelineRun;
        private readonly UnitSystem unitSystem;

        private const string LABEL_RFD = "Repeat From Depth ({0}):";
        private const string LABEL_RTD = "Repeat To Depth ({0}):";
        private const string LABEL_MAXBHT = "Max BHT ({0}):";
        private const string LABEL_MAXBHT_DEPTH = "Max BHT Depth ({0}):";
        private const string FORM_NAME = "Logging Run";

        //Session Key for this Dialog
        private readonly string _sessionKey = Guid.NewGuid().ToString();

        #endregion

        #region Events & delegates

        public delegate void RunColorChangedEventHandler(WirelineRun wirelineRun);
        public event RunColorChangedEventHandler RunColorChanged;

        #endregion

        #region Constructor

        private WirelineRunForm()
        {
            InitializeComponent();
        }

        public WirelineRunForm(WirelineRun run, UnitSystem unitSystem)
            : this()
        {
            wirelineRun = run.ID.Equals(Guid.Empty) ? run : facade.GetWirelineRunByID(_sessionKey, run.ID);

            this.unitSystem = unitSystem;

            setUnitSystem(this.unitSystem);
            setBindingSource();
            setLabel();
        }

        #endregion

        #region Event handler

        private void WirelineRunForm_Load(object sender, EventArgs e)
        {
            if (!DesignMode)
            {
                setControlsEditPermission(facade.HasSavePermission(_sessionKey, wirelineRun));
                getRunColor();
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(txtRunNumber.Text.Trim()))
            {
                MessageBox.Show(String.Format(Resource.FieldEmptyWarning, "Run Number"), Resource.DataEntryErrorCaption, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRunNumber.Focus();
                DialogResult = DialogResult.None;
            }
            else
            {
                if (cboMudCheckedDate.SelectedItem != null)
                {
                    wirelineRun.WirelineMud = (WirelineMud)cboMudCheckedDate.SelectedItem;
                }

                  DialogResult = DialogResult.None;
                  facade.Save(_sessionKey, wirelineRun);
                  setRunColor();
                  DialogResult = DialogResult.OK;

                if (RunColorChanged != null)
                    RunColorChanged(wirelineRun);
            }
        }

        private void QtyBaseTextBox_Validating(object sender, CancelEventArgs e)
        {
            Control txtQtyBase = sender as Control;
            FormUtility.ValidateQtyBaseValue(txtQtyBase);
        }

        #endregion

        #region Private methods

        private void setBindingSource()
        {
            bindingSourceWirelineRun.DataSource = wirelineRun;

            if (wirelineRun.WirelineSuite.WirelineMuds.Count > 0)
            {
                cboMudCheckedDate.DataSource = wirelineRun.WirelineSuite.WirelineMuds;
                cboMudCheckedDate.DisplayMember = "MudCheckedDate";
                cboMudCheckedDate.SelectedItem = wirelineRun.WirelineMud;
            }
            else
            {
                cboMudCheckedDate.Enabled = false;
            }
        }

        private void setLabel()
        {
            Text = wirelineRun.ID == Guid.Empty ? String.Format(Resource.NewDataFormCaption, FORM_NAME) : String.Format(Resource.EditDataFormCaption, FORM_NAME);

            lblRFD.Text = string.Format(LABEL_RFD, wirelineRun.RepeatFromDepth.Unit.UnitName);
            lblRTD.Text = string.Format(LABEL_RTD, wirelineRun.RepeatToDepth.Unit.UnitName);
            lblMaxBHT.Text = string.Format(LABEL_MAXBHT, wirelineRun.MaxBHT.Unit.UnitName);
            lblMaxBHTDepth.Text = string.Format(LABEL_MAXBHT_DEPTH, wirelineRun.MaxBHTDepth.Unit.UnitName);
        }

        private void setControlsEditPermission(bool canEdit)
        {
            Text = canEdit ? Text : String.Concat("View ", FORM_NAME);

            foreach (Control parentCtl in Controls)
            {
                if (parentCtl is GroupBox)
                {
                    foreach (Control ctl in parentCtl.Controls)
                    {
                        if (ctl is TextBox)
                        {
                            ((TextBox)ctl).ReadOnly = !canEdit;
                        }
                        else if (ctl is DateTimePicker || ctl is ComboBox)
                        {
                            ctl.Enabled = canEdit;
                        }
                    }
                }
            }

            btnOK.Enabled = canEdit;
        }

        private void setRunColor()
        {
            //SeriesColor.SaveColor(wirelineRun.ID, ultraColorPicker.Color);            
        }

        private void setUnitSystem(UnitSystem unitSystem)
        {
            UnitSetter us = new UnitSetter(unitSystem);
            us.SetUnits(wirelineRun);
        }

        private void getRunColor()
        {
            //ultraColorPicker.Color = SeriesColor.GetColor(wirelineRun.ID);
        }

        #endregion
    }
}