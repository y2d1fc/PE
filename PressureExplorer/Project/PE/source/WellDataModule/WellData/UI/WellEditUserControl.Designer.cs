using RWeb6.FW.Persistence;

namespace RWeb6.UI.Windows.WellData
{
    partial class WellEditUserControl
    {
        /// <summary>
        /// The presenter used by this view.
        /// </summary>
        private WellEditUserControlPresenter _presenter = null;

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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WellEditUserControl));
            Infragistics.Win.Appearance appearance31 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance1 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance28 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance30 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance29 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance2 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance3 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance21 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance4 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance5 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance6 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance7 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance8 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance32 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance23 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance24 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance25 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance26 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance27 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance9 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance20 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance10 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance19 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance11 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance18 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance12 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance13 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance17 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance14 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance15 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance16 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance22 = new Infragistics.Win.Appearance();
            this.imageListSmall = new System.Windows.Forms.ImageList(this.components);
            this.gboElevations = new Infragistics.Win.Misc.UltraGroupBox();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.cboWellElevation = new RWeb6.UI.Windows.Controls.ComboEditor();
            this.wellBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.lblRigKB = new Infragistics.Win.Misc.UltraLabel();
            this.lblPermanentDatum = new Infragistics.Win.Misc.UltraLabel();
            this.lblRigRT = new Infragistics.Win.Misc.UltraLabel();
            this.txtRigKB = new Infragistics.Win.UltraWinEditors.UltraNumericEditor();
            this.txtRigRT = new Infragistics.Win.UltraWinEditors.UltraNumericEditor();
            this.label12 = new Infragistics.Win.Misc.UltraLabel();
            this.lblPurpose = new Infragistics.Win.Misc.UltraLabel();
            this.txtField = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.label13 = new Infragistics.Win.Misc.UltraLabel();
            this.label14 = new Infragistics.Win.Misc.UltraLabel();
            this.label10 = new Infragistics.Win.Misc.UltraLabel();
            this.label11 = new Infragistics.Win.Misc.UltraLabel();
            this.label9 = new Infragistics.Win.Misc.UltraLabel();
            this.txtPermitOrLicenseNumber = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.txtAPI = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.txtUWI = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.txtLocation = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.txtHole = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.txtPlatformSlot = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.label8 = new Infragistics.Win.Misc.UltraLabel();
            this.txtProvince = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.label7 = new Infragistics.Win.Misc.UltraLabel();
            this.txtCountry = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.label6 = new Infragistics.Win.Misc.UltraLabel();
            this.txtState = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.label5 = new Infragistics.Win.Misc.UltraLabel();
            this.label4 = new Infragistics.Win.Misc.UltraLabel();
            this.txtContractOperator = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.label3 = new Infragistics.Win.Misc.UltraLabel();
            this.label2 = new Infragistics.Win.Misc.UltraLabel();
            this.label1 = new Infragistics.Win.Misc.UltraLabel();
            this.btnOK = new Infragistics.Win.Misc.UltraButton();
            this.btnCancel = new Infragistics.Win.Misc.UltraButton();
            this.TableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.cboProjects = new RWeb6.UI.Windows.Controls.ComboEditor();
            this.txtWellName = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.cboPurpose = new RWeb6.UI.Windows.Controls.ComboEditor();
            this.cboCountry = new RWeb6.UI.Windows.Controls.ComboEditor();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.gboElevations)).BeginInit();
            this.gboElevations.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboWellElevation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.wellBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRigKB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRigRT)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtField)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPermitOrLicenseNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAPI)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUWI)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLocation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHole)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPlatformSlot)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtProvince)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCountry)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtState)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtContractOperator)).BeginInit();
            this.TableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboProjects)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtWellName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboPurpose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboCountry)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // imageListSmall
            // 
            this.imageListSmall.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageListSmall.ImageStream")));
            this.imageListSmall.TransparentColor = System.Drawing.Color.Lime;
            this.imageListSmall.Images.SetKeyName(0, "zoom.bmp");
            this.imageListSmall.Images.SetKeyName(1, "copy.bmp");
            this.imageListSmall.Images.SetKeyName(2, "gradient.bmp");
            this.imageListSmall.Images.SetKeyName(3, "horizontal_line.bmp");
            this.imageListSmall.Images.SetKeyName(4, "point_selection.bmp");
            this.imageListSmall.Images.SetKeyName(5, "regression.bmp");
            this.imageListSmall.Images.SetKeyName(6, "text.bmp");
            this.imageListSmall.Images.SetKeyName(7, "unzoom.bmp");
            this.imageListSmall.Images.SetKeyName(8, "icon_save_as.bmp");
            this.imageListSmall.Images.SetKeyName(9, "icon_new.bmp");
            this.imageListSmall.Images.SetKeyName(10, "icon_open.bmp");
            this.imageListSmall.Images.SetKeyName(11, "icon_save.bmp");
            this.imageListSmall.Images.SetKeyName(12, "save_all.bmp");
            this.imageListSmall.Images.SetKeyName(13, "grid_view.bmp");
            this.imageListSmall.Images.SetKeyName(14, "run_selector.bmp");
            this.imageListSmall.Images.SetKeyName(15, "pointer.bmp");
            this.imageListSmall.Images.SetKeyName(16, "properties.bmp");
            this.imageListSmall.Images.SetKeyName(17, "icon_view_list.bmp");
            this.imageListSmall.Images.SetKeyName(18, "icon_chart_navigator.bmp");
            this.imageListSmall.Images.SetKeyName(19, "icon_preview.bmp");
            this.imageListSmall.Images.SetKeyName(20, "icon_normalized.bmp");
            // 
            // gboElevations
            // 
            this.gboElevations.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.gboElevations.Controls.Add(this.tableLayoutPanel3);
            this.gboElevations.Location = new System.Drawing.Point(3, 3);
            this.gboElevations.Name = "gboElevations";
            this.gboElevations.Size = new System.Drawing.Size(662, 86);
            this.gboElevations.TabIndex = 0;
            this.gboElevations.Text = "Elevations";
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel3.ColumnCount = 4;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 175F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 175F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.cboWellElevation, 3, 0);
            this.tableLayoutPanel3.Controls.Add(this.lblRigKB, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.lblPermanentDatum, 2, 0);
            this.tableLayoutPanel3.Controls.Add(this.lblRigRT, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.txtRigKB, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.txtRigRT, 1, 1);
            this.tableLayoutPanel3.Location = new System.Drawing.Point(6, 19);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 2;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(641, 57);
            this.tableLayoutPanel3.TabIndex = 0;
            // 
            // cboWellElevation
            // 
            this.cboWellElevation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.cboWellElevation.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.wellBindingSource, "WellElevation", true));
            this.cboWellElevation.DisplayMember = "";
            this.cboWellElevation.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList;
            this.cboWellElevation.Location = new System.Drawing.Point(498, 3);
            this.cboWellElevation.Name = "cboWellElevation";
            this.cboWellElevation.Size = new System.Drawing.Size(140, 21);
            this.cboWellElevation.TabIndex = 2;
            // 
            // lblRigKB
            // 
            appearance31.TextHAlignAsString = "Right";
            appearance31.TextVAlignAsString = "Middle";
            this.lblRigKB.Appearance = appearance31;
            this.lblRigKB.Location = new System.Drawing.Point(3, 3);
            this.lblRigKB.Name = "lblRigKB";
            this.lblRigKB.Size = new System.Drawing.Size(169, 19);
            this.lblRigKB.TabIndex = 28;
            this.lblRigKB.Text = "Rig KB above Datum (ft):";
            this.lblRigKB.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // lblPermanentDatum
            // 
            appearance1.TextHAlignAsString = "Right";
            appearance1.TextVAlignAsString = "Middle";
            this.lblPermanentDatum.Appearance = appearance1;
            this.lblPermanentDatum.Location = new System.Drawing.Point(323, 3);
            this.lblPermanentDatum.Name = "lblPermanentDatum";
            this.lblPermanentDatum.Size = new System.Drawing.Size(169, 19);
            this.lblPermanentDatum.TabIndex = 33;
            this.lblPermanentDatum.Text = "Permanent Datum:";
            this.lblPermanentDatum.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // lblRigRT
            // 
            appearance28.TextHAlignAsString = "Right";
            appearance28.TextVAlignAsString = "Middle";
            this.lblRigRT.Appearance = appearance28;
            this.lblRigRT.Location = new System.Drawing.Point(3, 28);
            this.lblRigRT.Name = "lblRigRT";
            this.lblRigRT.Size = new System.Drawing.Size(169, 19);
            this.lblRigRT.TabIndex = 31;
            this.lblRigRT.Text = "Rig RT above Datum (ft):";
            this.lblRigRT.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // txtRigKB
            // 
            this.txtRigKB.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            appearance30.TextHAlignAsString = "Right";
            appearance30.TextVAlignAsString = "Middle";
            this.txtRigKB.Appearance = appearance30;
            this.txtRigKB.AutoSize = false;
            this.txtRigKB.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.wellBindingSource, "RigKBAboveDatum", true));
            this.txtRigKB.Location = new System.Drawing.Point(178, 3);
            this.txtRigKB.Name = "txtRigKB";
            this.txtRigKB.NumericType = Infragistics.Win.UltraWinEditors.NumericType.Double;
            this.txtRigKB.PromptChar = ' ';
            this.txtRigKB.Size = new System.Drawing.Size(139, 19);
            this.txtRigKB.TabIndex = 0;
            this.txtRigKB.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            this.txtRigKB.Validating += new System.ComponentModel.CancelEventHandler(this.QtyBaseTextBox_Validating);
            // 
            // txtRigRT
            // 
            this.txtRigRT.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            appearance29.TextHAlignAsString = "Right";
            appearance29.TextVAlignAsString = "Middle";
            this.txtRigRT.Appearance = appearance29;
            this.txtRigRT.AutoSize = false;
            this.txtRigRT.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.wellBindingSource, "RigRTAboveDatum", true));
            this.txtRigRT.Location = new System.Drawing.Point(178, 28);
            this.txtRigRT.Name = "txtRigRT";
            this.txtRigRT.NumericType = Infragistics.Win.UltraWinEditors.NumericType.Double;
            this.txtRigRT.PromptChar = ' ';
            this.txtRigRT.Size = new System.Drawing.Size(139, 19);
            this.txtRigRT.TabIndex = 1;
            this.txtRigRT.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            this.txtRigRT.Validating += new System.ComponentModel.CancelEventHandler(this.QtyBaseTextBox_Validating);
            // 
            // label12
            // 
            appearance2.TextHAlignAsString = "Right";
            appearance2.TextVAlignAsString = "Middle";
            this.label12.Appearance = appearance2;
            this.label12.Location = new System.Drawing.Point(338, 153);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(169, 19);
            this.label12.TabIndex = 31;
            this.label12.Text = "Permit/Licence Number:";
            this.label12.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // lblPurpose
            // 
            appearance3.TextHAlignAsString = "Right";
            this.lblPurpose.Appearance = appearance3;
            this.lblPurpose.Location = new System.Drawing.Point(3, 53);
            this.lblPurpose.Name = "lblPurpose";
            this.lblPurpose.Size = new System.Drawing.Size(169, 19);
            this.lblPurpose.TabIndex = 30;
            this.lblPurpose.Text = "Purpose:";
            this.lblPurpose.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // txtField
            // 
            this.txtField.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            appearance21.TextVAlignAsString = "Middle";
            this.txtField.Appearance = appearance21;
            this.txtField.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.wellBindingSource, "Field", true));
            this.txtField.Location = new System.Drawing.Point(513, 53);
            this.txtField.MaxLength = 50;
            this.txtField.Name = "txtField";
            this.txtField.Size = new System.Drawing.Size(155, 19);
            this.txtField.TabIndex = 10;
            this.txtField.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // label13
            // 
            appearance4.TextHAlignAsString = "Right";
            appearance4.TextVAlignAsString = "Middle";
            this.label13.Appearance = appearance4;
            this.label13.Location = new System.Drawing.Point(338, 128);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(169, 19);
            this.label13.TabIndex = 26;
            this.label13.Text = "API:";
            this.label13.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // label14
            // 
            appearance5.TextHAlignAsString = "Right";
            appearance5.TextVAlignAsString = "Middle";
            this.label14.Appearance = appearance5;
            this.label14.Location = new System.Drawing.Point(338, 103);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(169, 19);
            this.label14.TabIndex = 25;
            this.label14.Text = "UWI:";
            this.label14.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // label10
            // 
            appearance6.TextHAlignAsString = "Right";
            appearance6.TextVAlignAsString = "Middle";
            this.label10.Appearance = appearance6;
            this.label10.Location = new System.Drawing.Point(338, 78);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(169, 19);
            this.label10.TabIndex = 24;
            this.label10.Text = "Location:";
            this.label10.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // label11
            // 
            appearance7.TextHAlignAsString = "Right";
            appearance7.TextVAlignAsString = "Middle";
            this.label11.Appearance = appearance7;
            this.label11.Location = new System.Drawing.Point(338, 53);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(169, 19);
            this.label11.TabIndex = 23;
            this.label11.Text = "Field:";
            this.label11.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // label9
            // 
            appearance8.TextHAlignAsString = "Right";
            appearance8.TextVAlignAsString = "Middle";
            this.label9.Appearance = appearance8;
            this.label9.Enabled = false;
            this.label9.Location = new System.Drawing.Point(338, 28);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(169, 19);
            this.label9.TabIndex = 22;
            this.label9.Text = "Hole:";
            this.label9.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // txtPermitOrLicenseNumber
            // 
            this.txtPermitOrLicenseNumber.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            appearance32.TextVAlignAsString = "Middle";
            this.txtPermitOrLicenseNumber.Appearance = appearance32;
            this.txtPermitOrLicenseNumber.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.wellBindingSource, "LicenceNumber", true));
            this.txtPermitOrLicenseNumber.Location = new System.Drawing.Point(513, 153);
            this.txtPermitOrLicenseNumber.MaxLength = 50;
            this.txtPermitOrLicenseNumber.Name = "txtPermitOrLicenseNumber";
            this.txtPermitOrLicenseNumber.Size = new System.Drawing.Size(155, 19);
            this.txtPermitOrLicenseNumber.TabIndex = 14;
            this.txtPermitOrLicenseNumber.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // txtAPI
            // 
            this.txtAPI.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            appearance23.TextVAlignAsString = "Middle";
            this.txtAPI.Appearance = appearance23;
            this.txtAPI.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.wellBindingSource, "Api", true));
            this.txtAPI.Location = new System.Drawing.Point(513, 128);
            this.txtAPI.MaxLength = 20;
            this.txtAPI.Name = "txtAPI";
            this.txtAPI.Size = new System.Drawing.Size(155, 19);
            this.txtAPI.TabIndex = 13;
            this.txtAPI.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // txtUWI
            // 
            this.txtUWI.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            appearance24.TextVAlignAsString = "Middle";
            this.txtUWI.Appearance = appearance24;
            this.txtUWI.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.wellBindingSource, "Uwi", true));
            this.txtUWI.Location = new System.Drawing.Point(513, 103);
            this.txtUWI.MaxLength = 20;
            this.txtUWI.Name = "txtUWI";
            this.txtUWI.Size = new System.Drawing.Size(155, 19);
            this.txtUWI.TabIndex = 12;
            this.txtUWI.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // txtLocation
            // 
            this.txtLocation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            appearance25.TextVAlignAsString = "Middle";
            this.txtLocation.Appearance = appearance25;
            this.txtLocation.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.wellBindingSource, "Location", true));
            this.txtLocation.Location = new System.Drawing.Point(513, 78);
            this.txtLocation.MaxLength = 30;
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new System.Drawing.Size(155, 19);
            this.txtLocation.TabIndex = 11;
            this.txtLocation.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // txtHole
            // 
            this.txtHole.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            appearance26.TextVAlignAsString = "Middle";
            this.txtHole.Appearance = appearance26;
            this.txtHole.Enabled = false;
            this.txtHole.Location = new System.Drawing.Point(513, 28);
            this.txtHole.Name = "txtHole";
            this.txtHole.Size = new System.Drawing.Size(155, 19);
            this.txtHole.TabIndex = 9;
            this.txtHole.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // txtPlatformSlot
            // 
            this.txtPlatformSlot.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            appearance27.TextVAlignAsString = "Middle";
            this.txtPlatformSlot.Appearance = appearance27;
            this.txtPlatformSlot.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.wellBindingSource, "PlatformSlot", true));
            this.txtPlatformSlot.Enabled = false;
            this.txtPlatformSlot.Location = new System.Drawing.Point(513, 3);
            this.txtPlatformSlot.Name = "txtPlatformSlot";
            this.txtPlatformSlot.Size = new System.Drawing.Size(155, 19);
            this.txtPlatformSlot.TabIndex = 8;
            this.txtPlatformSlot.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // label8
            // 
            appearance9.TextHAlignAsString = "Right";
            appearance9.TextVAlignAsString = "Middle";
            this.label8.Appearance = appearance9;
            this.label8.Enabled = false;
            this.label8.Location = new System.Drawing.Point(338, 3);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(169, 19);
            this.label8.TabIndex = 14;
            this.label8.Text = "Platform Slot:";
            this.label8.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // txtProvince
            // 
            this.txtProvince.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            appearance20.TextVAlignAsString = "Middle";
            this.txtProvince.Appearance = appearance20;
            this.txtProvince.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.wellBindingSource, "Province", true));
            this.txtProvince.Location = new System.Drawing.Point(178, 178);
            this.txtProvince.MaxLength = 30;
            this.txtProvince.Name = "txtProvince";
            this.txtProvince.Size = new System.Drawing.Size(154, 19);
            this.txtProvince.TabIndex = 7;
            this.txtProvince.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // label7
            // 
            appearance10.TextHAlignAsString = "Right";
            this.label7.Appearance = appearance10;
            this.label7.Location = new System.Drawing.Point(3, 178);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(169, 19);
            this.label7.TabIndex = 12;
            this.label7.Text = "Province:";
            this.label7.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // txtCountry
            // 
            this.txtCountry.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            appearance19.TextVAlignAsString = "Middle";
            this.txtCountry.Appearance = appearance19;
            this.txtCountry.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.wellBindingSource, "County", true));
            this.txtCountry.Location = new System.Drawing.Point(178, 153);
            this.txtCountry.MaxLength = 30;
            this.txtCountry.Name = "txtCountry";
            this.txtCountry.Size = new System.Drawing.Size(154, 19);
            this.txtCountry.TabIndex = 6;
            this.txtCountry.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // label6
            // 
            appearance11.TextHAlignAsString = "Right";
            this.label6.Appearance = appearance11;
            this.label6.Location = new System.Drawing.Point(3, 153);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(169, 19);
            this.label6.TabIndex = 10;
            this.label6.Text = "County:";
            this.label6.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // txtState
            // 
            this.txtState.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            appearance18.TextVAlignAsString = "Middle";
            this.txtState.Appearance = appearance18;
            this.txtState.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.wellBindingSource, "State", true));
            this.txtState.Location = new System.Drawing.Point(178, 128);
            this.txtState.MaxLength = 50;
            this.txtState.Name = "txtState";
            this.txtState.Size = new System.Drawing.Size(154, 19);
            this.txtState.TabIndex = 5;
            this.txtState.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // label5
            // 
            appearance12.TextHAlignAsString = "Right";
            this.label5.Appearance = appearance12;
            this.label5.Location = new System.Drawing.Point(3, 128);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(169, 19);
            this.label5.TabIndex = 8;
            this.label5.Text = "State:";
            this.label5.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // label4
            // 
            appearance13.TextHAlignAsString = "Right";
            this.label4.Appearance = appearance13;
            this.label4.Location = new System.Drawing.Point(3, 103);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(169, 19);
            this.label4.TabIndex = 6;
            this.label4.Text = "Country:";
            this.label4.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // txtContractOperator
            // 
            this.txtContractOperator.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            appearance17.TextVAlignAsString = "Middle";
            this.txtContractOperator.Appearance = appearance17;
            this.txtContractOperator.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.wellBindingSource, "ContractOperator", true));
            this.txtContractOperator.Location = new System.Drawing.Point(178, 78);
            this.txtContractOperator.MaxLength = 50;
            this.txtContractOperator.Name = "txtContractOperator";
            this.txtContractOperator.Size = new System.Drawing.Size(154, 19);
            this.txtContractOperator.TabIndex = 3;
            this.txtContractOperator.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // label3
            // 
            appearance14.TextHAlignAsString = "Right";
            this.label3.Appearance = appearance14;
            this.label3.Location = new System.Drawing.Point(3, 78);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(169, 19);
            this.label3.TabIndex = 4;
            this.label3.Text = "Contract Operator:";
            this.label3.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // label2
            // 
            appearance15.TextHAlignAsString = "Right";
            this.label2.Appearance = appearance15;
            this.label2.Location = new System.Drawing.Point(3, 3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(169, 19);
            this.label2.TabIndex = 1;
            this.label2.Text = "Well:";
            this.label2.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // label1
            // 
            appearance16.TextHAlignAsString = "Right";
            this.label1.Appearance = appearance16;
            this.label1.Location = new System.Drawing.Point(3, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(169, 19);
            this.label1.TabIndex = 2;
            this.label1.Text = "Project:";
            this.label1.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // btnOK
            // 
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOK.Location = new System.Drawing.Point(518, 334);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(73, 24);
            this.btnOK.TabIndex = 22;
            this.btnOK.Text = "&Save";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.CausesValidation = false;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(596, 334);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(73, 24);
            this.btnCancel.TabIndex = 23;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // TableLayoutPanel2
            // 
            this.TableLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.TableLayoutPanel2.ColumnCount = 4;
            this.TableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 175F));
            this.TableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.TableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 175F));
            this.TableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.TableLayoutPanel2.Controls.Add(this.cboProjects, 1, 1);
            this.TableLayoutPanel2.Controls.Add(this.label12, 2, 6);
            this.TableLayoutPanel2.Controls.Add(this.label2, 0, 0);
            this.TableLayoutPanel2.Controls.Add(this.label1, 0, 1);
            this.TableLayoutPanel2.Controls.Add(this.txtField, 3, 2);
            this.TableLayoutPanel2.Controls.Add(this.lblPurpose, 0, 2);
            this.TableLayoutPanel2.Controls.Add(this.label3, 0, 3);
            this.TableLayoutPanel2.Controls.Add(this.label4, 0, 4);
            this.TableLayoutPanel2.Controls.Add(this.txtPermitOrLicenseNumber, 3, 6);
            this.TableLayoutPanel2.Controls.Add(this.label13, 2, 5);
            this.TableLayoutPanel2.Controls.Add(this.txtAPI, 3, 5);
            this.TableLayoutPanel2.Controls.Add(this.label5, 0, 5);
            this.TableLayoutPanel2.Controls.Add(this.txtUWI, 3, 4);
            this.TableLayoutPanel2.Controls.Add(this.label6, 0, 6);
            this.TableLayoutPanel2.Controls.Add(this.txtLocation, 3, 3);
            this.TableLayoutPanel2.Controls.Add(this.label14, 2, 4);
            this.TableLayoutPanel2.Controls.Add(this.label7, 0, 7);
            this.TableLayoutPanel2.Controls.Add(this.txtHole, 3, 1);
            this.TableLayoutPanel2.Controls.Add(this.label10, 2, 3);
            this.TableLayoutPanel2.Controls.Add(this.txtPlatformSlot, 3, 0);
            this.TableLayoutPanel2.Controls.Add(this.label11, 2, 2);
            this.TableLayoutPanel2.Controls.Add(this.txtContractOperator, 1, 3);
            this.TableLayoutPanel2.Controls.Add(this.txtState, 1, 5);
            this.TableLayoutPanel2.Controls.Add(this.label9, 2, 1);
            this.TableLayoutPanel2.Controls.Add(this.txtCountry, 1, 6);
            this.TableLayoutPanel2.Controls.Add(this.txtProvince, 1, 7);
            this.TableLayoutPanel2.Controls.Add(this.label8, 2, 0);
            this.TableLayoutPanel2.Controls.Add(this.txtWellName, 1, 0);
            this.TableLayoutPanel2.Controls.Add(this.cboPurpose, 1, 2);
            this.TableLayoutPanel2.Controls.Add(this.cboCountry, 1, 4);
            this.TableLayoutPanel2.Location = new System.Drawing.Point(9, 3);
            this.TableLayoutPanel2.Name = "TableLayoutPanel2";
            this.TableLayoutPanel2.RowCount = 8;
            this.TableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.TableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.TableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.TableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.TableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.TableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.TableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.TableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.TableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.TableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.TableLayoutPanel2.Size = new System.Drawing.Size(671, 205);
            this.TableLayoutPanel2.TabIndex = 0;
            // 
            // cboProjects
            // 
            this.cboProjects.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.cboProjects.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.wellBindingSource, "Project", true));
            this.cboProjects.DisplayMember = "ProjectName";
            this.cboProjects.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList;
            this.cboProjects.Location = new System.Drawing.Point(178, 28);
            this.cboProjects.Name = "cboProjects";
            this.cboProjects.Size = new System.Drawing.Size(154, 21);
            this.cboProjects.TabIndex = 1;
            this.cboProjects.SelectionChanged += new System.EventHandler(this.cboProjects_SelectedIndexChanged);
            // 
            // txtWellName
            // 
            this.txtWellName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            appearance22.TextVAlignAsString = "Middle";
            this.txtWellName.Appearance = appearance22;
            this.txtWellName.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.wellBindingSource, "WellName", true));
            this.txtWellName.Location = new System.Drawing.Point(178, 3);
            this.txtWellName.MaxLength = 50;
            this.txtWellName.Name = "txtWellName";
            this.txtWellName.Size = new System.Drawing.Size(154, 19);
            this.txtWellName.TabIndex = 0;
            this.txtWellName.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // cboPurpose
            // 
            this.cboPurpose.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.cboPurpose.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.wellBindingSource, "Purpose", true));
            this.cboPurpose.DisplayMember = "ProjectName";
            this.cboPurpose.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList;
            this.cboPurpose.Location = new System.Drawing.Point(178, 53);
            this.cboPurpose.Name = "cboPurpose";
            this.cboPurpose.Size = new System.Drawing.Size(154, 21);
            this.cboPurpose.TabIndex = 2;
            this.cboPurpose.SelectionChanged += new System.EventHandler(this.cboPurpose_SelectedIndexChanged);
            // 
            // cboCountry
            // 
            this.cboCountry.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.cboCountry.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.wellBindingSource, "Country", true));
            this.cboCountry.DisplayMember = "";
            this.cboCountry.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList;
            this.cboCountry.Location = new System.Drawing.Point(178, 103);
            this.cboCountry.Name = "cboCountry";
            this.cboCountry.Size = new System.Drawing.Size(154, 21);
            this.cboCountry.TabIndex = 4;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Controls.Add(this.gboElevations, 0, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(10, 232);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(668, 95);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // WellEditUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.TableLayoutPanel2);
            this.Name = "WellEditUserControl";
            this.Size = new System.Drawing.Size(688, 366);
            this.UnitSystem = ((RWeb.Infrastructure.Interface.UnitSystem)(resources.GetObject("$this.UnitSystem")));
            this.Load += new System.EventHandler(this.WellEdit_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gboElevations)).EndInit();
            this.gboElevations.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboWellElevation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.wellBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRigKB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRigRT)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtField)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPermitOrLicenseNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAPI)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUWI)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLocation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHole)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPlatformSlot)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtProvince)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCountry)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtState)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtContractOperator)).EndInit();
            this.TableLayoutPanel2.ResumeLayout(false);
            this.TableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboProjects)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtWellName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboPurpose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboCountry)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ImageList imageListSmall;
        private System.Windows.Forms.BindingSource wellBindingSource;
        private Infragistics.Win.Misc.UltraGroupBox gboElevations;
        private Infragistics.Win.Misc.UltraLabel lblRigRT;
        private Infragistics.Win.UltraWinEditors.UltraNumericEditor txtRigRT;
        private Infragistics.Win.UltraWinEditors.UltraNumericEditor txtRigKB;
        private Infragistics.Win.Misc.UltraLabel lblRigKB;
        private Infragistics.Win.Misc.UltraLabel label13;
        private Infragistics.Win.Misc.UltraLabel label14;
        private Infragistics.Win.Misc.UltraLabel label10;
        private Infragistics.Win.Misc.UltraLabel label11;
        private Infragistics.Win.Misc.UltraLabel label9;
        private Infragistics.Win.UltraWinEditors.UltraTextEditor txtPermitOrLicenseNumber;
        private Infragistics.Win.UltraWinEditors.UltraTextEditor txtAPI;
        private Infragistics.Win.UltraWinEditors.UltraTextEditor txtUWI;
        private Infragistics.Win.UltraWinEditors.UltraTextEditor txtLocation;
        private Infragistics.Win.UltraWinEditors.UltraTextEditor txtHole;
        private Infragistics.Win.UltraWinEditors.UltraTextEditor txtPlatformSlot;
        private Infragistics.Win.Misc.UltraLabel label8;
        private Infragistics.Win.UltraWinEditors.UltraTextEditor txtProvince;
        private Infragistics.Win.Misc.UltraLabel label7;
        private Infragistics.Win.UltraWinEditors.UltraTextEditor txtCountry;
        private Infragistics.Win.Misc.UltraLabel label6;
        private Infragistics.Win.UltraWinEditors.UltraTextEditor txtState;
        private Infragistics.Win.Misc.UltraLabel label5;
        private Infragistics.Win.Misc.UltraLabel label4;
        private Infragistics.Win.UltraWinEditors.UltraTextEditor txtContractOperator;
        private Infragistics.Win.Misc.UltraLabel label3;
        private Infragistics.Win.Misc.UltraLabel label2;
        private Infragistics.Win.Misc.UltraLabel label1;
        private Infragistics.Win.UltraWinEditors.UltraTextEditor txtField;
        private Infragistics.Win.Misc.UltraLabel lblPurpose;
        private Infragistics.Win.Misc.UltraLabel lblPermanentDatum;
        private Infragistics.Win.Misc.UltraLabel label12;
        private Infragistics.Win.Misc.UltraButton btnOK;
        private Infragistics.Win.Misc.UltraButton btnCancel;
        internal System.Windows.Forms.TableLayoutPanel TableLayoutPanel2;
        internal System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        internal System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private Infragistics.Win.UltraWinEditors.UltraTextEditor txtWellName;
        private RWeb6.UI.Windows.Controls.ComboEditor cboProjects;
        private RWeb6.UI.Windows.Controls.ComboEditor cboPurpose;
        private RWeb6.UI.Windows.Controls.ComboEditor cboCountry;
        private RWeb6.UI.Windows.Controls.ComboEditor cboWellElevation;
    }
}
