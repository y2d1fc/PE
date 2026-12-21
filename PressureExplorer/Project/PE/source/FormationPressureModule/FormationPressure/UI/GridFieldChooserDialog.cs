using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Infragistics.Win.UltraWinGrid;
using Infragistics.Win.UltraWinDataSource;
using System.Collections;

namespace RWeb6.UI.Windows.FormationPressure
{
    

    internal partial class GridFieldChooserDialog : Form
    {
        private const string sCOMMENTS = "COMMENTS"; // "Comments";
        private const string sFINALSHUTINPRESS = "FINAL SHUT IN PRESS"; // "Final Shut in Press";
        private const string sFORMATION = "FORMATION"; //"Formation";
        private const string sINITIALFORMATIONEMW = "INITIAL FORMATION EMW"; // "Initial Formation EMW";
        private const string sINITIALSHUTINPRESS = "INITIAL SHUT IN PRESS"; //"Initial Shut In Press";
        private const string sMOBILITY = "MOBILITY"; // "Mobility";
        private const string sDEPTHMD = "DEPTH MD"; // "Depth MD";
        private const string sDEPTHTVD = "DEPTH TVD"; // "Depth TVD";
        private const string sPRETESTNUMBER = "PRETEST NUMBER"; // "Pretest Number";
        private const string sSETTIME = "SET TIME"; // "Set Time";
        private const string sPRETESTRESULT = "PRETEST RESULT";


        private const string sHYDROSTATICBEFOREPSIA = "HYDROSTATIC BEFORE PSIA";
        private const string sDRAWDOWNVOLUME = "DRAW DOWN VOLUME"; 
        private const string sHYDROSTATICAFTERPSIA = "HYDROSTATIC AFTER PSIA";
        private const string s6SECSLOPE = "6 SEC SLOPE"; // "6 Sec Slope";
        private const string sANNUALPRESSUREBEFORE = "ANNUAL PRESSURE BEFORE"; //"Annual Pressure Before";
        private const string sANNUALPRESSUREAFTER = "ANNUAL PRESSURE AFTER"; //"Annual Pressure After"; 
        private const string sCURCULATIONRATE = "CIRCULATION RATE"; //"Circulation Rate";
        private const string sMUDWIGHT = "MUD WEIGHT"; //"Mud Weight";
        private const string sFINALTEMPERATURE = "FINAL TEMPERATURE"; // "Final Temperature";
        private const string sINITIALDRAWDOWNPRESSURE = "INITIAL DRAWDOWN PRESSURE"; //"Initial DrawDown Pressure";
        private const string sNUMBERBESTTEST = "NUMBER BEST TEST"; //"Number Best Test";
        private const string sPRETESTDURATION1 = "PRETEST DURATION 1"; //"Pretest Duration 1"; 
        private const string sPRETESTDURATION2 = "PRETEST DURATION 2"; //"Pretest Duration 2";
        private const string sPRETESTRATE1 = "PRETEST RATE 1"; //"Pretest Rate 1";
        private const string sPRETESTRATE2 = "PRETEST RATE 2"; //"Pretest Rate 2";
        private const string sPRETESTVOL1 = "PRETEST VOL 1"; //"Pretest Vol 1";
        private const string sPRETESTVOL2 = "PRETEST VOL 2"; //"Pretest Vol 2";
        private const string sPROBEORIENTATION = "PROBE ORIENTATION"; //"Probe Orientation";
        private const string sPUMPSTATUS = "PUMP STATUS"; //"Pump Status";
        private const string sQUALITYBITBESTTEST = "QUALITY BIT BEST TEST"; //"Quality Bit Best Test";
        private const string sREPEATDRAWDOWNPRESSURE1 = "REPEAT DRAW DOWN PRESSURE 1"; //"Repeat Draw Down Pressure 1";
        private const string sREPEATDRAWDOWNPRESSURE2 = "REPEAT DRAW DOWN PRESSURE 2"; //"Repeat Draw Down Pressure 2";
        private const string sREPEATFORMATIONEMW1 = "REPEAT FORMATION EMW 1"; //"Repeat Formation EMW 1";
        private const string sREPEATFORMATIONEMW2 = "REPEAT FORMATION EMW 2"; //"Repeat Formation EMW 2";
        private const string sREPEATFORMATIONPRESSURE1 = "REPEAT FORMATION PRESSURE 1"; // "Repeate Formation Pressure 1";
        private const string sREPEATFORMATIONPRESSURE2 = "REPEAT FORMATION PRESSURE 2"; // "Repeate Formation Pressure 2";
        private const string sTESTTYPE = "TEST TYPE"; //"Test Type";
        private const string sTESTTYPEREMARK = "TEST TYPE REMARK"; //"Test Type Remark"; 
        private const string sRESULTREMARK = "RESULT REMARK"; //"Result Remark";
        private const string sTIMESINCEDRILLED = "TIME SINCE DRILLED"; //"Time Since Drilled"; 
        private const string sTOTALTESTTIME = "TOTAL TEST TIME"; //"Total Test Time";
        private const string sWELLDEVIATION = "WELL DEVIATION"; //"Well Deviation"; 

