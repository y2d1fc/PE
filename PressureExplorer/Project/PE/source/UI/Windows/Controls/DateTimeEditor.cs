using System;
using System.Collections.Generic;
using System.Text;
using Infragistics.Win.UltraWinEditors;
using RWeb.Infrastructure.SharedUI.Interface;

namespace RWeb6.UI.Windows.Controls
{
    public class DateTimeEditor : UltraDateTimeEditor, ICustomControl
    {
        /// <summary>
        /// Overrride ReadOnly property. Show/hide dropdown button based on 
        /// ReadOnly property.
        /// </summary>
        new public bool ReadOnly
        {
            get
            {
                return base.ReadOnly;
            }
            set
            {
                base.ReadOnly = value;
                if (base.ReadOnly)
                {
                    base.DropDownButtonDisplayStyle = Infragistics.Win.ButtonDisplayStyle.Never;
                }
                else
                {
                    base.DropDownButtonDisplayStyle = Infragistics.Win.ButtonDisplayStyle.Always;
                }
            }
        }
    }
}
