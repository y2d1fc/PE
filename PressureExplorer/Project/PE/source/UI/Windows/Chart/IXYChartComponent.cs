using System;
using Infragistics.Win.UltraWinToolbars;
using System.Windows.Forms;

namespace RWeb6.UI.Windows.Chart
{
    /// <summary>
    ///  a common interface for components of xychart
    /// </summary>
    public interface IXYChartComponent
    {
        /// <summary>
        /// the name of that chart component
        /// </summary>
        string DisplayName { get;}

        /// <summary>
        ///  Gets the value indicating whether the component is selectable by clicking on it..
        /// </summary>
        bool Selectable { get;}

        /// <summary>
        /// this property should only be changed by the xychart!!
        /// otherwise the chart component will not in the selectionComponents collection of xychart
        /// <remarks> if the chart component is not selectable, this property should always return false</remarks>
        /// </summary>
        bool Selected { get;set;} //TODO: how to use polymophism by defining an interface, but only for internal use??

        /// <summary>
        /// The context menu items of this component
        /// </summary>
        /// <returns></returns>
        ToolBase[] GetContextMenuItems();

        /// <summary>
        /// the Chart of this component
        /// </summary>
        XYChart Chart { get;}

        /// <summary>
        /// Gets the value indicating whether the component is draggable
        /// </summary>
        bool Draggable { get;}
        
        /// <summary>
        /// The left boundary of the component
        /// </summary>
        double Left { get;set;}

        /// <summary>
        /// The top boundary of the component
        /// </summary>
        double Top { get;set;}

        bool Visible { get;}

        /// <summary>
        /// Display Properties Dialog
        /// </summary>
        DialogResult ShowPropertiesDialog();
    }
}
