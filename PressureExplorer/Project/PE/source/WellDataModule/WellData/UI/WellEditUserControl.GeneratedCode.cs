using Microsoft.Practices.CompositeUI.SmartParts;
using Microsoft.Practices.ObjectBuilder;

namespace RWeb6.UI.Windows.WellData
{
  [SmartPart]
  public partial class WellEditUserControl
  {
    /// <summary>
    /// Sets the presenter. The dependency injection system will automatically
    /// create a new presenter for you.
    /// </summary>
    [CreateNew]
    public WellEditUserControlPresenter Presenter
    {
      set
      {
        _presenter = value;
        _presenter.View = this;
      }
    }
  }
}
