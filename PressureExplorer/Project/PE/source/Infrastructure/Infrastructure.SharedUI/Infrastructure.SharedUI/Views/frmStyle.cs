using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Infragistics.Win;
using System.IO;
using System.Configuration;

namespace RWeb.Infrastructure.SharedUI.Views
{
    public partial class frmStyle : Form
    {
        private const string STYLESHEET_KEY = "Stylesheet";

        private Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
        private string currentStyleSheet = "";

        public frmStyle()
        {
            InitializeComponent();
        }
        
        private void frmStyle_Load(object sender, EventArgs e)
        {
            string[] files = Directory.GetFiles(ModuleController.StylesDir);
            if (files.Length < 1)
            {
                Close();
                return;
            }

            foreach (string file in files)
            {
                optionSet.Items.Add(file, Path.GetFileNameWithoutExtension(file));
            }

            if (config.AppSettings.Settings[STYLESHEET_KEY] == null)
            {
                Close();
                return;
            }
            
            currentStyleSheet = config.AppSettings.Settings[STYLESHEET_KEY].Value;
            if (!String.IsNullOrEmpty(currentStyleSheet))
            {
                optionSet.Text = currentStyleSheet;
            }
        }       

        private void optionSet_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                string styleSheet = optionSet.Value.ToString();
                config.AppSettings.Settings[STYLESHEET_KEY].Value = optionSet.Text;
                Infragistics.Win.AppStyling.StyleManager.Load(styleSheet);
            }
            catch (Exception)
            {
                MessageBox.Show("Error when changing stylesheet with " + optionSet.Text, "Change Stylesheet Error",  MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmStyle_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {                
                config.Save(ConfigurationSaveMode.Full);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error when saving stylesheet in configuration file with " + optionSet.Text + ". Message: " + ex.Message, "Save Stylesheet Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }        
    }
}
