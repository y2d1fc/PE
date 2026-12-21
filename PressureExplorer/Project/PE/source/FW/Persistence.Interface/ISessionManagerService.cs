using Microsoft.Practices.CompositeUI;

namespace FW.Persistence.Interface
{
    public interface ISessionManagerService
    {
        WorkItem WorkItem { get; set; } 
        void CloseSession(string key);
    }
}