using System.Windows.Forms;
using Microsoft.Practices.CompositeUI;
using System.Drawing;

namespace RWeb.Infrastructure.SharedUI.Interface.Services
{
    public interface INavigationService
    {
        WorkItem RootWorkItem { get; set;}
        T Register<T>(string title, Bitmap image) where T : UserControl, INavigationSmartPart;
        void Show(string title);
    }
}
