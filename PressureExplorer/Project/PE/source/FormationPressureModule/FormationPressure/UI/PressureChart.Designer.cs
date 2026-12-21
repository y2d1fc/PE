namespace RWeb6.FormationPressure.UI
{
    partial class PressureChart
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // PressureChart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Name = "PressureChart";
            this.ChartControlRemoving += new RWeb6.UI.Windows.Chart.XYChart.ControlEventHandler(this.PressureChart_ChartControlRemoving);
            this.Zoomed += new RWeb6.UI.Windows.Chart.XYChart.ZoomEventHandler(this.PressureChart_Zoomed);
            this.RestoreView += new RWeb6.UI.Windows.Chart.XYChart.RestoreViewEventHandler(this.PressureChart_RestoreView);
            this.ResumeLayout(false);

        }

        #endregion

    }
}