        private ColumnsCollection columns;
        private UltraDataSource gridDataSource;

        #region Constructor


        public static void SortArrayList(ArrayList data, ArrayList order)
        {
            ArrayList result = new ArrayList();

            // Ambil data sesuai urutan yang didefinisikan
            for (int i = 0; i < order.Count; i++)
            {
                if (data.Contains(order[i]))
                {
                    result.Add(order[i]);
                }
            }

            // Tambahkan data yang tidak ada dalam daftar urutan
            for (int i = 0; i < data.Count; i++)
            {
                if (!result.Contains(data[i]))
                {
                    result.Add(data[i]);
                }
            }

            // Salin kembali ke ArrayList asli
            data.Clear();

            for (int i = 0; i < result.Count; i++)
            {
                data.Add(result[i]);
            }
        }
        
        //private ColumnsCollection SortColumnsAscending(
        //ColumnsCollection columns)
        //{
        //    ArrayList list = new ArrayList();

        //    // Copy columns ke ArrayList
        //    foreach (UltraGridColumn col in columns)
        //    {
        //        list.Add(col);
        //    }

        //    // Sorting
        //    list.Sort(new ColumnComparer());

        //    // Set ulang kolom behaviour (bold, italic and normal)
        //    for (int i = 0; i < list.Count; i++)
        //    {
        //        UltraGridColumn col = (UltraGridColumn)list[i];
        //        if (col.Header.Caption.ToUpper() == sCOMMENTS || col.Header.Caption.ToUpper() == sFINALSHUTINPRESS || col.Header.Caption.ToUpper() == sFORMATION || col.Header.Caption.ToUpper()  == sINITIALFORMATIONEMW || col.Header.Caption.ToUpper() == sINITIALSHUTINPRESS || col.Header.Caption.ToUpper()  == sMOBILITY || col.Header.Caption.ToUpper() == sDEPTHMD || col.Header.Caption.ToUpper() == sDEPTHTVD || col.Header.Caption.ToUpper()  == sPRETESTNUMBER || col.Header.Caption.ToUpper() == sSETTIME)
        //        {
        //            col.Header.Appearance.FontData.Bold = Infragistics.Win.DefaultableBoolean.True;
        //        }
        //        else if (col.Header.Caption.ToUpper() == s6SECSLOPE || col.Header.Caption.ToUpper() == sANNUALPRESSUREBEFORE || col.Header.Caption.ToUpper() == sANNUALPRESSUREAFTER || col.Header.Caption.ToUpper() == sCURCULATIONRATE || col.Header.Caption.ToUpper() == sMUDWIGHT  || col.Header.Caption.ToUpper() == sFINALTEMPERATURE || col.Header.Caption.ToUpper() == sINITIALDRAWDOWNPRESSURE || col.Header.Caption.ToUpper() == sNUMBERBESTTEST || col.Header.Caption.ToUpper() == sPRETESTDURATION1 || col.Header.Caption.ToUpper() == sPRETESTDURATION2 
        //            || col.Header.Caption.ToUpper() == sPRETESTRATE1 || col.Header.Caption.ToUpper() == sPRETESTRATE2 || col.Header.Caption.ToUpper() == sPRETESTVOL1 || col.Header.Caption.ToUpper() == sPRETESTVOL2 || col.Header.Caption.ToUpper() == sPROBEORIENTATION || col.Header.Caption.ToUpper() == sPUMPSTATUS || col.Header.Caption.ToUpper() == sQUALITYBITBESTTEST || col.Header.Caption.ToUpper() == sREPEATDRAWDOWNPRESSURE1 || col.Header.Caption.ToUpper() == sREPEATDRAWDOWNPRESSURE2 || col.Header.Caption.ToUpper() == sREPEATFORMATIONEMW1 
        //            || col.Header.Caption.ToUpper() == sREPEATFORMATIONEMW2 || col.Header.Caption.ToUpper() == sREPEATFORMATIONPRESSURE1 || col.Header.Caption.ToUpper() == sREPEATFORMATIONPRESSURE2   || col.Header.Caption.ToUpper() == sTESTTYPE || col.Header.Caption.ToUpper() == sTESTTYPEREMARK || col.Header.Caption.ToUpper() == sRESULTREMARK || col.Header.Caption.ToUpper() == sTIMESINCEDRILLED || col.Header.Caption.ToUpper() == sTOTALTESTTIME || col.Header.Caption.ToUpper() == sWELLDEVIATION) 
        //        {
        //            col.Header.Appearance.FontData.Italic = Infragistics.Win.DefaultableBoolean.True;
        //        }
        //        col.Header.VisiblePosition = i;
        //    }

