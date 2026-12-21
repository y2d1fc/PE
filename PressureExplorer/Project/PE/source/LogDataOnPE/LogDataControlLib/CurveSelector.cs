using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using RWeb6.BO.LogData;
using Infragistics.Win.UltraWinListView;
using RWeb.Infrastructure.Interface;

//ARS-20120807 add label reminder for TVD
namespace RWeb6.UI.Windows.LogDataControlLib
{
    public partial class CurveSelector : Form
    {

        private int availAmountOfCurve;        
        public event EventHandler<EventArgs<List<Curve>>> CurvesSelected;

        
        #region Constructor
        public CurveSelector()
        {
            InitializeComponent();
        }

        // availAmountOfCurve shows no of curves that can be selected
        public CurveSelector(List<Curve> curves, int availAmountOfCurve)
            : this()
        {
            listViewCurveList.Items.Clear();
            foreach (Curve curve in curves)
            {
                UltraListViewSubItem unit = new UltraListViewSubItem();
                UltraListViewSubItem description = new UltraListViewSubItem();
                unit.Value = curve.Unit == null ? string.Empty : curve.Unit.UnitName;
                description.Value = curve.Comment;

                UltraListViewItem item = new UltraListViewItem(curve.Name, new UltraListViewSubItem[] { unit, description });
                item.Tag = curve;
                item.Appearance.Image = new Bitmap(16, 16);
                listViewCurveList.Items.Add(item);
            }

            this.availAmountOfCurve = availAmountOfCurve;
        }
        #endregion


        # region Event Handler
        private void listViewCurveList_ItemSelectionChanged(object sender, ItemSelectionChangedEventArgs e)
        {
            if (listViewCurveList.SelectedItems.Count > availAmountOfCurve)
            {
                MessageBox.Show(this, "Maximum of 3 curves can be displayed! You have "  + (3-availAmountOfCurve) +
                    " curves in chart, only " + availAmountOfCurve + " curves can be selected.",
                    "Curve selector", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // remove highlight from last selected item
                listViewCurveList.SelectedItems.Remove(listViewCurveList.SelectedItems[availAmountOfCurve]);
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            // get all selected curves
            List<Curve> selectedCurves = new List<Curve>();
            for (int i = 0; i < listViewCurveList.SelectedItems.Count; i++)
            {
                selectedCurves.Add((Curve)listViewCurveList.SelectedItems[i].Tag);
            }

            // send selected curves to caller
            if (selectedCurves.Count >= 1 && CurvesSelected != null)
                CurvesSelected(this, new EventArgs<List<Curve>>(selectedCurves));
        }
        #endregion
    
    }
}