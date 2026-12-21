using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;
using System.Text;

namespace CStest
{
	/// <summary>
	/// Summary description for Form1.
	/// </summary>
	public class Form1 : System.Windows.Forms.Form
	{
		private System.Windows.Forms.Button button1;
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.Container components = null;

		public Form1()
		{
			//
			// Required for Windows Form Designer support
			//
			InitializeComponent();

			//
			// TODO: Add any constructor code after InitializeComponent call
			//
		}

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if (components != null) 
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
		}

		#region Windows Form Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.button1 = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// button1
			// 
			this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((System.Byte)(0)));
			this.button1.Location = new System.Drawing.Point(64, 24);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(104, 32);
			this.button1.TabIndex = 0;
			this.button1.Text = "Test";
			this.button1.Click += new System.EventHandler(this.button1_Click);
			// 
			// Form1
			// 
			this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
			this.ClientSize = new System.Drawing.Size(240, 64);
			this.Controls.AddRange(new System.Windows.Forms.Control[] {
																		  this.button1});
			this.Name = "Form1";
			this.Text = "Form1";
			this.ResumeLayout(false);

		}
		#endregion

		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main() 
		{
			Application.Run(new Form1());
		}

		// unsafe keyword is needed so the "allow unsafe" code option has been enabled
		// in the project compiler settings
		unsafe private void button1_Click (object sender, System.EventArgs e)
		{
            
			CrypKeyNET6.CrypKey license = new CrypKeyNET6.CrypKey ();
			CrypKeyNET6.CrypKeyFloatRecord record = new CrypKeyNET6.CrypKeyFloatRecord ();

			// do something that causes an error and read the error text
			long nError = license.CrypKeyVersion ();
			string strError = license.GetLastError ();
			MessageBox.Show ("This error is expected! GetLastErr: (" + nError.ToString ()
				+ ") " + strError);

			// Use this if program is 32 bit as V6 has different Masterkeys
			string MasterKey;
			MasterKey = "f2c938d2d34678d2e9217c18d78ea6a8e466cf49520f92cdd1b6916";
			MasterKey = MasterKey + "bd460d60e7c7b4cc7cc1750bd7188f90ac132b915e82fc8fa60a1d2";
			MasterKey = MasterKey + "99da0f28ea3c66bd42db0be62149daaee4dba55c0e70ce1c13bd343";
			MasterKey = MasterKey + "f8b7573abc1e7da0695955ab2bd377f50a9be29a04cf816b30cd171";
			MasterKey = MasterKey + "e1509ad65100c999e52a35f45a215212a970";

			string UserKey;
			UserKey = "D050 815C D1A2 A79D B1";

			// initialize CrypKey properly
			// the @ symbol at the start of the string allows us to use single "\" characters
			// in the path
			nError = (long) license.InitCrypKey (@"c:\tmp\example.exe", MasterKey, UserKey, 0, 300);
			MessageBox.Show ("InitCrypKey: " + nError.ToString ());

			// get site code
			string strSiteCode = license.GetSiteCode2 ();
			MessageBox.Show ("GetSiteCode: " + strSiteCode);

			// try some other functions
			nError = license.CKChallenge (1, 2);
			MessageBox.Show ("CKChallenge: " + nError.ToString ());

			nError = license.CrypKeyVersion ();
			MessageBox.Show ("CrypKeyVersion: " + nError.ToString ());

			nError = (long) license.DirectTransfer (@"c:\");
			MessageBox.Show ("DirectTransfer: " + nError.ToString ());

			// check AcquireLicense
			nError = (long) license.AcquireLicense (@"c:\");
			MessageBox.Show ("AcquireLicense: " + nError.ToString ());

			// check FloatingLicenseSnapshot
			// the unsafe code is here;  we have to send the address of the nEntries variable
			// to the FloatingLicenseTakeSnapshot method;  you do not need the "unsafe" keyword
			// if you do not use this method call
			int nEntries;
			nError = (long) license.FloatingLicenseTakeSnapshot (&nEntries);
			MessageBox.Show ("FloatingLicenseSnapshot: " + nError.ToString ());

			record.put_strComputerName ("Test");
			//nError = license.FloatingLicenseGetRecord (0, record);
			MessageBox.Show ("FloatingLicenseGetRecord: (" + nError.ToString ()
				+ ") (" + license.GetLastError () + ") (" + record.get_strComputerName ()
				+ ")");
		}
	}
}
