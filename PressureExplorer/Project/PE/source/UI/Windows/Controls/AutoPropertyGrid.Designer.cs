namespace RWeb6.UI.Windows.Controls
{
    partial class AutoPropertyGrid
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
            this.components = new System.ComponentModel.Container();
            this.propertyGrid = new PropertyGridEx.PropertyGridEx();
            this.SuspendLayout();
            // 
            // propertyGrid
            // 
            // 
            // 
            // 
            this.propertyGrid.DocCommentDescription.AutoEllipsis = true;
            this.propertyGrid.DocCommentDescription.Cursor = System.Windows.Forms.Cursors.Default;
            this.propertyGrid.DocCommentDescription.Location = new System.Drawing.Point(3, 18);
            this.propertyGrid.DocCommentDescription.Name = "";
            this.propertyGrid.DocCommentDescription.Size = new System.Drawing.Size(444, 37);
            this.propertyGrid.DocCommentDescription.TabIndex = 1;
            this.propertyGrid.DocCommentImage = null;
            // 
            // 
            // 
            this.propertyGrid.DocCommentTitle.Cursor = System.Windows.Forms.Cursors.Default;
            this.propertyGrid.DocCommentTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.propertyGrid.DocCommentTitle.Location = new System.Drawing.Point(3, 3);
            this.propertyGrid.DocCommentTitle.Name = "";
            this.propertyGrid.DocCommentTitle.Size = new System.Drawing.Size(444, 15);
            this.propertyGrid.DocCommentTitle.TabIndex = 0;
            this.propertyGrid.DocCommentTitle.UseMnemonic = false;
            this.propertyGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.propertyGrid.Location = new System.Drawing.Point(0, 0);
            this.propertyGrid.Name = "propertyGrid";
            this.propertyGrid.Size = new System.Drawing.Size(450, 362);
            this.propertyGrid.TabIndex = 0;
            // 
            // 
            // 
            this.propertyGrid.ToolStrip.AccessibleName = "ToolBar";
            this.propertyGrid.ToolStrip.AccessibleRole = System.Windows.Forms.AccessibleRole.ToolBar;
            this.propertyGrid.ToolStrip.AllowMerge = false;
            this.propertyGrid.ToolStrip.AutoSize = false;
            this.propertyGrid.ToolStrip.CanOverflow = false;
            this.propertyGrid.ToolStrip.Dock = System.Windows.Forms.DockStyle.None;
            this.propertyGrid.ToolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.propertyGrid.ToolStrip.Location = new System.Drawing.Point(0, 1);
            this.propertyGrid.ToolStrip.Name = "";
            this.propertyGrid.ToolStrip.Padding = new System.Windows.Forms.Padding(2, 0, 1, 0);
            this.propertyGrid.ToolStrip.Size = new System.Drawing.Size(450, 25);
            this.propertyGrid.ToolStrip.TabIndex = 1;
            this.propertyGrid.ToolStrip.TabStop = true;
            this.propertyGrid.ToolStrip.Text = "PropertyGridToolBar";
            // 
            // AutoPropertyGrid
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.propertyGrid);
            this.Name = "AutoPropertyGrid";
            this.Size = new System.Drawing.Size(450, 362);
            this.Load += new System.EventHandler(this.AutoPropertyGrid_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private PropertyGridEx.PropertyGridEx propertyGrid;


    }
}
