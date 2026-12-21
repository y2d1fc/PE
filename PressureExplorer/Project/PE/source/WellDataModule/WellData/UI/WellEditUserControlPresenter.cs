using RWeb.Infrastructure.Interface;

namespace RWeb6.UI.Windows.WellData
{
  public partial class WellEditUserControlPresenter : Presenter<IWellEditUserControl>
  {
      #region Public Methods
    /// <summary>
    /// This method is a placeholder that will be called by the view when it has been loaded.
    /// </summary>
    public override void OnViewReady()
    {
      base.OnViewReady();
    }

      /// <summary>
      /// Close the view
      /// </summary>
      public void OnCloseView()
      {
          base.CloseView();
      }

      #endregion

  }
}
