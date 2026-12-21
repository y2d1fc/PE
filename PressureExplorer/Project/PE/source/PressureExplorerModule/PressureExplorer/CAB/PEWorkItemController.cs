using System;
using Microsoft.Practices.CompositeUI;
using RWeb.Infrastructure.Interface;
using Microsoft.Practices.CompositeUI.EventBroker;

namespace RWeb.PressureExplorer
{
    public class PEWorkItemController : WorkItemController
    {
        [EventPublication(Interface.Constants.EventTopicNames.PressureChartWorkItemCreated, PublicationScope.Global)]
        public event EventHandler<EventArgs<WorkItem>> PressureChartWorkItemCreated;

        [EventPublication(Interface.Constants.EventTopicNames.StatusUpdate, PublicationScope.Global)]
        public event EventHandler<EventArgs<string>> UpdateStatus;

        public override void Run()
        {
            base.Run();

            // status
            onUpdateStatus("Loading Pressure Explorer...");

            // run child workitem
            ControlledWorkItem<PressureChartWorkItemController> pressureChartWorkItem = WorkItem.WorkItems.AddNew<ControlledWorkItem<PressureChartWorkItemController>>();
            pressureChartWorkItem.Controller.Run();

            // publish the Identity of pressure chart workitem
            OnPressureChartWorkItemCreated(new EventArgs<WorkItem>(pressureChartWorkItem));
        }

        public void ShowView()
        {
            onUpdateStatus("Ready");
        }

        #region private methods

        private void onUpdateStatus(string status)
        {
            if (UpdateStatus != null)
                UpdateStatus(this, new EventArgs<string>(status));
        }

        protected virtual void OnPressureChartWorkItemCreated(EventArgs<WorkItem> eventArgs)
        {
            if (PressureChartWorkItemCreated != null)
            {
                
                PressureChartWorkItemCreated(this, eventArgs);
            }
        }

        #endregion
    }
}