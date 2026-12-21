using System;
using System.Collections.Generic;
using System.Text;
using RWeb.Infrastructure.Library;
using RWeb.Infrastructure.Interface;
using Infragistics.Win.UltraWinToolbars;
using RWeb6.BO.WellData;
using RWeb.Infrastructure.Interface.Constants;
using Microsoft.Practices.CompositeUI;
using Microsoft.Practices.ObjectBuilder;
using Microsoft.Practices.CompositeUI.WinForms;
using Microsoft.Practices.CompositeUI.Commands;
using Microsoft.Practices.CompositeUI.EventBroker;
using RWeb6.UI.Windows.LogDataControlLib;
using RWeb6.FW.Templates;
using Infragistics.Practices.CompositeUI.WinForms;
using RWeb.Infrastructure.Library.UI;
using System.Windows.Forms;
using System.Drawing;
using RWeb6.BO.LogData;
using System.Collections;
using RWeb6.FW.Persistence;
using System.ComponentModel;

namespace RWeb.LogDataOnPE
{
    public class DBWorkItemController : WorkItemController
    {

        #region Constants

        public const string CHART_FORMAT_TEMPLATE_RECORD_TYPE = "Log Format";
        public const string CHART_FORMAT_TEMPLATE_SUB_TYPE = "Log Format";

        #endregion

        private Format newFormat;

        [EventPublication(Interface.Constants.EventTopicNames.StatusUpdate, PublicationScope.Global)]
        public event EventHandler<EventArgs<string>> UpdateStatus;


        //Add YFC 20260923 == Add For Refresh Grid Curve View
        [EventPublication(Interface.Constants.EventTopicNames.RefreshCurvesGrid, PublicationScope.Global)]
        public event EventHandler RefreshCurvesGrid;
        protected virtual void OnRefreshCurvesGrid()
        {
            if (RefreshCurvesGrid != null)
            {
                RefreshCurvesGrid(this, new EventArgs());
            }
        }

        #region Constructor

        public override void Run()
        {
            base.Run();
            //createMenuItem(); //YFC 20260924 == Remark untuk load chart format

            // register the template record type for logdata module
            if (!TemplateTypes.KnownTemplateTypes.ContainsKey(CHART_FORMAT_TEMPLATE_RECORD_TYPE))
                TemplateTypes.KnownTemplateTypes.Add(CHART_FORMAT_TEMPLATE_RECORD_TYPE, new List<string>());

            TemplateTypes.KnownTemplateTypes[CHART_FORMAT_TEMPLATE_RECORD_TYPE]
                .Add(CHART_FORMAT_TEMPLATE_SUB_TYPE);
        }


        #endregion

        #region private methods

        private void createMenuItem()
        {
            //open format menu
            ButtonTool openFormat = new ButtonTool("OpenFormat");
            openFormat.SharedProps.Caption = "&Load Curve Format";
            openFormat.SharedProps.ToolTipText = "Open a chart format template";
            //openFormat.SharedProps.AppearancesSmall.Appearance.Image = new Bitmap(GetType(), "Icon.loadtemplate.png");
            openFormat.SharedProps.AppearancesSmall.Appearance.Image = new Bitmap(GetType(), "Icon.open.gif");

            WorkItem.UIExtensionSites[Interface.Constants.UIExtensionSiteNames.SaveFormatMenuItem].Add<ButtonTool>(openFormat);
            WorkItem.UIExtensionSites[PressureExplorer.Interface.Constants.UIExtensionSiteNames.PRESSURE_CHART_TOOLBAR_TOOLS]
                .Add<ButtonTool>(openFormat);
            WorkItem.Commands[Interface.Constants.CommandNames.LoadFormat].AddInvoker(openFormat, "ToolClick");
        }

        //private void saveCurve(Guid curveId)
        //{
            
        //    Curve getCurve = LogDataFacade.LoadCurves  
        //}

