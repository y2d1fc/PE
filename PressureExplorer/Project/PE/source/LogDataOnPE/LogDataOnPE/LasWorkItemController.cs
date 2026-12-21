using System;
using System.Collections.Generic;
using System.Text;
using RWeb.Infrastructure;
using RWeb.Infrastructure.Interface;
using Microsoft.Practices.CompositeUI;
using Microsoft.Practices.CompositeUI.EventBroker;
using Microsoft.Practices.CompositeUI.SmartParts;
using Microsoft.Practices.CompositeUI.Commands;
using Microsoft.Practices.CompositeUI.WinForms;
using Microsoft.Practices.ObjectBuilder;
using Infragistics.Win.UltraWinToolbars;
using System.Windows.Forms;
using RWeb6.BO.FormationPressure;
using System.Drawing;


namespace RWeb.LogDataOnPE
{
    class LasWorkItemController : WorkItemController
    {

        #region initialization

        public override void Run()
        {
            base.Run();
            createMenuItem();
        }

        private void createMenuItem()
        {
            ButtonTool btnLoadFromLas = new ButtonTool("LoadLasFile");
            btnLoadFromLas.SharedProps.Caption = "Load &Las file";
            btnLoadFromLas.SharedProps.AppearancesSmall.Appearance.Image = new Bitmap(GetType(), "Icon.gamma.png");
            ButtonTool loadFromLasMenuItemInstance = WorkItem.UIExtensionSites[Interface.Constants.UIExtensionSiteNames.LogDataMenuDropdown]
                       .Add<ButtonTool>(btnLoadFromLas);
            loadFromLasMenuItemInstance.InstanceProps.IsFirstInGroup = true;

            WorkItem.UIExtensionSites[PressureExplorer.Interface.Constants.UIExtensionSiteNames.PRESSURE_CHART_TOOLBAR_TOOLS].Add<ButtonTool>(btnLoadFromLas);
            WorkItem.Commands[Interface.Constants.CommandNames.LoadFromLas].AddInvoker(btnLoadFromLas, "ToolClick");

        }

        #endregion

        #region  Command and event handling

        [CommandHandler(Interface.Constants.CommandNames.LoadFromLas)]
        public void OnLoadFromLas(object sender, EventArgs e)
        {
          RWeb6.BO.FormationPressure.GraphView.View view = (RWeb6.BO.FormationPressure.GraphView.View)WorkItem.Parent.Parent.State["ActiveView"];
          if (view == null)
          {
            MessageBox.Show(null, "There is no Open View.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            return;
          }
          else if (view.WirelineRun == null)
          {
            string msg = "There is no Main WirelineRun Selected! Please select a WirelineRun first before starting the import process.";
            MessageBox.Show(null, msg, "Information", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            return;
          }

            // open file dialog for las file
            OpenFileDialog fDialog = new OpenFileDialog();
            fDialog.Multiselect = false;
            fDialog.Filter = "Las Files (*.las)|*.las|Text Files (*.txt)|*.txt|All Files(*.*)|*.*";

            if (fDialog.ShowDialog() == DialogResult.OK)
            {
                WorkItem.State["selectedLasFilePath"] = fDialog.FileName;
                showCurveList();
            }
        }

        private void showCurveList()
        {
            //smartpart info
            RWeb.Infrastructure.Library.UI.WindowSmartPartInfo curveListWindowInfo = new RWeb.Infrastructure.Library.UI.WindowSmartPartInfo();
            curveListWindowInfo.Title = "Curve Selection";
            curveListWindowInfo.Modal = true;
            curveListWindowInfo.MaximizeBox = false;
            curveListWindowInfo.MinimizeBox = false;
            curveListWindowInfo.Height = 550;   // 467;
            curveListWindowInfo.Width = 553;
            curveListWindowInfo.Keys[RWeb.Infrastructure.Library.UI.WindowWorkspaceSetting.AutoSize] = false;

            base.ShowViewInWorkspace<CurveList>(RWeb.Infrastructure.Interface.Constants.WorkspaceNames.ModalWindowsNoParentForm, curveListWindowInfo);
        }





        #endregion
    }
}
