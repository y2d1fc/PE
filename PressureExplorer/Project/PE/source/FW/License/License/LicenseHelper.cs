using System;
using System.ComponentModel;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Security;
using System.Security.Permissions;

//AS-20140612 Remove DeployLX
using DeployLX.Licensing.Nlm.v4;
using DeployLX.Licensing.v4;

/// <summary>
/// Helper class to quickly add licensing to your project. 
/// </summary>
internal class LicenseHelper : IDisposable
{
    #region Variables

    /// <summary>
    /// Instance of SecureLicense being used by the application
    /// </summary>
    private SecureLicense _license;
    private NetworkLicenseClientMonitor _monitor;

    /// <summary>
    /// Last caught exception.
    /// </summary>
    private NoLicenseException _lastError;

    /// <summary>
    /// Location of .lic file.
    /// </summary>
    private string licenseDirectory;

    #endregion

    #region Constructor

    public LicenseHelper()
    {
        //AS-20140612 Remove DeployLX
        SecureLicenseManager.DelayedValidationFailed += new LicenseEventHandler(OnValidationFailed);
    }

    public LicenseHelper(string licenseDirectory)
        : this()
    {
        this.licenseDirectory = licenseDirectory;
    }

    #endregion

    public int DaysRemaining
    {
        get 
        {
            try
            {
                return (int) this._license.GetTimeMonitor().TimeRemaining.TotalDays;
            } 
            catch 
            {
                return 0;
            }
        }
    }

    /// <summary>
    /// Make sure all license resources are disposed and any pending data is persisted.
    /// </summary>
    void IDisposable.Dispose()
    {
        if (_license != null)
            _license.Dispose();
        _license = null;
    }

    /// <summary>
    /// Gets a value that indicates if the current license is for a trial edition.
    /// </summary>
    public bool IsTrial
    {
        get
        {
            if (!Check(false))
                return false;
            return _license.IsTrial;
        }
    }

    /// <summary>
    /// Gets a value that indicates if the current license has an Activation limit and it has
    /// been activated.
    /// </summary>
    public bool IsActivated
    {
        get
        {
            if (!Check(false))
                return false;
            return _license.IsActivated;
        }
    }

    /// <summary>
    /// Gets a value that indicates if the current license has an Activation limit.
    /// </summary>
    public bool HasActivation
    {
        get
        {
            if (!Check(false))
                return false;
            return _license.IsActivation;
        }
    }


    /// <summary>
    /// Gets a value that indicates if the license has been checked out.
    /// </summary>
    public bool IsCheckedOut
    {
        get
        {
            if (!Check(false))
                return false;

            if (_monitor != null)
                return _monitor.Limit.CheckedOutUntil > DateTime.MinValue;

            return false;
        }
    }

    public int MaxMachines
    {
        get
        {
            return 1; // _license.GetUseMonitor().UseCount;
        }
    }

    /// <summary>
    /// Gets a reference to the last license validation error.
    /// </summary>
    public NoLicenseException LastError { get { return _lastError; } }

    ///<summary>
    ///	Check for a valid license but don't throw any exceptions if a license cannot be found.
    ///</summary>
    ///<param name = "silent">Indicates if DeployLX should validate without showing any forms to the user.</param>
    ///<returns>Returns true if a valid license was found, otherwise false.</returns>
    public bool Check(bool silent)
    {
        try
        {
            Required(silent);
            return true;
        }
        catch (NoLicenseException)
        {
            return false;
        }
    }

    ///<summary>
    ///	Asks DeployLX to assert that the application has a valid license.
    ///</summary>
    ///<exception cref = "DeployLX.Licensing.v4.NoLicenseException">Thrown when a valid license could not be obtained. See exception ValidationRecords for details.</exception>
    public void Required() { Required(false); }

    ///<summary>
    ///	Asks DeployLX to assert that the application has a valid license.
    ///</summary>
    ///<exception cref = "DeployLX.Licensing.v4.NoLicenseException">Thrown when a valid license could not be obtained. See exception ValidationRecords for details.</exception>
    ///<param name = "silent">Indicates if DeployLX should validate without showing any forms to the user.</param>
    public void Required(bool silent)
    {
        try
        {
            if (_license != null)
                _license.Dispose();

            LicenseValidationRequestInfo info = new LicenseValidationRequestInfo();
            info.DontShowForms = silent;
            if (this.licenseDirectory != null)
            {
                info.AddSearchPath(licenseDirectory); // RWeb6.FW.Administration.RWebSettings.CommonAppDataPath);
            }

#if DEBUG
            // See http://xheo.com/knowledge-base/deploylx/licensing/enabling-developer-mode
            info.DeveloperMode = true;

            // See http://xheo.com/knowledge-base/deploylx/licensing/how-to-testing-license-time-or-subscription-limits
            // info.TestDate = DateTime.UtcNow.AddDays( 30 );
#endif

            this._license = SecureLicenseManager.Validate(this, null, info);
            _lastError = null;

            GetNetworkMonitor();
        }
        catch (NoLicenseException ex)
        {
            _lastError = ex;
            RecordLicenseError(ex);
            throw;
        }
    }

    private void GetNetworkMonitor()
    {
        NetworkLicenseClientLimit network = _license.Limits[typeof(NetworkLicenseClientLimit)] as NetworkLicenseClientLimit;
        if (network != null)
        {
            _monitor = network.GetMonitor(null);
            _monitor.LostLicense += OnLostLicense;
        }
    }


