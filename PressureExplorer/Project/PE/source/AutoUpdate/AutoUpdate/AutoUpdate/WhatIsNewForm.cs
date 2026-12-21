using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Web;
using System.Windows.Forms;
using System.Net;
using Microsoft.Samples.AppUpdater;

namespace RWeb.AutoUpdate
{
    public partial class WhatIsNewForm : Form
    {
        public WhatIsNewForm(string whatIsNewUrl)
        {
            InitializeComponent();
            ShowWhatIsNew(whatIsNewUrl);
        }

        private void ShowWhatIsNew(string whatIsNewUrl)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(whatIsNewUrl);
            ICredentials credentials = new NetworkCredential(Properties.Settings.Default.UserName, Properties.Settings.Default.Password);
            request.Credentials = credentials;
            HttpWebResponse response = null;

            try
            {
                Cursor.Current = Cursors.WaitCursor;
                response = request.GetResponse() as HttpWebResponse;
                StreamReader reader = new StreamReader(response.GetResponseStream());
                byte[] bytes = Encoding.Default.GetBytes(reader.ReadToEnd().Replace("images/", "file:///" + HttpUtility.UrlPathEncode(AppDomain.CurrentDomain.BaseDirectory + "WhatIsNew\\images\\")));
                MemoryStream ms = new MemoryStream(bytes);
                webBrowser1.DocumentStream = ms;
            }
            catch (WebException ex)
            {
                if (ex.Status == WebExceptionStatus.ProtocolError)
                {
                    HttpWebResponse reps = (HttpWebResponse)ex.Response;
                }
            }
            finally
            {
                if (response != null)
                    response.Close();

                Cursor.Current = Cursors.Default;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}