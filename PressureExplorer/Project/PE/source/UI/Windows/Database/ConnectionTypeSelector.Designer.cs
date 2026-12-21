namespace RWeb6.UI.Windows.Database
{
    partial class ConnectionTypeSelector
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
          this.groupBox1 = new System.Windows.Forms.GroupBox();
          this.radMicrosoftAccess = new System.Windows.Forms.RadioButton();
          this.radMicrosoftSQLServer = new System.Windows.Forms.RadioButton();
          this.helpProvider = new System.Windows.Forms.HelpProvider();
          this.btnOK = new System.Windows.Forms.Button();
          this.btnCancel = new System.Windows.Forms.Button();
          this.groupBox1.SuspendLayout();
          this.SuspendLayout();
          // 
          // groupBox1
          // 
          this.groupBox1.Controls.Add(this.radMicrosoftAccess);
          this.groupBox1.Controls.Add(this.radMicrosoftSQLServer);
          this.groupBox1.Location = new System.Drawing.Point(8, 3);
          this.groupBox1.Name = "groupBox1";
          this.groupBox1.Size = new System.Drawing.Size(306, 100);
          this.groupBox1.TabIndex = 1;
          this.groupBox1.TabStop = false;
          this.groupBox1.Text = "Database Type";
          // 
          // radMicrosoftAccess
          // 
          this.radMicrosoftAccess.AutoSize = true;
          this.radMicrosoftAccess.Location = new System.Drawing.Point(90, 59);
          this.radMicrosoftAccess.Name = "radMicrosoftAccess";
          this.radMicrosoftAccess.Size = new System.Drawing.Size(106, 17);
          this.radMicrosoftAccess.TabIndex = 3;
          this.radMicrosoftAccess.Text = "Microsoft Access";
          this.radMicrosoftAccess.UseVisualStyleBackColor = true;
          // 
          // radMicrosoftSQLServer
          // 
          this.radMicrosoftSQLServer.AutoSize = true;
          this.radMicrosoftSQLServer.Checked = true;
          this.radMicrosoftSQLServer.Location = new System.Drawing.Point(90, 32);
          this.radMicrosoftSQLServer.Name = "radMicrosoftSQLServer";
          this.radMicrosoftSQLServer.Size = new System.Drawing.Size(126, 17);
          this.radMicrosoftSQLServer.TabIndex = 2;
          this.radMicrosoftSQLServer.TabStop = true;
          this.radMicrosoftSQLServer.Text = "Microsoft SQL Server";
          this.radMicrosoftSQLServer.UseVisualStyleBackColor = true;
          // 
          // btnOK
          // 
          this.btnOK.Location = new System.Drawing.Point(159, 110);
          this.btnOK.Name = "btnOK";
          this.btnOK.Size = new System.Drawing.Size(75, 23);
          this.btnOK.TabIndex = 2;
          this.btnOK.Text = "&OK";
          this.btnOK.UseVisualStyleBackColor = true;
          this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
          // 
          // btnCancel
          // 
          this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.OK;
          this.btnCancel.Location = new System.Drawing.Point(241, 110);
          this.btnCancel.Name = "btnCancel";
          this.btnCancel.Size = new System.Drawing.Size(75, 23);
          this.btnCancel.TabIndex = 3;
          this.btnCancel.Text = "&Cancel";
          this.btnCancel.UseVisualStyleBackColor = true;
          this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
          // 
          // ConnectionTypeSelector
          // 
          this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
          this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
          this.ClientSize = new System.Drawing.Size(324, 140);
          this.Controls.Add(this.btnCancel);
          this.Controls.Add(this.btnOK);
          this.Controls.Add(this.groupBox1);
          this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
          this.MaximizeBox = false;
          this.MinimizeBox = false;
          this.Name = "ConnectionTypeSelector";
          this.ShowIcon = false;
          this.ShowInTaskbar = false;
          this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
          this.Text = "Database Connection Selector";
          this.groupBox1.ResumeLayout(false);
          this.groupBox1.PerformLayout();
          this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radMicrosoftAccess;
        private System.Windows.Forms.RadioButton radMicrosoftSQLServer;
        private System.Windows.Forms.HelpProvider helpProvider;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
    }
}