using System;
using System.ComponentModel;
using System.Windows.Forms;
using RWeb6.FormationPressure.UI;


namespace RWeb.PressureExplorer.UI
{
    internal partial class PotentialModeDialog : Form
    {
        private PressureChart pressureChart;

        internal PotentialModeDialog(PressureChart chart)
        {
            InitializeComponent();
            PressureChart = chart;

        }

        internal PotentialModeDialog() : this(null) { }


        private void rebind()
        {
            //if (pressureChart.PotentialMode)
            //    btnPotentialMode.Text = "Turn off potential mode";
            //else
            //    btnPotentialMode.Text = "Turn on potential mode";

            lblPotentialGradient.Text =
                string.Format("Potential Gradient({0}/{1}) :", PressureChart.XAxis.Unit, PressureChart.YAxis.Unit);

            lblElevation.Text = string.Format("Elevation ({0}):", pressureChart.YAxis.Unit);
            txtPotentialGradient.Text = pressureChart.PotentialGradient.GetValue().ToString();
            txtPotentialGradientOffset.Text = pressureChart.PotentialGradientDepthOffset.GetValue().ToString();

        }

        #region properties

        public PressureChart PressureChart
        {
            get { return pressureChart; }
            set
            {
                if (pressureChart == value)
                    return;

                // unregister the event handler with the previous pressureChart
                if (pressureChart != null)
                {
                    pressureChart.PropertyChanged -= new PropertyChangedEventHandler(pressureChart_PropertyChanged);
                    pressureChart.PotentialGradientDepthOffset.ValueChanged -= new RWeb6.FW.Units.QtyBase.ValueChangedEventHandler(pressureChartPotentialPropertyValueChanged);
                    pressureChart.PotentialGradient.ValueChanged -= new RWeb6.FW.Units.QtyBase.ValueChangedEventHandler(pressureChartPotentialPropertyValueChanged);
                    PressureChart.PotentialGradient.UnitChanged -= new RWeb6.FW.Units.QtyBase.UnitChangedEventHandler(PropertyUnitChanged);
                    PressureChart.PotentialGradientDepthOffset.UnitChanged -= new RWeb6.FW.Units.QtyBase.UnitChangedEventHandler(PropertyUnitChanged);
                }

                //register the event of the new pressureChart
                if (value != null)
                {
                    pressureChart = value;
                    pressureChart.PropertyChanged += new PropertyChangedEventHandler(pressureChart_PropertyChanged);
                    pressureChart.PotentialGradientDepthOffset.ValueChanged += new RWeb6.FW.Units.QtyBase.ValueChangedEventHandler(pressureChartPotentialPropertyValueChanged);
                    PressureChart.PotentialGradientDepthOffset.UnitChanged += new RWeb6.FW.Units.QtyBase.UnitChangedEventHandler(PropertyUnitChanged);
                    pressureChart.PotentialGradient.ValueChanged += new RWeb6.FW.Units.QtyBase.ValueChangedEventHandler(pressureChartPotentialPropertyValueChanged);
                    PressureChart.PotentialGradient.UnitChanged += new RWeb6.FW.Units.QtyBase.UnitChangedEventHandler(PropertyUnitChanged);

                    rebind();
                }
                else
                    pressureChart = null;

            }
        }

        // TODO: end up using event handlers, error prone and reduce readability and hard to debug!!!
        // TODO: make QuantityBase class immutable and become a struct?? more efficient and elegant
        // (no need to listen property change event, value changed event and unit change event!!!!)
        void PropertyUnitChanged(object sender, RWeb6.FW.Units.UnitChangedEventArgs e)
        {
            rebind();
        }

        void pressureChartPotentialPropertyValueChanged(object sender, RWeb6.FW.Units.ValueChangedEventArgs e)
        {
            rebind();
        }


        #endregion

        #region event handlers

        private void ultraButton1_Click(object sender, EventArgs e)
        {
            if (pressureChart == null)
                return;

            double pg;
            double elevation;
            try
            {
                pg = double.Parse(txtPotentialGradient.Text);
                elevation = double.Parse(txtPotentialGradientOffset.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("please input a number", "wrong format", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                //do nothing and then return
                return;
            }

            pressureChart.PotentialGradient.SetValue(pg);
            pressureChart.PotentialGradientDepthOffset.SetValue(elevation);
            //pressureChart.PotentialMode = !pressureChart.PotentialMode;

            Close();
        }

        private void PotentialModePanel_Load(object sender, EventArgs e)
        {

        }

        void pressureChart_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            // only handle protentialMode related properties
            if (e.PropertyName == "PotentialMode" ||
                e.PropertyName == "PotentialGradient" ||
                e.PropertyName == "PotentialGradientDepthOffset")
            {
                rebind();
            }
        }

        #endregion

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }




    }
}