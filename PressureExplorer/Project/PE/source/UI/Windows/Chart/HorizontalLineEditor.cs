using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using System.Drawing;
using Steema.TeeChart.Drawing;
using RWeb6.UI.Windows.Base;

namespace RWeb6.UI.Windows.Chart
{
    public class HorizontalLineEditor : FormDialogOKCancel
    {
        #region windows form designer generated

        private Infragistics.Win.Misc.UltraLabel ultraLabel1;
        private Infragistics.Win.Misc.UltraLabel ultraLabel2;
        private Infragistics.Win.Misc.UltraLabel ultraLabel3;
        private Infragistics.Win.Misc.UltraLabel ultraLabel4;
        private Infragistics.Win.Misc.UltraLabel ultraLabel5;
        private Infragistics.Win.UltraWinEditors.UltraTextEditor txtLabel;
        private System.Windows.Forms.NumericUpDown npdSize;
        private Infragistics.Win.UltraWinEditors.UltraTextEditor txtDepth;
        private RWeb6.UI.Windows.Controls.ComboEditor cbeStyle;
        private Infragistics.Win.Misc.UltraGroupBox ultraGroupBox1;
        private Infragistics.Win.Misc.UltraLabel ultraLabel8;
        private Infragistics.Win.Misc.UltraLabel ultraLabel7;
        private Infragistics.Win.Misc.UltraLabel ultraLabel6;
        private Infragistics.Win.UltraWinEditors.UltraColorPicker cpkBackground;
        private Infragistics.Win.UltraWinEditors.UltraColorPicker cpkBorder;
        private FontDialog fontDialog1;
        private Infragistics.Win.UltraWinEditors.UltraTextEditor txtFont;
        private RadioButton rbnRight;
        private RadioButton rbnCenter;
        private RadioButton rbnLeft;
        private GroupBox gboLabelAlignment;
        private Label label1;
        private CheckBox chkShowLabel;
        private Infragistics.Win.UltraWinEditors.UltraColorPicker cpkColor;

