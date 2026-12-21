using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RWeb.AutoUpdate
{
    public partial class UpdateAvailable : Form
    {
       private string whatIsNewUrl;
        public UpdateAvailable(string message,string whatIsNewUrl)
        {
            InitializeComponent();
            lblMessage.Text = message;
            this.whatIsNewUrl = whatIsNewUrl;
            lnkWhatIsNew.Links.Add(0, 12, whatIsNewUrl);
        }

        private void btnYes_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Yes;
            Close();
        }

        private void btnNo_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.No;
            Close();
        }

        private void lnkWhatIsNew_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new WhatIsNewForm(whatIsNewUrl).ShowDialog();
        }
    }
}