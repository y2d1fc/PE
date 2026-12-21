using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using RWeb6.BO.WellData;

namespace RWeb6.UI.Windows.WellData
{
	/// <summary>
	/// Summary description for ProjectForm.
	/// </summary>
	public class ProjectForm : System.Windows.Forms.Form
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.Container components = null;
		private System.Windows.Forms.TextBox txtProjectName;
		private System.Windows.Forms.Label label1;
		private Project project;

		public ProjectForm()
		{
			//
			// Required for Windows Form Designer support
			//
			InitializeComponent();

			//
			// TODO: Add any constructor code after InitializeComponent call
			//
		}

		public ProjectForm(Project project)
		{
			InitializeComponent();
			this.project = project;
			displayData();
		}

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if(components != null)
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
		}

		private void displayData()
		{
			txtProjectName.Text = project.ProjectName;
		}

		#region Windows Form Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.txtProjectName = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// txtProjectName
			// 
			this.txtProjectName.Location = new System.Drawing.Point(198, 44);
			this.txtProjectName.Name = "txtProjectName";
			this.txtProjectName.Size = new System.Drawing.Size(190, 21);
			this.txtProjectName.TabIndex = 0;
			this.txtProjectName.Text = "";
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(34, 46);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(110, 16);
			this.label1.TabIndex = 1;
			this.label1.Text = "Project Name:";
			// 
			// ProjectForm
			// 
			this.AutoScaleBaseSize = new System.Drawing.Size(5, 14);
			this.ClientSize = new System.Drawing.Size(598, 308);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.txtProjectName);
			this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((System.Byte)(0)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "ProjectForm";
			this.Text = "ProjectForm";
			this.ResumeLayout(false);

		}
		#endregion
	}
}