        [EventSubscription(Interface.Constants.EventTopicNames.RequestSaveFormat, ThreadOption.UserInterface)]
        public void OnRequestSaveFormat(object sender, EventArgs<Format> eventArgs)
        {
            Template t = TemplateFacade.CreateNewTemplate();
            t.BaseType = CHART_FORMAT_TEMPLATE_SUB_TYPE;
            t.RecordeType = CHART_FORMAT_TEMPLATE_RECORD_TYPE;
            t.ExportFormat = "LAS (Log ASCII Standard)";
            t.TemplateFile = FormatManager.SaveFormat(eventArgs.Data).ToString();
            t.Description = "Curve Chart Format";
            WorkItem.State["CurveFormatTemplate"] = t;



            //YFC20260923 === Add For Save XML Data di Table Log_Curve
            //string _sessionKey = "CurveSessionKey";
            //IList<Guid> _curveIdList = new List<Guid>();
            CurveChartPresenter curvePresenter = sender as CurveChartPresenter;
            curvePresenter.UpdateLogCurveXMLData(curvePresenter, eventArgs.Data);
            OnRefreshCurvesGrid(); //YFC 20260923 == Add Event To Refresh Curve Grid
            
            //RWeb6.UI.Windows.LogDataControlLib.Format formatTemplate = (RWeb6.UI.Windows.LogDataControlLib.Format)eventArgs.Data;
            //foreach (CurveFormat curveFormat in formatTemplate.CurveFormats)
            //{
            //    Curve curveLog = curvePresenter.GetLogCurveByID(_sessionKey, curveFormat.CurveID);
            //    RWeb6.UI.Windows.LogDataControlLib.Format formatCurve = formatTemplate;
            //    BindingList<CurveFormat> curveFormatList = new BindingList<CurveFormat>();
            //    curveFormatList.Add(curveFormat);
            //    formatCurve.CurveFormats = curveFormatList;
            //    curveLog.XmlDataCurve = FormatManager.SaveFormat(formatCurve).ToString();

            //    curvePresenter.Save(_sessionKey, curveLog);
            //    //_curveIdList.Add(curveFormat.CurveID); 
            //    OnRefreshCurvesGrid(); //YFC 20260923 == Add Event To Refresh Curve Grid
            //}
            ////YFC20260923 === Add For Save XML Data di Table Log_Curve

            RWeb.Infrastructure.Library.UI.WindowSmartPartInfo si = new RWeb.Infrastructure.Library.UI.WindowSmartPartInfo();
            si.MaximizeBox = false;
            si.MinimizeBox = false;
            si.Keys[WindowWorkspaceSetting.ShowIcon] = false;
            si.Keys[WindowWorkspaceSetting.AutoSizeMode] = AutoSizeMode.GrowAndShrink;
            si.Modal = true;
            si.Title = "Save Curve Format as Template";
            si.Width = 590;
            si.Height = 470;

            //RWeb6.BO.FormationPressure.GraphView.View view = (RWeb6.BO.FormationPressure.GraphView.View)WorkItem.Parent.State["ActiveView"];
            //view.CurveIdList = _curveIdList;

            //Remark YFC 20260924 == Remark untuk save format curve, tidak di pakai sudah diganti load langsung dari grid ===
            //ShowViewInWorkspace<SaveFormatView>(Interface.Constants.WorkspaceNames.ModalWindowsNoParentForm, si);
            //Remark YFC 20260924 == Remark untuk save format curve, tidak di pakai sudah diganti load langsung dari grid ===
            
            //// if (sender as CurveChartPresenter == null) then format is created from 
            //// button 'New Format' (format is not attached to CurveChart)
            //if (sender as CurveChartPresenter != null)
            //{
            //    ((sender as CurveChartPresenter).View as CurveChart).TemplateID = t.ID.ToString();
            //}
            

        }



        [CommandHandler(Interface.Constants.CommandNames.LoadFormat)]
        public void OnLoadChartFormat(object sender, EventArgs e)
        {
            RWeb.Infrastructure.Library.UI.WindowSmartPartInfo si = new RWeb.Infrastructure.Library.UI.WindowSmartPartInfo();
            si.Modal = true;
            si.Title = "Open Log Format";
            si.Width = 590;
            si.Height = 470;
            si.MaximizeBox = false;
            si.MinimizeBox = false;
            si.Keys[WindowWorkspaceSetting.ShowIcon] = false;
            si.Keys[WindowWorkspaceSetting.AutoSizeMode] = AutoSizeMode.GrowAndShrink;
            si.Keys[WindowWorkspaceSetting.Dock] = System.Windows.Forms.DockStyle.Fill;
            ShowViewInWorkspace<LoadFormatView>(Interface.Constants.WorkspaceNames.ModalWindowsNoParentForm, si);
        }


