using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml;

using Microsoft.Practices.CompositeUI;
using Microsoft.Practices.ObjectBuilder;

using RWeb6.FW.License.Interface.Services;
using RWeb6.FW.License.Services;

using Microsoft.Practices.CompositeUI.Configuration;
using Microsoft.Practices.CompositeUI.Services;
using Microsoft.Practices.CompositeUI.SmartParts;
using System.Reflection;

namespace RWeb6.FW.License
{
    public partial class LicenseDialog : Form
    {
        private bool authorizeClicked = false;
        private string moduleName = "";
        private string strWebSite;
        private string strEmail;
            

        public bool AuthorizeClicked
        {
            get { return authorizeClicked; }
            set { authorizeClicked = value; }
        }

      public string ModuleName
      {
        get
        {
            return moduleName;
        }
        set
        {
            moduleName = value;
        }
      }

        public string LicenseKey
        {
            get
            {

                return txtLicenseKey.Text.ToString();
            }
            set
            {
                txtLicenseKey.Text = value;
            }
        }
        public string SiteKey
        {
            get
            {
                return lblSiteCode.Text.ToString();
            }
            set
            {
                lblSiteCode.Text = value;
                
            }
        }
        //public string Status
        //{
        //    get
        //    {
        //        return lblStatus.Text.ToString();
        //    }
        //    set
        //    {
        //        lblStatus.Text = value;
        //    }
        //}
        private void Configure(string supportEmail, string webSite)
        {
            if (String.IsNullOrEmpty(strEmail))
            {
                strEmail = supportEmail;
                linkEmail.Links.Add(0, strEmail.Length, strEmail);
            }

            if (String.IsNullOrEmpty(strWebSite))
            {
                strWebSite = webSite;
                linkSites.Links.Add(0, strWebSite.Length, strWebSite);
            }
        }
        private void SetInfo()
        {
            lblProduct.Text = Application.ProductName;
            lblVersion.Text = "Version " + Application.ProductVersion;
            lblCopyright.Text = getCopyright();
            linkEmail.Text = strEmail;
            linkSites.Text = strWebSite;
        }
        public LicenseDialog()
        {
            InitializeComponent();
            Configure("support@r-web.com", "www.r-web.com");
            SetInfo();
        }
        private string getCopyright()
        {
            // Get all Copyright attributes on this assembly
            object[] attributes = Assembly.GetEntryAssembly().GetCustomAttributes(
               typeof(AssemblyCopyrightAttribute), false);
            // If there aren't any Copyright attributes, return an empty string
            if (attributes.Length == 0)
                return "";
            // If there is a Copyright attribute, return its value
            return ((AssemblyCopyrightAttribute)attributes[0]).Copyright;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Clipboard.Clear();
            Clipboard.SetText(lblSiteCode.Text);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            //Draw a border for Form
            if (e.ClipRectangle.Width == Width)
            {
                Pen pen = new Pen(Color.Black, 2);
                e.Graphics.DrawRectangle(pen, e.ClipRectangle);
                pen.Dispose();
            }
        }

        private void LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            string target = e.Link.LinkData as string;

            if (String.IsNullOrEmpty(target)) return;

            if (target.Contains("@")) target = "mailto:" + target;
            System.Diagnostics.Process.Start(target);
        }

        private void linkSites_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }
    }
}