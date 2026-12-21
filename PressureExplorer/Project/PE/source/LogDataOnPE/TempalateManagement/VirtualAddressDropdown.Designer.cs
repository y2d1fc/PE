using RWeb6.FW.Persistence;
namespace RWeb6.UI.Windows.Templates
{
    partial class VirtualAddressDropdown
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

            SessionManager.GetInstance().CloseSession(SessionKey);

            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VirtualAddressDropdown));
            this.imageComboBox1 = new ImageComboBox.ImageComboBox();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.SuspendLayout();
            // 
            // imageComboBox1
            // 
            this.imageComboBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.imageComboBox1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.imageComboBox1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.imageComboBox1.ImageList = this.imageList1;
            this.imageComboBox1.Indent = 20;
            this.imageComboBox1.ItemHeight = 16;
            this.imageComboBox1.Location = new System.Drawing.Point(0, 0);
            this.imageComboBox1.Name = "imageComboBox1";
            this.imageComboBox1.Size = new System.Drawing.Size(319, 22);
            this.imageComboBox1.TabIndex = 1;
            this.imageComboBox1.SelectedIndexChanged += new System.EventHandler(this.imageComboBox1_SelectedIndexChanged);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "folder.ico");
            // 
            // VirtualAddressDropdown
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.imageComboBox1);
            this.Name = "VirtualAddressDropdown";
            this.Size = new System.Drawing.Size(319, 22);
            this.ResumeLayout(false);

        }

        #endregion

        private ImageComboBox.ImageComboBox imageComboBox1;
        private System.Windows.Forms.ImageList imageList1;

    }
}
