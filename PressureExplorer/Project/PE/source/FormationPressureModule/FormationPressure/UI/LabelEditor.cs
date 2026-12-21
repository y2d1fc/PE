using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

using RWeb6.UI.Windows.Chart;

namespace RWeb6.UI.Windows.FormationPressure
{
    public partial class LabelEditor : UserControl
    {
        public LabelEditor()
        {
            InitializeComponent();

            string[] labelHzAligns = Enum.GetNames(typeof(ChartLabel.HAlign));
            this.cboHzAlign.DataSource = labelHzAligns;

            string[] labelVtAligns = Enum.GetNames(typeof(ChartLabel.VAlign));
            cboVtAlign.DataSource = labelVtAligns;

            //backGroundColor.Color = translateColor(backGroundColor.Color.Name);
            //borderColor.Color = translateColor(borderColor.Color.Name);
  
        }

        private void cboHzAlign_SelectedIndexChanged(object sender, EventArgs e)
        {
            nudOffsetX.Value = 0;
        }

        private void cboVtAlign_SelectedIndexChanged(object sender, EventArgs e)
        {
            nudOffsetY.Value = 0;
        }

        //private Color translateColor(string colorRBG)
        //{
        //    Color colorName = ColorTranslator.FromHtml("#" + colorRBG);
        //    return colorName;
        //}
    }
}
