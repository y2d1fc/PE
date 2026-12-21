using System;
using System.Collections.Generic;
using System.Text;
using RWeb.Infrastructure.Interface;
using Microsoft.Practices.CompositeUI;
using Infragistics.Win.UltraWinToolbars;
using System.Windows.Forms;

namespace RWeb.LogDataOnPE.DPK
{
    public class DPKImportWorkItemController : WorkItemController
    {
        public override void Run()
        {
            base.Run();
            createMenuItems();
        }

        private void createMenuItems()
        {
            UIExtensionSite logDataMenuExSite = WorkItem.Parent.UIExtensionSites[RWeb.LogDataOnPE.Interface.Constants.UIExtensionSiteNames.LogDataMenuDropdown];
            ButtonTool loadFromDPK = new ButtonTool("LoadFromDPK");
            loadFromDPK.SharedProps.Caption = "Load From DPK";
            logDataMenuExSite.Add<ButtonTool>(loadFromDPK);
            loadFromDPK.ToolClick += new ToolClickEventHandler(loadFromDPK_ToolClick);
        }

        void loadFromDPK_ToolClick(object sender, ToolClickEventArgs e)
        {
            System.Windows.Forms.OpenFileDialog fdialog = new System.Windows.Forms.OpenFileDialog() ;
            //fdialog.Filter = "Data Package Files (*.dpk)|*.dpk|DTA Files (*.dta)|*.dta|All Files(*.*)|*.*";
            fdialog.Filter = "Data Package Files (*.dpk)|*.dpk";
            fdialog.Multiselect = false;
            if (fdialog.ShowDialog()  == System.Windows.Forms.DialogResult.OK)
            {
                WorkItem.State["SelectedDPKfilePath"] = fdialog.FileName;

                //smartpart info
                RWeb.Infrastructure.Library.UI.WindowSmartPartInfo curveListWindowInfo = new RWeb.Infrastructure.Library.UI.WindowSmartPartInfo();
                curveListWindowInfo.Title = "Curve Selection";
                curveListWindowInfo.Modal = true;
                curveListWindowInfo.MaximizeBox = false;
                curveListWindowInfo.MinimizeBox = false;
                curveListWindowInfo.Height = 510;
                curveListWindowInfo.Width = 553;
                curveListWindowInfo.Keys[RWeb.Infrastructure.Library.UI.WindowWorkspaceSetting.ShowIcon] = false;
                curveListWindowInfo.Keys[RWeb.Infrastructure.Library.UI.WindowWorkspaceSetting.Dock] = DockStyle.Fill;
                curveListWindowInfo.Keys[RWeb.Infrastructure.Library.UI.WindowWorkspaceSetting.AutoSizeMode] = AutoSizeMode.GrowOnly;
                base.ShowViewInWorkspace<CurveList>(RWeb.Infrastructure.Interface.Constants.WorkspaceNames.ModalWindowsNoParentForm, curveListWindowInfo);
            }
           
        }
    }
}
