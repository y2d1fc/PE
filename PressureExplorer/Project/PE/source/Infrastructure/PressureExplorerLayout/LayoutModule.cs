using Microsoft.Practices.CompositeUI;
using Microsoft.Practices.ObjectBuilder;
using RWeb.Infrastructure.Interface;

namespace RWeb.Infrastructure.PressureExplorerLayout
{
    public class LayoutModule : ModuleInit
    {
        private readonly WorkItem _rootWorkItem;

        [InjectionConstructor]
        public LayoutModule([ServiceDependency] WorkItem rootWorkItem)
        {
            _rootWorkItem = rootWorkItem;
        }

        public override void Load()
        {
            base.Load();

            ControlledWorkItem<LayoutModuleController> workItem = _rootWorkItem.WorkItems.AddNew<ControlledWorkItem<LayoutModuleController>>();
            workItem.Controller.Run();
        }
    }
}
