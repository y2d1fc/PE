namespace RWeb6.UI.Windows.FormationPressure
{
    partial class LabelEditor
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Infragistics.Win.UltraWinEditors.EditorButton editorButton1 = new Infragistics.Win.UltraWinEditors.EditorButton();
            this.gboAlign = new System.Windows.Forms.GroupBox();
            this.nudOffsetY = new System.Windows.Forms.NumericUpDown();
            this.nudOffsetX = new System.Windows.Forms.NumericUpDown();
            this.lblOffsetY = new System.Windows.Forms.Label();
            this.lblOffsetX = new System.Windows.Forms.Label();
            this.lblVtAlign = new System.Windows.Forms.Label();
            this.cboVtAlign = new System.Windows.Forms.ComboBox();
            this.lblHzAlign = new System.Windows.Forms.Label();
            this.cboHzAlign = new System.Windows.Forms.ComboBox();
            this.borderColor = new Infragistics.Win.UltraWinEditors.UltraColorPicker();
            this.lblBrdColour = new System.Windows.Forms.Label();
            this.font = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.lblFont = new System.Windows.Forms.Label();
            this.backGroundColor = new Infragistics.Win.UltraWinEditors.UltraColorPicker();
            this.lblBgColour = new System.Windows.Forms.Label();
            this.chkShow = new System.Windows.Forms.CheckBox();
            this.gboAlign.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudOffsetY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudOffsetX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.borderColor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.font)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.backGroundColor)).BeginInit();
            this.SuspendLayout();
            // 
            // gboAlign
            // 
            this.gboAlign.Controls.Add(this.nudOffsetY);
            this.gboAlign.Controls.Add(this.nudOffsetX);
            this.gboAlign.Controls.Add(this.lblOffsetY);
            this.gboAlign.Controls.Add(this.lblOffsetX);
            this.gboAlign.Controls.Add(this.lblVtAlign);
            this.gboAlign.Controls.Add(this.cboVtAlign);
            this.gboAlign.Controls.Add(this.lblHzAlign);
            this.gboAlign.Controls.Add(this.cboHzAlign);
            this.gboAlign.Location = new System.Drawing.Point(271, 2);
            this.gboAlign.Name = "gboAlign";
            this.gboAlign.Size = new System.Drawing.Size(247, 128);
            this.gboAlign.TabIndex = 83;
            this.gboAlign.TabStop = false;
            this.gboAlign.Text = "Alignment";
            // 
            // nudOffsetY
            // 
            this.nudOffsetY.Location = new System.Drawing.Point(115, 97);
            this.nudOffsetY.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudOffsetY.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.nudOffsetY.Name = "nudOffsetY";
            this.nudOffsetY.Size = new System.Drawing.Size(52, 20);
            this.nudOffsetY.TabIndex = 3;
            // 
            // nudOffsetX
            // 
            this.nudOffsetX.Location = new System.Drawing.Point(115, 69);
            this.nudOffsetX.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudOffsetX.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.nudOffsetX.Name = "nudOffsetX";
            this.nudOffsetX.Size = new System.Drawing.Size(52, 20);
            this.nudOffsetX.TabIndex = 2;
            // 
            // lblOffsetY
            // 
            this.lblOffsetY.AutoSize = true;
            this.lblOffsetY.Location = new System.Drawing.Point(5, 101);
            this.lblOffsetY.Name = "lblOffsetY";
            this.lblOffsetY.Size = new System.Drawing.Size(76, 13);
            this.lblOffsetY.TabIndex = 70;
            this.lblOffsetY.Text = "Vertical Offset:";
            // 
            // lblOffsetX
            // 
            this.lblOffsetX.AutoSize = true;
            this.lblOffsetX.Location = new System.Drawing.Point(5, 73);
            this.lblOffsetX.Name = "lblOffsetX";
            this.lblOffsetX.Size = new System.Drawing.Size(88, 13);
            this.lblOffsetX.TabIndex = 69;
            this.lblOffsetX.Text = "Horizontal Offset:";
            // 
            // lblVtAlign
            // 
            this.lblVtAlign.AutoSize = true;
            this.lblVtAlign.Location = new System.Drawing.Point(5, 48);
            this.lblVtAlign.Name = "lblVtAlign";
            this.lblVtAlign.Size = new System.Drawing.Size(94, 13);
            this.lblVtAlign.TabIndex = 67;
            this.lblVtAlign.Text = "Vertical Alignment:";
            // 
            // cboVtAlign
            // 
            this.cboVtAlign.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboVtAlign.FormattingEnabled = true;
            this.cboVtAlign.Location = new System.Drawing.Point(115, 44);
            this.cboVtAlign.Name = "cboVtAlign";
            this.cboVtAlign.Size = new System.Drawing.Size(124, 21);
            this.cboVtAlign.TabIndex = 1;
            this.cboVtAlign.SelectedIndexChanged += new System.EventHandler(this.cboVtAlign_SelectedIndexChanged);
            // 
            // lblHzAlign
            // 
            this.lblHzAlign.AutoSize = true;
            this.lblHzAlign.Location = new System.Drawing.Point(5, 20);
            this.lblHzAlign.Name = "lblHzAlign";
            this.lblHzAlign.Size = new System.Drawing.Size(106, 13);
            this.lblHzAlign.TabIndex = 65;
            this.lblHzAlign.Text = "Horizontal Alignment:";
            // 
            // cboHzAlign
            // 
            this.cboHzAlign.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHzAlign.FormattingEnabled = true;
            this.cboHzAlign.Location = new System.Drawing.Point(115, 16);
            this.cboHzAlign.Name = "cboHzAlign";
            this.cboHzAlign.Size = new System.Drawing.Size(124, 21);
            this.cboHzAlign.TabIndex = 0;
            this.cboHzAlign.SelectedIndexChanged += new System.EventHandler(this.cboHzAlign_SelectedIndexChanged);
            // 
            // borderColor
            // 
            this.borderColor.Location = new System.Drawing.Point(108, 84);
            this.borderColor.Name = "borderColor";
            this.borderColor.Size = new System.Drawing.Size(152, 21);
            this.borderColor.TabIndex = 3;
            this.borderColor.Text = "Control";
            // 
            // lblBrdColour
            // 
            this.lblBrdColour.AutoSize = true;
            this.lblBrdColour.Location = new System.Drawing.Point(1, 89);
            this.lblBrdColour.Name = "lblBrdColour";
            this.lblBrdColour.Size = new System.Drawing.Size(74, 13);
            this.lblBrdColour.TabIndex = 81;
            this.lblBrdColour.Text = "Border Colour:";
            // 
            // font
            // 
            editorButton1.Text = "...";
            this.font.ButtonsRight.Add(editorButton1);
            this.font.Location = new System.Drawing.Point(108, 28);
            this.font.Name = "font";
            this.font.Size = new System.Drawing.Size(152, 21);
            this.font.TabIndex = 1;
            // 
            // lblFont
            // 
            this.lblFont.AutoSize = true;
            this.lblFont.Location = new System.Drawing.Point(1, 33);
            this.lblFont.Name = "lblFont";
            this.lblFont.Size = new System.Drawing.Size(31, 13);
            this.lblFont.TabIndex = 79;
            this.lblFont.Text = "Font:";
            // 
            // backGroundColor
            // 
            this.backGroundColor.Location = new System.Drawing.Point(108, 56);
            this.backGroundColor.Name = "backGroundColor";
            this.backGroundColor.Size = new System.Drawing.Size(152, 21);
            this.backGroundColor.TabIndex = 2;
            this.backGroundColor.Text = "Control";
            // 
            // lblBgColour
            // 
            this.lblBgColour.AutoSize = true;
            this.lblBgColour.Location = new System.Drawing.Point(1, 61);
            this.lblBgColour.Name = "lblBgColour";
            this.lblBgColour.Size = new System.Drawing.Size(101, 13);
            this.lblBgColour.TabIndex = 77;
            this.lblBgColour.Text = "Background Colour:";
            // 
            // chkShow
            // 
            this.chkShow.AutoSize = true;
            this.chkShow.Location = new System.Drawing.Point(5, 3);
            this.chkShow.Name = "chkShow";
            this.chkShow.Size = new System.Drawing.Size(89, 17);
            this.chkShow.TabIndex = 0;
            this.chkShow.Text = "Show Control";
            this.chkShow.UseVisualStyleBackColor = true;
            // 
            // LabelEditor
            // 
            this.Controls.Add(this.gboAlign);
            this.Controls.Add(this.borderColor);
            this.Controls.Add(this.lblBrdColour);
            this.Controls.Add(this.font);
            this.Controls.Add(this.lblFont);
            this.Controls.Add(this.backGroundColor);
            this.Controls.Add(this.lblBgColour);
            this.Controls.Add(this.chkShow);
            this.Name = "LabelEditor";
            this.Size = new System.Drawing.Size(519, 132);
            this.gboAlign.ResumeLayout(false);
            this.gboAlign.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudOffsetY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudOffsetX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.borderColor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.font)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.backGroundColor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gboAlign;
        private System.Windows.Forms.Label lblOffsetY;
        private System.Windows.Forms.Label lblOffsetX;
        private System.Windows.Forms.Label lblVtAlign;
        private System.Windows.Forms.Label lblHzAlign;
        private System.Windows.Forms.Label lblBrdColour;
        private System.Windows.Forms.Label lblFont;
        private System.Windows.Forms.Label lblBgColour;
        internal System.Windows.Forms.NumericUpDown nudOffsetX;
        internal System.Windows.Forms.ComboBox cboVtAlign;
        internal System.Windows.Forms.ComboBox cboHzAlign;
        internal System.Windows.Forms.NumericUpDown nudOffsetY;
        internal Infragistics.Win.UltraWinEditors.UltraColorPicker borderColor;
        internal Infragistics.Win.UltraWinEditors.UltraTextEditor font;
        internal Infragistics.Win.UltraWinEditors.UltraColorPicker backGroundColor;
        internal System.Windows.Forms.CheckBox chkShow;
    }
}
