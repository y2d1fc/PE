using RWeb6.BO.WellData;

namespace RWeb6.UI.Windows.WellData
{
  public interface IProjectEditUserControl
  {
      Project Project { get; set; }
      bool IsReadOnly { get; set; }

      void DataBind();
      void New();
      void Save();
      void Cancel();
      void Delete();
  }

}
