using System;
using System.Collections.Generic;
using System.Windows.Forms;


namespace LicenseGenerator
{
    public partial class Form1 : Form
    {

        private const char SEPERATOR_CHAR = ':';
        private const string SALT = "RW";
        private static readonly DateTime baseDate = new DateTime(2000, 1, 1);
        private Dictionary<string,string> moduleNameList = null;
        private void GenerateModuleNameDictionary ()
        {
            moduleNameList = new Dictionary<string,string>();
            moduleNameList.Add("64R5F", "RWeb 5 64 Bit");
            moduleNameList.Add("64R5X", "RWeb 5 Express 64 Bit");
            moduleNameList.Add("PE6.0", "Pressure Explorer");
            moduleNameList.Add ("RX6.0", "RWeb Express");
            foreach (KeyValuePair<string, string> pair in moduleNameList)
            {
                cmbModuleName.Items.Add(pair.Key);
            }
        }

        public Form1()
        {
            InitializeComponent();
            GenerateModuleNameDictionary();
            txtModuleDescription.Text = moduleNameList[cmbModuleName.Text];
        }
        
        private void GenerateLicense_Click(object sender, EventArgs e)
        {
            // BaseDate is "01/01/2000"
            TimeSpan interval =dtpicker.Value - baseDate ;
            int daysRemaining = interval.Days;
            string daysRemainingString = Convert.ToString(daysRemaining);

            string decrypted = cmbModuleName.Text + SEPERATOR_CHAR + daysRemainingString;
            textBox3.Text = XTEAEncryption.XTEAEncryption.EncryptText(decrypted, textBox2.Text, SALT);
        }

        private void cmbModuleName_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtModuleDescription.Text = moduleNameList[cmbModuleName.Text];
        }
    }
}