        [CommandHandler(Interface.Constants.CommandNames.NewFormat)]
        public void OnNewChartFormat(object sender, EventArgs e)
        {
            // session is only used to get all curves from database
            string _sessionKey = "CurveSessionKey";
            IList curveCollection = LogDataFacade.LoadAllCurves(_sessionKey);
            SessionManager.GetInstance().CloseSession(_sessionKey);

            // move curve from IList to List<Curve> for FormatEditor params
            List<Curve> curves = new List<Curve>();
            foreach (Curve curve in curveCollection) {
                curves.Add(curve);
            }

            FormatEditor editor = new FormatEditor(new Format(), curves, true);
            // subscription, to get Format from FormatEditor
            editor.FormatCreated += new EventHandler<EventArgs<Format>>(editor_FormatCreated);            
            if (editor.ShowDialog() == DialogResult.OK)
            {   
                    // modify eventArgs to call OnRequestSaveFormat
                EventArgs<Format> eventArgs = new EventArgs<Format>(newFormat);
                OnRequestSaveFormat(this, eventArgs);
            }
        }

        // get format from FormatEditor
        void editor_FormatCreated(object sender, EventArgs<Format> e)
        {
            newFormat = e.Data;
        }


        [EventSubscription(Interface.Constants.EventTopicNames.RequestCurveSplit, ThreadOption.UserInterface)]
        public void OnRequestCurveSplit(object sender, EventArgs<List<Curve>> eventArgs)
        {
            RWeb.Infrastructure.Library.UI.WindowSmartPartInfo si = new RWeb.Infrastructure.Library.UI.WindowSmartPartInfo();
            si.MaximizeBox = false;
            si.MinimizeBox = false;
            si.Keys[WindowWorkspaceSetting.FormBorderStyle] = FormBorderStyle.FixedDialog;
            si.Keys[WindowWorkspaceSetting.ShowIcon] = false;
            si.Keys[WindowWorkspaceSetting.AutoSizeMode] = AutoSizeMode.GrowOnly;
            si.Modal = true;
            si.Title = "Split Curve " + eventArgs.Data[0].Name;
            si.Width = 375;
            si.Height = 235;

            WorkItem.State["CurveSplit"] = eventArgs.Data[0];

            ShowViewInWorkspace<CurveSplit>(Interface.Constants.WorkspaceNames.ModalWindows, si);
        }

        [EventSubscription(Interface.Constants.EventTopicNames.RequestCurveMerge, ThreadOption.UserInterface)]
        public void OnRequestCurveMerge(object sender, EventArgs<List<Curve>> eventArgs)
        {
            RWeb.Infrastructure.Library.UI.WindowSmartPartInfo si = new RWeb.Infrastructure.Library.UI.WindowSmartPartInfo();
            si.MaximizeBox = false;
            si.MinimizeBox = false;
            si.Keys[WindowWorkspaceSetting.FormBorderStyle] = FormBorderStyle.FixedDialog;
            si.Keys[WindowWorkspaceSetting.ShowIcon] = false;
            si.Keys[WindowWorkspaceSetting.AutoSizeMode] = AutoSizeMode.GrowOnly;
            si.Modal = true;
            si.Title = "Merge Curve " + eventArgs.Data[0].Name;
            si.Width = 375;
            si.Height = 240;

            WorkItem.State["CurveMerge"] = eventArgs.Data;

            ShowViewInWorkspace<CurveMerge>(Interface.Constants.WorkspaceNames.ModalWindows, si);
        }

        #endregion

        private void onUpdateStatus(string status)
        {
            if (UpdateStatus != null)
                UpdateStatus(this, new EventArgs<string>(status));
        }
    }
}