using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;
using Infragistics.Win.UltraWinListView;
using Infragistics.Win.UltraWinEditors;
using RWeb6.BO.LogData;
using RWeb.Infrastructure.Interface;


namespace RWeb6.UI.Windows.LogDataControlLib
{
    public partial class FormatEditor : Form
    {
        private Format format;
        private bool initializing = false;
        private Format originalFormat;
        private List<Curve> curves;
        private CurveSelector curveSelector;
        private bool newFormat = false;
        
        public event EventHandler<EventArgs<List<Curve>>> CurvesReselected;
        public event EventHandler<EventArgs<Format>> FormatCreated;


        #region constant

        // change this variable if max no of curves displayed changes
        public const int MaxCurvesDisplayed = 3;

        #endregion


        #region Constructor

        public FormatEditor()
        {
            InitializeComponent();
        }

        public FormatEditor(Format format, List<Curve> curves)
            : this()
        {
            this.format = format;
            cmbLineStyle.DataSource = Enum.GetValues(typeof(DashStyle));
            cmbGridStyle.DataSource = Enum.GetValues(typeof(DashStyle));
            cmbPMShape.DataSource = Enum.GetValues(typeof(AxisTickMark.TickMarkShape));

            this.pmPositionLeft.Checked = format.PresssureIndicator.Position == AxisTickMark.TickMarkPosition.Left;
            this.pmPositionRight.Checked = format.PresssureIndicator.Position == AxisTickMark.TickMarkPosition.Right;

            copyOriginalFormat();
            bindFormat();
            lvCurves.ItemSelectionChanged += new ItemSelectionChangedEventHandler(lvCurves_ItemSelectionChanged);

            this.curves = curves;
            highlightTopItem();
            configureButton();
        }

        public FormatEditor(Format format, List<Curve> curves, bool newFormat)
            : this(format, curves)
        {
            this.newFormat = newFormat;
            configureButton();
        }

        public void ShowEditor()
        {
            this.ShowDialog();
        }

        #endregion


        #region Accessor

        public Format Format
        {
            get { return format; }
        }

        #endregion


        #region private methods

        private CurveFormat getSelectedCurveFormat()
        {
            if (lvCurves.SelectedItems.Count > 0)
            {
                return lvCurves.SelectedItems[0].Tag as CurveFormat;
            }
            else
                return null;
        }

        private void bindFormat()
        {
            bindControl(cpkBackground, "Color", format, "BackgroundColor");
            bindControl(cpkGridColor, "Color", format, "VerticalGridLineColor");
            bindControl(cmbGridStyle, "SelectedItem", format, "VerticalGridLineStyle");
            bindControl(chbPMVisible, "Checked", format.PresssureIndicator, "Visible");
            bindControl(cpkPMColor, "Color", format.PresssureIndicator, "Color");
            bindControl(cmbPMShape, "SelectedItem", format.PresssureIndicator, "Shape");
            bindControl(nudPMSize, "Value", format.PresssureIndicator, "Size");

            chbPMVisible_CheckedChanged(null, null);

            //bindControl(numGridCount, "Value", format, "VerticalGridLines");
            numGridCount.Value = format.VerticalGridLines + 1;
            numGridCount.ValueChanged += new EventHandler(numGridCount_ValueChanged);

            foreach (CurveFormat cv in format.CurveFormats)
            {
                UltraListViewItem item = new UltraListViewItem(cv.CurveName, null);
                item.Appearance.Image = new Bitmap(1, 1);
                item.Tag = cv;
                lvCurves.Items.Add(item);
            }

        }

