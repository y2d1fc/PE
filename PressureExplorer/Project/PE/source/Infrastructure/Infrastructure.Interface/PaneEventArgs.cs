using System;

namespace RWeb.Infrastructure.Interface
{
  public class PaneEventArgs : EventArgs
  {
    private string paneName;

    public string PaneName
    {
      get { return paneName; }
      set { paneName = value; }
    }
  }
}
