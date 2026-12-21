namespace RWeb6.FW.License
{
  using System.Windows.Forms;

  partial class LicenseControl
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

    private void InitializeComponent()
    {
      this.components = new System.ComponentModel.Container();
      this.cmdCheckLicense = new System.Windows.Forms.Button();
      this.txtStatus = new System.Windows.Forms.TextBox();
      this.cmdExtend = new System.Windows.Forms.Button();
      this.txtLicenseKey = new System.Windows.Forms.TextBox();
      this.txtSiteKey = new System.Windows.Forms.TextBox();
      this.groupBox1 = new System.Windows.Forms.GroupBox();
      this.groupBox2 = new System.Windows.Forms.GroupBox();
      this.label4 = new System.Windows.Forms.Label();
      this.button2 = new System.Windows.Forms.Button();
      this.label5 = new System.Windows.Forms.Label();
      this.textBox3 = new System.Windows.Forms.TextBox();
      this.label7 = new System.Windows.Forms.Label();
      this.lblNotification = new System.Windows.Forms.Label();
      this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
      this.groupBox1.SuspendLayout();
      this.groupBox2.SuspendLayout();
      this.SuspendLayout();
      // 
      // cmdCheckLicense
      // 
      this.cmdCheckLicense.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
      this.cmdCheckLicense.Location = new System.Drawing.Point(606, 479);
      this.cmdCheckLicense.Name = "cmdCheckLicense";
      this.cmdCheckLicense.Size = new System.Drawing.Size(131, 29);
      this.cmdCheckLicense.TabIndex = 15;
      this.cmdCheckLicense.Text = "Check License";
      this.cmdCheckLicense.UseVisualStyleBackColor = true;
      // 
      // txtStatus
      // 
      this.txtStatus.BackColor = System.Drawing.Color.White;
      this.txtStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.txtStatus.Location = new System.Drawing.Point(10, 322);
      this.txtStatus.Name = "txtStatus";
      this.txtStatus.ReadOnly = true;
      this.txtStatus.Size = new System.Drawing.Size(603, 26);
      this.txtStatus.TabIndex = 14;
      // 
      // cmdExtend
      // 
      this.cmdExtend.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.cmdExtend.Location = new System.Drawing.Point(397, 139);
      this.cmdExtend.Name = "cmdExtend";
      this.cmdExtend.Size = new System.Drawing.Size(184, 29);
      this.cmdExtend.TabIndex = 12;
      this.cmdExtend.Text = "Process Authorization";
      this.cmdExtend.UseVisualStyleBackColor = true;
      this.cmdExtend.Click += new System.EventHandler(this.cmdExtend_Click);
      // 
      // txtLicenseKey
      // 
      this.txtLicenseKey.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.txtLicenseKey.Location = new System.Drawing.Point(6, 107);
      this.txtLicenseKey.Name = "txtLicenseKey";
      this.txtLicenseKey.Size = new System.Drawing.Size(575, 26);
      this.txtLicenseKey.TabIndex = 11;
      // 
      // txtSiteKey
      // 
      this.txtSiteKey.BackColor = System.Drawing.Color.White;
      this.txtSiteKey.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.txtSiteKey.Location = new System.Drawing.Point(6, 46);
      this.txtSiteKey.Name = "txtSiteKey";
      this.txtSiteKey.ReadOnly = true;
      this.txtSiteKey.Size = new System.Drawing.Size(512, 26);
      this.txtSiteKey.TabIndex = 8;
      // 
      // groupBox1
      // 
      this.groupBox1.BackColor = System.Drawing.Color.Transparent;
      this.groupBox1.BackgroundImage = global::RWeb6.FW.License.Properties.Resources.Logo;
      this.groupBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
      this.groupBox1.Controls.Add(this.groupBox2);
      this.groupBox1.Controls.Add(this.textBox3);
      this.groupBox1.Controls.Add(this.txtStatus);
      this.groupBox1.Controls.Add(this.label7);
      this.groupBox1.Location = new System.Drawing.Point(3, 3);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new System.Drawing.Size(620, 359);
      this.groupBox1.TabIndex = 26;
      this.groupBox1.TabStop = false;
      // 
      // groupBox2
      // 
      this.groupBox2.BackColor = System.Drawing.Color.Transparent;
      this.groupBox2.Controls.Add(this.label4);
      this.groupBox2.Controls.Add(this.cmdExtend);
      this.groupBox2.Controls.Add(this.button2);
      this.groupBox2.Controls.Add(this.label5);
      this.groupBox2.Controls.Add(this.txtSiteKey);
      this.groupBox2.Controls.Add(this.txtLicenseKey);
      this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.groupBox2.Location = new System.Drawing.Point(10, 119);
      this.groupBox2.Name = "groupBox2";
      this.groupBox2.Size = new System.Drawing.Size(603, 177);
      this.groupBox2.TabIndex = 27;
      this.groupBox2.TabStop = false;
      this.groupBox2.Text = "License This Machine";
      // 
      // label4
      // 
      this.label4.AutoSize = true;
      this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.label4.Location = new System.Drawing.Point(3, 86);
      this.label4.Name = "label4";
      this.label4.Size = new System.Drawing.Size(230, 16);
      this.label4.TabIndex = 28;
      this.label4.Text = "Please enter your authorization :";
      // 
      // button2
      // 
      this.button2.BackgroundImage = global::RWeb6.FW.License.Properties.Resources.Copy;
      this.button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
      this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.button2.Location = new System.Drawing.Point(524, 46);
      this.button2.Name = "button2";
      this.button2.Size = new System.Drawing.Size(57, 26);
      this.button2.TabIndex = 27;
      this.toolTip1.SetToolTip(this.button2, "Copy to clipboard");
      this.button2.UseVisualStyleBackColor = true;
      this.button2.Click += new System.EventHandler(this.button2_Click);
      // 
      // label5
      // 
      this.label5.AutoSize = true;
      this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.label5.Location = new System.Drawing.Point(6, 18);
      this.label5.Name = "label5";
      this.label5.Size = new System.Drawing.Size(112, 16);
      this.label5.TabIndex = 19;
      this.label5.Text = "Your Site Code";
      // 
      // textBox3
      // 
      this.textBox3.BackColor = System.Drawing.Color.White;
      this.textBox3.BorderStyle = System.Windows.Forms.BorderStyle.None;
      this.textBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.textBox3.ForeColor = System.Drawing.Color.DarkGray;
      this.textBox3.Location = new System.Drawing.Point(180, 19);
      this.textBox3.Multiline = true;
      this.textBox3.Name = "textBox3";
      this.textBox3.Size = new System.Drawing.Size(433, 108);
      this.textBox3.TabIndex = 25;
      this.textBox3.Text = "R-WEB software and Trademarks are Copyright of R-WEB Limited ©\r\n\r\nFor further inf" +
          "ormation please contact :\r\nSupport: support@r-web.com\r\n\r\nWebsite: www.r-web.com " +
          "\r\n";
      // 
      // label7
      // 
      this.label7.AutoSize = true;
      this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.label7.Location = new System.Drawing.Point(6, 299);
      this.label7.Name = "label7";
      this.label7.Size = new System.Drawing.Size(239, 20);
      this.label7.TabIndex = 21;
      this.label7.Text = "Current Authorization Status";
      // 
      // lblNotification
      // 
      this.lblNotification.AutoSize = true;
      this.lblNotification.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lblNotification.ForeColor = System.Drawing.Color.Red;
      this.lblNotification.Location = new System.Drawing.Point(19, 463);
      this.lblNotification.Name = "lblNotification";
      this.lblNotification.Size = new System.Drawing.Size(690, 13);
      this.lblNotification.TabIndex = 24;
      this.lblNotification.Text = "* Your license just has been extended. Please restart R Web 6 application. Hit th" +
          "e \"Close Program\" to close application.";
      this.lblNotification.Visible = false;
      // 
      // LicenseControl
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
      this.Controls.Add(this.groupBox1);
      this.Controls.Add(this.cmdCheckLicense);
      this.Controls.Add(this.lblNotification);
      this.Name = "LicenseControl";
      this.Size = new System.Drawing.Size(626, 364);
      this.groupBox1.ResumeLayout(false);
      this.groupBox1.PerformLayout();
      this.groupBox2.ResumeLayout(false);
      this.groupBox2.PerformLayout();
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Button cmdCheckLicense;
    private System.Windows.Forms.TextBox txtStatus;
    private System.Windows.Forms.Button cmdExtend;
    private System.Windows.Forms.TextBox txtLicenseKey;
    private System.Windows.Forms.TextBox txtSiteKey;
    private GroupBox groupBox1;
    private GroupBox groupBox2;
    private Label label4;
    private Button button2;
    private Label label5;
    private Label lblNotification;
    private Label label7;
    private ToolTip toolTip1;
    private TextBox textBox3;
  }
}
