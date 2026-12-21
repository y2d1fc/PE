using System;
using RWeb6.FW.Persistence;

namespace RWeb6.FW.Administration
{
  public class Admin : BOBaseGuid
  {
    #region Fields
    private string siteName;
    private string siteDescription;
    private int dBVersionMajor;
    private int dBVersionMinor;
    private int dBVersionBuild;
    private bool formationThicknessTVT;
    private int reportPeriod;
    private double rexVer;
    #endregion

    #region Properties
    public string SiteName
    {
      get
      {
        return siteName;
      }
      set
      {
        siteName = value;
      }
    }

    public string SiteDescription
    {
      get
      {
        return siteDescription;
      }
      set
      {
        siteDescription = value;
      }
    }

    public int DBVersionMajor
    {
      get
      {
        return dBVersionMajor;
      }
      set
      {
        dBVersionMajor = value;
      }
    }

    public int DBVersionMinor
    {
      get
      {
        return dBVersionMinor;
      }
      set
      {
        dBVersionMinor = value;
      }
    }

    public int DBVersionBuild
    {
      get
      {
        return dBVersionBuild;
      }
      set
      {
        dBVersionBuild = value;
      }
    }

    public bool FormationThicknessTVT
    {
      get
      {
        return formationThicknessTVT;
      }
      set
      {
        formationThicknessTVT = value;
      }
    }

    public int ReportPeriod
    {
      get
      {
        return reportPeriod;
      }
      set
      {
        reportPeriod = value;
      }
    }

    public double RexVer
    {
      get
      {
        return rexVer;
      }
      set
      {
        rexVer = value;
      }
    }


    #endregion

  }
}
