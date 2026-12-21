using System;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using RWeb6.UI.Windows.Base;

namespace RWeb.PressureExplorer.Mobility.UI
{
    public partial class MobilityChartDialog : FormDialogOKCancel
    {
        private static MobilityChartDialog dlg;
        private MobilityView mobilityChart;

        private const string LABEL_LOGARITHMICBASE = "Logarithmic Base:";
        private const string LABEL_XAXIS_MINIMUM = "Minimum ({0}):";
        private const string LABEL_XAXIS_MAXIMUM = "Maximum ({0}):";

        public MobilityChartDialog()
        {
            InitializeComponent();
        }

        protected MobilityChartDialog(MobilityView mobilityView)
        {
            InitializeComponent();
            MobilityChart = mobilityView;
            DisplayData();
        }

        public MobilityView MobilityChart
        {
            get { return mobilityChart; }
            set { mobilityChart = value; }
        }

        public static DialogResult ShowDialog(MobilityView mobilityView)
        {
            if (dlg == null || !(dlg.MobilityChart.Equals(mobilityView)))
            {
                if (dlg != null) dlg.Dispose();

                dlg = new MobilityChartDialog(mobilityView);
            }
            else
            {
                dlg.MobilityChart = mobilityView;
            }

            return dlg.ShowDialog();
        }

        private void DisplayData()
        {
            lblXAxisMinimum.Text = string.Format(LABEL_XAXIS_MINIMUM, MobilityChart.MobilityUnit);
            lblXAxisMaximum.Text = string.Format(LABEL_XAXIS_MAXIMUM, MobilityChart.MobilityUnit);
            lblXAxisLogarithmicBase.Text = string.Format(LABEL_LOGARITHMICBASE);

            txtXAxisMin.Value = MobilityChart.DepthChart.XAxis.Minimum;
            txtXAxisMax.Value = MobilityChart.DepthChart.XAxis.Maximum;
            txtLogarithmicBase.Value = MobilityChart.DepthChart.XAxis.LogarithmicBase;

            string[] styles = Enum.GetNames(typeof(DashStyle));
            xAxisMajorStyle.DataSource = styles.Clone();
            xAxisMinorStyle.DataSource = styles.Clone();

            showXMajorGrid.Checked = MobilityChart.DepthChart.XAxis.MajorGridLinesVisible;
            xAxisMajorColor.Color = MobilityChart.DepthChart.XAxis.MajorGridLinesColor;
            xAxisMajorStyle.SelectedText = MobilityChart.DepthChart.XAxis.MajorGridLinesStyle.ToString();
            showXMinorGrid.Checked = MobilityChart.DepthChart.XAxis.MinorGridLinesVisible;
            xAxisMinorColor.Color = MobilityChart.DepthChart.XAxis.MinorGridLinesColor;
            xAxisMinorStyle.SelectedText = MobilityChart.DepthChart.XAxis.MinorGridLinesStyle.ToString();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            MobilityChart.DepthChart.XAxis.Minimum = (double)txtXAxisMin.Value;
            MobilityChart.DepthChart.XAxis.Maximum = (double)txtXAxisMax.Value;
            MobilityChart.DepthChart.XAxis.MinorTickCount = (int) txtAxisTickCount.Value;
            MobilityChart.DepthChart.XAxis.LogarithmicBase = (int) txtLogarithmicBase.Value;

            MobilityChart.DepthChart.XAxis.MajorGridLinesVisible = showXMajorGrid.Checked;
            MobilityChart.DepthChart.XAxis.MajorGridLinesColor = xAxisMajorColor.Color;
            MobilityChart.DepthChart.XAxis.MajorGridLinesStyle = (DashStyle)Enum.Parse(typeof(DashStyle), xAxisMajorStyle.SelectedValue.ToString());
            MobilityChart.DepthChart.XAxis.MinorGridLinesVisible = showXMinorGrid.Checked;
            MobilityChart.DepthChart.XAxis.MinorGridLinesColor = xAxisMinorColor.Color;
            MobilityChart.DepthChart.XAxis.MinorGridLinesStyle = (DashStyle)Enum.Parse(typeof(DashStyle), xAxisMinorStyle.SelectedValue.ToString());

            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}