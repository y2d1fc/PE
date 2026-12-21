using System;
using System.ComponentModel;
using System.Windows.Forms;
using RWeb.Infrastructure.Interface;
using Microsoft.Practices.CompositeUI;
using Infragistics.Win.UltraWinToolbars;
using Microsoft.Samples.AppUpdater;
using log4net;
using RWeb6.UI.Windows.Base;
using System.Net;
using Microsoft.Practices.CompositeUI.EventBroker;
using RWeb.AutoUpdate.Constants;
using Microsoft.Practices.CompositeUI.WinForms;
using RWeb6.FW.Persistence;
using System.Security.Cryptography;
using System.Text;
using System.Reflection;
using System.IO;

namespace RWeb.AutoUpdate
{
    public class UpgradeRootWorkItemController : WorkItemController
    {
      //I don't like this, we have declared the event topic names at Infrastructure Interface but we must put the event here???
      //Can't even put it in base class workitemcontroller. 
      //Don't understand, guess we'll be stuck with multiple event publication then...
      [EventPublication(EventTopicNames.ApplicationShuttingDown, PublicationScope.Global)]
      public event EventHandler<CancelEventArgs<Object>> ApplicationShuttingDown;

        static readonly ILog logger = LogManager.GetLogger(typeof(ModuleController));
        const string BUTTON_CHECK_UPDATE = "btnCheckUpdate";
        AppUpdater appupdater;

        public override void Run()
        {
            base.Run();
            readConfiguration();
            //extendMenu();
        }


        private void readConfiguration()
        {
            WorkItem.State["UpdateUrl"] = Properties.Settings.Default.UpdateUrl;
            WorkItem.State["AutoLoad"] = Properties.Settings.Default.AutoLoad;
            WorkItem.State["DownloadRetryAttempts"] = Properties.Settings.Default.DownloadRetryAttempts;
            WorkItem.State["ValidateAssemblies"] = Properties.Settings.Default.ValidateAssemblies;
            WorkItem.State["UserName"] = Properties.Settings.Default.UserName;
            WorkItem.State["Password"] = Properties.Settings.Default.Password;
        }

        private void extendMenu()
        {
            ButtonTool btnCheckUpdate = new ButtonTool(BUTTON_CHECK_UPDATE);
            btnCheckUpdate.SharedProps.Caption = "&Check for Updates...";
            UIExtensionSite helpMenu = WorkItem.UIExtensionSites[Constants.UIExtensionSiteNames.MenuHelpDropDown];
            helpMenu.Add<ButtonTool>(btnCheckUpdate);

            btnCheckUpdate.ToolClick += CheckForUpdates;
        }

        private const string upgradeViewID = "UpgradeView";


        //remark: make CheckForUpdates a global event?
        public void CheckForUpdates(object sender, ToolClickEventArgs e)
        {

            // windows smartpart info
            RWeb.Infrastructure.Library.UI.WindowSmartPartInfo wspi = new RWeb.Infrastructure.Library.UI.WindowSmartPartInfo();
            wspi.Title = "Pressure Explorer Update";
            wspi.MaximizeBox = false;
            wspi.Modal = true;
            wspi.Keys[RWeb.Infrastructure.Library.UI.WindowWorkspaceSetting.ShowIcon] = true;
            wspi.Keys[RWeb.Infrastructure.Library.UI.WindowWorkspaceSetting.Dock] = DockStyle.Fill;
            wspi.Keys[RWeb.Infrastructure.Library.UI.WindowWorkspaceSetting.FormBorderStyle] = FormBorderStyle.FixedDialog;
            wspi.Icon = new System.Drawing.Icon(GetType(), "Icon.Update.ico");

            if (WorkItem.SmartParts.Contains(upgradeViewID))
                WorkItem.SmartParts.Remove(WorkItem.SmartParts[upgradeViewID]);
            ShowViewInWorkspace<UpgradeView>(upgradeViewID, Constants.WorkspaceNames.ModalWindowsNoParentForm, wspi);
        }

        [EventSubscription(EventTopicNames.UpgradeWorkspaceReady, ThreadOption.UserInterface)]
        public void OnUpgradeWorkspaceReady(object sender, EventArgs eventArgs)
        {
            ZoneSmartPartInfo spi = new ZoneSmartPartInfo();
            spi.ZoneName = "Authenticate";
            ShowViewInWorkspace<Authenticate>(Constants.WorkspaceNames.UpgradeWorkspace, spi);
        }

