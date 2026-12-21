using Microsoft.Practices.CompositeUI.SmartParts;
using Microsoft.Practices.ObjectBuilder;

namespace RWeb6.UI.Windows.WellData
{
  [SmartPart]
  public partial class ProjectEditUserControl
  {
    /// <summary>
    /// Sets the presenter. The dependency injection system will automatically
    /// create a new presenter for you.
    /// </summary>
    [CreateNew]
    public ProjectEditUserControlPresenter Presenter
    {
      set
      {
        _presenter = value;
        _presenter.View = this;
      }
    }
  }
}
