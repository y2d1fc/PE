using RWeb6.UI.Windows.FormationPressure;

namespace RWeb6.FormationPressure.UI
{
    partial class PressureChartDialog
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
            this.tabLabel = new System.Windows.Forms.TabPage();
            this.lteLabel = new RWeb6.UI.Windows.FormationPressure.LabelTitleEditor();
            this.lteSubTitle = new RWeb6.UI.Windows.FormationPressure.LabelTitleEditor();
            this.lteTitle = new RWeb6.UI.Windows.FormationPressure.LabelTitleEditor();
            this.gboGeneral = new System.Windows.Forms.GroupBox();
            this.leLabel = new RWeb6.UI.Windows.FormationPressure.LabelEditor();
            this.tabLegend = new System.Windows.Forms.TabPage();
            this.leLegend = new RWeb6.UI.Windows.FormationPressure.LabelEditor();
            this.ultraGroupBox1 = new Infragistics.Win.Misc.UltraGroupBox();
            this.chkMiniPresPsia = new Infragistics.Win.UltraWinEditors.UltraCheckEditor();
            this.chkIsip = new Infragistics.Win.UltraWinEditors.UltraCheckEditor();
            this.chkHydrostaticAfter = new Infragistics.Win.UltraWinEditors.UltraCheckEditor();
            this.chkOutlier = new Infragistics.Win.UltraWinEditors.UltraCheckEditor();
            this.chkFisp = new Infragistics.Win.UltraWinEditors.UltraCheckEditor();
            this.chkHydrostaticBefore = new Infragistics.Win.UltraWinEditors.UltraCheckEditor();
            this.tabZones = new System.Windows.Forms.TabPage();
            this.chkSelected = new System.Windows.Forms.CheckBox();
            this.chkListBox = new System.Windows.Forms.CheckedListBox();
            this.chkShowLegendZones = new System.Windows.Forms.CheckBox();
            this.tabControl1.SuspendLayout();
            this.tabSeries.SuspendLayout();
            this.tabLabel.SuspendLayout();
            this.gboGeneral.SuspendLayout();
            this.tabLegend.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ultraGroupBox1)).BeginInit();
            this.ultraGroupBox1.SuspendLayout();
            this.tabZones.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabLegend);
            this.tabControl1.Controls.Add(this.tabLabel);
            this.tabControl1.Controls.Add(this.tabZones);
            this.tabControl1.HotTrack = true;
            this.tabControl1.Location = new System.Drawing.Point(3, 3);
            this.tabControl1.Size = new System.Drawing.Size(561, 496);
            this.tabControl1.Controls.SetChildIndex(this.tabZones, 0);
            this.tabControl1.Controls.SetChildIndex(this.tabLabel, 0);
            this.tabControl1.Controls.SetChildIndex(this.tabLegend, 0);
            this.tabControl1.Controls.SetChildIndex(this.tabSeries, 0);
            // 
            // tabSeries
            // 
            this.tabSeries.Controls.Add(this.ultraGroupBox1);
            this.tabSeries.Size = new System.Drawing.Size(553, 470);
            this.tabSeries.Controls.SetChildIndex(this.ultraGroupBox1, 0);
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(403, 522);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(483, 522);
            // 
            // tabLabel
            // 
            this.tabLabel.Controls.Add(this.lteLabel);
            this.tabLabel.Controls.Add(this.lteSubTitle);
            this.tabLabel.Controls.Add(this.lteTitle);
            this.tabLabel.Controls.Add(this.gboGeneral);
            this.tabLabel.Location = new System.Drawing.Point(4, 22);
            this.tabLabel.Name = "tabLabel";
            this.tabLabel.Size = new System.Drawing.Size(553, 470);
            this.tabLabel.TabIndex = 5;
            this.tabLabel.Text = "Label";
            this.tabLabel.UseVisualStyleBackColor = true;
            // 
            // lteLabel
            // 
            this.lteLabel.Location = new System.Drawing.Point(12, 370);
            this.lteLabel.Name = "lteLabel";
            this.lteLabel.Size = new System.Drawing.Size(532, 104);
            this.lteLabel.TabIndex = 78;
            // 
            // lteSubTitle
            // 
            this.lteSubTitle.Location = new System.Drawing.Point(12, 267);
            this.lteSubTitle.Name = "lteSubTitle";
            this.lteSubTitle.Size = new System.Drawing.Size(532, 104);
            this.lteSubTitle.TabIndex = 77;
            // 
            // lteTitle
            // 
            this.lteTitle.Location = new System.Drawing.Point(11, 164);
            this.lteTitle.Name = "lteTitle";
            this.lteTitle.Size = new System.Drawing.Size(532, 104);
            this.lteTitle.TabIndex = 76;
            // 
            // gboGeneral
            // 
            this.gboGeneral.Controls.Add(this.leLabel);
            this.gboGeneral.Location = new System.Drawing.Point(11, 12);
            this.gboGeneral.Name = "gboGeneral";
            this.gboGeneral.Size = new System.Drawing.Size(524, 149);
            this.gboGeneral.TabIndex = 75;
            this.gboGeneral.TabStop = false;
            this.gboGeneral.Text = "General";
            // 
            // leLabel
            // 
            this.leLabel.Location = new System.Drawing.Point(2, 13);
            this.leLabel.Name = "leLabel";
            this.leLabel.Size = new System.Drawing.Size(519, 132);
            this.leLabel.TabIndex = 0;
            // 
            // tabLegend
            // 
            this.tabLegend.Controls.Add(this.leLegend);
            this.tabLegend.Location = new System.Drawing.Point(4, 22);
            this.tabLegend.Name = "tabLegend";
            this.tabLegend.Size = new System.Drawing.Size(553, 470);
            this.tabLegend.TabIndex = 6;
            this.tabLegend.Text = "Legend";
            this.tabLegend.UseVisualStyleBackColor = true;
            // 
            // leLegend
            // 
            this.leLegend.Location = new System.Drawing.Point(15, 12);
            this.leLegend.Name = "leLegend";
            this.leLegend.Size = new System.Drawing.Size(519, 132);
            this.leLegend.TabIndex = 0;
            // 
            // ultraGroupBox1
            // 
            this.ultraGroupBox1.Controls.Add(this.chkMiniPresPsia);
            this.ultraGroupBox1.Controls.Add(this.chkIsip);
            this.ultraGroupBox1.Controls.Add(this.chkHydrostaticAfter);
            this.ultraGroupBox1.Controls.Add(this.chkOutlier);
            this.ultraGroupBox1.Controls.Add(this.chkFisp);
            this.ultraGroupBox1.Controls.Add(this.chkHydrostaticBefore);
            this.ultraGroupBox1.Location = new System.Drawing.Point(7, 264);
            this.ultraGroupBox1.Name = "ultraGroupBox1";
            this.ultraGroupBox1.Size = new System.Drawing.Size(538, 169);
            this.ultraGroupBox1.TabIndex = 58;
            this.ultraGroupBox1.Text = "Series Type";
            // 
            // chkMiniPresPsia
            // 
            this.chkMiniPresPsia.Location = new System.Drawing.Point(303, 121);
            this.chkMiniPresPsia.Name = "chkMiniPresPsia";
            this.chkMiniPresPsia.Size = new System.Drawing.Size(136, 20);
            this.chkMiniPresPsia.TabIndex = 5;
            this.chkMiniPresPsia.Text = "Minimum Pressure Psia";
            // 
            // chkIsip
            // 
            this.chkIsip.Location = new System.Drawing.Point(303, 74);
            this.chkIsip.Name = "chkIsip";
            this.chkIsip.Size = new System.Drawing.Size(120, 20);
            this.chkIsip.TabIndex = 4;
            this.chkIsip.Text = "ISIP";
            // 
            // chkHydrostaticAfter
            // 
            this.chkHydrostaticAfter.Location = new System.Drawing.Point(23, 74);
            this.chkHydrostaticAfter.Name = "chkHydrostaticAfter";
            this.chkHydrostaticAfter.Size = new System.Drawing.Size(120, 20);
            this.chkHydrostaticAfter.TabIndex = 1;
            this.chkHydrostaticAfter.Text = "Hydrostatic After";
            // 
            // chkOutlier
            // 
            this.chkOutlier.Location = new System.Drawing.Point(23, 121);
            this.chkOutlier.Name = "chkOutlier";
            this.chkOutlier.Size = new System.Drawing.Size(120, 20);
            this.chkOutlier.TabIndex = 2;
            this.chkOutlier.Text = "Outlier";
            // 
            // chkFisp
            // 
            this.chkFisp.Location = new System.Drawing.Point(303, 29);
            this.chkFisp.Name = "chkFisp";
            this.chkFisp.Size = new System.Drawing.Size(120, 20);
            this.chkFisp.TabIndex = 3;
            this.chkFisp.Text = "FSIP";
            // 
            // chkHydrostaticBefore
            // 
            this.chkHydrostaticBefore.Location = new System.Drawing.Point(23, 29);
            this.chkHydrostaticBefore.Name = "chkHydrostaticBefore";
            this.chkHydrostaticBefore.Size = new System.Drawing.Size(120, 20);
            this.chkHydrostaticBefore.TabIndex = 0;
            this.chkHydrostaticBefore.Text = "Hydrostatic Before";
            // 
            // tabZones
            // 
            this.tabZones.Controls.Add(this.chkShowLegendZones);
            this.tabZones.Controls.Add(this.chkSelected);
            this.tabZones.Controls.Add(this.chkListBox);
            this.tabZones.Location = new System.Drawing.Point(4, 22);
            this.tabZones.Name = "tabZones";
            this.tabZones.Size = new System.Drawing.Size(553, 470);
            this.tabZones.TabIndex = 7;
            this.tabZones.Text = "Zones";
            this.tabZones.UseVisualStyleBackColor = true;
            // 
            // chkSelected
            // 
            this.chkSelected.AutoSize = true;
            this.chkSelected.Checked = true;
            this.chkSelected.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSelected.Location = new System.Drawing.Point(301, 15);
            this.chkSelected.Name = "chkSelected";
            this.chkSelected.Size = new System.Drawing.Size(114, 17);
            this.chkSelected.TabIndex = 3;
            this.chkSelected.Text = "Select/Deselect All";
            this.chkSelected.UseVisualStyleBackColor = true;
            // 
            // chkListBox
            // 
            this.chkListBox.CheckOnClick = true;
            this.chkListBox.FormattingEnabled = true;
            this.chkListBox.Location = new System.Drawing.Point(5, 15);
            this.chkListBox.Name = "chkListBox";
            this.chkListBox.Size = new System.Drawing.Size(275, 436);
            this.chkListBox.TabIndex = 2;
            // 
            // chkShowLegendZones
            // 
            this.chkShowLegendZones.AutoSize = true;
            this.chkShowLegendZones.Location = new System.Drawing.Point(301, 38);
            this.chkShowLegendZones.Name = "chkShowLegendZones";
            this.chkShowLegendZones.Size = new System.Drawing.Size(122, 17);
            this.chkShowLegendZones.TabIndex = 4;
            this.chkShowLegendZones.Text = "Show Legend Zones";
            this.chkShowLegendZones.UseVisualStyleBackColor = true;
            //this.chkShowLegendZones.CheckedChanged += new System.EventHandler(this.chkShowLegendZones_CheckedChanged);
            // 
            // PressureChartDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(565, 552);
            this.Name = "PressureChartDialog";
            this.Text = "Chart Options";
            this.tabControl1.ResumeLayout(false);
            this.tabSeries.ResumeLayout(false);
            this.tabLabel.ResumeLayout(false);
            this.gboGeneral.ResumeLayout(false);
            this.tabLegend.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ultraGroupBox1)).EndInit();
            this.ultraGroupBox1.ResumeLayout(false);
            this.tabZones.ResumeLayout(false);
            this.tabZones.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabPage tabLabel;
        private LabelTitleEditor lteTitle;
        private LabelTitleEditor lteSubTitle;
        private LabelTitleEditor lteLabel;
        private System.Windows.Forms.GroupBox gboGeneral;
        private LabelEditor leLabel;
        private System.Windows.Forms.TabPage tabLegend;
        private LabelEditor leLegend;
        private Infragistics.Win.Misc.UltraGroupBox ultraGroupBox1;
        private Infragistics.Win.UltraWinEditors.UltraCheckEditor chkMiniPresPsia;
        private Infragistics.Win.UltraWinEditors.UltraCheckEditor chkIsip;
        private Infragistics.Win.UltraWinEditors.UltraCheckEditor chkHydrostaticAfter;
        private Infragistics.Win.UltraWinEditors.UltraCheckEditor chkOutlier;
        private Infragistics.Win.UltraWinEditors.UltraCheckEditor chkFisp;
        private Infragistics.Win.UltraWinEditors.UltraCheckEditor chkHydrostaticBefore;
        private System.Windows.Forms.TabPage tabZones;
        private System.Windows.Forms.CheckBox chkSelected;
        private System.Windows.Forms.CheckedListBox chkListBox;
        private System.Windows.Forms.CheckBox chkShowLegendZones;

    }
}