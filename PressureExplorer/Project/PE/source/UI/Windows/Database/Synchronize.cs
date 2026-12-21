using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using RWeb6.UI.Windows.Base;
using RWeb6.FW.SQLServer;
using RWeb6.FW.Persistence;

//ARS-20120719 ex ARS-20120718
namespace RWeb6.UI.Windows.Database
{
    public partial class Synchronize : FormDialogOKCancel
    {
        RWeb6.FW.SQLServer.Replication rep;
        SessionFactory sf;
        
        public Synchronize()
        {
            InitializeComponent();
        }

        private void Synchronize_Load(object sender, EventArgs e)
        {
            sf = SessionFactory.Instance();

            rep = new RWeb6.FW.SQLServer.Replication(sf.ConnectionString);

            if (!rep.IsSyncAvailable(sf.Database))
            {
                MessageBox.Show("Replication for " + sf.Database + " is not supported", "Sync", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }

            rep.SyncProgress += rep_SyncProgress;
            rep.SyncError += rep_SyncError;
            rep.SyncCompleted += rep_SyncCompleted;

            lblStatus.Text = "";

            this.CenterToParent();
        }

        void rep_SyncCompleted(object sender, SyncCompletedEventArgs e)
        {
            MessageBox.Show(e.Message, "Synchronization", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        void rep_SyncError(object sender, SyncErrorEventArgs e)
        {
            DialogResult dr = MessageBox.Show(e.Message, "Sync error", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
            if (dr == DialogResult.No)
                e.Cancel = true;
        }

        void rep_SyncProgress(object sender, SyncProgressEventArgs e)
        {
            lblStatus.Text = e.Message;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            btnOK.Enabled = false;
            try
            {
                rep.Synchronize(sf.Database);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void Synchronize_FormClosed(object sender, FormClosedEventArgs e)
        {
            rep.SyncProgress -= rep_SyncProgress;
            rep.SyncError -= rep_SyncError;
            rep.SyncCompleted -= rep_SyncCompleted;

            rep.Dispose();
        }
    }
}