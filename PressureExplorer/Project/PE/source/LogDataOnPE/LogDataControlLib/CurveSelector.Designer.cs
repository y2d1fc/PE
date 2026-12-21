namespace RWeb6.UI.Windows.LogDataControlLib
{
    partial class CurveSelector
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
            Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn ultraListViewSubItemColumn3 = new Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn("unit");
            Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn ultraListViewSubItemColumn4 = new Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn("description");
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.listViewCurveList = new Infragistics.Win.UltraWinListView.UltraListView();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.listViewCurveList)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(331, 409);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnOk
            // 
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOk.Location = new System.Drawing.Point(98, 409);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 7;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // listViewCurveList
            // 
            this.listViewCurveList.ItemSettings.HotTracking = true;
            this.listViewCurveList.Location = new System.Drawing.Point(11, 18);
            this.listViewCurveList.MainColumn.Key = "log item";
            this.listViewCurveList.MainColumn.Text = "Log Item";
            this.listViewCurveList.MainColumn.Width = 150;
            this.listViewCurveList.Name = "listViewCurveList";
            this.listViewCurveList.Size = new System.Drawing.Size(499, 350);
            ultraListViewSubItemColumn3.Key = "unit";
            ultraListViewSubItemColumn3.Text = "Unit";
            ultraListViewSubItemColumn4.Key = "description";
            ultraListViewSubItemColumn4.Text = "Description";
            ultraListViewSubItemColumn4.Width = 240;
            this.listViewCurveList.SubItemColumns.AddRange(new Infragistics.Win.UltraWinListView.UltraListViewSubItemColumn[] {
            ultraListViewSubItemColumn3,
            ultraListViewSubItemColumn4});
            this.listViewCurveList.TabIndex = 6;
            this.listViewCurveList.Text = "ultraListView1";
            this.listViewCurveList.View = Infragistics.Win.UltraWinListView.UltraListViewStyle.Details;
            this.listViewCurveList.ViewSettingsDetails.FullRowSelect = true;
            this.listViewCurveList.ItemSelectionChanged += new Infragistics.Win.UltraWinListView.ItemSelectionChangedEventHandler(this.listViewCurveList_ItemSelectionChanged);
            // 
            // label1
            // 
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(13, 379);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(495, 17);
            this.label1.TabIndex = 9;
            this.label1.Text = "Please ensure your data is converted to TVD";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // CurveSelector
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 438);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.listViewCurveList);
            this.Name = "CurveSelector";
            this.Text = "Curve Selector";
            ((System.ComponentModel.ISupportInitialize)(this.listViewCurveList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOk;
        private Infragistics.Win.UltraWinListView.UltraListView listViewCurveList;
        private System.Windows.Forms.Label label1;

    }
}