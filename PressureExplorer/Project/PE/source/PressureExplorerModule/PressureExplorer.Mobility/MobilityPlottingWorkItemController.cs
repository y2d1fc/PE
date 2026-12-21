using System;
using System.Collections.Generic;
using System.Text;
using RWeb.Infrastructure.Interface;
using Infragistics.Win.UltraWinToolbars;
using RWeb.PressureExplorer.Mobility.UI;
using RWeb6.UI.Windows.ChartWorkspace;
using Microsoft.Practices.CompositeUI.SmartParts;
using Microsoft.Practices.CompositeUI.EventBroker;
using RWeb.PressureExplorer.Mobility.Constants;
using RWeb6.FormationPressure.UI;
using System.Windows.Forms;
using Microsoft.Practices.CompositeUI.Commands;

namespace RWeb.PressureExplorer.Mobility
{
    class MobilityPlottingWorkItemController : WorkItemController
    {
        StateButtonTool btnMobility;
        public override void Run()
        {
            base.Run();

            createMenu();
        }

        public static PressureChart PressChart;


        private void createMenu()
        {
            btnMobility = new StateButtonTool("ShowMobility");
            btnMobility.SharedProps.Caption = "&Mobility";
            btnMobility.SharedProps.ToolTipText = "Mobility";
            btnMobility.SharedProps.AppearancesSmall.Appearance.Image = Properties.Resources.mobility;

            WorkItem.UIExtensionSites[RWeb.PressureExplorer.Interface.Constants.UIExtensionSiteNames.PRESSURE_CHART_TOOLBAR_TOOLS]
                .Add<StateButtonTool>(btnMobility);

            WorkItem.UIExtensionSites[RWeb.PressureExplorer.Interface.Constants.UIExtensionSiteNames.PRESSURE_CHART_MENU_DROPDOWN]
                .Add<StateButtonTool>(btnMobility);

            btnMobility.ToolClick += new ToolClickEventHandler(mobility_ToolClick);
        }

        [EventSubscription(EventTopicNames.PressureChartActivated, ThreadOption.UserInterface)]
        public void OnPressureChartActivated(object sender, EventArgs<PressureChart> eventArgs)
        {
            updatingToolbar = true;
            object mobilityView;
            string mobilityViewId = getCurrentMobilityChartId();

            if (mobilityViewId == null)
                mobilityView = null;
            else
                mobilityView = WorkItem.SmartParts[mobilityViewId];

            if (mobilityView != null && ((Control)mobilityView).Visible)
                btnMobility.Checked = true;
            else
                btnMobility.Checked = false;

            updatingToolbar = false;

            // move left, move right command
            WorkItem.Commands[getCurrentMobilityChartId() + "_MoveLeft"].ExecuteAction += MoveCurveChart;
            WorkItem.Commands[getCurrentMobilityChartId() + "_MoveRight"].ExecuteAction += MoveCurveChart;

            // mobility xAxis Property
            WorkItem.Commands[getCurrentMobilityChartId() + "_MobilityProperty"].ExecuteAction += MobilityProperty;

        }

        private bool updatingToolbar = false;
        private void mobility_ToolClick(object sender, ToolClickEventArgs e)
        {
            if (updatingToolbar)
                return;

            StateButtonTool mobilityButton = (StateButtonTool)e.Tool;

            IWorkspace workspace = getActiveChartArrayWorkspace();

            ////ARS-20120127
            //PressureChart pc = workspace.ActiveSmartPart as PressureChart;

            //if (pc == null)
            //    pc = workspace.SmartParts[0] as PressureChart; 

            //YFC-20140221 
            //Add Global Pressure Chart Variable

            //if (workspace.ActiveSmartPart == null)
            //    workspace.ActiveSmartPart = workspace.SmartParts[0];
            
            PressChart = workspace.ActiveSmartPart as PressureChart;
            if (PressChart == null)
                PressChart = workspace.SmartParts[0] as PressureChart;


            string mobilityViewId = getCurrentMobilityChartId();
            object mobilityView =  WorkItem.SmartParts[mobilityViewId];

            if (mobilityButton.Checked)
            {
                //mobilityView = null;
                if (mobilityView == null)
                {
                    mobilityView = WorkItem.Items.AddNew<MobilityView>(mobilityViewId);
                    

                    ChartSmartpartInfo smartpartInfo = new ChartSmartpartInfo();
                    smartpartInfo.Order = 0;
                    //smartpartInfo.Width = 300;

                    //double width = 0;
                    //width = Screen.PrimaryScreen.Bounds.Width * 0.7;

                    //smartpartInfo.Width = (int)width; //300;



                    if (workspace.ActiveSmartPart == null)
                        smartpartInfo.Width = 0;
                    else
                        smartpartInfo.Width = 300;
                    //{
                    //    string name = workspace.ActiveSmartPart.ToString();
                    //    if (workspace.SmartParts.Count == 1)
                    //        smartpartInfo.Width = 300;
                    //    else if (name.ToString() == "RWeb.LogDataOnPE.CurveChart")
                    //        smartpartInfo.Width = 300;
                    //    else
                    //        smartpartInfo.Width = 0;

                    //}
                    

                    //{
                    //    double width = 0;
                    //    width = Screen.PrimaryScreen.Bounds.Width * 0.2;
                    //    smartpartInfo.Width = (int)width; //300;
                    //}

                    //smartpartInfo.Width = 273;
                    workspace.Show(mobilityView, smartpartInfo);

                    //ARS-20120127
                    //ARS-20120419
                    //if (pc !=null)
                    //    pc.View.IsMobilityVisible = true;
                }
                //else
                //{
                //    workspace.Show(mobilityView);

                //    //ARS-20120127
                //    //ARS-20120419
                //    //if (pc != null)
                //    //    pc.View.IsMobilityVisible = true;
                //}
            }
            else
            {

                if (mobilityView != null && workspace.SmartParts.Contains(mobilityView))
                {
                    //workspace.Hide(mobilityView);
                    workspace.Close(mobilityView);  

                    object getMobilityView = WorkItem.Items.Get<MobilityView>(mobilityViewId);
                    if (getMobilityView != null)
                    {
                        WorkItem.Items.Remove(getMobilityView);
                    }

                }
            }
        }


