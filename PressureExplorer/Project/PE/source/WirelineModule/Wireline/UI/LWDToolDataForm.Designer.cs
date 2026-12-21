namespace RWeb.Wireline.UI
{
    partial class LWDToolDataForm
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
            this.txtRunNo = new System.Windows.Forms.TextBox();
            this.bindingLWDRunSource = new System.Windows.Forms.BindingSource(this.components);
            this.txtToolString = new System.Windows.Forms.TextBox();
            this.dtpRunDate = new System.Windows.Forms.DateTimePicker();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtStrainGaugeType = new System.Windows.Forms.TextBox();
            this.bindingLWDToolSource = new System.Windows.Forms.BindingSource(this.components);
            this.txtQuartzGaugeType = new System.Windows.Forms.TextBox();
            this.txtProbeType = new System.Windows.Forms.TextBox();
            this.txtToolType = new System.Windows.Forms.TextBox();
            this.txtGeneralCommets = new System.Windows.Forms.TextBox();
            this.txtToolConfiguration = new System.Windows.Forms.TextBox();
            this.txtProbeDiameter = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindingLWDRunSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingLWDToolSource)).BeginInit();
            this.groupBox2.SuspendLayout();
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
            this.groupBox1.Controls.Add(this.txtRunNo);
            this.groupBox1.Controls.Add(this.txtToolString);
            this.groupBox1.Controls.Add(this.dtpRunDate);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(14, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(631, 90);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Suite / Run Data";
            // 
            // txtRunNo
            // 
            this.txtRunNo.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingLWDRunSource, "RunNo", true));
            this.txtRunNo.Enabled = false;
            this.txtRunNo.Location = new System.Drawing.Point(490, 24);
            this.txtRunNo.Name = "txtRunNo";
            this.txtRunNo.Size = new System.Drawing.Size(121, 21);
            this.txtRunNo.TabIndex = 6;
            // 
            // bindingLWDRunSource
            // 
            this.bindingLWDRunSource.DataSource = typeof(RWeb6.BO.Wireline.LWDRun);
            // 
            // txtToolString
            // 
            this.txtToolString.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingLWDRunSource, "ToolStringDesc", true));
            this.txtToolString.Enabled = false;
            this.txtToolString.Location = new System.Drawing.Point(118, 51);
            this.txtToolString.Name = "txtToolString";
            this.txtToolString.Size = new System.Drawing.Size(285, 21);
            this.txtToolString.TabIndex = 5;
            // 
            // dtpRunDate
            // 
            this.dtpRunDate.Checked = false;
            this.dtpRunDate.CustomFormat = "dd-MMM-yyyy";
            this.dtpRunDate.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.bindingLWDRunSource, "ServiceDate", true));
            this.dtpRunDate.Enabled = false;
            this.dtpRunDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpRunDate.Location = new System.Drawing.Point(490, 49);
            this.dtpRunDate.Name = "dtpRunDate";
            this.dtpRunDate.ShowCheckBox = true;
            this.dtpRunDate.Size = new System.Drawing.Size(121, 21);
            this.dtpRunDate.TabIndex = 13;
            // 
            // textBox1
            // 
            this.textBox1.Enabled = false;
            this.textBox1.Location = new System.Drawing.Point(118, 27);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(121, 21);
            this.textBox1.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(428, 51);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Run Date:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(414, 27);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Run Number:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Tool Description:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(28, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Suite Number:";
            // 
            // txtStrainGaugeType
            // 
            this.txtStrainGaugeType.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingLWDToolSource, "StrainGaugeType", true));
            this.txtStrainGaugeType.Location = new System.Drawing.Point(461, 52);
            this.txtStrainGaugeType.MaxLength = 30;
            this.txtStrainGaugeType.Name = "txtStrainGaugeType";
            this.txtStrainGaugeType.Size = new System.Drawing.Size(150, 21);
            this.txtStrainGaugeType.TabIndex = 16;
            // 
            // bindingLWDToolSource
            // 
            this.bindingLWDToolSource.AllowNew = true;
            this.bindingLWDToolSource.DataSource = typeof(RWeb6.BO.Wireline.LWDTool);
            // 
            // txtQuartzGaugeType
            // 
            this.txtQuartzGaugeType.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingLWDToolSource, "QuartzGaugeType", true));
            this.txtQuartzGaugeType.Location = new System.Drawing.Point(461, 29);
            this.txtQuartzGaugeType.MaxLength = 30;
            this.txtQuartzGaugeType.Name = "txtQuartzGaugeType";
            this.txtQuartzGaugeType.Size = new System.Drawing.Size(150, 21);
            this.txtQuartzGaugeType.TabIndex = 15;
            // 
            // txtProbeType
            // 
            this.txtProbeType.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingLWDToolSource, "ProbeType", true));
            this.txtProbeType.Location = new System.Drawing.Point(123, 48);
            this.txtProbeType.MaxLength = 30;
            this.txtProbeType.Name = "txtProbeType";
            this.txtProbeType.Size = new System.Drawing.Size(150, 21);
            this.txtProbeType.TabIndex = 14;
            // 
            // txtToolType
            // 
            this.txtToolType.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingLWDToolSource, "ToolType", true));
            this.txtToolType.Location = new System.Drawing.Point(123, 25);
            this.txtToolType.MaxLength = 30;
            this.txtToolType.Name = "txtToolType";
            this.txtToolType.Size = new System.Drawing.Size(150, 21);
            this.txtToolType.TabIndex = 13;
            // 
            // txtGeneralCommets
            // 
            this.txtGeneralCommets.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingLWDToolSource, "Comments", true));
            this.txtGeneralCommets.Location = new System.Drawing.Point(123, 129);
            this.txtGeneralCommets.MaxLength = 30;
            this.txtGeneralCommets.Multiline = true;
            this.txtGeneralCommets.Name = "txtGeneralCommets";
            this.txtGeneralCommets.Size = new System.Drawing.Size(488, 69);
            this.txtGeneralCommets.TabIndex = 19;
            // 
            // txtToolConfiguration
            // 
            this.txtToolConfiguration.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingLWDToolSource, "ToolConfiguration", true));
            this.txtToolConfiguration.Location = new System.Drawing.Point(123, 103);
            this.txtToolConfiguration.MaxLength = 30;
            this.txtToolConfiguration.Name = "txtToolConfiguration";
            this.txtToolConfiguration.Size = new System.Drawing.Size(488, 21);
            this.txtToolConfiguration.TabIndex = 18;
            // 
            // txtProbeDiameter
            // 
            this.txtProbeDiameter.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingLWDToolSource, "ProbeDiameter", true));
            this.txtProbeDiameter.Location = new System.Drawing.Point(123, 77);
            this.txtProbeDiameter.MaxLength = 30;
            this.txtProbeDiameter.Name = "txtProbeDiameter";
            this.txtProbeDiameter.Size = new System.Drawing.Size(150, 21);
            this.txtProbeDiameter.TabIndex = 17;
            this.txtProbeDiameter.Validating += new System.ComponentModel.CancelEventHandler(this.QtyBaseTextBox_Validating);          
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtStrainGaugeType);
            this.groupBox2.Controls.Add(this.txtQuartzGaugeType);
            this.groupBox2.Controls.Add(this.txtProbeType);
            this.groupBox2.Controls.Add(this.txtToolType);
            this.groupBox2.Controls.Add(this.txtGeneralCommets);
            this.groupBox2.Controls.Add(this.txtToolConfiguration);
            this.groupBox2.Controls.Add(this.txtProbeDiameter);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Location = new System.Drawing.Point(14, 117);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(631, 217);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Tool Description";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(3, 132);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(101, 13);
            this.label11.TabIndex = 7;
            this.label11.Text = "General Comments:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(6, 106);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(99, 13);
            this.label10.TabIndex = 6;
            this.label10.Text = "Tool Configuration:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(19, 80);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(85, 13);
            this.label9.TabIndex = 5;
            this.label9.Text = "Probe Diameter:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(325, 55);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(100, 13);
            this.label8.TabIndex = 4;
            this.label8.Text = "Strain Gauge Type:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(325, 32);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(105, 13);
            this.label7.TabIndex = 3;
            this.label7.Text = "Quartz Gauge Type:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(40, 55);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(63, 13);
            this.label6.TabIndex = 2;
            this.label6.Text = "ProbeType:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(44, 32);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 13);
            this.label5.TabIndex = 1;
            this.label5.Text = "Tool Type:";
            // 
            // LWDToolDataForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(680, 391);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox2);
            this.Name = "LWDToolDataForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ToolLWDDataForm";
            this.Controls.SetChildIndex(this.btnOK, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.groupBox2, 0);
            this.Controls.SetChildIndex(this.groupBox1, 0);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindingLWDRunSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingLWDToolSource)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtRunNo;
        private System.Windows.Forms.DateTimePicker dtpRunDate;
        private System.Windows.Forms.TextBox txtToolString;
        private System.Windows.Forms.TextBox txtToolType;
        private System.Windows.Forms.TextBox txtStrainGaugeType;
        private System.Windows.Forms.TextBox txtQuartzGaugeType;
        private System.Windows.Forms.TextBox txtProbeType;
        private System.Windows.Forms.TextBox txtGeneralCommets;
        private System.Windows.Forms.TextBox txtToolConfiguration;
        private System.Windows.Forms.TextBox txtProbeDiameter;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.BindingSource bindingLWDToolSource;
        private System.Windows.Forms.BindingSource bindingLWDRunSource;
    }
}
