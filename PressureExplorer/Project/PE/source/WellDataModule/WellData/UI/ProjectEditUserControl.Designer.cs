using RWeb.Infrastructure.Interface;
using RWeb6.FW.Persistence;

namespace RWeb6.UI.Windows.WellData
{
    partial class ProjectEditUserControl
    {
        /// <summary>
        /// The presenter used by this view.
        /// </summary>
        private RWeb6.UI.Windows.WellData.ProjectEditUserControlPresenter _presenter = null;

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
            Infragistics.Win.Appearance appearance6 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance7 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance1 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance8 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance3 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance4 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance5 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance9 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance10 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance2 = new Infragistics.Win.Appearance();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProjectEditUserControl));
            this.btnCancel = new Infragistics.Win.Misc.UltraButton();
            this.btnOK = new Infragistics.Win.Misc.UltraButton();
            this.txtProjectRemarks = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.txtProjectAccount = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.ultraLabel4 = new Infragistics.Win.Misc.UltraLabel();
            this.txtProjectOwner = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.ultraLabel3 = new Infragistics.Win.Misc.UltraLabel();
            this.ultraLabel2 = new Infragistics.Win.Misc.UltraLabel();
            this.ultraLabel1 = new Infragistics.Win.Misc.UltraLabel();
            this.groupBox2 = new Infragistics.Win.Misc.UltraGroupBox();
            this.radCustom = new System.Windows.Forms.RadioButton();
            this.radAPI = new System.Windows.Forms.RadioButton();
            this.radImperial = new System.Windows.Forms.RadioButton();
            this.radMetric = new System.Windows.Forms.RadioButton();
            this.txtProjectName = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.TableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.ultraLabel5 = new Infragistics.Win.Misc.UltraLabel();
            ((System.ComponentModel.ISupportInitialize)(this.txtProjectRemarks)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtProjectAccount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtProjectOwner)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupBox2)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtProjectName)).BeginInit();
            this.TableLayoutPanel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(489, 376);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(73, 24);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOK.Location = new System.Drawing.Point(410, 376);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(73, 24);
            this.btnOK.TabIndex = 1;
            this.btnOK.Text = "&Save";
            this.btnOK.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // txtProjectRemarks
            // 
            this.txtProjectRemarks.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            appearance6.TextHAlignAsString = "Left";
            appearance6.TextVAlignAsString = "Middle";
            this.txtProjectRemarks.Appearance = appearance6;
            this.txtProjectRemarks.Location = new System.Drawing.Point(98, 193);
            this.txtProjectRemarks.MaxLength = 255;
            this.txtProjectRemarks.Multiline = true;
            this.txtProjectRemarks.Name = "txtProjectRemarks";
            this.txtProjectRemarks.Size = new System.Drawing.Size(456, 161);
            this.txtProjectRemarks.TabIndex = 4;
            this.txtProjectRemarks.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // txtProjectAccount
            // 
            this.txtProjectAccount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            appearance7.TextHAlignAsString = "Left";
            appearance7.TextVAlignAsString = "Middle";
            this.txtProjectAccount.Appearance = appearance7;
            this.txtProjectAccount.Location = new System.Drawing.Point(98, 167);
            this.txtProjectAccount.MaxLength = 25;
            this.txtProjectAccount.Name = "txtProjectAccount";
            this.txtProjectAccount.Size = new System.Drawing.Size(456, 19);
            this.txtProjectAccount.TabIndex = 3;
            this.txtProjectAccount.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // ultraLabel4
            // 
            appearance1.TextHAlignAsString = "Right";
            appearance1.TextVAlignAsString = "Middle";
            this.ultraLabel4.Appearance = appearance1;
            this.ultraLabel4.Location = new System.Drawing.Point(3, 167);
            this.ultraLabel4.Name = "ultraLabel4";
            this.ultraLabel4.Size = new System.Drawing.Size(89, 19);
            this.ultraLabel4.TabIndex = 15;
            this.ultraLabel4.Text = "Account Code:";
            this.ultraLabel4.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // txtProjectOwner
            // 
            this.txtProjectOwner.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            appearance8.TextHAlignAsString = "Left";
            appearance8.TextVAlignAsString = "Middle";
            this.txtProjectOwner.Appearance = appearance8;
            this.txtProjectOwner.Location = new System.Drawing.Point(98, 143);
            this.txtProjectOwner.MaxLength = 50;
            this.txtProjectOwner.Name = "txtProjectOwner";
            this.txtProjectOwner.Size = new System.Drawing.Size(456, 19);
            this.txtProjectOwner.TabIndex = 2;
            this.txtProjectOwner.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // ultraLabel3
            // 
            appearance3.TextHAlignAsString = "Right";
            appearance3.TextVAlignAsString = "Middle";
            this.ultraLabel3.Appearance = appearance3;
            this.ultraLabel3.Location = new System.Drawing.Point(3, 143);
            this.ultraLabel3.Name = "ultraLabel3";
            this.ultraLabel3.Size = new System.Drawing.Size(89, 18);
            this.ultraLabel3.TabIndex = 14;
            this.ultraLabel3.Text = "Project Owner:";
            this.ultraLabel3.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // ultraLabel2
            // 
            appearance4.TextHAlignAsString = "Right";
            appearance4.TextVAlignAsString = "Middle";
            this.ultraLabel2.Appearance = appearance4;
            this.ultraLabel2.Location = new System.Drawing.Point(3, 28);
            this.ultraLabel2.Name = "ultraLabel2";
            this.ultraLabel2.Size = new System.Drawing.Size(89, 19);
            this.ultraLabel2.TabIndex = 13;
            this.ultraLabel2.Text = "Unit System:";
            this.ultraLabel2.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // ultraLabel1
            // 
            appearance5.TextHAlignAsString = "Right";
            appearance5.TextVAlignAsString = "Middle";
            this.ultraLabel1.Appearance = appearance5;
            this.ultraLabel1.Location = new System.Drawing.Point(3, 3);
            this.ultraLabel1.Name = "ultraLabel1";
            this.ultraLabel1.Size = new System.Drawing.Size(89, 19);
            this.ultraLabel1.TabIndex = 12;
            this.ultraLabel1.Text = "Project Name:";
            this.ultraLabel1.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // groupBox2
            // 
            appearance9.TextHAlignAsString = "Right";
            appearance9.TextVAlignAsString = "Middle";
            this.groupBox2.Appearance = appearance9;
            this.groupBox2.Controls.Add(this.radCustom);
            this.groupBox2.Controls.Add(this.radAPI);
            this.groupBox2.Controls.Add(this.radImperial);
            this.groupBox2.Controls.Add(this.radMetric);
            this.groupBox2.Location = new System.Drawing.Point(98, 28);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(148, 108);
            this.groupBox2.TabIndex = 1;
            // 
            // radCustom
            // 
            this.radCustom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.radCustom.Location = new System.Drawing.Point(19, 80);
            this.radCustom.Name = "radCustom";
            this.radCustom.Size = new System.Drawing.Size(89, 17);
            this.radCustom.TabIndex = 3;
            this.radCustom.Tag = "CustomUnits_Id";
            this.radCustom.Text = "Custom";
            this.radCustom.UseVisualStyleBackColor = true;
            // 
            // radAPI
            // 
            this.radAPI.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.radAPI.Location = new System.Drawing.Point(19, 57);
            this.radAPI.Name = "radAPI";
            this.radAPI.Size = new System.Drawing.Size(71, 17);
            this.radAPI.TabIndex = 2;
            this.radAPI.Tag = "APIUnits_Id";
            this.radAPI.Text = "API";
            this.radAPI.UseVisualStyleBackColor = true;
            // 
            // radImperial
            // 
            this.radImperial.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.radImperial.Location = new System.Drawing.Point(19, 34);
            this.radImperial.Name = "radImperial";
            this.radImperial.Size = new System.Drawing.Size(90, 17);
            this.radImperial.TabIndex = 1;
            this.radImperial.Tag = "ImperialUnits_Id";
            this.radImperial.Text = "Imperial";
            this.radImperial.UseVisualStyleBackColor = true;
            // 
            // radMetric
            // 
            this.radMetric.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.radMetric.Location = new System.Drawing.Point(19, 11);
            this.radMetric.Name = "radMetric";
            this.radMetric.Size = new System.Drawing.Size(83, 17);
            this.radMetric.TabIndex = 0;
            this.radMetric.Tag = "MetricUnits_Id";
            this.radMetric.Text = "Metric";
            this.radMetric.UseVisualStyleBackColor = true;
            // 
            // txtProjectName
            // 
            this.txtProjectName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            appearance10.TextHAlignAsString = "Left";
            appearance10.TextVAlignAsString = "Middle";
            this.txtProjectName.Appearance = appearance10;
            this.txtProjectName.Location = new System.Drawing.Point(98, 3);
            this.txtProjectName.MaxLength = 50;
            this.txtProjectName.Name = "txtProjectName";
            this.txtProjectName.Size = new System.Drawing.Size(456, 19);
            this.txtProjectName.TabIndex = 0;
            this.txtProjectName.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            this.txtProjectName.Validating += new System.ComponentModel.CancelEventHandler(this.txtProjectName_Validating);
            // 
            // TableLayoutPanel4
            // 
            this.TableLayoutPanel4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.TableLayoutPanel4.ColumnCount = 2;
            this.TableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.TableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.TableLayoutPanel4.Controls.Add(this.groupBox2, 1, 1);
            this.TableLayoutPanel4.Controls.Add(this.ultraLabel5, 0, 4);
            this.TableLayoutPanel4.Controls.Add(this.txtProjectRemarks, 1, 4);
            this.TableLayoutPanel4.Controls.Add(this.ultraLabel1, 0, 0);
            this.TableLayoutPanel4.Controls.Add(this.ultraLabel3, 0, 2);
            this.TableLayoutPanel4.Controls.Add(this.txtProjectName, 1, 0);
            this.TableLayoutPanel4.Controls.Add(this.txtProjectOwner, 1, 2);
            this.TableLayoutPanel4.Controls.Add(this.ultraLabel2, 0, 1);
            this.TableLayoutPanel4.Controls.Add(this.ultraLabel4, 0, 3);
            this.TableLayoutPanel4.Controls.Add(this.txtProjectAccount, 1, 3);
            this.TableLayoutPanel4.Location = new System.Drawing.Point(8, 3);
            this.TableLayoutPanel4.Name = "TableLayoutPanel4";
            this.TableLayoutPanel4.RowCount = 5;
            this.TableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.TableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 115F));
            this.TableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.TableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.TableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this.TableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.TableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.TableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.TableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.TableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.TableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.TableLayoutPanel4.Size = new System.Drawing.Size(557, 360);
            this.TableLayoutPanel4.TabIndex = 0;
            // 
            // ultraLabel5
            // 
            appearance2.TextHAlignAsString = "Right";
            appearance2.TextVAlignAsString = "Middle";
            this.ultraLabel5.Appearance = appearance2;
            this.ultraLabel5.Location = new System.Drawing.Point(3, 193);
            this.ultraLabel5.Name = "ultraLabel5";
            this.ultraLabel5.Size = new System.Drawing.Size(89, 19);
            this.ultraLabel5.TabIndex = 16;
            this.ultraLabel5.Text = "Remark:";
            this.ultraLabel5.UseFlatMode = Infragistics.Win.DefaultableBoolean.True;
            // 
            // ProjectEditUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.TableLayoutPanel4);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Name = "ProjectEditUserControl";
            this.Size = new System.Drawing.Size(573, 411);
            //this.UnitSystem = ((UnitSystem)(resources.GetObject("$this.UnitSystem")));
            this.Load += new System.EventHandler(this.ProjectEditUserControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.txtProjectRemarks)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtProjectAccount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtProjectOwner)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupBox2)).EndInit();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtProjectName)).EndInit();
            this.TableLayoutPanel4.ResumeLayout(false);
            this.TableLayoutPanel4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Infragistics.Win.Misc.UltraGroupBox groupBox2;
        private System.Windows.Forms.RadioButton radMetric;
        private Infragistics.Win.UltraWinEditors.UltraTextEditor txtProjectName;
        private System.Windows.Forms.RadioButton radCustom;
        private System.Windows.Forms.RadioButton radAPI;
        private System.Windows.Forms.RadioButton radImperial;
        private Infragistics.Win.UltraWinEditors.UltraTextEditor txtProjectOwner;
        private Infragistics.Win.UltraWinEditors.UltraTextEditor txtProjectAccount;
        private Infragistics.Win.UltraWinEditors.UltraTextEditor txtProjectRemarks;
        private Infragistics.Win.Misc.UltraButton btnCancel;
        private Infragistics.Win.Misc.UltraButton btnOK;
        private Infragistics.Win.Misc.UltraLabel ultraLabel2;
        private Infragistics.Win.Misc.UltraLabel ultraLabel1;
        private Infragistics.Win.Misc.UltraLabel ultraLabel3;
        private Infragistics.Win.Misc.UltraLabel ultraLabel4;
        internal System.Windows.Forms.TableLayoutPanel TableLayoutPanel4;
        private Infragistics.Win.Misc.UltraLabel ultraLabel5;
    }
}