        private void MobilityProperty(object sender, EventArgs e)
        {
            ChartArrWorkspace workspace = getActiveChartArrayWorkspace();
            if (workspace == null)
                return;

            //ARS-20130514
            string mobilityViewId = getCurrentMobilityChartId();
            MobilityView mobilityView = WorkItem.SmartParts[mobilityViewId] as MobilityView;

            if (mobilityView != null)
            {
                MobilityChartDialog.ShowDialog(mobilityView);
            }
        }

        private void MoveCurveChart(object sender, EventArgs e)
        {
            ChartArrWorkspace workspace = getActiveChartArrayWorkspace();
            if (workspace == null)
                return;
            string chartId = string.Empty;
            string commandName = ((Command)sender).Name;
            ChartArrWorkspace.MoveOption option = 0;


            if (commandName.EndsWith("_MoveLeft"))
            {
                option = ChartArrWorkspace.MoveOption.Left;
                chartId = commandName.Remove(commandName.Length - "_MoveLeft".Length);
            }
            else if (commandName.EndsWith("_MoveRight"))
            {
                option = ChartArrWorkspace.MoveOption.Right;
                chartId = commandName.Remove(commandName.Length - "_MoveRight".Length);
            }
            else
                return;

            IChart chart = (IChart)WorkItem.SmartParts[chartId];
            if (chart == null)
                return;
            workspace.MoveChart(chart, option);
            checkCommandStatus();
        }

        private ChartArrWorkspace getActiveChartArrayWorkspace()
        {

            // the chartArray workspace is named by the id of the view in pressureChart
            RWeb6.BO.FormationPressure.GraphView.View view = (RWeb6.BO.FormationPressure.GraphView.View)WorkItem.Parent.State["ActiveView"];
            if (view == null)
                return null;
            else
                return (ChartArrWorkspace)WorkItem.Workspaces[view.UniqueViewID.ToString()];
        }


        private void checkCommandStatus()
        {
            ChartArrWorkspace workspace = getActiveChartArrayWorkspace();
            foreach (IChart chart in workspace.SmartParts)
            {
                MobilityView mobView = chart as MobilityView;
                if (mobView == null)
                    continue;

                if (workspace.LeftChart == chart)
                    WorkItem.Commands[getCurrentMobilityChartId() + "_MoveLeft"].Status = CommandStatus.Disabled;
                else
                    WorkItem.Commands[getCurrentMobilityChartId() + "_MoveLeft"].Status = CommandStatus.Enabled;

                if (workspace.RightChart == chart)
                    WorkItem.Commands[getCurrentMobilityChartId() + "_MoveRight"].Status = CommandStatus.Disabled;
                else
                    WorkItem.Commands[getCurrentMobilityChartId() + "_MoveRight"].Status = CommandStatus.Enabled;

            }
        }


        public string GetMobilityChartId(Guid pressureViewId)
        {
            return string.Format("MobilityChart_{0}", pressureViewId.ToString());
        }

        private string getCurrentMobilityChartId()
        {
            //// the chartArray workspace is named by the id of the view in pressureChart
            RWeb6.BO.FormationPressure.GraphView.View view = getCurrentPressureView();
            if (view == null)
                return null;
            else
                return GetMobilityChartId(view.UniqueViewID);

        }

        private RWeb6.BO.FormationPressure.GraphView.View getCurrentPressureView()
        {
            return (RWeb6.BO.FormationPressure.GraphView.View)WorkItem.Parent.State["ActiveView"];
        }
    }
}
