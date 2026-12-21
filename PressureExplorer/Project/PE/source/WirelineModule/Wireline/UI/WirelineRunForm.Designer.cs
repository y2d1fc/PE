using RWeb6.FW.Persistence;
namespace RWeb.Wireline.UI
{
    partial class WirelineRunForm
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

            //close the session
            SessionManager.GetInstance().CloseSession(this._sessionKey);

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
            System.Windows.Forms.Label mudCheckedDateLabel;
            this.label1 = new System.Windows.Forms.Label();
            this.txtRunNumber = new System.Windows.Forms.TextBox();
            this.bindingSourceWirelineRun = new System.Windows.Forms.BindingSource(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.dateTimePicker3 = new System.Windows.Forms.DateTimePicker();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.ultraColorPicker = new Infragistics.Win.UltraWinEditors.UltraColorPicker();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cboMudCheckedDate = new System.Windows.Forms.ComboBox();
            this.lblMaxBHTDepth = new System.Windows.Forms.Label();
            this.lblMaxBHT = new System.Windows.Forms.Label();
            this.lblRTD = new System.Windows.Forms.Label();
            this.lblRFD = new System.Windows.Forms.Label();
            this.txtMaxBHTDepth = new System.Windows.Forms.TextBox();
            this.txtMaxBHT = new System.Windows.Forms.TextBox();
            this.txtRepeatToDepth = new System.Windows.Forms.TextBox();
            this.txtRepeatFromDepth = new System.Windows.Forms.TextBox();
            mudCheckedDateLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceWirelineRun)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ultraColorPicker)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(472, 322);
            this.btnOK.TabIndex = 3;
            this.btnOK.Text = "&Save";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(554, 322);
            // 
            // mudCheckedDateLabel
            // 
            mudCheckedDateLabel.AutoSize = true;
            mudCheckedDateLabel.Location = new System.Drawing.Point(62, 80);
            mudCheckedDateLabel.Name = "mudCheckedDateLabel";
            mudCheckedDateLabel.Size = new System.Drawing.Size(101, 13);
            mudCheckedDateLabel.TabIndex = 24;
            mudCheckedDateLabel.Text = "Mud Checked Date:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(93, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Run Number:";
            // 
            // txtRunNumber
            // 
            this.txtRunNumber.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceWirelineRun, "RunNumber", true));
            this.txtRunNumber.Location = new System.Drawing.Point(169, 29);
            this.txtRunNumber.MaxLength = 10;
            this.txtRunNumber.Name = "txtRunNumber";
            this.txtRunNumber.Size = new System.Drawing.Size(64, 21);
            this.txtRunNumber.TabIndex = 0;
            // 
            // bindingSourceWirelineRun
            // 
            this.bindingSourceWirelineRun.DataSource = typeof(RWeb6.BO.Wireline.WirelineRun);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(107, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Run Date:";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.CustomFormat = "dd-MMM-yyyy";
            this.dateTimePicker1.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.bindingSourceWirelineRun, "RunDate", true));
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker1.Location = new System.Drawing.Point(169, 52);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(156, 21);
            this.dateTimePicker1.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(101, 101);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Tool String:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 125);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(147, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "Time Date Logger on Bottom:";
            // 
            // textBox2
            // 
            this.textBox2.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceWirelineRun, "ToolString", true));
            this.textBox2.Location = new System.Drawing.Point(169, 98);
            this.textBox2.MaxLength = 75;
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(156, 21);
            this.textBox2.TabIndex = 3;
            // 
            // dateTimePicker3
            // 
            this.dateTimePicker3.CustomFormat = "dd-MMM-yyyy HH:mm";
            this.dateTimePicker3.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.bindingSourceWirelineRun, "DateTimeOnBottom", true));
            this.dateTimePicker3.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker3.Location = new System.Drawing.Point(169, 121);
            this.dateTimePicker3.Name = "dateTimePicker3";
            this.dateTimePicker3.Size = new System.Drawing.Size(156, 21);
            this.dateTimePicker3.TabIndex = 4;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.textBox3);
            this.groupBox1.Location = new System.Drawing.Point(12, 181);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(618, 121);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Comments";
            // 
            // textBox3
            // 
            this.textBox3.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceWirelineRun, "Comments", true));
            this.textBox3.Location = new System.Drawing.Point(6, 20);
            this.textBox3.Multiline = true;
            this.textBox3.Name = "textBox3";
            this.textBox3.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox3.Size = new System.Drawing.Size(606, 95);
            this.textBox3.TabIndex = 0;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(12, 313);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(71, 13);
            this.label12.TabIndex = 25;
            this.label12.Text = "Series Color :";
            this.label12.Visible = false;
            // 
            // ultraColorPicker
            // 
            this.ultraColorPicker.Location = new System.Drawing.Point(89, 308);
            this.ultraColorPicker.Name = "ultraColorPicker";
            this.ultraColorPicker.Size = new System.Drawing.Size(139, 22);
            this.ultraColorPicker.TabIndex = 26;
            this.ultraColorPicker.Text = "Control";
            this.ultraColorPicker.Visible = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cboMudCheckedDate);
            this.groupBox2.Controls.Add(this.lblMaxBHTDepth);
            this.groupBox2.Controls.Add(this.lblMaxBHT);
            this.groupBox2.Controls.Add(this.lblRTD);
            this.groupBox2.Controls.Add(this.lblRFD);
            this.groupBox2.Controls.Add(this.txtMaxBHTDepth);
            this.groupBox2.Controls.Add(this.txtMaxBHT);
            this.groupBox2.Controls.Add(this.txtRepeatToDepth);
            this.groupBox2.Controls.Add(this.txtRepeatFromDepth);
            this.groupBox2.Controls.Add(mudCheckedDateLabel);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.txtRunNumber);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.dateTimePicker1);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.textBox2);
            this.groupBox2.Controls.Add(this.dateTimePicker3);
            this.groupBox2.Location = new System.Drawing.Point(15, 6);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(615, 169);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Wireline Run Details";
            // 
            // cboMudCheckedDate
            // 
            this.cboMudCheckedDate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMudCheckedDate.FormatString = "dd-MMM-yyyy";
            this.cboMudCheckedDate.FormattingEnabled = true;
            this.cboMudCheckedDate.Location = new System.Drawing.Point(169, 75);
            this.cboMudCheckedDate.Name = "cboMudCheckedDate";
            this.cboMudCheckedDate.Size = new System.Drawing.Size(156, 21);
            this.cboMudCheckedDate.TabIndex = 2;
            // 
            // lblMaxBHTDepth
            // 
            this.lblMaxBHTDepth.AutoSize = true;
            this.lblMaxBHTDepth.Location = new System.Drawing.Point(364, 125);
            this.lblMaxBHTDepth.Margin = new System.Windows.Forms.Padding(3, 0, 10, 0);
            this.lblMaxBHTDepth.Name = "lblMaxBHTDepth";
            this.lblMaxBHTDepth.Size = new System.Drawing.Size(85, 13);
            this.lblMaxBHTDepth.TabIndex = 28;
            this.lblMaxBHTDepth.Text = "Max BHT Depth:";
            // 
            // lblMaxBHT
            // 
            this.lblMaxBHT.AutoSize = true;
            this.lblMaxBHT.Location = new System.Drawing.Point(392, 101);
            this.lblMaxBHT.Margin = new System.Windows.Forms.Padding(3, 0, 10, 0);
            this.lblMaxBHT.Name = "lblMaxBHT";
            this.lblMaxBHT.Size = new System.Drawing.Size(53, 13);
            this.lblMaxBHT.TabIndex = 27;
            this.lblMaxBHT.Text = "Max BHT:";
            // 
            // lblRTD
            // 
            this.lblRTD.AutoSize = true;
            this.lblRTD.Location = new System.Drawing.Point(356, 80);
            this.lblRTD.Margin = new System.Windows.Forms.Padding(3, 0, 10, 0);
            this.lblRTD.Name = "lblRTD";
            this.lblRTD.Size = new System.Drawing.Size(93, 13);
            this.lblRTD.TabIndex = 26;
            this.lblRTD.Text = "Repeat To Depth:";
            // 
            // lblRFD
            // 
            this.lblRFD.AutoSize = true;
            this.lblRFD.Location = new System.Drawing.Point(344, 56);
            this.lblRFD.Name = "lblRFD";
            this.lblRFD.Size = new System.Drawing.Size(105, 13);
            this.lblRFD.TabIndex = 25;
            this.lblRFD.Text = "Repeat From Depth:";
            // 
            // txtMaxBHTDepth
            // 
            this.txtMaxBHTDepth.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceWirelineRun, "MaxBHTDepth", true));
            this.txtMaxBHTDepth.Location = new System.Drawing.Point(475, 125);
            this.txtMaxBHTDepth.Name = "txtMaxBHTDepth";
            this.txtMaxBHTDepth.Size = new System.Drawing.Size(106, 21);
            this.txtMaxBHTDepth.TabIndex = 8;
            this.txtMaxBHTDepth.Validating += new System.ComponentModel.CancelEventHandler(this.QtyBaseTextBox_Validating);
            // 
            // txtMaxBHT
            // 
            this.txtMaxBHT.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceWirelineRun, "MaxBHT", true));
            this.txtMaxBHT.Location = new System.Drawing.Point(475, 101);
            this.txtMaxBHT.Name = "txtMaxBHT";
            this.txtMaxBHT.Size = new System.Drawing.Size(106, 21);
            this.txtMaxBHT.TabIndex = 7;
            this.txtMaxBHT.Validating += new System.ComponentModel.CancelEventHandler(this.QtyBaseTextBox_Validating);
            // 
            // txtRepeatToDepth
            // 
            this.txtRepeatToDepth.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceWirelineRun, "RepeatToDepth", true));
            this.txtRepeatToDepth.Location = new System.Drawing.Point(475, 76);
            this.txtRepeatToDepth.Name = "txtRepeatToDepth";
            this.txtRepeatToDepth.Size = new System.Drawing.Size(106, 21);
            this.txtRepeatToDepth.TabIndex = 6;
            this.txtRepeatToDepth.Validating += new System.ComponentModel.CancelEventHandler(this.QtyBaseTextBox_Validating);
            // 
            // txtRepeatFromDepth
            // 
            this.txtRepeatFromDepth.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceWirelineRun, "RepeatFromDepth", true));
            this.txtRepeatFromDepth.Location = new System.Drawing.Point(475, 52);
            this.txtRepeatFromDepth.Name = "txtRepeatFromDepth";
            this.txtRepeatFromDepth.Size = new System.Drawing.Size(106, 21);
            this.txtRepeatFromDepth.TabIndex = 5;
            this.txtRepeatFromDepth.Validating += new System.ComponentModel.CancelEventHandler(this.QtyBaseTextBox_Validating);
            // 
            // WirelineRunForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(641, 357);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.ultraColorPicker);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.groupBox1);
            this.Name = "WirelineRunForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Logging Run";
            this.Load += new System.EventHandler(this.WirelineRunForm_Load);
            this.Controls.SetChildIndex(this.btnOK, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.groupBox1, 0);
            this.Controls.SetChildIndex(this.label12, 0);
            this.Controls.SetChildIndex(this.ultraColorPicker, 0);
            this.Controls.SetChildIndex(this.groupBox2, 0);
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceWirelineRun)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ultraColorPicker)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtRunNumber;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.DateTimePicker dateTimePicker3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.BindingSource bindingSourceWirelineRun;
        private System.Windows.Forms.Label label12;
        private Infragistics.Win.UltraWinEditors.UltraColorPicker ultraColorPicker;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtMaxBHTDepth;
        private System.Windows.Forms.TextBox txtMaxBHT;
        private System.Windows.Forms.TextBox txtRepeatToDepth;
        private System.Windows.Forms.TextBox txtRepeatFromDepth;
        private System.Windows.Forms.Label lblRFD;
        private System.Windows.Forms.Label lblMaxBHTDepth;
        private System.Windows.Forms.Label lblMaxBHT;
        private System.Windows.Forms.Label lblRTD;
        private System.Windows.Forms.ComboBox cboMudCheckedDate;
    }
}