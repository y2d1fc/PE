using System.Windows.Forms;
using Infragistics.Win.UltraWinGrid;
using System.Reflection;
using System.ComponentModel;
using RWeb6.FW.Units;
using System;
using Infragistics.Win;

namespace RWeb6.UI.Windows.Base
{
	/// <summary>
	/// Contains common method that ussually used in the Form.
	/// </summary>
	public static class FormUtility
	{

        /// <summary>
        /// Perform some common action when KeyUp event occur in the UltraGrid.
        /// Currently only perform action for 'Enter' and 'Space' key.
        /// </summary>
        /// <param name="grid"></param>
        /// <param name="key"></param>
        public static void UltraGridKeyUpPerformAction(UltraGrid grid, Keys key)
        {
            switch (key)
            {
                case Keys.Enter:
                    if (grid.ActiveCell != null && grid.ActiveCell.CanEnterEditMode && !grid.ActiveCell.IsInEditMode)
                    {
                        grid.PerformAction(UltraGridAction.EnterEditMode);
                    }
                    else
                    {
                        if (grid.ActiveRow != null && grid.ActiveRow.Index != (grid.Rows.Count - 1) && grid.PerformAction(UltraGridAction.BelowCell))
                            grid.PerformAction(UltraGridAction.EnterEditMode);
                        else
                            grid.PerformAction(UltraGridAction.ExitEditMode);

                        if (grid.ActiveRow != null && grid.ActiveRow.IsAddRow)
                        {
                            grid.PerformAction(UltraGridAction.CommitRow);
                        }
                    }
                    break;
                case Keys.Space:
                    if (grid.ActiveCell != null && grid.ActiveCell.CanEnterEditMode && !grid.ActiveCell.IsInEditMode)
                    {
                        CheckEditor chkEditor = grid.ActiveCell.EditorResolved as CheckEditor;
                        if (chkEditor != null)
                        {
                            grid.PerformAction(UltraGridAction.EnterEditMode);
                            chkEditor.CheckState = (chkEditor.CheckState == CheckState.Checked) ? CheckState.Unchecked : CheckState.Checked;
                        }
                    }
                    break;
            }
        }

	    /// <summary>
        /// Get DisplayName attribute value from PropertyInfo object
        /// </summary>
        /// <param name="pInfo"></param>
        /// <returns></returns>
        public static string GetDisplayName(PropertyInfo pInfo)
        {
            object[] displayNameAttrs = pInfo.GetCustomAttributes(typeof(DisplayNameAttribute), false);
            return displayNameAttrs != null && displayNameAttrs.Length > 0 ? ((DisplayNameAttribute) displayNameAttrs[0]).DisplayName : null;
        }

	    /// <summary>
        /// Validate a TextBox that bind to a QtyBase Field.  
        /// </summary>
        /// <param name="textBox">TextBox object that have binding to a QtyBase Field</param>
        public static void ValidateQtyBaseValue(Control control)
        {
            double value;

            Binding binding = control.DataBindings[0];
            BindingSource bindingSource = (BindingSource)control.DataBindings[0].DataSource;

            if (double.TryParse(control.Text.Trim(), out value))
            {
                PropertyInfo propInfo = bindingSource.DataSource.GetType().GetProperty(binding.BindingMemberInfo.BindingField);
                QtyBase qtyBaseProp = (QtyBase)propInfo.GetValue(bindingSource.DataSource, null);
                //qtyBaseProp.SetValue(value);
                if (qtyBaseProp != null) 
                    qtyBaseProp.SetValue(value);
            }

            bindingSource.ResetCurrentItem();
        }

        /// <summary>
        /// Check whether a Property in a Class is browsable.
        /// </summary>
        /// <param name="property"></param>
        /// <returns></returns>
        public static bool IsPropertyBrowsable(PropertyInfo property)
        {
            BrowsableAttribute[] browsables = (BrowsableAttribute[])property.GetCustomAttributes(typeof(BrowsableAttribute), false);
            return browsables.Length <= 0 || browsables[0].Browsable;
        }
	}
}
