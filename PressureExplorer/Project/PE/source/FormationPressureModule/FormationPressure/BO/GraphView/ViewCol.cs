using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;

namespace RWeb6.BO.FormationPressure.GraphView
{
    /// <summary>
    /// Represents a collection of View class.
    /// </summary>
    public class ViewCol : BindingList<View>
    {
        #region Constructors

        public ViewCol()
            : base()
        {
        }

        public ViewCol(List<View> data)
            : base(data)
        {
        }

        #endregion
    }
}