        //    // Return collection yang sudah terurut
        //    return columns;
        //}

        private GridFieldChooserDialog(UltraGridBase sourceGrid)
        {
            InitializeComponent();
            columnChooser.SourceGrid = sourceGrid;
            //string a = sourceGrid.DisplayLayout.Bands[0].Columns[0].ToString(); 

            ColumnsCollection columnsOriginal = sourceGrid.DisplayLayout.Bands[0].Columns;
            columns = columnsOriginal;

            // Set ulang kolom behaviour (bold, italic and normal)
            for (int i = 0; i < columns.Count; i++)
            {
                UltraGridColumn col = (UltraGridColumn)columns[i];
                if (col.Header.Caption.ToUpper() == sCOMMENTS || col.Header.Caption.ToUpper() == sFINALSHUTINPRESS || col.Header.Caption.ToUpper() == sFORMATION || col.Header.Caption.ToUpper() == sINITIALFORMATIONEMW || col.Header.Caption.ToUpper() == sINITIALSHUTINPRESS || col.Header.Caption.ToUpper() == sMOBILITY || col.Header.Caption.ToUpper() == sDEPTHMD || col.Header.Caption.ToUpper() == sDEPTHTVD || col.Header.Caption.ToUpper() == sPRETESTNUMBER || col.Header.Caption.ToUpper() == sSETTIME)
                {
                    col.Header.Appearance.FontData.Bold = Infragistics.Win.DefaultableBoolean.True;
                }
                else if (col.Header.Caption.ToUpper() == s6SECSLOPE || col.Header.Caption.ToUpper() == sANNUALPRESSUREBEFORE || col.Header.Caption.ToUpper() == sANNUALPRESSUREAFTER || col.Header.Caption.ToUpper() == sCURCULATIONRATE || col.Header.Caption.ToUpper() == sMUDWIGHT || col.Header.Caption.ToUpper() == sFINALTEMPERATURE || col.Header.Caption.ToUpper() == sINITIALDRAWDOWNPRESSURE || col.Header.Caption.ToUpper() == sNUMBERBESTTEST || col.Header.Caption.ToUpper() == sPRETESTDURATION1 || col.Header.Caption.ToUpper() == sPRETESTDURATION2
                    || col.Header.Caption.ToUpper() == sPRETESTRATE1 || col.Header.Caption.ToUpper() == sPRETESTRATE2 || col.Header.Caption.ToUpper() == sPRETESTVOL1 || col.Header.Caption.ToUpper() == sPRETESTVOL2 || col.Header.Caption.ToUpper() == sPROBEORIENTATION || col.Header.Caption.ToUpper() == sPUMPSTATUS || col.Header.Caption.ToUpper() == sQUALITYBITBESTTEST || col.Header.Caption.ToUpper() == sREPEATDRAWDOWNPRESSURE1 || col.Header.Caption.ToUpper() == sREPEATDRAWDOWNPRESSURE2 || col.Header.Caption.ToUpper() == sREPEATFORMATIONEMW1
                    || col.Header.Caption.ToUpper() == sREPEATFORMATIONEMW2 || col.Header.Caption.ToUpper() == sREPEATFORMATIONPRESSURE1 || col.Header.Caption.ToUpper() == sREPEATFORMATIONPRESSURE2 || col.Header.Caption.ToUpper() == sTESTTYPE || col.Header.Caption.ToUpper() == sTESTTYPEREMARK || col.Header.Caption.ToUpper() == sRESULTREMARK || col.Header.Caption.ToUpper() == sTIMESINCEDRILLED || col.Header.Caption.ToUpper() == sTOTALTESTTIME || col.Header.Caption.ToUpper() == sWELLDEVIATION)
                {
                    col.Header.Appearance.FontData.Italic = Infragistics.Win.DefaultableBoolean.True;
                }
            }

            //columns = SortColumnsAscending(columnsOriginal);
            ////columns = sourceGrid.DisplayLayout.Bands[0].Columns;
            
            gridDataSource = (UltraDataSource)sourceGrid.DataSource;
            setInitialCheckBoxStatus();

            columnChooser.SourceGrid.AfterColPosChanged += SourceGrid_AfterColPosChanged;
            chkSelectAll.CheckedChanged += chkSelectAll_CheckedChanged;
            chkShowUnselected.CheckedChanged += chkShowUnselected_CheckedChanged;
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

        /// <summary>
        /// Set initial status for Select All and Show Unselected Columns checkboxs
        /// </summary>
        private void setInitialCheckBoxStatus()
        {
            foreach (UltraGridColumn column in columns)
            {
                //prevent the user from hiding or unhiding the freeze column
                if (column.Header.Fixed)
                    column.ExcludeFromColumnChooser = ExcludeFromColumnChooser.True;

                if (chkSelectAll.Checked)
                    chkSelectAll.Checked = !column.Hidden;

                if (chkShowUnselected.Checked)
                    chkShowUnselected.Checked = !(column.ExcludeFromColumnChooser == ExcludeFromColumnChooser.True);

                if (!chkSelectAll.Checked && !chkShowUnselected.Checked)
                    return;
            }
        }

        private void updateSelectAllStatus()
        {
            chkSelectAll.CheckedChanged -= chkSelectAll_CheckedChanged;
            chkSelectAll.Checked = !hasHiddenColumns();
            chkSelectAll.CheckedChanged += chkSelectAll_CheckedChanged;
        }

        private void updateUnselectedColumns()
        {
            foreach (UltraGridColumn column in columns)
            {
                setColumnVisibilityInFieldChooser(column);
            }
        }

        private void setColumnVisibilityInFieldChooser(UltraGridColumn column)
        {
            if (column.Header.Fixed)
                return;

            column.ExcludeFromColumnChooser = (column.Hidden && !chkShowUnselected.Checked) ? ExcludeFromColumnChooser.True : ExcludeFromColumnChooser.False;
        }

        #endregion

        #region Event Handler

        private void chkShowUnselected_CheckedChanged(object sender, EventArgs e)
        {
            updateUnselectedColumns();
        }

        private void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            foreach (UltraGridColumn column in columns)
            {
                if (!column.Header.Fixed)
                    column.Hidden = !chkSelectAll.Checked;

                setColumnVisibilityInFieldChooser(column);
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
                    }
                    else
                    {
                        column.Hidden = false;
                    }

                    setColumnVisibilityInFieldChooser(column);
                }
            }
            else
            {
                foreach (UltraGridColumn column in columns)
                {
                    column.Hidden = true;
                    setColumnVisibilityInFieldChooser(column);
                }
            }

            updateSelectAllStatus();
        }

        private void SourceGrid_AfterColPosChanged(object sender, AfterColPosChangedEventArgs e)
        {
            updateSelectAllStatus();
            updateUnselectedColumns();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            columnChooser.SourceGrid.AfterColPosChanged -= SourceGrid_AfterColPosChanged;
            DialogResult = DialogResult.OK;
        }

        #endregion
    }
}


public class ColumnComparer : IComparer
{
    public int Compare(object x, object y)
    {
        UltraGridColumn col1 = (UltraGridColumn)x;
        UltraGridColumn col2 = (UltraGridColumn)y;

        return string.Compare(
            col1.Header.Caption,
            col2.Header.Caption
        );
    }
}