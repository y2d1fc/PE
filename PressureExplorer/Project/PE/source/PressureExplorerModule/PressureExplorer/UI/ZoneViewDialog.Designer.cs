namespace RWeb.PressureExplorer.UI
{
    partial class ZoneViewDialog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ZoneViewDialog));
            this.tvZone = new System.Windows.Forms.TreeView();
            this.imageList = new System.Windows.Forms.ImageList(this.components);
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(226, 289);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(304, 289);
            // 
            // tvZone
            // 
            this.tvZone.ImageIndex = 0;
            this.tvZone.ImageList = this.imageList;
            this.tvZone.Location = new System.Drawing.Point(13, 13);
            this.tvZone.Name = "tvZone";
            this.tvZone.SelectedImageIndex = 0;
            this.tvZone.Size = new System.Drawing.Size(366, 270);
            this.tvZone.TabIndex = 0;
            this.tvZone.AfterCollapse += new System.Windows.Forms.TreeViewEventHandler(this.tvZone_AfterCollapse);
            this.tvZone.AfterExpand += new System.Windows.Forms.TreeViewEventHandler(this.tvZone_AfterExpand);
            // 
            // imageList
            // 
            this.imageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList.ImageStream")));
            this.imageList.TransparentColor = System.Drawing.Color.Lime;
            this.imageList.Images.SetKeyName(0, "");
            this.imageList.Images.SetKeyName(1, "");
            this.imageList.Images.SetKeyName(2, "");
            this.imageList.Images.SetKeyName(3, "");
            this.imageList.Images.SetKeyName(4, "");
            this.imageList.Images.SetKeyName(5, "");
            this.imageList.Images.SetKeyName(6, "");
            this.imageList.Images.SetKeyName(7, "");
            this.imageList.Images.SetKeyName(8, "");
            this.imageList.Images.SetKeyName(9, "");
            // 
            // ZoneViewDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(391, 326);
            this.Controls.Add(this.tvZone);
            this.Name = "ZoneViewDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Zone View";
            this.Controls.SetChildIndex(this.btnOK, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.tvZone, 0);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TreeView tvZone;
        private System.Windows.Forms.ImageList imageList;
    }
}