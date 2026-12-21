namespace RWeb6.UI.Windows.Chart
{
    partial class ChartTextDialog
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
            Infragistics.Win.UltraWinEditors.EditorButton editorButton2 = new Infragistics.Win.UltraWinEditors.EditorButton();
            this.txtText = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.fontDialog = new System.Windows.Forms.FontDialog();
            this.borderColor = new Infragistics.Win.UltraWinEditors.UltraColorPicker();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.backgroundColor = new Infragistics.Win.UltraWinEditors.UltraColorPicker();
            this.chkBorderVisible = new System.Windows.Forms.CheckBox();
            this.chkTransparent = new System.Windows.Forms.CheckBox();
            this.ultraTextEditor1 = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
            this.bindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.borderColor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.backgroundColor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ultraTextEditor1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnOK.Location = new System.Drawing.Point(128, 240);
            this.btnOK.TabIndex = 5;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnCancel.Location = new System.Drawing.Point(209, 240);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // txtText
            // 
            this.txtText.Location = new System.Drawing.Point(80, 17);
            this.txtText.MaxLength = 100;
            this.txtText.Multiline = true;
            this.txtText.Name = "txtText";
            this.txtText.Size = new System.Drawing.Size(204, 56);
            this.txtText.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(33, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Text:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(33, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Font:";
            // 
            // fontDialog
            // 
            this.fontDialog.ShowColor = true;
            // 
            // borderColor
            // 
            this.borderColor.AllowEmpty = false;
            this.borderColor.Location = new System.Drawing.Point(80, 142);
            this.borderColor.Name = "borderColor";
            this.borderColor.Size = new System.Drawing.Size(204, 22);
            this.borderColor.TabIndex = 3;
            this.borderColor.Text = "Control";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(32, 145);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(42, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Colour:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(32, 199);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Colour:";
            // 
            // backgroundColor
            // 
            this.backgroundColor.AllowEmpty = false;
            this.backgroundColor.Location = new System.Drawing.Point(80, 196);
            this.backgroundColor.Name = "backgroundColor";
            this.backgroundColor.Size = new System.Drawing.Size(204, 22);
            this.backgroundColor.TabIndex = 4;
            this.backgroundColor.Text = "Control";
            // 
            // chkBorderVisible
            // 
            this.chkBorderVisible.AutoSize = true;
            this.chkBorderVisible.Location = new System.Drawing.Point(18, 119);
            this.chkBorderVisible.Name = "chkBorderVisible";
            this.chkBorderVisible.Size = new System.Drawing.Size(87, 17);
            this.chkBorderVisible.TabIndex = 2;
            this.chkBorderVisible.Text = "Show Border";
            this.chkBorderVisible.UseVisualStyleBackColor = true;
            this.chkBorderVisible.CheckedChanged += new System.EventHandler(this.chkBorderVisible_CheckedChanged);
            // 
            // chkTransparent
            // 
            this.chkTransparent.AutoSize = true;
            this.chkTransparent.Location = new System.Drawing.Point(18, 173);
            this.chkTransparent.Name = "chkTransparent";
            this.chkTransparent.Size = new System.Drawing.Size(111, 17);
            this.chkTransparent.TabIndex = 4;
            this.chkTransparent.Text = "Show Background";
            this.chkTransparent.UseVisualStyleBackColor = true;
            this.chkTransparent.CheckedChanged += new System.EventHandler(this.chkTransparent_CheckedChanged);
            // 
            // ultraTextEditor1
            // 
            editorButton2.Text = "...";
            this.ultraTextEditor1.ButtonsRight.Add(editorButton2);
            this.ultraTextEditor1.Location = new System.Drawing.Point(80, 80);
            this.ultraTextEditor1.Name = "ultraTextEditor1";
            this.ultraTextEditor1.Size = new System.Drawing.Size(204, 22);
            this.ultraTextEditor1.TabIndex = 1;
            this.ultraTextEditor1.EditorButtonClick += new Infragistics.Win.UltraWinEditors.EditorButtonEventHandler(this.ultraTextEditor1_EditorButtonClick);
            // 
            // bindingSource
            // 
            this.bindingSource.DataSource = typeof(RWeb6.UI.Windows.Chart.ChartText);
            // 
            // ChartTextDialog
            // 
            this.AcceptButton = null;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(306, 282);
            this.Controls.Add(this.ultraTextEditor1);
            this.Controls.Add(this.chkTransparent);
            this.Controls.Add(this.chkBorderVisible);
            this.Controls.Add(this.backgroundColor);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.borderColor);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtText);
            this.Name = "ChartTextDialog";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Annotation Properties";
            this.Load += new System.EventHandler(this.ChartTextDialog_Load);
            this.Controls.SetChildIndex(this.btnOK, 0);
            this.Controls.SetChildIndex(this.txtText, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.label1, 0);
            this.Controls.SetChildIndex(this.label2, 0);
            this.Controls.SetChildIndex(this.borderColor, 0);
            this.Controls.SetChildIndex(this.label3, 0);
            this.Controls.SetChildIndex(this.label4, 0);
            this.Controls.SetChildIndex(this.backgroundColor, 0);
            this.Controls.SetChildIndex(this.chkBorderVisible, 0);
            this.Controls.SetChildIndex(this.chkTransparent, 0);
            this.Controls.SetChildIndex(this.ultraTextEditor1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.borderColor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.backgroundColor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ultraTextEditor1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtText;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.FontDialog fontDialog;
        private Infragistics.Win.UltraWinEditors.UltraColorPicker borderColor;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private Infragistics.Win.UltraWinEditors.UltraColorPicker backgroundColor;
        private System.Windows.Forms.CheckBox chkBorderVisible;
        private System.Windows.Forms.CheckBox chkTransparent;
        private System.Windows.Forms.BindingSource bindingSource;
        private Infragistics.Win.UltraWinEditors.UltraTextEditor ultraTextEditor1;
    }
}