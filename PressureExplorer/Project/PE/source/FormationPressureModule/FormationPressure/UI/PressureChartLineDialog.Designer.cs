namespace RWeb6.FormationPressure.UI
{
    partial class PressureChartLineDialog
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
            this.gboUnit = new System.Windows.Forms.GroupBox();
            this.btnSetUnit = new System.Windows.Forms.Button();
            this.txtGradValue = new System.Windows.Forms.TextBox();
            this.cboGradUnit = new System.Windows.Forms.ComboBox();
            this.lblGradUnit = new System.Windows.Forms.Label();
            this.gboUnit.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(201, 406);
            this.btnOK.TabIndex = 7;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(282, 406);
            this.btnCancel.TabIndex = 8;
            // 
            // gboUnit
            // 
            this.gboUnit.Controls.Add(this.btnSetUnit);
            this.gboUnit.Controls.Add(this.txtGradValue);
            this.gboUnit.Controls.Add(this.cboGradUnit);
            this.gboUnit.Controls.Add(this.lblGradUnit);
            this.gboUnit.Location = new System.Drawing.Point(15, 345);
            this.gboUnit.Name = "gboUnit";
            this.gboUnit.Size = new System.Drawing.Size(342, 54);
            this.gboUnit.TabIndex = 6;
            this.gboUnit.TabStop = false;
            this.gboUnit.Text = "Unit Preference";
            // 
            // btnSetUnit
            // 
            this.btnSetUnit.AutoSize = true;
            this.btnSetUnit.Location = new System.Drawing.Point(246, 19);
            this.btnSetUnit.Name = "btnSetUnit";
            this.btnSetUnit.Size = new System.Drawing.Size(86, 23);
            this.btnSetUnit.TabIndex = 2;
            this.btnSetUnit.Text = "Set As &Default";
            this.btnSetUnit.UseVisualStyleBackColor = true;
            this.btnSetUnit.Click += new System.EventHandler(this.btnSetUnit_Click);
            // 
            // txtGradValue
            // 
            this.txtGradValue.BackColor = System.Drawing.Color.White;
            this.txtGradValue.Location = new System.Drawing.Point(75, 20);
            this.txtGradValue.Name = "txtGradValue";
            this.txtGradValue.ReadOnly = true;
            this.txtGradValue.Size = new System.Drawing.Size(88, 21);
            this.txtGradValue.TabIndex = 0;
            // 
            // cboGradUnit
            // 
            this.cboGradUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGradUnit.FormattingEnabled = true;
            this.cboGradUnit.Location = new System.Drawing.Point(169, 20);
            this.cboGradUnit.Name = "cboGradUnit";
            this.cboGradUnit.Size = new System.Drawing.Size(70, 21);
            this.cboGradUnit.TabIndex = 1;
            // 
            // lblGradUnit
            // 
            this.lblGradUnit.AutoSize = true;
            this.lblGradUnit.Location = new System.Drawing.Point(16, 24);
            this.lblGradUnit.Name = "lblGradUnit";
            this.lblGradUnit.Size = new System.Drawing.Size(52, 13);
            this.lblGradUnit.TabIndex = 0;
            this.lblGradUnit.Text = "Gradient:";
            // 
            // PressureChartLineDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(370, 438);
            this.Controls.Add(this.gboUnit);
            this.Name = "PressureChartLineDialog";
            this.Text = "Gradient Properties";
            this.Load += new System.EventHandler(this.PressureChartLineDialog_Load);
            this.Controls.SetChildIndex(this.gboUnit, 0);
            this.Controls.SetChildIndex(this.btnOK, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.gboUnit.ResumeLayout(false);
            this.gboUnit.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gboUnit;
        private System.Windows.Forms.ComboBox cboGradUnit;
        private System.Windows.Forms.Label lblGradUnit;
        private System.Windows.Forms.TextBox txtGradValue;
        private System.Windows.Forms.Button btnSetUnit;
    }
}