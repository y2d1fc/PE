using System.Windows.Forms;
using System;
using RWeb.Infrastructure.Security.Authentication.Interface;

namespace RWeb.Infrastructure.Security.RWeb6Security
{
    public partial class LoginForm : Form
    {
        RWeb5Authenticator authenticator;
        bool isAuthenticated = false;

        public LoginForm(RWeb5Authenticator authenticator)
        {
            this.authenticator = authenticator;
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                authenticator.Authenticate(txtUId.Text, txtPwd.Text);
                isAuthenticated = true;
                Close();
            }
                //ARS-Task99-2
                //Make error message window has icon and title
            catch (InvalidCredentialException ex)
            {
                //MessageBox.Show(ex.Message);
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (CorruptedCredentialException ex)
            {
                //MessageBox.Show(ex.Message);
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (EmptyCredentialException ex)
            {
                //MessageBox.Show(ex.Message);
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!isAuthenticated)
            {
                Environment.Exit(0);
            }
        }

        private void LoginForm_Shown(object sender, EventArgs e)
        {
            this.Activate();
        }
    }
}