using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using RWeb6.UI.Windows.FormationPressure;
using RWeb6.FW.Help;
using Microsoft.Practices.CompositeUI.SmartParts;
using Microsoft.Practices.CompositeUI.WinForms;
using Microsoft.Practices.ObjectBuilder;
using RWeb6.UI.Windows.ChartWorkspace;


namespace RWeb6.UI.Windows.PressureExplorer
{
    public partial class PressureChartForm : Form
    {

        PressureChart pressureChart;

        #region Constructor

        public PressureChartForm()
        {
            InitializeComponent();

            pressureChart = new PressureChart();

            if (!DesignMode)
            {
                setHelpSystem();
                pressureChart.IsDirtyChanged += Chart_IsDirtyChanged;
            }

            this.Load += new EventHandler(PressureChartForm_Load);
            this.pressureChart.CopyToClipBoardMenuItemClicked += delegate(object sender, EventArgs e)
            {
                CopyToClipboard();
            };
        }


        private void PressureChartForm_Load(object sender, EventArgs e)
        {
            ChartSmartpartInfo smartpartInfo = new ChartSmartpartInfo();
            smartpartInfo.Order = 0;
            this.chartArrWorkspace1.Show(pressureChart, smartpartInfo);
        }

        #endregion

        #region Accessor

        public PressureChart Chart
        {
            get
            {
                //return null;
                return pressureChart;
            }
        }

        public IWorkspace ChartArrayWorkspace
        {
            get { return this.chartArrWorkspace1; }
        }

        #endregion

        #region Form event handler

        private void Chart_IsDirtyChanged(object sender, EventArgs e)
        {
            if (pressureChart.IsDirty)
                Text = Text + "*";
            else
                Text = pressureChart.View.Description;
        }

        public void CopyToClipboard()
        {
            Bitmap image = new Bitmap(chartArrWorkspace1.Width, chartArrWorkspace1.Height);
            chartArrWorkspace1.DrawToBitmap(image, new Rectangle(chartArrWorkspace1.Location, chartArrWorkspace1.Size));
            Clipboard.SetDataObject(image, false);
        }

        #endregion

        #region Context-sensitive help

        private HelpProvider helpProvider = new HelpProvider();
        private void setHelpSystem()
        {
            Helper helper = new Helper();
            helpProvider = helper.SetHelpSystem(this);
        }

        #endregion

    }
}