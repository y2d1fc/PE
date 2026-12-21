namespace RWeb6.UI.Windows.Base
{
    partial class SplashScreen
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
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnOk = new System.Windows.Forms.Button();
            this.pnlSupport = new System.Windows.Forms.Panel();
            this.linkEmail = new System.Windows.Forms.LinkLabel();
            this.linkSites = new System.Windows.Forms.LinkLabel();
            this.pnlLicense = new System.Windows.Forms.Panel();
            this.lblLicenseRemainingDays = new System.Windows.Forms.Label();
            this.lblLicense2 = new System.Windows.Forms.Label();
            this.pnlSupport.SuspendLayout();
            this.pnlLicense.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblVersion
            // 
            this.lblVersion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblVersion.AutoSize = true;
            this.lblVersion.BackColor = System.Drawing.Color.Transparent;
            this.lblVersion.Font = new System.Drawing.Font("Arial", 8F);
            this.lblVersion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(55)))), ((int)(((byte)(54)))));
            this.lblVersion.Location = new System.Drawing.Point(484, 111);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(61, 14);
            this.lblVersion.TabIndex = 1;
            this.lblVersion.Text = "Ver:1.0.0.0";
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatus.AutoSize = true;
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(55)))), ((int)(((byte)(54)))));
            this.lblStatus.Location = new System.Drawing.Point(425, 346);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(61, 13);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "Initializing...";
            // 
            // btnOk
            // 
            this.btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOk.Location = new System.Drawing.Point(532, 348);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 3;
            this.btnOk.Text = "&OK";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Visible = false;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // pnlSupport
            // 
            this.pnlSupport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSupport.BackColor = System.Drawing.Color.Transparent;
            this.pnlSupport.Controls.Add(this.linkEmail);
            this.pnlSupport.Location = new System.Drawing.Point(43, 261);
            this.pnlSupport.Name = "pnlSupport";
            this.pnlSupport.Size = new System.Drawing.Size(200, 27);
            this.pnlSupport.TabIndex = 12;
            // 
            // linkEmail
            // 
            this.linkEmail.AutoSize = true;
            this.linkEmail.BackColor = System.Drawing.Color.Transparent;
            this.linkEmail.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(55)))), ((int)(((byte)(54)))));
            this.linkEmail.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.linkEmail.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(191)))), ((int)(((byte)(191)))));
            this.linkEmail.Location = new System.Drawing.Point(5, 6);
            this.linkEmail.Name = "linkEmail";
            this.linkEmail.Size = new System.Drawing.Size(102, 14);
            this.linkEmail.TabIndex = 16;
            this.linkEmail.TabStop = true;
            this.linkEmail.Text = "support@abcd.com";
            this.linkEmail.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LinkClicked);
            // 
            // linkSites
            // 
            this.linkSites.BackColor = System.Drawing.Color.Transparent;
            this.linkSites.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkSites.ForeColor = System.Drawing.Color.Transparent;
            this.linkSites.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.linkSites.LinkColor = System.Drawing.Color.Transparent;
            this.linkSites.Location = new System.Drawing.Point(425, 329);
            this.linkSites.Name = "linkSites";
            this.linkSites.Size = new System.Drawing.Size(120, 14);
            this.linkSites.TabIndex = 14;
            this.linkSites.TabStop = true;
            this.linkSites.Text = "www.abcd.com";
            this.linkSites.VisitedLinkColor = System.Drawing.Color.Transparent;
            this.linkSites.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LinkClicked);
            // 
            // pnlLicense
            // 
            this.pnlLicense.BackColor = System.Drawing.Color.Transparent;
            this.pnlLicense.Controls.Add(this.lblLicenseRemainingDays);
            this.pnlLicense.Controls.Add(this.lblLicense2);
            this.pnlLicense.Location = new System.Drawing.Point(40, 317);
            this.pnlLicense.Name = "pnlLicense";
            this.pnlLicense.Size = new System.Drawing.Size(200, 47);
            this.pnlLicense.TabIndex = 13;
            this.pnlLicense.Visible = false;
            // 
            // lblLicenseRemainingDays
            // 
            this.lblLicenseRemainingDays.AutoSize = true;
            this.lblLicenseRemainingDays.Location = new System.Drawing.Point(5, 7);
            this.lblLicenseRemainingDays.Name = "lblLicenseRemainingDays";
            this.lblLicenseRemainingDays.Size = new System.Drawing.Size(98, 13);
            this.lblLicenseRemainingDays.TabIndex = 2;
            this.lblLicenseRemainingDays.Text = "44 day(s) remaining";
            // 
            // lblLicense2
            // 
            this.lblLicense2.AutoSize = true;
            this.lblLicense2.Font = new System.Drawing.Font("Arial", 8F);
            this.lblLicense2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(55)))), ((int)(((byte)(54)))));
            this.lblLicense2.Location = new System.Drawing.Point(7, 28);
            this.lblLicense2.Name = "lblLicense2";
            this.lblLicense2.Size = new System.Drawing.Size(154, 14);
            this.lblLicense2.TabIndex = 1;
            this.lblLicense2.Text = "Licensed for this machine only";
            // 
            // SplashScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = global::RWeb6.UI.Windows.Base.Properties.Resources.splash_pe_resized;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(613, 376);
            this.Controls.Add(this.pnlLicense);
            this.Controls.Add(this.linkSites);
            this.Controls.Add(this.pnlSupport);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblVersion);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SplashScreen";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "About";
            this.TopMost = true;
            this.pnlSupport.ResumeLayout(false);
            this.pnlSupport.PerformLayout();
            this.pnlLicense.ResumeLayout(false);
            this.pnlLicense.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Panel pnlSupport;
        private System.Windows.Forms.LinkLabel linkEmail;
        private System.Windows.Forms.LinkLabel linkSites;
        private System.Windows.Forms.Panel pnlLicense;
        private System.Windows.Forms.Label lblLicenseRemainingDays;
        private System.Windows.Forms.Label lblLicense2;

    }
}