        private void bindCurveFormat(CurveFormat curveFormat)
        {
            initializing = true;

            bindControl(cpkCurveColor, "Color", curveFormat, "CurveColor");
            bindControl(cmbLineStyle, "SelectedItem", curveFormat, "CurveLineStyle");
            bindControl(chbInversed, "Checked", curveFormat, "Inversed");

            chbXManAuto.Checked = !curveFormat.XMax.HasValue;
            chbXMinAuto.Checked = !curveFormat.XMin.HasValue;

            numEditorXMax.Value = curveFormat.XMax;
            numEdtorXMin.Value = curveFormat.XMin;
            numEditorXDivision.Value = curveFormat.AxisDivision;

            numEditorLogBase.Value = curveFormat.LogarithmicBase;   //AS-20130815

            if (curveFormat.XAxisUnit != null)
            {
                string unitName = curveFormat.XAxisUnit.ToString();
                lblMaxUnit.Text = unitName;
                lblMinUnit.Text = unitName;
            }
            else
            {
                lblMaxUnit.Text = string.Empty;
                lblMinUnit.Text = string.Empty;
            }

            initializing = false;

        }

        private void bindControl(IBindableComponent control, string propertyName, object datasource, string dataMember)
        {
            if (control.DataBindings[propertyName] != null)
                control.DataBindings.Remove(control.DataBindings[propertyName]);
            Binding binding = new Binding(propertyName, datasource, dataMember, false, DataSourceUpdateMode.OnPropertyChanged);
            control.DataBindings.Add(binding);
        }

        private void copyOriginalFormat()
        {
            originalFormat = new Format();
            Format.Copy(this.format, originalFormat);
            foreach (CurveFormat cf in format.CurveFormats)
            {
                CurveFormat newFormat = new CurveFormat();
                CurveFormat.Copy(cf, newFormat);
                originalFormat.CurveFormats.Add(newFormat);
            }
        }



        // get format from format taken from template file
        // if not found, use default format
        private CurveFormat getCurveFormat(Curve curve)
        {
            foreach (CurveFormat cf in format.CurveFormats)
            {
                //if (cf.CurveName == curve.Name)
                //{
                //    return cf;
                //}

                //Update YFC 20140307 By CurveID
                if (cf.CurveID == curve.CurveID)
                {
                    return cf;
                }
            }

            //default format
            CurveFormat newCurveFormat = new CurveFormat();
            newCurveFormat.CurveName = curve.Name;
            newCurveFormat.CurveType = curve.Name;

            //YFC 20140307 New Curve untuk CurveID diisi dengan curve untuk curveID
            newCurveFormat.CurveID = curve.CurveID;
            newCurveFormat.CurveColor = getAvailableColor();
            return newCurveFormat;
        }

        /// <summary>
        /// get color which is not used by curves in lvCurves
        /// </summary>
        /// <returns></returns>
        private Color getAvailableColor()
        {
            List<Color> colors = new List<Color>();
            colors.Add(Color.Red);
            colors.Add(Color.Green);
            colors.Add(Color.Blue);

            foreach (UltraListViewItem item in lvCurves.Items)
            {
                if (colors.Contains((item.Tag as CurveFormat).CurveColor))
                {
                    colors.Remove((item.Tag as CurveFormat).CurveColor);
                }
            }
            return colors[0];
        }

