namespace RWeb.Wireline.UI
{
    partial class ToolDataForm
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
            this.components = new System.ComponentModel.Container();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtSuiteNo = new System.Windows.Forms.TextBox();
            this.wirelineSuiteBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dtpRunDate = new System.Windows.Forms.DateTimePicker();
            this.wirelineRunBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.txtRunNo = new System.Windows.Forms.TextBox();
            this.txtToolString = new System.Windows.Forms.TextBox();
            this.lblRunDate = new System.Windows.Forms.Label();
            this.lblRunNo = new System.Windows.Forms.Label();
            this.lblToolDesc = new System.Windows.Forms.Label();
            this.lbSuiteNo = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtGeneralCommets = new System.Windows.Forms.TextBox();
            this.bindingWirelineToolData = new System.Windows.Forms.BindingSource(this.components);
            this.txtToolConfiguration = new System.Windows.Forms.TextBox();
            this.txtProbeDiameter = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtStrainGaugeType = new System.Windows.Forms.TextBox();
            this.txtQuartzGaugeType = new System.Windows.Forms.TextBox();
            this.txtProbeType = new System.Windows.Forms.TextBox();
            this.txtToolType = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.wirelineSuiteBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.wirelineRunBindingSource)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindingWirelineToolData)).BeginInit();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(12, 356);
            this.btnOK.Margin = new System.Windows.Forms.Padding(3, 322, 3, 3);
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(93, 356);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtSuiteNo);
            this.groupBox1.Controls.Add(this.dtpRunDate);
            this.groupBox1.Controls.Add(this.txtRunNo);
            this.groupBox1.Controls.Add(this.txtToolString);
            this.groupBox1.Controls.Add(this.lblRunDate);
            this.groupBox1.Controls.Add(this.lblRunNo);
            this.groupBox1.Controls.Add(this.lblToolDesc);
            this.groupBox1.Controls.Add(this.lbSuiteNo);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(650, 85);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Suite / Run Data";
            // 
            // txtSuiteNo
            // 
            this.txtSuiteNo.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.wirelineSuiteBindingSource, "Suite", true));
            this.txtSuiteNo.Enabled = false;
            this.txtSuiteNo.Location = new System.Drawing.Point(123, 23);
            this.txtSuiteNo.MaxLength = 25;
            this.txtSuiteNo.Name = "txtSuiteNo";
            this.txtSuiteNo.Size = new System.Drawing.Size(121, 21);
            this.txtSuiteNo.TabIndex = 14;
            // 
            // wirelineSuiteBindingSource
            // 
            this.wirelineSuiteBindingSource.DataSource = typeof(RWeb6.BO.Wireline.WirelineSuite);
            // 
            // dtpRunDate
            // 
            this.dtpRunDate.Checked = false;
            this.dtpRunDate.CustomFormat = "dd-MMM-yyyy";
            this.dtpRunDate.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.wirelineRunBindingSource, "RunDate", true));
            this.dtpRunDate.Enabled = false;
            this.dtpRunDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpRunDate.Location = new System.Drawing.Point(490, 49);
            this.dtpRunDate.Name = "dtpRunDate";
            this.dtpRunDate.ShowCheckBox = true;
            this.dtpRunDate.Size = new System.Drawing.Size(121, 21);
            this.dtpRunDate.TabIndex = 13;
            // 
            // wirelineRunBindingSource
            // 
            this.wirelineRunBindingSource.DataSource = typeof(RWeb6.BO.Wireline.WirelineRun);
            // 
            // txtRunNo
            // 
            this.txtRunNo.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.wirelineRunBindingSource, "RunNumber", true));
            this.txtRunNo.Enabled = false;
            this.txtRunNo.Location = new System.Drawing.Point(490, 23);
            this.txtRunNo.MaxLength = 25;
            this.txtRunNo.Name = "txtRunNo";
            this.txtRunNo.Size = new System.Drawing.Size(121, 21);
            this.txtRunNo.TabIndex = 11;
            // 
            // txtToolString
            // 
            this.txtToolString.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.wirelineRunBindingSource, "ToolString", true));
            this.txtToolString.Enabled = false;
            this.txtToolString.Location = new System.Drawing.Point(123, 49);
            this.txtToolString.MaxLength = 30;
            this.txtToolString.Name = "txtToolString";
            this.txtToolString.Size = new System.Drawing.Size(285, 21);
            this.txtToolString.TabIndex = 9;
            // 
            // lblRunDate
            // 
            this.lblRunDate.AutoSize = true;
            this.lblRunDate.Location = new System.Drawing.Point(428, 54);
            this.lblRunDate.Name = "lblRunDate";
            this.lblRunDate.Size = new System.Drawing.Size(56, 13);
            this.lblRunDate.TabIndex = 12;
            this.lblRunDate.Text = "Run Date:";
            // 
            // lblRunNo
            // 
            this.lblRunNo.AutoSize = true;
            this.lblRunNo.Location = new System.Drawing.Point(414, 26);
            this.lblRunNo.Name = "lblRunNo";
            this.lblRunNo.Size = new System.Drawing.Size(70, 13);
            this.lblRunNo.TabIndex = 10;
            this.lblRunNo.Text = "Run Number:";
            // 
            // lblToolDesc
            // 
            this.lblToolDesc.AutoSize = true;
            this.lblToolDesc.Location = new System.Drawing.Point(30, 53);
            this.lblToolDesc.Name = "lblToolDesc";
            this.lblToolDesc.Size = new System.Drawing.Size(87, 13);
            this.lblToolDesc.TabIndex = 8;
            this.lblToolDesc.Text = "Tool Description:";
            // 
            // lbSuiteNo
            // 
            this.lbSuiteNo.AutoSize = true;
            this.lbSuiteNo.Location = new System.Drawing.Point(43, 26);
            this.lbSuiteNo.Name = "lbSuiteNo";
            this.lbSuiteNo.Size = new System.Drawing.Size(75, 13);
            this.lbSuiteNo.TabIndex = 6;
            this.lbSuiteNo.Text = "Suite Number:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtGeneralCommets);
            this.groupBox2.Controls.Add(this.txtToolConfiguration);
            this.groupBox2.Controls.Add(this.txtProbeDiameter);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.txtStrainGaugeType);
            this.groupBox2.Controls.Add(this.txtQuartzGaugeType);
            this.groupBox2.Controls.Add(this.txtProbeType);
            this.groupBox2.Controls.Add(this.txtToolType);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Location = new System.Drawing.Point(12, 131);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(650, 215);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Tool Description";
            // 
            // txtGeneralCommets
            // 
            this.txtGeneralCommets.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingWirelineToolData, "Comments", true));
            this.txtGeneralCommets.Location = new System.Drawing.Point(123, 129);
            this.txtGeneralCommets.MaxLength = 30;
            this.txtGeneralCommets.Multiline = true;
            this.txtGeneralCommets.Name = "txtGeneralCommets";
            this.txtGeneralCommets.Size = new System.Drawing.Size(488, 69);
            this.txtGeneralCommets.TabIndex = 19;
            // 
            // bindingWirelineToolData
            // 
            this.bindingWirelineToolData.DataSource = typeof(RWeb6.BO.Wireline.WirelineTool);
            // 
            // txtToolConfiguration
            // 
            this.txtToolConfiguration.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingWirelineToolData, "ToolConfiguration", true));
            this.txtToolConfiguration.Location = new System.Drawing.Point(123, 103);
            this.txtToolConfiguration.MaxLength = 30;
            this.txtToolConfiguration.Name = "txtToolConfiguration";
            this.txtToolConfiguration.Size = new System.Drawing.Size(488, 21);
            this.txtToolConfiguration.TabIndex = 18;
            // 
            // txtProbeDiameter
            // 
            this.txtProbeDiameter.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingWirelineToolData, "ProbeDiameter", true));
            this.txtProbeDiameter.Location = new System.Drawing.Point(123, 77);
            this.txtProbeDiameter.MaxLength = 30;
            this.txtProbeDiameter.Name = "txtProbeDiameter";
            this.txtProbeDiameter.Size = new System.Drawing.Size(150, 21);
            this.txtProbeDiameter.TabIndex = 17;
            this.txtProbeDiameter.Validating += new System.ComponentModel.CancelEventHandler(this.QtyBaseTextBox_Validating);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(21, 132);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(101, 13);
            this.label7.TabIndex = 13;
            this.label7.Text = "General Comments:";
            // 
            // txtStrainGaugeType
            // 
            this.txtStrainGaugeType.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingWirelineToolData, "StrainGaugeType", true));
            this.txtStrainGaugeType.Location = new System.Drawing.Point(461, 55);
            this.txtStrainGaugeType.MaxLength = 30;
            this.txtStrainGaugeType.Name = "txtStrainGaugeType";
            this.txtStrainGaugeType.Size = new System.Drawing.Size(150, 21);
            this.txtStrainGaugeType.TabIndex = 16;
            // 
            // txtQuartzGaugeType
            // 
            this.txtQuartzGaugeType.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingWirelineToolData, "QuartzGaugeType", true));
            this.txtQuartzGaugeType.Location = new System.Drawing.Point(461, 29);
            this.txtQuartzGaugeType.MaxLength = 30;
            this.txtQuartzGaugeType.Name = "txtQuartzGaugeType";
            this.txtQuartzGaugeType.Size = new System.Drawing.Size(150, 21);
            this.txtQuartzGaugeType.TabIndex = 15;
            // 
            // txtProbeType
            // 
            this.txtProbeType.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingWirelineToolData, "ProbeType", true));
            this.txtProbeType.Location = new System.Drawing.Point(123, 51);
            this.txtProbeType.MaxLength = 30;
            this.txtProbeType.Name = "txtProbeType";
            this.txtProbeType.Size = new System.Drawing.Size(150, 21);
            this.txtProbeType.TabIndex = 14;
            // 
            // txtToolType
            // 
            this.txtToolType.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingWirelineToolData, "ToolType", true));
            this.txtToolType.Location = new System.Drawing.Point(123, 25);
            this.txtToolType.MaxLength = 30;
            this.txtToolType.Name = "txtToolType";
            this.txtToolType.Size = new System.Drawing.Size(150, 21);
            this.txtToolType.TabIndex = 13;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(21, 106);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(99, 13);
            this.label6.TabIndex = 12;
            this.label6.Text = "Tool Configuration:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(34, 77);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(85, 13);
            this.label5.TabIndex = 11;
            this.label5.Text = "Probe Diameter:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(356, 58);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 13);
            this.label4.TabIndex = 10;
            this.label4.Text = "Strain Gauge Type:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(352, 32);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(105, 13);
            this.label3.TabIndex = 9;
            this.label3.Text = "Quartz Gauge Type:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(52, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "Probe Type:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(59, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "Tool Type:";
            // 
            // ToolDataForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(680, 391);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "ToolDataForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ToolDataForm";
            this.Controls.SetChildIndex(this.btnOK, 0);
            this.Controls.SetChildIndex(this.groupBox1, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.groupBox2, 0);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.wirelineSuiteBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.wirelineRunBindingSource)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindingWirelineToolData)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DateTimePicker dtpRunDate;
        private System.Windows.Forms.TextBox txtRunNo;
        private System.Windows.Forms.TextBox txtToolString;
        private System.Windows.Forms.Label lblRunDate;
        private System.Windows.Forms.Label lblRunNo;
        private System.Windows.Forms.Label lblToolDesc;
        private System.Windows.Forms.Label lbSuiteNo;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtToolType;
        private System.Windows.Forms.TextBox txtStrainGaugeType;
        private System.Windows.Forms.TextBox txtQuartzGaugeType;
        private System.Windows.Forms.TextBox txtProbeType;
        private System.Windows.Forms.TextBox txtGeneralCommets;
        private System.Windows.Forms.TextBox txtToolConfiguration;
        private System.Windows.Forms.TextBox txtProbeDiameter;
        private System.Windows.Forms.TextBox txtSuiteNo;
        private System.Windows.Forms.BindingSource bindingWirelineToolData;
        private System.Windows.Forms.BindingSource wirelineSuiteBindingSource;
        private System.Windows.Forms.BindingSource wirelineRunBindingSource;

    }
}