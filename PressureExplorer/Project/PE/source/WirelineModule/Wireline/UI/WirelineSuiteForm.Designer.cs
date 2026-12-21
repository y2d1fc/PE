using RWeb6.FW.Persistence;
namespace RWeb.Wireline.UI
{
    partial class WirelineSuiteForm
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
            Infragistics.Win.Appearance appearance1 = new Infragistics.Win.Appearance();
            Infragistics.Win.UltraWinGrid.UltraGridBand ultraGridBand1 = new Infragistics.Win.UltraWinGrid.UltraGridBand("WirelineSuite", -1);
            Infragistics.Win.Appearance appearance2 = new Infragistics.Win.Appearance();
            Infragistics.Win.UltraWinGrid.UltraGridBand ultraGridBand2 = new Infragistics.Win.UltraWinGrid.UltraGridBand("WirelineRuns", -1);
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
            Infragistics.Win.Appearance appearance13 = new Infragistics.Win.Appearance();
            this.gboGeneral = new System.Windows.Forms.GroupBox();
            this.btnServiceCompany = new System.Windows.Forms.Button();
            this.dtpLastLog = new System.Windows.Forms.DateTimePicker();
            this.bindingSourceSuite = new System.Windows.Forms.BindingSource(this.components);
            this.dtp1Log = new System.Windows.Forms.DateTimePicker();
            this.txtSuiteNo = new System.Windows.Forms.TextBox();
            this.txtDepthRef = new System.Windows.Forms.TextBox();
            this.ucServiceCompany = new Infragistics.Win.UltraWinGrid.UltraCombo();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblDateLastLog = new System.Windows.Forms.Label();
            this.lblDate1Log = new System.Windows.Forms.Label();
            this.lblSuiteNo = new System.Windows.Forms.Label();
            this.lblServComp = new System.Windows.Forms.Label();
            this.lblDepthRef = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.gboHole = new System.Windows.Forms.GroupBox();
            this.txtSurveyType = new System.Windows.Forms.TextBox();
            this.txtLogUnitType = new System.Windows.Forms.TextBox();
            this.txtLogUnitNo = new System.Windows.Forms.TextBox();
            this.txtMaxDevDepth = new System.Windows.Forms.TextBox();
            this.txtHoleDev = new System.Windows.Forms.TextBox();
            this.txtMaxBTempDepth = new System.Windows.Forms.TextBox();
            this.txtMaxBTemp = new System.Windows.Forms.TextBox();
            this.txtSurfTemp = new System.Windows.Forms.TextBox();
            this.txtSeaTemp = new System.Windows.Forms.TextBox();
            this.txtLogShoeDepth = new System.Windows.Forms.TextBox();
            this.txtDrilShoeDepth = new System.Windows.Forms.TextBox();
            this.txtLogTotDepthTVD = new System.Windows.Forms.TextBox();
            this.txtLogTotDepthMD = new System.Windows.Forms.TextBox();
            this.txtDrilTotDepth = new System.Windows.Forms.TextBox();
            this.txtHoleSize = new System.Windows.Forms.TextBox();
            this.lblSurveyType = new System.Windows.Forms.Label();
            this.lblLogUnitType = new System.Windows.Forms.Label();
            this.lblLogNo = new System.Windows.Forms.Label();
            this.lblMaxDevDepth = new System.Windows.Forms.Label();
            this.lblMaxHoleDev = new System.Windows.Forms.Label();
            this.lblMaxBHTTempDepth = new System.Windows.Forms.Label();
            this.lblMaxBht = new System.Windows.Forms.Label();
            this.lblSurfTemp = new System.Windows.Forms.Label();
            this.lblSeaTemp = new System.Windows.Forms.Label();
            this.lblLogShoeDepth = new System.Windows.Forms.Label();
            this.lblDrilShoeDepth = new System.Windows.Forms.Label();
            this.lblLogTotDepthTVD = new System.Windows.Forms.Label();
            this.lblLogTotDepthMD = new System.Windows.Forms.Label();
            this.lblDrilTotDepth = new System.Windows.Forms.Label();
            this.lblHoleSize = new System.Windows.Forms.Label();
            this.gboProblem = new System.Windows.Forms.GroupBox();
            this.txtHoleProblem = new System.Windows.Forms.TextBox();
            this.gboComments = new System.Windows.Forms.GroupBox();
            this.txtComments = new System.Windows.Forms.TextBox();
            this.gboGeneral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceSuite)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucServiceCompany)).BeginInit();
            this.gboHole.SuspendLayout();
            this.gboProblem.SuspendLayout();
            this.gboComments.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(404, 486);
            this.btnOK.TabIndex = 5;
            this.btnOK.Text = "&Save";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(486, 486);
            // 
            // gboGeneral
            // 
            this.gboGeneral.Controls.Add(this.btnServiceCompany);
            this.gboGeneral.Controls.Add(this.dtpLastLog);
            this.gboGeneral.Controls.Add(this.dtp1Log);
            this.gboGeneral.Controls.Add(this.txtSuiteNo);
            this.gboGeneral.Controls.Add(this.txtDepthRef);
            this.gboGeneral.Controls.Add(this.ucServiceCompany);
            this.gboGeneral.Controls.Add(this.dtpDate);
            this.gboGeneral.Controls.Add(this.lblDateLastLog);
            this.gboGeneral.Controls.Add(this.lblDate1Log);
            this.gboGeneral.Controls.Add(this.lblSuiteNo);
            this.gboGeneral.Controls.Add(this.lblServComp);
            this.gboGeneral.Controls.Add(this.lblDepthRef);
            this.gboGeneral.Controls.Add(this.lblDate);
            this.gboGeneral.Location = new System.Drawing.Point(13, 13);
            this.gboGeneral.Name = "gboGeneral";
            this.gboGeneral.Size = new System.Drawing.Size(547, 100);
            this.gboGeneral.TabIndex = 1;
            this.gboGeneral.TabStop = false;
            this.gboGeneral.Text = "General Well Data";
            // 
            // btnServiceCompany
            // 
            this.btnServiceCompany.Location = new System.Drawing.Point(273, 71);
            this.btnServiceCompany.Name = "btnServiceCompany";
            this.btnServiceCompany.Size = new System.Drawing.Size(23, 23);
            this.btnServiceCompany.TabIndex = 6;
            this.btnServiceCompany.Text = "...";
            this.btnServiceCompany.UseVisualStyleBackColor = true;
            this.btnServiceCompany.Click += new System.EventHandler(this.btnServiceCompany_Click);
            // 
            // dtpLastLog
            // 
            this.dtpLastLog.Checked = false;
            this.dtpLastLog.CustomFormat = "dd-MMM-yyyy";
            this.dtpLastLog.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.bindingSourceSuite, "DateEnd", true));
            this.dtpLastLog.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpLastLog.Location = new System.Drawing.Point(418, 71);
            this.dtpLastLog.Name = "dtpLastLog";
            this.dtpLastLog.ShowCheckBox = true;
            this.dtpLastLog.Size = new System.Drawing.Size(121, 21);
            this.dtpLastLog.TabIndex = 5;
            // 
            // bindingSourceSuite
            // 
            this.bindingSourceSuite.DataSource = typeof(RWeb6.BO.Wireline.WirelineSuite);
            // 
            // dtp1Log
            // 
            this.dtp1Log.CustomFormat = "dd-MMM-yyyy";
            this.dtp1Log.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.bindingSourceSuite, "DateStart", true));
            this.dtp1Log.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp1Log.Location = new System.Drawing.Point(418, 44);
            this.dtp1Log.Name = "dtp1Log";
            this.dtp1Log.ShowCheckBox = true;
            this.dtp1Log.Size = new System.Drawing.Size(121, 21);
            this.dtp1Log.TabIndex = 4;
            // 
            // txtSuiteNo
            // 
            this.txtSuiteNo.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceSuite, "Suite", true));
            this.txtSuiteNo.Location = new System.Drawing.Point(418, 17);
            this.txtSuiteNo.MaxLength = 25;
            this.txtSuiteNo.Name = "txtSuiteNo";
            this.txtSuiteNo.Size = new System.Drawing.Size(121, 21);
            this.txtSuiteNo.TabIndex = 3;
            // 
            // txtDepthRef
            // 
            this.txtDepthRef.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceSuite, "DepthReference", true));
            this.txtDepthRef.Location = new System.Drawing.Point(148, 44);
            this.txtDepthRef.MaxLength = 30;
            this.txtDepthRef.Name = "txtDepthRef";
            this.txtDepthRef.Size = new System.Drawing.Size(121, 21);
            this.txtDepthRef.TabIndex = 1;
            // 
            // ucServiceCompany
            // 
            this.ucServiceCompany.AutoEdit = false;
            this.ucServiceCompany.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            appearance1.BackColor = System.Drawing.SystemColors.Window;
            appearance1.BorderColor = System.Drawing.SystemColors.InactiveCaption;
            this.ucServiceCompany.DisplayLayout.Appearance = appearance1;
            appearance2.TextHAlignAsString = "Center";
            ultraGridBand1.Header.Appearance = appearance2;
            this.ucServiceCompany.DisplayLayout.BandsSerializer.Add(ultraGridBand1);
            this.ucServiceCompany.DisplayLayout.BandsSerializer.Add(ultraGridBand2);
            this.ucServiceCompany.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid;
            this.ucServiceCompany.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.False;
            appearance3.BackColor = System.Drawing.SystemColors.ActiveBorder;
            appearance3.BackColor2 = System.Drawing.SystemColors.ControlDark;
            appearance3.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical;
            appearance3.BorderColor = System.Drawing.SystemColors.Window;
            this.ucServiceCompany.DisplayLayout.GroupByBox.Appearance = appearance3;
            appearance4.ForeColor = System.Drawing.SystemColors.GrayText;
            this.ucServiceCompany.DisplayLayout.GroupByBox.BandLabelAppearance = appearance4;
            this.ucServiceCompany.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid;
            appearance5.BackColor = System.Drawing.SystemColors.ControlLightLight;
            appearance5.BackColor2 = System.Drawing.SystemColors.Control;
            appearance5.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal;
            appearance5.ForeColor = System.Drawing.SystemColors.GrayText;
            this.ucServiceCompany.DisplayLayout.GroupByBox.PromptAppearance = appearance5;
            this.ucServiceCompany.DisplayLayout.MaxColScrollRegions = 1;
            this.ucServiceCompany.DisplayLayout.MaxRowScrollRegions = 1;
            appearance6.BackColor = System.Drawing.SystemColors.Window;
            appearance6.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ucServiceCompany.DisplayLayout.Override.ActiveCellAppearance = appearance6;
            appearance7.BackColor = System.Drawing.SystemColors.Highlight;
            appearance7.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.ucServiceCompany.DisplayLayout.Override.ActiveRowAppearance = appearance7;
            this.ucServiceCompany.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted;
            this.ucServiceCompany.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted;
            appearance8.BackColor = System.Drawing.SystemColors.Window;
            this.ucServiceCompany.DisplayLayout.Override.CardAreaAppearance = appearance8;
            appearance9.BorderColor = System.Drawing.Color.Silver;
            appearance9.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter;
            this.ucServiceCompany.DisplayLayout.Override.CellAppearance = appearance9;
            this.ucServiceCompany.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText;
            this.ucServiceCompany.DisplayLayout.Override.CellPadding = 0;
            appearance10.BackColor = System.Drawing.SystemColors.Control;
            appearance10.BackColor2 = System.Drawing.SystemColors.ControlDark;
            appearance10.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element;
            appearance10.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal;
            appearance10.BorderColor = System.Drawing.SystemColors.Window;
            this.ucServiceCompany.DisplayLayout.Override.GroupByRowAppearance = appearance10;
            appearance11.TextHAlignAsString = "Left";
            this.ucServiceCompany.DisplayLayout.Override.HeaderAppearance = appearance11;
            this.ucServiceCompany.DisplayLayout.Override.HeaderClickAction = Infragistics.Win.UltraWinGrid.HeaderClickAction.SortMulti;
            this.ucServiceCompany.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand;
            appearance12.BackColor = System.Drawing.SystemColors.Window;
            appearance12.BorderColor = System.Drawing.Color.Silver;
            this.ucServiceCompany.DisplayLayout.Override.RowAppearance = appearance12;
            this.ucServiceCompany.DisplayLayout.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.False;
            appearance13.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ucServiceCompany.DisplayLayout.Override.TemplateAddRowAppearance = appearance13;
            this.ucServiceCompany.DisplayLayout.ScrollBounds = Infragistics.Win.UltraWinGrid.ScrollBounds.ScrollToFill;
            this.ucServiceCompany.DisplayLayout.ScrollStyle = Infragistics.Win.UltraWinGrid.ScrollStyle.Immediate;
            this.ucServiceCompany.DisplayLayout.ViewStyleBand = Infragistics.Win.UltraWinGrid.ViewStyleBand.OutlookGroupBy;
            this.ucServiceCompany.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Default;
            this.ucServiceCompany.DropDownStyle = Infragistics.Win.UltraWinGrid.UltraComboStyle.DropDownList;
            this.ucServiceCompany.Location = new System.Drawing.Point(147, 71);
            this.ucServiceCompany.Name = "ucServiceCompany";
            this.ucServiceCompany.NullText = "Please Select";
            this.ucServiceCompany.Size = new System.Drawing.Size(121, 23);
            this.ucServiceCompany.TabIndex = 2;
            this.ucServiceCompany.AfterDropDown += new System.EventHandler(this.ucServiceCompany_AfterDropDown);
            // 
            // dtpDate
            // 
            this.dtpDate.CustomFormat = "dd-MMM-yyyy";
            this.dtpDate.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.bindingSourceSuite, "Date", true));
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(148, 17);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(121, 21);
            this.dtpDate.TabIndex = 0;
            // 
            // lblDateLastLog
            // 
            this.lblDateLastLog.AutoSize = true;
            this.lblDateLastLog.Location = new System.Drawing.Point(333, 75);
            this.lblDateLastLog.Name = "lblDateLastLog";
            this.lblDateLastLog.Size = new System.Drawing.Size(77, 13);
            this.lblDateLastLog.TabIndex = 5;
            this.lblDateLastLog.Text = "Date Last Log:";
            // 
            // lblDate1Log
            // 
            this.lblDate1Log.AutoSize = true;
            this.lblDate1Log.Location = new System.Drawing.Point(338, 48);
            this.lblDate1Log.Name = "lblDate1Log";
            this.lblDate1Log.Size = new System.Drawing.Size(72, 13);
            this.lblDate1Log.TabIndex = 4;
            this.lblDate1Log.Text = "Date 1st Log:";
            // 
            // lblSuiteNo
            // 
            this.lblSuiteNo.AutoSize = true;
            this.lblSuiteNo.Location = new System.Drawing.Point(335, 20);
            this.lblSuiteNo.Name = "lblSuiteNo";
            this.lblSuiteNo.Size = new System.Drawing.Size(75, 13);
            this.lblSuiteNo.TabIndex = 3;
            this.lblSuiteNo.Text = "Suite Number:";
            // 
            // lblServComp
            // 
            this.lblServComp.AutoSize = true;
            this.lblServComp.Location = new System.Drawing.Point(47, 75);
            this.lblServComp.Name = "lblServComp";
            this.lblServComp.Size = new System.Drawing.Size(94, 13);
            this.lblServComp.TabIndex = 2;
            this.lblServComp.Text = "Service Company:";
            // 
            // lblDepthRef
            // 
            this.lblDepthRef.AutoSize = true;
            this.lblDepthRef.Location = new System.Drawing.Point(48, 48);
            this.lblDepthRef.Name = "lblDepthRef";
            this.lblDepthRef.Size = new System.Drawing.Size(93, 13);
            this.lblDepthRef.TabIndex = 1;
            this.lblDepthRef.Text = "Depth Reference:";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(107, 21);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(34, 13);
            this.lblDate.TabIndex = 0;
            this.lblDate.Text = "Date:";
            // 
            // gboHole
            // 
            this.gboHole.Controls.Add(this.txtSurveyType);
            this.gboHole.Controls.Add(this.txtLogUnitType);
            this.gboHole.Controls.Add(this.txtLogUnitNo);
            this.gboHole.Controls.Add(this.txtMaxDevDepth);
            this.gboHole.Controls.Add(this.txtHoleDev);
            this.gboHole.Controls.Add(this.txtMaxBTempDepth);
            this.gboHole.Controls.Add(this.txtMaxBTemp);
            this.gboHole.Controls.Add(this.txtSurfTemp);
            this.gboHole.Controls.Add(this.txtSeaTemp);
            this.gboHole.Controls.Add(this.txtLogShoeDepth);
            this.gboHole.Controls.Add(this.txtDrilShoeDepth);
            this.gboHole.Controls.Add(this.txtLogTotDepthTVD);
            this.gboHole.Controls.Add(this.txtLogTotDepthMD);
            this.gboHole.Controls.Add(this.txtDrilTotDepth);
            this.gboHole.Controls.Add(this.txtHoleSize);
            this.gboHole.Controls.Add(this.lblSurveyType);
            this.gboHole.Controls.Add(this.lblLogUnitType);
            this.gboHole.Controls.Add(this.lblLogNo);
            this.gboHole.Controls.Add(this.lblMaxDevDepth);
            this.gboHole.Controls.Add(this.lblMaxHoleDev);
            this.gboHole.Controls.Add(this.lblMaxBHTTempDepth);
            this.gboHole.Controls.Add(this.lblMaxBht);
            this.gboHole.Controls.Add(this.lblSurfTemp);
            this.gboHole.Controls.Add(this.lblSeaTemp);
            this.gboHole.Controls.Add(this.lblLogShoeDepth);
            this.gboHole.Controls.Add(this.lblDrilShoeDepth);
            this.gboHole.Controls.Add(this.lblLogTotDepthTVD);
            this.gboHole.Controls.Add(this.lblLogTotDepthMD);
            this.gboHole.Controls.Add(this.lblDrilTotDepth);
            this.gboHole.Controls.Add(this.lblHoleSize);
            this.gboHole.Location = new System.Drawing.Point(13, 119);
            this.gboHole.Name = "gboHole";
            this.gboHole.Size = new System.Drawing.Size(547, 247);
            this.gboHole.TabIndex = 2;
            this.gboHole.TabStop = false;
            this.gboHole.Text = "Hole Data";
            // 
            // txtSurveyType
            // 
            this.txtSurveyType.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceSuite, "SurveyType", true));
            this.txtSurveyType.Location = new System.Drawing.Point(439, 189);
            this.txtSurveyType.MaxLength = 50;
            this.txtSurveyType.Name = "txtSurveyType";
            this.txtSurveyType.Size = new System.Drawing.Size(100, 21);
            this.txtSurveyType.TabIndex = 14;
            // 
            // txtLogUnitType
            // 
            this.txtLogUnitType.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceSuite, "UnitType", true));
            this.txtLogUnitType.Location = new System.Drawing.Point(439, 160);
            this.txtLogUnitType.MaxLength = 50;
            this.txtLogUnitType.Name = "txtLogUnitType";
            this.txtLogUnitType.Size = new System.Drawing.Size(100, 21);
            this.txtLogUnitType.TabIndex = 13;
            // 
            // txtLogUnitNo
            // 
            this.txtLogUnitNo.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceSuite, "UnitNumber", true));
            this.txtLogUnitNo.Location = new System.Drawing.Point(439, 131);
            this.txtLogUnitNo.MaxLength = 50;
            this.txtLogUnitNo.Name = "txtLogUnitNo";
            this.txtLogUnitNo.Size = new System.Drawing.Size(100, 21);
            this.txtLogUnitNo.TabIndex = 12;
            // 
            // txtMaxDevDepth
            // 
            this.txtMaxDevDepth.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceSuite, "DeviationDepth", true));
            this.txtMaxDevDepth.Location = new System.Drawing.Point(439, 102);
            this.txtMaxDevDepth.Name = "txtMaxDevDepth";
            this.txtMaxDevDepth.Size = new System.Drawing.Size(100, 21);
            this.txtMaxDevDepth.TabIndex = 11;
            this.txtMaxDevDepth.Validating += new System.ComponentModel.CancelEventHandler(this.QtyBaseTextBox_Validating);
            // 
            // txtHoleDev
            // 
            this.txtHoleDev.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceSuite, "MaxDeviation", true));
            this.txtHoleDev.Location = new System.Drawing.Point(439, 73);
            this.txtHoleDev.Name = "txtHoleDev";
            this.txtHoleDev.Size = new System.Drawing.Size(100, 21);
            this.txtHoleDev.TabIndex = 10;
            this.txtHoleDev.Validating += new System.ComponentModel.CancelEventHandler(this.QtyBaseTextBox_Validating);
            // 
            // txtMaxBTempDepth
            // 
            this.txtMaxBTempDepth.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceSuite, "MaxBHTDepth", true));
            this.txtMaxBTempDepth.Location = new System.Drawing.Point(439, 44);
            this.txtMaxBTempDepth.Name = "txtMaxBTempDepth";
            this.txtMaxBTempDepth.Size = new System.Drawing.Size(100, 21);
            this.txtMaxBTempDepth.TabIndex = 9;
            this.txtMaxBTempDepth.Validating += new System.ComponentModel.CancelEventHandler(this.QtyBaseTextBox_Validating);
            // 
            // txtMaxBTemp
            // 
            this.txtMaxBTemp.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceSuite, "MaxBHTTemperature", true));
            this.txtMaxBTemp.Location = new System.Drawing.Point(439, 15);
            this.txtMaxBTemp.Name = "txtMaxBTemp";
            this.txtMaxBTemp.Size = new System.Drawing.Size(100, 21);
            this.txtMaxBTemp.TabIndex = 8;
            this.txtMaxBTemp.Validating += new System.ComponentModel.CancelEventHandler(this.QtyBaseTextBox_Validating);
            // 
            // txtSurfTemp
            // 
            this.txtSurfTemp.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceSuite, "SurfaceTemperature", true));
            this.txtSurfTemp.Location = new System.Drawing.Point(169, 218);
            this.txtSurfTemp.Name = "txtSurfTemp";
            this.txtSurfTemp.Size = new System.Drawing.Size(100, 21);
            this.txtSurfTemp.TabIndex = 7;
            this.txtSurfTemp.Validating += new System.ComponentModel.CancelEventHandler(this.QtyBaseTextBox_Validating);
            // 
            // txtSeaTemp
            // 
            this.txtSeaTemp.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceSuite, "SeaBedTemperature", true));
            this.txtSeaTemp.Location = new System.Drawing.Point(169, 189);
            this.txtSeaTemp.Name = "txtSeaTemp";
            this.txtSeaTemp.Size = new System.Drawing.Size(100, 21);
            this.txtSeaTemp.TabIndex = 6;
            this.txtSeaTemp.Validating += new System.ComponentModel.CancelEventHandler(this.QtyBaseTextBox_Validating);
            // 
            // txtLogShoeDepth
            // 
            this.txtLogShoeDepth.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceSuite, "LoggersShoeDepth", true));
            this.txtLogShoeDepth.Location = new System.Drawing.Point(169, 160);
            this.txtLogShoeDepth.Name = "txtLogShoeDepth";
            this.txtLogShoeDepth.Size = new System.Drawing.Size(100, 21);
            this.txtLogShoeDepth.TabIndex = 5;
            this.txtLogShoeDepth.Validating += new System.ComponentModel.CancelEventHandler(this.QtyBaseTextBox_Validating);
            // 
            // txtDrilShoeDepth
            // 
            this.txtDrilShoeDepth.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceSuite, "DrillersShoeDepth", true));
            this.txtDrilShoeDepth.Location = new System.Drawing.Point(169, 131);
            this.txtDrilShoeDepth.Name = "txtDrilShoeDepth";
            this.txtDrilShoeDepth.Size = new System.Drawing.Size(100, 21);
            this.txtDrilShoeDepth.TabIndex = 4;
            this.txtDrilShoeDepth.Validating += new System.ComponentModel.CancelEventHandler(this.QtyBaseTextBox_Validating);
            // 
            // txtLogTotDepthTVD
            // 
            this.txtLogTotDepthTVD.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceSuite, "LoggersTVDepth", true));
            this.txtLogTotDepthTVD.Location = new System.Drawing.Point(169, 102);
            this.txtLogTotDepthTVD.Name = "txtLogTotDepthTVD";
            this.txtLogTotDepthTVD.Size = new System.Drawing.Size(100, 21);
            this.txtLogTotDepthTVD.TabIndex = 3;
            this.txtLogTotDepthTVD.Validating += new System.ComponentModel.CancelEventHandler(this.QtyBaseTextBox_Validating);
            // 
            // txtLogTotDepthMD
            // 
            this.txtLogTotDepthMD.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceSuite, "LoggersDepth", true));
            this.txtLogTotDepthMD.Location = new System.Drawing.Point(169, 73);
            this.txtLogTotDepthMD.Name = "txtLogTotDepthMD";
            this.txtLogTotDepthMD.Size = new System.Drawing.Size(100, 21);
            this.txtLogTotDepthMD.TabIndex = 2;
            this.txtLogTotDepthMD.Validating += new System.ComponentModel.CancelEventHandler(this.QtyBaseTextBox_Validating);
            // 
            // txtDrilTotDepth
            // 
            this.txtDrilTotDepth.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceSuite, "DrillersDepth", true));
            this.txtDrilTotDepth.Location = new System.Drawing.Point(169, 44);
            this.txtDrilTotDepth.Name = "txtDrilTotDepth";
            this.txtDrilTotDepth.Size = new System.Drawing.Size(100, 21);
            this.txtDrilTotDepth.TabIndex = 1;
            this.txtDrilTotDepth.Validating += new System.ComponentModel.CancelEventHandler(this.QtyBaseTextBox_Validating);
            // 
            // txtHoleSize
            // 
            this.txtHoleSize.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceSuite, "BitSize", true));
            this.txtHoleSize.Location = new System.Drawing.Point(169, 15);
            this.txtHoleSize.Name = "txtHoleSize";
            this.txtHoleSize.Size = new System.Drawing.Size(100, 21);
            this.txtHoleSize.TabIndex = 0;
            this.txtHoleSize.Validating += new System.ComponentModel.CancelEventHandler(this.QtyBaseTextBox_Validating);
            // 
            // lblSurveyType
            // 
            this.lblSurveyType.AutoSize = true;
            this.lblSurveyType.Location = new System.Drawing.Point(366, 193);
            this.lblSurveyType.Name = "lblSurveyType";
            this.lblSurveyType.Size = new System.Drawing.Size(72, 13);
            this.lblSurveyType.TabIndex = 14;
            this.lblSurveyType.Text = "Survey Type:";
            // 
            // lblLogUnitType
            // 
            this.lblLogUnitType.AutoSize = true;
            this.lblLogUnitType.Location = new System.Drawing.Point(341, 164);
            this.lblLogUnitType.Name = "lblLogUnitType";
            this.lblLogUnitType.Size = new System.Drawing.Size(97, 13);
            this.lblLogUnitType.TabIndex = 13;
            this.lblLogUnitType.Text = "Logging Unit Type:";
            // 
            // lblLogNo
            // 
            this.lblLogNo.AutoSize = true;
            this.lblLogNo.Location = new System.Drawing.Point(328, 135);
            this.lblLogNo.Name = "lblLogNo";
            this.lblLogNo.Size = new System.Drawing.Size(110, 13);
            this.lblLogNo.TabIndex = 12;
            this.lblLogNo.Text = "Logging Unit Number:";
            // 
            // lblMaxDevDepth
            // 
            this.lblMaxDevDepth.AutoSize = true;
            this.lblMaxDevDepth.Location = new System.Drawing.Point(277, 106);
            this.lblMaxDevDepth.Name = "lblMaxDevDepth";
            this.lblMaxDevDepth.Size = new System.Drawing.Size(161, 13);
            this.lblMaxDevDepth.TabIndex = 11;
            this.lblMaxDevDepth.Text = "Max Deviation Depth (ft MDRT):";
            // 
            // lblMaxHoleDev
            // 
            this.lblMaxHoleDev.AutoSize = true;
            this.lblMaxHoleDev.Location = new System.Drawing.Point(318, 77);
            this.lblMaxHoleDev.Name = "lblMaxHoleDev";
            this.lblMaxHoleDev.Size = new System.Drawing.Size(119, 13);
            this.lblMaxHoleDev.TabIndex = 10;
            this.lblMaxHoleDev.Text = "Max Hole Deviation (°):";
            // 
            // lblMaxBHTTempDepth
            // 
            this.lblMaxBHTTempDepth.AutoSize = true;
            this.lblMaxBHTTempDepth.Location = new System.Drawing.Point(270, 48);
            this.lblMaxBHTTempDepth.Name = "lblMaxBHTTempDepth";
            this.lblMaxBHTTempDepth.Size = new System.Drawing.Size(168, 13);
            this.lblMaxBHTTempDepth.TabIndex = 9;
            this.lblMaxBHTTempDepth.Text = "Max BHT Temp Depth (ft TVDRT):";
            // 
            // lblMaxBht
            // 
            this.lblMaxBht.AutoSize = true;
            this.lblMaxBht.Location = new System.Drawing.Point(333, 19);
            this.lblMaxBht.Name = "lblMaxBht";
            this.lblMaxBht.Size = new System.Drawing.Size(104, 13);
            this.lblMaxBht.TabIndex = 8;
            this.lblMaxBht.Text = "Max BHT Temp (°F):";
            // 
            // lblSurfTemp
            // 
            this.lblSurfTemp.AutoSize = true;
            this.lblSurfTemp.Location = new System.Drawing.Point(32, 222);
            this.lblSurfTemp.Name = "lblSurfTemp";
            this.lblSurfTemp.Size = new System.Drawing.Size(136, 13);
            this.lblSurfTemp.TabIndex = 7;
            this.lblSurfTemp.Text = "Surface Temperature (°C):";
            // 
            // lblSeaTemp
            // 
            this.lblSeaTemp.AutoSize = true;
            this.lblSeaTemp.Location = new System.Drawing.Point(33, 193);
            this.lblSeaTemp.Name = "lblSeaTemp";
            this.lblSeaTemp.Size = new System.Drawing.Size(135, 13);
            this.lblSeaTemp.TabIndex = 6;
            this.lblSeaTemp.Text = "Seabed Temperature (°C):";
            // 
            // lblLogShoeDepth
            // 
            this.lblLogShoeDepth.AutoSize = true;
            this.lblLogShoeDepth.Location = new System.Drawing.Point(8, 164);
            this.lblLogShoeDepth.Name = "lblLogShoeDepth";
            this.lblLogShoeDepth.Size = new System.Drawing.Size(160, 13);
            this.lblLogShoeDepth.TabIndex = 5;
            this.lblLogShoeDepth.Text = "Logger\'s Shoe Depth (ft MDRT):";
            // 
            // lblDrilShoeDepth
            // 
            this.lblDrilShoeDepth.AutoSize = true;
            this.lblDrilShoeDepth.Location = new System.Drawing.Point(14, 135);
            this.lblDrilShoeDepth.Name = "lblDrilShoeDepth";
            this.lblDrilShoeDepth.Size = new System.Drawing.Size(154, 13);
            this.lblDrilShoeDepth.TabIndex = 4;
            this.lblDrilShoeDepth.Text = "Driller\'s Shoe Depth (ft MDRT):";
            // 
            // lblLogTotDepthTVD
            // 
            this.lblLogTotDepthTVD.AutoSize = true;
            this.lblLogTotDepthTVD.Location = new System.Drawing.Point(4, 106);
            this.lblLogTotDepthTVD.Name = "lblLogTotDepthTVD";
            this.lblLogTotDepthTVD.Size = new System.Drawing.Size(164, 13);
            this.lblLogTotDepthTVD.TabIndex = 3;
            this.lblLogTotDepthTVD.Text = "Logger\'s Total Depth (ft TVDRT):";
            // 
            // lblLogTotDepthMD
            // 
            this.lblLogTotDepthMD.AutoSize = true;
            this.lblLogTotDepthMD.Location = new System.Drawing.Point(8, 77);
            this.lblLogTotDepthMD.Name = "lblLogTotDepthMD";
            this.lblLogTotDepthMD.Size = new System.Drawing.Size(160, 13);
            this.lblLogTotDepthMD.TabIndex = 2;
            this.lblLogTotDepthMD.Text = "Logger\'s Total Depth (ft MDRT):";
            // 
            // lblDrilTotDepth
            // 
            this.lblDrilTotDepth.AutoSize = true;
            this.lblDrilTotDepth.Location = new System.Drawing.Point(14, 48);
            this.lblDrilTotDepth.Name = "lblDrilTotDepth";
            this.lblDrilTotDepth.Size = new System.Drawing.Size(154, 13);
            this.lblDrilTotDepth.TabIndex = 1;
            this.lblDrilTotDepth.Text = "Driller\'s Total Depth (ft MDRT):";
            // 
            // lblHoleSize
            // 
            this.lblHoleSize.Location = new System.Drawing.Point(66, 17);
            this.lblHoleSize.Name = "lblHoleSize";
            this.lblHoleSize.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblHoleSize.Size = new System.Drawing.Size(102, 13);
            this.lblHoleSize.TabIndex = 0;
            this.lblHoleSize.Text = "Hole Size (mm):";
            this.lblHoleSize.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // gboProblem
            // 
            this.gboProblem.Controls.Add(this.txtHoleProblem);
            this.gboProblem.Location = new System.Drawing.Point(13, 372);
            this.gboProblem.Name = "gboProblem";
            this.gboProblem.Size = new System.Drawing.Size(269, 100);
            this.gboProblem.TabIndex = 3;
            this.gboProblem.TabStop = false;
            this.gboProblem.Text = "Hole Problem";
            // 
            // txtHoleProblem
            // 
            this.txtHoleProblem.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceSuite, "HoleProblems", true));
            this.txtHoleProblem.Location = new System.Drawing.Point(14, 18);
            this.txtHoleProblem.Multiline = true;
            this.txtHoleProblem.Name = "txtHoleProblem";
            this.txtHoleProblem.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtHoleProblem.Size = new System.Drawing.Size(241, 73);
            this.txtHoleProblem.TabIndex = 0;
            // 
            // gboComments
            // 
            this.gboComments.Controls.Add(this.txtComments);
            this.gboComments.Location = new System.Drawing.Point(291, 372);
            this.gboComments.Name = "gboComments";
            this.gboComments.Size = new System.Drawing.Size(269, 100);
            this.gboComments.TabIndex = 4;
            this.gboComments.TabStop = false;
            this.gboComments.Text = "Comments";
            // 
            // txtComments
            // 
            this.txtComments.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceSuite, "Comments", true));
            this.txtComments.Location = new System.Drawing.Point(14, 18);
            this.txtComments.Multiline = true;
            this.txtComments.Name = "txtComments";
            this.txtComments.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtComments.Size = new System.Drawing.Size(241, 73);
            this.txtComments.TabIndex = 0;
            // 
            // WirelineSuiteForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(573, 521);
            this.Controls.Add(this.gboGeneral);
            this.Controls.Add(this.gboHole);
            this.Controls.Add(this.gboProblem);
            this.Controls.Add(this.gboComments);
            this.Name = "WirelineSuiteForm";
            this.Text = "Logging Suite";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.WirelineSuiteForm_Load);
            this.Controls.SetChildIndex(this.gboComments, 0);
            this.Controls.SetChildIndex(this.gboProblem, 0);
            this.Controls.SetChildIndex(this.gboHole, 0);
            this.Controls.SetChildIndex(this.gboGeneral, 0);
            this.Controls.SetChildIndex(this.btnOK, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.gboGeneral.ResumeLayout(false);
            this.gboGeneral.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceSuite)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucServiceCompany)).EndInit();
            this.gboHole.ResumeLayout(false);
            this.gboHole.PerformLayout();
            this.gboProblem.ResumeLayout(false);
            this.gboProblem.PerformLayout();
            this.gboComments.ResumeLayout(false);
            this.gboComments.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource bindingSourceSuite;
        private System.Windows.Forms.GroupBox gboGeneral;
        private System.Windows.Forms.GroupBox gboHole;
        private System.Windows.Forms.GroupBox gboProblem;
        private System.Windows.Forms.GroupBox gboComments;
        private System.Windows.Forms.TextBox txtSuiteNo;
        private System.Windows.Forms.TextBox txtDepthRef;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblDateLastLog;
        private System.Windows.Forms.Label lblDate1Log;
        private System.Windows.Forms.Label lblSuiteNo;
        private System.Windows.Forms.Label lblServComp;
        private System.Windows.Forms.Label lblDepthRef;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.TextBox txtLogTotDepthMD;
        private System.Windows.Forms.TextBox txtDrilTotDepth;
        private System.Windows.Forms.TextBox txtHoleSize;
        private System.Windows.Forms.Label lblSurveyType;
        private System.Windows.Forms.Label lblLogUnitType;
        private System.Windows.Forms.Label lblLogNo;
        private System.Windows.Forms.Label lblMaxDevDepth;
        private System.Windows.Forms.Label lblMaxHoleDev;
        private System.Windows.Forms.Label lblMaxBHTTempDepth;
        private System.Windows.Forms.Label lblMaxBht;
        private System.Windows.Forms.Label lblSurfTemp;
        private System.Windows.Forms.Label lblSeaTemp;
        private System.Windows.Forms.Label lblLogShoeDepth;
        private System.Windows.Forms.Label lblDrilShoeDepth;
        private System.Windows.Forms.Label lblLogTotDepthTVD;
        private System.Windows.Forms.Label lblLogTotDepthMD;
        private System.Windows.Forms.Label lblDrilTotDepth;
        private System.Windows.Forms.Label lblHoleSize;
        private System.Windows.Forms.TextBox txtHoleProblem;
        private System.Windows.Forms.TextBox txtComments;
        private System.Windows.Forms.TextBox txtSurveyType;
        private System.Windows.Forms.TextBox txtLogUnitType;
        private System.Windows.Forms.TextBox txtLogUnitNo;
        private System.Windows.Forms.TextBox txtMaxDevDepth;
        private System.Windows.Forms.TextBox txtHoleDev;
        private System.Windows.Forms.TextBox txtMaxBTempDepth;
        private System.Windows.Forms.TextBox txtMaxBTemp;
        private System.Windows.Forms.TextBox txtSurfTemp;
        private System.Windows.Forms.TextBox txtSeaTemp;
        private System.Windows.Forms.TextBox txtLogShoeDepth;
        private System.Windows.Forms.TextBox txtDrilShoeDepth;
        private System.Windows.Forms.TextBox txtLogTotDepthTVD;
        private System.Windows.Forms.DateTimePicker dtp1Log;
        private System.Windows.Forms.DateTimePicker dtpLastLog;
        private Infragistics.Win.UltraWinGrid.UltraCombo ucServiceCompany;
        private System.Windows.Forms.Button btnServiceCompany;
    }
}
