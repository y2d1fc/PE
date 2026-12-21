using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using RWeb6.BO.WellData;

namespace RWeb6.UI.Windows.WellData
{
	/// <summary>
	/// Summary description for WellForm.
	/// </summary>
	public class WellForm : System.Windows.Forms.Form, IEditForm
	{
		private System.ComponentModel.Container components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private Infragistics.Win.UltraWinEditors.UltraTextEditor txtWell;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.Label label8;
		private Infragistics.Win.UltraWinEditors.UltraTextEditor txtHole;
		private Infragistics.Win.UltraWinEditors.UltraTextEditor txtField;
		private Infragistics.Win.UltraWinEditors.UltraTextEditor txtLocation;
		private Infragistics.Win.UltraWinEditors.UltraTextEditor txtUWI;
		private Infragistics.Win.UltraWinEditors.UltraTextEditor txtAPI;
		private Infragistics.Win.UltraWinEditors.UltraTextEditor txtPermit;
		private Well well;
		private System.Windows.Forms.ComboBox cboProject;
		private static IList allProjects;

		public WellForm()
		{
			//
			// Required for Windows Form Designer support
			//
			InitializeComponent();
			well = new Well();			
		}

		public WellForm(RWeb6.BO.WellData.Well well)
		{
			InitializeComponent();
			this.well = well;			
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
	
		private void WellForm_Load(object sender, System.EventArgs e)
		{			
			populateLookUp();
			bindData();
		}

		private void bindData()
		{
			FormUtility.AddBinding(cboProject, "SelectedItem", well, "Project");
			FormUtility.AddBinding(txtWell, "Text", well, "WellName");
			FormUtility.AddBinding(txtField, "Text", well, "Field");
			FormUtility.AddBinding(txtLocation, "Text", well, "Location");
			FormUtility.AddBinding(txtUWI, "Text", well, "Uwi");
			FormUtility.AddBinding(txtAPI, "Text", well, "Api");
			FormUtility.AddBinding(txtPermit, "Text", well, "Permit");		
		}

		private void populateLookUp()
		{
			if(allProjects == null)
			{
				WellDataFacade wf = new WellDataFacade();
				allProjects = wf.GetAllProjects();
			}
			cboProject.DataSource = allProjects;
			cboProject.DisplayMember = "ProjectName";			
		}

		#region Windows Form Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.txtWell = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
			this.txtHole = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
			this.label3 = new System.Windows.Forms.Label();
			this.txtField = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
			this.label4 = new System.Windows.Forms.Label();
			this.txtLocation = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
			this.label5 = new System.Windows.Forms.Label();
			this.txtUWI = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
			this.label6 = new System.Windows.Forms.Label();
			this.txtAPI = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
			this.label7 = new System.Windows.Forms.Label();
			this.txtPermit = new Infragistics.Win.UltraWinEditors.UltraTextEditor();
			this.label8 = new System.Windows.Forms.Label();
			this.cboProject = new System.Windows.Forms.ComboBox();
			((System.ComponentModel.ISupportInitialize)(this.txtWell)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.txtHole)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.txtField)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.txtLocation)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.txtUWI)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.txtAPI)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.txtPermit)).BeginInit();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(14, 18);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(128, 14);
			this.label1.TabIndex = 0;
			this.label1.Text = "Project:";
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(14, 44);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(128, 14);
			this.label2.TabIndex = 2;
			this.label2.Text = "Well Name:";
			// 
			// txtWell
			// 
			this.txtWell.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
				| System.Windows.Forms.AnchorStyles.Right)));
			this.txtWell.Location = new System.Drawing.Point(158, 38);
			this.txtWell.Name = "txtWell";
			this.txtWell.Size = new System.Drawing.Size(348, 22);
			this.txtWell.TabIndex = 3;
			// 
			// txtHole
			// 
			this.txtHole.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
				| System.Windows.Forms.AnchorStyles.Right)));
			this.txtHole.Location = new System.Drawing.Point(158, 62);
			this.txtHole.Name = "txtHole";
			this.txtHole.Size = new System.Drawing.Size(95, 22);
			this.txtHole.TabIndex = 5;
			// 
			// label3
			// 
			this.label3.Location = new System.Drawing.Point(14, 68);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(128, 14);
			this.label3.TabIndex = 4;
			this.label3.Text = "Hole:";
			// 
			// txtField
			// 
			this.txtField.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
				| System.Windows.Forms.AnchorStyles.Right)));
			this.txtField.Location = new System.Drawing.Point(158, 86);
			this.txtField.Name = "txtField";
			this.txtField.Size = new System.Drawing.Size(348, 22);
			this.txtField.TabIndex = 7;
			// 
			// label4
			// 
			this.label4.Location = new System.Drawing.Point(14, 92);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(128, 14);
			this.label4.TabIndex = 6;
			this.label4.Text = "Field:";
			// 
			// txtLocation
			// 
			this.txtLocation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
				| System.Windows.Forms.AnchorStyles.Right)));
			this.txtLocation.Location = new System.Drawing.Point(158, 110);
			this.txtLocation.Name = "txtLocation";
			this.txtLocation.Size = new System.Drawing.Size(348, 22);
			this.txtLocation.TabIndex = 9;
			// 
			// label5
			// 
			this.label5.Location = new System.Drawing.Point(14, 116);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(128, 14);
			this.label5.TabIndex = 8;
			this.label5.Text = "Location:";
			// 
			// txtUWI
			// 
			this.txtUWI.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
				| System.Windows.Forms.AnchorStyles.Right)));
			this.txtUWI.Location = new System.Drawing.Point(158, 134);
			this.txtUWI.Name = "txtUWI";
			this.txtUWI.Size = new System.Drawing.Size(348, 22);
			this.txtUWI.TabIndex = 11;
			// 
			// label6
			// 
			this.label6.Location = new System.Drawing.Point(14, 140);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(128, 14);
			this.label6.TabIndex = 10;
			this.label6.Text = "UWI:";
			// 
			// txtAPI
			// 
			this.txtAPI.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
				| System.Windows.Forms.AnchorStyles.Right)));
			this.txtAPI.Location = new System.Drawing.Point(158, 158);
			this.txtAPI.Name = "txtAPI";
			this.txtAPI.Size = new System.Drawing.Size(348, 22);
			this.txtAPI.TabIndex = 13;
			// 
			// label7
			// 
			this.label7.Location = new System.Drawing.Point(14, 164);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(128, 14);
			this.label7.TabIndex = 12;
			this.label7.Text = "API:";
			// 
			// txtPermit
			// 
			this.txtPermit.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
				| System.Windows.Forms.AnchorStyles.Right)));
			this.txtPermit.Location = new System.Drawing.Point(158, 182);
			this.txtPermit.Name = "txtPermit";
			this.txtPermit.Size = new System.Drawing.Size(348, 22);
			this.txtPermit.TabIndex = 15;
			// 
			// label8
			// 
			this.label8.Location = new System.Drawing.Point(14, 188);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(128, 14);
			this.label8.TabIndex = 14;
			this.label8.Text = "Permit/License Number:";
			// 
			// cboProject
			// 
			this.cboProject.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
				| System.Windows.Forms.AnchorStyles.Right)));
			this.cboProject.Location = new System.Drawing.Point(158, 14);
			this.cboProject.Name = "cboProject";
			this.cboProject.Size = new System.Drawing.Size(348, 21);
			this.cboProject.TabIndex = 16;
			// 
			// WellForm
			// 
			this.AutoScaleBaseSize = new System.Drawing.Size(5, 14);
			this.ClientSize = new System.Drawing.Size(524, 404);
			this.Controls.Add(this.cboProject);
			this.Controls.Add(this.txtPermit);
			this.Controls.Add(this.label8);
			this.Controls.Add(this.txtAPI);
			this.Controls.Add(this.label7);
			this.Controls.Add(this.txtUWI);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.txtLocation);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.txtField);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.txtHole);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.txtWell);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((System.Byte)(0)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "WellForm";
			this.Text = "WellForm";
			this.Load += new System.EventHandler(this.WellForm_Load);
			((System.ComponentModel.ISupportInitialize)(this.txtWell)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.txtHole)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.txtField)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.txtLocation)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.txtUWI)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.txtAPI)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.txtPermit)).EndInit();
			this.ResumeLayout(false);

		}
		#endregion

		#region IEditForm Members

		public void SaveAndClose()
		{
			try
			{			
				//DataBindings.
				MessageBox.Show(this, well.WellName);
//				WellDataFacade wf = new WellDataFacade();
//				wf.Save(well);
//				Close();
			}
			catch(Exception ex)
			{
				MessageBox.Show(this, ex.Message);
			}
		}

		#endregion
	}
}
