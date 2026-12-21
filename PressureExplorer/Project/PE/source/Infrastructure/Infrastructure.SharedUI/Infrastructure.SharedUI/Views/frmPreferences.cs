using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using RWeb6.UI.Windows.Base;
using RWeb.Infrastructure.Security.RWeb6Security;

namespace RWeb.Infrastructure.SharedUI.Views
{
    /// <summary>
    /// Preferences to keep user's default values
    /// Data will be saved in .adtg file
    /// 
    /// //ARS-20150430
    /// </summary>
    public partial class frmPreferences : FormDialogOKCancel
    {
        public frmPreferences()
        {
            InitializeComponent();
            this.Load += new EventHandler(frmPreferences_Load);
        }

        void frmPreferences_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            loadValues();
        }

        const string PRESSURE_X_AXIS_LABEL = "PRESSURE_X_AXIS_LABEL";
        const string MOBILITY_X_AXIS_LABEL = "MOBILITY_X_AXIS_LABEL";
        const string Y_AXIS_LABEL = "Y_AXIS_LABEL";

        void loadValues()
        {
            //Axis Label

            //Pressure View
            txtXLabelPressure.Text = RWeb5Setting.GetPreferenceSetting(PRESSURE_X_AXIS_LABEL);
            txtYLabel.Text = RWeb5Setting.GetPreferenceSetting(Y_AXIS_LABEL);

            //Mobility View
            txtXLabelMobility.Text = RWeb5Setting.GetPreferenceSetting(MOBILITY_X_AXIS_LABEL);
        }

        bool saveValues()
        {
            //Axis Label

            //Pressure View
            RWeb5Setting.SetPreferenceSetting(PRESSURE_X_AXIS_LABEL, txtXLabelPressure.Text.Trim());
            RWeb5Setting.SetPreferenceSetting(Y_AXIS_LABEL, txtYLabel.Text.Trim());

            //Mobility View
            RWeb5Setting.SetPreferenceSetting(MOBILITY_X_AXIS_LABEL, txtXLabelMobility.Text.Trim());

            return true;
        }

        bool validateValues()
        {
            return true;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (validateValues())
            {
                saveValues();
                this.Close();
            }
        }
               
    }
}