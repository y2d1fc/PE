using System;
using RWeb.Infrastructure.Interface;
using RWeb.Infrastructure.Unit.Interface;
using Microsoft.Practices.CompositeUI;
using Microsoft.Practices.CompositeUI.EventBroker;
using Infragistics.Win.UltraWinToolbars;
using Infragistics.Win;
using RWeb.Infrastructure.Unit.Constants;
using System.Windows.Forms;

namespace RWeb.Infrastructure.Unit.Services
{
    [Service(typeof(IUnitService))]
    public class UnitService : IUnitService
    {
        private UnitSystem unitSystem = UnitSystem.METRIC;

        private WorkItem _workItem;

        [ServiceDependency]
        public WorkItem WorkItem
        {
          set { _workItem = value; }
        }

        /// <summary>
        /// Publish an event when Unit System changed.
        /// </summary>
        [EventPublication(RWeb.Infrastructure.Interface.Constants.EventTopicNames.UnitSystemChanged, PublicationScope.Global)]
        public event EventHandler<UnitSystemEventArgs> UnitSystemChanged;

        #region IUnitService Members

        public UnitSystem UnitSystem
        {
            get { return unitSystem; }
            set
            {
                UnitSystem prevUnitSystem = unitSystem;
                unitSystem = value;

                if (unitSystem != null && prevUnitSystem != value)
                {
                    //unitSystem = value;
                    //Raise an event when unit system is changed.
                    //OnUnitSystemChanged(new UnitSystemEventArgs(unitSystem));
                    ComboBoxTool tools = _workItem.Items[UIExtensionSiteNames.UnitSelector] as ComboBoxTool;

                    if (tools == null)
                    {
                        return;
                    }

                    UserControl activeSmartPart = null;

                    if (_workItem.Workspaces[WorkspaceNames.ContentWorkspace] != null)
                    {
                        activeSmartPart = _workItem.Workspaces[WorkspaceNames.ContentWorkspace].ActiveSmartPart as UserControl;
                    }

                    if (((ValueListItem)tools.SelectedItem).DataValue == unitSystem)
                    {
                        //equals, so assume it's changing request comes from user control.
                        //raise event for global user control settings.
                        OnUnitSystemChanged(new UnitSystemEventArgs(unitSystem, activeSmartPart));
                    }
                    else
                    {
                        //system changes, update combo only.
                        if (tools.ValueList.FindByDataValue(unitSystem) != null)
                        {
                            tools.SelectedItem = tools.ValueList.FindByDataValue(unitSystem);
                        }
                    }
                }
            }
        }

        #endregion

        /// <summary>
        /// Raise a Unit System Changed event to it's all subscribers.
        /// </summary>
        /// <param name="eventArgs"></param>
        protected virtual void OnUnitSystemChanged(UnitSystemEventArgs eventArgs)
        {
            if (UnitSystemChanged != null)
            {
                UnitSystemChanged(this, eventArgs);
            }
        }
    }
}
