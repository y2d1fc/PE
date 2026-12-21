using System;
using Steema.TeeChart.Drawing;

namespace RWeb6.UI.Windows.Chart
{

    // TODO: after moving the logic to BO, this interface should be deleted......
    public interface IHasAnnotation
    {
        /// <summary>
        /// Gets the position of the anchor for the annotation 
        /// the annoatation will move along with the anchor point
        /// </summary>
        /// <returns></returns>
        PointDouble GetAnnotationAnchorPos();

        /// <summary>
        /// Gets the position of the Annotation of this object
        /// </summary>
        /// <returns></returns>
        PointDouble GetAnnotationPos();

    }
}
