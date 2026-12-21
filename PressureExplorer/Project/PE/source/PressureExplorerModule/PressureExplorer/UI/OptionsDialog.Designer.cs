namespace RWeb6.UI.Windows.PressureExplorer
{
    partial class OptionsDialog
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
            this.groupChart = new System.Windows.Forms.GroupBox();
            this.ultraColorPicker2 = new Infragistics.Win.UltraWinEditors.UltraColorPicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.ultraColorPicker1 = new Infragistics.Win.UltraWinEditors.UltraColorPicker();
            this.groupChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ultraColorPicker2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ultraColorPicker1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnApply
            // 
            this.btnApply.Location = new System.Drawing.Point(499, 293);
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(333, 293);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(415, 293);
            // 
            // groupChart
            // 
            this.groupChart.Controls.Add(this.ultraColorPicker2);
            this.groupChart.Controls.Add(this.label2);
            this.groupChart.Controls.Add(this.label1);
            this.groupChart.Controls.Add(this.ultraColorPicker1);
            this.groupChart.Location = new System.Drawing.Point(30, 124);
            this.groupChart.Name = "groupChart";
            this.groupChart.Size = new System.Drawing.Size(521, 129);
            this.groupChart.TabIndex = 2;
            this.groupChart.TabStop = false;
            this.groupChart.Text = "Chart";
            // 
            // ultraColorPicker2
            // 
            this.ultraColorPicker2.Location = new System.Drawing.Point(143, 50);
            this.ultraColorPicker2.Name = "ultraColorPicker2";
            this.ultraColorPicker2.Size = new System.Drawing.Size(138, 22);
            this.ultraColorPicker2.TabIndex = 3;
            this.ultraColorPicker2.Text = "Control";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 53);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Callout Color:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Intercept Mark Color:";
            // 
            // ultraColorPicker1
            // 
            this.ultraColorPicker1.Location = new System.Drawing.Point(143, 20);
            this.ultraColorPicker1.Name = "ultraColorPicker1";
            this.ultraColorPicker1.Size = new System.Drawing.Size(138, 22);
            this.ultraColorPicker1.TabIndex = 0;
            this.ultraColorPicker1.Text = "Control";
            // 
            // OptionsDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(582, 325);
            this.Controls.Add(this.groupChart);
            this.Name = "OptionsDialog";
            this.Text = "Options";
            this.Controls.SetChildIndex(this.groupChart, 0);
            this.Controls.SetChildIndex(this.btnApply, 0);
            this.Controls.SetChildIndex(this.btnOK, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.groupChart.ResumeLayout(false);
            this.groupChart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ultraColorPicker2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ultraColorPicker1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupChart;
        private Infragistics.Win.UltraWinEditors.UltraColorPicker ultraColorPicker1;
        private System.Windows.Forms.Label label1;
        private Infragistics.Win.UltraWinEditors.UltraColorPicker ultraColorPicker2;
        private System.Windows.Forms.Label label2;
    }
}