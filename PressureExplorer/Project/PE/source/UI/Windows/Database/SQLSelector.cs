using System;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Collections.Generic;
using RWeb6.FW.Help;
using RWeb6.UI.Windows.Base;
using System.Runtime.Remoting.Messaging;
using RWeb.Infrastructure.Security.RWeb6Security;
using System.Data.SqlClient;

namespace RWeb6.UI.Windows.Database
{
    /// <summary>
    /// Dialog to get a SQL database connection from user.
    /// </summary>
    public class SQLSelector : FormDialogOKCancel
    {

        #region Private variables

        //added by wahyu
        private string serverName;
        private string dbName;

        private static SQLSelector sqlSelector;
        private List<string> sqlList;
        private delegate void GetSqlServerListWorkerDelegate();
        private bool taskIsRunning;
        private readonly object sync = new object();

        #endregion

        #region Event

        public event AsyncCompletedEventHandler GetSqlServerListCompleted;

        #endregion

        #region Windows Forms component

        private Label label1;
        private ComboBox cboServer;
        private Label label2;
        private CheckBox chkIntSec;
        private TextBox txtUID;
        private Label label3;
        private Label label4;
        private TextBox txtPwd;
        private ComboBox cboDB;
        private Button btnConnectServer;
        private HelpProvider helpProvider;
        private Label lblWait;
        private TextBox txtServer;
        private TextBox txtDatabase;
        private Button btnTestConnection;
        private Container components = null;

        #endregion

        #region Constructor

        public SQLSelector()
        {
            //
            // Required for Windows Form Designer support
            //
            InitializeComponent();

            if (!DesignMode)
            {
                GetSqlServerListCompleted += SQLSelector_GetSqlServerListCompleted;
                setHelpSystem();
            }
        }

        #endregion

