using Infragistics.Practices.CompositeUI.WinForms;
using System.Windows.Forms;
using Microsoft.Practices.CompositeUI;
using Microsoft.Practices.CompositeUI.Services;
using RWeb.Infrastructure.Interface.Services;
using RWeb.Infrastructure.Library.Services;
using Microsoft.Practices.CompositeUI.UIElements;

namespace RWeb.Infrastructure.Library
{
    /// <summary>
    /// the smart client application for RWeb
    /// </summary>
    public class RWebApplication<TWorkItem, TShell> : IGFormShellApplication<TWorkItem, TShell>
        where TWorkItem : WorkItem, new()
        where TShell : Form
    {
        protected override void AddServices()
        {
            base.AddServices();
            // the smartclient services
            RootWorkItem.Services.AddNew<ProfileCatalogModuleInfoStore, IModuleInfoStore>();
            RootWorkItem.Services.AddNew<WorkspaceLocatorService, IWorkspaceLocatorService>();
            RootWorkItem.Services.Remove<IModuleEnumerator>();
            RootWorkItem.Services.Remove<IModuleLoaderService>();
            RootWorkItem.Services.AddNew<XmlStreamDependentModuleEnumerator, IModuleEnumerator>();
            RootWorkItem.Services.AddNew<DependentModuleLoaderService, IModuleLoaderService>();
            RootWorkItem.Services.AddOnDemand<ActionCatalogService, IActionCatalogService>();
            RootWorkItem.Services.AddOnDemand<EntityTranslatorService, IEntityTranslatorService>();
        }

        protected override void AfterShellCreated()
        {
            base.AfterShellCreated();
            
            // register the uiadapter factories
            IUIElementAdapterFactoryCatalog catalog = RootWorkItem.Services.Get<IUIElementAdapterFactoryCatalog>();
            catalog.RegisterFactory(new RWebUIElementFactory());
        }
    }
}
