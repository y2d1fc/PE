using System;
using System.Drawing;
using System.Windows.Forms;
using RWeb6.BO.Wireline;
using RWeb6.BO.FormationPressure;
using RWeb6.UI.Windows.Base;

namespace RWeb6.FormationPressure.UI
{
    /// <summary>
    /// Gradient Confirmation Dialog.
    /// </summary>
    public partial class GradientConfirmationDialog : FormDialogOKCancel
    {
        #region Variables

        private PressureChartTrendLine line;
        private const string TEMPLATE = "You are about to remove {0}.\nWhat do you want to do with the gradient line?";
        private static readonly string messageRun = string.Format(TEMPLATE, "Run {0}. This Run contains a data series\nthat has points fitted to gradient line {1}");
        private static readonly string messageSeries = string.Format(TEMPLATE, "{0} series type.\nThis series type has points fitted to gradient line {1}");
        private static readonly string messageData = string.Format(TEMPLATE, "Pretest Data number {0}.\nThis Pretest Data has points fitted to gradient line {1}");

        #endregion

        #region Constructors

        private GradientConfirmationDialog(PressureChartTrendLine line, bool enableRecalculateButton)
        {
            InitializeComponent();
            btnRecGradient.Enabled = enableRecalculateButton;
            pbQuestion.Image = SystemIcons.Question.ToBitmap();
            this.line = line;
            AutoSize = true;
        }

        public static DialogResult ShowDialog(WirelineRun run, PressureChartTrendLine line, bool enableRecalculateButton)
        {
            using (GradientConfirmationDialog dialog = new GradientConfirmationDialog(line, enableRecalculateButton))
            {
                dialog.lblText.Text = string.Format(messageRun, run, line);
                return dialog.ShowDialog();
            }
        }

        public static DialogResult ShowDialog(PressureDepthSeriesType seriesType, PressureChartTrendLine line, bool enableRecalculateButton)
        {
            using (GradientConfirmationDialog dialog = new GradientConfirmationDialog(line, enableRecalculateButton))
            {            
                dialog.lblText.Text = string.Format(messageSeries, FormatSeriesTypeName(seriesType), line);
                return dialog.ShowDialog();
            }
        }

        public static DialogResult ShowDialog(FormationPressureData data, PressureChartTrendLine line, bool enableRecalculateButton)
        {
            using (GradientConfirmationDialog dialog = new GradientConfirmationDialog(line, enableRecalculateButton))
            {
                dialog.lblText.Text = string.Format(messageData, data.PretestNumber, line);
                return dialog.ShowDialog();
            }
        }

        #endregion

        #region Private Methods

        private static string FormatSeriesTypeName(PressureDepthSeriesType pressureDepthSeriesType)
        {
            string seriesTypeName;

            switch (pressureDepthSeriesType)
            {
                case PressureDepthSeriesType.FISP:
                    seriesTypeName = "FISP";
                    break;
                case PressureDepthSeriesType.HydrostaticAfter:
                    seriesTypeName = "Hydrostatic After";
                    break;
                case PressureDepthSeriesType.HydrostaticBefore:
                    seriesTypeName = "Hydrostatic Before";
                    break;
                case PressureDepthSeriesType.ISIP:
                    seriesTypeName = "ISIP";
                    break;
                case PressureDepthSeriesType.MinimumPressurePsia:
                    seriesTypeName = "Minimum Pressure Psia";
                    break;
                case PressureDepthSeriesType.Outlier:
                    seriesTypeName = "Outlier";
                    break;
                default:
                    seriesTypeName = "None";
                    break;
            }

            return seriesTypeName;
        }

        #endregion

        #region Event Handler

        private void btnRecGradient_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Yes;
        }

        #endregion
    }
}