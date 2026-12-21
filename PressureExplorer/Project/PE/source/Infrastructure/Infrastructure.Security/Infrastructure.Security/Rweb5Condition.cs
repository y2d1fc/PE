using System;
using System.Reflection;
using Microsoft.Practices.CompositeUI;
using RWeb.Infrastructure.Interface;
using RWeb.Infrastructure.Interface.Services;
using RWeb.Infrastructure.Module.Constants;
using RWeb.Infrastructure.Security.Authentication.Interface;
using RWeb.Infrastructure.Security.Authorization.Interface;
using RWeb6.FW.Persistence;
using System.Collections;

namespace RWeb.Infrastructure.Security.RWeb6Security
{
  class Rweb5Condition : IActionCondition
  {
    #region Enums

    private enum rweb5ModuleName
    {
      EditWell = 0,
      Cuttings,
      Logging,
      Coring,
      SixAM,
      Pressures,
      LWD,
      Lessons,
      Surveys,
      Discuss,
      REX,
      Document,
      Lookup,
      Security,
      XMLExportImport
    }

    private enum rweb5GlobalPermission
    {
      AdminMenu = 0,
      Lookups,
      REXAccess,
      REXTemplateSave,
      PressureViewSave,
      FinalWellReports,
      FWRTemplateSav,
      LessonsReport,
      WirelineMetrics,
      AddNewWell,
      DeleteWell
    }

    #endregion

    public bool CanExecute(string action, WorkItem context, object caller, object target)
    {
      ActionCatalogArg actionCatalogArg = ((ActionCatalogArg)target);
      bool allowed = false; //fail safe
      try
      {
        RWeb5User user = getCurrentUser();
        object obj = actionCatalogArg.Target;
        string className = null;
        if (obj != null)
        {
         className = obj.GetType().Name;
        }
       
        Guid? wellID = getWellID(obj);

        rweb5GlobalPermission? globalPermission = getPermission(action, className, wellID);

        if (globalPermission != null) 
        {

          allowed = user.HasPermission((int)globalPermission);
          if (!allowed)
          {
            actionCatalogArg.Exception = new SecurityException(
                "Security Exception: You do not have global permission " + Enum.GetName(typeof(rweb5GlobalPermission), globalPermission) + " to perform global command \"" +
                action + "\" on object \"" + className + "\".");
          }
         
          //for deleting a well, we must at least has one read permission on that well.
          if (globalPermission == rweb5GlobalPermission.DeleteWell)
          {
            allowed = hasWellModulePermission(ActionNames.Load, wellID, null, user, actionCatalogArg.SessionKey);
          }

          actionCatalogArg.Security = allowed;
          return allowed;
        }

        //If no class name or well cannot be checked.
        if (className == null || wellID == null)
        {
          actionCatalogArg.Security = true;
          return true;
        }

        rweb5ModuleName? module = getModule(className);

        // deny add new well with regular save action
        if (module == rweb5ModuleName.EditWell && obj is WellData.Interface.IWell && wellID.Value.Equals(Guid.Empty))
        {
          actionCatalogArg.Exception = new SecurityException(
            "Security Exception: Invalid security calls \"" + action + "\" on object \"" + className + "\" of module \"" + module + "\" from Well \"" + wellID + "\".");

          allowed = false;
        }
        else
        {
          //System.Diagnostics.Debug.WriteLine(caller.ToString());

          //Caller IS ALWAYS session key. None of our CAB module have reference to NHibernate library, 
          //so it's NOT possible for them to pass the session object around!
          allowed = hasWellModulePermission(action, wellID, module, user, actionCatalogArg.SessionKey);
          if (!allowed)
          {
            actionCatalogArg.Exception = new SecurityException(
                "Security Exception: You do not have permission to perform command \"" +
               action + "\" on object \"" + className + "\" of module \""
               + module + "\".");
          }
        }
      }
      catch (Exception exception)
      {
        actionCatalogArg.Exception = new SecurityException("Error while checking permission: " + exception.Message, exception);
        allowed = false;
      }
      actionCatalogArg.Security = allowed;
      return allowed;
    }

    private bool hasWellModulePermission(string action, Guid? wellID, rweb5ModuleName? module, RWeb5User user, string sessionKey)
    {
      //If we get this far it was not a global permission. Check for Module permissions.
      //First look at Action Name
      bool readOnly = false;
      switch (action)
      {
        case ActionNames.Save:
        case ActionNames.Delete:
        case ActionNames.CascadeDelete:
          break;
        case ActionNames.Load:
          readOnly = true;
          break;
        default:
          //Unknown action
          return false;
      }
      RWeb5SecurityFacade sf = new RWeb5SecurityFacade();

      //Checking for any well permission
      if (wellID != null && module == null)
      {
        bool hasAccess = false;
        foreach (UserPermission permission in sf.GetUserPermissions(sessionKey, user, (Guid)wellID))
        {
          IList rweb5Modules = System.Enum.GetValues(typeof(rweb5ModuleName));
          foreach (rweb5ModuleName mod in rweb5Modules)
          {
            hasAccess = permission.HasPermission((int)mod, readOnly);
            if (hasAccess)
            {
              return true;
            }
          }
        }
        return false;
      }

      if (wellID == null || module == null)
      {
        //Well cannot be reached or module does not exists
        return false;
      }


      foreach (UserPermission permission in sf.GetUserPermissions(sessionKey, user, (Guid)wellID))
      {
        return permission.HasPermission((int)module, readOnly);
      }
      return false;

    }

    private Guid? getWellID(object obj)
    {
      foreach (PropertyInfo pi in obj.GetType().GetProperties())
      {
        if (pi.GetCustomAttributes(typeof(WellIDLocatorAttribute), true).GetLength(0) != 0)
        {
          return (Guid)pi.GetValue(obj, null);
        }
      }
      return null;
    }

    private RWeb5User getCurrentUser()
    {
      RWeb5Principal principal = Principal.CurrentPrincipal as RWeb5Principal;
      return principal.Identity as RWeb5User;
    }

    private rweb5ModuleName? getModule(string className)
    {

      //Now see if we can detect the module
      switch (className)
      {
        case "Well":
        case "Project":
        case "Contractors":
        case "SideTrack":
          return rweb5ModuleName.EditWell;
        case "WirelineEventCode":
        case "WirelineLogCode":
        case "WirelineMud":
        case "WirelineOperation":
        case "WirelinePressureData":
        case "WirelineRun":
        case "WirelineSuite":
        case "WirelineTool":
          return rweb5ModuleName.Logging;
        case "View":
        case "FormationPressureData":
          return rweb5ModuleName.Pressures;
        default:
          return null;
      }
    }

    private rweb5GlobalPermission? getPermission(string action, string className, Guid? wellID)
    {
      switch (action)
      {
        case ActionNames.CascadeDelete:
        case ActionNames.Delete:
          if (className != null && className == "Well") //Delete Well
          {
            return rweb5GlobalPermission.DeleteWell;
          }
          else if (className != null && className == "View")
          {
            return rweb5GlobalPermission.PressureViewSave;
          }
          break;
        case ActionNames.Save:
          if (className != null && className == "View")
          {
            return rweb5GlobalPermission.PressureViewSave;
          }
          break;
        case ActionNames.AddNewWell:
          return rweb5GlobalPermission.AddNewWell;
       case ActionNames.Load:
          //TODO: Add condition for loading object
          break;
        default:
          return null;
      }
      return null;
    }
  }
}
      
      
      