    void OnValidationFailed(object sender, LicenseEventArgs e)
    {
        NetworkLicenseClientLimit network = e.License.Limits[typeof(NetworkLicenseClientLimit)] as NetworkLicenseClientLimit;
        if (network != null)
        {
            MessageBoxEx.Show("Network license could not be acquired. The application will shut down.",
                               "License Validation Failed",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
        }
        else
        {
            MessageBoxEx.Show("Could not acquire a license. The application will shut down.",
                               "License Validation Failed",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
        }

        Application.Exit();
    }

    private void OnLostLicense(object sender, NetworkLicenseClientEventArgs e)
    {
        switch (e.ErrorId)
        {
            case "M_ClientReleasedLicense":
                // Expected when the application shuts down
                return;
            default:

                MessageBoxEx.Show("Network license lost. Application will be shut down.", "License Lost");
                break;
        }

        Application.Exit();
    }

    /// <summary>
    /// Called when a valid license could not be found when calling <see cref="Required"/> or <see cref="Check"/>.
    /// </summary>
    /// <param name="ex">Exception reported by DeployLX.</param>
    public void RecordLicenseError(NoLicenseException ex)
    {
//#warning Log license validation errors.
    }

    /// <summary>
    /// 	Gets a string representation of the license ownership data.
    /// </summary>
    public string GetLicenseInfo()
    {
        StringBuilder info = new StringBuilder();

        // Check for a license but don't prompt the user if the license hasn't been registered yet.
        if (!Check(true))
            return "Not licensed.";

        info.AppendLine(_license.Type);

        if (_license.Username != null)
            info.AppendLine(_license.Username);

        if (_license.Organization != null)
            info.AppendLine(_license.Organization);

        if (_license.IsUnlocked)
            info.AppendLine(_license.SerialNumber);

        if (_license.IsActivation && !_license.IsActivated)
            info.AppendLine("Not Activated");

        return info.ToString();
    }

    /// <summary>
    /// Activates the license on the current machine.
    /// </summary>
    /// <returns>
    /// Returns true if the license was activated, otherwise false.
    /// </returns>
    public bool Activate()
    {
        // Hardware Locking and the Activation Process
        // http://xheo.com/docs/dlxl/4/html/developers%20guide/licensing%20basics/hardware%20locking%20and%20the%20activation%20process.html


        if (!Check(false))
            return false;

        ActivationLimit activation = _license.Limits[typeof(ActivationLimit)] as ActivationLimit;
        if (activation == null)
            return false;

        if (activation.HasActivated)
            return true;

        try
        {
            LicenseValidationRequestInfo info = new LicenseValidationRequestInfo();
#if DEBUG
            // See http://xheo.com/knowledge-base/deploylx/licensing/enabling-developer-mode
            info.DeveloperMode = true;
#endif

            SecureLicense newLicense = SecureLicenseManager.ShowForm(activation, null, this, null, info, null);
            if (newLicense != null && newLicense != _license)
            {
                if (_license != null)
                    _license.Dispose();
                _license = newLicense;
                GetNetworkMonitor();
            }

            return true;
        }
        catch (SecureLicenseException)
        {
            // TODO: Decide how to handle failures here. Might parse exception or just
            // ignore and assume DeployLX error reporting to user was enough.
        }

        return false;
    }

    /// <summary>
    /// Deactivates the license from the current machine.
    /// </summary>
    /// <returns>
    /// Returns true if the license was deacivated, otherwise false.
    /// </returns>
    public bool Deactivate()
    {
        if (_license == null)
            return false;

        LicenseValidationRequestInfo info = new LicenseValidationRequestInfo();
#if DEBUG
        // See http://xheo.com/knowledge-base/deploylx/licensing/enabling-developer-mode
        info.DeveloperMode = true;
#endif

        return SecureLicenseManager.Deactivate(_license, this, null, info);
    }

    /// <summary>
    /// Shows the registration form to the user so they can enter a new serial number. Might be used
    /// to upgrade to a better edition or fix a wrongly entered serial number.
    /// </summary>
    /// <returns>
    /// Returns true if the registration unlocked a new license, otherwise false.
    /// </returns>
    public bool ReShowRegistrationForm()
    {
        // Need to validate the license first. 
        if (_license == null)
            return false;

        LicenseValidationRequestInfo info = new LicenseValidationRequestInfo();

#if DEBUG
        // See http://xheo.com/knowledge-base/deploylx/licensing/enabling-developer-mode
        info.DeveloperMode = true;
#endif

        SecureLicense newLicense = _license.ShowRegistrationForm(this, null, info);
        if (newLicense != null && newLicense != _license)
        {
            _license.Dispose();
            _license = newLicense;
            GetNetworkMonitor();
            return true;
        }


        return false;
    }

    public bool Checkout()
    {
        if (_license == null && _monitor != null)
            return false;

        _monitor.Checkout();

        return _monitor.Limit.CheckedOutUntil > DateTime.MinValue;
    }

    public bool Checkin()
    {
        if (_license == null && _monitor != null)
            return false;

        _monitor.Checkin();

        return _monitor.Limit.CheckedOutUntil == DateTime.MinValue;
    }
}