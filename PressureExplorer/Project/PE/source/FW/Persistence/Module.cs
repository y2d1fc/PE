using Microsoft.Practices.CompositeUI;
using Microsoft.Practices.ObjectBuilder;

namespace RWeb6.FW.Persistence
{
    public class Module : ModuleInit
    {
        private readonly WorkItem _rootWorkItem;

        [InjectionConstructor]
        public Module([ServiceDependency] WorkItem rootWorkItem)
        {
            _rootWorkItem = rootWorkItem;
        }
       
        public override void AddServices()
        {
            base.AddServices();
            _rootWorkItem.Items.AddNew<ObjectSaver>();
            _rootWorkItem.Items.AddNew<ObjectDeleter>();
            _rootWorkItem.Items.AddNew<ObjectLoader>();
            //_rootWorkItem.Services.AddOnDemand<SessionManager, ISessionManagerService>();
        }
    }
}