        #region IDisposable members

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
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
            this.lblWait = new System.Windows.Forms.Label();
            this.txtServer = new System.Windows.Forms.TextBox();
            this.txtDatabase = new System.Windows.Forms.TextBox();
            this.btnTestConnection = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(151, 156);
            this.btnOK.TabIndex = 6;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(233, 156);
            this.btnCancel.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(23, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 14);
            this.label1.TabIndex = 0;
            this.label1.Text = "Server:";
            // 
            // cboServer
            // 
            this.cboServer.Enabled = false;
            this.cboServer.Location = new System.Drawing.Point(115, 18);
            this.cboServer.Name = "cboServer";
            this.cboServer.Size = new System.Drawing.Size(127, 21);
            this.cboServer.TabIndex = 21;
            this.cboServer.Visible = false;
            this.cboServer.SelectedIndexChanged += new System.EventHandler(this.cboServer_SelectedIndexChanged);
            // 
            // cboDB
            // 
            this.cboDB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDB.Location = new System.Drawing.Point(115, 98);
            this.cboDB.Name = "cboDB";
            this.cboDB.Size = new System.Drawing.Size(195, 21);
            this.cboDB.TabIndex = 24;
            this.cboDB.Visible = false;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(23, 102);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 14);
            this.label2.TabIndex = 2;
            this.label2.Text = "Database:";
            // 
            // chkIntSec
            // 
            this.chkIntSec.Location = new System.Drawing.Point(115, 125);
            this.chkIntSec.Name = "chkIntSec";
            this.chkIntSec.Size = new System.Drawing.Size(127, 24);
            this.chkIntSec.TabIndex = 5;
            this.chkIntSec.Text = "Integrated Security";
            this.chkIntSec.Visible = false;
            this.chkIntSec.CheckedChanged += new System.EventHandler(this.chkIntSec_CheckedChanged);
            // 
            // txtUID
            // 
            this.txtUID.Location = new System.Drawing.Point(115, 45);
            this.txtUID.Name = "txtUID";
            this.txtUID.Size = new System.Drawing.Size(195, 21);
            this.txtUID.TabIndex = 2;
            this.txtUID.Text = "RWEB_Login";
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(23, 50);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 14);
            this.label3.TabIndex = 5;
            this.label3.Text = "User ID:";
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(23, 75);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 14);
            this.label4.TabIndex = 7;
            this.label4.Text = "Password:";
            // 
            // txtPwd
            // 
            this.txtPwd.Location = new System.Drawing.Point(115, 71);
            this.txtPwd.Name = "txtPwd";
            this.txtPwd.PasswordChar = '*';
            this.txtPwd.Size = new System.Drawing.Size(195, 21);
            this.txtPwd.TabIndex = 3;
            this.txtPwd.Text = "power";
            // 
            // btnConnectServer
            // 
            this.btnConnectServer.Location = new System.Drawing.Point(244, 17);
            this.btnConnectServer.Name = "btnConnectServer";
            this.btnConnectServer.Size = new System.Drawing.Size(66, 23);
            this.btnConnectServer.TabIndex = 22;
            this.btnConnectServer.Text = "Connect";
            this.btnConnectServer.UseVisualStyleBackColor = true;
            this.btnConnectServer.Visible = false;
            this.btnConnectServer.Click += new System.EventHandler(this.btnConnectServer_Click);
            // 
            // lblWait
            // 
            this.lblWait.BackColor = System.Drawing.Color.Transparent;
            this.lblWait.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWait.ForeColor = System.Drawing.Color.Blue;
            this.lblWait.Location = new System.Drawing.Point(119, 21);
            this.lblWait.Name = "lblWait";
            this.lblWait.Size = new System.Drawing.Size(102, 15);
            this.lblWait.TabIndex = 20;
            this.lblWait.Text = "Loading...";
            this.lblWait.Visible = false;
            // 
            // txtServer
            // 
            this.txtServer.Location = new System.Drawing.Point(115, 19);
            this.txtServer.Name = "txtServer";
            this.txtServer.Size = new System.Drawing.Size(195, 21);
            this.txtServer.TabIndex = 1;
            this.txtServer.Text = "Server Name";
            // 
            // txtDatabase
            // 
            this.txtDatabase.Location = new System.Drawing.Point(115, 99);
            this.txtDatabase.Name = "txtDatabase";
            this.txtDatabase.Size = new System.Drawing.Size(195, 21);
            this.txtDatabase.TabIndex = 4;
            this.txtDatabase.Text = "Database Name";
            // 
            // btnTestConnection
            // 
            this.btnTestConnection.Location = new System.Drawing.Point(12, 156);
            this.btnTestConnection.Name = "btnTestConnection";
            this.btnTestConnection.Size = new System.Drawing.Size(119, 23);
            this.btnTestConnection.TabIndex = 25;
            this.btnTestConnection.Text = "Test Connection";
            this.btnTestConnection.UseVisualStyleBackColor = true;
            this.btnTestConnection.Click += new System.EventHandler(this.btnTestConnection_Click);
            // 
            // SQLSelector
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(5, 14);
            this.ClientSize = new System.Drawing.Size(334, 189);
            this.Controls.Add(this.btnTestConnection);
            this.Controls.Add(this.txtDatabase);
            this.Controls.Add(this.txtServer);
            this.Controls.Add(this.lblWait);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtPwd);
            this.Controls.Add(this.btnConnectServer);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtUID);
            this.Controls.Add(this.cboDB);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cboServer);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.chkIntSec);
            this.Name = "SQLSelector";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Select Database";
            this.Load += new System.EventHandler(this.DBSelector_Load);
            this.Controls.SetChildIndex(this.chkIntSec, 0);
            this.Controls.SetChildIndex(this.label1, 0);
            this.Controls.SetChildIndex(this.cboServer, 0);
            this.Controls.SetChildIndex(this.label2, 0);
            this.Controls.SetChildIndex(this.cboDB, 0);
            this.Controls.SetChildIndex(this.txtUID, 0);
            this.Controls.SetChildIndex(this.label3, 0);
            this.Controls.SetChildIndex(this.btnConnectServer, 0);
            this.Controls.SetChildIndex(this.txtPwd, 0);
            this.Controls.SetChildIndex(this.label4, 0);
            this.Controls.SetChildIndex(this.btnOK, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.lblWait, 0);
            this.Controls.SetChildIndex(this.txtServer, 0);
            this.Controls.SetChildIndex(this.txtDatabase, 0);
            this.Controls.SetChildIndex(this.btnTestConnection, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        #region Static Method

        /// <summary>
        /// Display SQL Database selector dialog.
        /// </summary>
        /// <returns></returns>
        public static DialogResult ShowSqlSelectorDialog()
        {
            if (sqlSelector == null)
            {
                sqlSelector = new SQLSelector();
            }

            return sqlSelector.ShowDialog();
        }

        #endregion

        #region Controls event handlers

        private void btnConnectServer_Click(object sender, EventArgs e)
        {
            if (cboServer.SelectedItem == null & String.IsNullOrEmpty(cboServer.Text))
            {
                MessageBox.Show("Please select / enter server name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPwd.Text = string.Empty;
                return;
            }

            serverName = cboServer.SelectedItem == null ? cboServer.Text : cboServer.SelectedItem.ToString();

            FW.SQLServer.Database database = new FW.SQLServer.Database(serverName, txtUID.Text, txtPwd.Text);

            if (!database.AuthenticateConnection())
            {
                MessageBox.Show("Cannot authenticate the connection.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.None;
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
        private void btnOK_Click(object sender, EventArgs e)
        {
            //REMARK YFC 20230321===============================================================
            //if ((cboServer.SelectedItem == null && String.IsNullOrEmpty(cboServer.Text))
            //    || (cboDB.SelectedItem == null && String.IsNullOrEmpty(cboDB.Text)))
            //{
            //    MessageBox.Show("Please select / enter server and database name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    DialogResult = DialogResult.None;
            //    return;
            //}

            //serverName = cboServer.SelectedItem == null ? cboServer.Text : cboServer.SelectedItem.ToString();
            //dbName = cboDB.SelectedItem == null ? cboDB.Text : cboDB.SelectedItem.ToString();

            //REMARK YFC 20230321===============================================================

            if (String.IsNullOrEmpty(txtServer.Text) || String.IsNullOrEmpty(txtDatabase.Text))
            {
                MessageBox.Show("Please select / enter server and database name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.None;
                return;
            }


            serverName = txtServer.Text;
            dbName = txtDatabase.Text;

            if (ValidDatabaseConnection())
            {
                string cs = makeConnectionString(serverName, dbName, chkIntSec.Checked, txtUID.Text, txtPwd.Text);
                RWeb5Setting.SetConnectionString(cs);
            }
            else
            {
                MessageBox.Show("Connection failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            //FW.SQLServer.Database db = new FW.SQLServer.Database(serverName, txtUID.Text, txtPwd.Text);

            //if (!db.AuthenticateConnection())
            //{
            //    MessageBox.Show("Cannot authenticate the connection.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    DialogResult = DialogResult.None;
            //    return;
            //}

            //string cs = makeConnectionString(serverName, dbName, chkIntSec.Checked, txtUID.Text, txtPwd.Text);

            //RWeb5Setting.SetConnectionString(cs);
        }

        private Boolean ValidDatabaseConnection()
        {
            try
            {
                SqlConnection conn = new SqlConnection();
                string connectionString = String.Format("Data Source={0};Initial Catalog={1};User ID={2};Password={3}", txtServer.Text, txtDatabase.Text, txtUID.Text, txtPwd.Text);
                conn.ConnectionString = connectionString;
                conn.Open();
            }
            catch
            {
                return false;
            }

            return true;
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

        private static string makeConnectionString(string server, string database, bool integratedSecurity, string userID, string password)
        {
            string cs = integratedSecurity ? string.Format("Server={0};initial catalog={1};Integrated Security=SSPI", server, database) : string.Format("Server={0};initial catalog={1};User ID={2};Password={3}", server, database, userID, password);
            return cs;
        }

        private void getSqlServerListWorker()
        {
            FW.SQLServer.Server server = new FW.SQLServer.Server();
            sqlList = server.GetSQLServerInstanceList();
        }

        private void getSqlServerListAsync()
        {
            GetSqlServerListWorkerDelegate worker = getSqlServerListWorker;
            AsyncCallback completedCallback = getSqlServerListCompletedCallback;

            lock (sync)
            {
                if (taskIsRunning)
                {
                    return;
                }

                AsyncOperation async = AsyncOperationManager.CreateOperation(null);
                worker.BeginInvoke(completedCallback, async);
                taskIsRunning = true;
            }
        }

        private void getSqlServerListCompletedCallback(IAsyncResult ar)
        {
            // get the original worker delegate and the AsyncOperation instance
            GetSqlServerListWorkerDelegate worker =
              (GetSqlServerListWorkerDelegate)((AsyncResult)ar).AsyncDelegate;
            AsyncOperation async = (AsyncOperation)ar.AsyncState;

            // finish the asynchronous operation
            worker.EndInvoke(ar);

            // clear the running task flag
            lock (sync)
            {
                taskIsRunning = false;
            }

            // raise the completed event
            AsyncCompletedEventArgs completedArgs = new AsyncCompletedEventArgs(null, false, null);
            async.PostOperationCompleted(delegate(object e) { OnGetSqlServerListCompleted((AsyncCompletedEventArgs)e); }, completedArgs);
        }

        private void OnGetSqlServerListCompleted(AsyncCompletedEventArgs e)
        {
            if (GetSqlServerListCompleted != null)
                GetSqlServerListCompleted(this, e);
        }

        #endregion

        #region Form event handler

        // added by wahyu
        private void DBSelector_Load(object sender, EventArgs e)
        {
            //if (cboServer.Items.Count == 0)
            //{
            //    Cursor = Cursors.WaitCursor;

            //    if (!DesignMode)
            //        getSqlServerListAsync();
            //}
        }

        private void SQLSelector_GetSqlServerListCompleted(object sender, AsyncCompletedEventArgs e)
        {
            //cboServer.DataSource = sqlList;
            //Cursor = Cursors.Default;
            //cboServer.Enabled = true;
            //btnConnectServer.Enabled = true;
            //lblWait.Visible = false;
        }

        #endregion

        #region Context-sensitive help

        private void setHelpSystem()
        {
            Helper helper = new Helper();
            helpProvider = helper.SetHelpSystem(this);
        }

        #endregion

        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            if (ValidDatabaseConnection())
                MessageBox.Show("Connected successfully.");
            else
                MessageBox.Show("Connection failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        

    }
}
