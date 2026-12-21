using RWeb6.FW.Persistence;

namespace RWeb6.UI.Windows.PressureExplorer
{
    partial class OpenDialog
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
            this.components = new System.ComponentModel.Container();
            Infragistics.Win.Appearance appearance1 = new Infragistics.Win.Appearance();
            Infragistics.Win.UltraWinGrid.UltraGridBand ultraGridBand1 = new Infragistics.Win.UltraWinGrid.UltraGridBand("", -1);
            Infragistics.Win.UltraWinGrid.UltraGridColumn ultraGridColumn1 = new Infragistics.Win.UltraWinGrid.UltraGridColumn("", 0);
            Infragistics.Win.UltraWinGrid.UltraGridColumn ultraGridColumn2 = new Infragistics.Win.UltraWinGrid.UltraGridColumn("", 1);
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
            this.listView = new System.Windows.Forms.ListView();
            this.Description = new System.Windows.Forms.ColumnHeader();
            this.Definitive = new System.Windows.Forms.ColumnHeader();
            this.Well = new System.Windows.Forms.ColumnHeader();
            this.Suite = new System.Windows.Forms.ColumnHeader();
            this.Run = new System.Windows.Forms.ColumnHeader();
            this.User = new System.Windows.Forms.ColumnHeader();
            this.CreatedOn = new System.Windows.Forms.ColumnHeader();
            this.Modified = new System.Windows.Forms.ColumnHeader();
            this.bindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.runList = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cboProjects = new RWeb6.UI.Windows.Controls.ComboEditor();
            this.cboWells = new RWeb6.UI.Windows.Controls.ComboEditor();
            this.cboRuns = new RWeb6.UI.Windows.Controls.ComboEditor();
            this.label6 = new System.Windows.Forms.Label();
            this.ucboRuns = new Infragistics.Win.UltraWinGrid.UltraCombo();
            this.label7 = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboProjects)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboWells)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboRuns)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucboRuns)).BeginInit();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.Enabled = false;
            this.btnOK.Location = new System.Drawing.Point(464, 353);
            this.btnOK.TabIndex = 8;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(546, 353);
            this.btnCancel.TabIndex = 9;
            // 
            // listView
            // 
            this.listView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Description,
            this.Definitive,
            this.Well,
            this.Suite,
            this.Run,
            this.User,
            this.CreatedOn,
            this.Modified});
            this.listView.FullRowSelect = true;
            this.listView.Location = new System.Drawing.Point(12, 122);
            this.listView.Name = "listView";
            this.listView.Size = new System.Drawing.Size(609, 225);
            this.listView.TabIndex = 6;
            this.listView.UseCompatibleStateImageBehavior = false;
            this.listView.View = System.Windows.Forms.View.Details;
            // 
            // Description
            // 
            this.Description.Text = "Description";
            // 
            // Definitive
            // 
            this.Definitive.Text = "Definitive";
            // 
            // Well
            // 
            this.Well.Text = "Well";
            // 
            // Suite
            // 
            this.Suite.Text = "Suite";
            // 
            // Run
            // 
            this.Run.Text = "Run";
            // 
            // User
            // 
            this.User.Text = "User";
            // 
            // CreatedOn
            // 
            this.CreatedOn.Text = "Created";
            // 
            // Modified
            // 
            this.Modified.Text = "Modified";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(421, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Pretest Result";
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Items.AddRange(new object[] {
            "(No Filter)",
            "Valid",
            "Aborted",
            "Dry",
            "Seal Failure",
            "Super Charged",
            "Tight"});
            this.cboStatus.Location = new System.Drawing.Point(500, 14);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(121, 21);
            this.cboStatus.TabIndex = 3;
            // 
            // runList
            // 
            this.runList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.runList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.runList.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.runList.FormattingEnabled = true;
            this.runList.Items.AddRange(new object[] {
            "Any Run",
            "Selected Runs"});
            this.runList.Location = new System.Drawing.Point(432, 43);
            this.runList.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.runList.Name = "runList";
            this.runList.Size = new System.Drawing.Size(188, 21);
            this.runList.TabIndex = 4;
            this.runList.Visible = false;
            this.runList.SelectedIndexChanged += new System.EventHandler(this.runList_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(364, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(26, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Run";
            this.label2.Visible = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Project";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 43);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(27, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "Well";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 71);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(26, 13);
            this.label5.TabIndex = 11;
            this.label5.Text = "Run";
            // 
            // cboProjects
            // 
            this.cboProjects.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList;
            this.cboProjects.Location = new System.Drawing.Point(80, 13);
            this.cboProjects.Name = "cboProjects";
            this.cboProjects.Size = new System.Drawing.Size(320, 22);
            this.cboProjects.TabIndex = 0;
            this.cboProjects.ValueChanged += new System.EventHandler(this.cboProjects_ValueChanged);
            // 
            // cboWells
            // 
            this.cboWells.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList;
            this.cboWells.Location = new System.Drawing.Point(80, 40);
            this.cboWells.Name = "cboWells";
            this.cboWells.Size = new System.Drawing.Size(320, 22);
            this.cboWells.TabIndex = 1;
            this.cboWells.ValueChanged += new System.EventHandler(this.cboWells_ValueChanged);
            // 
            // cboRuns
            // 
            this.cboRuns.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList;
            this.cboRuns.Location = new System.Drawing.Point(80, 68);
            this.cboRuns.Name = "cboRuns";
            this.cboRuns.Size = new System.Drawing.Size(320, 22);
            this.cboRuns.TabIndex = 2;
            this.cboRuns.ValueChanged += new System.EventHandler(this.cboRuns_ValueChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 106);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(84, 13);
            this.label6.TabIndex = 12;
            this.label6.Text = "Available Views:";
            // 
            // ucboRuns
            // 
            this.ucboRuns.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            appearance1.BackColor = System.Drawing.SystemColors.Window;
            appearance1.BorderColor = System.Drawing.SystemColors.InactiveCaption;
            this.ucboRuns.DisplayLayout.Appearance = appearance1;
            ultraGridColumn1.Header.VisiblePosition = 0;
            ultraGridColumn2.Header.VisiblePosition = 1;
            ultraGridBand1.Columns.AddRange(new object[] {
            ultraGridColumn1,
            ultraGridColumn2});
            this.ucboRuns.DisplayLayout.BandsSerializer.Add(ultraGridBand1);
            this.ucboRuns.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid;
            this.ucboRuns.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.False;
            appearance2.BackColor = System.Drawing.SystemColors.ActiveBorder;
            appearance2.BackColor2 = System.Drawing.SystemColors.ControlDark;
            appearance2.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical;
            appearance2.BorderColor = System.Drawing.SystemColors.Window;
            this.ucboRuns.DisplayLayout.GroupByBox.Appearance = appearance2;
            appearance3.ForeColor = System.Drawing.SystemColors.GrayText;
            this.ucboRuns.DisplayLayout.GroupByBox.BandLabelAppearance = appearance3;
            this.ucboRuns.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid;
            appearance4.BackColor = System.Drawing.SystemColors.ControlLightLight;
            appearance4.BackColor2 = System.Drawing.SystemColors.Control;
            appearance4.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal;
            appearance4.ForeColor = System.Drawing.SystemColors.GrayText;
            this.ucboRuns.DisplayLayout.GroupByBox.PromptAppearance = appearance4;
            this.ucboRuns.DisplayLayout.MaxColScrollRegions = 1;
            this.ucboRuns.DisplayLayout.MaxRowScrollRegions = 1;
            appearance5.BackColor = System.Drawing.SystemColors.Window;
            appearance5.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ucboRuns.DisplayLayout.Override.ActiveCellAppearance = appearance5;
            appearance6.BackColor = System.Drawing.SystemColors.Highlight;
            appearance6.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.ucboRuns.DisplayLayout.Override.ActiveRowAppearance = appearance6;
            this.ucboRuns.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted;
            this.ucboRuns.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted;
            appearance7.BackColor = System.Drawing.SystemColors.Window;
            this.ucboRuns.DisplayLayout.Override.CardAreaAppearance = appearance7;
            appearance8.BorderColor = System.Drawing.Color.Silver;
            appearance8.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter;
            this.ucboRuns.DisplayLayout.Override.CellAppearance = appearance8;
            this.ucboRuns.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText;
            this.ucboRuns.DisplayLayout.Override.CellPadding = 0;
            appearance9.BackColor = System.Drawing.SystemColors.Control;
            appearance9.BackColor2 = System.Drawing.SystemColors.ControlDark;
            appearance9.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element;
            appearance9.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal;
            appearance9.BorderColor = System.Drawing.SystemColors.Window;
            this.ucboRuns.DisplayLayout.Override.GroupByRowAppearance = appearance9;
            appearance10.TextHAlignAsString = "Left";
            this.ucboRuns.DisplayLayout.Override.HeaderAppearance = appearance10;
            this.ucboRuns.DisplayLayout.Override.HeaderClickAction = Infragistics.Win.UltraWinGrid.HeaderClickAction.SortMulti;
            this.ucboRuns.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand;
            appearance11.BackColor = System.Drawing.SystemColors.Window;
            appearance11.BorderColor = System.Drawing.Color.Silver;
            this.ucboRuns.DisplayLayout.Override.RowAppearance = appearance11;
            this.ucboRuns.DisplayLayout.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.False;
            appearance12.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ucboRuns.DisplayLayout.Override.TemplateAddRowAppearance = appearance12;
            this.ucboRuns.DisplayLayout.ScrollBounds = Infragistics.Win.UltraWinGrid.ScrollBounds.ScrollToFill;
            this.ucboRuns.DisplayLayout.ScrollStyle = Infragistics.Win.UltraWinGrid.ScrollStyle.Immediate;
            this.ucboRuns.DisplayLayout.ViewStyleBand = Infragistics.Win.UltraWinGrid.ViewStyleBand.OutlookGroupBy;
            this.ucboRuns.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Default;
            this.ucboRuns.DropDownStyle = Infragistics.Win.UltraWinGrid.UltraComboStyle.DropDownList;
            this.ucboRuns.Location = new System.Drawing.Point(375, 68);
            this.ucboRuns.Name = "ucboRuns";
            this.ucboRuns.Size = new System.Drawing.Size(246, 23);
            this.ucboRuns.TabIndex = 5;
            this.ucboRuns.Visible = false;
            this.ucboRuns.InitializeLayout += new Infragistics.Win.UltraWinGrid.InitializeLayoutEventHandler(this.ucboRuns_InitializeLayout);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(13, 358);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(83, 13);
            this.label7.TabIndex = 14;
            this.label7.Text = "Search all views";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(102, 355);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(206, 21);
            this.txtSearch.TabIndex = 7;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // OpenDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(633, 385);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.ucboRuns);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cboRuns);
            this.Controls.Add(this.cboWells);
            this.Controls.Add(this.cboProjects);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.runList);
            this.Controls.Add(this.listView);
            this.Controls.Add(this.cboStatus);
            this.Controls.Add(this.label1);
            this.Name = "OpenDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Open Pressure View";
            this.Load += new System.EventHandler(this.OpenDialog_Load);
            this.Controls.SetChildIndex(this.label1, 0);
            this.Controls.SetChildIndex(this.cboStatus, 0);
            this.Controls.SetChildIndex(this.listView, 0);
            this.Controls.SetChildIndex(this.runList, 0);
            this.Controls.SetChildIndex(this.label2, 0);
            this.Controls.SetChildIndex(this.label3, 0);
            this.Controls.SetChildIndex(this.label4, 0);
            this.Controls.SetChildIndex(this.label5, 0);
            this.Controls.SetChildIndex(this.btnOK, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.cboProjects, 0);
            this.Controls.SetChildIndex(this.cboWells, 0);
            this.Controls.SetChildIndex(this.cboRuns, 0);
            this.Controls.SetChildIndex(this.label6, 0);
            this.Controls.SetChildIndex(this.ucboRuns, 0);
            this.Controls.SetChildIndex(this.label7, 0);
            this.Controls.SetChildIndex(this.txtSearch, 0);
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboProjects)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboWells)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboRuns)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucboRuns)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView listView;
        private System.Windows.Forms.ColumnHeader Description;
        private System.Windows.Forms.ColumnHeader Definitive;
        private System.Windows.Forms.ColumnHeader User;
        private System.Windows.Forms.ColumnHeader CreatedOn;
        private System.Windows.Forms.ColumnHeader Modified;
        private System.Windows.Forms.ColumnHeader Well;
        private System.Windows.Forms.BindingSource bindingSource;
        private System.Windows.Forms.ColumnHeader Suite;
        private System.Windows.Forms.ColumnHeader Run;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.ComboBox runList;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private RWeb6.UI.Windows.Controls.ComboEditor cboProjects;
        private RWeb6.UI.Windows.Controls.ComboEditor cboWells;
        private RWeb6.UI.Windows.Controls.ComboEditor cboRuns;
        private System.Windows.Forms.Label label6;
        private Infragistics.Win.UltraWinGrid.UltraCombo ucboRuns;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtSearch;

    }
}