using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Configuration;
using RWeb6.FW.Persistence;
using RWeb6.BO.RWeb5Security;
using RWeb6.FW.SQLServer;
using System.Collections.Generic;
using RWeb6.FW.Help;
using RWeb6.UI.Windows.Base;

namespace RWeb6.UI.Windows.Database
{
	/// <summary>
	/// Dialog to get database connection from user.
	/// </summary>
	public class DBSelector : FormDialogOKCancel
	{

        #region Private variables

        //added by wahyu
        private string serverName;
        private string dbName;

        #endregion

        #region Windows Forms component

        private System.Windows.Forms.Label label1;
		private System.Windows.Forms.ComboBox cboServer;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.CheckBox chkIntSec;
		private System.Windows.Forms.TextBox txtUID;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.TextBox txtPwd;
		private System.Windows.Forms.ComboBox cboDB;
        private Button btnConnectServer;
        private HelpProvider helpProvider;
		private System.ComponentModel.Container components = null;

		#endregion

        #region Constructor

        public DBSelector()
		{
			//
			// Required for Windows Form Designer support
			//
            InitializeComponent();

            if (!DesignMode)
            {
                setHelpSystem();
            }
        }

        #endregion

        #region IDisposable members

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

        #endregion

        #region Windows Form Designer generated code
        /// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
            this.label1 = new System.Windows.Forms.Label();
            this.cboServer = new System.Windows.Forms.ComboBox();
            this.cboDB = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.chkIntSec = new System.Windows.Forms.CheckBox();
            this.txtUID = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtPwd = new System.Windows.Forms.TextBox();
            this.btnConnectServer = new System.Windows.Forms.Button();
            this.helpProvider = new System.Windows.Forms.HelpProvider();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(213, 171);
            this.btnOK.TabIndex = 9;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(295, 171);
            this.btnCancel.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(6, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 14);
            this.label1.TabIndex = 0;
            this.label1.Text = "Server:";
            // 
            // cboServer
            // 
            this.cboServer.Location = new System.Drawing.Point(98, 18);
            this.cboServer.Name = "cboServer";
            this.cboServer.Size = new System.Drawing.Size(195, 21);
            this.cboServer.TabIndex = 1;
            this.cboServer.SelectedIndexChanged += new System.EventHandler(this.cboServer_SelectedIndexChanged);
            // 
            // cboDB
            // 
            this.cboDB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDB.Location = new System.Drawing.Point(98, 42);
            this.cboDB.Name = "cboDB";
            this.cboDB.Size = new System.Drawing.Size(195, 21);
            this.cboDB.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(6, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 14);
            this.label2.TabIndex = 2;
            this.label2.Text = "Database:";
            // 
            // chkIntSec
            // 
            this.chkIntSec.Location = new System.Drawing.Point(99, 71);
            this.chkIntSec.Name = "chkIntSec";
            this.chkIntSec.Size = new System.Drawing.Size(127, 24);
            this.chkIntSec.TabIndex = 4;
            this.chkIntSec.Text = "Integrated Security";
            this.chkIntSec.Visible = false;
            this.chkIntSec.CheckedChanged += new System.EventHandler(this.chkIntSec_CheckedChanged);
            // 
            // txtUID
            // 
            this.txtUID.Location = new System.Drawing.Point(98, 95);
            this.txtUID.Name = "txtUID";
            this.txtUID.Size = new System.Drawing.Size(195, 21);
            this.txtUID.TabIndex = 6;
            this.txtUID.Text = "RWEB_Login";
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(6, 100);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 14);
            this.label3.TabIndex = 5;
            this.label3.Text = "User ID:";
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(6, 125);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 14);
            this.label4.TabIndex = 7;
            this.label4.Text = "Password:";
            // 
            // txtPwd
            // 
            this.txtPwd.Location = new System.Drawing.Point(98, 121);
            this.txtPwd.Name = "txtPwd";
            this.txtPwd.PasswordChar = '*';
            this.txtPwd.Size = new System.Drawing.Size(195, 21);
            this.txtPwd.TabIndex = 8;
            this.txtPwd.Text = "power";
            // 
            // btnConnectServer
            // 
            this.btnConnectServer.Location = new System.Drawing.Point(299, 18);
            this.btnConnectServer.Name = "btnConnectServer";
            this.btnConnectServer.Size = new System.Drawing.Size(67, 23);
            this.btnConnectServer.TabIndex = 11;
            this.btnConnectServer.Text = "Connect Server";
            this.btnConnectServer.UseVisualStyleBackColor = true;
            this.btnConnectServer.Click += new System.EventHandler(this.btnConnectServer_Click);
            // 
            // DBSelector
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(5, 14);
            this.ClientSize = new System.Drawing.Size(378, 203);
            this.Controls.Add(this.btnConnectServer);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtPwd);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtUID);
            this.Controls.Add(this.chkIntSec);
            this.Controls.Add(this.cboDB);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cboServer);
            this.Controls.Add(this.label1);
            this.Name = "DBSelector";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Select Database";
            this.Load += new System.EventHandler(this.DBSelector_Load);
            this.Controls.SetChildIndex(this.label1, 0);
            this.Controls.SetChildIndex(this.cboServer, 0);
            this.Controls.SetChildIndex(this.label2, 0);
            this.Controls.SetChildIndex(this.cboDB, 0);
            this.Controls.SetChildIndex(this.chkIntSec, 0);
            this.Controls.SetChildIndex(this.txtUID, 0);
            this.Controls.SetChildIndex(this.label3, 0);
            this.Controls.SetChildIndex(this.txtPwd, 0);
            this.Controls.SetChildIndex(this.label4, 0);
            this.Controls.SetChildIndex(this.btnConnectServer, 0);
            this.Controls.SetChildIndex(this.btnOK, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

		}
		#endregion

        #region Controls event handlers

        private void btnConnectServer_Click(object sender, EventArgs e)
        {
            if (cboServer.SelectedItem == null & cboServer.Text.Equals(string.Empty))
            {
                MessageBox.Show("Please select / enter server name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPwd.Text = string.Empty;
                return;
            }
            else
            {
                if (cboServer.SelectedItem == null)
                {
                    serverName = cboServer.Text;
                }
                else
                {
                    serverName = cboServer.SelectedItem.ToString();
                }
            }

            RWeb6.FW.SQLServer.Database database = new RWeb6.FW.SQLServer.Database(serverName, txtUID.Text, txtPwd.Text);
            
            if (!database.AuthenticateConnection())
            {
                MessageBox.Show("Cannot authenticate the connection.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.None;
                return;
            }

            // list available database
            cboDB.Items.Clear();
            IList dbs = database.GetDatabases();
            foreach (string db in dbs)
            {
                cboDB.Items.Add(db);
            }
            if (cboDB.Items.Count > 0)
            {
                cboDB.SelectedIndex = 0;
            }
        }

        // write to application settings
        // added by wahyu
		private void btnOK_Click(object sender, System.EventArgs e)
		{
            if ((cboServer.SelectedItem == null & cboServer.Text.Equals(string.Empty))
                || (cboDB.SelectedItem == null & cboDB.Text.Equals(string.Empty)))
            {
                MessageBox.Show("Please select / enter server and database name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.None;
                return;
            }
            else
            {
                if (cboServer.SelectedItem == null)
                {
                    serverName = cboServer.Text;
                }
                else
                {
                    serverName = cboServer.SelectedItem.ToString();
                }
                if (cboDB.SelectedItem == null)
                {
                    dbName = cboDB.Text;
                }
                else
                {
                    dbName = cboDB.SelectedItem.ToString();
                }
            }

            RWeb6.FW.SQLServer.Database db = new RWeb6.FW.SQLServer.Database(serverName, txtUID.Text, txtPwd.Text);
            
            if (!db.AuthenticateConnection())
            {
                MessageBox.Show("Cannot authenticate the connection.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.None;
                return;
            }

			string cs = makeConnectionString(serverName, dbName, chkIntSec.Checked, txtUID.Text, txtPwd.Text);

            RWeb5ConnectionStringProvider csp = new RWeb5ConnectionStringProvider();
            csp.SetConnectionString(cs);

            MessageBox.Show("Setting saved. Please restart the application.", "Restart", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
            Application.Exit();

        }

        private void cboServer_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboDB.Items.Clear();
        }

        private void chkIntSec_CheckedChanged(object sender, EventArgs e)
        {
            txtUID.ReadOnly = txtPwd.ReadOnly = chkIntSec.Checked;
        }

        #endregion

        #region Private methods

        private string makeConnectionString(string server, string database, bool integratedSecurity, string userID, string password)
		{
			string cs;
			if(integratedSecurity)
			{
				//cs = string.Format("Server={0};initial catalog={1};Integrated Security=SSPI", server, database);
                // changed by wahyu
                cs = string.Format("Provider=MSDataShape.1;Persist Security Info=True;Integrated Security=SSPI;Data Source={0};Initial Catalog={1};Data Provider=SQLOLEDB", server, database);
			}
			else
			{
				//cs = string.Format("Server={0};initial catalog={1};User ID={2};Password={3}", server, database, userID, password);
                cs = string.Format("Provider=MSDataShape.1;Persist Security Info=True;Data Source={0};User ID={1};Password={2};Initial Catalog={3};Data Provider=SQLOLEDB", server, userID, password, database);
			}
			return cs;
        }

        #endregion

        #region Form event handler

        // added by wahyu
        private void DBSelector_Load(object sender, EventArgs e)
        {
            FW.SQLServer.Server server = new FW.SQLServer.Server();

            List<string> sqlServerList = server.GetSQLServerInstanceList();

            cboServer.Items.Clear();
            cboDB.Items.Clear();

            foreach (string sqlServerInstance in sqlServerList)
            {
                cboServer.Items.Add(sqlServerInstance.ToUpper());
            }
            if (cboServer.Items.Count > 0)
            {
                cboServer.SelectedIndex = 0;
            }
        }

        #endregion

        #region Context-sensitive help

        private void setHelpSystem()
        {
            Helper helper = new Helper();
            helpProvider = helper.SetHelpSystem(this);
        }

        #endregion

	}
}
