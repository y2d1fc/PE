using System.Windows.Forms;

namespace RWeb6.UI.Windows.ChartWorkspace
{
    public interface IChart : IBindableComponent
    {
        double TopMargin { get;set;}

        // the space between bottom axis and the bottom edge in pixel
        double BottomMargin { get;set;}
        double LeftMargin { get;set;}
        double RightMargin { get;set;}
        IVerticalAxis YAxis { get;}
        bool ShowTitle { get;set;}
        int TitleFontSize { get;set;}
        bool TitleFontBold { get;set;}
        int TotalCustomHorizontalAxes { get;}
    }
}
