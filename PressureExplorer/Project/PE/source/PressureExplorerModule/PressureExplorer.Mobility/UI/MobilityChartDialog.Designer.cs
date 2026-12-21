namespace RWeb.PressureExplorer.Mobility.UI
{
    partial class MobilityChartDialog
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
            Infragistics.Win.Appearance appearance2 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance1 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance3 = new Infragistics.Win.Appearance();
            this.txtXAxisMax = new Infragistics.Win.UltraWinEditors.UltraNumericEditor();
            this.txtLogarithmicBase = new Infragistics.Win.UltraWinEditors.UltraNumericEditor();
            this.txtXAxisMin = new Infragistics.Win.UltraWinEditors.UltraNumericEditor();
            this.xAxisMinorStyle = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.xAxisMinorColor = new Infragistics.Win.UltraWinEditors.UltraColorPicker();
            this.showXMinorGrid = new System.Windows.Forms.CheckBox();
            this.xAxisMajorStyle = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.xAxisMajorColor = new Infragistics.Win.UltraWinEditors.UltraColorPicker();
            this.showXMajorGrid = new System.Windows.Forms.CheckBox();
            this.txtAxisTickCount = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.lblXAxisLogarithmicBase = new System.Windows.Forms.Label();
            this.lblXAxisMaximum = new System.Windows.Forms.Label();
            this.lblXAxisMinimum = new System.Windows.Forms.Label();
            this.fontDialog = new System.Windows.Forms.FontDialog();
            this.colorDialog = new System.Windows.Forms.ColorDialog();
            this.ultraGroupBox1 = new Infragistics.Win.Misc.UltraGroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.txtXAxisMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLogarithmicBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtXAxisMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xAxisMinorColor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xAxisMajorColor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAxisTickCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ultraGroupBox1)).BeginInit();
            this.ultraGroupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(409, 232);
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(491, 232);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // txtXAxisMax
            // 
            this.txtXAxisMax.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            appearance2.TextHAlignAsString = "Right";
            appearance2.TextVAlignAsString = "Middle";
            this.txtXAxisMax.Appearance = appearance2;
            this.txtXAxisMax.Location = new System.Drawing.Point(403, 24);
            this.txtXAxisMax.Name = "txtXAxisMax";
            this.txtXAxisMax.Nullable = true;
            this.txtXAxisMax.NumericType = Infragistics.Win.UltraWinEditors.NumericType.Double;
            this.txtXAxisMax.PromptChar = ' ';
            this.txtXAxisMax.Size = new System.Drawing.Size(126, 22);
            this.txtXAxisMax.TabIndex = 30;
            // 
            // txtLogarithmicBase
            // 
            this.txtLogarithmicBase.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            appearance1.TextHAlignAsString = "Right";
            appearance1.TextVAlignAsString = "Middle";
            this.txtLogarithmicBase.Appearance = appearance1;
            this.txtLogarithmicBase.Location = new System.Drawing.Point(161, 52);
            this.txtLogarithmicBase.Name = "txtLogarithmicBase";
            this.txtLogarithmicBase.Nullable = true;
            this.txtLogarithmicBase.PromptChar = ' ';
            this.txtLogarithmicBase.Size = new System.Drawing.Size(121, 22);
            this.txtLogarithmicBase.TabIndex = 29;
            // 
            // txtXAxisMin
            // 
            this.txtXAxisMin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            appearance3.TextHAlignAsString = "Right";
            appearance3.TextVAlignAsString = "Middle";
            this.txtXAxisMin.Appearance = appearance3;
            this.txtXAxisMin.Location = new System.Drawing.Point(161, 24);
            this.txtXAxisMin.Name = "txtXAxisMin";
            this.txtXAxisMin.Nullable = true;
            this.txtXAxisMin.NumericType = Infragistics.Win.UltraWinEditors.NumericType.Double;
            this.txtXAxisMin.PromptChar = ' ';
            this.txtXAxisMin.Size = new System.Drawing.Size(121, 22);
            this.txtXAxisMin.TabIndex = 28;
            // 
            // xAxisMinorStyle
            // 
            this.xAxisMinorStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.xAxisMinorStyle.FormattingEnabled = true;
            this.xAxisMinorStyle.Location = new System.Drawing.Point(403, 178);
            this.xAxisMinorStyle.Name = "xAxisMinorStyle";
            this.xAxisMinorStyle.Size = new System.Drawing.Size(135, 21);
            this.xAxisMinorStyle.TabIndex = 11;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(302, 180);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(57, 13);
            this.label12.TabIndex = 27;
            this.label12.Text = "Line Style:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(39, 180);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(42, 13);
            this.label13.TabIndex = 26;
            this.label13.Text = "Colour:";
            // 
            // xAxisMinorColor
            // 
            this.xAxisMinorColor.Location = new System.Drawing.Point(109, 177);
            this.xAxisMinorColor.Name = "xAxisMinorColor";
            this.xAxisMinorColor.Size = new System.Drawing.Size(175, 22);
            this.xAxisMinorColor.TabIndex = 10;
            this.xAxisMinorColor.Text = "Control";
            // 
            // showXMinorGrid
            // 
            this.showXMinorGrid.AutoSize = true;
            this.showXMinorGrid.Location = new System.Drawing.Point(22, 154);
            this.showXMinorGrid.Name = "showXMinorGrid";
            this.showXMinorGrid.Size = new System.Drawing.Size(124, 17);
            this.showXMinorGrid.TabIndex = 9;
            this.showXMinorGrid.Text = "Show Minor Gridlines";
            this.showXMinorGrid.UseVisualStyleBackColor = true;
            // 
            // xAxisMajorStyle
            // 
            this.xAxisMajorStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.xAxisMajorStyle.FormattingEnabled = true;
            this.xAxisMajorStyle.Location = new System.Drawing.Point(403, 117);
            this.xAxisMajorStyle.Name = "xAxisMajorStyle";
            this.xAxisMajorStyle.Size = new System.Drawing.Size(135, 21);
            this.xAxisMajorStyle.TabIndex = 8;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(302, 119);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(57, 13);
            this.label11.TabIndex = 22;
            this.label11.Text = "Line Style:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(39, 119);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(42, 13);
            this.label10.TabIndex = 21;
            this.label10.Text = "Colour:";
            // 
            // xAxisMajorColor
            // 
            this.xAxisMajorColor.Location = new System.Drawing.Point(109, 116);
            this.xAxisMajorColor.Name = "xAxisMajorColor";
            this.xAxisMajorColor.Size = new System.Drawing.Size(175, 22);
            this.xAxisMajorColor.TabIndex = 7;
            this.xAxisMajorColor.Text = "Control";
            // 
            // showXMajorGrid
            // 
            this.showXMajorGrid.AutoSize = true;
            this.showXMajorGrid.Location = new System.Drawing.Point(22, 93);
            this.showXMajorGrid.Name = "showXMajorGrid";
            this.showXMajorGrid.Size = new System.Drawing.Size(125, 17);
            this.showXMajorGrid.TabIndex = 6;
            this.showXMajorGrid.Text = "Show Major Gridlines";
            this.showXMajorGrid.UseVisualStyleBackColor = true;
            // 
            // txtAxisTickCount
            // 
            this.txtAxisTickCount.Location = new System.Drawing.Point(403, 54);
            this.txtAxisTickCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.txtAxisTickCount.Name = "txtAxisTickCount";
            this.txtAxisTickCount.Size = new System.Drawing.Size(55, 21);
            this.txtAxisTickCount.TabIndex = 5;
            this.txtAxisTickCount.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(302, 56);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(47, 13);
            this.label9.TabIndex = 17;
            this.label9.Text = "Division:";
            // 
            // lblXAxisLogarithmicBase
            // 
            this.lblXAxisLogarithmicBase.AutoSize = true;
            this.lblXAxisLogarithmicBase.Location = new System.Drawing.Point(19, 56);
            this.lblXAxisLogarithmicBase.Name = "lblXAxisLogarithmicBase";
            this.lblXAxisLogarithmicBase.Size = new System.Drawing.Size(88, 13);
            this.lblXAxisLogarithmicBase.TabIndex = 6;
            this.lblXAxisLogarithmicBase.Text = "LogarithmicBase:";
            // 
            // lblXAxisMaximum
            // 
            this.lblXAxisMaximum.AutoSize = true;
            this.lblXAxisMaximum.Location = new System.Drawing.Point(300, 28);
            this.lblXAxisMaximum.Name = "lblXAxisMaximum";
            this.lblXAxisMaximum.Size = new System.Drawing.Size(55, 13);
            this.lblXAxisMaximum.TabIndex = 3;
            this.lblXAxisMaximum.Text = "Maximum:";
            // 
            // lblXAxisMinimum
            // 
            this.lblXAxisMinimum.AutoSize = true;
            this.lblXAxisMinimum.Location = new System.Drawing.Point(19, 28);
            this.lblXAxisMinimum.Name = "lblXAxisMinimum";
            this.lblXAxisMinimum.Size = new System.Drawing.Size(51, 13);
            this.lblXAxisMinimum.TabIndex = 1;
            this.lblXAxisMinimum.Text = "Minimum:";
            // 
            // fontDialog
            // 
            this.fontDialog.ShowColor = true;
            // 
            // ultraGroupBox1
            // 
            this.ultraGroupBox1.Controls.Add(this.txtXAxisMax);
            this.ultraGroupBox1.Controls.Add(this.txtLogarithmicBase);
            this.ultraGroupBox1.Controls.Add(this.lblXAxisMinimum);
            this.ultraGroupBox1.Controls.Add(this.txtXAxisMin);
            this.ultraGroupBox1.Controls.Add(this.xAxisMinorStyle);
            this.ultraGroupBox1.Controls.Add(this.lblXAxisMaximum);
            this.ultraGroupBox1.Controls.Add(this.label12);
            this.ultraGroupBox1.Controls.Add(this.lblXAxisLogarithmicBase);
            this.ultraGroupBox1.Controls.Add(this.label13);
            this.ultraGroupBox1.Controls.Add(this.xAxisMinorColor);
            this.ultraGroupBox1.Controls.Add(this.showXMinorGrid);
            this.ultraGroupBox1.Controls.Add(this.label9);
            this.ultraGroupBox1.Controls.Add(this.xAxisMajorStyle);
            this.ultraGroupBox1.Controls.Add(this.txtAxisTickCount);
            this.ultraGroupBox1.Controls.Add(this.label11);
            this.ultraGroupBox1.Controls.Add(this.showXMajorGrid);
            this.ultraGroupBox1.Controls.Add(this.label10);
            this.ultraGroupBox1.Controls.Add(this.xAxisMajorColor);
            this.ultraGroupBox1.Location = new System.Drawing.Point(12, 12);
            this.ultraGroupBox1.Name = "ultraGroupBox1";
            this.ultraGroupBox1.Size = new System.Drawing.Size(553, 213);
            this.ultraGroupBox1.TabIndex = 3;
            this.ultraGroupBox1.Text = "X Axis";
            // 
            // MobilityChartDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(574, 264);
            this.Controls.Add(this.ultraGroupBox1);
            this.Name = "MobilityChartDialog";
            this.Text = "Mobility Option";
            this.Controls.SetChildIndex(this.btnOK, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.ultraGroupBox1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.txtXAxisMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLogarithmicBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtXAxisMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xAxisMinorColor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xAxisMajorColor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAxisTickCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ultraGroupBox1)).EndInit();
            this.ultraGroupBox1.ResumeLayout(false);
            this.ultraGroupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox xAxisMinorStyle;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private Infragistics.Win.UltraWinEditors.UltraColorPicker xAxisMinorColor;
        private System.Windows.Forms.CheckBox showXMinorGrid;
        private System.Windows.Forms.ComboBox xAxisMajorStyle;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private Infragistics.Win.UltraWinEditors.UltraColorPicker xAxisMajorColor;
        private System.Windows.Forms.CheckBox showXMajorGrid;
        private System.Windows.Forms.NumericUpDown txtAxisTickCount;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblXAxisLogarithmicBase;
        private System.Windows.Forms.Label lblXAxisMaximum;
        private System.Windows.Forms.Label lblXAxisMinimum;
        private Infragistics.Win.UltraWinEditors.UltraNumericEditor txtXAxisMax;
        private Infragistics.Win.UltraWinEditors.UltraNumericEditor txtLogarithmicBase;
        private Infragistics.Win.UltraWinEditors.UltraNumericEditor txtXAxisMin;
        private System.Windows.Forms.FontDialog fontDialog;
        private System.Windows.Forms.ColorDialog colorDialog;
        private Infragistics.Win.Misc.UltraGroupBox ultraGroupBox1;

    }
}