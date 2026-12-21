using System.ComponentModel;
using System.Collections;
using System.IO;
using System;
using System.Windows.Forms;
using System.Configuration.Install;

namespace RWeb.UninstallCA
{
    [RunInstaller(true)]
    public partial class DirectoryCleanUp : Installer
    {
        public DirectoryCleanUp()
        {
            InitializeComponent();
        }

        public override void Uninstall(IDictionary savedState)
        {
            base.Uninstall(savedState);

            try
            {
                string targetDir = Context.Parameters["TargetDir"];
                string[] dirs = Directory.GetDirectories(targetDir);

                foreach (string dir in dirs)
                {
                    if (Directory.Exists(dir))
                        Directory.Delete(dir, true);
                }
            }
            catch
            {
                MessageBox.Show("Failed to delete some files in the instalation folder! Please delete the files manually.", "Uninstall Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}