        private void InitializeComponent()
        {
            Infragistics.Win.Appearance appearance1 = new Infragistics.Win.Appearance();
            Infragistics.Win.UltraWinEditors.EditorButton editorButton1 = new Infragistics.Win.UltraWinEditors.EditorButton();
            this.ultraLabel1 = new Infragistics.Win.Misc.UltraLabel();
            this.ultraLabel2 = new Infragistics.Win.Misc.UltraLabel();
            this.ultraLabel3 = new Infragistics.Win.Misc.UltraLabel();
            this.ultraLabel4 = new Infragistics.Win.Misc.UltraLabel();
            this.ultraLabel5 = new Infragistics.Win.Misc.UltraLabel();
            this.cpkColor = new Infragistics.Win.UltraWinEditors.UltraColorPicker();
            this.txtLabel = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.npdSize = new System.Windows.Forms.NumericUpDown();
            this.txtDepth = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.cbeStyle = new RWeb6.UI.Windows.Controls.ComboEditor();
            this.ultraGroupBox1 = new Infragistics.Win.Misc.UltraGroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.chkShowLabel = new System.Windows.Forms.CheckBox();
            this.gboLabelAlignment = new System.Windows.Forms.GroupBox();
            this.rbnLeft = new System.Windows.Forms.RadioButton();
            this.rbnRight = new System.Windows.Forms.RadioButton();
            this.rbnCenter = new System.Windows.Forms.RadioButton();
            this.txtFont = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.cpkBackground = new Infragistics.Win.UltraWinEditors.UltraColorPicker();
            this.cpkBorder = new Infragistics.Win.UltraWinEditors.UltraColorPicker();
            this.ultraLabel8 = new Infragistics.Win.Misc.UltraLabel();
            this.ultraLabel7 = new Infragistics.Win.Misc.UltraLabel();
            this.ultraLabel6 = new Infragistics.Win.Misc.UltraLabel();
            this.fontDialog1 = new System.Windows.Forms.FontDialog();
            ((System.ComponentModel.ISupportInitialize)(this.cpkColor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLabel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.npdSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDepth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbeStyle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ultraGroupBox1)).BeginInit();
            this.ultraGroupBox1.SuspendLayout();
            this.gboLabelAlignment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtFont)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cpkBackground)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cpkBorder)).BeginInit();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(344, 207);
            this.btnOK.TabIndex = 6;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(426, 207);
            this.btnCancel.TabIndex = 7;
            // 
            // ultraLabel1
            // 
            this.ultraLabel1.AutoSize = true;
            this.ultraLabel1.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.ultraLabel1.Location = new System.Drawing.Point(12, 25);
            this.ultraLabel1.Name = "ultraLabel1";
            this.ultraLabel1.Size = new System.Drawing.Size(38, 15);
            this.ultraLabel1.TabIndex = 8;
            this.ultraLabel1.Text = "Label :";
            // 
            // ultraLabel2
            // 
            this.ultraLabel2.AutoSize = true;
            this.ultraLabel2.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.ultraLabel2.Location = new System.Drawing.Point(12, 54);
            this.ultraLabel2.Name = "ultraLabel2";
            this.ultraLabel2.Size = new System.Drawing.Size(37, 15);
            this.ultraLabel2.TabIndex = 9;
            this.ultraLabel2.Text = "Color :";
            // 
            // ultraLabel3
            // 
            this.ultraLabel3.AutoSize = true;
            this.ultraLabel3.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.ultraLabel3.Location = new System.Drawing.Point(12, 82);
            this.ultraLabel3.Name = "ultraLabel3";
            this.ultraLabel3.Size = new System.Drawing.Size(32, 15);
            this.ultraLabel3.TabIndex = 10;
            this.ultraLabel3.Text = "Size :";
            // 
            // ultraLabel4
            // 
            this.ultraLabel4.AutoSize = true;
            this.ultraLabel4.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.ultraLabel4.Location = new System.Drawing.Point(12, 111);
            this.ultraLabel4.Name = "ultraLabel4";
            this.ultraLabel4.Size = new System.Drawing.Size(36, 15);
            this.ultraLabel4.TabIndex = 11;
            this.ultraLabel4.Text = "Style :";
            // 
            // ultraLabel5
            // 
            this.ultraLabel5.AutoSize = true;
            this.ultraLabel5.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.ultraLabel5.Location = new System.Drawing.Point(12, 140);
            this.ultraLabel5.Name = "ultraLabel5";
            this.ultraLabel5.Size = new System.Drawing.Size(42, 15);
            this.ultraLabel5.TabIndex = 12;
            this.ultraLabel5.Text = "Depth :";
            // 
            // cpkColor
            // 
            this.cpkColor.Location = new System.Drawing.Point(67, 50);
            this.cpkColor.Name = "cpkColor";
            this.cpkColor.Size = new System.Drawing.Size(144, 22);
            this.cpkColor.TabIndex = 1;
            this.cpkColor.Text = "Control";
            // 
            // txtLabel
            // 
            this.txtLabel.Location = new System.Drawing.Point(67, 21);
            this.txtLabel.MaxLength = 50;
            this.txtLabel.Name = "txtLabel";
            this.txtLabel.Size = new System.Drawing.Size(144, 22);
            this.txtLabel.TabIndex = 0;
            // 
            // npdSize
            // 
            this.npdSize.Location = new System.Drawing.Point(67, 79);
            this.npdSize.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.npdSize.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.npdSize.Name = "npdSize";
            this.npdSize.Size = new System.Drawing.Size(144, 21);
            this.npdSize.TabIndex = 2;
            this.npdSize.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // txtDepth
            // 
            this.txtDepth.Location = new System.Drawing.Point(67, 136);
            this.txtDepth.Name = "txtDepth";
            this.txtDepth.Size = new System.Drawing.Size(144, 22);
            this.txtDepth.TabIndex = 4;
            // 
            // cbeStyle
            // 
            this.cbeStyle.Location = new System.Drawing.Point(67, 107);
            this.cbeStyle.Name = "cbeStyle";
            this.cbeStyle.Size = new System.Drawing.Size(144, 22);
            this.cbeStyle.TabIndex = 3;
            // 
            // ultraGroupBox1
            // 
            this.ultraGroupBox1.Controls.Add(this.label1);
            this.ultraGroupBox1.Controls.Add(this.chkShowLabel);
            this.ultraGroupBox1.Controls.Add(this.gboLabelAlignment);
            this.ultraGroupBox1.Controls.Add(this.txtFont);
            this.ultraGroupBox1.Controls.Add(this.cpkBackground);
            this.ultraGroupBox1.Controls.Add(this.cpkBorder);
            this.ultraGroupBox1.Controls.Add(this.ultraLabel8);
            this.ultraGroupBox1.Controls.Add(this.ultraLabel7);
            this.ultraGroupBox1.Controls.Add(this.ultraLabel6);
            this.ultraGroupBox1.Location = new System.Drawing.Point(235, 12);
            this.ultraGroupBox1.Name = "ultraGroupBox1";
            this.ultraGroupBox1.Size = new System.Drawing.Size(268, 185);
            this.ultraGroupBox1.TabIndex = 5;
            this.ultraGroupBox1.Text = "Label Properties";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Show Label :";
            // 
            // chkShowLabel
            // 
            this.chkShowLabel.AutoSize = true;
            this.chkShowLabel.Location = new System.Drawing.Point(105, 21);
            this.chkShowLabel.Name = "chkShowLabel";
            this.chkShowLabel.Size = new System.Drawing.Size(15, 14);
            this.chkShowLabel.TabIndex = 0;
            this.chkShowLabel.UseVisualStyleBackColor = true;
            // 
            // gboLabelAlignment
            // 
            this.gboLabelAlignment.Controls.Add(this.rbnLeft);
            this.gboLabelAlignment.Controls.Add(this.rbnRight);
            this.gboLabelAlignment.Controls.Add(this.rbnCenter);
            this.gboLabelAlignment.Location = new System.Drawing.Point(18, 128);
            this.gboLabelAlignment.Name = "gboLabelAlignment";
            this.gboLabelAlignment.Size = new System.Drawing.Size(231, 41);
            this.gboLabelAlignment.TabIndex = 4;
            this.gboLabelAlignment.TabStop = false;
            this.gboLabelAlignment.Text = "Alignment";
            // 
            // rbnLeft
            // 
            this.rbnLeft.AutoSize = true;
            this.rbnLeft.Location = new System.Drawing.Point(21, 18);
            this.rbnLeft.Name = "rbnLeft";
            this.rbnLeft.Size = new System.Drawing.Size(44, 17);
            this.rbnLeft.TabIndex = 0;
            this.rbnLeft.TabStop = true;
            this.rbnLeft.Text = "Left";
            this.rbnLeft.UseVisualStyleBackColor = true;
            // 
            // rbnRight
            // 
            this.rbnRight.AutoSize = true;
            this.rbnRight.Location = new System.Drawing.Point(161, 18);
            this.rbnRight.Name = "rbnRight";
            this.rbnRight.Size = new System.Drawing.Size(50, 17);
            this.rbnRight.TabIndex = 2;
            this.rbnRight.TabStop = true;
            this.rbnRight.Text = "Right";
            this.rbnRight.UseVisualStyleBackColor = true;
            // 
            // rbnCenter
            // 
            this.rbnCenter.AutoSize = true;
            this.rbnCenter.Location = new System.Drawing.Point(84, 18);
            this.rbnCenter.Name = "rbnCenter";
            this.rbnCenter.Size = new System.Drawing.Size(58, 17);
            this.rbnCenter.TabIndex = 1;
            this.rbnCenter.TabStop = true;
            this.rbnCenter.Text = "Center";
            this.rbnCenter.UseVisualStyleBackColor = true;
            // 
            // txtFont
            // 
            appearance1.BackColor = System.Drawing.Color.White;
            this.txtFont.Appearance = appearance1;
            this.txtFont.BackColor = System.Drawing.Color.White;
            this.txtFont.ButtonsRight.Add(editorButton1);
            this.txtFont.Location = new System.Drawing.Point(105, 97);
            this.txtFont.Name = "txtFont";
            this.txtFont.ReadOnly = true;
            this.txtFont.Size = new System.Drawing.Size(144, 22);
            this.txtFont.TabIndex = 3;
            this.txtFont.EditorButtonClick += new Infragistics.Win.UltraWinEditors.EditorButtonEventHandler(this.ultraTextEditor1_EditorButtonClick);
            // 
            // cpkBackground
            // 
            this.cpkBackground.Location = new System.Drawing.Point(105, 69);
            this.cpkBackground.Name = "cpkBackground";
            this.cpkBackground.Size = new System.Drawing.Size(144, 22);
            this.cpkBackground.TabIndex = 2;
            this.cpkBackground.Text = "Control";
            // 
            // cpkBorder
            // 
            this.cpkBorder.Location = new System.Drawing.Point(105, 41);
            this.cpkBorder.Name = "cpkBorder";
            this.cpkBorder.Size = new System.Drawing.Size(144, 22);
            this.cpkBorder.TabIndex = 1;
            this.cpkBorder.Text = "Control";
            // 
            // ultraLabel8
            // 
            this.ultraLabel8.AutoSize = true;
            this.ultraLabel8.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.ultraLabel8.Location = new System.Drawing.Point(18, 101);
            this.ultraLabel8.Name = "ultraLabel8";
            this.ultraLabel8.Size = new System.Drawing.Size(34, 15);
            this.ultraLabel8.TabIndex = 8;
            this.ultraLabel8.Text = "Font :";
            // 
            // ultraLabel7
            // 
            this.ultraLabel7.AutoSize = true;
            this.ultraLabel7.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.ultraLabel7.Location = new System.Drawing.Point(18, 73);
            this.ultraLabel7.Name = "ultraLabel7";
            this.ultraLabel7.Size = new System.Drawing.Size(71, 15);
            this.ultraLabel7.TabIndex = 7;
            this.ultraLabel7.Text = "Background :";
            // 
            // ultraLabel6
            // 
            this.ultraLabel6.AutoSize = true;
            this.ultraLabel6.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.ultraLabel6.Location = new System.Drawing.Point(18, 45);
            this.ultraLabel6.Name = "ultraLabel6";
            this.ultraLabel6.Size = new System.Drawing.Size(45, 15);
            this.ultraLabel6.TabIndex = 6;
            this.ultraLabel6.Text = "Border :";
            // 
            // fontDialog1
            // 
            this.fontDialog1.ShowColor = true;
            // 
            // HorizontalLineEditor
            // 
            this.ClientSize = new System.Drawing.Size(509, 239);
            this.Controls.Add(this.ultraGroupBox1);
            this.Controls.Add(this.cbeStyle);
            this.Controls.Add(this.txtDepth);
            this.Controls.Add(this.ultraLabel1);
            this.Controls.Add(this.ultraLabel3);
            this.Controls.Add(this.npdSize);
            this.Controls.Add(this.ultraLabel5);
            this.Controls.Add(this.ultraLabel4);
            this.Controls.Add(this.cpkColor);
            this.Controls.Add(this.ultraLabel2);
            this.Controls.Add(this.txtLabel);
            this.Name = "HorizontalLineEditor";
            this.Text = "Horizontal Line Properties";
            this.Controls.SetChildIndex(this.txtLabel, 0);
            this.Controls.SetChildIndex(this.ultraLabel2, 0);
            this.Controls.SetChildIndex(this.cpkColor, 0);
            this.Controls.SetChildIndex(this.ultraLabel4, 0);
            this.Controls.SetChildIndex(this.ultraLabel5, 0);
            this.Controls.SetChildIndex(this.npdSize, 0);
            this.Controls.SetChildIndex(this.ultraLabel3, 0);
            this.Controls.SetChildIndex(this.ultraLabel1, 0);
            this.Controls.SetChildIndex(this.txtDepth, 0);
            this.Controls.SetChildIndex(this.cbeStyle, 0);
            this.Controls.SetChildIndex(this.ultraGroupBox1, 0);
            this.Controls.SetChildIndex(this.btnOK, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            ((System.ComponentModel.ISupportInitialize)(this.cpkColor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLabel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.npdSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDepth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbeStyle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ultraGroupBox1)).EndInit();
            this.ultraGroupBox1.ResumeLayout(false);
            this.ultraGroupBox1.PerformLayout();
            this.gboLabelAlignment.ResumeLayout(false);
            this.gboLabelAlignment.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtFont)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cpkBackground)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cpkBorder)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }


        #endregion

        protected HorizontalLineEditor()
        {
            InitializeComponent();
        }

        private ChartHorizontalLine horizontalLine;
        private Font font;
        private Color fontColor;

        private void initilize(ChartHorizontalLine hl)
        {
            horizontalLine = hl;

            cbeStyle.Items.Clear();
            DashStyle[] styles = (DashStyle[])Enum.GetValues(typeof(DashStyle));
            
            foreach (DashStyle style in styles)
                cbeStyle.Items.Add(style, style.ToString());

            cbeStyle.Value = hl.Style;
            cbeStyle.Text = hl.Style.ToString();

            txtLabel.Text = hl.Label;
            cpkColor.Color = hl.Color;
            npdSize.Value = hl.Width;
            txtDepth.Text = hl.Depth.ToString();
            cpkBackground.Color = hl.LabelBackgroundColor;
            cpkBorder.Color = hl.LabelBorderColor;
            txtFont.Font = ChartFontToFont(hl);
            txtFont.Text = txtFont.Font.Name;
            txtFont.Appearance.ForeColor = hl.FontColor;
            fontColor = hl.FontColor;
            font = ChartFontToFont(hl);

            // radio buttons
            if (hl.LabelHorizontalAlign == ChartHorizontalLine.HAlign.Left)
                rbnLeft.Checked = true;
            else if (hl.LabelHorizontalAlign == ChartHorizontalLine.HAlign.Center)
                rbnCenter.Checked = true;
            else if(hl.LabelHorizontalAlign == ChartHorizontalLine.HAlign.Right)
                rbnRight.Checked = true;

            chkShowLabel.Checked = hl.ShowLabel;
        }

        /// <summary>
        ///  ChartFont to System.drawing.font
        /// </summary>
        /// <param name="chartFont"></param>
        /// <returns></returns>
        private static Font ChartFontToFont(ChartHorizontalLine hl)
        {
            System.Drawing.Font font = null;

            if (!string.IsNullOrEmpty(hl.FontName))
            {
                FontStyle style = FontStyle.Regular;
                if (hl.FontStrikeThrough )
                    style |= FontStyle.Strikeout;
                if (hl.FontItalic )
                    style |= FontStyle.Italic;
                if (hl.FontBold)
                    style |= FontStyle.Bold;

                font = new System.Drawing.Font(hl.FontName,
                      hl.FontSize, style);
            }

            return font;
        }

        private static void FontToChartFont(ChartHorizontalLine hl, Font font)
        {
            hl.FontName = font.Name;
            hl.FontSize = font.Size;
            hl.FontItalic = font.Italic;
            hl.FontStrikeThrough = font.Strikeout;
            hl.FontBold = font.Bold;
        }

        protected virtual void SaveEdit()
        {
            horizontalLine.Style = (DashStyle)cbeStyle.Value;
            horizontalLine.Label = txtLabel.Text;
            horizontalLine.Color = cpkColor.Color;
            horizontalLine.Width = (int)npdSize.Value;
            horizontalLine.Depth = double.Parse(txtDepth.Text);

            horizontalLine.LabelBorderColor = cpkBorder.Color;
            horizontalLine.LabelBackgroundColor = cpkBackground.Color;

            if (font != null)
            {
                horizontalLine.FontColor = fontColor;
                FontToChartFont(horizontalLine, font);
            }


            if (rbnLeft.Checked)
                horizontalLine.LabelHorizontalAlign = ChartHorizontalLine.HAlign.Left;
            else if (rbnCenter.Checked)
                horizontalLine.LabelHorizontalAlign = ChartHorizontalLine.HAlign.Center;
            else if (rbnRight.Checked)
                horizontalLine.LabelHorizontalAlign = ChartHorizontalLine.HAlign.Right;

            horizontalLine.ShowLabel = chkShowLabel.Checked;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            SaveEdit();
        }


        private static HorizontalLineEditor editor;
        public static DialogResult ShowDialog(ChartHorizontalLine hl)
        {
            if (editor == null)
                editor = new HorizontalLineEditor();

            editor.initilize(hl);
            return editor.ShowDialog();
        }

        private void ultraTextEditor1_EditorButtonClick(object sender, Infragistics.Win.UltraWinEditors.EditorButtonEventArgs e)
        {
            fontDialog1.ShowDialog();
            font = fontDialog1.Font;
            txtFont.Font = font;
            txtFont.Text = txtFont.Font.Name;
            txtFont.Appearance.ForeColor = fontDialog1.Color;
            fontColor = fontDialog1.Color;
        }
    }
}
