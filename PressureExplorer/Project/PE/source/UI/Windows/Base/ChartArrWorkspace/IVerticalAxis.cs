using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace RWeb6.UI.Windows.ChartWorkspace
{
    public interface IVerticalAxis : INotifyPropertyChanged, IBindableComponent
    {
        double Maximum { get;set;}
        double Minimum { get;set;}
        double Increment { get;set;}
        int MinorTickCount { get;set;}

        DashStyle MajorGridLinesStyle { get;set;}
        Color MajorGridLinesColor { get;set;}
        bool MajorGridLinesVisible { get;set;}

        Color MinorGridLinesColor { get;set;}
        DashStyle MinorGridLinesStyle { get;set;}
        bool MinorGridLinesVisible { get;set;}

        string TitleText { get;set;}
        Font TitleFont { get;set;}  //ARS-Task18    ..must be changed into XYChartFont?
        Color TitleColor { get;set;}

        void HideAxis();
        void ShowAxis();
    }
}
