using System;
using System.Windows.Forms;
using RWeb6.FW.Help;

namespace RWeb6.UI.Windows.Database
{
    /// <summary>
    /// Provide database type selection. Current: MS SQL Server & Access db.
    /// </summary>
    /// <remarks>
    /// Created by wahyu
    /// </remarks>
    public partial class ConnectionTypeSelector : Form
    {
        #region Variable
        private static ConnectionTypeSelector connTypeSelector;
        #endregion

        #region Constructor

        public ConnectionTypeSelector()
        {
            InitializeComponent();
            if (!DesignMode)
            {
                setHelpSystem();
            }
        }

        #endregion

        #region Static Method

        public static DialogResult ShowConnectionSelectorDialog()
        {
            if (connTypeSelector == null)
            {
                connTypeSelector = new ConnectionTypeSelector();
            }

            return connTypeSelector.ShowDialog();
        }

        #endregion

        #region Controls event handlers

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (radMicrosoftSQLServer.Checked)
            {
                if (SQLSelector.ShowSqlSelectorDialog() == DialogResult.OK)
                    DialogResult = DialogResult.OK;
            }
            else if (radMicrosoftAccess.Checked)
            {
                if (AccessSelector.ShowAccessSelectorDialog() == DialogResult.OK)
                    DialogResult = DialogResult.OK;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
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