using RWeb.Infrastructure.Interface;
using RWeb.Wireline.UI;
using RWeb6.FW.Persistence;

using System.ComponentModel;
using System.Windows.Forms;

namespace RWeb.Importer
{
    partial class ImporterDialog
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

            SessionManager.GetInstance().CloseSession(SessionKey);

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Infragistics.Win.UltraWinEditors.EditorButton editorButton1 = new Infragistics.Win.UltraWinEditors.EditorButton();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            Infragistics.Win.Appearance appearance27 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance28 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance29 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance30 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance31 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance32 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance33 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance34 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance35 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance36 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance37 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance38 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance39 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance40 = new Infragistics.Win.Appearance();
            Infragistics.Win.UltraWinGrid.UltraGridLayout ultraGridLayout1 = new Infragistics.Win.UltraWinGrid.UltraGridLayout();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImporterDialog));
            Infragistics.Win.Appearance appearance1 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance2 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance3 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance4 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance5 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance6 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance7 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance8 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance9 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance10 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance11 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance12 = new Infragistics.Win.Appearance();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.txtFilePath = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.nudDataRow = new System.Windows.Forms.NumericUpDown();
            this.nudUnitRow = new System.Windows.Forms.NumericUpDown();
            this.nudHeaderRow = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.chkUnit = new System.Windows.Forms.CheckBox();
            this.chkHeader = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtDelimiter = new System.Windows.Forms.TextBox();
            this.rbtOther = new System.Windows.Forms.RadioButton();
            this.rbtComma = new System.Windows.Forms.RadioButton();
            this.rbtTab = new System.Windows.Forms.RadioButton();
            this.lblPreview = new System.Windows.Forms.Label();
            this.dgvPreview = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label7 = new System.Windows.Forms.Label();
            this.rbWireline = new System.Windows.Forms.RadioButton();
            this.rbLWD = new System.Windows.Forms.RadioButton();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.lblSelectedRowsCount = new System.Windows.Forms.Label();
            this.chkSelectUnselectRows = new System.Windows.Forms.CheckBox();
            this.dgvImportSheet = new Infragistics.Win.UltraWinGrid.UltraGrid();
            this.panel4 = new System.Windows.Forms.Panel();
            this.wirelineRunSelector = new RWeb.Wireline.UI.WirelineRunSelector();
            this.panelFinish = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panelOptData = new System.Windows.Forms.Panel();
            this.gboHelperRun = new System.Windows.Forms.GroupBox();
            this.txtHelperRunNumber = new System.Windows.Forms.TextBox();
            this.lblHelperRunNumber = new System.Windows.Forms.Label();
            this.gboHelperSuite = new System.Windows.Forms.GroupBox();
            this.cboHelperServiceCompany = new Infragistics.Win.UltraWinGrid.UltraCombo();
            this.txtHelperSuiteNumber = new System.Windows.Forms.TextBox();
            this.lblHelperSuiteNumber = new System.Windows.Forms.Label();
            this.lblHelperSuiteCompany = new System.Windows.Forms.Label();
            this.gboHelperWell = new System.Windows.Forms.GroupBox();
            this.txtHelperWellName = new System.Windows.Forms.TextBox();
            this.lblHelperWellName = new System.Windows.Forms.Label();
            this.cboHelperWellRigKbUnit = new System.Windows.Forms.ComboBox();
            this.txtHelperWellRigKb = new System.Windows.Forms.TextBox();
            this.lblHelperRigKb = new System.Windows.Forms.Label();
            this.cboHelperWellPurpose = new System.Windows.Forms.ComboBox();
            this.lblHelperWellPurpose = new System.Windows.Forms.Label();
            this.gboHelperProject = new System.Windows.Forms.GroupBox();
            this.radHelperCustom = new System.Windows.Forms.RadioButton();
            this.radHelperAPI = new System.Windows.Forms.RadioButton();
            this.radHelperImperial = new System.Windows.Forms.RadioButton();
            this.radHelperMetric = new System.Windows.Forms.RadioButton();
            this.txtHelperProjectName = new System.Windows.Forms.TextBox();
            this.lblHelperUnitSystem = new System.Windows.Forms.Label();
            this.lblHelperProjectName = new System.Windows.Forms.Label();
            this.lblWizardStepMsg = new System.Windows.Forms.Label();
            this.lblDummiLine = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtFilePath)).BeginInit();
            this.panel2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDataRow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUnitRow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHeaderRow)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPreview)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvImportSheet)).BeginInit();
            this.panel4.SuspendLayout();
            this.panelFinish.SuspendLayout();
            this.panelOptData.SuspendLayout();
            this.gboHelperRun.SuspendLayout();
            this.gboHelperSuite.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboHelperServiceCompany)).BeginInit();
            this.gboHelperWell.SuspendLayout();
            this.gboHelperProject.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(259, 343);
            // 
            // btnBack
            // 
            this.btnBack.Enabled = false;
            this.btnBack.Location = new System.Drawing.Point(340, 343);
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnNext
            // 
            this.btnNext.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnNext.Location = new System.Drawing.Point(421, 343);
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnFinish
            // 
            this.btnFinish.Enabled = false;
            this.btnFinish.Location = new System.Drawing.Point(502, 343);
            this.btnFinish.Click += new System.EventHandler(this.btnFinish_Click);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.txtFilePath);
            this.panel1.Location = new System.Drawing.Point(17, 37);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(585, 282);
            this.panel1.TabIndex = 4;
            this.panel1.Visible = false;
            this.panel1.VisibleChanged += new System.EventHandler(this.panel1_VisibleChanged);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 134);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Import File:";
            // 
            // txtFilePath
            // 
            this.txtFilePath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            editorButton1.Text = "...";
            this.txtFilePath.ButtonsRight.Add(editorButton1);
            this.txtFilePath.Location = new System.Drawing.Point(89, 129);
            this.txtFilePath.Name = "txtFilePath";
            this.txtFilePath.Size = new System.Drawing.Size(468, 22);
            this.txtFilePath.TabIndex = 2;
            this.txtFilePath.EditorButtonClick += new Infragistics.Win.UltraWinEditors.EditorButtonEventHandler(this.txtFilePath_EditorButtonClick);
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.Controls.Add(this.groupBox2);
            this.panel2.Controls.Add(this.groupBox3);
            this.panel2.Controls.Add(this.groupBox1);
            this.panel2.Controls.Add(this.lblPreview);
            this.panel2.Controls.Add(this.dgvPreview);
            this.panel2.Location = new System.Drawing.Point(17, 36);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(585, 282);
            this.panel2.TabIndex = 5;
            this.panel2.Visible = false;
            this.panel2.VisibleChanged += new System.EventHandler(this.panel2_VisibleChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.nudDataRow);
            this.groupBox2.Controls.Add(this.nudUnitRow);
            this.groupBox2.Controls.Add(this.nudHeaderRow);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.chkUnit);
            this.groupBox2.Controls.Add(this.chkHeader);
            this.groupBox2.Location = new System.Drawing.Point(211, 14);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(180, 86); //150
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Import Information";

            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.rbLWD);
            this.groupBox3.Controls.Add(this.rbWireline);
            this.groupBox3.Location = new System.Drawing.Point(411, 14);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(150, 86);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Run Type";
            // 
            // nudDataRow
            // 
            this.nudDataRow.Location = new System.Drawing.Point(110, 57);
            this.nudDataRow.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudDataRow.Name = "nudDataRow";
            this.nudDataRow.Size = new System.Drawing.Size(37, 21);
            this.nudDataRow.TabIndex = 5;
            this.nudDataRow.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // nudUnitRow
            // 
            this.nudUnitRow.Location = new System.Drawing.Point(110, 35);
            this.nudUnitRow.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudUnitRow.Name = "nudUnitRow";
            this.nudUnitRow.Size = new System.Drawing.Size(37, 21);
            this.nudUnitRow.TabIndex = 4;
            this.nudUnitRow.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // nudHeaderRow
            // 
            this.nudHeaderRow.Location = new System.Drawing.Point(110, 13);
            this.nudHeaderRow.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudHeaderRow.Name = "nudHeaderRow";
            this.nudHeaderRow.Size = new System.Drawing.Size(37, 21);
            this.nudHeaderRow.TabIndex = 3;
            this.nudHeaderRow.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(33, 63);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Data Row:";
            // 
            // chkUnit
            // 
            this.chkUnit.AutoSize = true;
            this.chkUnit.Checked = true;
            this.chkUnit.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkUnit.Location = new System.Drawing.Point(18, 39);
            this.chkUnit.Name = "chkUnit";
            this.chkUnit.Size = new System.Drawing.Size(73, 17);
            this.chkUnit.TabIndex = 1;
            this.chkUnit.Text = "Unit Row:";
            this.chkUnit.UseVisualStyleBackColor = true;
            // 
            // chkHeader
            // 
            this.chkHeader.AutoSize = true;
            this.chkHeader.Checked = true;
            this.chkHeader.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHeader.Location = new System.Drawing.Point(18, 16);
            this.chkHeader.Name = "chkHeader";
            this.chkHeader.Size = new System.Drawing.Size(89, 17);
            this.chkHeader.TabIndex = 0;
            this.chkHeader.Text = "&Header Row:";
            this.chkHeader.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtDelimiter);
            this.groupBox1.Controls.Add(this.rbtOther);
            this.groupBox1.Controls.Add(this.rbtComma);
            this.groupBox1.Controls.Add(this.rbtTab);
            this.groupBox1.Location = new System.Drawing.Point(11, 14);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(186, 86);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Delimiter";
            // 
            // txtDelimiter
            // 
            this.txtDelimiter.Location = new System.Drawing.Point(78, 57);
            this.txtDelimiter.MaxLength = 1;
            this.txtDelimiter.Name = "txtDelimiter";
            this.txtDelimiter.Size = new System.Drawing.Size(47, 21);
            this.txtDelimiter.TabIndex = 5;
            // 
            // rbtOther
            // 
            this.rbtOther.AutoSize = true;
            this.rbtOther.Location = new System.Drawing.Point(6, 59);
            this.rbtOther.Name = "rbtOther";
            this.rbtOther.Size = new System.Drawing.Size(53, 17);
            this.rbtOther.TabIndex = 4;
            this.rbtOther.Text = "Other";
            this.rbtOther.UseVisualStyleBackColor = true;
            // 
            // rbtComma
            // 
            this.rbtComma.AutoSize = true;
            this.rbtComma.Checked = true;
            this.rbtComma.Location = new System.Drawing.Point(6, 36);
            this.rbtComma.Name = "rbtComma";
            this.rbtComma.Size = new System.Drawing.Size(60, 17);
            this.rbtComma.TabIndex = 3;
            this.rbtComma.TabStop = true;
            this.rbtComma.Text = "Comma";
            this.rbtComma.UseVisualStyleBackColor = true;
            // 
            // rbtTab
            // 
            this.rbtTab.AutoSize = true;
            this.rbtTab.Location = new System.Drawing.Point(6, 13);
            this.rbtTab.Name = "rbtTab";
            this.rbtTab.Size = new System.Drawing.Size(43, 17);
            this.rbtTab.TabIndex = 2;
            this.rbtTab.Text = "Tab";
            this.rbtTab.UseVisualStyleBackColor = true;
            // 
            // lblPreview
            // 
            this.lblPreview.AutoSize = true;
            this.lblPreview.Location = new System.Drawing.Point(8, 114);
            this.lblPreview.Name = "lblPreview";
            this.lblPreview.Size = new System.Drawing.Size(90, 13);
            this.lblPreview.TabIndex = 1;
            this.lblPreview.Text = "Preview of file #.";
            // 
            // dgvPreview
            // 
            this.dgvPreview.AllowUserToAddRows = false;
            this.dgvPreview.AllowUserToDeleteRows = false;
            this.dgvPreview.AllowUserToResizeColumns = false;
            this.dgvPreview.AllowUserToResizeRows = false;
            this.dgvPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPreview.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgvPreview.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgvPreview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPreview.ColumnHeadersVisible = false;
            this.dgvPreview.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvPreview.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvPreview.Location = new System.Drawing.Point(11, 142);
            this.dgvPreview.Name = "dgvPreview";
            this.dgvPreview.ReadOnly = true;
            this.dgvPreview.RowHeadersVisible = false;
            this.dgvPreview.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPreview.Size = new System.Drawing.Size(549, 120);
            this.dgvPreview.TabIndex = 0;
            // 
            // Column1
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.ControlDark;
            this.Column1.DefaultCellStyle = dataGridViewCellStyle1;
            this.Column1.HeaderText = "";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 30;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 450;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(33, 17);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(34, 13);
            this.label7.TabIndex = 7;
            this.label7.Text = "Type:";
            // 
            // rbWireline
            // 
            this.rbWireline.AutoSize = true;
            this.rbWireline.Checked = true;
            this.rbWireline.Location = new System.Drawing.Point(68, 17);
            this.rbWireline.Name = "rbWireline";
            this.rbWireline.Size = new System.Drawing.Size(63, 17);
            this.rbWireline.TabIndex = 8;
            this.rbWireline.TabStop = true;
            this.rbWireline.Text = "Wireline";
            this.rbWireline.UseVisualStyleBackColor = true;
            this.rbWireline.CheckedChanged += new System.EventHandler(this.rbWireline_CheckedChanged);
            // 
            // rbLWD
            // 
            this.rbLWD.AutoSize = true;
            this.rbLWD.Location = new System.Drawing.Point(68, 41);
            this.rbLWD.Name = "rbLWD";
            this.rbLWD.Size = new System.Drawing.Size(50, 17);
            this.rbLWD.TabIndex = 9;
            this.rbLWD.TabStop = true;
            this.rbLWD.Text = "LWD";
            this.rbLWD.UseVisualStyleBackColor = true;
            this.rbLWD.CheckedChanged += new System.EventHandler(this.rbLWD_CheckedChanged);
            // 
            // openFileDialog
            // 
            this.openFileDialog.RestoreDirectory = true;
            // 
            // panel3
            // 
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.lblSelectedRowsCount);
            this.panel3.Controls.Add(this.chkSelectUnselectRows);
            this.panel3.Controls.Add(this.dgvImportSheet);
            this.panel3.Location = new System.Drawing.Point(17, 37);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(585, 282);
            this.panel3.TabIndex = 7;
            this.panel3.Visible = false;
            this.panel3.VisibleChanged += new System.EventHandler(this.panel3_VisibleChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(8, 9);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(167, 13);
            this.label6.TabIndex = 9;
            this.label6.Text = "Data Preview and Import Options";
            this.label6.Visible = false;
            // 
            // lblSelectedRowsCount
            // 
            this.lblSelectedRowsCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSelectedRowsCount.AutoSize = true;
            this.lblSelectedRowsCount.Location = new System.Drawing.Point(182, 265);
            this.lblSelectedRowsCount.Name = "lblSelectedRowsCount";
            this.lblSelectedRowsCount.Size = new System.Drawing.Size(71, 13);
            this.lblSelectedRowsCount.TabIndex = 8;
            this.lblSelectedRowsCount.Text = "Selected: 0/0";
            // 
            // chkSelectUnselectRows
            // 
            this.chkSelectUnselectRows.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkSelectUnselectRows.AutoSize = true;
            this.chkSelectUnselectRows.Checked = true;
            this.chkSelectUnselectRows.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSelectUnselectRows.Location = new System.Drawing.Point(11, 264);
            this.chkSelectUnselectRows.Name = "chkSelectUnselectRows";
            this.chkSelectUnselectRows.Size = new System.Drawing.Size(118, 17);
            this.chkSelectUnselectRows.TabIndex = 7;
            this.chkSelectUnselectRows.Text = "Select / deselect all";
            this.chkSelectUnselectRows.UseVisualStyleBackColor = true;
            this.chkSelectUnselectRows.Click += new System.EventHandler(this.chkSelectUnselectRows_Click);
            // 
            // dgvImportSheet
            // 
            this.dgvImportSheet.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            appearance27.BackColor = System.Drawing.SystemColors.Window;
            appearance27.BorderColor = System.Drawing.SystemColors.InactiveCaption;
            this.dgvImportSheet.DisplayLayout.Appearance = appearance27;
            this.dgvImportSheet.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid;
            this.dgvImportSheet.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.False;
            appearance28.BackColor = System.Drawing.SystemColors.ActiveBorder;
            appearance28.BackColor2 = System.Drawing.SystemColors.ControlDark;
            appearance28.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical;
            appearance28.BorderColor = System.Drawing.SystemColors.Window;
            this.dgvImportSheet.DisplayLayout.GroupByBox.Appearance = appearance28;
            appearance29.ForeColor = System.Drawing.SystemColors.GrayText;
            this.dgvImportSheet.DisplayLayout.GroupByBox.BandLabelAppearance = appearance29;
            this.dgvImportSheet.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid;
            appearance30.BackColor = System.Drawing.SystemColors.ControlLightLight;
            appearance30.BackColor2 = System.Drawing.SystemColors.Control;
            appearance30.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal;
            appearance30.ForeColor = System.Drawing.SystemColors.GrayText;
            this.dgvImportSheet.DisplayLayout.GroupByBox.PromptAppearance = appearance30;
            this.dgvImportSheet.DisplayLayout.MaxColScrollRegions = 1;
            this.dgvImportSheet.DisplayLayout.MaxRowScrollRegions = 1;
            appearance31.BackColor = System.Drawing.SystemColors.Window;
            appearance31.ForeColor = System.Drawing.SystemColors.ControlText;
            this.dgvImportSheet.DisplayLayout.Override.ActiveCellAppearance = appearance31;
            appearance32.BackColor = System.Drawing.SystemColors.Highlight;
            appearance32.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.dgvImportSheet.DisplayLayout.Override.ActiveRowAppearance = appearance32;
            this.dgvImportSheet.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted;
            this.dgvImportSheet.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted;
            appearance33.BackColor = System.Drawing.SystemColors.Window;
            this.dgvImportSheet.DisplayLayout.Override.CardAreaAppearance = appearance33;
            appearance34.BorderColor = System.Drawing.Color.Silver;
            appearance34.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter;
            this.dgvImportSheet.DisplayLayout.Override.CellAppearance = appearance34;
            this.dgvImportSheet.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText;
            this.dgvImportSheet.DisplayLayout.Override.CellPadding = 0;
            appearance35.ForeColor = System.Drawing.Color.Red;
            this.dgvImportSheet.DisplayLayout.Override.DataErrorCellAppearance = appearance35;
            appearance36.BackColor = System.Drawing.Color.WhiteSmoke;
            this.dgvImportSheet.DisplayLayout.Override.FixedRowAppearance = appearance36;
            this.dgvImportSheet.DisplayLayout.Override.FixedRowSortOrder = Infragistics.Win.UltraWinGrid.FixedRowSortOrder.FixOrder;
            appearance37.BackColor = System.Drawing.SystemColors.Control;
            appearance37.BackColor2 = System.Drawing.SystemColors.ControlDark;
            appearance37.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element;
            appearance37.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal;
            appearance37.BorderColor = System.Drawing.SystemColors.Window;
            this.dgvImportSheet.DisplayLayout.Override.GroupByRowAppearance = appearance37;
            appearance38.TextHAlignAsString = "Left";
            this.dgvImportSheet.DisplayLayout.Override.HeaderAppearance = appearance38;
            this.dgvImportSheet.DisplayLayout.Override.HeaderClickAction = Infragistics.Win.UltraWinGrid.HeaderClickAction.SortMulti;
            this.dgvImportSheet.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand;
            appearance39.BackColor = System.Drawing.SystemColors.Window;
            appearance39.BorderColor = System.Drawing.Color.Silver;
            this.dgvImportSheet.DisplayLayout.Override.RowAppearance = appearance39;
            this.dgvImportSheet.DisplayLayout.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.False;
            appearance40.BackColor = System.Drawing.SystemColors.ControlLight;
            this.dgvImportSheet.DisplayLayout.Override.TemplateAddRowAppearance = appearance40;
            this.dgvImportSheet.DisplayLayout.ScrollBounds = Infragistics.Win.UltraWinGrid.ScrollBounds.ScrollToFill;
            this.dgvImportSheet.DisplayLayout.ScrollStyle = Infragistics.Win.UltraWinGrid.ScrollStyle.Immediate;
            ultraGridLayout1.AutoFitStyle = Infragistics.Win.UltraWinGrid.AutoFitStyle.ResizeAllColumns;
            ultraGridLayout1.UseFixedHeaders = true;
            this.dgvImportSheet.Layouts.Add(ultraGridLayout1);
            this.dgvImportSheet.Location = new System.Drawing.Point(11, 25);
            this.dgvImportSheet.Name = "dgvImportSheet";
            this.dgvImportSheet.Size = new System.Drawing.Size(565, 233);
            this.dgvImportSheet.TabIndex = 6;
            this.dgvImportSheet.Text = "ultraGrid1";
            this.dgvImportSheet.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dgvImportSheet_KeyUp);
            this.dgvImportSheet.InitializeLayout += new Infragistics.Win.UltraWinGrid.InitializeLayoutEventHandler(this.dgvImportSheet_InitializeLayout);
            this.dgvImportSheet.CellChange += new Infragistics.Win.UltraWinGrid.CellEventHandler(this.dgvImportSheet_CellChange);
            this.dgvImportSheet.AfterCellUpdate += new Infragistics.Win.UltraWinGrid.CellEventHandler(this.dgvImportSheet_AfterCellUpdate);
            this.dgvImportSheet.BeforeCellActivate += new Infragistics.Win.UltraWinGrid.CancelableCellEventHandler(this.dgvImportSheet_BeforeCellActivate);
            // 
            // panel4
            // 
            this.panel4.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel4.Controls.Add(this.wirelineRunSelector);
            this.panel4.Location = new System.Drawing.Point(17, 37);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(585, 282);
            this.panel4.TabIndex = 8;
            this.panel4.Visible = false;
            this.panel4.VisibleChanged += new System.EventHandler(this.panel4_VisibleChanged);
            // 
            // wirelineRunSelector
            // 
            this.wirelineRunSelector.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.wirelineRunSelector.ContextMenuNode = null;
            this.wirelineRunSelector.IsCancel = false;
            this.wirelineRunSelector.Level = typeof(RWeb6.BO.Wireline.WirelineRun);
            this.wirelineRunSelector.Location = new System.Drawing.Point(11, 13);
            this.wirelineRunSelector.MultipleSelection = true;
            this.wirelineRunSelector.Name = "wirelineRunSelector";
            this.wirelineRunSelector.ObjToCheck = null;
            this.wirelineRunSelector.ShowEmptyRun = true;
            this.wirelineRunSelector.ShowToolbar = true;
            this.wirelineRunSelector.Size = new System.Drawing.Size(565, 272);
            this.wirelineRunSelector.TabIndex = 0;
            this.wirelineRunSelector.UnitSystem = ((RWeb.Infrastructure.Interface.UnitSystem)(resources.GetObject("wirelineRunSelector.UnitSystem")));
            this.wirelineRunSelector.WorkItem = null;
            // 
            // panelFinish
            // 
            this.panelFinish.Controls.Add(this.label5);
            this.panelFinish.Controls.Add(this.label4);
            this.panelFinish.Location = new System.Drawing.Point(17, 37);
            this.panelFinish.Name = "panelFinish";
            this.panelFinish.Size = new System.Drawing.Size(561, 282);
            this.panelFinish.TabIndex = 9;
            this.panelFinish.Visible = false;
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(65, 145);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(149, 15);
            this.label5.TabIndex = 1;
            this.label5.Text = "Click on Finish to execute.";
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(65, 123);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(423, 15);
            this.label4.TabIndex = 0;
            this.label4.Text = "You have successfully specified the information required to transfer the data.";
            // 
            // panelOptData
            // 
            this.panelOptData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panelOptData.Controls.Add(this.gboHelperRun);
            this.panelOptData.Controls.Add(this.gboHelperSuite);
            this.panelOptData.Controls.Add(this.gboHelperWell);
            this.panelOptData.Controls.Add(this.gboHelperProject);
            this.panelOptData.Location = new System.Drawing.Point(17, 35);
            this.panelOptData.Name = "panelOptData";
            this.panelOptData.Size = new System.Drawing.Size(585, 282);
            this.panelOptData.TabIndex = 10;
            this.panelOptData.Visible = false;
            this.panelOptData.VisibleChanged += new System.EventHandler(this.panelOptData_VisibleChanged);
            // 
            // gboHelperRun
            // 
            this.gboHelperRun.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.gboHelperRun.Controls.Add(this.txtHelperRunNumber);
            this.gboHelperRun.Controls.Add(this.lblHelperRunNumber);
            this.gboHelperRun.Location = new System.Drawing.Point(297, 138);
            this.gboHelperRun.Name = "gboHelperRun";
            this.gboHelperRun.Size = new System.Drawing.Size(280, 120);
            this.gboHelperRun.TabIndex = 0;
            this.gboHelperRun.TabStop = false;
            this.gboHelperRun.Text = "Run";
            // 
            // txtHelperRunNumber
            // 
            this.txtHelperRunNumber.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtHelperRunNumber.Location = new System.Drawing.Point(118, 38);
            this.txtHelperRunNumber.Name = "txtHelperRunNumber";
            this.txtHelperRunNumber.Size = new System.Drawing.Size(151, 21);
            this.txtHelperRunNumber.TabIndex = 3;
            // 
            // lblHelperRunNumber
            // 
            this.lblHelperRunNumber.AutoSize = true;
            this.lblHelperRunNumber.Location = new System.Drawing.Point(39, 41);
            this.lblHelperRunNumber.Name = "lblHelperRunNumber";
            this.lblHelperRunNumber.Size = new System.Drawing.Size(73, 13);
            this.lblHelperRunNumber.TabIndex = 2;
            this.lblHelperRunNumber.Text = "Run Number :";
            // 
            // gboHelperSuite
            // 
            this.gboHelperSuite.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)));
            this.gboHelperSuite.Controls.Add(this.cboHelperServiceCompany);
            this.gboHelperSuite.Controls.Add(this.txtHelperSuiteNumber);
            this.gboHelperSuite.Controls.Add(this.lblHelperSuiteNumber);
            this.gboHelperSuite.Controls.Add(this.lblHelperSuiteCompany);
            this.gboHelperSuite.Location = new System.Drawing.Point(11, 138);
            this.gboHelperSuite.Name = "gboHelperSuite";
            this.gboHelperSuite.Size = new System.Drawing.Size(280, 120);
            this.gboHelperSuite.TabIndex = 0;
            this.gboHelperSuite.TabStop = false;
            this.gboHelperSuite.Text = "Suite";
            // 
            // cboHelperServiceCompany
            // 
            this.cboHelperServiceCompany.AutoEdit = false;
            this.cboHelperServiceCompany.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            appearance1.BackColor = System.Drawing.SystemColors.Window;
            appearance1.BorderColor = System.Drawing.SystemColors.InactiveCaption;
            this.cboHelperServiceCompany.DisplayLayout.Appearance = appearance1;
            this.cboHelperServiceCompany.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid;
            this.cboHelperServiceCompany.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.False;
            appearance2.BackColor = System.Drawing.SystemColors.ActiveBorder;
            appearance2.BackColor2 = System.Drawing.SystemColors.ControlDark;
            appearance2.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical;
            appearance2.BorderColor = System.Drawing.SystemColors.Window;
            this.cboHelperServiceCompany.DisplayLayout.GroupByBox.Appearance = appearance2;
            appearance3.ForeColor = System.Drawing.SystemColors.GrayText;
            this.cboHelperServiceCompany.DisplayLayout.GroupByBox.BandLabelAppearance = appearance3;
            this.cboHelperServiceCompany.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid;
            appearance4.BackColor = System.Drawing.SystemColors.ControlLightLight;
            appearance4.BackColor2 = System.Drawing.SystemColors.Control;
            appearance4.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal;
            appearance4.ForeColor = System.Drawing.SystemColors.GrayText;
            this.cboHelperServiceCompany.DisplayLayout.GroupByBox.PromptAppearance = appearance4;
            this.cboHelperServiceCompany.DisplayLayout.MaxColScrollRegions = 1;
            this.cboHelperServiceCompany.DisplayLayout.MaxRowScrollRegions = 1;
            appearance5.BackColor = System.Drawing.SystemColors.Window;
            appearance5.ForeColor = System.Drawing.SystemColors.ControlText;
            this.cboHelperServiceCompany.DisplayLayout.Override.ActiveCellAppearance = appearance5;
            appearance6.BackColor = System.Drawing.SystemColors.Highlight;
            appearance6.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.cboHelperServiceCompany.DisplayLayout.Override.ActiveRowAppearance = appearance6;
            this.cboHelperServiceCompany.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted;
            this.cboHelperServiceCompany.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted;
            appearance7.BackColor = System.Drawing.SystemColors.Window;
            this.cboHelperServiceCompany.DisplayLayout.Override.CardAreaAppearance = appearance7;
            appearance8.BorderColor = System.Drawing.Color.Silver;
            appearance8.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter;
            this.cboHelperServiceCompany.DisplayLayout.Override.CellAppearance = appearance8;
            this.cboHelperServiceCompany.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText;
            this.cboHelperServiceCompany.DisplayLayout.Override.CellPadding = 0;
            appearance9.BackColor = System.Drawing.SystemColors.Control;
            appearance9.BackColor2 = System.Drawing.SystemColors.ControlDark;
            appearance9.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element;
            appearance9.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal;
            appearance9.BorderColor = System.Drawing.SystemColors.Window;
            this.cboHelperServiceCompany.DisplayLayout.Override.GroupByRowAppearance = appearance9;
            appearance10.TextHAlignAsString = "Left";
            this.cboHelperServiceCompany.DisplayLayout.Override.HeaderAppearance = appearance10;
            this.cboHelperServiceCompany.DisplayLayout.Override.HeaderClickAction = Infragistics.Win.UltraWinGrid.HeaderClickAction.SortMulti;
            this.cboHelperServiceCompany.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand;
            appearance11.BackColor = System.Drawing.SystemColors.Window;
            appearance11.BorderColor = System.Drawing.Color.Silver;
            this.cboHelperServiceCompany.DisplayLayout.Override.RowAppearance = appearance11;
            this.cboHelperServiceCompany.DisplayLayout.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.False;
            appearance12.BackColor = System.Drawing.SystemColors.ControlLight;
            this.cboHelperServiceCompany.DisplayLayout.Override.TemplateAddRowAppearance = appearance12;
            this.cboHelperServiceCompany.DisplayLayout.ScrollBounds = Infragistics.Win.UltraWinGrid.ScrollBounds.ScrollToFill;
            this.cboHelperServiceCompany.DisplayLayout.ScrollStyle = Infragistics.Win.UltraWinGrid.ScrollStyle.Immediate;
            this.cboHelperServiceCompany.DisplayLayout.ViewStyleBand = Infragistics.Win.UltraWinGrid.ViewStyleBand.OutlookGroupBy;
            this.cboHelperServiceCompany.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Default;
            this.cboHelperServiceCompany.DropDownStyle = Infragistics.Win.UltraWinGrid.UltraComboStyle.DropDownList;
            this.cboHelperServiceCompany.Location = new System.Drawing.Point(105, 68);
            this.cboHelperServiceCompany.Name = "cboHelperServiceCompany";
            this.cboHelperServiceCompany.NullText = "Please Select";
            this.cboHelperServiceCompany.Size = new System.Drawing.Size(152, 23);
            this.cboHelperServiceCompany.TabIndex = 11;
            this.cboHelperServiceCompany.AfterDropDown += new System.EventHandler(this.cboHelperServiceCompany_AfterDropDown);
            // 
            // txtHelperSuiteNumber
            // 
            this.txtHelperSuiteNumber.Location = new System.Drawing.Point(105, 38);
            this.txtHelperSuiteNumber.Name = "txtHelperSuiteNumber";
            this.txtHelperSuiteNumber.Size = new System.Drawing.Size(152, 21);
            this.txtHelperSuiteNumber.TabIndex = 10;
            // 
            // lblHelperSuiteNumber
            // 
            this.lblHelperSuiteNumber.AutoSize = true;
            this.lblHelperSuiteNumber.Location = new System.Drawing.Point(25, 41);
            this.lblHelperSuiteNumber.Name = "lblHelperSuiteNumber";
            this.lblHelperSuiteNumber.Size = new System.Drawing.Size(78, 13);
            this.lblHelperSuiteNumber.TabIndex = 9;
            this.lblHelperSuiteNumber.Text = "Suite Number :";
            // 
            // lblHelperSuiteCompany
            // 
            this.lblHelperSuiteCompany.AutoSize = true;
            this.lblHelperSuiteCompany.Location = new System.Drawing.Point(6, 70);
            this.lblHelperSuiteCompany.Name = "lblHelperSuiteCompany";
            this.lblHelperSuiteCompany.Size = new System.Drawing.Size(97, 13);
            this.lblHelperSuiteCompany.TabIndex = 7;
            this.lblHelperSuiteCompany.Text = "Service Company :";
            // 
            // gboHelperWell
            // 
            this.gboHelperWell.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.gboHelperWell.Controls.Add(this.txtHelperWellName);
            this.gboHelperWell.Controls.Add(this.lblHelperWellName);
            this.gboHelperWell.Controls.Add(this.cboHelperWellRigKbUnit);
            this.gboHelperWell.Controls.Add(this.txtHelperWellRigKb);
            this.gboHelperWell.Controls.Add(this.lblHelperRigKb);
            this.gboHelperWell.Controls.Add(this.cboHelperWellPurpose);
            this.gboHelperWell.Controls.Add(this.lblHelperWellPurpose);
            this.gboHelperWell.Location = new System.Drawing.Point(296, 11);
            this.gboHelperWell.Name = "gboHelperWell";
            this.gboHelperWell.Size = new System.Drawing.Size(280, 120);
            this.gboHelperWell.TabIndex = 0;
            this.gboHelperWell.TabStop = false;
            this.gboHelperWell.Text = "Well";
            // 
            // txtHelperWellName
            // 
            this.txtHelperWellName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtHelperWellName.Location = new System.Drawing.Point(123, 26);
            this.txtHelperWellName.Name = "txtHelperWellName";
            this.txtHelperWellName.Size = new System.Drawing.Size(151, 21);
            this.txtHelperWellName.TabIndex = 6;
            this.txtHelperWellName.Text = "New Well";
            // 
            // lblHelperWellName
            // 
            this.lblHelperWellName.AutoSize = true;
            this.lblHelperWellName.Location = new System.Drawing.Point(53, 29);
            this.lblHelperWellName.Name = "lblHelperWellName";
            this.lblHelperWellName.Size = new System.Drawing.Size(64, 13);
            this.lblHelperWellName.TabIndex = 5;
            this.lblHelperWellName.Text = "Well Name :";
            // 
            // cboHelperWellRigKbUnit
            // 
            this.cboHelperWellRigKbUnit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboHelperWellRigKbUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHelperWellRigKbUnit.FormattingEnabled = true;
            this.cboHelperWellRigKbUnit.Location = new System.Drawing.Point(229, 81);
            this.cboHelperWellRigKbUnit.Name = "cboHelperWellRigKbUnit";
            this.cboHelperWellRigKbUnit.Size = new System.Drawing.Size(45, 21);
            this.cboHelperWellRigKbUnit.TabIndex = 4;
            // 
            // txtHelperWellRigKb
            // 
            this.txtHelperWellRigKb.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtHelperWellRigKb.Location = new System.Drawing.Point(123, 81);
            this.txtHelperWellRigKb.Name = "txtHelperWellRigKb";
            this.txtHelperWellRigKb.Size = new System.Drawing.Size(100, 21);
            this.txtHelperWellRigKb.TabIndex = 3;
            // 
            // lblHelperRigKb
            // 
            this.lblHelperRigKb.AutoSize = true;
            this.lblHelperRigKb.Location = new System.Drawing.Point(6, 84);
            this.lblHelperRigKb.Name = "lblHelperRigKb";
            this.lblHelperRigKb.Size = new System.Drawing.Size(112, 13);
            this.lblHelperRigKb.TabIndex = 2;
            this.lblHelperRigKb.Text = "Rig KB Above Datum :";
            // 
            // cboHelperWellPurpose
            // 
            this.cboHelperWellPurpose.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.cboHelperWellPurpose.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHelperWellPurpose.FormattingEnabled = true;
            this.cboHelperWellPurpose.Location = new System.Drawing.Point(123, 53);
            this.cboHelperWellPurpose.Name = "cboHelperWellPurpose";
            this.cboHelperWellPurpose.Size = new System.Drawing.Size(152, 21);
            this.cboHelperWellPurpose.TabIndex = 1;
            this.cboHelperWellPurpose.DropDown += new System.EventHandler(this.cboHelperWellPurpose_DropDown);
            // 
            // lblHelperWellPurpose
            // 
            this.lblHelperWellPurpose.AutoSize = true;
            this.lblHelperWellPurpose.Location = new System.Drawing.Point(64, 55);
            this.lblHelperWellPurpose.Name = "lblHelperWellPurpose";
            this.lblHelperWellPurpose.Size = new System.Drawing.Size(53, 13);
            this.lblHelperWellPurpose.TabIndex = 0;
            this.lblHelperWellPurpose.Text = "Purpose :";
            // 
            // gboHelperProject
            // 
            this.gboHelperProject.Controls.Add(this.radHelperCustom);
            this.gboHelperProject.Controls.Add(this.radHelperAPI);
            this.gboHelperProject.Controls.Add(this.radHelperImperial);
            this.gboHelperProject.Controls.Add(this.radHelperMetric);
            this.gboHelperProject.Controls.Add(this.txtHelperProjectName);
            this.gboHelperProject.Controls.Add(this.lblHelperUnitSystem);
            this.gboHelperProject.Controls.Add(this.lblHelperProjectName);
            this.gboHelperProject.Location = new System.Drawing.Point(11, 10);
            this.gboHelperProject.Name = "gboHelperProject";
            this.gboHelperProject.Size = new System.Drawing.Size(280, 120);
            this.gboHelperProject.TabIndex = 0;
            this.gboHelperProject.TabStop = false;
            this.gboHelperProject.Text = "Project";
            // 
            // radHelperCustom
            // 
            this.radHelperCustom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.radHelperCustom.Location = new System.Drawing.Point(174, 80);
            this.radHelperCustom.Name = "radHelperCustom";
            this.radHelperCustom.Size = new System.Drawing.Size(89, 17);
            this.radHelperCustom.TabIndex = 7;
            this.radHelperCustom.Tag = "CustomUnits_Id";
            this.radHelperCustom.Text = "Custom";
            this.radHelperCustom.UseVisualStyleBackColor = true;
            // 
            // radHelperAPI
            // 
            this.radHelperAPI.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.radHelperAPI.Location = new System.Drawing.Point(174, 57);
            this.radHelperAPI.Name = "radHelperAPI";
            this.radHelperAPI.Size = new System.Drawing.Size(71, 17);
            this.radHelperAPI.TabIndex = 6;
            this.radHelperAPI.Tag = "APIUnits_Id";
            this.radHelperAPI.Text = "API";
            this.radHelperAPI.UseVisualStyleBackColor = true;
            // 
            // radHelperImperial
            // 
            this.radHelperImperial.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.radHelperImperial.Location = new System.Drawing.Point(105, 80);
            this.radHelperImperial.Name = "radHelperImperial";
            this.radHelperImperial.Size = new System.Drawing.Size(90, 17);
            this.radHelperImperial.TabIndex = 5;
            this.radHelperImperial.Tag = "ImperialUnits_Id";
            this.radHelperImperial.Text = "Imperial";
            this.radHelperImperial.UseVisualStyleBackColor = true;
            // 
            // radHelperMetric
            // 
            this.radHelperMetric.Checked = true;
            this.radHelperMetric.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.radHelperMetric.Location = new System.Drawing.Point(105, 57);
            this.radHelperMetric.Name = "radHelperMetric";
            this.radHelperMetric.Size = new System.Drawing.Size(83, 17);
            this.radHelperMetric.TabIndex = 4;
            this.radHelperMetric.TabStop = true;
            this.radHelperMetric.Tag = "MetricUnits_Id";
            this.radHelperMetric.Text = "Metric";
            this.radHelperMetric.UseVisualStyleBackColor = true;
            // 
            // txtHelperProjectName
            // 
            this.txtHelperProjectName.Location = new System.Drawing.Point(105, 24);
            this.txtHelperProjectName.Name = "txtHelperProjectName";
            this.txtHelperProjectName.Size = new System.Drawing.Size(152, 21);
            this.txtHelperProjectName.TabIndex = 3;
            this.txtHelperProjectName.Text = "New Project";
            // 
            // lblHelperUnitSystem
            // 
            this.lblHelperUnitSystem.AutoSize = true;
            this.lblHelperUnitSystem.Location = new System.Drawing.Point(33, 57);
            this.lblHelperUnitSystem.Name = "lblHelperUnitSystem";
            this.lblHelperUnitSystem.Size = new System.Drawing.Size(71, 13);
            this.lblHelperUnitSystem.TabIndex = 2;
            this.lblHelperUnitSystem.Text = "Unit System :";
            // 
            // lblHelperProjectName
            // 
            this.lblHelperProjectName.AutoSize = true;
            this.lblHelperProjectName.Location = new System.Drawing.Point(25, 27);
            this.lblHelperProjectName.Name = "lblHelperProjectName";
            this.lblHelperProjectName.Size = new System.Drawing.Size(78, 13);
            this.lblHelperProjectName.TabIndex = 0;
            this.lblHelperProjectName.Text = "Project Name :";
            // 
            // lblWizardStepMsg
            // 
            this.lblWizardStepMsg.AutoSize = true;
            this.lblWizardStepMsg.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWizardStepMsg.Location = new System.Drawing.Point(25, 18);
            this.lblWizardStepMsg.Name = "lblWizardStepMsg";
            this.lblWizardStepMsg.Size = new System.Drawing.Size(102, 15);
            this.lblWizardStepMsg.TabIndex = 2;
            this.lblWizardStepMsg.Text = "Wizard Message";
            // 
            // lblDummiLine
            // 
            this.lblDummiLine.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDummiLine.BackColor = System.Drawing.Color.Gray;
            this.lblDummiLine.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblDummiLine.Location = new System.Drawing.Point(1, 322);
            this.lblDummiLine.Name = "lblDummiLine";
            this.lblDummiLine.Size = new System.Drawing.Size(617, 2);
            this.lblDummiLine.TabIndex = 11;
            // 
            // ImporterDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(618, 389);
            this.Controls.Add(this.panelOptData);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.lblDummiLine);
            this.Controls.Add(this.lblWizardStepMsg);
            this.Controls.Add(this.panelFinish);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MinimumSize = new System.Drawing.Size(600, 421);
            this.Name = "ImporterDialog";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Data Import Wizard";
            this.Load += new System.EventHandler(this.ImporterDialog_Load);
            this.Controls.SetChildIndex(this.panelFinish, 0);
            this.Controls.SetChildIndex(this.lblWizardStepMsg, 0);
            this.Controls.SetChildIndex(this.lblDummiLine, 0);
            this.Controls.SetChildIndex(this.btnBack, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.btnNext, 0);
            this.Controls.SetChildIndex(this.btnFinish, 0);
            this.Controls.SetChildIndex(this.panel2, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.panel4, 0);
            this.Controls.SetChildIndex(this.panel3, 0);
            this.Controls.SetChildIndex(this.panelOptData, 0);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtFilePath)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDataRow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUnitRow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHeaderRow)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPreview)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvImportSheet)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panelFinish.ResumeLayout(false);
            this.panelFinish.PerformLayout();
            this.panelOptData.ResumeLayout(false);
            this.gboHelperRun.ResumeLayout(false);
            this.gboHelperRun.PerformLayout();
            this.gboHelperSuite.ResumeLayout(false);
            this.gboHelperSuite.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboHelperServiceCompany)).EndInit();
            this.gboHelperWell.ResumeLayout(false);
            this.gboHelperWell.PerformLayout();
            this.gboHelperProject.ResumeLayout(false);
            this.gboHelperProject.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

          

        }        

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private Infragistics.Win.UltraWinEditors.UltraTextEditor txtFilePath;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dgvPreview;
        private System.Windows.Forms.Label lblPreview;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.CheckBox chkUnit;
        private System.Windows.Forms.CheckBox chkHeader;
        private System.Windows.Forms.NumericUpDown nudHeaderRow;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudUnitRow;
        private System.Windows.Forms.NumericUpDown nudDataRow;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.RadioButton rbtComma;
        private System.Windows.Forms.RadioButton rbtTab;
        private System.Windows.Forms.RadioButton rbtOther;
        private System.Windows.Forms.TextBox txtDelimiter;
        private WirelineRunSelector wirelineRunSelector;
        private System.Windows.Forms.Panel panelFinish;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.RadioButton rbWireline;
        private System.Windows.Forms.RadioButton rbLWD;
        private Infragistics.Win.UltraWinGrid.UltraGrid dgvImportSheet;
        private System.Windows.Forms.CheckBox chkSelectUnselectRows;
        private System.Windows.Forms.Label lblSelectedRowsCount;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panelOptData;
        private System.Windows.Forms.Label lblWizardStepMsg;
        private System.Windows.Forms.Label lblDummiLine;
        private System.Windows.Forms.GroupBox gboHelperProject;
        private System.Windows.Forms.RadioButton radHelperCustom;
        private System.Windows.Forms.RadioButton radHelperAPI;
        private System.Windows.Forms.RadioButton radHelperImperial;
        private System.Windows.Forms.RadioButton radHelperMetric;
        private System.Windows.Forms.TextBox txtHelperProjectName;
        private System.Windows.Forms.Label lblHelperUnitSystem;
        private System.Windows.Forms.Label lblHelperProjectName;
        private System.Windows.Forms.GroupBox gboHelperWell;
        private System.Windows.Forms.TextBox txtHelperWellName;
        private System.Windows.Forms.Label lblHelperWellName;
        private System.Windows.Forms.ComboBox cboHelperWellRigKbUnit;
        private System.Windows.Forms.TextBox txtHelperWellRigKb;
        private System.Windows.Forms.Label lblHelperRigKb;
        private System.Windows.Forms.ComboBox cboHelperWellPurpose;
        private System.Windows.Forms.Label lblHelperWellPurpose;
        private System.Windows.Forms.GroupBox gboHelperSuite;
        private System.Windows.Forms.TextBox txtHelperSuiteNumber;
        private System.Windows.Forms.Label lblHelperSuiteNumber;
        private System.Windows.Forms.Label lblHelperSuiteCompany;
        private System.Windows.Forms.GroupBox gboHelperRun;
        private System.Windows.Forms.TextBox txtHelperRunNumber;
        private System.Windows.Forms.Label lblHelperRunNumber;
        private Infragistics.Win.UltraWinGrid.UltraCombo cboHelperServiceCompany;


    }
}
