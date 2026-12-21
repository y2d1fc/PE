using System;

namespace RWeb6.FW.Units
{
  [Serializable()]
  public class QtyVolumePerVolume : QtyBase
  {
    #region Properties
    public double PercentValue
    {
      get
      {
        return SIValue.GetValueOrDefault() * 100;
      }
      set
      {
        SIValue = value / 100;
      }
    }

    public double PPMValue
    {
      get
      {
        return SIValue.GetValueOrDefault() * 1000000;
      }
      set
      {
        SIValue = value / 1000000;
      }
    }
    #endregion

    #region Constructors
    public QtyVolumePerVolume()
    {
    }
    #endregion
  }
}
