using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using System.Reflection;
using log4net;
using RWeb6.FW.License.Interface.Services;

namespace RWeb6.UI.Windows.Base
{
    /// <summary>
    /// Splash Screen
    /// </summary>
    /// Original idea from qiosdevsuite(http://www.qiosdevsuite.com/)
    public partial class SplashScreen : Form
    {
        public delegate void HideSplashScreenEventHandler();
        public delegate void ShowSplashScreenEventHandler();
        
        #region Logging
        
        private static readonly ILog logger = LogManager.GetLogger(typeof(SplashScreen));
        
        #endregion

        #region Private variables

        private static Image imgBackground;

        private static string strWebSite;
        private static string strEmail;
        private static IRWebLicenser rwebLicenser;
        private static string licenseModuleName;
        private static bool displayLicenseInfo = true;

        private static SplashScreen splashScreen;
        private static SplashScreen aboutDialog;

        private static ManualResetEvent splashScreenCreatedEvent;

        private delegate void ChangeSplashScreenDelegate(String state);

        private bool isHidden = false;

        #endregion

        #region Constructor

        private SplashScreen()
        {
            InitializeComponent();

            //lblTitle.Text = Application.ProductName;
            lblVersion.Text = Application.ProductVersion;
            //lblCopyright.Text = getCopyright();
            setSupportInfo();
            setBackground();

            //ARS-20120220
            TopMost = false;    
            

#if DEBUG
            TopMost = false;
#endif
        }

        #endregion

        #region Static Methods

        /// <summary>
        /// Configure SplashScreen
        /// </summary>
        /// <param name="background">Background image of the SplashScreen</param>
        /// <param name="supportEmail">Support email address</param>
        /// <param name="webSite">Company Website address</param>
        public static void Configure(Image background, string supportEmail, string webSite)
        {
            if (background != null && imgBackground == null)
                imgBackground = background;

            if (strEmail == null)
                strEmail = supportEmail;

            if (strWebSite == null)
                strWebSite = webSite;
        }

        /// <summary>
        /// Configure SplashScreen
        /// </summary>
        /// <param name="background">Background image of the SplashScreen</param>
        /// <param name="supportEmail">Support email address</param>
        /// <param name="webSite">Company Website address</param>
        /// <param name="displayLicenseInfo">Indicate whether license info should be displayed or not in the SplashScreen/about dialog</param>
        public static void Configure(Image background, string supportEmail, string webSite, bool displayLicenseInfo)
        {
            SplashScreen.displayLicenseInfo = displayLicenseInfo;
            Configure(background, supportEmail, webSite);
        }

        /// <summary>
        /// Show the Splash Screen as About Dialog
        /// </summary>
        public static void ShowAboutDialog()
        {
            if (aboutDialog == null)
            {
                aboutDialog = new SplashScreen();

                aboutDialog.lblStatus.Visible = false;
                aboutDialog.TopMost = false;
                aboutDialog.btnOk.Visible = true;
            }

            aboutDialog.setLicenseInfo();
            aboutDialog.Opacity = 100;
            aboutDialog.ShowDialog();
        }

        /// <summary>
        /// Changes the state of the splashscreen.
        /// </summary>
        /// <param name="state"></param>
        public static void SetSplashScreenState(string state)
        {
            if (splashScreenCreatedEvent == null) return;

            //Wait till the splasscreen is created.
            splashScreenCreatedEvent.WaitOne();

            //BeginInvoke the setSplashScreenStateMethod, this is thread-safe.
            if (splashScreen.IsHandleCreated) splashScreen.BeginInvoke(new ChangeSplashScreenDelegate(splashScreen.setSplashScreenState), state);
        }

        /// <summary>
        /// Set the License Info
        /// </summary>
        public static void SetLicenseInfo(IRWebLicenser licenser, String moduleName)
        {
            rwebLicenser = licenser;
            licenseModuleName = moduleName;
        }


        /// <summary>
        /// Starts a new thread that runs the splasscreen.
        /// </summary>
        public static void StartSplashScreen()
        {
            if (splashScreenCreatedEvent == null)
            {
                Application.Idle += Application_Idle;
                splashScreenCreatedEvent = new ManualResetEvent(false);
                ThreadPool.QueueUserWorkItem(startSplashScreen);
            }
        }

        /// <summary>
        /// Stops the splasscreen.
        /// </summary>
        public static void StopSplashScreen()
        {
            if (splashScreenCreatedEvent == null) return;

            //Wait till the splasscreen is created.
            splashScreenCreatedEvent.WaitOne();

            //BeginInvoke the actual stopSplashScreenMethod, this is thread safe.
            if (splashScreen.IsHandleCreated) splashScreen.BeginInvoke(new ChangeSplashScreenDelegate(splashScreen.stopSplashScreen), String.Empty);
        }

        //ARS-20120220
        public static SplashScreen GetCurrent()
        {
            return splashScreen;
        }


