using System;
using System.Drawing;
using System.Windows.Forms;
using RWeb6.UI.Windows.Base;

namespace RWeb6.UI.Windows.Chart
{
    /// <summary>
    /// Represents a dialog for ChartText properties.
    /// </summary>
    public partial class ChartTextDialog : FormDialogOKCancel
    {
        #region Variable

        private ChartText chartText;
        
        #endregion

        #region Constructor

        private ChartTextDialog(ChartText ct)
        {
            InitializeComponent();
            chartText = ct;
            bindingSource.Add(ct);
            displayData();
        }

        #endregion

        #region Accessors

        public ChartText ChartText
        {
            get { return chartText; }
            set 
            {
                bindingSource.Clear();
                chartText = value;
                bindingSource.Add(value);
                displayData();
            }
        }

        #endregion

        #region Form event handler

        private void ChartTextDialog_Load(object sender, EventArgs e)
        {
            displayFont(chartText.Font.DrawingFont);
        }

        #endregion

        #region Controls event handler

        private void btnOK_Click(object sender, EventArgs e)
        {
            saveData();
            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void ultraTextEditor1_EditorButtonClick(object sender, Infragistics.Win.UltraWinEditors.EditorButtonEventArgs e)
        {
            // Display font dialog
            fontDialog.Font = chartText.Font.DrawingFont;
            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                displayFont(fontDialog.Font);
            }
        }

        #endregion     

        #region Static Utility

        private static ChartTextDialog dlg;

        public static DialogResult ShowDialog(ChartText ct)
        {
            initializeDialog(ct);
            return dlg.ShowDialog();
        }

        public static DialogResult ShowDialog(ChartText ct, IWin32Window owner)
        {
            initializeDialog(ct);
            return dlg.ShowDialog(owner);
        }

        private static void initializeDialog(ChartText ct)
        {
            if (dlg == null)
            {
                dlg = new ChartTextDialog(ct);
            }
            else
            {
                dlg.ChartText = ct;
            }
        }

        #endregion

        #region Utility

        private void displayData()
        {
            txtText.Text = chartText.Text;
            displayFont(chartText.Font.DrawingFont);
            borderColor.Color = chartText.BorderColor;
            backgroundColor.Color = chartText.BackColor;
            chkBorderVisible.Checked = chartText.BorderVisible;
            chkTransparent.Checked = !chartText.BackgroundTransparent;
        }

        private void saveData()
        {
            chartText.Text = txtText.Text;
            XYChart.SetChartFont(chartText.Font, fontDialog.Font);
            chartText.Font.Color = fontDialog.Color;
            chartText.BorderColor = borderColor.Color;
            chartText.BackColor = backgroundColor.Color;
            chartText.BorderVisible = chkBorderVisible.Checked;
            chartText.BackgroundTransparent = !chkTransparent.Checked;
        }

        private void displayFont(Font f)
        {
            ultraTextEditor1.Text = f.Name + ", " + f.SizeInPoints + "pt";
        }

        #endregion

        private void chkBorderVisible_CheckedChanged(object sender, EventArgs e)
        {
            borderColor.ReadOnly = !chkBorderVisible.Checked;
        }

        private void chkTransparent_CheckedChanged(object sender, EventArgs e)
        {
            backgroundColor.ReadOnly = !chkTransparent.Checked;
        }

    }
}