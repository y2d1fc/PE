using Microsoft.Practices.CompositeUI;
using RWeb.Infrastructure.Interface.Services;

namespace RWeb.Infrastructure.Interface
{
    public class CommandFactory
    {
      private static IActionCatalogService actionCatalogService;

      public static IActionCatalogService ActionCatalogService
      {
        get { return actionCatalogService; }
        set { actionCatalogService = value; }
      }

        /**
         * excute with actionName, session or sessionKey, persistent target, permissionName
         * */
        public object Execute(string action, object caller, string sessionKey, object target)
        {
          ActionCatalogArg arg = new ActionCatalogArg(target, sessionKey);
          return Execute(action, null, caller, arg);
        }

      public object Execute(string action, WorkItem context, object caller, ActionCatalogArg arg)
        {
          ActionCatalogService.Execute(action, context, caller, arg);
           
            if(arg.Exception!=null)
            {
                throw arg.Exception;
            }
            return arg.Result;
        }

      private bool CanExecute(string action, WorkItem context, object caller, object target)
      {
        return ActionCatalogService.CanExecute(action, context, caller, target);
      }

        public bool CanExecute(string action, object caller, string sessionKey, object target)
        {
          ActionCatalogArg arg = new ActionCatalogArg(target, sessionKey);
          return CanExecute(action, null, caller, arg);
        }

    }
}
