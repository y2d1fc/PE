using RWeb6.FW.Persistence;

namespace RWeb6.UI.Windows.PressureExplorer
{
    partial class SaveDialog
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
            this.cboView = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.chkDefinitive = new System.Windows.Forms.CheckBox();
            this.viewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label3 = new System.Windows.Forms.Label();
            this.lvwViews = new System.Windows.Forms.ListView();
            this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader2 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader5 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader3 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader4 = new System.Windows.Forms.ColumnHeader();
            this.cboRuns = new RWeb6.UI.Windows.Controls.ComboEditor();
            ((System.ComponentModel.ISupportInitialize)(this.viewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboRuns)).BeginInit();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(550, 327);
            this.btnOK.TabIndex = 4;
            this.btnOK.Text = "&Save";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(550, 353);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // cboView
            // 
            this.cboView.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.cboView.FormattingEnabled = true;
            this.cboView.Location = new System.Drawing.Point(122, 329);
            this.cboView.Name = "cboView";
            this.cboView.Size = new System.Drawing.Size(398, 21);
            this.cboView.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 332);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Pressure View Name:";
            // 
            // chkDefinitive
            // 
            this.chkDefinitive.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkDefinitive.AutoSize = true;
            this.chkDefinitive.Location = new System.Drawing.Point(122, 359);
            this.chkDefinitive.Name = "chkDefinitive";
            this.chkDefinitive.Size = new System.Drawing.Size(71, 17);
            this.chkDefinitive.TabIndex = 3;
            this.chkDefinitive.Text = "Definitive";
            this.chkDefinitive.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Primary Run:";
            // 
            // lvwViews
            // 
            this.lvwViews.AllowColumnReorder = true;
            this.lvwViews.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lvwViews.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader5,
            this.columnHeader3,
            this.columnHeader4});
            this.lvwViews.FullRowSelect = true;
            this.lvwViews.Location = new System.Drawing.Point(11, 32);
            this.lvwViews.Name = "lvwViews";
            this.lvwViews.Size = new System.Drawing.Size(613, 289);
            this.lvwViews.TabIndex = 1;
            this.lvwViews.UseCompatibleStateImageBehavior = false;
            this.lvwViews.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "View";
            this.columnHeader1.Width = 216;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Definitive";
            this.columnHeader2.Width = 86;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Author";
            this.columnHeader5.Width = 98;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Date Created";
            this.columnHeader3.Width = 103;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Date Modified";
            this.columnHeader4.Width = 93;
            // 
            // cboRuns
            // 
            this.cboRuns.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList;
            this.cboRuns.Location = new System.Drawing.Point(122, 4);
            this.cboRuns.Name = "cboRuns";
            this.cboRuns.Size = new System.Drawing.Size(499, 22);
            this.cboRuns.TabIndex = 0;
            this.cboRuns.ValueChanged += new System.EventHandler(this.cboRuns_ValueChanged);
            // 
            // SaveDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(633, 385);
            this.Controls.Add(this.cboRuns);
            this.Controls.Add(this.lvwViews);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.chkDefinitive);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cboView);
            this.Name = "SaveDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Save Pressure View";
            this.Load += new System.EventHandler(this.OpenSaveDialog_Load);
            this.Controls.SetChildIndex(this.cboView, 0);
            this.Controls.SetChildIndex(this.btnOK, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.label1, 0);
            this.Controls.SetChildIndex(this.chkDefinitive, 0);
            this.Controls.SetChildIndex(this.label3, 0);
            this.Controls.SetChildIndex(this.lvwViews, 0);
            this.Controls.SetChildIndex(this.cboRuns, 0);
            ((System.ComponentModel.ISupportInitialize)(this.viewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboRuns)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cboView;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox chkDefinitive;
        private System.Windows.Forms.BindingSource viewBindingSource;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListView lvwViews;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private RWeb6.UI.Windows.Controls.ComboEditor cboRuns;
    }
}