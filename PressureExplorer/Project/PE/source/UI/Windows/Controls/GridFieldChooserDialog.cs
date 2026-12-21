using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Infragistics.Win.UltraWinGrid;
using Infragistics.Win.UltraWinDataSource;

namespace RWeb6.UI.Windows.Controls
{
    internal partial class GridFieldChooserDialog : Form
    {
        private ColumnsCollection columns;
        private UltraDataSource gridDataSource;

        #region Constructor

        private GridFieldChooserDialog(UltraGridBase sourceGrid)
        {
            InitializeComponent();
            columnChooser.SourceGrid = sourceGrid;
            columns = sourceGrid.DisplayLayout.Bands[0].Columns;
            gridDataSource = (UltraDataSource)sourceGrid.DataSource;

            chkSelectAll.Checked = !hasHiddenColumns();

            columnChooser.SourceGrid.AfterColPosChanged += SourceGrid_AfterColPosChanged;
            chkSelectAll.CheckedChanged += chkSelectAll_CheckedChanged;
        }

        #endregion

        #region Methods

        internal static DialogResult ShowDialog(UltraGridBase sourceGrid)
        {
            using (GridFieldChooserDialog dialog = new GridFieldChooserDialog(sourceGrid))
            {
                return dialog.ShowDialog();
            }
        }

        private bool hasHiddenColumns()
        {
            foreach (UltraGridColumn column in columns)
            {
                if (column.Hidden)
                {
                    return true;
                }
            }

            return false;
        }

        private void updateSelectAllStatus()
        {
            chkSelectAll.CheckedChanged -= chkSelectAll_CheckedChanged;
            chkSelectAll.Checked = !hasHiddenColumns();
            chkSelectAll.CheckedChanged += chkSelectAll_CheckedChanged;
        }

        #endregion

        #region Event Handler

        private void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            foreach (UltraGridColumn column in columns)
            {
                column.Hidden = !chkSelectAll.Checked;
            }
        }

        private void btnDeselect_Click(object sender, EventArgs e)
        {
            //Only check if the Rows count greater than 1, because the first row (unit row) is always available
            if (gridDataSource.Rows.Count > 1)
            {
                Dictionary<UltraGridColumn, int> dictEmptyColumns = new Dictionary<UltraGridColumn, int>();

                //Start from 1 to exclude unit row
                for (int i = 1; i < gridDataSource.Rows.Count; i++)
                {
                    UltraDataRow dataRow = gridDataSource.Rows[i];

                    foreach (UltraGridColumn column in columns)
                    {
                        if (!String.IsNullOrEmpty(dataRow[column.Key].ToString()))
                            continue;

                        if (!dictEmptyColumns.ContainsKey(column))
                        {
                            dictEmptyColumns.Add(column, 1);
                            continue;
                        }

                        dictEmptyColumns[column] += 1;
                    }
                }

                foreach (UltraGridColumn column in columns)
                {
                    if (dictEmptyColumns.ContainsKey(column))
                    {
                        column.Hidden = (dictEmptyColumns[column] == gridDataSource.Rows.Count - 1);
                        continue;
                    }

                    column.Hidden = false;
                }
            }
            else
            {
                foreach (UltraGridColumn column in columns)
                {
                    column.Hidden = true;
                }
            }

            updateSelectAllStatus();
        }

        private void SourceGrid_AfterColPosChanged(object sender, AfterColPosChangedEventArgs e)
        {
            updateSelectAllStatus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            columnChooser.SourceGrid.AfterColPosChanged -= SourceGrid_AfterColPosChanged;
            DialogResult = DialogResult.OK;
        }

        #endregion
    }
}