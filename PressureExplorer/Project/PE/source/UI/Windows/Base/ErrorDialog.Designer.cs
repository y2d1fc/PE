namespace RWeb6.UI.Windows.Base
{
    partial class ErrorDialog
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
          this.panel1 = new System.Windows.Forms.Panel();
          this.label2 = new System.Windows.Forms.Label();
          this.pictureBox1 = new System.Windows.Forms.PictureBox();
          this.label1 = new System.Windows.Forms.Label();
          this.ultraExpandableGroupBox1 = new Infragistics.Win.Misc.UltraExpandableGroupBox();
          this.ultraExpandableGroupBoxPanel1 = new Infragistics.Win.Misc.UltraExpandableGroupBoxPanel();
          this.btnInnerExc = new System.Windows.Forms.Button();
          this.txtStackTrace = new System.Windows.Forms.TextBox();
          this.panel1.SuspendLayout();
          ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
          ((System.ComponentModel.ISupportInitialize)(this.ultraExpandableGroupBox1)).BeginInit();
          this.ultraExpandableGroupBox1.SuspendLayout();
          this.ultraExpandableGroupBoxPanel1.SuspendLayout();
          this.SuspendLayout();
          // 
          // panel1
          // 
          this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                      | System.Windows.Forms.AnchorStyles.Left)
                      | System.Windows.Forms.AnchorStyles.Right)));
          this.panel1.Controls.Add(this.label2);
          this.panel1.Controls.Add(this.pictureBox1);
          this.panel1.Controls.Add(this.label1);
          this.panel1.Location = new System.Drawing.Point(12, 12);
          this.panel1.Name = "panel1";
          this.panel1.Size = new System.Drawing.Size(437, 62);
          this.panel1.TabIndex = 3;
          // 
          // label2
          // 
          this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                      | System.Windows.Forms.AnchorStyles.Left)
                      | System.Windows.Forms.AnchorStyles.Right)));
          this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
          this.label2.ForeColor = System.Drawing.Color.Red;
          this.label2.Location = new System.Drawing.Point(58, 16);
          this.label2.Name = "label2";
          this.label2.Size = new System.Drawing.Size(364, 46);
          this.label2.TabIndex = 2;
          // 
          // pictureBox1
          // 
          this.pictureBox1.Location = new System.Drawing.Point(0, 0);
          this.pictureBox1.Name = "pictureBox1";
          this.pictureBox1.Size = new System.Drawing.Size(52, 49);
          this.pictureBox1.TabIndex = 1;
          this.pictureBox1.TabStop = false;
          // 
          // label1
          // 
          this.label1.AutoSize = true;
          this.label1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
          this.label1.ForeColor = System.Drawing.Color.Black;
          this.label1.Location = new System.Drawing.Point(58, 0);
          this.label1.Name = "label1";
          this.label1.Size = new System.Drawing.Size(191, 16);
          this.label1.TabIndex = 0;
          this.label1.Text = "an error occur during execution:";
          // 
          // ultraExpandableGroupBox1
          // 
          this.ultraExpandableGroupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                      | System.Windows.Forms.AnchorStyles.Right)));
          this.ultraExpandableGroupBox1.Controls.Add(this.ultraExpandableGroupBoxPanel1);
          this.ultraExpandableGroupBox1.ExpandedSize = new System.Drawing.Size(437, 350);
          this.ultraExpandableGroupBox1.ExpansionIndicator = Infragistics.Win.Misc.GroupBoxExpansionIndicator.Far;
          this.ultraExpandableGroupBox1.Location = new System.Drawing.Point(12, 92);
          this.ultraExpandableGroupBox1.Name = "ultraExpandableGroupBox1";
          this.ultraExpandableGroupBox1.Size = new System.Drawing.Size(437, 350);
          this.ultraExpandableGroupBox1.TabIndex = 1;
          this.ultraExpandableGroupBox1.Text = "details:";
          // 
          // ultraExpandableGroupBoxPanel1
          // 
          this.ultraExpandableGroupBoxPanel1.Controls.Add(this.btnInnerExc);
          this.ultraExpandableGroupBoxPanel1.Controls.Add(this.txtStackTrace);
          this.ultraExpandableGroupBoxPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
          this.ultraExpandableGroupBoxPanel1.Location = new System.Drawing.Point(3, 19);
          this.ultraExpandableGroupBoxPanel1.Name = "ultraExpandableGroupBoxPanel1";
          this.ultraExpandableGroupBoxPanel1.Size = new System.Drawing.Size(431, 328);
          this.ultraExpandableGroupBoxPanel1.TabIndex = 0;
          // 
          // btnInnerExc
          // 
          this.btnInnerExc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
          this.btnInnerExc.Location = new System.Drawing.Point(304, 295);
          this.btnInnerExc.Name = "btnInnerExc";
          this.btnInnerExc.Size = new System.Drawing.Size(124, 23);
          this.btnInnerExc.TabIndex = 4;
          this.btnInnerExc.Text = "view inner exception";
          this.btnInnerExc.UseVisualStyleBackColor = true;
          this.btnInnerExc.Click += new System.EventHandler(this.btnInnerExc_Click);
          // 
          // txtStackTrace
          // 
          this.txtStackTrace.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                      | System.Windows.Forms.AnchorStyles.Left)
                      | System.Windows.Forms.AnchorStyles.Right)));
          this.txtStackTrace.Location = new System.Drawing.Point(0, 0);
          this.txtStackTrace.Multiline = true;
          this.txtStackTrace.Name = "txtStackTrace";
          this.txtStackTrace.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
          this.txtStackTrace.Size = new System.Drawing.Size(428, 282);
          this.txtStackTrace.TabIndex = 0;
          // 
          // ErrorDialog
          // 
          this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
          this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
          this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
          this.ClientSize = new System.Drawing.Size(460, 468);
          this.Controls.Add(this.panel1);
          this.Controls.Add(this.ultraExpandableGroupBox1);
          this.MinimumSize = new System.Drawing.Size(468, 495);
          this.Name = "ErrorDialog";
          this.ShowIcon = false;
          this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
          this.Text = "Error";
          this.panel1.ResumeLayout(false);
          this.panel1.PerformLayout();
          ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
          ((System.ComponentModel.ISupportInitialize)(this.ultraExpandableGroupBox1)).EndInit();
          this.ultraExpandableGroupBox1.ResumeLayout(false);
          this.ultraExpandableGroupBoxPanel1.ResumeLayout(false);
          this.ultraExpandableGroupBoxPanel1.PerformLayout();
          this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private Infragistics.Win.Misc.UltraExpandableGroupBox ultraExpandableGroupBox1;
        private Infragistics.Win.Misc.UltraExpandableGroupBoxPanel ultraExpandableGroupBoxPanel1;
        private System.Windows.Forms.TextBox txtStackTrace;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnInnerExc;
    }
}