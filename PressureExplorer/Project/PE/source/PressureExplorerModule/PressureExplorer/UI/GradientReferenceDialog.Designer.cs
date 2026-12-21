namespace RWeb.PressureExplorer.UI
{
    partial class GradientReferenceDialog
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
            this.cboRuns = new RWeb6.UI.Windows.Controls.ComboEditor();
            this.cboWells = new RWeb6.UI.Windows.Controls.ComboEditor();
            this.cboProjects = new RWeb6.UI.Windows.Controls.ComboEditor();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.listView = new System.Windows.Forms.ListView();
            this.Description = new System.Windows.Forms.ColumnHeader();
            this.View = new System.Windows.Forms.ColumnHeader();
            this.Well = new System.Windows.Forms.ColumnHeader();
            this.Suite = new System.Windows.Forms.ColumnHeader();
            this.Run = new System.Windows.Forms.ColumnHeader();
            this.GradientValue = new System.Windows.Forms.ColumnHeader();
            this.CreatedBy = new System.Windows.Forms.ColumnHeader();
            ((System.ComponentModel.ISupportInitialize)(this.cboRuns)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboWells)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboProjects)).BeginInit();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(581, 316);
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(663, 316);
            // 
            // cboRuns
            // 
            this.cboRuns.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList;
            this.cboRuns.Location = new System.Drawing.Point(82, 67);
            this.cboRuns.Name = "cboRuns";
            this.cboRuns.Size = new System.Drawing.Size(228, 22);
            this.cboRuns.TabIndex = 21;
            this.cboRuns.ValueChanged += new System.EventHandler(this.cboRuns_ValueChanged);
            // 
            // cboWells
            // 
            this.cboWells.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList;
            this.cboWells.Location = new System.Drawing.Point(82, 39);
            this.cboWells.Name = "cboWells";
            this.cboWells.Size = new System.Drawing.Size(228, 22);
            this.cboWells.TabIndex = 20;
            this.cboWells.ValueChanged += new System.EventHandler(this.cboWells_ValueChanged);
            // 
            // cboProjects
            // 
            this.cboProjects.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList;
            this.cboProjects.Location = new System.Drawing.Point(82, 12);
            this.cboProjects.Name = "cboProjects";
            this.cboProjects.Size = new System.Drawing.Size(228, 22);
            this.cboProjects.TabIndex = 19;
            this.cboProjects.ValueChanged += new System.EventHandler(this.cboProjects_ValueChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(14, 70);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(26, 13);
            this.label5.TabIndex = 24;
            this.label5.Text = "Run";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(14, 42);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(27, 13);
            this.label4.TabIndex = 23;
            this.label4.Text = "Well";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 13);
            this.label3.TabIndex = 22;
            this.label3.Text = "Project";
            // 
            // listView
            // 
            this.listView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Description,
            this.View,
            this.Well,
            this.Suite,
            this.Run,
            this.GradientValue,
            this.CreatedBy});
            this.listView.FullRowSelect = true;
            this.listView.Location = new System.Drawing.Point(11, 94);
            this.listView.MultiSelect = false;
            this.listView.Name = "listView";
            this.listView.Size = new System.Drawing.Size(727, 216);
            this.listView.TabIndex = 18;
            this.listView.UseCompatibleStateImageBehavior = false;
            this.listView.View = System.Windows.Forms.View.Details;
            // 
            // Description
            // 
            this.Description.Text = "Description";
            // 
            // View
            // 
            this.View.Text = "View";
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
            // GradientValue
            // 
            this.GradientValue.Text = "Gradient Value";
            // 
            // CreatedBy
            // 
            this.CreatedBy.Text = "Created By";
            // 
            // GradientReferenceDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(750, 346);
            this.Controls.Add(this.cboRuns);
            this.Controls.Add(this.cboWells);
            this.Controls.Add(this.cboProjects);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.listView);
            this.Name = "GradientReferenceDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Select Gradient Reference";
            this.Controls.SetChildIndex(this.listView, 0);
            this.Controls.SetChildIndex(this.label3, 0);
            this.Controls.SetChildIndex(this.label4, 0);
            this.Controls.SetChildIndex(this.label5, 0);
            this.Controls.SetChildIndex(this.cboProjects, 0);
            this.Controls.SetChildIndex(this.btnOK, 0);
            this.Controls.SetChildIndex(this.cboWells, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.cboRuns, 0);
            ((System.ComponentModel.ISupportInitialize)(this.cboRuns)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboWells)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboProjects)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private RWeb6.UI.Windows.Controls.ComboEditor cboRuns;
        private RWeb6.UI.Windows.Controls.ComboEditor cboWells;
        private RWeb6.UI.Windows.Controls.ComboEditor cboProjects;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListView listView;
        private System.Windows.Forms.ColumnHeader Description;
        private System.Windows.Forms.ColumnHeader View;
        private System.Windows.Forms.ColumnHeader Well;
        private System.Windows.Forms.ColumnHeader Suite;
        private System.Windows.Forms.ColumnHeader Run;
        private System.Windows.Forms.ColumnHeader GradientValue;
        private System.Windows.Forms.ColumnHeader CreatedBy;
    }
}