        /// <summary>
        /// check if curve is listed in lvCurves
        /// </summary>
        /// <param name="curve"></param>
        /// <returns></returns>
        private bool curveIsShown(Curve curve)
        {
            
            foreach (UltraListViewItem item in lvCurves.Items)
            {
                if ((item.Tag as CurveFormat).CurveName == curve.Name)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// check if curve was inserted in curveCollection
        /// </summary>
        /// <param name="uniqueCurves"></param>
        /// <param name="curve"></param>
        /// <returns></returns>
        private bool curveExists(List<Curve> curveCollection, Curve curve)
        {
            foreach (Curve cv in curveCollection)
            {
                if (cv.Name == curve.Name)
                {
                    return true;
                }
            }
            return false;
        }



        /// <summary>
        /// configure add and remove curves button
        /// </summary>
        private void configureButton()
        {
            //AS-20130815
            chbLogarithmic.Checked = format.Logarithmic;
            numEditorLogBase.Enabled = format.Logarithmic;
            numGridCount.Enabled = !format.Logarithmic;

            // change btnOk.Text to "Save" when creating new format
            switch (lvCurves.Items.Count)
            {
                case 0:
                    // no curves
                    btnAdd.Enabled = true;
                    btnRemove.Enabled = false;
                    btnOK.Enabled = this.newFormat ? false : true;
                    btnOK.Text = this.newFormat ? "Save" : "&OK";
                    break;
                case MaxCurvesDisplayed:
                    // curves has reached max number
                    btnAdd.Enabled = false;
                    btnRemove.Enabled = true;
                    btnOK.Enabled = true;
                    btnOK.Text = this.newFormat ? "Save" : "&OK";
                    break;
                default:
                    // 0 < curves < 3
                    btnAdd.Enabled = true;
                    btnRemove.Enabled = true;
                    btnOK.Enabled = true;
                    btnOK.Text = this.newFormat ? "Save" : "&OK";
                    break;
            }

           
        }


        /// <summary>
        /// highlight item in lvCurves
        /// </summary>
        private void highlightTopItem()
        {
            if (lvCurves.Items.Count > 0)
            {
                lvCurves.SelectedItems.Clear();
                lvCurves.SelectedItems.Add(lvCurves.Items[0]);
            }
        }
        
        #endregion




        #region event handling

        private void chbXManAuto_CheckedChanged(object sender, EventArgs e)
        {
            numEditorXMax.Enabled = !chbXManAuto.Checked;

            if (initializing)
                return;

            getSelectedCurveFormat().XMax = chbXManAuto.Checked ? null : (double?)numEditorXMax.Value;
            numEditorXMax.Value = getSelectedCurveFormat().XMax;
        }

        private void chbXMinAuto_CheckedChanged(object sender, EventArgs e)
        {
            numEdtorXMin.Enabled = !chbXMinAuto.Checked;

            if (initializing)
                return;

            getSelectedCurveFormat().XMin = chbXMinAuto.Checked ? null : (double?)numEdtorXMin.Value;
            numEdtorXMin.Value = getSelectedCurveFormat().XMin;
        }

        private void lvCurves_ItemSelectionChanged(object sender, ItemSelectionChangedEventArgs e)
        {
            CurveFormat cf = getSelectedCurveFormat();
            if (cf != null)
                bindCurveFormat(cf);
        }

        private void numEditorXMax_ValueChanged(object sender, EventArgs e)
        {
            if (initializing)
                return;

            getSelectedCurveFormat().XMax = numEditorXMax.Value as double?;
        }

        private void numEdtorXMin_ValueChanged(object sender, EventArgs e)
        {
            if (initializing)
                return;

            getSelectedCurveFormat().XMin = numEdtorXMin.Value as double?;
        }

        private void numEditorXDivision_ValueChanged(object sender, EventArgs e)
        {
            if (initializing)
                return;
            getSelectedCurveFormat().AxisDivision = (int)numEditorXDivision.Value;
            //getSelectedCurveFormat().XIncreament = numEditorXIncrement.Value as double?;
        }

        //AS-20130815
        private void numEditorLogBase_ValueChanged(object sender, EventArgs e)
        {
            if (initializing)
                return;
            getSelectedCurveFormat().LogarithmicBase = (double)numEditorLogBase.Value;
        }

        private void numGridCount_ValueChanged(object sender, EventArgs e)
        {
            format.VerticalGridLines = (int)numGridCount.Value - 1;
        }

        //AS-20130815
        private void chbLogarithmic_CheckedChanged(object sender, EventArgs e)
        {
            format.Logarithmic = (chbLogarithmic.Checked == true);

            numEditorLogBase.Enabled = format.Logarithmic;
            numGridCount.Enabled = !format.Logarithmic;
        }

        private void chbPMVisible_CheckedChanged(object sender, EventArgs e)
        {
            ultraLabel13.Enabled = chbPMVisible.Checked;
            ultraLabel11.Enabled = chbPMVisible.Checked;
            nudPMSize.Enabled = chbPMVisible.Checked;
            cpkPMColor.Enabled = chbPMVisible.Checked;
            ultraLabel12.Enabled = chbPMVisible.Checked;
            cmbPMShape.Enabled = chbPMVisible.Checked;
            gbPosition.Enabled = chbPMVisible.Checked;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            format.PresssureIndicator.Position = AxisTickMark.TickMarkPosition.Left;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            format.PresssureIndicator.Position = AxisTickMark.TickMarkPosition.Right;
        }

        private void curveSelector_CurvesSelected(object sender, EventArgs<List<Curve>> e)
        {            
            // get selected curve from CurveSelector
            List<Curve> selectedCurves = e.Data;

            // populate selected curves to lvCurves
            if (selectedCurves != null)
            {
                foreach (Curve curve in selectedCurves)
                {
                    // add selected curves to lvCurves
                    UltraListViewItem item = new UltraListViewItem(curve.Name, null);
                    item.Appearance.Image = new Bitmap(1, 1);
                    item.Tag = getCurveFormat(curve);
                    lvCurves.Items.Add(item);

                    curves.Add(curve);
                }
            }
        }

        /// <summary>
        /// add item to lvCurves
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // get curves from Curve List at bottom pane
            // insert those curves, which are not shown in lvCurves, into uniqueCurves
            // do not insert curves, which have been inserted previously, into uniqueCurves
            List<Curve> uniqueCurves = new List<Curve>();
            foreach (Curve curve in this.curves)
            {
                if (!(curveExists(uniqueCurves, curve) || curveIsShown(curve)))
                {
                    uniqueCurves.Add(curve);
                    
                }
            }

            curveSelector = new CurveSelector(uniqueCurves, MaxCurvesDisplayed - lvCurves.Items.Count);

            // subscription 
            curveSelector.CurvesSelected += new EventHandler<EventArgs<List<Curve>>>(curveSelector_CurvesSelected);
            curveSelector.ShowDialog();
            configureButton();
        }

        /// <summary>
        /// remove item from lvCurves
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lvCurves.SelectedItems.Count < 1)
            {
                MessageBox.Show("Please select curve to remove", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // remove item from list view
            foreach (UltraListViewItem item in lvCurves.SelectedItems)
            {
                lvCurves.Items.Remove(item);

                 
            }
            highlightTopItem();            
            configureButton();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            BindingList<CurveFormat> currentFormat = new BindingList<CurveFormat>();
            List<Curve> loadedCurves = new List<Curve>();

            // get selected CurveFormat and Curves
            foreach (UltraListViewItem item in lvCurves.Items)
            {
                currentFormat.Add(item.Tag as CurveFormat);

                foreach (Curve curve in curves)
                {
                    //if ((item.Tag as CurveFormat).CurveName == curve.Name)
                    //{
                    //    loadedCurves.Add(curve);
                    //}

                    //YFC 20140308
                    //Kondisi diubah berdasarkan curve id
                    if ((item.Tag as CurveFormat).CurveID == curve.CurveID)
                    {
                        loadedCurves.Add(curve);
                    }
                }
            }

            // text is "Save" when creating new format
            if (btnOK.Text == "Save")
            {
                if (lvCurves.Items.Count == 0)
                    return;
                                
                this.format.CurveFormats = currentFormat;
                // send Format to subscriber
                FormatCreated(this, new EventArgs<Format>(this.format));
            }
            // text is "OK" when editting curve chart format
            else
            {
                // modify format which was sent by caller (CurveChartPresenter)
                format.CurveFormats = currentFormat;
                // sent curves via event
                CurvesReselected(this, new EventArgs<List<Curve>>(loadedCurves));
            }

            // close form
            doClose();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Format.Copy(originalFormat, this.format);
            foreach (CurveFormat originalCf in originalFormat.CurveFormats)
            {
                foreach (CurveFormat cf in this.format.CurveFormats)
                {
                    if (originalCf.CurveName == cf.CurveName)
                        CurveFormat.Copy(originalCf, cf);
                }
            }

            doClose();
        }

        private void doClose()
        {
            Close();
        }

        #endregion

        

        

        

        
    }
}