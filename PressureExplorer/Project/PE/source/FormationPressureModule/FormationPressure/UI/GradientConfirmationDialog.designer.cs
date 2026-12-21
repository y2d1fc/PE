namespace RWeb6.FormationPressure.UI
{
    partial class GradientConfirmationDialog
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
            this.btnRecGradient = new System.Windows.Forms.Button();
            this.lblText = new System.Windows.Forms.Label();
            this.pbQuestion = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbQuestion)).BeginInit();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnOK.Location = new System.Drawing.Point(12, 63);
            this.btnOK.Size = new System.Drawing.Size(90, 23);
            this.btnOK.Text = "&Delete Gradient";
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnCancel.Location = new System.Drawing.Point(250, 63);
            // 
            // btnRecGradient
            // 
            this.btnRecGradient.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnRecGradient.Location = new System.Drawing.Point(118, 63);
            this.btnRecGradient.Name = "btnRecGradient";
            this.btnRecGradient.Size = new System.Drawing.Size(116, 23);
            this.btnRecGradient.TabIndex = 1;
            this.btnRecGradient.Text = "&Recalculate Gradient";
            this.btnRecGradient.UseVisualStyleBackColor = true;
            this.btnRecGradient.Click += new System.EventHandler(this.btnRecGradient_Click);
            // 
            // lblText
            // 
            this.lblText.AutoSize = true;
            this.lblText.Location = new System.Drawing.Point(59, 9);
            this.lblText.Name = "lblText";
            this.lblText.Size = new System.Drawing.Size(0, 13);
            this.lblText.TabIndex = 2;
            // 
            // pbQuestion
            // 
            this.pbQuestion.Location = new System.Drawing.Point(10, 9);
            this.pbQuestion.Name = "pbQuestion";
            this.pbQuestion.Size = new System.Drawing.Size(35, 35);
            this.pbQuestion.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbQuestion.TabIndex = 3;
            this.pbQuestion.TabStop = false;
            // 
            // GradientConfirmationDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(337, 98);
            this.Controls.Add(this.pbQuestion);
            this.Controls.Add(this.lblText);
            this.Controls.Add(this.btnRecGradient);
            this.Name = "GradientConfirmationDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gradient Confirmation";
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.btnOK, 0);
            this.Controls.SetChildIndex(this.btnRecGradient, 0);
            this.Controls.SetChildIndex(this.lblText, 0);
            this.Controls.SetChildIndex(this.pbQuestion, 0);
            ((System.ComponentModel.ISupportInitialize)(this.pbQuestion)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnRecGradient;
        private System.Windows.Forms.Label lblText;
        private System.Windows.Forms.PictureBox pbQuestion;

    }
}