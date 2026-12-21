namespace RWeb6.UI.Windows.Chart
{
    partial class ChartLineDialog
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
            Infragistics.Win.UltraWinEditors.EditorButton editorButton2 = new Infragistics.Win.UltraWinEditors.EditorButton();
            this.label = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chkOption = new System.Windows.Forms.CheckBox();
            this.showBackground = new System.Windows.Forms.CheckBox();
            this.backgroundColor = new Infragistics.Win.UltraWinEditors.UltraColorPicker();
            this.label6 = new System.Windows.Forms.Label();
            this.labelFont = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.showBorder = new System.Windows.Forms.CheckBox();
            this.label5 = new System.Windows.Forms.Label();
            this.borderColor = new Infragistics.Win.UltraWinEditors.UltraColorPicker();
            this.showEquation = new System.Windows.Forms.CheckBox();
            this.showRSquared = new System.Windows.Forms.CheckBox();
            this.showGradient = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.showLabel = new System.Windows.Forms.CheckBox();
            this.lineColor = new Infragistics.Win.UltraWinEditors.UltraColorPicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lineWidth = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.lineStyle = new System.Windows.Forms.ComboBox();
            this.fontDialog = new System.Windows.Forms.FontDialog();
            this.chkLegend = new System.Windows.Forms.CheckBox();
            this.chkVisible = new System.Windows.Forms.CheckBox();
            this.chkOption = new System.Windows.Forms.CheckBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.backgroundColor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.labelFont)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.borderColor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lineColor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lineWidth)).BeginInit();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(201, 354);
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(282, 354);
            // 
            // label
            // 
            this.label.Location = new System.Drawing.Point(102, 78);
            this.label.MaxLength = 50;
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(204, 21);
            this.label.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(36, 82);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Label:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.chkOption);
            this.groupBox1.Controls.Add(this.showBackground);
            this.groupBox1.Controls.Add(this.backgroundColor);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.labelFont);
            this.groupBox1.Controls.Add(this.showBorder);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.borderColor);
            this.groupBox1.Controls.Add(this.showEquation);
            this.groupBox1.Controls.Add(this.showRSquared);
            this.groupBox1.Controls.Add(this.showGradient);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.showLabel);
            this.groupBox1.Controls.Add(this.label);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(15, 96);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(342, 246);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Annotation";
            // 
            // chkOption
            // 
            this.chkOption.AutoSize = true;
            this.chkOption.Location = new System.Drawing.Point(121, 55);
            this.chkOption.Name = "chkOption";
            this.chkOption.Size = new System.Drawing.Size(123, 17);
            this.chkOption.TabIndex = 15;
            this.chkOption.Text = "Gradient Preference";
            this.chkOption.UseVisualStyleBackColor = true;
            // 
            // showBackground
            // 
            this.showBackground.AutoSize = true;
            this.showBackground.Location = new System.Drawing.Point(19, 188);
            this.showBackground.Name = "showBackground";
            this.showBackground.Size = new System.Drawing.Size(111, 17);
            this.showBackground.TabIndex = 8;
            this.showBackground.Text = "Show Background";
            this.showBackground.UseVisualStyleBackColor = true;
            this.showBackground.CheckedChanged += new System.EventHandler(this.showBackground_CheckedChanged);
            // 
            // backgroundColor
            // 
            this.backgroundColor.Location = new System.Drawing.Point(102, 211);
            this.backgroundColor.Name = "backgroundColor";
            this.backgroundColor.Size = new System.Drawing.Size(204, 22);
            this.backgroundColor.TabIndex = 9;
            this.backgroundColor.Text = "Control";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(36, 216);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(42, 13);
            this.label6.TabIndex = 14;
            this.label6.Text = "Colour:";
            // 
            // labelFont
            // 
            editorButton2.Text = "...";
            this.labelFont.ButtonsRight.Add(editorButton2);
            this.labelFont.Location = new System.Drawing.Point(102, 105);
            this.labelFont.Name = "labelFont";
            this.labelFont.Size = new System.Drawing.Size(204, 22);
            this.labelFont.TabIndex = 5;
            this.labelFont.EditorButtonClick += new Infragistics.Win.UltraWinEditors.EditorButtonEventHandler(this.labelFont_EditorButtonClick);
            // 
            // showBorder
            // 
            this.showBorder.AutoSize = true;
            this.showBorder.Location = new System.Drawing.Point(19, 134);
            this.showBorder.Name = "showBorder";
            this.showBorder.Size = new System.Drawing.Size(87, 17);
            this.showBorder.TabIndex = 6;
            this.showBorder.Text = "Show Border";
            this.showBorder.UseVisualStyleBackColor = true;
            this.showBorder.CheckedChanged += new System.EventHandler(this.showBorder_CheckedChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(36, 162);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(42, 13);
            this.label5.TabIndex = 11;
            this.label5.Text = "Colour:";
            // 
            // borderColor
            // 
            this.borderColor.Location = new System.Drawing.Point(102, 157);
            this.borderColor.Name = "borderColor";
            this.borderColor.Size = new System.Drawing.Size(204, 22);
            this.borderColor.TabIndex = 7;
            this.borderColor.Text = "Control";
            // 
            // showEquation
            // 
            this.showEquation.AutoSize = true;
            this.showEquation.Location = new System.Drawing.Point(234, 26);
            this.showEquation.Name = "showEquation";
            this.showEquation.Size = new System.Drawing.Size(97, 17);
            this.showEquation.TabIndex = 2;
            this.showEquation.Text = "Show Equation";
            this.showEquation.UseVisualStyleBackColor = true;
            // 
            // showRSquared
            // 
            this.showRSquared.AutoSize = true;
            this.showRSquared.Location = new System.Drawing.Point(121, 26);
            this.showRSquared.Name = "showRSquared";
            this.showRSquared.Size = new System.Drawing.Size(105, 17);
            this.showRSquared.TabIndex = 1;
            this.showRSquared.Text = "Show R Squared";
            this.showRSquared.UseVisualStyleBackColor = true;
            // 
            // showGradient
            // 
            this.showGradient.AutoSize = true;
            this.showGradient.Location = new System.Drawing.Point(19, 26);
            this.showGradient.Name = "showGradient";
            this.showGradient.Size = new System.Drawing.Size(96, 17);
            this.showGradient.TabIndex = 0;
            this.showGradient.Text = "Show Gradient";
            this.showGradient.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(36, 110);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(33, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Font:";
            // 
            // showLabel
            // 
            this.showLabel.AutoSize = true;
            this.showLabel.Location = new System.Drawing.Point(19, 55);
            this.showLabel.Name = "showLabel";
            this.showLabel.Size = new System.Drawing.Size(80, 17);
            this.showLabel.TabIndex = 3;
            this.showLabel.Text = "Show Label";
            this.showLabel.UseVisualStyleBackColor = true;
            this.showLabel.CheckedChanged += new System.EventHandler(this.showLabel_CheckedChanged);
            // 
            // lineColor
            // 
            this.lineColor.Location = new System.Drawing.Point(114, 14);
            this.lineColor.Name = "lineColor";
            this.lineColor.Size = new System.Drawing.Size(215, 22);
            this.lineColor.TabIndex = 0;
            this.lineColor.Text = "Control";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 19);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Line Colour:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 73);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(39, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Width:";
            // 
            // lineWidth
            // 
            this.lineWidth.Location = new System.Drawing.Point(114, 69);
            this.lineWidth.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.lineWidth.Name = "lineWidth";
            this.lineWidth.Size = new System.Drawing.Size(45, 21);
            this.lineWidth.TabIndex = 2;
            this.lineWidth.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(12, 46);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(57, 13);
            this.label7.TabIndex = 10;
            this.label7.Text = "Line Style:";
            // 
            // lineStyle
            // 
            this.lineStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.lineStyle.FormattingEnabled = true;
            this.lineStyle.Location = new System.Drawing.Point(114, 42);
            this.lineStyle.Name = "lineStyle";
            this.lineStyle.Size = new System.Drawing.Size(215, 21);
            this.lineStyle.TabIndex = 1;
            // 
            // chkLegend
            // 
            this.chkLegend.AutoSize = true;
            this.chkLegend.Location = new System.Drawing.Point(167, 71);
            this.chkLegend.Name = "chkLegend";
            this.chkLegend.Size = new System.Drawing.Size(103, 17);
            this.chkLegend.TabIndex = 3;
            this.chkLegend.Text = "Show In Legend";
            this.chkLegend.UseVisualStyleBackColor = true;
            // 
            // chkVisible
            // 
            this.chkVisible.AutoSize = true;
            this.chkVisible.Location = new System.Drawing.Point(274, 70);
            this.chkVisible.Name = "chkVisible";
            this.chkVisible.Size = new System.Drawing.Size(55, 17);
            this.chkVisible.TabIndex = 4;
            this.chkVisible.Text = "Visible";
            this.chkVisible.UseVisualStyleBackColor = true;
            // 
            // chkOption
            // 
            this.chkOption.AutoSize = true;
            this.chkOption.Location = new System.Drawing.Point(121, 55);
            this.chkOption.Name = "chkOption";
            this.chkOption.Size = new System.Drawing.Size(117, 17);
            this.chkOption.TabIndex = 15;
            this.chkOption.Text = "Save as Reference";
            this.chkOption.UseVisualStyleBackColor = true;
            // 
            // ChartLineDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(370, 386);
            this.Controls.Add(this.chkVisible);
            this.Controls.Add(this.chkLegend);
            this.Controls.Add(this.lineStyle);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.lineWidth);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lineColor);
            this.Controls.Add(this.groupBox1);
            this.Name = "ChartLineDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Line Properties";
            this.Controls.SetChildIndex(this.groupBox1, 0);
            this.Controls.SetChildIndex(this.btnOK, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.lineColor, 0);
            this.Controls.SetChildIndex(this.label2, 0);
            this.Controls.SetChildIndex(this.label4, 0);
            this.Controls.SetChildIndex(this.lineWidth, 0);
            this.Controls.SetChildIndex(this.label7, 0);
            this.Controls.SetChildIndex(this.lineStyle, 0);
            this.Controls.SetChildIndex(this.chkLegend, 0);
            this.Controls.SetChildIndex(this.chkVisible, 0);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.backgroundColor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.labelFont)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.borderColor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lineColor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lineWidth)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox label;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox showLabel;
        private System.Windows.Forms.CheckBox showEquation;
        private System.Windows.Forms.CheckBox showRSquared;
        private System.Windows.Forms.CheckBox showGradient;
        private System.Windows.Forms.Label label3;
        private Infragistics.Win.UltraWinEditors.UltraColorPicker lineColor;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown lineWidth;
        private System.Windows.Forms.Label label5;
        private Infragistics.Win.UltraWinEditors.UltraColorPicker borderColor;
        private System.Windows.Forms.CheckBox showBorder;
        private Infragistics.Win.UltraWinEditors.UltraTextEditor labelFont;
        private System.Windows.Forms.CheckBox showBackground;
        private Infragistics.Win.UltraWinEditors.UltraColorPicker backgroundColor;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox lineStyle;
        private System.Windows.Forms.FontDialog fontDialog;
        private System.Windows.Forms.CheckBox chkLegend;
        private System.Windows.Forms.CheckBox chkVisible;
        private System.Windows.Forms.CheckBox chkOption;
    }
}