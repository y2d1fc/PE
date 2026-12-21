using System;
using System.Windows.Forms;
using RWeb.Infrastructure.Interface;
using RWeb6.UI.Windows.Chart;
using RWeb6.BO.FormationPressure.GraphView;
using RWeb6.FW.Units;

namespace RWeb6.FormationPressure.UI
{
    public partial class PressureChartLineDialog : ChartLineDialog
    {
        #region Variable

        private const string  SAVE_MSG = "You are about to change the global unit preference for Pressure Gradients in the {0} unit system to {1}.";

        private Gradient gradient;
        private UnitPreference gradientUnitPref;
        private UnitSystem unitSystem;

        #endregion

        #region Constructor

        private PressureChartLineDialog(ChartLine line, Gradient gradient, UnitPreference gradientUnitPref)
            : base(line)
        {
            InitializeComponent();

            this.gradient = gradient;
            cboGradUnit.DataSource = PressureChartLine.GradientUnitPreference.UnitCategory.Units;

            this.gradientUnitPref = gradientUnitPref;

            cboGradUnit.SelectedIndexChanged +=cboGradUnit_SelectedIndexChanged;
        }

        #endregion

        #region Event Handler

        private void PressureChartLineDialog_Load(object sender, EventArgs e)
        {
            if (!DesignMode)
            {
                unitSystem = gradient.View.UnitSystem;
                txtGradValue.Text = Convert.ToString(Math.Round(gradient.GradientValue.GetValue().GetValueOrDefault(), 3));
                btnSetUnit.Enabled = (gradientUnitPref.GetUnit(unitSystem).UnitName != PressureChartLine.GradientUnitPreference.GetUnit(unitSystem).UnitName);
                cboGradUnit.SelectedIndex = cboGradUnit.FindStringExact(gradientUnitPref.GetUnit(unitSystem).UnitName);
                gboUnit.Text = string.Format("Unit Preference ({0})", unitSystem);
                
            }
        }

        private void cboGradUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            RWeb6.FW.Units.Unit gradientUnit = (RWeb6.FW.Units.Unit)cboGradUnit.SelectedItem;

            txtGradValue.Text = Convert.ToString(Math.Round(gradient.GradientValue.GetValue(gradientUnit).GetValueOrDefault(),3));

            btnSetUnit.Enabled = (gradientUnit.UnitName != PressureChartLine.GradientUnitPreference.GetUnit(unitSystem).UnitName);
        }

        private void btnSetUnit_Click(object sender, EventArgs e)
        {
            RWeb6.FW.Units.Unit newUnit = (RWeb6.FW.Units.Unit)cboGradUnit.SelectedItem;

            DialogResult dr = MessageBox.Show(string.Format(SAVE_MSG, unitSystem, newUnit.UnitName), "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

            if (dr == DialogResult.OK)
            {
                PressureChartLine.GradientUnitPreference.SetUnit(newUnit, unitSystem);
                UnitFactory.SaveUnitPreference(PressureChartLine.GradientUnitPreference);
                btnSetUnit.Enabled = false;
            }
        }

        #endregion

        #region Static Methods

        public static DialogResult ShowDialog(RWeb6.UI.Windows.Chart.ChartLine cl, Gradient gradient, UnitPreference gradientUnitPref)
        {
            initializeDialog(cl, gradient, gradientUnitPref);
            return dlg.ShowDialog();
        }

        private static void initializeDialog(RWeb6.UI.Windows.Chart.ChartLine cl, Gradient gradient, UnitPreference gradientUnitPref)
        {
            if (dlg == null)
            {
                dlg = new PressureChartLineDialog(cl, gradient, gradientUnitPref);
            }
            else
            {
                PressureChartLineDialog dialog = (PressureChartLineDialog)dlg;

                dialog.ReferenceString = gradient.Options;
                dialog.ChartLine = cl;
                dialog.gradient = gradient;
                dialog.gradientUnitPref = gradientUnitPref;
            }
        }

        #endregion

        #region Override Methods

        protected override void SaveData(Boolean pOption)
        {
            saveUnitPreference(pOption);
            base.SaveData(pOption);
        }

        #endregion

        #region Private Method

        private void saveUnitPreference(Boolean pOption)
        {
            gradient.GradientValue.Unit = (RWeb6.FW.Units.Unit)cboGradUnit.SelectedItem;
            //YFC 20140311
            if (pOption)
                gradient.Options = "Reference";
            else
                gradient.Options = null;

            //foreach (RWeb6.BO.FormationPressure.GraphView.GradientPoint gp in gradient.GradientPoints)
            //{
 
            //}

            gradientUnitPref.SetUnit(gradient.GradientValue.Unit, unitSystem);
            if(gradient.GradientValue.SIValue.HasValue)gradient.GradientValue.SetValue(Convert.ToDouble(txtGradValue.Text));
        }

        #endregion
    }
}