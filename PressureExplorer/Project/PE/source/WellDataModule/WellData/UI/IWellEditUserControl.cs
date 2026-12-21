using RWeb.WellData.Interface;
using Infragistics.Win.Misc;

namespace RWeb6.UI.Windows.WellData
{
    public interface IWellEditUserControl
    {
        //  UltraButton AddWellButton
        //{
        //  get;
        //}

        //  UltraButton DeleteWellButton
        //{
        //  get;
        //}

        UltraButton SaveWellButton
        {
            get;
        }

        IWell SelectedWell
        {
            get;
        }
    }
}
