using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using RWeb6.FW.License.Interface.Services;
using RWeb6.FW.License.Services;

namespace RWeb6.FW.License
{
  public partial class LicenseControl : UserControl
  {
    private IRWebLicenser licenser;
    private string moduleName;

    public string ModuleName
    {
      get { return moduleName; }
      set { moduleName = value; }
    }

      public string SiteKey
      {
          get { return txtSiteKey.Text ;}
          set { txtSiteKey.Text=value;}
      }
      public string LicenseKey
      {
          get { return txtLicenseKey.Text; }
          set { txtLicenseKey.Text = value; }
      }
      public string Status
      {
          get { return txtStatus.Text; }
          set { txtStatus.Text = value; }
      }


    public IRWebLicenser Licenser
    {
      get { return licenser; }
      set { licenser = value; }
    }

    private RWeb6ExpressLicenserService _licenseService
    {
      get
      {
        return (RWeb6ExpressLicenserService)licenser;
      }
    }

    public LicenseControl()
    {
      InitializeComponent();
    }

    private void button2_Click(object sender, EventArgs e)
    {
      Clipboard.Clear();
      Clipboard.SetText(txtSiteKey.Text);
    }

    private void cmdExtend_Click(object sender, EventArgs e)
    {
        //TODO:Just save the new License and return DialogResult OK code.
    }

    public void Bind()
    {
      if (!this.DesignMode)
      {
          //TODO: Not here.,
      }
    }
  }
}
