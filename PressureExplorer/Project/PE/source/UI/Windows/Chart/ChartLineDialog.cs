using System;
using System.Windows.Forms;
using RWeb6.UI.Windows.Base;

namespace RWeb6.UI.Windows.Chart
{
    public partial class ChartLineDialog : FormDialogOKCancel
    {
        private ChartLine chartLine;
        private string referenceString;

        #region Constructors

        protected ChartLineDialog(ChartLine chartLine)
        {
            InitializeComponent();
            lineStyle.DataSource = Enum.GetNames(typeof(System.Drawing.Drawing2D.DashStyle));
            ChartLine = chartLine;
         
            displayData();
        }

        #endregion

        protected ChartLine ChartLine
        {
            get { return chartLine; }
            set
            {
                chartLine = value;
                showRSquared.Enabled = (chartLine is TrendLine);
                showEquation.Enabled = (chartLine is TrendLine);
                displayData();
            }
        }

        public string ReferenceString
        {
            get { return referenceString; }
            set { referenceString = value; }
        }

        

        private void displayData()
        {
            lineColor.Color = ChartDialog.translateColor(chartLine.Color); //YFC 20140505
            lineWidth.Value = chartLine.Width;
            lineStyle.SelectedItem = chartLine.Style.ToString();

            showGradient.Checked = (chartLine.LineDisplayAttributes & ChartLine.DisplayAttributes.ShowGradient) == ChartLine.DisplayAttributes.ShowGradient;
            showRSquared.Checked = (chartLine.LineDisplayAttributes & ChartLine.DisplayAttributes.ShowRSquared) == ChartLine.DisplayAttributes.ShowRSquared;
            showEquation.Checked = (chartLine.LineDisplayAttributes & ChartLine.DisplayAttributes.ShowEquation) == ChartLine.DisplayAttributes.ShowEquation;
            showLabel.Checked = (chartLine.LineDisplayAttributes & ChartLine.DisplayAttributes.ShowLabelText) == ChartLine.DisplayAttributes.ShowLabelText;
            //chkOption.Checked = (chartLine.LineDisplayAttributes & ChartLine.DisplayAttributes.ShowOption) == ChartLine.DisplayAttributes.ShowOption;

            if (referenceString == null)
                chkOption.Checked = false;
            else
                chkOption.Checked = true;



            label.Text = chartLine.LabelText;

            displayFont(chartLine.Annotation.Font.DrawingFont);
            showBorder.Checked = chartLine.Annotation.BorderVisible;
            borderColor.Color = ChartDialog.translateColor ( chartLine.Annotation.BorderColor);
            showBackground.Checked = !chartLine.Annotation.BackgroundTransparent;
            backgroundColor.Color = ChartDialog.translateColor ( chartLine.Annotation.BackColor);
            chkLegend.Checked = chartLine.ShowInLegend;
            chkVisible.Checked = chartLine.Visible;
            
        }

        protected virtual void SaveData(Boolean pOption)
        {
            chartLine.Color = lineColor.Color;
            chartLine.Width = (int)lineWidth.Value;
            chartLine.Style = (System.Drawing.Drawing2D.DashStyle)Enum.Parse(typeof(System.Drawing.Drawing2D.DashStyle), lineStyle.Text);

            ChartLine.DisplayAttributes displayAttributes = ChartLine.DisplayAttributes.None;
            if (showGradient.Checked)
                displayAttributes = displayAttributes | ChartLine.DisplayAttributes.ShowGradient;
            if (showRSquared.Checked)
                displayAttributes = displayAttributes | ChartLine.DisplayAttributes.ShowRSquared;
            if (showEquation.Checked)
                displayAttributes = displayAttributes | ChartLine.DisplayAttributes.ShowEquation;
            if (showLabel.Checked)
                displayAttributes = displayAttributes | ChartLine.DisplayAttributes.ShowLabelText;

            ////YFC 20140311
            //if (pOption )
            //    displayAttributes = displayAttributes | ChartLine.DisplayAttributes.ShowOption;

            ChartLine.LabelText = label.Text;

            chartLine.LineDisplayAttributes = displayAttributes;

            XYChart.SetChartFont(chartLine.Annotation.Font, fontDialog.Font);
            chartLine.Annotation.BackColor = backgroundColor.Color;
            chartLine.Annotation.BorderColor = borderColor.Color;
            chartLine.Annotation.BorderVisible = showBorder.Checked;
            chartLine.Annotation.BackgroundTransparent = !showBackground.Checked;

            chartLine.Annotation.Font.Color = fontDialog.Color; //ARS-Task6

            chartLine.ShowInLegend = chkLegend.Checked;
            chartLine.Visible = chkVisible.Checked;
        }


        private void displayFont(System.Drawing.Font f)
        {
            labelFont.Text = f.Name + ", " + f.SizeInPoints + "pt";
        }

        #region Static Utility

        protected static ChartLineDialog dlg;

        public static DialogResult ShowDialog(ChartLine cl)
        {
            initializeDialog(cl);
            return dlg.ShowDialog();
        }

        public static DialogResult ShowDialog(ChartLine cl, IWin32Window owner)
        {
            initializeDialog(cl);
            return dlg.ShowDialog(owner);
        }

        private static void initializeDialog(ChartLine cl)
        {
            if (dlg == null)
            {

                dlg = new ChartLineDialog(cl);
            }
            else
            {
                dlg.ChartLine = cl;
            }
        }

        #endregion

        private void showBorder_CheckedChanged(object sender, EventArgs e)
        {
            borderColor.ReadOnly = !showBorder.Checked;
        }

        private void showBackground_CheckedChanged(object sender, EventArgs e)
        {
            backgroundColor.ReadOnly = !showBackground.Checked;
        }

        private void showLabel_CheckedChanged(object sender, EventArgs e)
        {
            label.ReadOnly = !showLabel.Checked;
            labelFont.ReadOnly = !showLabel.Checked;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            Boolean bOption = false;
            if (chkOption.Checked)
                bOption = true;

            SaveData(bOption);
            DialogResult = DialogResult.OK;
        }

        private void labelFont_EditorButtonClick(object sender, Infragistics.Win.UltraWinEditors.EditorButtonEventArgs e)
        {
            // Display font dialog
            fontDialog.Font = chartLine.Annotation.Font.DrawingFont;

            fontDialog.ShowColor = true;    //ARS-Task6

            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                displayFont(fontDialog.Font);
            }
        }
    }
}