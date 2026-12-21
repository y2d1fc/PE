namespace RWeb6.UI.Windows.PressureExplorer
{
    partial class PressureChartForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.chartArrWorkspace1 = new RWeb6.UI.Windows.ChartWorkspace.ChartArrWorkspace();
            this.SuspendLayout();
            // 
            // chartArrWorkspace1
            // 
            this.chartArrWorkspace1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartArrWorkspace1.Location = new System.Drawing.Point(0, 0);
            this.chartArrWorkspace1.Name = "chartArrWorkspace1";
            this.chartArrWorkspace1.Size = new System.Drawing.Size(596, 446);
            this.chartArrWorkspace1.TabIndex = 0;
            // 
            // PressureChartForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(596, 446);
            this.Controls.Add(this.chartArrWorkspace1);
            this.KeyPreview = true;
            this.Name = "PressureChartForm";
            this.Text = "PressureChartForm";
            this.ResumeLayout(false);

        }

        #endregion

        private RWeb6.UI.Windows.ChartWorkspace.ChartArrWorkspace chartArrWorkspace1;

    }
}