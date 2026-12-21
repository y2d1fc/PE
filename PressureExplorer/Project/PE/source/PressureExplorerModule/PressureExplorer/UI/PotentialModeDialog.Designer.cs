namespace RWeb.PressureExplorer.UI
{
    partial class PotentialModeDialog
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
            this.txtPotentialGradient = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.txtPotentialGradientOffset = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.btnPotentialMode = new Infragistics.Win.Misc.UltraButton();
            this.lblPotentialGradient = new Infragistics.Win.Misc.UltraLabel();
            this.lblElevation = new Infragistics.Win.Misc.UltraLabel();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.txtPotentialGradient)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPotentialGradientOffset)).BeginInit();
            this.SuspendLayout();
            // 
            // txtPotentialGradient
            // 
            this.txtPotentialGradient.Location = new System.Drawing.Point(135, 15);
            this.txtPotentialGradient.Name = "txtPotentialGradient";
            this.txtPotentialGradient.Size = new System.Drawing.Size(136, 21);
            this.txtPotentialGradient.TabIndex = 0;
            // 
            // txtPotentialGradientOffset
            // 
            this.txtPotentialGradientOffset.Location = new System.Drawing.Point(135, 58);
            this.txtPotentialGradientOffset.Name = "txtPotentialGradientOffset";
            this.txtPotentialGradientOffset.Size = new System.Drawing.Size(136, 21);
            this.txtPotentialGradientOffset.TabIndex = 1;
            // 
            // btnPotentialMode
            // 
            this.btnPotentialMode.Location = new System.Drawing.Point(41, 104);
            this.btnPotentialMode.Name = "btnPotentialMode";
            this.btnPotentialMode.Size = new System.Drawing.Size(79, 23);
            this.btnPotentialMode.TabIndex = 2;
            this.btnPotentialMode.Text = "Ok";
            this.btnPotentialMode.Click += new System.EventHandler(this.ultraButton1_Click);
            // 
            // lblPotentialGradient
            // 
            this.lblPotentialGradient.AutoSize = true;
            this.lblPotentialGradient.Location = new System.Drawing.Point(3, 22);
            this.lblPotentialGradient.Name = "lblPotentialGradient";
            this.lblPotentialGradient.Size = new System.Drawing.Size(101, 14);
            this.lblPotentialGradient.TabIndex = 3;
            this.lblPotentialGradient.Text = "Potential Gradient :";
            // 
            // lblElevation
            // 
            this.lblElevation.AutoSize = true;
            this.lblElevation.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblElevation.Location = new System.Drawing.Point(3, 65);
            this.lblElevation.Name = "lblElevation";
            this.lblElevation.Size = new System.Drawing.Size(57, 14);
            this.lblElevation.TabIndex = 4;
            this.lblElevation.Text = "Elevation :";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(170, 104);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(79, 23);
            this.button1.TabIndex = 5;
            this.button1.Text = "Cancel";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // PotentialModeDialog
            // 
            this.AcceptButton = this.btnPotentialMode;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(298, 139);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtPotentialGradient);
            this.Controls.Add(this.lblElevation);
            this.Controls.Add(this.lblPotentialGradient);
            this.Controls.Add(this.btnPotentialMode);
            this.Controls.Add(this.txtPotentialGradientOffset);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PotentialModeDialog";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Normalize Options";
            this.Load += new System.EventHandler(this.PotentialModePanel_Load);
            ((System.ComponentModel.ISupportInitialize)(this.txtPotentialGradient)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPotentialGradientOffset)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Infragistics.Win.UltraWinEditors.UltraTextEditor txtPotentialGradient;
        private Infragistics.Win.UltraWinEditors.UltraTextEditor txtPotentialGradientOffset;
        private Infragistics.Win.Misc.UltraButton btnPotentialMode;
        private Infragistics.Win.Misc.UltraLabel lblPotentialGradient;
        private Infragistics.Win.Misc.UltraLabel lblElevation;
        private System.Windows.Forms.Button button1;
    }
}