        //ARS-20120220
        public void HideSplashScreen()
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new HideSplashScreenEventHandler(HideSplashScreen));
            }
            else
            {
                //this.Close();
                isHidden = true;
                this.Hide();
            }

 
        }

        //ARS-20120220
        //ARS-20120224
        public void ShowSplashScreen()
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new ShowSplashScreenEventHandler(ShowSplashScreen));
            }
            else
            {
                //this.Close();
                //ARS-20120320
                try
                {
                    isHidden = false;
                    this.Show();
                }
                catch 
                {

                }
            }


        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Actual splashscreen start method. 
        /// </summary>
        private static void startSplashScreen(object state)
        {
            splashScreen = new SplashScreen();
            splashScreen.setLicenseInfo();
            Application.Run(splashScreen);
        }

        /// <summary>
        /// Actual splashscreen change state method.
        /// </summary>
        private void setSplashScreenState(string state)
        {
            lblStatus.Text = string.Format("Loading {0}...",state);
        }

        /// <summary>
        /// Actual splashscreen set license info method
        /// </summary>
        private void setLicenseInfo()
        {
            lblStatus.Text = String.Empty;

            if (rwebLicenser == null || !displayLicenseInfo)
            {
                pnlLicense.Visible = false;
                return;
            }

            pnlLicense.Visible = true;

            int remainingDays;

            try
            {
                remainingDays = rwebLicenser.GetRemainingDays(licenseModuleName);
            }
            catch
            {
                lblLicenseRemainingDays.Text = "Unlicensed.";
                lblLicense2.Visible = false;
                return;
            }

            if (remainingDays == 0 || remainingDays == 1)
            {
                lblLicenseRemainingDays.Text = string.Format("{0} day remaining.", remainingDays);
            }
            else 
                lblLicenseRemainingDays.Text = remainingDays > 1 ? string.Format("{0} days remaining.", remainingDays) : "License Expired.";

            if (rwebLicenser.MaxMachines > 1)
            {
                this.lblLicense2.Text = "Licensed for " + rwebLicenser.MaxMachines + " machines.";
            }

            ////ARS-20120519 ex ARS-20120430
            ////to force splash screen hide
            //if (isHidden)
            //    this.Hide();
        }

        /// <summary>
        /// Actual splashscreen stop method.
        /// </summary>
        /// <param name="state"></param>
        private void stopSplashScreen(string state)
        {
            fadeEffect();
            Close();
            splashScreenCreatedEvent = null;
        }

        private static string getCopyright()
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

        private void setBackground()
        {
            if (imgBackground != null)
                BackgroundImage = imgBackground;
            else
                logger.Info("Background image not set in Splash screen");
        }

        private void fadeEffect()
        {
            for (double i = 100.0; i >= 0.0; i -= 5.0)
            {
                Opacity = i / 100.0;
                Thread.Sleep(25);
            }
        }

        private void setSupportInfo()
        {
            if (!string.IsNullOrEmpty(strEmail))
            {
                linkEmail.Text = string.Format("{0}", strEmail);
                linkEmail.Links.Add(0, strEmail.Length, strEmail);
            }
            else
            {
                linkEmail.Text = string.Empty;
            }

            //if (string.IsNullOrEmpty(strEmail))
            //    lblSupportNote.Visible = false;

            linkSites.Text = string.Empty;

            if (!string.IsNullOrEmpty(strWebSite))
            {
                linkSites.Text =string.Format("{0}", strWebSite);
                linkSites.Links.Add(9, strWebSite.Length, strWebSite);
            }
        }

        #endregion

        #region Event Handler

        private void btnOk_Click(object sender, EventArgs e)
        {
            fadeEffect();
            DialogResult = DialogResult.OK;
        }

        private void LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            //If Splashscreen still running don't execute the code, coz will make the application hang
            if (splashScreenCreatedEvent != null)
                return;

            string target = e.Link.LinkData as string;

            if (String.IsNullOrEmpty(target)) return;

            if (target.Contains("@")) target = "mailto:" + target;
            System.Diagnostics.Process.Start(target);
        }

        private static void Application_Idle(object sender, EventArgs e)
        {
            Application.Idle -= Application_Idle;
            StopSplashScreen();
        }

        #endregion

        #region Overide Methods

        /// <summary>
        /// Handles the OnLoad of the splashscreen. When this is called the window and its handle exists.
        /// </summary>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            //Notify that the actual splasscreen is created, other methods may run now.
            if(splashScreenCreatedEvent!=null)splashScreenCreatedEvent.Set();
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

        #endregion

        //ARS-2012030519 ex ARS-20120430
        /// <summary>
        /// force this screen to hide when login
        /// because now PE using rweb login form, so this screen is not aware that
        /// any screen is already showed
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SplashScreen_Shown(object sender, EventArgs e)
        {
            if (isHidden)
                this.Hide();
        }
    }
}
