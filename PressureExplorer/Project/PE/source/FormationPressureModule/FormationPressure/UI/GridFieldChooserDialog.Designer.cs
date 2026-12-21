namespace RWeb6.UI.Windows.FormationPressure
{
    partial class GridFieldChooserDialog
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
            this.columnChooser = new Infragistics.Win.UltraWinGrid.UltraGridColumnChooser();
            this.chkSelectAll = new Infragistics.Win.UltraWinEditors.UltraCheckEditor();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnDeselect = new System.Windows.Forms.Button();
            this.chkShowUnselected = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.columnChooser)).BeginInit();
            this.SuspendLayout();
            // 
            // columnChooser
            // 
            this.columnChooser.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.columnChooser.ColumnDisplayOrder = Infragistics.Win.UltraWinGrid.ColumnDisplayOrder.SameAsGrid;
            this.columnChooser.DisplayLayout.AutoFitStyle = Infragistics.Win.UltraWinGrid.AutoFitStyle.ResizeAllColumns;
            this.columnChooser.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.False;
            this.columnChooser.DisplayLayout.MaxColScrollRegions = 1;
            this.columnChooser.DisplayLayout.MaxRowScrollRegions = 1;
            this.columnChooser.DisplayLayout.Override.AllowColMoving = Infragistics.Win.UltraWinGrid.AllowColMoving.NotAllowed;
            this.columnChooser.DisplayLayout.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.None;
            this.columnChooser.DisplayLayout.Override.AllowRowLayoutCellSizing = Infragistics.Win.UltraWinGrid.RowLayoutSizing.None;
            this.columnChooser.DisplayLayout.Override.AllowRowLayoutLabelSizing = Infragistics.Win.UltraWinGrid.RowLayoutSizing.None;
            this.columnChooser.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect;
            this.columnChooser.DisplayLayout.Override.CellPadding = 2;
            this.columnChooser.DisplayLayout.Override.ExpansionIndicator = Infragistics.Win.UltraWinGrid.ShowExpansionIndicator.Never;
            this.columnChooser.DisplayLayout.Override.HeaderClickAction = Infragistics.Win.UltraWinGrid.HeaderClickAction.Select;
            this.columnChooser.DisplayLayout.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.False;
            this.columnChooser.DisplayLayout.Override.RowSizing = Infragistics.Win.UltraWinGrid.RowSizing.AutoFixed;
            this.columnChooser.DisplayLayout.Override.SelectTypeCell = Infragistics.Win.UltraWinGrid.SelectType.None;
            this.columnChooser.DisplayLayout.Override.SelectTypeCol = Infragistics.Win.UltraWinGrid.SelectType.None;
            this.columnChooser.DisplayLayout.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.None;
            this.columnChooser.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.None;
            this.columnChooser.DisplayLayout.ScrollBounds = Infragistics.Win.UltraWinGrid.ScrollBounds.ScrollToFill;
            this.columnChooser.DisplayLayout.ScrollStyle = Infragistics.Win.UltraWinGrid.ScrollStyle.Immediate;
            this.columnChooser.Location = new System.Drawing.Point(12, 12);
            this.columnChooser.Name = "columnChooser";
            this.columnChooser.Size = new System.Drawing.Size(270, 348);
            this.columnChooser.Style = Infragistics.Win.UltraWinGrid.ColumnChooserStyle.AllColumnsWithCheckBoxes;
            this.columnChooser.StyleLibraryName = "";
            this.columnChooser.StyleSetName = "";
            this.columnChooser.TabIndex = 0;
            this.columnChooser.Text = "Column Chooser";
            // 
            // chkSelectAll
            // 
            this.chkSelectAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkSelectAll.Checked = true;
            this.chkSelectAll.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSelectAll.Location = new System.Drawing.Point(12, 384);
            this.chkSelectAll.Name = "chkSelectAll";
            this.chkSelectAll.Size = new System.Drawing.Size(131, 20);
            this.chkSelectAll.TabIndex = 2;
            this.chkSelectAll.Text = "Select / Deselect All";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Location = new System.Drawing.Point(207, 422);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "&Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnDeselect
            // 
            this.btnDeselect.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDeselect.AutoSize = true;
            this.btnDeselect.Location = new System.Drawing.Point(12, 422);
            this.btnDeselect.Name = "btnDeselect";
            this.btnDeselect.Size = new System.Drawing.Size(158, 23);
            this.btnDeselect.TabIndex = 3;
            this.btnDeselect.Text = "&Deselect Empty Columns Only";
            this.btnDeselect.UseVisualStyleBackColor = true;
            this.btnDeselect.Click += new System.EventHandler(this.btnDeselect_Click);
            // 
            // chkShowUnselected
            // 
            this.chkShowUnselected.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkShowUnselected.AutoSize = true;
            this.chkShowUnselected.Checked = true;
            this.chkShowUnselected.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowUnselected.Location = new System.Drawing.Point(12, 366);
            this.chkShowUnselected.Name = "chkShowUnselected";
            this.chkShowUnselected.Size = new System.Drawing.Size(153, 17);
            this.chkShowUnselected.TabIndex = 1;
            this.chkShowUnselected.Text = "Show Unselected Columns";
            this.chkShowUnselected.UseVisualStyleBackColor = true;
            // 
            // GridFieldChooserDialog
            // 
            this.AcceptButton = this.btnClose;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(292, 454);
            this.Controls.Add(this.chkShowUnselected);
            this.Controls.Add(this.btnDeselect);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.chkSelectAll);
            this.Controls.Add(this.columnChooser);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(300, 400);
            this.Name = "GridFieldChooserDialog";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Field Chooser";
            ((System.ComponentModel.ISupportInitialize)(this.columnChooser)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Infragistics.Win.UltraWinGrid.UltraGridColumnChooser columnChooser;
        private Infragistics.Win.UltraWinEditors.UltraCheckEditor chkSelectAll;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnDeselect;
        private System.Windows.Forms.CheckBox chkShowUnselected;
    }
}