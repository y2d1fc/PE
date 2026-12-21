using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using RWeb.Infrastructure.Interface;
using RWeb6.BO.Wireline;

using RWeb6.FW.Units;
using RWeb6.UI.Windows.Base;

namespace RWeb.Wireline.UI
{
    public partial class ToolDataForm : FormDialogOKCancel
    {
        private readonly WirelineFacade facade = new WirelineFacade();
        private readonly WirelineRun wirelineRun;
        private readonly WirelineTool wirelineTool;
        private readonly string _sessionKey = Guid.NewGuid().ToString();
        private readonly UnitSystem unitSystem;

        private const string FORM_NAME = "Tool Data";

        public ToolDataForm()
        {
            InitializeComponent();
        }

        public ToolDataForm(WirelineTool tool, WirelineRun run, UnitSystem unitSystem)
            : this()
        {
            wirelineTool = tool.ID.Equals(Guid.Empty) ? tool : facade.GetWirelineToolByID(_sessionKey, tool.ID);
            wirelineRun = run;
            wirelineTool.WirelineRun = wirelineRun;

            this.unitSystem = unitSystem;

            setUnitSystem(this.unitSystem);
            setBindingSource();
            setLabel();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(txtToolType.Text.Trim()))
            {
                MessageBox.Show(String.Format(Resource.FieldEmptyWarning, "Tool Type"), Resource.DataEntryErrorCaption, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtToolType.Focus();
                DialogResult = DialogResult.None;
            }
            else
            {
                DialogResult = DialogResult.None;
                facade.Save(_sessionKey, wirelineTool);
                DialogResult = DialogResult.OK;
            }
        }

        private void ToolDataForm_Load(object sender, EventArgs e)
        {
            if (!DesignMode)
            {
                setControlsEditPermission(facade.HasSavePermission(_sessionKey, wirelineTool));
            }
        }

        private void QtyBaseTextBox_Validating(object sender, CancelEventArgs e)
        {
            Control txtQtyBase = sender as Control;
            FormUtility.ValidateQtyBaseValue(txtProbeDiameter);
        }

        private void setBindingSource()
        {
            bindingWirelineToolData.DataSource = wirelineTool;
            wirelineSuiteBindingSource.DataSource = wirelineRun.WirelineSuite;
            wirelineRunBindingSource.DataSource = wirelineRun;

        }

        private void setLabel()
        {
            Text = wirelineTool.ID == Guid.Empty ? String.Format(Resource.NewDataFormCaption, FORM_NAME) : String.Format(Resource.EditDataFormCaption, FORM_NAME);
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

        private void setUnitSystem(UnitSystem unitSystem)
        {
            UnitSetter us = new UnitSetter(unitSystem);
            us.SetUnits(wirelineTool);
        }
        
    }
}