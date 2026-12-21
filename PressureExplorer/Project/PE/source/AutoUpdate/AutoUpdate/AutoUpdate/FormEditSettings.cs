using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RWeb.AutoUpdate
{
    public partial class FormEditSettings : Form
    {
        public FormEditSettings()
        {
            InitializeComponent();
            txtServerUrl.Text = Properties.Settings.Default.UpdateUrl;
            txtUserName.Text = Properties.Settings.Default.UserName;
            txtPassword.Text = Properties.Settings.Default.Password;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.UpdateUrl = txtServerUrl.Text;
            Properties.Settings.Default.UserName = txtUserName.Text;
            Properties.Settings.Default.Password = txtPassword.Text;
            Properties.Settings.Default.Save();
            Close();
        }

        private void txtServerUrl_Validating(object sender, CancelEventArgs e)
        {
            try
            {
                new Uri(txtServerUrl.Text);
            }
            catch
            {
                MessageBox.Show(this, "Wrong Url Format!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                e.Cancel = true;
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}