        [EventSubscription(EventTopicNames.ServerAccessAuthorized, ThreadOption.UserInterface)]
        public void OnServerAccessAuthorized(object sender, EventArgs<ICredentials> eventArgs)
        {
            try
            {
                appupdater = new AppUpdater();
                appupdater.OnUpdateComplete += appupdater_OnUpdateComplete;
                appupdater.Downloader.Credentials = eventArgs.Data;
                appupdater.Poller.AutoStart = false;
                appupdater.Poller.DownloadOnDetection = false;
                appupdater.ChangeDetectionMode = ChangeDetectionModes.ServerManifestCheck;
                appupdater.UpdateUrl = sender.ToString();
                appupdater.AutoFileLoad = Properties.Settings.Default.AutoLoad;
                appupdater.Downloader.DownloadRetryAttempts = Properties.Settings.Default.DownloadRetryAttempts;
                appupdater.Downloader.ValidateAssemblies = Properties.Settings.Default.ValidateAssemblies;
                appupdater.ShowDefaultUI = false;
                bool updateAvailible = appupdater.CheckForUpdates();

                if (updateAvailible)
                {
                    string message = string.Format("A newer version {0} is available on the server, do you want to update?", appupdater.ServerVersionManifest.AvailableVersion);
                    DialogResult dlr = new UpdateAvailable(message, appupdater.ServerVersionManifest.UrlWhatIsNew).ShowDialog();

                    if (dlr == DialogResult.Yes)
                    {
                        appupdater.Initialize();

                        ZoneSmartPartInfo spi = new ZoneSmartPartInfo();
                        spi.ZoneName = "UpgradeProgress";
                        ShowViewInWorkspace<UpgradeProgress>(Constants.WorkspaceNames.UpgradeWorkspace, spi);

                        appupdater.DownloadUpdate();
                        appupdater.Downloader.DownloadProgressChanged += delegate(object sender2, Microsoft.Samples.AppUpdater.DownloadProgressChangedEventArgs e)
                        {
                            WorkItem.State["DownloadProgress"] = e.ProgressPercentage;
                        };
                    }
                    else
                    {
                        closeUpgradeView();
                    }
                }
                else
                {
                    MessageBox.Show("Your application is up to date.", "Infomation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    closeUpgradeView();
                }
            }
            catch (Exception ex)
            {
                ErrorDialog.ShowErrorDialog(ex, logger);
                closeUpgradeView();
            }
        }

        [EventSubscription(EventTopicNames.EditUpgradeSettings, ThreadOption.UserInterface)]
        public void OnEditUpgradeSettings(object sender, EventArgs eventArgs)
        {
            new FormEditSettings().ShowDialog();
            readConfiguration();
        }

        [EventSubscription(EventTopicNames.UpgradeProgressViewClosing, ThreadOption.UserInterface)]
        public void OnUpgradeProgressClosing(object sender, CancelEventArgs eventArgs)
        {
            appupdater.StopDownloadingUpdate();
        }

        private void appupdater_OnUpdateComplete(object sender, UpdateCompleteEventArgs e)
        {
            if (e.UpdateSucceeded)
            {
                DialogResult dlgResult = MessageBox.Show("Update Completed, The Application will now restart", "Restart", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (dlgResult == DialogResult.OK)
                {
                  CancelEventArgs<Object> ev = new CancelEventArgs<Object>(null);
                  if (ApplicationShuttingDown != null)
                  {
                    ApplicationShuttingDown(this, ev);
                  }

                  if (ev.Cancel)
                  {
                    MessageBox.Show("Restart aborted. Please save all your work, and manually restart application as soon as possible.", "Aborted", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    appupdater.StopDownloadingUpdate();
                    closeUpgradeView();
                  }
                  else
                  {
                    appupdater.RestartApp();
                  }
                }
            }
            else
            {
                MessageBox.Show(e.ErrorMessage, "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                closeUpgradeView();
            }
        }

        private void closeUpgradeView()
        {
            WorkItem.Workspaces[Constants.WorkspaceNames.ModalWindowsNoParentForm].Close(WorkItem.SmartParts[upgradeViewID]);
            Control c = (Control)WorkItem.SmartParts[upgradeViewID];
            WorkItem.SmartParts.Remove(c);
            c.Dispose();
        }

        private void saveConnectionString()
        {
            string appFoler = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
            string filePath = Path.Combine(Directory.GetParent(appFoler).FullName, @"\ConnStr.dat");
            FileStream fs = new FileStream(filePath, FileMode.Create);
            byte[] salt = Encoding.Default.GetBytes("RWeb_ConnectionString");
            string password = "1234567890";
            Rfc2898DeriveBytes key = new Rfc2898DeriveBytes(password, salt);

            RijndaelManaged algorithm = new RijndaelManaged();
            algorithm.Key = key.GetBytes(algorithm.KeySize / 8);
            algorithm.IV = key.GetBytes(algorithm.BlockSize / 8);

            CryptoStream cstream = new CryptoStream(fs, algorithm.CreateEncryptor(), CryptoStreamMode.Write);
            StreamWriter sw = new StreamWriter(cstream);
            sw.Write(SessionFactory.Instance().ConnectionString);
            sw.Flush();
            sw.Close();
            cstream.Close();


        }

    }
}
